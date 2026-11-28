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
    interface Ireportsetting_report
    {

        DataTable Loadrole(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, string query, int flag, Label lbl_totapage,  DataGridView dgv_rpt, DataGridView dgv_tot);
        DataTable dtfmt(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, string query, int flag, Label lbl_totapage,  DataGridView dgv_tot);
        bool prev(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, Label lbl_totapage,  DataGridView dgv_tot);

        bool next(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, Label lbl_totapage,  DataGridView dgv_tot);

        bool start(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, string query, Label lbl_totapage,  DataGridView dgv_tot);

        bool end(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, Label lbl_totapage, DataGridView dgv_tot);
        List<string> getcolumnname(DataGridView dgv_rpt, string voucerflg);

        List<string> getcolumnname1(DataGridView dgv_rpt, string voucerflg);

        bool getcolumnnameall(DataGridView dgv_rpt,string voucherflg);


        bool Accmas(ComboBox cmb_account,string voucherflg);

        bool creditacc(ComboBox cmb_creditacc,string voucherflg);
        bool costcen(ComboBox cmb_costcenter, string voucherflg);
        bool prodnme(ComboBox cmb_productname, string voucherflg);
        bool warhouse(ComboBox cmb_warehouse, string voucherflg);

        bool LoadVoucherType(ComboBox cmb);

        DataTable rdlc(DataGridView query);

       // string DynamicReport(DataGridView reportst);
        string dgv();

        DataTable dtpart();
        DataTable dtfull();
        List<string> fullcol();
        DataTable tablecol();

        int nme();
        DataTable AddAutoIncrementColumn();

        int Insertreport3000(int freportid, string freportcolumn, string fnametext, string fcolumntype, string fflg);

        bool Updatefl_report3000(int freportid, string freportcolumn, string fnametext, string fcolumntype, string fflg);

        int Insertfl_reportvchcolumn(int freportid, string freportcolumn, string agregate, string convertion, string query, string fdeciaml, string fwidth, string findex, string total, string fvisible, string falies, string fflg);


       bool Updatefl_reportvchcolumn(int freportid, string freportcolumn, string agregate, string convertion, string query, string fdeciaml, string fwidth, string findex, string total, string fvisible, string falies, string fflg);
        //int Getfl_report3000( DataGridView dgv_rpt);
        bool Delete(int  roid,string voucherflg);

        bool reportDelete(int roid, string voucherflg);

        List<string> dtpe(DataGridView dgv_rpt);

        string comdetaile();


        string view(string voucherflg);
        List<string> emptycolumn(string query, int flg);

        List<string> totamountdgv();
        string formname(int voucherindex);
        bool viewquery(string voucherflg);


       
        // string columncode(string voucherflg);
         //string columnaggregationcode(string voucherflg);

    }

    class fl_reportsettingreport : Ireportsetting_report
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        int count = 26;
        int x = 0;
        DataTable dt = new DataTable();

        DataTable emptydt = new DataTable();
        DataTable dtn = new DataTable();
        int tot = 0;
        // int index = 15;
        int totalpages = 0;
        int last = 0;
        List<int> indx = new List<int>();
        List<int> dgv2tot = new List<int>();
        List<int> nextindx = new List<int>();
        int[] aa;
        string qry = "";
        string wrd = "";
        List<string> nextstring = new List<string>();
        int endcnt = 0;
        int num = 0;
        List<string> listacolumnas = new List<string>();
        List<string> listacolmn = new List<string>();
        List<string> listfirscol = new List<string>();
        List<string> dattype = new List<string>();
        List<string> totamount = new List<string>();

        List<string> dgvcoltype = new List<string>();


        public bool viewquery(string voucherflg)
        {
            var cmdquery="";
            string names = "";
            string name = "";
            string MyString = "";
            string sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
               /* con = connget.Getcompanyconnection();
                //qry = "select * from fl_report3000 ";
                cmdquery = "select text from syscomments where id=827149992";

                SqlCommand cmd = new SqlCommand(cmdquery, con);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {

                        names += (string)(reader["text"]);
                    }
                }
                MessageBox.Show(names);*/

                 name = "CREATE view [dbo].[flview_datareport1] as  WITH datareport   AS (SELECT fl_data.fvoucherno as InvoiceNo, convert(varchar,fl_data.fdate,103) as Date,(select fname from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitacc,fl_data.fdebitacc as fdebitacc1,(select faddress from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitaccaddress,(select (select fname from fl_city where fmasterid=fcity) from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitacccity,(select fpincode from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitaccpincode,(select fmobile from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitaccmobile,(select (select fname from fl_state where fmasterid=fstate ) from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitaccstate, (select fname from fl_productmaster where fmasterid=fl_data.fprodid) as fprodid,fl_data.fprodid as fprodid1, (select fname from fl_taxmaster where fmasterid=fl_data.ftax) as ftax, (select fname from fl_unitsmaster where fmasterid=fl_data.funit) as funit, fl_data.fqty as fqty, fl_data.frate as frate,fl_data.fgross as fgross, fl_screendata.fdisper as fdisper, fl_screendata.fdisval as fdisval, fl_screendata.fdisvalueper as fdisvalueper, fl_screendata.fdisvalueval as fdisvalueval, fl_screendata.fpackingper as fpackingper, fl_screendata.fpackingval as fpackingval, fl_screendata.ffreightper as ffreightper, fl_screendata.ffrieightval as ffrieightval, fl_screendata.fbeforetaxper0 as fbeforetaxper0, fl_screendata.fbeforetaxval0 as fbeforetaxval0, fl_screendata.fbeforetaxper1 as fbeforetaxper1, fl_screendata.fbeforetaxval1 as fbeforetaxval1, fl_screendata.fbeforetaxper2 as fbeforetaxper2, fl_screendata.fbeforetaxval2 as fbeforetaxval2, fl_screendata.fbeforetaxper3 as fbeforetaxper3, fl_screendata.fbeforetaxval3 as fbeforetaxval3, fl_screendata.fbeforetaxper4 as fbeforetaxper4,fl_screendata.fbeforetaxval4 as fbeforetaxval4, fl_screendata.fbeforetaxper5 as fbeforetaxper5, fl_screendata.fbeforetaxval5 as fbeforetaxval5, fl_screendata.fbeforetaxper6 as fbeforetaxper6, fl_screendata.fbeforetaxval6 as fbeforetaxval6, fl_screendata.fbeforetaxper7 as fbeforetaxper7, fl_screendata.fbeforetaxval7 as fbeforetaxval7, fl_screendata.fbeforetaxper8 as fbeforetaxper8, fl_screendata.fbeforetaxval8 as fbeforetaxval8, fl_screendata.fbeforetaxper9 as fbeforetaxper9, fl_screendata.fbeforetaxval9 as fbeforetaxval9, fl_screendata.fbeforetaxper10 as fbeforetaxper10, fl_screendata.fbeforetaxval10 as fbeforetaxval10, fl_screendata.fbeforetaxper11 as fbeforetaxper11, fl_screendata.fbeforetaxval11 as fbeforetaxval11, fl_screendata.fbeforetaxper12 as fbeforetaxper12,fl_screendata.fbeforetaxval12 as fbeforetaxval12, fl_screendata.fbeforetaxper13 as fbeforetaxper13,fl_screendata.fbeforetaxval13 as fbeforetaxval13, fl_screendata.fbeforetaxper14 as fbeforetaxper14, fl_screendata.fbeforetaxval14 as fbeforetaxval14, fl_screendata.fbeforetaxper15 as fbeforetaxper15, fl_screendata.fbeforetaxval15 as fbeforetaxval15, fl_screendata.fbeforetaxper16 as fbeforetaxper16, fl_screendata.fbeforetaxval16 as fbeforetaxval16, fl_screendata.fbeforetaxper17 as fbeforetaxper17, fl_screendata.fbeforetaxval17 as fbeforetaxval17, fl_screendata.fbeforetaxper18 as fbeforetaxper18, fl_screendata.fbeforetaxval18 as fbeforetaxval18, fl_screendata.fbeforetaxper19 as fbeforetaxper19, fl_screendata.fbeforetaxval19 as fbeforetaxval19, fl_screendata.fbeforetaxper20 as fbeforetaxper20, fl_screendata.fbeforetaxval20 as fbeforetaxval20, fl_screendata.ftaxableper as ftaxableper,fl_screendata.ftaxableval as ftaxableval,fl_screendata.fcgstper as fcgstper, fl_screendata.fcgstval as fcgstval, fl_screendata.fsgstper as fsgstper, fl_screendata.fsgstval as fsgstval, fl_screendata.figstper as figstper, fl_screendata.figstval as figstval, fl_screendata.fcessper as fcessper, fl_screendata.fcessval as fcessval, fl_screendata.ftaxper1 as ftaxper1, fl_screendata.ftaxval1 as ftaxval1, fl_screendata.ftaxper2 as ftaxper2, fl_screendata.ftaxval2 as ftaxval2, fl_screendata.ftaxper3 as ftaxper3, fl_screendata.ftaxval3 as ftaxval3, fl_screendata.ftaxper4 as ftaxper4, fl_screendata.ftaxval4 as ftaxval4, fl_screendata.ftaxper5 as ftaxper5, fl_screendata.ftaxval5 as ftaxval5, fl_screendata.ftaxper6 as ftaxper6, fl_screendata.ftaxval6 as ftaxval6, fl_screendata.ftaxper7 as ftaxper7, fl_screendata.ftaxval7 as ftaxval7, fl_screendata.ftaxper8 as ftaxper8, fl_screendata.ftaxval8 as ftaxval8, fl_screendata.ftaxper9 as ftaxper9, fl_screendata.ftaxval9 as ftaxval9, fl_screendata.ftaxper10 as ftaxper10, fl_screendata.ftaxval10 as ftaxval10, fl_screendata.faftertaxper1 as faftertaxper1, fl_screendata.faftertaxval1 as faftertaxval1, fl_screendata.faftertaxper2 as faftertaxper2, fl_screendata.faftertaxval2 as faftertaxval2, fl_screendata.faftertaxper3 as faftertaxper3, fl_screendata.faftertaxval3 as faftertaxval3, fl_screendata.faftertaxper4 as faftertaxper4, fl_screendata.faftertaxval4 as faftertaxval4, fl_screendata.faftertaxper5 as faftertaxper5, fl_screendata.faftertaxval5 as faftertaxval5, fl_screendata.faftertaxper6 as faftertaxper6, fl_screendata.faftertaxval6 as faftertaxval6, fl_screendata.faftertaxper7 as faftertaxper7, fl_screendata.faftertaxval7 as faftertaxval7, fl_screendata.faftertaxper8 as faftertaxper8, fl_screendata.faftertaxval8 as faftertaxval8, fl_screendata.faftertaxper9 as faftertaxper9, fl_screendata.faftertaxval9 as faftertaxval9, fl_screendata.faftertaxper10 as faftertaxper10, fl_screendata.faftertaxval10 as faftertaxval10, fl_screendata.faftertaxper11 as faftertaxper11, fl_screendata.faftertaxval11 as faftertaxval11, fl_screendata.faftertaxper12 as faftertaxper12, fl_screendata.faftertaxval12 as faftertaxval12, fl_screendata.faftertaxper13 as faftertaxper13, fl_screendata.faftertaxval13 as faftertaxval13,fl_screendata.faftertaxper14 as faftertaxper14, fl_screendata.faftertaxval14 as faftertaxval14, fl_screendata.faftertaxper15 as faftertaxper15, fl_screendata.faftertaxval15 as faftertaxval15, fl_screendata.fnettotalper as fnettotalper, fl_screendata.fnettotalval as fnettotalval,(select fGSTIN from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitaccgstin,(select fname from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditacc,fl_data.fcreditacc as fcreditacc1,(select faddress from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditaccaddress,(select (select fname from fl_city where fmasterid=fcity) from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditacccity,(select fpincode from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditaccpincode,(select fmobile from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditaccmobile,(select (select fname from fl_state where fmasterid=fstate ) from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditaccstate,(select fGSTIN from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditaccgstin,(select fname from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshipto,(select faddress from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshiptoaddress,(select fGSTIN from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshiptogstin ,(select (select fname from fl_state where fmasterid=fl_shiptomaster.fstate) from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshiptostate,(select (select fname from fl_city where fmasterid=fl_shiptomaster.fcity) from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshiptocity ,(select fmobile from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshiptomobile,(select fHSNCode from fl_productmaster where fmasterid=fl_data.fprodid) as fHSNCode,(select fprintname from fl_productmaster where fmasterid=fl_data.fprodid) as fdesc,fl_screenfooter.fscreenper0 as fscreenper0, fl_screenfooter.fscreenvalue0 as fscreenvalue0, fl_screenfooter.fscreenper1 as fscreenper1, fl_screenfooter.fscreenvalue1 as fscreenvalue1, fl_screenfooter.fscreenper2 as fscreenper2, fl_screenfooter.fscreenvalue2 as fscreenvalue2, fl_screenfooter.fscreenper3 as fscreenper3, fl_screenfooter.fscreenvalue3 as fscreenvalue3, fl_screenfooter.fscreenper4 as fscreenper4, fl_screenfooter.fscreenvalue4 as fscreenvalue4, fl_screenfooter.fscreenper5 as fscreenper5, fl_screenfooter.fscreenvalue5 as fscreenvalue5, fl_screenfooter.fscreenper6 as fscreenper6, fl_screenfooter.fscreenvalue6 as fscreenvalue6, fl_screenfooter.fscreenper7 as fscreenper7, fl_screenfooter.fscreenvalue7 as fscreenvalue7, fl_screenfooter.fscreenper8 as fscreenper8, fl_screenfooter.fscreenvalue8 as fscreenvalue8, fl_screenfooter.fscreenper9 as fscreenper9, fl_screenfooter.fscreenvalue9 as fscreenvalue9, fl_screenfooter.fscreenper10 as fscreenper10, fl_screenfooter.fscreenvalue10 as fscreenvalue10, fl_screenfooter.fscreenper11 as fscreenper11, fl_screenfooter.fscreenvalue11 as fscreenvalue11, fl_screenfooter.fscreenper12 as fscreenper12, fl_screenfooter.fscreenvalue12 as fscreenvalue12, fl_screenfooter.fscreenper13 as fscreenper13, fl_screenfooter.fscreenvalue13 as fscreenvalue13, fl_screenfooter.fscreenper14 as fscreenper14, fl_screenfooter.fscreenvalue14 as fscreenvalue14, fl_screenfooter.fscreenper15 as fscreenper15, fl_screenfooter.fscreenvalue15 as fscreenvalue15, fl_screenfooter.fscreenper16 as fscreenper16, fl_screenfooter.fscreenvalue16 as fscreenvalue16,(select currName from fl_currency where currid=fl_header.fcurrency) as fcurrencyname,(select change from fl_currency where currid=fl_header.fcurrency) as fcurrencychange,(select fAccDecimal from fl_currency where currid=fl_header.fcurrency) as fcurrencyAccdecimal,CONVERT(varchar, fl_data.fduedate,103) as fduedate,(select fname from fl_productpricebook where fmasterid=fl_data.fpricebookid) as fpricebookid,(select fname from fl_costcentermaster where fmasterid=fl_data.fcostcenter) as fcostcenter,fl_data.fcostcenter as fcostcenter1,(select fname from fl_warehouse where fmasterid=fl_data.fwarehouse) as fwarehouse,fl_data.fwarehouse as fwarehouse1, (select fname from fl_paymentterms where fmasterid=fl_data.fpaymentterms) as fpaymentterms, fl_data.fconv as fconv,(select fname from fl_unitsmaster where fmasterid=fl_data.fbaseunit) as fbaseunit, fl_data.fmrp as fmrp,fl_customheader3000.fcustomid AS fcustomid,fl_customheader3000.fcustom1 AS fcustom1,fl_customheader3000.fcustom2 AS fcustom2,fl_customheader3000.fcustom3 AS fcustom3,fl_customheader3000.fcustom4 AS fcustom4,fl_customheader3000.fcustom5 AS fcustom5,fl_customheader3000.fcustom6 AS fcustom6,fl_customheader3000.fcustom7 AS fcustom7,fl_customheader3000.fcustom8 AS fcustom8,fl_customheader3000.fcustom9 AS fcustom9,fl_customheader3000.fcustom10 AS fcustom10,fl_customheader3000.fcustom11 AS fcustom11,fl_customheader3000.fcustom12 AS fcustom12,fl_customheader3000.fcustom13 AS fcustom13,fl_customheader3000.fcustom14 AS fcustom14,fl_customheader3000.fcustom15 AS fcustom15,fl_customheader3000.fcustom16 AS fcustom16,fl_customheader3000.fcustom17 AS fcustom17,fl_customheader3000.fcustom18 AS fcustom18,fl_customheader3000.fcustom19 AS fcustom19,fl_customheader3000.fcustom20 AS fcustom20,fl_customheader3000.fcustom21 AS fcustom21,fl_customheader3000.fcustom22 AS fcustom22,fl_customheader3000.fcustom23 AS fcustom23,fl_customheader3000.fcustom24 AS fcustom24,fl_customheader3000.fcustom25 AS fcustom25,fl_customheader3000.fcustom26 AS fcustom26,fl_customheader3000.fcustom27 AS fcustom27,fl_customheader3000.fcustom28 AS fcustom28,fl_customheader3000.fcustom29 AS fcustom29,fl_customheader3000.fcustom30 AS fcustom30,fl_extrabody3000.feid as feid,fl_extrabody3000.fextra1 as fextra1,fl_extrabody3000.fextra2 as fextra2,fl_extrabody3000.fextra3 as fextra3,fl_extrabody3000.fextra4 As fextra4,fl_extrabody3000.fextra5 as fextra5,fl_extrabody3000.fextra6 as fextra6,fl_extrabody3000.fextra7 as fextra7,fl_extrabody3000.fextra8 as fextra8,fl_extrabody3000.fextra9 as fextra9,fl_extrabody3000.fextra10 as fextra10,fl_extrabody3000.fextra11 as fextra11,fl_extrabody3000.fextra12 as fextra12,fl_extrabody3000.fextra13 as fextra13,fl_extrabody3000.fextra14 as fextra14,fl_extrabody3000.fextra15 as fextra15,fl_data.fbid as fbid, fl_data.ffinid as ffinid, fl_data.fvchindex as fvchindex,fl_data.fhid as fhid FROM fl_header INNER JOIN fl_data ON fl_header.hid = fl_data.fhid INNER JOIN fl_screendata ON fl_data.fbid = fl_screendata.fscreenid RIGHT JOIN fl_screenfooter ON fl_header.hid = fl_screenfooter.fscreenid  inner join fl_customheader3000 on fl_header.hid=fl_customheader3000.fcustomid inner join fl_extrabody3000 on fl_data.fbid=fl_extrabody3000.feid ) select * from datareport";
                 name = name.Replace("CREATE", "ALTER");
                MyString = name.Replace("fl_customheader3000", "fl_customheader"+voucherflg);
                 cmdquery = MyString.Replace("fl_extrabody3000", "fl_extrabody" + voucherflg);
                
                MessageBox.Show(cmdquery);
                
             
               // sqlqry = "UPDATE syscomments SET text=" + cmdquery + " WHERE id=827149992 ";
                SqlCommand cmdd = new SqlCommand(cmdquery, con);
                cmdd.ExecuteNonQuery();
                con.Close();


                
             
               
                
              
                return true;
            }
            catch
            {
                return false;
            }
        }
            

        public List<string> emptycolumn(string query,int flg)
        {
            try
            {
                emptydt.Clear();
                emptydt.Columns.Clear();
               

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                //SqlDataAdapter da = new SqlDataAdapter("select Did,Dfvoucherno,Dfdate from flview_datareport", con);


                MessageBox.Show(query);



                da.Fill(emptydt);

                if (flg == 0)
                {
                    DataColumn dc = new DataColumn("SNO");
                    dc.AutoIncrement = true;
                    dc.AutoIncrementSeed = 1;
                    dc.AutoIncrementStep = 1;
                    dc.DataType = typeof(Int32);

                    emptydt.Columns.Add(dc);
                    emptydt.Columns["SNO"].SetOrdinal(0);


                }

                 // dc.ReadOnly = true;


                  // dt.Columns.Add("serialNO", typeof(string));
                // dt.Columns["serialNO"].SetOrdinal(0);
                else if (flg == 1)
                {
                    emptydt.Columns.Add("SNO", typeof(string));
                    emptydt.Columns["SNO"].SetOrdinal(0);
                    for (int newcolcnt = 0; newcolcnt < x; newcolcnt++)
                    {
                        //newcolcnt + 1
                        emptydt.Rows[newcolcnt]["SNO"] = (newcolcnt + 1);
                        // newcolcnt++;
                        //MessageBox.Show(dt.Rows[newcolcnt]["serialNO"].ToString());
                    }
                }


                List<Label> myLabels = new List<Label>();
                int sum = 0;
                string colname = "";
                totamount.Clear();
                
                object sumObject;
                
                totamount.Add("Total");
                // DataRow dr1 = dt.NewRow();
                // DataRow dr2 = dt.NewRow();
                for (int j = 0; j < emptydt.Columns.Count; j++)
                {
                    sum = 0;
                    //colname=dgv_rpt.Rows[i].Cells[1].Value.ToString();
                    string stringAfterChar = emptydt.Columns[emptydt.Columns[j].ToString()].DataType.ToString().Substring(emptydt.Columns[emptydt.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);

                    if (stringAfterChar == "Double")
                    {
                        string st = emptydt.Columns[j].ToString();
                       // MessageBox.Show(st);
                       // for (int i = 0; i < emptydt.Rows.Count; i++)
                       // {
                            //int ix = dt.Columns.IndexOf(dc);
                            //MessageBox.Show(emptydt.Rows[i][j].ToString());

                           
                            sumObject = emptydt.Compute("Sum("+st+")","");
                           
                            //sum += Convert.ToInt32(emptydt.Rows[i][j]);
                      //  }
                        // dt.Rows[dt.Rows.Count][j] = sum;
                        //dgv_tot.Rows[totrw].Cells[j].Value = tot;
                        //dt.Rows.Add(dr1);//this will add the row at the end of the datatable
                        //OR
                        // dt.Rows.Add(dr2);
                        //dt.Rows[dt.Rows.Count+2][j] = sum;
                        //sum = Convert.ToDouble(dt.Compute(st, string.Empty));
                        //decimal.Round(sum, 2, MidpointRounding.AwayFromZero);
                        // sum = sum;
                        //dt.Rows[j][dt.Rows.Count + 1] = sum;
                         // MessageBox.Show(sum.ToString());

                        //totamount.Add(sum.ToString());

                            //MessageBox.Show(sumObject.ToString());
                            //MessageBox.Show(sumObject.ToString());

                            totamount.Add(sumObject.ToString());


                    }

                }
                int cou = totamount.Count;

                return totamount;
            }
            catch
            {
                return totamount;
            }
        }

        public List<string> totamountdgv()
    {
                List<string> totamountdg = new List<string>();
        try{

            totamountdg = totamount;
            return totamountdg;
    }
        catch
    {
        return totamountdg;
    }
    }


        public DataTable Loadrole(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, string query, int flag, Label lbl_totapage,  DataGridView dgv_rpt, DataGridView dgv_tot)
          {
            
       
            try
            {
                //if (flag == 0)
                //{
                    int a = 0;
                    int cn = 0;
                    int cnn = 1;
                    int b = 1;
                    int count1 = 0;



                    // dgv_reportsettingreport.Refresh();
                    con = connget.Getcompanyconnection();


                    // string clm = dgv_rpt.Rows[drp].Cells[0].Value.ToString();

                    //string text = dgv_rpt.Rows[drp].Cells[1].Value.ToString();

                    dt.Clear();
                    dtn.Clear();
                    dt.Columns.Clear();
                    dtn.Columns.Clear();
                    dgv_reportsettingreport.DataSource = null;
                    dgv_reportsettingreport.Rows.Clear();
                    //string sqlquery = "SELECT ROW_NUMBER() OVER(ORDER BY (SELECT 1)) AS SNO" + query;
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    //SqlDataAdapter da = new SqlDataAdapter("select Did,Dfvoucherno,Dfdate from flview_datareport", con);


                    //MessageBox.Show(query);
                    


                    da.Fill(dt);

                  

                    x = dt.Rows.Count;

                    //AddAutoIncrementColumn();


                  
               int cocnt=dt.Columns.Count;
               // dgv_tot.DataSource = dtn;

              // DataTable dataTable2 = dt.Copy();

             

              /* List<Label> myLabels = new List<Label>();
            int sum = 0;
                string colname="";
                totamount.Clear();
                totamount.Add("Total");
               // DataRow dr1 = dt.NewRow();
               // DataRow dr2 = dt.NewRow();
                for (int j = 0; j < dt.Columns.Count;j++ )
                {
                    sum = 0;
                    //colname=dgv_rpt.Rows[i].Cells[1].Value.ToString();
                    string stringAfterChar = dt.Columns[dt.Columns[j].ToString()].DataType.ToString().Substring(dt.Columns[dt.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);

                    if (stringAfterChar == "Double")
                    {
                        string st =  dt.Columns[j].ToString();

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            //int ix = dt.Columns.IndexOf(dc);
                            sum += Convert.ToInt32(dt.Rows[i][j]);
                        }
                       // dt.Rows[dt.Rows.Count][j] = sum;
                        //dgv_tot.Rows[totrw].Cells[j].Value = tot;
                        //dt.Rows.Add(dr1);//this will add the row at the end of the datatable
                        //OR
                       // dt.Rows.Add(dr2);
                        //dt.Rows[dt.Rows.Count+2][j] = sum;
                        //sum = Convert.ToDouble(dt.Compute(st, string.Empty));
                        decimal.Round(sum, 2, MidpointRounding.AwayFromZero);
                       // sum = sum;
                        //dt.Rows[j][dt.Rows.Count + 1] = sum;
                      //  MessageBox.Show(sum.ToString());

                        totamount.Add( sum.ToString() );
                  

                    }

                }*/
             
              //dr[0] = "coldata1";
               // dr[1] = "coldata2";
               // dr[2] = "coldata3";
               // dr[3] = "coldata4";
             
               

                    //dc.SetOrdinal(0);
                    if (flag == 0)
                    {
                        DataColumn dc = new DataColumn("SNO");
                        dc.AutoIncrement = true;
                        dc.AutoIncrementSeed = 1;
                        dc.AutoIncrementStep = 1;
                        dc.DataType = typeof(Int32);
                      
                        dt.Columns.Add(dc);
                        dt.Columns["SNO"].SetOrdinal(0);
                        
                       
                    }
                   
                   // dc.ReadOnly = true;
                   

                    // dt.Columns.Add("serialNO", typeof(string));
                    // dt.Columns["serialNO"].SetOrdinal(0);
                    else if (flag == 1)
                    {
                        dt.Columns.Add("SNO", typeof(string));
                        dt.Columns["SNO"].SetOrdinal(0);
                        for (int newcolcnt = 0; newcolcnt <x; newcolcnt++)
                        {
                            //newcolcnt + 1
                            dt.Rows[newcolcnt]["SNO"] = (newcolcnt + 1);
                           // newcolcnt++;
                            //MessageBox.Show(dt.Rows[newcolcnt]["serialNO"].ToString());
                        }
                    }
                   
                    //int index = -1;
                    /*foreach (DataRow row in dt.Rows)
                    {
                        row.SetField(column, ++index);
                     * 
                    }*/
                    //dgv_tot.Hide();
                    /*int toti = 1;
                    int toc = totamount.Count;
                    dgv_tot.DataSource = null;
                    DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
                    DataTable dataTable2 = dt.Copy();

                    // insert in the desired place
                    dataTable2.Clear();
                    dataTable2.Columns.Remove("SNO");
                    dataTable2.Columns.Add("Better", typeof(string)).SetOrdinal(0);
                    DataRow row2 = dataTable2.NewRow();
                    //DataRow row3 = dataTable2.NewRow();
                    dataTable2.Rows.Add(row2);
                    //dataTable2.Rows.Add(row3);
                    int nc = dataTable2.Columns.Count;


                    int totrw = dataTable2.Rows.Count;

                    dgv_tot.DataSource = dataTable2;




                    // DataRow toInsert = dataTable2.NewRow();

                    // insert in the desired place
                    //dt.Rows.InsertAt(toInsert,0);
                    // dgv_tot.Columns[0].Visible = false;
                    // dgv_tot.Columns.Insert(0, dgvcoltypes);
                    int nt = dataTable2.Rows.Count;

                    for (int j = 0; j < dgvcoltype.Count; j++)
                    {
                        sum = 0;

                        //colname=dgv_rpt.Rows[i].Cells[1].Value.ToString();
                        //string stringAfterChar = dt.Columns[dt.Columns[j].ToString()].DataType.ToString().Substring(dt.Columns[dt.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);
                        if (dgvcoltype[j].ToString() != "Double")
                        {
                            if (j == 0)
                            {
                                dgv_tot.Columns[0].Width = 40;
                                dgv_tot.Rows[0].Cells[j].Value = "Total";
                                //dataTable2.Rows[0][j] = "Totat";
                            }
                            else
                            {

                                //dgv_tot.Rows[0].Cells[j].Value = "";
                                //dataTable2.Rows[0][j] = "";
                            }
                        }

                        if (dgvcoltype[j].ToString() == "Double")
                        {
                            string st = dgvcoltype[j].ToString();
                            string tot = totamount[toti];


                            int tocon = dgv_tot.Rows.Count;
                            j = j + 1;
                            String.Format("{0:0.00}", tot);
                            double tt = Convert.ToDouble(String.Format("{0:0.00}", tot));
                            dgv_tot.Rows[0].Cells[j].Value = tt;
                            dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


                            //dataTable2.Rows[0][j] = tot;
                            j = j - 1;
                            if (toti < totamount.Count)
                            {
                                toti++;
                            }
                        }
                    }*/



                    dtn = dt.Clone();
                    // DataRow[] rows = dt.Select("Did< 15 ");
                    if (count < x)
                    {

                        for (int i = 0; i < count; i++)
                        {
                            //var row = new DataGridViewRow();

                            dtn.ImportRow(dt.Rows[i]);


                        }
                    }
                    else if(count>x)
                    {
                        for (int i = 0; i < x; i++)
                        {
                            //var row = new DataGridViewRow();

                            dtn.ImportRow(dt.Rows[i]);


                        }
                    }


                    dgv_reportsettingreport.DataSource = dtn;

                    dgv_reportsettingreport.Columns[0].Width = 40;
                   

                    //dgv_reportsettingreport.DataSource = dt;
                    int cnt = dgv_reportsettingreport.Rows.Count;

                    if (x < count)
                    {
                        next.Enabled = false;
                        btn_end.Enabled = false;
                        //lbl_totapage.Show();
                        btn_end.PerformClick();
                        dgv_tot.Show();
                        //dgv_tot.Show();

                       // decimal sum = 0;
                        int toti = 1;
                        int toc = totamount.Count;
                        dgv_tot.DataSource = null;
                        DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
                        DataTable dataTable2 = dt.Copy();

                        // insert in the desired place
                        dataTable2.Clear();
                        dataTable2.Columns.Remove("SNO");
                        dataTable2.Columns.Add("Tot", typeof(string)).SetOrdinal(0);
                        DataRow row2 = dataTable2.NewRow();
                        //DataRow row3 = dataTable2.NewRow();
                        dataTable2.Rows.Add(row2);
                        //dataTable2.Rows.Add(row3);
                        int nc = dataTable2.Columns.Count;


                        int totrw = dataTable2.Rows.Count;

                        dgv_tot.DataSource = dataTable2;




                        // DataRow toInsert = dataTable2.NewRow();

                        // insert in the desired place
                        //dt.Rows.InsertAt(toInsert,0);
                        // dgv_tot.Columns[0].Visible = false;
                        // dgv_tot.Columns.Insert(0, dgvcoltypes);
                        int nt = dataTable2.Rows.Count;

                        for (int j = 0; j < dataTable2.Columns.Count; j++)
                        {

                            string stringAfterCharr = dataTable2.Columns[dataTable2.Columns[j].ToString()].DataType.ToString().Substring(dataTable2.Columns[dataTable2.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);


                            //colname=dgv_rpt.Rows[i].Cells[1].Value.ToString();
                            //string stringAfterChar = dt.Columns[dt.Columns[j].ToString()].DataType.ToString().Substring(dt.Columns[dt.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);
                            if (stringAfterCharr != "Double")
                            {
                                if (j == 0)
                                {
                                    dgv_tot.Columns[0].Width = 40;
                                    dgv_tot.Rows[0].Cells[j].Value = "Total";
                                    //dataTable2.Rows[0][j] = "Totat";
                                }
                                else
                                {

                                    //dgv_tot.Rows[0].Cells[j].Value = "";
                                    //dataTable2.Rows[0][j] = "";
                                }
                                //dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                            }

                            if (stringAfterCharr == "Double")
                            {
                                //string st = dgvcoltype[j].ToString();
                                string tot = totamount[toti];


                                int tocon = dgv_tot.Rows.Count;
                                //j = j + 1;
                                double tt = Convert.ToDouble(tot);
                                dgv_tot.Columns[j].DefaultCellStyle.Format = "N2";
                                dgv_tot.Rows[0].Cells[j].Value = tt;
                                dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


                                //dataTable2.Rows[0][j] = tot;
                                // j = j - 1;
                                if (toti < totamount.Count)
                                {
                                    toti++;
                                }
                            }
                        }
                        for (int z = 0; z < dgv_reportsettingreport.Columns.Count; z++)
                        {
                            if (z == 0)
                            {

                                dgv_reportsettingreport.Columns[z].Width = 40;

                                dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;

                            }
                            else
                            {
                                dgv_reportsettingreport.Columns[z].Width = 160;
                                dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;
                            }

                            //dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;


                        }



                    }
                    else
                    {
                        next.Enabled = true;
                        btn_end.Enabled = true;
                    }

                    if (count == 26)
                    {
                        pre.Enabled = false;
                        btn_srt.Enabled = false;
                        //next.Enabled = true;
                    }


                    /*next.Click += delegate
                {
                   // if (dt.Rows.Count != 0)
                  //  {
                        if (count < x)
                        {
                            nextindx.Clear();
                            pre.Enabled = true;
                            dtn.Clear();

                            tot = count + 22;
                            count = count;

                            for (int i = count; i < tot; count++)
                            {
                                //tot = b + b;
                                i = count;
                                nextindx.Add(i);
                              
                                if (nextindx.Count <= 22 && count < x)
                                {
                                    //var row = new DataGridViewRow();

                                    dtn.ImportRow(dt.Rows[i]);

                                    if (i == x - 1)
                                    {
                                        next.Enabled = false;
                                    }

                                }
                                else
                                {
                                    break;
                                }
                                //dgv_reportsettingreport.Rows.Add(i);
                                //dgv_reportsettingreport.Rows[i].Cells["Did"].Value;
                                //b = b++;

                            }



                            dgv_reportsettingreport.DataSource = dtn;



                        }
                      


                };*/



                    /*pre.Click +=delegate
                 {

                     next.Enabled = true;
                     if (count > 0  )
                     {
                         int nt = dtn.Rows.Count;
                         //dtn.Clear();
                         //count = tot;
                         //int nt = dtn.Rows.Count;

                         indx.Clear();
                         if (nt == 22)
                         {
                             tot = count - 22;
                             dtn.Clear();
                             int cou = count - 22;
                             count = cou;
                         }
                         else
                         {
                             tot = count - nt;
                             dtn.Clear();
                             int cou = count - nt;
                             count = cou;
                         }
                        
                        
                         tot = tot - 1;
                         for (int i = tot; i <= count; tot--)
                         {
                             //tot = b + b;

                             i = tot;

                             if (indx.Count < 22 && i >= 0)
                             {
                                 //var row = new DataGridViewRow();
                                 indx.Add(i);
                               
                               

                                 if(i==0)
                                 {
                                     pre.Enabled = false;
                                 }
                                
                                 // aa = indx.ToArray();
                                 //dtn.ImportRow(dt.Rows[i]);


                             }
                             else
                             {

                                 break;
                             }
                             //dgv_reportsettingreport.Rows.Add(i);
                             //dgv_reportsettingreport.Rows[i].Cells["Did"].Value;
                             //b = b++;

                         }
                         indx.Sort();
                         aa = indx.ToArray();
                         for (int j = 0; j < aa.Count(); j++)
                         {
                             //if (j < 15)
                             //{
                                 dtn.ImportRow(dt.Rows[aa[j]]);
                             //}
                             //MessageBox.Show(aa[j].ToString());

                         }
                         int c = dtn.Rows.Count;
                         dgv_reportsettingreport.DataSource = dtn;
                        
                     }
                    
                     //MessageBox.Show("hello1");
                 };*/









               /* }
                else if(flag==1)
                {
                    int a = 0;
                    int cn = 0;
                    int cnn = 1;
                    int b = 1;
                    int count1 = 0;



                    // dgv_reportsettingreport.Refresh();
                    con = connget.Getcompanyconnection();


                    // string clm = dgv_rpt.Rows[drp].Cells[0].Value.ToString();

                    //string text = dgv_rpt.Rows[drp].Cells[1].Value.ToString();

                    dt.Clear();
                    dtn.Clear();
                    dt.Columns.Clear();
                    dtn.Columns.Clear();
                    dgv_reportsettingreport.DataSource = null;
                    dgv_reportsettingreport.Rows.Clear();
                    //string sqlquery = "SELECT ROW_NUMBER() OVER(ORDER BY (SELECT 1)) AS SNO" + query;
                    MessageBox.Show(query);
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    //SqlDataAdapter da = new SqlDataAdapter("select Did,Dfvoucherno,Dfdate from flview_datareport", con);





                    da.Fill(dt);



                    x = dt.Rows.Count;



                    //dc.SetOrdinal(0);
                   /* DataColumn dc = new DataColumn("serialNO");
                    dc.AutoIncrement = true;
                    dc.AutoIncrementSeed = 1;
                    dc.AutoIncrementStep = 1;
                    dc.DataType = typeof(Int32);
                    dt.Columns.Add(dc);
                    dt.Columns["serialNO"].SetOrdinal(0);



                    

                     dt.Columns.Add("serialNO", typeof(string));
                     dt.Columns["serialNO"].SetOrdinal(0);
                     for (int newcolcnt = 0; newcolcnt <x; newcolcnt++)
                     {
                         //newcolcnt + 1
                         dt.Rows[newcolcnt]["serialNO"] = (newcolcnt + 1);

                         //MessageBox.Show(dt.Rows[newcolcnt]["serialNO"].ToString());
                     }



                    dtn = dt.Clone();
                    // DataRow[] rows = dt.Select("Did< 15 ");

                    for (int i = 0; i < count; i++)
                    {
                        //var row = new DataGridViewRow();
                        dtn.ImportRow(dt.Rows[i]);


                    }



                    dgv_reportsettingreport.DataSource = dtn;
                    //dgv_reportsettingreport.DataSource = dt;
                    int cnt = dgv_reportsettingreport.Rows.Count;

                    if (x < count)
                    {
                        next.Enabled = false;
                        btn_end.Enabled = false;
                    }
                    else
                    {
                        next.Enabled = true;
                        btn_end.Enabled = true;
                    }

                    if (count == 26)
                    {
                        pre.Enabled = false;
                        btn_srt.Enabled = false;
                        //next.Enabled = true;
                    }


                }*/

                  

                con.Close();
                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }
        }
        
        public int nme()
        {
            int nm = x;
            return nm;
        }

        public DataTable AddAutoIncrementColumn()
        {
            DataTable dtab = new DataTable();
            try
            {

                DataColumn dc = new DataColumn("serialNO");
                dc.AutoIncrement = true;
                dc.AutoIncrementSeed = 1;
                dc.AutoIncrementStep = 1;
                dc.DataType = System.Type.GetType("System.Int32");
                dt.Columns.Add(dc);
                dt.Columns["serialNO"].SetOrdinal(0);
                return dtab;
            }
            catch
            {
                return dtab;
            }
        }

        public bool next(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, Label lbl_totapage,  DataGridView dgv_tot)
        {
            try
            {
                dgv_reportsettingreport.Columns[0].Width = 40;
                if (count < x)
                        {
                            nextindx.Clear();
                            pre.Enabled = true;
                            btn_srt.Enabled = true;
                            dtn.Clear();

                            tot = count + 26;
                            count = count;

                            for (int i = count; i < tot; count++)
                            {
                                //tot = b + b;
                                i = count;
                                nextindx.Add(i);
                              
                                if (nextindx.Count <= 26 && count < x)
                                {
                                    //var row = new DataGridViewRow();

                                    dtn.ImportRow(dt.Rows[i]);

                                    if (i == x - 1)
                                    {
                                        next.Enabled = false;
                                        btn_end.Enabled = false;
                                        //lbl_totapage.Show();
                                          dgv_tot.Show();
                                        int remainder = x % 26;

                                        int quotient = x / 26;

                                        if (remainder != 0)
                                        {
                                            // dgv_tot.Show();
                                            /*lbl_totapage.Text = (quotient + 1).ToString();


                                            int X = 10;
                                            int Y = 0;
                                            Label[] lblLeftUp = new Label[totamount.Count];
                                            int PointX = 100; //100 is the initial distance from the left border of the control
                                            for (int j = 0; j < lblLeftUp.Count(); j++)
                                            {
                                                lblLeftUp[j] = new Label();
                                                lblLeftUp[j].Location = new Point(X, Y);
                                                lblLeftUp[j].Text = Convert.ToString(totamount[j].ToString());
                                                lblLeftUp[j].TextAlign = ContentAlignment.MiddleCenter;
                                                pnl_tot.Controls.Add(lblLeftUp[j]);
                                                lblLeftUp[j].Visible = true;
                                                lblLeftUp[j].BackColor = Color.White;

                                                lblLeftUp[j].Size = new Size(100, 25);
                                                //PointX += lblLeftUp[i].Width;

                                                X = X + 105;
                                                pnl_tot.AutoScroll = false;
                                                pnl_tot.VerticalScroll.Enabled = false;
                                                pnl_tot.VerticalScroll.Visible = false;
                                                pnl_tot.HorizontalScroll.Maximum = 1000;
                                                pnl_tot.VerticalScroll.Maximum = 0;
                                                pnl_tot.AutoScroll = true;
                                            }*/

                                            decimal sum = 0;
                                            int toti = 1;
                                            int toc = totamount.Count;
                                            dgv_tot.DataSource = null;
                                            DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
                                            DataTable dataTable2 = dt.Copy();

                                            // insert in the desired place
                                            dataTable2.Clear();
                                            dataTable2.Columns.Remove("SNO");
                                            dataTable2.Columns.Add("Tot", typeof(string)).SetOrdinal(0);
                                            DataRow row2 = dataTable2.NewRow();
                                            //DataRow row3 = dataTable2.NewRow();
                                            dataTable2.Rows.Add(row2);
                                            //dataTable2.Rows.Add(row3);
                                            int nc = dataTable2.Columns.Count;


                                            int totrw = dataTable2.Rows.Count;

                                            dgv_tot.DataSource = dataTable2;




                                            // DataRow toInsert = dataTable2.NewRow();

                                            // insert in the desired place
                                            //dt.Rows.InsertAt(toInsert,0);
                                            // dgv_tot.Columns[0].Visible = false;
                                            // dgv_tot.Columns.Insert(0, dgvcoltypes);
                                            int nt = dataTable2.Rows.Count;

                                            for (int j = 0; j < dataTable2.Columns.Count; j++)
                                            {

                                                string stringAfterCharr = dataTable2.Columns[dataTable2.Columns[j].ToString()].DataType.ToString().Substring(dataTable2.Columns[dataTable2.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);


                                                //colname=dgv_rpt.Rows[i].Cells[1].Value.ToString();
                                                //string stringAfterChar = dt.Columns[dt.Columns[j].ToString()].DataType.ToString().Substring(dt.Columns[dt.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);
                                                if (stringAfterCharr != "Double")
                                                {
                                                    if (j == 0)
                                                    {
                                                        dgv_tot.Columns[0].Width = 40;
                                                        dgv_tot.Rows[0].Cells[j].Value = "Total";
                                                        //dataTable2.Rows[0][j] = "Totat";
                                                    }
                                                    else
                                                    {

                                                        //dgv_tot.Rows[0].Cells[j].Value = "";
                                                        //dataTable2.Rows[0][j] = "";
                                                    }
                                                    //dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                                                }

                                                if (stringAfterCharr == "Double")
                                                {
                                                    //string st = dgvcoltype[j].ToString();
                                                    string tott = totamount[toti];


                                                    int tocon = dgv_tot.Rows.Count;
                                                    //j = j + 1;
                                                    double tt = Convert.ToDouble(tott);
                                                    dgv_tot.Columns[j].DefaultCellStyle.Format = "N2";
                                                    dgv_tot.Rows[0].Cells[j].Value = tt;
                                                    dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


                                                    //dataTable2.Rows[0][j] = tot;
                                                    // j = j - 1;
                                                    if (toti < totamount.Count)
                                                    {
                                                        toti++;
                                                    }
                                                }
                                            }

                                            for (int z = 0; z < dgv_reportsettingreport.Columns.Count; z++)
                                            {
                                                if (z == 0)
                                                {

                                                    dgv_reportsettingreport.Columns[z].Width = 40;

                                                    dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;

                                                }
                                                else
                                                {
                                                    dgv_reportsettingreport.Columns[z].Width = 160;
                                                    dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;
                                                }

                                                //dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;


                                            }


                                        }
                                        else
                                        {
                                           /* lbl_totapage.Text = quotient.ToString();

                                            int X = 10;
                                            int Y = 0;
                                            Label[] lblLeftUp = new Label[totamount.Count];
                                            int PointX = 100; //100 is the initial distance from the left border of the control
                                            for (int k = 0; k < lblLeftUp.Count(); k++)
                                            {
                                                lblLeftUp[k] = new Label();
                                                lblLeftUp[k].Location = new Point(X, Y);
                                                lblLeftUp[k].Text = Convert.ToString(totamount[k].ToString());
                                                lblLeftUp[k].TextAlign = ContentAlignment.MiddleCenter;
                                                pnl_tot.Controls.Add(lblLeftUp[k]);
                                                lblLeftUp[k].Visible = true;
                                                lblLeftUp[k].BackColor = Color.White;
                                                lblLeftUp[k].Size = new Size(100, 25);
                                                //PointX += lblLeftUp[i].Width;

                                                X= X + 105;

                                                pnl_tot.AutoScroll = false;
                                                pnl_tot.VerticalScroll.Enabled = false;
                                                pnl_tot.VerticalScroll.Visible = false;
                                                pnl_tot.HorizontalScroll.Maximum = 1000;
                                                pnl_tot.VerticalScroll.Maximum = 0;
                                                pnl_tot.AutoScroll = true;
                                            }*/
                                             //dgv_tot.Show();


                                            decimal sum = 0;
                                            int toti = 1;
                                            int toc = totamount.Count;
                                            dgv_tot.DataSource = null;
                                            DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
                                            DataTable dataTable2 = dt.Copy();

                                            // insert in the desired place
                                            dataTable2.Clear();
                                            dataTable2.Columns.Remove("SNO");
                                            dataTable2.Columns.Add("Tot", typeof(string)).SetOrdinal(0);
                                            DataRow row2 = dataTable2.NewRow();
                                            //DataRow row3 = dataTable2.NewRow();
                                            dataTable2.Rows.Add(row2);
                                            //dataTable2.Rows.Add(row3);
                                            int nc = dataTable2.Columns.Count;


                                            int totrw = dataTable2.Rows.Count;

                                            dgv_tot.DataSource = dataTable2;




                                            // DataRow toInsert = dataTable2.NewRow();

                                            // insert in the desired place
                                            //dt.Rows.InsertAt(toInsert,0);
                                            // dgv_tot.Columns[0].Visible = false;
                                            // dgv_tot.Columns.Insert(0, dgvcoltypes);
                                            int nt = dataTable2.Rows.Count;

                                            for (int j = 0; j < dataTable2.Columns.Count; j++)
                                            {

                                                string stringAfterCharr = dataTable2.Columns[dataTable2.Columns[j].ToString()].DataType.ToString().Substring(dataTable2.Columns[dataTable2.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);


                                                //colname=dgv_rpt.Rows[i].Cells[1].Value.ToString();
                                                //string stringAfterChar = dt.Columns[dt.Columns[j].ToString()].DataType.ToString().Substring(dt.Columns[dt.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);
                                                if (stringAfterCharr != "Double")
                                                {
                                                    if (j == 0)
                                                    {
                                                        dgv_tot.Columns[0].Width = 40;
                                                        dgv_tot.Rows[0].Cells[j].Value = "Total";
                                                        //dataTable2.Rows[0][j] = "Totat";
                                                    }
                                                    else
                                                    {

                                                        //dgv_tot.Rows[0].Cells[j].Value = "";
                                                        //dataTable2.Rows[0][j] = "";
                                                    }
                                                    //dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                                                }

                                                if (stringAfterCharr == "Double")
                                                {
                                                    //string st = dgvcoltype[j].ToString();
                                                    string tott = totamount[toti];


                                                    int tocon = dgv_tot.Rows.Count;
                                                    //j = j + 1;
                                                    double tt = Convert.ToDouble(tott);
                                                    dgv_tot.Columns[j].DefaultCellStyle.Format = "N2";
                                                    dgv_tot.Rows[0].Cells[j].Value = tt;
                                                    dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


                                                    //dataTable2.Rows[0][j] = tot;
                                                    // j = j - 1;
                                                    if (toti < totamount.Count)
                                                    {
                                                        toti++;
                                                    }
                                                }
                                            }



                                          


                                        }

                                    }
                                    
                                }
                                else
                                {
                                    break;
                                }
                                //dgv_reportsettingreport.Rows.Add(i);
                                //dgv_reportsettingreport.Rows[i].Cells["Did"].Value;
                                //b = b++;

                            }

                    

                            dgv_reportsettingreport.DataSource = dtn;
                            int c = dgv_reportsettingreport.Columns.Count;

                            /*for (int j = 0; j < dattype.Count; j++)
                            {
                                if (dattype[j].ToString() == "Double")
                                {
                                    if (j == dattype.Count - 1)
                                    {
                                        dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                        j = j + 1;
                                        dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                                    }
                                    else
                                    {
                                        dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                    }
                                }
                            }*/

                            for (int j = 0; j < dattype.Count; j++)
                            {

                                // MessageBox.Show(dgvdttype[j].ToString());

                                if (dattype[j].ToString() == "Double")
                                {
                                    //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                    //if (j == dgvdttype.Count )
                                    //{
                                    //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                    j = j + 1;
                                    dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                                    // }
                                    // else
                                    //{
                                    //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                    //}

                                    dgv_reportsettingreport.Columns[j].DefaultCellStyle.Format = "N2";
                                    j = j - 1;
                                }
                                /*else
                                     {
                                         j = j + 1;
                                         dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;



                                         j = j - 1;
                                     }*/

                            }

                            


                        }


                    
                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }
        public bool start(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, string query, Label lbl_totapage,  DataGridView dgv_tot)
        {
            try
            {
                int a = 0;
                int cn = 0;
                int cnn = 1;
                int b = 1;
                int count1 = 0;
                count = 26;


                // dgv_reportsettingreport.Refresh();
              //  con = connget.Getcompanyconnection();


                // string clm = dgv_rpt.Rows[drp].Cells[0].Value.ToString();

                //string text = dgv_rpt.Rows[drp].Cells[1].Value.ToString();

                //dt.Clear();
                dtn.Clear();
                //dt.Columns.Clear();
                dtn.Columns.Clear();

               // SqlDataAdapter da = new SqlDataAdapter(query, con);
                //SqlDataAdapter da = new SqlDataAdapter("select Did,Dfvoucherno,Dfdate from flview_datareport", con);
               // da.Fill(dt);
               
                /*next.Enabled = true;
                pre.Enabled = false;
                count = 22;
                if (count < x)
                {
                    nextindx.Clear();
                    
                    dtn.Clear();

                   // tot = count + 22;
                   // count = count;

                    for (int i = 0; i < tot; i++)
                    {
                        //tot = b + b;
                       // i = count;
                        nextindx.Add(i);

                        if (nextindx.Count <= 22 && i<=count )
                        {
                            //var row = new DataGridViewRow();

                            dtn.ImportRow(dt.Rows[i]);

                            

                        }
                        else
                        {
                            break;
                        }
                        //dgv_reportsettingreport.Rows.Add(i);
                        //dgv_reportsettingreport.Rows[i].Cells["Did"].Value;
                        //b = b++;

                    }



                    dgv_reportsettingreport.DataSource = dtn;



                }*/

               /* DataColumn dc = new DataColumn("serialNO");
                //dc.SetOrdinal(0);

                dc.AutoIncrement = true;
                dc.AutoIncrementSeed = 1;
                dc.AutoIncrementStep = 1;
                dc.DataType = typeof(Int32);
                dt.Columns.Add(dc);
                dt.Columns["serialNO"].SetOrdinal(0);*/

                x = dt.Rows.Count;



                dtn = dt.Clone();
                // DataRow[] rows = dt.Select("Did< 15 ");

                

                for (int i = 0; i < count; i++)
                {
                    //var row = new DataGridViewRow();
                   

                    dtn.ImportRow(dt.Rows[i]);

                   


                }

                

                dgv_reportsettingreport.DataSource = dtn;

                for (int z = 0; z < dgv_reportsettingreport.Columns.Count; z++)
                {
                    if (z == 0)
                    {

                        dgv_reportsettingreport.Columns[z].Width = 40;

                        //dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;

                    }
                    else
                    {
                        dgv_reportsettingreport.Columns[z].Width = 160;
                        dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;
                    }

                }
                //dgv_reportsettingreport.Columns[0].Width = 40;
                int c = dgv_reportsettingreport.Columns.Count;

                /*for (int j = 0; j < dattype.Count; j++)
                {
                    if (dattype[j].ToString() == "Double")
                    {
                        if (j == dattype.Count - 1)
                        {
                            dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            j = j + 1;
                            dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                        }
                        else
                        {
                            dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                    }
                }*/
                for (int j = 0; j < dattype.Count; j++)
                {

                    // MessageBox.Show(dgvdttype[j].ToString());

                    if (dattype[j].ToString() == "Double")
                    {
                        //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        //if (j == dgvdttype.Count )
                        //{
                        //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        j = j + 1;
                        dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgv_reportsettingreport.Columns[j].DefaultCellStyle.Format = "N2";
                        // }
                        // else
                        //{
                        //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        //}
                        j = j - 1;
                    }
                   /* else
                                     {
                                         j = j + 1;
                                         dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;



                                         j = j - 1;
                                     }*/


                }
                //dgv_reportsettingreport.DataSource = dt;
                int cnt = dgv_reportsettingreport.Rows.Count;

                if (x < count)
                {
                    next.Enabled = false;
                    btn_end.Enabled = false;
                    //lbl_totapage.Show();
                    dgv_tot.Show();
                }
                else
                {
                    next.Enabled = true;
                    btn_end.Enabled = true;
                    //lbl_totapage.Hide();
                    dgv_tot.Show();
                }

                if (count == 26)
                {
                    pre.Enabled = false;
                    //next.Enabled = true;
                    btn_srt.Enabled = false;
                    lbl_totapage.Hide();
                    dgv_tot.Hide();
                }
              

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }





        public bool prev(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, Label lbl_totapage,  DataGridView dgv_tot)
        {
            int number_of_rows;
            int selected_row;

            try
            {
                dgv_reportsettingreport.Columns[0].Width = 40;
                next.Enabled = true;
                btn_end.Enabled = true;
                dgv_tot.Hide();
                if (count > 0)
                {
                    int nt = dtn.Rows.Count;
                    //dtn.Clear();
                    //count = tot;
                    //int nt = dtn.Rows.Count;

                    indx.Clear();
                    if (nt == 26)
                    {
                        tot = count - 26;
                        dtn.Clear();
                        int cou = count - 26;
                        count = cou;
                    }
                    else
                    {
                        if(num !=0)
                        {
                            nt = num;
                            count = x;
                        }
                        tot = count - nt;
                        dtn.Clear();
                        int cou = count - nt;
                        count = cou;
                    }


                    tot = tot - 1;
                    for (int i = tot; i <= count; tot--)
                    {
                        //tot = b + b;

                        i = tot;

                        if (indx.Count < 26 && i >= 0)
                        {
                            //var row = new DataGridViewRow();
                            indx.Add(i);



                            if (i == 0)
                            {
                                pre.Enabled = false;
                                btn_srt.Enabled = false;
                                //lbl_totapage.Hide();
                               
                              
                            }

                            // aa = indx.ToArray();
                            //dtn.ImportRow(dt.Rows[i]);


                        }
                        else
                        {

                            break;
                        }
                        //dgv_reportsettingreport.Rows.Add(i);
                        //dgv_reportsettingreport.Rows[i].Cells["Did"].Value;
                        //b = b++;

                    }
                    indx.Sort();
                    aa = indx.ToArray();
                    for (int j = 0; j < aa.Count(); j++)
                    {
                        //if (j < 15)
                        //{
                        dtn.ImportRow(dt.Rows[aa[j]]);
                        //}
                        //MessageBox.Show(aa[j].ToString());

                    }
                    int c = dtn.Rows.Count;
                    dgv_reportsettingreport.DataSource = dtn;

                    int cn = dgv_reportsettingreport.Columns.Count;

                    /*for (int j = 0; j < dattype.Count; j++)
                    {
                        if (dattype[j].ToString() == "Double")
                        {
                            if (j == dattype.Count - 1)
                            {
                                dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                j = j + 1;
                                dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                            }
                            else
                            {
                                dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                        }
                    }*/
                    for (int j = 0; j < dattype.Count; j++)
                    {

                        // MessageBox.Show(dgvdttype[j].ToString());

                        if (dattype[j].ToString() == "Double")
                        {
                            //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            //if (j == dgvdttype.Count )
                            //{
                            //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            j = j + 1;
                            dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            dgv_reportsettingreport.Columns[j].DefaultCellStyle.Format = "N2";
                            // }
                            // else
                            //{
                            //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            //}
                            j = j - 1;
                        }
                       /* else
                                     {
                                         j = j + 1;
                                         dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;



                                         j = j - 1;
                                     }*/


                    }

                }


                con.Close();
                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

        public void str()
    {
     
        int num=x  % 26;

            //dgv_reportsettingreport.DataSource = dtn;


   
        
        
    }
        private void CalculateTotalPages()
        {
            int remainder = x % 26;

            int quotient = x / 26;

            if (remainder != 0)
            {
                 totalpages = quotient + 1;
            }
            else
            {
                 totalpages = quotient;
            }

        }
        public bool end(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, Label lbl_totapage,  DataGridView dgv_tot)
                {
           
                int number_of_rows;
                int selected_row;

                try
                {

                    pre.Enabled = true;
                    next.Enabled = false;
                    //lbl_totapage.Show();
                    dgv_tot.Show();
                    btn_srt.Enabled = true;
                    dtn.Clear();
                    indx.Clear();
                    dgv_reportsettingreport.Columns[0].Width = 40;
                   /* if (count > 0)
                    {
                        int nt = dtn.Rows.Count;
                        //dtn.Clear();
                        //count = tot;
                        //int nt = dtn.Rows.Count;

                        indx.Clear();
                        if (nt == 22)
                        {
                            tot = count - 22;
                            dtn.Clear();
                            int cou = count - 22;
                            count = cou;
                        }
                        else
                        {
                            tot = count - nt;
                            dtn.Clear();
                            int cou = count - nt;
                            count = cou;
                        }*/
                     num=x%26;

                        int totnum = x;
                        for (int i = totnum; i <= x; totnum--)
                        {
                            //tot = b + b;

                            i = totnum;

                            if (indx.Count <= num && i >= 0)
                            {
                                //var row = new DataGridViewRow();
                                indx.Add(i);

                                if (i == x - 1)
                                {
                                    btn_end.Enabled = false;

                                    int remainder = x % 26;

                                    int quotient = x / 26;
                                    /*int fulrow = x;
                                    List<int> dum=new List<int>();
                                    int o = 1;
                                    for (int p = 0; p <= x;p-- )
                                    {
                                       
                                        p = fulrow;
                                        if (o <= remainder && p >= 0)
                                        {
                                            dum.Add(p);
                                              o++;
                                        }
                                    }

                                    DataTable wid = new DataTable();
                                    for (int p = 0; p < dum.Count; p++)
                                    {
                                        wid.ImportRow(dt.Rows[aa[p]]);
                                    }

                                    for (int q = 0; q < wid.Columns.Count; q++)
                                    {
                                        dgv_tot.Columns[q].Width = wid.Columns[q].MaxLength;
                                    }*/

                                        if (remainder != 0)
                                        {
                                            lbl_totapage.Text = (quotient + 1).ToString();

                                            // int X = 1367;
                                            //int Y = 37;
                                            int Labcnt = 5;
                                            Label[] lblLeftUp = new Label[totamount.Count];
                                            //pnl_tot.Refresh();
                                            int PointX = 100; //100 is the initial distance from the left border of the control
                                            int X = 10;
                                            int Y = 0;

                                            // dgv_tot.Show();
                                            /*for (int j = 0; j < lblLeftUp.Count(); j++)
                                            {

                                                lblLeftUp[j] = new Label();
                                                lblLeftUp[j].Name = "label" + j.ToString();
                                            
                                                pnl_tot.Controls.Add(lblLeftUp[j]);
                                                lblLeftUp[j].Location = new Point(X, Y);
                                                lblLeftUp[j].TextAlign = ContentAlignment.MiddleCenter;
                                                lblLeftUp[j].Text = totamount[j].ToString();

                                                //MessageBox.Show(lblLeftUp[j].Name + lblLeftUp[j].ToString());
                                               // MessageBox.Show(lblLeftUp[j].Location.ToString());
                                                lblLeftUp[j].Visible = true;
                                                lblLeftUp[j].BackColor = Color.White;
                                                //lblLeftUp[j].AutoSize = false;
                                                lblLeftUp[j].Size = new Size(100, 25);
                                                X = X + 105;
                                                //PointX += lblLeftUp[i].Width;

                                                pnl_tot.AutoScroll = false;
                                                pnl_tot.VerticalScroll.Enabled = false;
                                                pnl_tot.VerticalScroll.Visible = false;
                                                pnl_tot.HorizontalScroll.Maximum = 1000;
                                                pnl_tot.VerticalScroll.Maximum = 0;
                                                pnl_tot.AutoScroll = true;

                                                 //X += 1;
                                            

                                          

                                            }*/
                                            decimal sum = 0;
                                            int toti = 1;
                                            int toc = totamount.Count;
                                            dgv_tot.DataSource = null;




                                            DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
                                            DataTable dataTable2 = dt.Copy();

                                            // insert in the desired place
                                            dataTable2.Clear();
                                            dataTable2.Columns.Remove("SNO");
                                            dataTable2.Columns.Add("Tot", typeof(string)).SetOrdinal(0);
                                            DataRow row2 = dataTable2.NewRow();
                                            // DataRow row3 = dataTable2.NewRow();
                                            dataTable2.Rows.Add(row2);
                                            // dataTable2.Rows.Add(row3);
                                            int nc = dataTable2.Columns.Count;


                                            int totrw = dataTable2.Rows.Count;






                                            // DataRow toInsert = dataTable2.NewRow();

                                            // insert in the desired place
                                            //dt.Rows.InsertAt(toInsert,0);
                                            //dgv_tot.Columns[0].Visible = false;
                                            // dgv_tot.Columns.Insert(0, dgvcoltypes);
                                            int nt = dataTable2.Rows.Count;
                                            dgv_tot.DataSource = dataTable2;
                                            int dgc = dgv_tot.Rows.Count;
                                            for (int j = 0; j < dataTable2.Columns.Count; j++)
                                            {

                                                string stringAfterCharr = dataTable2.Columns[dataTable2.Columns[j].ToString()].DataType.ToString().Substring(dataTable2.Columns[dataTable2.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);


                                                //colname=dgv_rpt.Rows[i].Cells[1].Value.ToString();
                                                //string stringAfterChar = dt.Columns[dt.Columns[j].ToString()].DataType.ToString().Substring(dt.Columns[dt.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);
                                                if (stringAfterCharr != "Double")
                                                {
                                                    if (j == 0)
                                                    {
                                                        dgv_tot.Columns[0].Width = 40;
                                                        dgv_tot.Rows[0].Cells[j].Value = "Total";
                                                        dgv_tot.DefaultCellStyle.Font = new Font("Arial", 8, FontStyle.Bold);
                                                        // dataTable2.Rows[nt-1][j] = "Totat";

                                                    }
                                                    else
                                                    {

                                                        //dgv_tot.Columns[j].Width = dgv_reportsettingreport.Columns[j].Width;
                                                        //dgv_tot.Rows[0].Cells[j].Value = "";
                                                        //dataTable2.Rows[0][j] = "";
                                                    }
                                                    //dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                                                }

                                                if (stringAfterCharr == "Double")
                                                {
                                                    //string st = dgvcoltype[j].ToString();
                                                    //toti.ToString("0.00");
                                                    string tot = totamount[toti];
                                                    int wdh = dgv_reportsettingreport.Columns[j].Width;
                                                    string n = dgv_reportsettingreport.Columns[j].Name;

                                                    // dgv_tot.Columns[j].Width = dgv_reportsettingreport.Columns[j].Width;
                                                    int tocon = dgv_tot.Rows.Count;
                                                    //j = j + 1;

                                                    double tt = Convert.ToDouble(tot);
                                                    dgv_tot.Columns[j].DefaultCellStyle.Format = "N2";
                                                    dgv_tot.Rows[0].Cells[j].Value = tt;
                                                    dgv_tot.DefaultCellStyle.Font = new Font("Arial", 8, FontStyle.Bold);
                                                    dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


                                                    //dataTable2.Rows[nt - 1][j] = tot;
                                                    // j = j - 1;
                                                    if (toti < totamount.Count)
                                                    {
                                                        toti++;
                                                    }
                                                }
                                            }
                                            // int nt = dataTable2.Rows.Count;
                                            //dgv_tot.DataSource = dataTable2;
                                            //  int nRowIndex = dgv_tot.Rows.Count - 1;

                                            // dgv_tot.Rows[nRowIndex].Selected = true;
                                            //if(dgv_tot.Rows[dgv_tot.Rows.Count - 1].Selected = true;

                                            //dgv_tot.Enabled = true;

                                            //dgv_tot.Enabled = false;




                                           /* for (int z = 0; z < dgv_reportsettingreport.Columns.Count; z++)
                                            {
                                                if (z == 3)
                                                {


                                                    dgv_reportsettingreport.Columns[z].Width = 350;
                                                   
                                                    dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;
                                                }
                                                else
                                                {
                                                    dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;
                                                }
                                            }*/

                                            for (int z = 0; z < dgv_reportsettingreport.Columns.Count; z++)
                                            {
                                                if (z == 0)
                                                {
                                                  
                                                    dgv_reportsettingreport.Columns[z].Width = 40;

                                                    dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;
                                                    
                                                }
                                                else
                                                {
                                                    //dgv_reportsettingreport.Columns[z].Width = 160;
                                                    dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;
                                                }

                                               // dgv_tot.Columns[z].Width = dgv_reportsettingreport.Columns[z].Width;

                                                
                                            }




                                        }
                                        else
                                        {
                                            //dgv_tot.Show();
                                            /*lbl_totapage.Text = quotient.ToString();

                                            int X = 10;
                                            int Y = 0;
                                            Label[] lblLeftUp = new Label[totamount.Count];
                                            int PointX = 100; //100 is the initial distance from the left border of the control
                                            for (int k = 0; k < lblLeftUp.Count(); k++)
                                            {
                                                lblLeftUp[k] = new Label();
                                                lblLeftUp[k].Location = new Point(X, Y);
                                                lblLeftUp[k].Text = Convert.ToString(totamount[k].ToString());

                                                pnl_tot.Controls.Add(lblLeftUp[k]);
                                                lblLeftUp[k].Visible = true;
                                                lblLeftUp[k].BackColor = Color.White;
                                                lblLeftUp[k].Size = new Size(100, 25);
                                                //PointX += lblLeftUp[i].Width;

                                                X = X + 105;

                                                pnl_tot.AutoScroll = false;
                                                pnl_tot.VerticalScroll.Enabled = false;
                                                pnl_tot.VerticalScroll.Visible = false;
                                                pnl_tot.HorizontalScroll.Maximum = 1000;
                                                pnl_tot.VerticalScroll.Maximum = 0;
                                                pnl_tot.AutoScroll = true;
                                            }*/

                                            decimal sum = 0;
                                            int toti = 1;
                                            int toc = totamount.Count;
                                            dgv_tot.DataSource = null;
                                            DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
                                            DataTable dataTable2 = dt.Copy();

                                            // insert in the desired place
                                            dataTable2.Clear();
                                            dataTable2.Columns.Remove("SNO");
                                            dataTable2.Columns.Add("Tot", typeof(string)).SetOrdinal(0);
                                            DataRow row2 = dataTable2.NewRow();
                                            //DataRow row3 = dataTable2.NewRow();
                                            dataTable2.Rows.Add(row2);
                                            //dataTable2.Rows.Add(row3);
                                            int nc = dataTable2.Columns.Count;


                                            int totrw = dataTable2.Rows.Count;

                                            dgv_tot.DataSource = dataTable2;




                                            // DataRow toInsert = dataTable2.NewRow();

                                            // insert in the desired place
                                            //dt.Rows.InsertAt(toInsert,0);
                                            // dgv_tot.Columns[0].Visible = false;
                                            // dgv_tot.Columns.Insert(0, dgvcoltypes);
                                            int nt = dataTable2.Rows.Count;

                                            for (int j = 0; j < dataTable2.Columns.Count; j++)
                                            {

                                                string stringAfterCharr = dataTable2.Columns[dataTable2.Columns[j].ToString()].DataType.ToString().Substring(dataTable2.Columns[dataTable2.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);


                                                //colname=dgv_rpt.Rows[i].Cells[1].Value.ToString();
                                                //string stringAfterChar = dt.Columns[dt.Columns[j].ToString()].DataType.ToString().Substring(dt.Columns[dt.Columns[j].ToString()].DataType.ToString().IndexOf(".") + 1);
                                                if (stringAfterCharr != "Double")
                                                {
                                                    if (j == 0)
                                                    {
                                                        dgv_tot.Columns[0].Width = 40;
                                                        dgv_tot.Rows[0].Cells[j].Value = "Total";
                                                        //dataTable2.Rows[0][j] = "Totat";
                                                    }
                                                    else
                                                    {

                                                        //dgv_tot.Rows[0].Cells[j].Value = "";
                                                        //dataTable2.Rows[0][j] = "";
                                                    }
                                                    //dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                                                }

                                                if (stringAfterCharr == "Double")
                                                {
                                                    //string st = dgvcoltype[j].ToString();
                                                    string tot = totamount[toti];


                                                    int tocon = dgv_tot.Rows.Count;
                                                    //j = j + 1;
                                                    double tt = Convert.ToDouble(tot);
                                                    dgv_tot.Columns[j].DefaultCellStyle.Format = "N2";
                                                    dgv_tot.Rows[0].Cells[j].Value = tt;
                                                    dgv_tot.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


                                                    //dataTable2.Rows[0][j] = tot;
                                                    // j = j - 1;
                                                    if (toti < totamount.Count)
                                                    {
                                                        toti++;
                                                    }
                                                }
                                            }


                                        }
                                    //lbl_totapage.Show();
                                }


                                
                                // aa = indx.ToArray();
                                //dtn.ImportRow(dt.Rows[i]);


                            }
                            else
                            {

                                break;
                            }
                            //dgv_reportsettingreport.Rows.Add(i);
                            //dgv_reportsettingreport.Rows[i].Cells["Did"].Value;
                            //b = b++;

                        }
                        indx.Sort();
                        aa = indx.ToArray();
                      


                            for (int j = 0; j < aa.Count(); j++)
                            {
                                //if (j < 15)
                                //{
                                dtn.ImportRow(dt.Rows[aa[j]]);
                                //}
                                //MessageBox.Show(aa[j].ToString());



                            }
                        int c = dtn.Rows.Count;

                     


                        dgv_reportsettingreport.DataSource = dtn;


                        int cn = dgv_reportsettingreport.Columns.Count;

                        /*for (int j = 0; j < dattype.Count; j++)
                        {
                            if (dattype[j].ToString() == "Double")
                            {
                                if (j == dattype.Count - 1)
                                {
                                    dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                    j = j + 1;
                                    dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                                }
                                else
                                {
                                    dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                }
                            }
                        }*/
                       

                        for (int j = 0; j < dattype.Count; j++)
                        {

                            // MessageBox.Show(dgvdttype[j].ToString());

                            if (dattype[j].ToString() == "Double")
                            {
                                //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                //if (j == dgvdttype.Count )
                                //{
                                //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                j = j + 1;
                                dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                dgv_reportsettingreport.Columns[j].DefaultCellStyle.Format = "N2";
                                // }
                                // else
                                //{
                                //this.dgv_repsetting.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                                //}
                                j = j - 1;
                            }
                            /*else
                                     {
                                         j = j + 1;
                                         dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;



                                         j = j - 1;
                                     }*/

                        }




                        

                     


                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

        public DataTable dtfmt(DataGridView dgv_reportsettingreport, Button next, Button pre, Button btn_srt, Button btn_end, string query, int flag, Label lbl_totapage, DataGridView dgv_tot)
                {

                    //String sqlqry = "SELECT ROW_NUMBER() OVER(ORDER BY (SELECT 1)) AS SNO" + query;
            qry = query;
            DateTime dtime = new DateTime();
            DateTime dtime2 = new DateTime();
           
            //int index = dgv_reportsettingreport.CurrentRow.Index;
           
            try
            {
              
               
                count = 26;



                dgv_reportsettingreport.DataSource = null;
                dgv_reportsettingreport.Rows.Clear();

                //dt.Reset();
               // dtn.Reset();
                dt.Rows.Clear();
                dtn.Rows.Clear();
               // dt.Columns.Clear();
                //dtn.Columns.Clear();
              //  dt.Columns.Clear();
               // dtn.Columns.Clear();
                //dtn.Clear();
                int coc = dt.Columns.Count;
                con = connget.Getcompanyconnection();
                SqlDataAdapter das = new SqlDataAdapter(query, con);

                //  SqlDataAdapter das = new SqlDataAdapter("select Did,Dfvoucherno,Dfdate from flview_datareport where convert(date,Dfdate,103)>='" + dtime + "' and convert(date,Dfdate,103)<='" + dtime2 + "' ", con);
               // MessageBox.Show(query);
                das.Fill(dt);
               
              // CONVERT(VARCHAR(10),fl_data.fdate,105)
                  //MessageBox.Show(fdate.ToString());
                
                
                int a = dt.Rows.Count;
                x = a;
              
                   


                for (int i = 0; i < count; i++)
                {
                    //var row = new DataGridViewRow();
                    if (i < a)
                    {

                       

                        dtn.ImportRow(dt.Rows[i]);
                     
                    }
                   


                }
                //dgv_reportsettingreport.Refresh();
                
                dgv_reportsettingreport.DataSource = dtn;
                dgv_reportsettingreport.Columns[0].Width = 40;
                
                /*int colc = dgv_reportsettingreport.Columns.Count; 
                 for(int j=0;j<colc;j++)
                {
                    if(dgv_reportsettingreport.Columns[j]==null)
                    {
                        dgv_reportsettingreport.Columns.RemoveAt(j);
                    }
                }
                 * 
                 int coc = dgv_reportsettingreport.Columns.Count; */
               // int ax = dgv_reportsettingreport.Columns.Count;

               /* int sno = 1;

                    //int axx = dgv_reportsettingreport.Rows.Count;
                    string columnName = "columnName";
                    string headerText = "SNo";
                    if (dgv_reportsettingreport.Columns.Contains(columnName))
                        dgv_reportsettingreport.Columns.Remove(columnName);
                    {
                        dgv_reportsettingreport.Columns.Add(columnName, headerText);
                    }
                    dgv_reportsettingreport.Columns[columnName].DisplayIndex = 0;

                    foreach (DataGridViewRow row in dgv_reportsettingreport.Rows)
                        row.Cells[columnName].Value = sno++;*/


              /*  int c = dgv_reportsettingreport.Columns.Count;
              
                for (int j = 0; j < dattype.Count; j++)
                {
                    if (dattype[j].ToString() == "Double")
                    {
                        if (j == dattype.Count - 1)
                        {
                            dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            j = j + 1;
                            dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                        }
                        else
                        {
                            dgv_reportsettingreport.Columns[j].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                    }
                }*/
                   

                        if (x < count)
                        {
                            next.Enabled = false;
                            btn_end.Enabled = false;
                            pre.Enabled = false;
                            btn_srt.Enabled = false;
                            //lbl_totapage.Show();
                            dgv_tot.Show();

                        }
                        else
                        {
                            next.Enabled = true;
                            btn_srt.Enabled = true;
                            btn_end.Enabled = true;
                            pre.Enabled = true;
                            //lbl_totapage.Hide();
                            dgv_tot.Hide();
                        }
                         if (count == 26)
                         {
                             pre.Enabled = false;
                             btn_srt.Enabled = false;
                             //next.Enabled = true;
                         }
               // x = a;
                   
         /*  if(a<22)
           {
               next.Enabled = false;
               pre.Enabled = false;
           }
           else
           {
               next.Enabled = true;
               pre.Enabled = true;
           }*/
                        
                          
                      cmd.ExecuteNonQuery();
                      con.Close();
                      return dtn;
                  }

                  catch (Exception E)
                  {
                      con.Close();

                      return dtn;

                  }
              }

              public DataTable dtpart()
              {
                  try
                  {
                      int a = dtn.Rows.Count;
                      return dtn;
                  }
                  catch
                  {
                      return dtn;
                  }
              }
              public DataTable dtfull()
              {
                  try
                  {
                      int a = dt.Rows.Count;
                      return dt;
                  }
                  catch
                  {
                      return dt;
                  }
              }
       
              public DataTable tablecol()
              {
                  DataTable dt1 = new DataTable();
                  try
                  {
                      con = connget.Getcompanyconnection();
                      SqlDataAdapter da = new SqlDataAdapter("select * from flview_datareport", con);

              
                      da.Fill(dt1);
                      return dt1;
                  }
                  catch
                  {
                      return dt1;
                  }
              }




         public List<string> getcolumnname(DataGridView dgv_rpt,string voucerflg)
              {
                  dattype.Clear();
                  DataTable dtab = new DataTable();
                  DataTable dt1 = new DataTable();
                  dt1.Clear();
                  dtab.Clear();
                  dgv_rpt.DataSource = null;
                  dgv_rpt.Rows.Clear();
                  dgv_rpt.Columns.Clear();
                  int r1 = dtab.Columns.Count;
                  int r2 = dgv_rpt.Columns.Count;
                  int r3 = dt1.Rows.Count;
                  listacolmn.Clear();
                  listfirscol.Clear();
                  int r4 = dgv_rpt.Rows.Count;
                  //List<string> listfirscol = new List<string>();
                List<string> coltype = new List<string>();
                  //string command = "";
                  DataGridViewComboBoxCell cbc = new DataGridViewComboBoxCell();
                 //DataGridViewComboBoxCell coltype = new DataGridViewComboBoxCell();
                 DataGridViewComboBoxColumn column = new DataGridViewComboBoxColumn();
                  DataGridViewComboBoxColumn column2 = new DataGridViewComboBoxColumn();
                  DataGridViewTextBoxColumn exacol = new DataGridViewTextBoxColumn();
                  DataGridViewComboBoxColumn column3 = new DataGridViewComboBoxColumn();
                  DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
                  listfirscol.Add("");
                  try
                  {
                      string qu = "with cte as(select *from flview_datareport inner join fl_customheader"+voucerflg+" on flview_datareport.fhid=fl_customheader"+voucerflg+".fcustomid inner join fl_extrabody"+voucerflg+" on flview_datareport.fbid=fl_extrabody"+voucerflg+".feid) select * from cte";

                      //MessageBox.Show(qu);
                      con = connget.Getcompanyconnection();
                      SqlDataAdapter da = new SqlDataAdapter(qu, con);

                     
                      da.Fill(dt1);
                      int cnt = dt.Columns.Count;
              
                     // cbc.Items.Add("item 1");
                      cbc.Items.Add("");
                      for (int j = 0; j < dt1.Columns.Count; j++)
                          {
                              //listacolumnas.Add(dt1.Columns[0].ColumnName);

                              if (dt1.Columns[j].ColumnName != "fbid" && dt1.Columns[j].ColumnName != "fcostcenter" && dt1.Columns[j].ColumnName != "fwarehouse" && dt1.Columns[j].ColumnName != "fprodid" && dt1.Columns[j].ColumnName != "fdebitacc" && dt1.Columns[j].ColumnName != "fcreditacc"  && dt1.Columns[j].ColumnName != "fvchindex" && dt1.Columns[j].ColumnName != "ffinid" && dt1.Columns[j].ColumnName != "fhid" && dt1.Columns[j].ColumnName != "fcustomid" && dt1.Columns[j].ColumnName != "feid")
                    
                    
                          {
                       

                              if (dt1.Columns[j].ColumnName != "" || dt1.Columns[j].DataType.ToString() != "")
                              {
                                  string stringAfterChar = dt1.Columns[j].DataType.ToString().Substring(dt1.Columns[j].DataType.ToString().IndexOf(".") + 1);
                                  string dttypeint = dt1.Columns[j].ColumnName + "(" + stringAfterChar+")";
                                  //cbc.Items.Add(dttypeint);
                                 // dgvcoltype.Add(dt1.Columns[j].DataType.ToString())
                                  listacolmn.Add(dttypeint);
                                  listfirscol.Add(dt1.Columns[j].ColumnName);
                                  cbc.Items.Add(dt1.Columns[j].ColumnName);
                                 // dgvcoltype.Add(stringAfterChar);

                                
                                
                               
                              }
                      
                               // cbc.Items.Add(dt1.Columns[j].ColumnName);
                            }
                     

                         // }
                          }

                     


                       
                      

                      /*for (int i = 0; i < listfirscol.Count;i++ )
                      {
                          dgv_rpt.Rows[i].Cells[0].Value = listfirscol[i].ToString();
                          dgv_rpt.Rows[i].Cells[1].Value = listfirscol[i].ToString();
                      }*/
                      //coltype.Add("");
                       coltype.Add("sum");
                       coltype.Add("min");
                       coltype.Add("max");

                       int c = coltype.Count;


                    

                     // int cou = dgv_rpt.Rows.Count-1;





                      
                      

                      con = connget.Getcompanyconnection();
                      SqlDataAdapter dgvcm = new SqlDataAdapter("select  freportcolumn,fnametext as NameText,fcolumntype,fflg,freportid from fl_report3000 where fflg="+voucerflg+" order by freportid", con);

                     
                      dgvcm.Fill(dtab);
                     
                      dgv_rpt.DataSource = dtab;
                      int n = dtab.Rows.Count;

                      column.DataSource = listfirscol;
                      column2.DataSource = coltype;
                      column3.DataSource = listacolmn;
                      column.HeaderText = "ReportColumn";
                      column2.HeaderText = "ColumnType";
                      //cmbCol.Name = "myComboColumn";
                      //cmbCol.Items.Add("True");
                      exacol.HeaderText = "exactcol";
                      column3.HeaderText = "datatpecol";
                    
                      
                     // dgv_rpt.Columns.Add(column);
                      //dgv_rpt.Columns.Add(column2);

                      dgv_rpt.Columns.Insert(1, column);
                    //  dgv_rpt.Columns[2].HeaderText = "NameText";
                      dgv_rpt.Columns.Insert(3, column2);
                      dgv_rpt.Columns.Insert(6, column3);
                      dgv_rpt.Columns.Insert(7, dgvcoltypes);
                      dgvcoltypes.HeaderText = "Total";
                      //dgv_rpt.Columns[4].HeaderText = "Flag";
                      dgv_rpt.Columns["fcolumntype"].Visible = false;
                      dgv_rpt.Columns[6].Visible = false;
                      dgv_rpt.Columns[5].Visible = false;
                      dgv_rpt.Columns[7].Visible = false;
                      dgv_rpt.Columns[8].Visible = false;
                     
                     // dgv_rpt.Columns.Insert(6, exacol);
                      //dgv_rpt.Columns["exactcol"].Visible = false;
                      /*dgv_rpt.Columns["freportcolumn"].Visible = false;
                      dgv_rpt.Columns["fcolumntype"].Visible = false;

                      dgv_rpt.Columns.Insert(1, column);


                      dgv_rpt.Columns["freportcol"].DisplayIndex = 1;
                      dgv_rpt.Columns["fcolumtype"].DisplayIndex = 3;*/


                      /*foreach (DataGridViewRow row in dgv_rpt.Rows)
                      {
                          //row.Cells["freportcol"].Value = row.Cells["freportcolumn"].Value;
                          row.Cells["freportcol"].Value = row.Cells["freportcolumn"].Value;
                          row.Cells["fcolumtype"].Value = row.Cells["fcolumntype"].Value;
                      }*/

                     
                    
                     // dgv_rpt.Rows[0].Cells[1] = cbc;
                     // dgv_rpt.Rows[0].Cells[3] = coltype;
                      int aa2 = dgv_rpt.Columns.Count;
                      /*for (int i = 0; i < dgv_rpt.Columns.Count; i++)
                      {
                          string name = dgv_rpt.Columns[i].Name;
                      }*/
                      dattype.Clear();
                     // for (int i = 0; i <dgv_rpt.Rows.Count-1; i++)
                      for (int i = 0; i < dgv_rpt.Rows.Count; i++)
                      {
                          try
                          {

                              if (dgv_rpt.Rows[i].Cells[0].Value != null && dgv_rpt.Rows[i].Cells[4].Value != null)
                              {

                                  //dgv_rpt.Rows[i].Cells[1] = cbc;
                                  //dgv_rpt.Rows[i].Cells[3] = coltype;

                                  string nametxt=dgv_rpt.Rows[i].Cells[2].Value.ToString();
                                  //if (nametxt  != "")
                                  //{
                                  dgv_rpt.Rows[i].Cells[1].Value = dgv_rpt.Rows[i].Cells[0].Value.ToString();

                                  dgv_rpt.Rows[i].Cells[3].Value = dgv_rpt.Rows[i].Cells[4].Value.ToString();
                                  
                                 // dgv_rpt.Rows[i].Cells[6].Value = dgv_rpt.Rows[i].Cells[0].Value.ToString();
                                  for (int j = 0; j < listacolmn.Count; j++)
                                  {
                                      string strbfrname = listacolmn[j].Substring(0, listacolmn[j].IndexOf("("));
                                      string strbfrdattype = listacolmn[j].Substring(listacolmn[j].IndexOf("(") + 1);
                                      strbfrdattype = strbfrdattype.TrimEnd(')');
                                      if (dgv_rpt.Rows[i].Cells[0].Value.ToString() == strbfrname)
                                      {
                                          dgv_rpt.Rows[i].Cells[7].Value = strbfrdattype;
                                          dgvcoltype.Add(strbfrdattype);
                                      }
                                      
                                  //}
                              }
                              }

                                

                              
                          }
                          catch
                          {

                          }
                      }
                    //  dgv_rpt.Rows[8].Cells[0] = cbc;

                      int aa1 = dgv_rpt.Rows.Count;
                      //int co = dgvcoltype.Count;
                     // string[] a = listacolumnas.ToArray();
                      /*for (int i = 0; i < a.Count();i++ )
                      {
                          MessageBox.Show(a[i]);
                      }*/

               // add.Click += delegate
               //{

                   //dgv_rpt.Rows.Add();
                  
              // };

                      return listfirscol;
            }
            catch (Exception E)
            {
                con.Close();
                return listfirscol;
            }
        }





             /* public List<string> getcolumnname1(DataGridView dgv_rpt,string voucerflg)
              {
                  dattype.Clear();
                  DataTable dtab = new DataTable();
                  DataTable dt1 = new DataTable();
                  dt1.Clear();
                  dtab.Clear();
                  dgv_rpt.DataSource = null;
                  dgv_rpt.Rows.Clear();
                  dgv_rpt.Columns.Clear();
                  int r1 = dtab.Columns.Count;
                  int r2 = dgv_rpt.Columns.Count;
                  int r3 = dt1.Rows.Count;
                  listacolmn.Clear();
                  listfirscol.Clear();
                  int r4 = dgv_rpt.Rows.Count;
                  //List<string> listfirscol = new List<string>();
                List<string> coltype = new List<string>();

                List<string> vis = new List<string>();
                List<string> tovis = new List<string>();   
                  //string command = "";
                  DataGridViewComboBoxCell cbc = new DataGridViewComboBoxCell();
                 //DataGridViewComboBoxCell coltype = new DataGridViewComboBoxCell();
                 DataGridViewComboBoxColumn column = new DataGridViewComboBoxColumn();
                  DataGridViewComboBoxColumn column2 = new DataGridViewComboBoxColumn();
                  DataGridViewTextBoxColumn exacol = new DataGridViewTextBoxColumn();
                  DataGridViewComboBoxColumn column3 = new DataGridViewComboBoxColumn();
                  DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
                  DataGridViewComboBoxColumn convertion = new DataGridViewComboBoxColumn();
                  DataGridViewComboBoxColumn visible = new DataGridViewComboBoxColumn();
                  DataGridViewComboBoxColumn totalvis = new DataGridViewComboBoxColumn();
                  // DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
                  DataGridViewTextBoxColumn width = new DataGridViewTextBoxColumn();
                  
                  DataGridViewTextBoxColumn Decimalpnt = new DataGridViewTextBoxColumn();
                  DataGridViewTextBoxColumn qry = new DataGridViewTextBoxColumn();
                  DataGridViewTextBoxColumn Index = new DataGridViewTextBoxColumn();

                  listfirscol.Add("");
                  try
                  {
                      string qu = "with cte as(select *from flview_datareport inner join fl_customheader"+voucerflg+" on flview_datareport.fhid=fl_customheader"+voucerflg+".fcustomid inner join fl_extrabody"+voucerflg+" on flview_datareport.fbid=fl_extrabody"+voucerflg+".feid) select * from cte";

                      //MessageBox.Show(qu);
                      con = connget.Getcompanyconnection();
                      SqlDataAdapter da = new SqlDataAdapter(qu, con);

                     
                      da.Fill(dt1);
                      int cnt = dt.Columns.Count;
              
                     // cbc.Items.Add("item 1");
                      cbc.Items.Add("");
                      for (int j = 0; j < dt1.Columns.Count; j++)
                          {
                              //listacolumnas.Add(dt1.Columns[0].ColumnName);

                              if (dt1.Columns[j].ColumnName != "fbid" && dt1.Columns[j].ColumnName != "fvchindex" && dt1.Columns[j].ColumnName != "ffinid" && dt1.Columns[j].ColumnName != "fhid" && dt1.Columns[j].ColumnName != "fcustomid" && dt1.Columns[j].ColumnName != "feid")
                    
                    
                          {
                       

                              if (dt1.Columns[j].ColumnName != "" || dt1.Columns[j].DataType.ToString() != "")
                              {
                                  string stringAfterChar = dt1.Columns[j].DataType.ToString().Substring(dt1.Columns[j].DataType.ToString().IndexOf(".") + 1);
                                  string dttypeint = dt1.Columns[j].ColumnName + "(" + stringAfterChar+")";
                                  //cbc.Items.Add(dttypeint);
                                 // dgvcoltype.Add(dt1.Columns[j].DataType.ToString())
                                  listacolmn.Add(dttypeint);
                                  listfirscol.Add(dt1.Columns[j].ColumnName);
                                  cbc.Items.Add(dt1.Columns[j].ColumnName);
                                 // dgvcoltype.Add(stringAfterChar);

                                
                                
                               
                              }
                      
                               // cbc.Items.Add(dt1.Columns[j].ColumnName);
                            }
                     

                         // }
                          }

                     


                       
                      

                      //coltype.Add("");
                       coltype.Add("sum");
                       coltype.Add("min");
                       coltype.Add("max");

                       vis.Add("true");
                       vis.Add("false");

                       tovis.Add("yes");
                       tovis.Add("no");

                       convertion.Items.Add("true");
                       convertion.Items.Add("false");
                       int c = coltype.Count;


                    

                     // int cou = dgv_rpt.Rows.Count-1;





                      
                      

                      con = connget.Getcompanyconnection();
                      SqlDataAdapter dgvcm = new SqlDataAdapter("select  * from fl_reportvchcolumn where fflg='3000' order by freportid", con);
                     
                     
                      dgvcm.Fill(dtab);
                     
                      dgv_rpt.DataSource = dtab;
                      int n = dtab.Rows.Count;
                     // dgv_rpt.Columns.Add(datatpe);
                      //datatpe.HeaderText = "ColumnType";
                   
                      column.DataSource = listfirscol;
                      column2.DataSource = coltype;
                      column3.DataSource = listacolmn;
                      visible.DataSource = vis;
                      totalvis.DataSource = tovis;
                      visible.HeaderText = "Visible";
                      totalvis.HeaderText = "Total";

                      column.HeaderText = "ColumnName";
                      column2.HeaderText = "Aggrecate";
                      convertion.HeaderText = "Convertion";
                      //cmbCol.Name = "myComboColumn";
                      //cmbCol.Items.Add("True");
                      exacol.HeaderText = "exactcol";
                      column3.HeaderText = "datatpecol";

                     
                      dgvcoltypes.HeaderText = "Datatype";

                      dgv_rpt.Columns.Add(column);
                      dgv_rpt.Columns.Add(column2);
                      dgv_rpt.Columns.Add(convertion);
                      dgv_rpt.Columns.Add(totalvis);
                      dgv_rpt.Columns.Add(visible);
                      dgv_rpt.Columns.Add(column3);
                      dgv_rpt.Columns.Add(dgvcoltypes);

                      dgv_rpt.Columns[0].Visible = false;
                      dgv_rpt.Columns[1].Visible = false;
                      dgv_rpt.Columns[2].Visible = false;
                      dgv_rpt.Columns[3].Visible = false;
                      dgv_rpt.Columns[12].DisplayIndex =1;
                      dgv_rpt.Columns[4].Width = 300;
                      dgv_rpt.Columns[12].Width = 280;
                      dgv_rpt.Columns[10].Width = 300;
                      dgv_rpt.Columns[13].DisplayIndex = 2;
                      dgv_rpt.Columns[14].DisplayIndex = 3;
                      dgv_rpt.Columns[8].Visible = false;
                      dgv_rpt.Columns[9].Visible = false;
                      dgv_rpt.Columns[11].Visible = false;
                      dgv_rpt.Columns[15].DisplayIndex = 13;
                      dgv_rpt.Columns[16].DisplayIndex = 14;
                     
                      dgv_rpt.Columns[17].Visible = false;
                      dgv_rpt.Columns[18].Visible = false;
                   
                      //dgv_rpt.Columns[7].Visible = false;
                      //dgv_rpt.Columns[8].Visible = false;

                      
                     
                      

                      //dgv_rpt.Columns[3].Visible = false;
                      //dgv_rpt.Columns[11].Visible = false;
                      //dgv_rpt.Columns[12].Visible = false;

                      

                      int aa2 = dgv_rpt.Columns.Count;
                     
                      dattype.Clear();
                     // for (int i = 0; i <dgv_rpt.Rows.Count-1; i++)



                      for (int i = 0; i < dgv_rpt.Rows.Count; i++)
                      {
                          try
                          {

                              string x1 = dgv_rpt.Rows[i].Cells[1].Value.ToString();
                              string x2 = dgv_rpt.Rows[i].Cells[2].Value.ToString();
                              string x3 = dgv_rpt.Rows[i].Cells[7].Value.ToString();
                              string x4 = dgv_rpt.Rows[i].Cells[10].Value.ToString();
                              //string x5 = dgv_rpt.Rows[i].Cells[9].Value.ToString();

                              if (dgv_rpt.Rows[i].Cells[1].Value != null && dgv_rpt.Rows[i].Cells[2].Value != null)
                              {

                                  //dgv_rpt.Rows[i].Cells[1] = cbc;
                                  //dgv_rpt.Rows[i].Cells[3] = coltype;

                                  string nametxt=dgv_rpt.Rows[i].Cells[10].Value.ToString();
                                  //if (nametxt  != "")
                                  //{
                                  dgv_rpt.Rows[i].Cells[12].Value = dgv_rpt.Rows[i].Cells[1].Value.ToString();

                                  dgv_rpt.Rows[i].Cells[13].Value = dgv_rpt.Rows[i].Cells[2].Value.ToString();

                                  dgv_rpt.Rows[i].Cells[15].Value = dgv_rpt.Rows[i].Cells[8].Value.ToString();
                                  dgv_rpt.Rows[i].Cells[16].Value = dgv_rpt.Rows[i].Cells[9].Value.ToString();
                                  dgv_rpt.Rows[i].Cells[14].Value = dgv_rpt.Rows[i].Cells[3].Value.ToString();
                                  
                                  
                                 // dgv_rpt.Rows[i].Cells[6].Value = dgv_rpt.Rows[i].Cells[0].Value.ToString();
                                  for (int j = 0; j < listacolmn.Count; j++)
                                  {
                                      string strbfrname = listacolmn[j].Substring(0, listacolmn[j].IndexOf("("));
                                      string strbfrdattype = listacolmn[j].Substring(listacolmn[j].IndexOf("(") + 1);
                                      strbfrdattype = strbfrdattype.TrimEnd(')');
                                      if (dgv_rpt.Rows[i].Cells[1].Value.ToString() == strbfrname)
                                      {
                                          dgv_rpt.Rows[i].Cells[18].Value = strbfrdattype;
                                          dgvcoltype.Add(strbfrdattype);
                                      }
                                      
                                  //}
                              }
                              }

                                

                              
                          }
                          catch
                          {

                          }
                      }
                    //  dgv_rpt.Rows[8].Cells[0] = cbc;

                      int aa1 = dgv_rpt.Rows.Count;
                      

                      return listfirscol;
            }
            catch (Exception E)
            {
                con.Close();
                return listfirscol;
            }
        }*/


         public List<string> getcolumnname1(DataGridView dgv_rpt, string voucerflg)
         {
             dattype.Clear();
             DataTable dtab = new DataTable();
             DataTable dt1 = new DataTable();
             dt1.Clear();
             dtab.Clear();
             dgv_rpt.DataSource = null;
             dgv_rpt.Rows.Clear();
             dgv_rpt.Columns.Clear();
             int r1 = dtab.Columns.Count;
             int r2 = dgv_rpt.Columns.Count;
             int r3 = dt1.Rows.Count;
             listacolmn.Clear();
             listfirscol.Clear();
             int r4 = dgv_rpt.Rows.Count;
             //List<string> listfirscol = new List<string>();
             List<string> coltype = new List<string>();

             List<string> vis = new List<string>();
             List<string> tovis = new List<string>();
             //string command = "";
             DataGridViewComboBoxCell cbc = new DataGridViewComboBoxCell();
             //DataGridViewComboBoxCell coltype = new DataGridViewComboBoxCell();
             DataGridViewComboBoxColumn column = new DataGridViewComboBoxColumn();
             DataGridViewComboBoxColumn column2 = new DataGridViewComboBoxColumn();
             DataGridViewTextBoxColumn exacol = new DataGridViewTextBoxColumn();
             DataGridViewComboBoxColumn column3 = new DataGridViewComboBoxColumn();
             DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
             DataGridViewComboBoxColumn convertion = new DataGridViewComboBoxColumn();
             DataGridViewComboBoxColumn visible = new DataGridViewComboBoxColumn();
             DataGridViewComboBoxColumn totalvis = new DataGridViewComboBoxColumn();
             // DataGridViewTextBoxColumn dgvcoltypes = new DataGridViewTextBoxColumn();
             DataGridViewTextBoxColumn width = new DataGridViewTextBoxColumn();

             DataGridViewTextBoxColumn Decimalpnt = new DataGridViewTextBoxColumn();
             DataGridViewTextBoxColumn qry = new DataGridViewTextBoxColumn();
             DataGridViewTextBoxColumn Index = new DataGridViewTextBoxColumn();

             listfirscol.Add("");
             try
             {
                 string qu = "with cte as(select *from flview_datareport inner join fl_customheader" + voucerflg + " on flview_datareport.fhid=fl_customheader" + voucerflg + ".fcustomid inner join fl_extrabody" + voucerflg + " on flview_datareport.fbid=fl_extrabody" + voucerflg + ".feid) select * from cte";

                 //MessageBox.Show(qu);
                 con = connget.Getcompanyconnection();
                 SqlDataAdapter da = new SqlDataAdapter(qu, con);


                 da.Fill(dt1);
                 int cnt = dt.Columns.Count;

                 // cbc.Items.Add("item 1");
                 cbc.Items.Add("");
                 for (int j = 0; j < dt1.Columns.Count; j++)
                 {
                     //listacolumnas.Add(dt1.Columns[0].ColumnName);

                     if (dt1.Columns[j].ColumnName != "fbid"  && dt1.Columns[j].ColumnName != "fcostcenter" && dt1.Columns[j].ColumnName != "fwarehouse" && dt1.Columns[j].ColumnName != "fprodid" && dt1.Columns[j].ColumnName != "fdebitacc" && dt1.Columns[j].ColumnName != "fcreditacc"   && dt1.Columns[j].ColumnName != "fvchindex" && dt1.Columns[j].ColumnName != "ffinid" && dt1.Columns[j].ColumnName != "fhid" && dt1.Columns[j].ColumnName != "fcustomid" && dt1.Columns[j].ColumnName != "feid")
                     {


                         if (dt1.Columns[j].ColumnName != "" || dt1.Columns[j].DataType.ToString() != "")
                         {
                             string stringAfterChar = dt1.Columns[j].DataType.ToString().Substring(dt1.Columns[j].DataType.ToString().IndexOf(".") + 1);
                             string dttypeint = dt1.Columns[j].ColumnName + "(" + stringAfterChar + ")";
                             //cbc.Items.Add(dttypeint);
                             // dgvcoltype.Add(dt1.Columns[j].DataType.ToString())
                             listacolmn.Add(dttypeint);
                             listfirscol.Add(dt1.Columns[j].ColumnName);
                             cbc.Items.Add(dt1.Columns[j].ColumnName);
                             // dgvcoltype.Add(stringAfterChar);




                         }

                         // cbc.Items.Add(dt1.Columns[j].ColumnName);
                     }


                     // }
                 }







                 /*for (int i = 0; i < listfirscol.Count;i++ )
                 {
                     dgv_rpt.Rows[i].Cells[0].Value = listfirscol[i].ToString();
                     dgv_rpt.Rows[i].Cells[1].Value = listfirscol[i].ToString();
                 }*/
                 //coltype.Add("");
                 coltype.Add("sum");
                 coltype.Add("min");
                 coltype.Add("max");

                 vis.Add("true");
                 vis.Add("false");

                 tovis.Add("yes");
                 tovis.Add("no");

                 convertion.Items.Add("true");
                 convertion.Items.Add("false");
                 int c = coltype.Count;




                 // int cou = dgv_rpt.Rows.Count-1;








                 con = connget.Getcompanyconnection();
                 SqlDataAdapter dgvcm = new SqlDataAdapter("select  * from fl_reportvchcolumn where fflg='3000' order by freportid", con);


                 dgvcm.Fill(dtab);

                 dgv_rpt.DataSource = dtab;
                 int n = dtab.Rows.Count;
                 // dgv_rpt.Columns.Add(datatpe);
                 //datatpe.HeaderText = "ColumnType";

                 column.DataSource = listfirscol;
                 column2.DataSource = coltype;
                 column3.DataSource = listacolmn;
                 visible.DataSource = vis;
                 totalvis.DataSource = tovis;
                 visible.HeaderText = "Visible";
                 totalvis.HeaderText = "Total";

                 column.HeaderText = "ColumnName";
                 column2.HeaderText = "Aggrecate";
                 convertion.HeaderText = "Convertion";
                 //cmbCol.Name = "myComboColumn";
                 //cmbCol.Items.Add("True");
                 exacol.HeaderText = "exactcol";
                 column3.HeaderText = "datatpecol";


                 dgvcoltypes.HeaderText = "Datatype";

                 /*dgv_rpt.Columns.Insert(1, column);
                 dgv_rpt.Columns[1].Width = 280;
                 //  dgv_rpt.Columns[2].HeaderText = "NameText";
                 dgv_rpt.Columns.Insert(2, column2);

                 dgv_rpt.Columns.Insert(13, totalvis);
                 dgv_rpt.Columns.Insert(14, visible);
                    
                 dgv_rpt.Columns.Insert(15, column3);
                 dgv_rpt.Columns.Insert(16, dgvcoltypes);*/
                 dgv_rpt.Columns.Add(column);//15
                 dgv_rpt.Columns.Add(column2);//16
                 dgv_rpt.Columns.Add(convertion);//17
                 dgv_rpt.Columns.Add(totalvis);//18
                 dgv_rpt.Columns.Add(visible);//19
                 dgv_rpt.Columns.Add(column3);//20
                 dgv_rpt.Columns.Add(dgvcoltypes);//21

                 dgv_rpt.Columns[0].Visible = false;
                 dgv_rpt.Columns[1].Visible = false;
                 dgv_rpt.Columns[2].Visible = false;
                 dgv_rpt.Columns[3].Visible = false;
                 dgv_rpt.Columns[15].DisplayIndex = 1;
                 dgv_rpt.Columns[4].Width = 300;
                 dgv_rpt.Columns[15].Width = 280;
                 dgv_rpt.Columns[10].Width = 300;
                 dgv_rpt.Columns[16].DisplayIndex = 2;
                 dgv_rpt.Columns[17].DisplayIndex = 3;
                 dgv_rpt.Columns[8].Visible = false;
                 dgv_rpt.Columns[9].Visible = false;
                 dgv_rpt.Columns[11].Visible = false;
                 dgv_rpt.Columns[12].Visible = false;
                 dgv_rpt.Columns[13].Visible = false;
                 dgv_rpt.Columns[14].Visible = false;
                 dgv_rpt.Columns[18].DisplayIndex = 13;
                 dgv_rpt.Columns[19].DisplayIndex = 14;

                 dgv_rpt.Columns[20].Visible = false;
                 dgv_rpt.Columns[21].Visible = false;

                 //dgv_rpt.Columns[7].Visible = false;
                 //dgv_rpt.Columns[8].Visible = false;





                 //dgv_rpt.Columns[3].Visible = false;
                 //dgv_rpt.Columns[11].Visible = false;
                 //dgv_rpt.Columns[12].Visible = false;



                 /*  dgv_rpt.Columns[4].Width = 300;
                   dgv_rpt.Columns[10].Width = 300;

                   dgv_rpt.Columns[8].Visible = false;
                   dgv_rpt.Columns[9].Visible = false;
                  dgv_rpt.Columns[13].DisplayIndex = 8;
                  dgv_rpt.Columns[14].DisplayIndex = 9;




                  dgv_rpt.Columns["columntype"].Visible = false;
                     
                  dgv_rpt.Columns["Flag"].Visible = false;
                  dgv_rpt.Columns["freportid"].Visible = false;
                  dgv_rpt.Columns[15].Visible = false;
                  dgv_rpt.Columns[16].Visible = false;
                  dgv_rpt.AutoGenerateColumns = true;*/
                 int aa2 = dgv_rpt.Columns.Count;

                 dattype.Clear();
                 // for (int i = 0; i <dgv_rpt.Rows.Count-1; i++)



                 for (int i = 0; i < dgv_rpt.Rows.Count; i++)
                 {
                     try
                     {

                         string x1 = dgv_rpt.Rows[i].Cells[1].Value.ToString();
                         string x2 = dgv_rpt.Rows[i].Cells[2].Value.ToString();
                         string x3 = dgv_rpt.Rows[i].Cells[7].Value.ToString();
                         string x4 = dgv_rpt.Rows[i].Cells[10].Value.ToString();
                         //string x5 = dgv_rpt.Rows[i].Cells[9].Value.ToString();

                         if (dgv_rpt.Rows[i].Cells[1].Value != null && dgv_rpt.Rows[i].Cells[2].Value != null)
                         {

                             //dgv_rpt.Rows[i].Cells[1] = cbc;
                             //dgv_rpt.Rows[i].Cells[3] = coltype;

                             string nametxt = dgv_rpt.Rows[i].Cells[10].Value.ToString();
                             //if (nametxt  != "")
                             //{
                             dgv_rpt.Rows[i].Cells[15].Value = dgv_rpt.Rows[i].Cells[1].Value.ToString();

                             dgv_rpt.Rows[i].Cells[16].Value = dgv_rpt.Rows[i].Cells[2].Value.ToString();

                             dgv_rpt.Rows[i].Cells[18].Value = dgv_rpt.Rows[i].Cells[8].Value.ToString();
                             dgv_rpt.Rows[i].Cells[19].Value = dgv_rpt.Rows[i].Cells[9].Value.ToString();
                             dgv_rpt.Rows[i].Cells[17].Value = dgv_rpt.Rows[i].Cells[3].Value.ToString();


                             // dgv_rpt.Rows[i].Cells[6].Value = dgv_rpt.Rows[i].Cells[0].Value.ToString();
                             for (int j = 0; j < listacolmn.Count; j++)
                             {
                                 string strbfrname = listacolmn[j].Substring(0, listacolmn[j].IndexOf("("));
                                 string strbfrdattype = listacolmn[j].Substring(listacolmn[j].IndexOf("(") + 1);
                                 strbfrdattype = strbfrdattype.TrimEnd(')');
                                 if (dgv_rpt.Rows[i].Cells[1].Value.ToString() == strbfrname)
                                 {
                                     dgv_rpt.Rows[i].Cells[21].Value = strbfrdattype;
                                     dgvcoltype.Add(strbfrdattype);
                                 }

                                 //}
                             }
                         }




                     }
                     catch
                     {

                     }
                 }
                 //  dgv_rpt.Rows[8].Cells[0] = cbc;

                 int aa1 = dgv_rpt.Rows.Count;


                 return listfirscol;
             }
             catch (Exception E)
             {
                 con.Close();
                 return listfirscol;
             }
         }

       public List<string> dtpe(DataGridView dgv_rpt)
              {
                  //List<string> type = new List<string>();
                  //type = dattype;
                  dattype.Clear();
                  string nametext = "";
           for(int i=0;i<dgv_rpt.Rows.Count;i++)
           {
              
               if (dgv_rpt.Rows[i].Cells[0].Value != null)
               //nametext = Convert.ToString(dgv_rpt.Rows[i].Cells[2].Value);
              //if (nametext != "")
                  {
                      for (int j = 0; j < listacolmn.Count; j++)
                      {
                          string lisname = listacolmn[j].ToString();
                          //string strafter = datatype.Substring(datatype.IndexOf("(") + 1);


                          string strbfr = lisname.Substring(0, lisname.IndexOf("("));

                          if (dgv_rpt.Rows[i].Cells[0].Value !=null && dgv_rpt.Rows[i].Cells[0].Value.ToString() == strbfr)
                          {
                              string stringAfterChar1 = lisname.Substring(lisname.IndexOf("(") + 1);
                              stringAfterChar1 = stringAfterChar1.TrimEnd(')');

                              dattype.Add(stringAfterChar1);
                          }
                      }
                  }
           }
           return dattype;
              }



       
      
        public bool getcolumnnameall(DataGridView dgv_rpt,string voucherflg)
        {
           // List<string> listacolumnas = new List<string>();
           /* DataGridViewComboBoxCell cbc = new DataGridViewComboBoxCell();
            DataGridViewComboBoxCell coltype = new DataGridViewComboBoxCell();
            try
            {
                listacolmn.Clear();
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_datareport", con);

                DataTable dtable = new DataTable();
                da.Fill(dtable);
                int cnt = dtable.Columns.Count;

                // cbc.Items.Add("item 1");
                cbc.Items.Add("");
                coltype.Items.Add("");
                //cbc.Items.Add("Sno");

                for (int j = 0; j < dtable.Columns.Count; j++)
                {
                   

                    if (dtable.Columns[j].ColumnName != "fbid" && dtable.Columns[j].ColumnName != "fvchindex" && dtable.Columns[j].ColumnName != "ffinid" && dtable.Columns[j].ColumnName != "fdebitacc1" && dtable.Columns[j].ColumnName != "fcreditacc1" && dtable.Columns[j].ColumnName != "fprodid1" && dtable.Columns[j].ColumnName != "fcostcenter1" && dtable.Columns[j].ColumnName != "fwarehouse1")
                   {
                       
                  
                      // listacolmn.Add(dtable.Columns[j].ColumnName);
                      // cbc.Items.Add(dtable.Columns[j].ColumnName);
                   
                       if (dtable.Columns[j].ColumnName !="" || dtable.Columns[j].DataType.ToString() != "")
                       {
                           string stringAfterChar = dtable.Columns[j].DataType.ToString().Substring(dtable.Columns[j].DataType.ToString().IndexOf(".") + 1);
                           string dttypeint = dtable.Columns[j].ColumnName + "(" + stringAfterChar+")";
                          // cbc.Items.Add(dttypeint);

                        
                           listacolmn.Add(dttypeint);
                           cbc.Items.Add(dtable.Columns[j].ColumnName);
                           listfirscol.Add(dtable.Columns[j].ColumnName);
                       }
                       
                    }
                  // }

                }


               
                coltype.Items.Add("sum");
                coltype.Items.Add("min");
                coltype.Items.Add("max");

                //dgv_rpt.Rows[8].Cells[2] = coltype;


                /*for (int i = 0; i < dgv_rpt.Rows.Count; i++)
                {
                  
                    if (dgv_rpt.Rows[i].Cells[0].Value == null && dgv_rpt.Rows[i].Cells[2].Value == null)
                    {
                        //dgv_rpt.Rows[i].Cells[1] = cbc;
                        //dgv_rpt.Rows[i].Cells[3] = coltype;
                        /*if (dgv_rpt.Rows[i].Cells[1].Value != null)
                        {
                            for (int j = 0; j < listacolmn.Count; j++)
                            {
                                string lisname = listacolmn[j].ToString();
                                //string strafter = datatype.Substring(datatype.IndexOf("(") + 1);


                                string strbfr = lisname.Substring(0, lisname.IndexOf("("));

                                if (dgv_rpt.Rows[i].Cells[1].Value.ToString() == strbfr)
                                {
                                    string stringAfterChar1 = lisname.Substring(lisname.IndexOf("(") + 1);
                                    stringAfterChar1 = stringAfterChar1.TrimEnd(')');

                                    dattype.Add(stringAfterChar1);
                                }
                            }
                        }

                       
                        
                    }
                   
                   
                }


                dattype.Clear();
                for (int i = 0; i < dgv_rpt.Rows.Count - 1; i++)
                {
                    try
                    {

                        if (dgv_rpt.Rows[i].Cells[0].Value != null && dgv_rpt.Rows[i].Cells[4].Value != null)
                        {

                            //dgv_rpt.Rows[i].Cells[1] = cbc;
                            //dgv_rpt.Rows[i].Cells[3] = coltype;




                            dgv_rpt.Rows[i].Cells[1].Value = dgv_rpt.Rows[i].Cells[0].Value.ToString();

                            dgv_rpt.Rows[i].Cells[3].Value = dgv_rpt.Rows[i].Cells[4].Value.ToString();

                            // dgv_rpt.Rows[i].Cells[6].Value = dgv_rpt.Rows[i].Cells[0].Value.ToString();
                            for (int j = 0; j < listacolmn.Count; j++)
                            {
                                string strbfrname = listacolmn[j].Substring(0, listacolmn[j].IndexOf("("));
                                string strbfrdattype = listacolmn[j].Substring(listacolmn[j].IndexOf("(") + 1);
                                strbfrdattype = strbfrdattype.TrimEnd(')');
                                if (dgv_rpt.Rows[i].Cells[0].Value.ToString() == strbfrname)
                                {
                                    dgv_rpt.Rows[i].Cells[7].Value = strbfrdattype;
                                    dgvcoltype.Add(strbfrdattype);
                                }

                            }
                        }




                    }
                    catch
                    {

                    }
                }
               
                return true;
            }
            catch (Exception E)
            {
                con.Close();
                return false;
            }*/

            try
            {
                dattype.Clear();
                DataTable dtab = new DataTable();
                DataTable dt1 = new DataTable();
                dt1.Clear();
                dtab.Clear();
                dgv_rpt.DataSource = null;
                dgv_rpt.Rows.Clear();
                dgv_rpt.Columns.Clear();
                int r1 = dtab.Columns.Count;
                int r2 = dgv_rpt.Columns.Count;
                int r3 = dt1.Rows.Count;
                listacolmn.Clear();


                int aa2 = dgv_rpt.Columns.Count;
                /*for (int i = 0; i < dgv_rpt.Columns.Count; i++)
                {
                    string name = dgv_rpt.Columns[i].Name;
                }*/
                dattype.Clear();
                // for (int i = 0; i <dgv_rpt.Rows.Count-1; i++)
                for (int i = 0; i < dgv_rpt.Rows.Count; i++)
                {
                    try
                    {

                        if (dgv_rpt.Rows[i].Cells[0].Value != null && dgv_rpt.Rows[i].Cells[4].Value != null)
                        {

                            //dgv_rpt.Rows[i].Cells[1] = cbc;
                            //dgv_rpt.Rows[i].Cells[3] = coltype;

                            string nametxt = dgv_rpt.Rows[i].Cells[2].Value.ToString();
                            if (nametxt != "")
                            {
                                dgv_rpt.Rows[i].Cells[1].Value = dgv_rpt.Rows[i].Cells[0].Value.ToString();

                                dgv_rpt.Rows[i].Cells[3].Value = dgv_rpt.Rows[i].Cells[4].Value.ToString();

                                // dgv_rpt.Rows[i].Cells[6].Value = dgv_rpt.Rows[i].Cells[0].Value.ToString();
                                for (int j = 0; j < listacolmn.Count; j++)
                                {
                                    string strbfrname = listacolmn[j].Substring(0, listacolmn[j].IndexOf("("));
                                    string strbfrdattype = listacolmn[j].Substring(listacolmn[j].IndexOf("(") + 1);
                                    strbfrdattype = strbfrdattype.TrimEnd(')');
                                    if (dgv_rpt.Rows[i].Cells[0].Value.ToString() == strbfrname)
                                    {
                                        dgv_rpt.Rows[i].Cells[7].Value = strbfrdattype;
                                        dgvcoltype.Add(strbfrdattype);
                                    }

                                }
                            }
                        }




                    }
                    catch
                    {

                    }
                }



                return true;
            }
            catch
            {
                return false;
            }
        }


        public bool Delete(int roid,string voucherflg)
        {
            //delete the data in table
            String sqlqry = "''";
           // nametext = "''";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_report3000 where freportid=" + roid + " and fflg=" + voucherflg + "";
                SqlCommand cmd = new SqlCommand(sqlqry, con);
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

        public bool reportDelete(int roid, string voucherflg)
        {
            //delete the data in table
            String sqlqry = "''";
            // nametext = "''";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_reportvchcolumn where freportid=" + roid + " and fflg=" + voucherflg + "";
                SqlCommand cmd = new SqlCommand(sqlqry, con);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("deleted successfully");
                return true;
            }
            catch (Exception E)
            {
                con.Close();
                return false;

            }
        }


        /*public coltp(DataGridView dgv_rpt)
        {
       DataGridViewComboBoxCell coltype = new DataGridViewComboBoxCell();
             coltype.Items.Add("sum");
                coltype.Items.Add("min");
                coltype.Items.Add("max");

                dgv_rpt.Rows[0].Cells[2] = coltype;


            for(int i=0;i<dgv_rpt.Rows.Count;i++)
            {
                 if (dgv_rpt.Rows[i].Cells[2].Value == null)
                    {
                        dgv_rpt.Rows[i].Cells[0] = coltype;
                    }
            }
        }*/
        public List<string> fullcol()
        {
              List<string> liscol=new List<string>();
            try
            {
              liscol=listacolmn;
              /*int licont = liscol.Count;
              for (int i = 0; i < licont; i++)
              {
                  MessageBox.Show(liscol[i].ToString());
              }*/
                return liscol;
                
            }
            catch
            {
                return liscol;
            }
        }



        public bool Accmas(ComboBox cmb_account, string voucherflg)
        {
            List<string> listacolumnas = new List<string>();
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select fdebitacc, fdebitacc1 from flview_datareport where fvchindex=" + voucherflg, con);

                DataTable dtable = new DataTable();
                da.Fill(dtable);

                // Manipulate the DataTable before setting it as DataSource
                DataRow newRow = dtable.NewRow();
                newRow["fdebitacc"] = "";
                newRow["fdebitacc1"] = 0;

                // Insert the new row at position 0
                dtable.Rows.InsertAt(newRow, 0);

                // Use LINQ to remove duplicates from DataTable
                var uniqueRows = dtable.AsEnumerable().Distinct(DataRowComparer.Default).CopyToDataTable();

                cmb_account.DataSource = uniqueRows;
                cmb_account.DisplayMember = "fdebitacc";
                cmb_account.ValueMember = "fdebitacc1";

                return true;
            }
            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }

        public bool costcen(ComboBox cmb_costcenter,string voucherflg)
        {
            List<string> listacolumnas = new List<string>();
            // DataGridViewComboBoxCell cbc = new DataGridViewComboBoxCell();
            try
            {
               // select Name, mid from flview_costcentermaster where GrpChk=0
               /* con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select Name, mid from flview_costcentermaster", con);

                DataTable dtable = new DataTable();
                da.Fill(dtable);
                int cnt = dtable.Columns.Count;
                cmb_costcenter.DataSource = dtable;

                cmb_costcenter.DisplayMember = "name";
                cmb_costcenter.ValueMember = "mid";*/

                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select fcostcenter, fcostcenter1 from flview_datareport where fvchindex=" + voucherflg, con);

                DataTable dtable = new DataTable();
                da.Fill(dtable);

                // Manipulate the DataTable before setting it as DataSource
                DataRow newRow = dtable.NewRow();
                newRow["fcostcenter"] = "";
                newRow["fcostcenter1"] = 0;

                // Insert the new row at position 0
                dtable.Rows.InsertAt(newRow, 0);

                // Use LINQ to remove duplicates from DataTable
                var uniqueRows = dtable.AsEnumerable().Distinct(DataRowComparer.Default).CopyToDataTable();

                cmb_costcenter.DataSource = uniqueRows;
                cmb_costcenter.DisplayMember = "fcostcenter";
                cmb_costcenter.ValueMember = "fcostcenter1";

                return true;
            }

            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }

        public bool prodnme(ComboBox cmb_productname,string voucherflg)
        {
            List<string> listacolumnas = new List<string>();
            // DataGridViewComboBoxCell cbc = new DataGridViewComboBoxCell();
            try
            {
                //select Name, mid from flview_productmaster where GrpChk=0
               /* con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select Name, mid from flview_productmaster", con);

                DataTable dtable = new DataTable();
                da.Fill(dtable);
                int cnt = dtable.Columns.Count;
                cmb_productname.DataSource = dtable;

                cmb_productname.DisplayMember = "name";
                cmb_productname.ValueMember = "mid";*/

                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select fprodid, fprodid1 from flview_datareport where fvchindex=" + voucherflg, con);

                DataTable dtable = new DataTable();
                da.Fill(dtable);

                // Manipulate the DataTable before setting it as DataSource
                DataRow newRow = dtable.NewRow();
                newRow["fprodid"] = "";
                newRow["fprodid1"] = 0;

                // Insert the new row at position 0
                dtable.Rows.InsertAt(newRow, 0);

                // Use LINQ to remove duplicates from DataTable
                var uniqueRows = dtable.AsEnumerable().Distinct(DataRowComparer.Default).CopyToDataTable();

                cmb_productname.DataSource = uniqueRows;
                cmb_productname.DisplayMember = "fprodid";
                cmb_productname.ValueMember = "fprodid1";

                return true;
            }

            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }

        public bool warhouse(ComboBox cmb_warehouse,string voucherflg)
        {
            List<string> listacolumnas = new List<string>();
            // DataGridViewComboBoxCell cbc = new DataGridViewComboBoxCell();
            try
            {
                //select Name, mid from flview_warehousemaster where GrpChk=0
                /*con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select Name, mid from flview_warehousemaster", con);

                DataTable dtable = new DataTable();
                da.Fill(dtable);
                int cnt = dtable.Columns.Count;
                cmb_warehouse.DataSource = dtable;

                cmb_warehouse.DisplayMember = "name";
                cmb_warehouse.ValueMember = "mid";*/
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select fwarehouse, fwarehouse1 from flview_datareport where fvchindex=" + voucherflg, con);

                DataTable dtable = new DataTable();
                da.Fill(dtable);

                // Manipulate the DataTable before setting it as DataSource
                DataRow newRow = dtable.NewRow();
                newRow["fwarehouse"] = "";
                newRow["fwarehouse1"] = 0;

                // Insert the new row at position 0
                dtable.Rows.InsertAt(newRow, 0);

                // Use LINQ to remove duplicates from DataTable
                var uniqueRows = dtable.AsEnumerable().Distinct(DataRowComparer.Default).CopyToDataTable();

                cmb_warehouse.DataSource = uniqueRows;
                cmb_warehouse.DisplayMember = "fwarehouse";
                cmb_warehouse.ValueMember = "fwarehouse1";


                return true;
            }

            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }


        public bool creditacc(ComboBox cmb_creditacc,string voucherflg)
        {
            List<string> listacolumnas = new List<string>();
            // DataGridViewComboBoxCell cbc = new DataGridViewComboBoxCell();
            try
            {
               // select Name, mid from flview_accountmaster where GrpChk=0
                /*con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select Name, mid from flview_accountmaster", con);

                DataTable dtable = new DataTable();
                da.Fill(dtable);
                int cnt = dtable.Columns.Count;
                cmb_creditacc.DataSource = dtable;

                cmb_creditacc.DisplayMember = "name";
                cmb_creditacc.ValueMember = "mid";*/

                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select fcreditacc, fcreditacc1 from flview_datareport where fvchindex=" + voucherflg, con);

                DataTable dtable = new DataTable();
                da.Fill(dtable);

                // Manipulate the DataTable before setting it as DataSource
                DataRow newRow = dtable.NewRow();
                newRow["fcreditacc"] = "";
                newRow["fcreditacc1"] = 0;

                // Insert the new row at position 0
                dtable.Rows.InsertAt(newRow, 0);

                // Use LINQ to remove duplicates from DataTable
                var uniqueRows = dtable.AsEnumerable().Distinct(DataRowComparer.Default).CopyToDataTable();

                cmb_creditacc.DataSource = uniqueRows;
                cmb_creditacc.DisplayMember = "fcreditacc";
                cmb_creditacc.ValueMember = "fcreditacc1";



                return true;
            }

            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }


        public bool LoadVoucherType(ComboBox cmb)
        {
            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select fvouchertype,fvouchername from fl_vouchertypes order by fvouchername", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fvouchername";
                cmb.ValueMember = "fvouchertype";

                cmb.SelectedIndex = -1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


            
        }
        public DataTable rdlc(DataGridView query)
        {
            DataTable dtnn = new DataTable();
            try{

               // DataSet dtnn = new DataSet();
               /* DataTable dt = new DataTable();//create the data table
                dt.TableName = "SD";//give it a name
                //create the appropriate number of columns
                for (int i = 0; i < query.Columns.Count; i++)
                {
                    dt.Columns.Add(query.Columns[i].HeaderText);
                }

                //loop through each row of the DataGridView
                foreach (DataGridViewRow currentRow in query.Rows)
                {
                    dt.Rows.Add();
                    int runningCount = 0;
                    //loop trough each column of the row
                    foreach (DataGridViewCell item in currentRow.Cells)
                    {
                        dt.Rows[dt.Rows.Count - 1][runningCount] = item.FormattedValue;
                        runningCount++;
                    }
                }*/
                //int a = dt.Rows.Count;
                //dtnn.Tables.Add(dt);

                //DataTable dt = new DataTable("ProdFromDGV");


                foreach (DataGridViewColumn col in query.Columns)
                {
                    dtnn.Columns.Add(col.HeaderText);
                }

                foreach (DataGridViewRow row in query.Rows)
                {
                    DataRow dRow = dtnn.NewRow();
                   
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        dRow[cell.ColumnIndex] = cell.Value;
                        //string value = cell.Value.ToString();
                        //MessageBox.Show(value);
                        dtnn.Rows.Add(dRow);
                    }
                    
                }
                return dtnn;
            }

            catch (Exception E)
            {
                con.Close();

                return dtnn;

            }
        }

       /*public string  DynamicReport(DataGridView dgv_repsetting);
        {
        
            //Form fm = new Report(DataGridView dgv_repsetting);
           var f = new ReportForm();
f.ReportColumns = this.dgv_repsetting.Columns.Cast<DataGridViewColumn>()
                      .Select(x => new ReportColumn(x.DataPropertyName)
                      { Title = x.HeaderText, Width = x.Width }).ToList();
            
        }*/


       public string dgv()
        {
            string qty="";
            try
            {
                qty = qry;
                return qty;
            }
            catch
            {
                return qty;
            }
        }

       /* public DataTable pgnum()
       {
           listacolmn.Clear();
           con = connget.Getcompanyconnection();
           SqlDataAdapter da = new SqlDataAdapter("select SNo from flview_datareport", con);

           DataTable dtable = new DataTable();
           da.Fill(dtable);
           int cnt = dtable.Columns.Count;
       }*/

       public int Insertreport3000(int freportid, string freportcolumn, string fnametext, string fcolumntype, string fflg)
        {
          
           int id = 0;
           try
           {
               con = connget.Getcompanyconnection();
               SqlCommand cmd = new SqlCommand();
               cmd.Connection = con;
               cmd.CommandType = CommandType.StoredProcedure;

               cmd.CommandText = "[dbo].[Insertreport3000]";
               cmd.Parameters.AddWithValue("@freportid", freportid);
               cmd.Parameters.AddWithValue("@freportcolumn", freportcolumn);
               cmd.Parameters.AddWithValue("@fnametext", fnametext);
               cmd.Parameters.AddWithValue("@fcolumntype", fcolumntype);
               cmd.Parameters.AddWithValue("@fflg", fflg);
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

                   MessageBox.Show("Data Saved", "Manishee - report", MessageBoxButtons.OK, MessageBoxIcon.Error);

               }
               else
               {

                   MessageBox.Show("Not Saved, Try Again", "Manishee - report", MessageBoxButtons.OK, MessageBoxIcon.Error);


               }
               return 0;
           }
       }



       public bool Updatefl_report3000(int freportid, string freportcolumn, string fnametext, string fcolumntype, string fflg)
       {

           int id = 0;
           try
           {
               con = connget.Getcompanyconnection();
               SqlCommand cmd = new SqlCommand();
               cmd.Connection = con;
               cmd.CommandType = CommandType.StoredProcedure;

               cmd.CommandText = "[dbo].[Updatefl_report3000]";
               cmd.Parameters.AddWithValue("@freportid", freportid);
               cmd.Parameters.AddWithValue("@freportcolumn", freportcolumn);
               cmd.Parameters.AddWithValue("@fnametext", fnametext);
               cmd.Parameters.AddWithValue("@fcolumntype", fcolumntype);
               cmd.Parameters.AddWithValue("@fflg", fflg);
               cmd.Parameters.Add("@status", SqlDbType.Int);
               cmd.Parameters["@status"].Direction = ParameterDirection.Output;
               cmd.ExecuteNonQuery();

               int status = (int)cmd.Parameters["@status"].Value;
               con.Close();
               return true;
           }
           catch (Exception E)
           {
               MessageBox.Show("" + E);
               con.Close();
               return false;
           }
       }




       public int Insertfl_reportvchcolumn(int freportid, string freportcolumn, string agregate,string convertion, string query, string fdeciaml, string fwidth, string findex,string total, string fvisible, string falies, string fflg)
       {

           int id = 0;
           try
           {
               con = connget.Getcompanyconnection();
               SqlCommand cmd = new SqlCommand();
               cmd.Connection = con;
               cmd.CommandType = CommandType.StoredProcedure;

               cmd.CommandText = "[dbo].[Insertfl_reportvchcolumn]";
               cmd.Parameters.AddWithValue("@freportid", freportid);
               cmd.Parameters.AddWithValue("@freportcolumn", freportcolumn);
               cmd.Parameters.AddWithValue("@faggregate", agregate);
               cmd.Parameters.AddWithValue("@fconvertion", convertion);
               cmd.Parameters.AddWithValue("@fquery", query);
               cmd.Parameters.AddWithValue("@fdecimal", fdeciaml);
               cmd.Parameters.AddWithValue("@fwidth", fwidth);
               cmd.Parameters.AddWithValue("@findex", findex);
               cmd.Parameters.AddWithValue("@ftotal", total);
               cmd.Parameters.AddWithValue("@fvisible", fvisible);
               cmd.Parameters.AddWithValue("@falies", falies);
               cmd.Parameters.AddWithValue("@fflg", fflg);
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

                   MessageBox.Show("Data Saved", "Manishee - report", MessageBoxButtons.OK, MessageBoxIcon.Error);

               }
               else
               {

                   MessageBox.Show("Not Saved, Try Again", "Manishee - report", MessageBoxButtons.OK, MessageBoxIcon.Error);


               }
               return 0;
           }
       }



       public bool Updatefl_reportvchcolumn(int freportid, string freportcolumn, string agregate, string convertion, string query, string fdeciaml, string fwidth, string findex, string total, string fvisible, string falies, string fflg)
       {

           int id = 0;
           try
           {
               con = connget.Getcompanyconnection();
               SqlCommand cmd = new SqlCommand();
               cmd.Connection = con;
               cmd.CommandType = CommandType.StoredProcedure;

               cmd.CommandText = "[dbo].[Updatefl_reportvchcolumn]";
               cmd.Parameters.AddWithValue("@freportid", freportid);
               cmd.Parameters.AddWithValue("@freportcolumn", freportcolumn);
               cmd.Parameters.AddWithValue("@faggregate", agregate);
               cmd.Parameters.AddWithValue("@fconvertion", convertion);
               cmd.Parameters.AddWithValue("@fquery", query);
               cmd.Parameters.AddWithValue("@fdecimal", fdeciaml);
               cmd.Parameters.AddWithValue("@fwidth", fwidth);
               cmd.Parameters.AddWithValue("@findex", findex);
                cmd.Parameters.AddWithValue("@ftotal", total);
               cmd.Parameters.AddWithValue("@fvisible", fvisible);
               cmd.Parameters.AddWithValue("@falies", falies);
               cmd.Parameters.AddWithValue("@fflg", fflg);
               cmd.Parameters.Add("@status", SqlDbType.Int);
               cmd.Parameters["@status"].Direction = ParameterDirection.Output;
               cmd.ExecuteNonQuery();

               int status = (int)cmd.Parameters["@status"].Value;
               con.Close();
               return true;
           }
           catch (Exception E)
           {
               MessageBox.Show("" + E);
               con.Close();
               return false;
           }
       }
      /* public int Getfl_report3000(DataGridView dgv_rpt,string voucherflg)
       {
           int index = 0;
           string qry = "";
           //int id = freportid;
           string right = "";
           DataTable coldt = new DataTable();
         
           try
           {
               //index = Convert.ToInt32(froleid.Text);
               con = connget.Getcompanyconnection();
               //qry = "select * from fl_report3000 ";
               SqlDataAdapter da = new SqlDataAdapter("select * from fl_report3000 where fflg=" + voucherflg + "", con);

               da.Fill(coldt);



               //x = coldt.Rows.Count;

               using (SqlDataReader reader = cmd.ExecuteReader())
               {
                   if (reader.Read())
                   {

                       freportcolumn = (string)(reader["freportcolumn"]);

                       fnametext = (string)(reader["fnametext"]);
                       fcolumntype = (string)(reader["fcolumntype"]);
                       fflg = (string)(reader["fflg"]);
                   }
               }

               

               dgv_rpt.DataSource = coldt;
               int cou = coldt.Rows.Count;

                   con.Close();

               return index;
           }
           catch (SqlException E)
           {
               con.Close();


               return 0;
           }
       }*/

        public string  comdetaile()
        {
            string comdetail = "";
            string cmdquery = "";
            try{
                 con = connget.Getcompanyconnection();
               //qry = "select * from fl_report3000 ";
                 cmdquery ="select fname,fcompanyaddress,fmobile from fl_companydetails where fmasterid=" + 1 + " ";
                // MessageBox.Show(cmdquery);
               SqlCommand cmd = new SqlCommand(cmdquery, con);
                   using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                      string  name = (string)(reader["fname"]);
                        string add = (string)(reader["fcompanyaddress"]);
                          string  mobile = (string)(reader["fmobile"]);
                           comdetail = name + "<>" + add + "<>" + mobile;
                    }
                   }

                   return comdetail;

            }
            catch{
                return "";
            }
        }




        public string view(string voucherflg)
        {
 string comdetail = "";
            string cmdquery = "";
            try
            {
                /*con = connget.Getcompanyconnection();
               // con = new SqlConnection("yourConnectionString");
                con.Open();
                string strSQLCommand = "CREATE view [dbo].[flview_datareport] as  WITH datareport   AS (SELECT fl_data.fvoucherno as InvoiceNo, convert(varchar,fl_data.fdate,103) as Date,(select fname from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitacc,fl_data.fdebitacc as fdebitacc1,(select faddress from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitaccaddress,(select (select fname from fl_city where fmasterid=fcity) from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitacccity,(select fpincode from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitaccpincode,(select fmobile from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitaccmobile,(select (select fname from fl_state where fmasterid=fstate ) from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitaccstate, (select fname from fl_productmaster where fmasterid=fl_data.fprodid) as fprodid,fl_data.fprodid as fprodid1, (select fname from fl_taxmaster where fmasterid=fl_data.ftax) as ftax, (select fname from fl_unitsmaster where fmasterid=fl_data.funit) as funit, fl_data.fqty as fqty, fl_data.frate as frate,fl_data.fgross as fgross, fl_screendata.fdisper as fdisper, fl_screendata.fdisval as fdisval, fl_screendata.fdisvalueper as fdisvalueper, fl_screendata.fdisvalueval as fdisvalueval, fl_screendata.fpackingper as fpackingper, fl_screendata.fpackingval as fpackingval, fl_screendata.ffreightper as ffreightper, fl_screendata.ffrieightval as ffrieightval, fl_screendata.fbeforetaxper0 as fbeforetaxper0, fl_screendata.fbeforetaxval0 as fbeforetaxval0, fl_screendata.fbeforetaxper1 as fbeforetaxper1, fl_screendata.fbeforetaxval1 as fbeforetaxval1, fl_screendata.fbeforetaxper2 as fbeforetaxper2, fl_screendata.fbeforetaxval2 as fbeforetaxval2, fl_screendata.fbeforetaxper3 as fbeforetaxper3, fl_screendata.fbeforetaxval3 as fbeforetaxval3, fl_screendata.fbeforetaxper4 as fbeforetaxper4,fl_screendata.fbeforetaxval4 as fbeforetaxval4, fl_screendata.fbeforetaxper5 as fbeforetaxper5, fl_screendata.fbeforetaxval5 as fbeforetaxval5, fl_screendata.fbeforetaxper6 as fbeforetaxper6, fl_screendata.fbeforetaxval6 as fbeforetaxval6, fl_screendata.fbeforetaxper7 as fbeforetaxper7, fl_screendata.fbeforetaxval7 as fbeforetaxval7, fl_screendata.fbeforetaxper8 as fbeforetaxper8, fl_screendata.fbeforetaxval8 as fbeforetaxval8, fl_screendata.fbeforetaxper9 as fbeforetaxper9, fl_screendata.fbeforetaxval9 as fbeforetaxval9, fl_screendata.fbeforetaxper10 as fbeforetaxper10, fl_screendata.fbeforetaxval10 as fbeforetaxval10, fl_screendata.fbeforetaxper11 as fbeforetaxper11, fl_screendata.fbeforetaxval11 as fbeforetaxval11, fl_screendata.fbeforetaxper12 as fbeforetaxper12,fl_screendata.fbeforetaxval12 as fbeforetaxval12, fl_screendata.fbeforetaxper13 as fbeforetaxper13,fl_screendata.fbeforetaxval13 as fbeforetaxval13, fl_screendata.fbeforetaxper14 as fbeforetaxper14, fl_screendata.fbeforetaxval14 as fbeforetaxval14, fl_screendata.fbeforetaxper15 as fbeforetaxper15, fl_screendata.fbeforetaxval15 as fbeforetaxval15, fl_screendata.fbeforetaxper16 as fbeforetaxper16, fl_screendata.fbeforetaxval16 as fbeforetaxval16, fl_screendata.fbeforetaxper17 as fbeforetaxper17, fl_screendata.fbeforetaxval17 as fbeforetaxval17, fl_screendata.fbeforetaxper18 as fbeforetaxper18, fl_screendata.fbeforetaxval18 as fbeforetaxval18, fl_screendata.fbeforetaxper19 as fbeforetaxper19, fl_screendata.fbeforetaxval19 as fbeforetaxval19, fl_screendata.fbeforetaxper20 as fbeforetaxper20, fl_screendata.fbeforetaxval20 as fbeforetaxval20, fl_screendata.ftaxableper as ftaxableper,fl_screendata.ftaxableval as ftaxableval,fl_screendata.fcgstper as fcgstper, fl_screendata.fcgstval as fcgstval, fl_screendata.fsgstper as fsgstper, fl_screendata.fsgstval as fsgstval, fl_screendata.figstper as figstper, fl_screendata.figstval as figstval, fl_screendata.fcessper as fcessper, fl_screendata.fcessval as fcessval, fl_screendata.ftaxper1 as ftaxper1, fl_screendata.ftaxval1 as ftaxval1, fl_screendata.ftaxper2 as ftaxper2, fl_screendata.ftaxval2 as ftaxval2, fl_screendata.ftaxper3 as ftaxper3, fl_screendata.ftaxval3 as ftaxval3, fl_screendata.ftaxper4 as ftaxper4, fl_screendata.ftaxval4 as ftaxval4, fl_screendata.ftaxper5 as ftaxper5, fl_screendata.ftaxval5 as ftaxval5, fl_screendata.ftaxper6 as ftaxper6, fl_screendata.ftaxval6 as ftaxval6, fl_screendata.ftaxper7 as ftaxper7, fl_screendata.ftaxval7 as ftaxval7, fl_screendata.ftaxper8 as ftaxper8, fl_screendata.ftaxval8 as ftaxval8, fl_screendata.ftaxper9 as ftaxper9, fl_screendata.ftaxval9 as ftaxval9, fl_screendata.ftaxper10 as ftaxper10, fl_screendata.ftaxval10 as ftaxval10, fl_screendata.faftertaxper1 as faftertaxper1, fl_screendata.faftertaxval1 as faftertaxval1, fl_screendata.faftertaxper2 as faftertaxper2, fl_screendata.faftertaxval2 as faftertaxval2, fl_screendata.faftertaxper3 as faftertaxper3, fl_screendata.faftertaxval3 as faftertaxval3, fl_screendata.faftertaxper4 as faftertaxper4, fl_screendata.faftertaxval4 as faftertaxval4, fl_screendata.faftertaxper5 as faftertaxper5, fl_screendata.faftertaxval5 as faftertaxval5, fl_screendata.faftertaxper6 as faftertaxper6, fl_screendata.faftertaxval6 as faftertaxval6, fl_screendata.faftertaxper7 as faftertaxper7, fl_screendata.faftertaxval7 as faftertaxval7, fl_screendata.faftertaxper8 as faftertaxper8, fl_screendata.faftertaxval8 as faftertaxval8, fl_screendata.faftertaxper9 as faftertaxper9, fl_screendata.faftertaxval9 as faftertaxval9, fl_screendata.faftertaxper10 as faftertaxper10, fl_screendata.faftertaxval10 as faftertaxval10, fl_screendata.faftertaxper11 as faftertaxper11, fl_screendata.faftertaxval11 as faftertaxval11, fl_screendata.faftertaxper12 as faftertaxper12, fl_screendata.faftertaxval12 as faftertaxval12, fl_screendata.faftertaxper13 as faftertaxper13, fl_screendata.faftertaxval13 as faftertaxval13,fl_screendata.faftertaxper14 as faftertaxper14, fl_screendata.faftertaxval14 as faftertaxval14, fl_screendata.faftertaxper15 as faftertaxper15, fl_screendata.faftertaxval15 as faftertaxval15, fl_screendata.fnettotalper as fnettotalper, fl_screendata.fnettotalval as fnettotalval,(select fGSTIN from fl_customermaster where fmasterid=fl_data.fdebitacc) as fdebitaccgstin,(select fname from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditacc,fl_data.fcreditacc as fcreditacc1,(select faddress from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditaccaddress,(select (select fname from fl_city where fmasterid=fcity) from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditacccity,(select fpincode from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditaccpincode,(select fmobile from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditaccmobile,(select (select fname from fl_state where fmasterid=fstate ) from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditaccstate,(select fGSTIN from fl_customermaster where fmasterid=fl_data.fcreditacc) as fcreditaccgstin,(select fname from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshipto,(select faddress from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshiptoaddress,(select fGSTIN from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshiptogstin ,(select (select fname from fl_state where fmasterid=fl_shiptomaster.fstate) from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshiptostate,(select (select fname from fl_city where fmasterid=fl_shiptomaster.fcity) from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshiptocity ,(select fmobile from fl_shiptomaster where fmasterid=fl_data.fshipto) as fshiptomobile,(select fHSNCode from fl_productmaster where fmasterid=fl_data.fprodid) as fHSNCode,(select fprintname from fl_productmaster where fmasterid=fl_data.fprodid) as fdesc,fl_screenfooter.fscreenper0 as fscreenper0, fl_screenfooter.fscreenvalue0 as fscreenvalue0, fl_screenfooter.fscreenper1 as fscreenper1, fl_screenfooter.fscreenvalue1 as fscreenvalue1, fl_screenfooter.fscreenper2 as fscreenper2, fl_screenfooter.fscreenvalue2 as fscreenvalue2, fl_screenfooter.fscreenper3 as fscreenper3, fl_screenfooter.fscreenvalue3 as fscreenvalue3, fl_screenfooter.fscreenper4 as fscreenper4, fl_screenfooter.fscreenvalue4 as fscreenvalue4, fl_screenfooter.fscreenper5 as fscreenper5, fl_screenfooter.fscreenvalue5 as fscreenvalue5, fl_screenfooter.fscreenper6 as fscreenper6, fl_screenfooter.fscreenvalue6 as fscreenvalue6, fl_screenfooter.fscreenper7 as fscreenper7, fl_screenfooter.fscreenvalue7 as fscreenvalue7, fl_screenfooter.fscreenper8 as fscreenper8, fl_screenfooter.fscreenvalue8 as fscreenvalue8, fl_screenfooter.fscreenper9 as fscreenper9, fl_screenfooter.fscreenvalue9 as fscreenvalue9, fl_screenfooter.fscreenper10 as fscreenper10, fl_screenfooter.fscreenvalue10 as fscreenvalue10, fl_screenfooter.fscreenper11 as fscreenper11, fl_screenfooter.fscreenvalue11 as fscreenvalue11, fl_screenfooter.fscreenper12 as fscreenper12, fl_screenfooter.fscreenvalue12 as fscreenvalue12, fl_screenfooter.fscreenper13 as fscreenper13, fl_screenfooter.fscreenvalue13 as fscreenvalue13, fl_screenfooter.fscreenper14 as fscreenper14, fl_screenfooter.fscreenvalue14 as fscreenvalue14, fl_screenfooter.fscreenper15 as fscreenper15, fl_screenfooter.fscreenvalue15 as fscreenvalue15, fl_screenfooter.fscreenper16 as fscreenper16, fl_screenfooter.fscreenvalue16 as fscreenvalue16,(select currName from fl_currency where currid=fl_header.fcurrency) as fcurrencyname,(select change from fl_currency where currid=fl_header.fcurrency) as fcurrencychange,(select fAccDecimal from fl_currency where currid=fl_header.fcurrency) as fcurrencyAccdecimal,CONVERT(varchar, fl_data.fduedate,103) as fduedate,(select fname from fl_productpricebook where fmasterid=fl_data.fpricebookid) as fpricebookid,(select fname from fl_costcentermaster where fmasterid=fl_data.fcostcenter) as fcostcenter,fl_data.fcostcenter as fcostcenter1,(select fname from fl_warehouse where fmasterid=fl_data.fwarehouse) as fwarehouse,fl_data.fwarehouse as fwarehouse1, (select fname from fl_paymentterms where fmasterid=fl_data.fpaymentterms) as fpaymentterms, fl_data.fconv as fconv,(select fname from fl_unitsmaster where fmasterid=fl_data.fbaseunit) as fbaseunit, fl_data.fmrp as fmrp,fl_customheader3000.fcustomid AS fcustomid,fl_customheader3000.fcustom1 AS fcustom1,fl_customheader3000.fcustom2 AS fcustom2,fl_customheader3000.fcustom3 AS fcustom3,fl_customheader3000.fcustom4 AS fcustom4,fl_customheader3000.fcustom5 AS fcustom5,fl_customheader3000.fcustom6 AS fcustom6,fl_customheader3000.fcustom7 AS fcustom7,fl_customheader3000.fcustom8 AS fcustom8,fl_customheader3000.fcustom9 AS fcustom9,fl_customheader3000.fcustom10 AS fcustom10,fl_customheader3000.fcustom11 AS fcustom11,fl_customheader3000.fcustom12 AS fcustom12,fl_customheader3000.fcustom13 AS fcustom13,fl_customheader3000.fcustom14 AS fcustom14,fl_customheader3000.fcustom15 AS fcustom15,fl_customheader3000.fcustom16 AS fcustom16,fl_customheader3000.fcustom17 AS fcustom17,fl_customheader3000.fcustom18 AS fcustom18,fl_customheader3000.fcustom19 AS fcustom19,fl_customheader3000.fcustom20 AS fcustom20,fl_customheader3000.fcustom21 AS fcustom21,fl_customheader3000.fcustom22 AS fcustom22,fl_customheader3000.fcustom23 AS fcustom23,fl_customheader3000.fcustom24 AS fcustom24,fl_customheader3000.fcustom25 AS fcustom25,fl_customheader3000.fcustom26 AS fcustom26,fl_customheader3000.fcustom27 AS fcustom27,fl_customheader3000.fcustom28 AS fcustom28,fl_customheader3000.fcustom29 AS fcustom29,fl_customheader3000.fcustom30 AS fcustom30,fl_extrabody3000.feid as feid,fl_extrabody3000.fextra1 as fextra1,fl_extrabody3000.fextra2 as fextra2,fl_extrabody3000.fextra3 as fextra3,fl_extrabody3000.fextra4 As fextra4,fl_extrabody3000.fextra5 as fextra5,fl_extrabody3000.fextra6 as fextra6,fl_extrabody3000.fextra7 as fextra7,fl_extrabody3000.fextra8 as fextra8,fl_extrabody3000.fextra9 as fextra9,fl_extrabody3000.fextra10 as fextra10,fl_extrabody3000.fextra11 as fextra11,fl_extrabody3000.fextra12 as fextra12,fl_extrabody3000.fextra13 as fextra13,fl_extrabody3000.fextra14 as fextra14,fl_extrabody3000.fextra15 as fextra15,fl_data.fbid as fbid, fl_data.ffinid as ffinid, fl_data.fvchindex as fvchindex,fl_data.fhid as fhid FROM fl_header INNER JOIN fl_data ON fl_header.hid = fl_data.fhid INNER JOIN fl_screendata ON fl_data.fbid = fl_screendata.fscreenid RIGHT JOIN fl_screenfooter ON fl_header.hid = fl_screenfooter.fscreenid  inner join fl_customheader3000 on fl_header.hid=fl_customheader3000.fcustomid inner join fl_extrabody3000 on fl_data.fbid=fl_extrabody3000.feid ) select * from datareport ";

                string temp = strSQLCommand.Replace("fl_customheader3000", "fl_customheader"+voucherflg+"");
                string temp1 = strSQLCommand.Replace("fl_extrabody3000", "fl_extrabody" + voucherflg + "");
                
                //MessageBox.Show(tem)
                SqlCommand command = new SqlCommand(strSQLCommand, con);
                string returnvalue = (string)command.ExecuteScalar();
                con.Close();*/


                return cmdquery;
              
            }
            catch
            {
                return "";
            }
        }



        public string formname(int voucherindex)
        {
            string formname="";
            string cmdquery = "";
            try
            {
                con = connget.Getcompanyconnection();
                //qry = "select * from fl_report3000 ";
                cmdquery = "select fTitle from fl_salesinvoicetransactionsettings where fvoucherindex=" + voucherindex + " ";

                SqlCommand cmd = new SqlCommand(cmdquery, con);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        formname = (string)(reader["fTitle"]);
                    }
                }



                return formname;
            }
            catch
            {
                return formname;
            }
        }


           }
}
