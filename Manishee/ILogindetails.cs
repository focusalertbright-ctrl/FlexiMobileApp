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

namespace Manishee
{
    interface ILogindetails
    {
        int LoadLoginDetails(DataGridView dgv);
    }
    class LogindetailsClass : ILogindetails
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;

        public int LoadLoginDetails(DataGridView dgv)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_logindetails", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                int cnt = dgv.Rows.Count;
                con.Close();
                return cnt;
            }
            catch (Exception E)
            {
                con.Close();
                return 0;
            }
        }

    }
}
