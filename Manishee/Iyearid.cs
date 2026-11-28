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
    interface Iyearid
    {

        int yeaid(DataGridView dgv_year);
        string Yid(DataGridView dgv_year);

        string mainyid(string fdte, string endte);
    }



    class fl_yeaidchanged : Iyearid
{
    Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        string val = "";
        string fromdt = "";
        string todt = "";
        public int yeaid(DataGridView dgv_year)
        {
            int index = 0;
            
            try
            {
                con = connget.Getcompanyconnection();
                double bal = 0;



                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,fname,convert(varchar, fstdate, 103) as fstdate,convert(varchar, fenddt, 103) as fenddt from fl_finacialyear where fmasterid!=0", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv_year.DataSource = dt;
                int cnt = dgv_year.Rows.Count;
                string ct = "";
                int i = 0;
                int count = 0;


                con.Close();
                return 0;

            }
            catch
            {

                con.Close();
                return 0;

            }
        }

        public string Yid(DataGridView dgv_year)
        {
            int index = 0;
            string strid = "";
           
            try
            {
               

                int rowindex = dgv_year.CurrentRow.Index;
                string cmdquery = " ";
                int a = dgv_year.Rows.Count;
               
                val = dgv_year.CurrentRow.Cells["fmasterid"].Value.ToString();
               // MessageBox.Show(val);

                fromdt = dgv_year.CurrentRow.Cells["fname"].Value.ToString();
               

                return val;

            }
            catch
            {

                return "";
            }
        }

        public string mainyid(string fdte,string endte)
        {
            string frmdt = "";
            string todate = "";
            try
            {

                fdte = fromdt;
                endte = todt;


                return frmdt;

            }

            catch
            {
                return "";
            }
        }
}
}
