using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Data.Linq;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace Manishee
{
    interface IBankMaster
    {
        int InsertBankMaster(String name, String accno, String ifsccode, String bkname, String bkbranch, String bkaddress, int user);

        bool UpdateBankMaster(int masid, String name, String accno, String ifsccode, String bkname, String bkbranch, String bkaddress, int user);

        bool DeleteBankMaster(int mid);

        bool GetBankMasterFields(int mid, TextBox name, TextBox accno, TextBox ifsccode, TextBox bkname, TextBox bkbranch, TextBox bkaddress);

        int LoadBankMaster(DataGridView dgv);
    }

    class BankMasterClass : IBankMaster
    {
        Connection connget = new Connection();
        public SqlConnection con;




        public int InsertBankMaster(String name, String accno, String ifsccode, String bkname, String bkbranch, String bkaddress, int user)
        {
            int id = 0;
            try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertBankMaster]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@faccno", accno);
                cmd.Parameters.AddWithValue("@fifsccode", ifsccode);
                cmd.Parameters.AddWithValue("@fbkname", bkname);
                cmd.Parameters.AddWithValue("@fbkbranch", bkbranch);
                cmd.Parameters.AddWithValue("@fbkaddress", bkaddress);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fcreationdt", currdt);
                cmd.Parameters.AddWithValue("@fcreationtime", currdt);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);




                cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
                cmd.Parameters["@fmasterid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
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
                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Not Saved, Try Again", "Manishee - Bank Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return 0;
            }



        }



        public bool UpdateBankMaster(int masid,String name, String accno, String ifsccode, String bkname, String bkbranch, String bkaddress, int user)
        {
            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateBankMaster]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);

                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@faccno", accno);
                cmd.Parameters.AddWithValue("@fifsccode", ifsccode);
                cmd.Parameters.AddWithValue("@fbkname", bkname);
                cmd.Parameters.AddWithValue("@fbkbranch", bkbranch);
                cmd.Parameters.AddWithValue("@fbkaddress", bkaddress);

                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);

                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;



                cmd.ExecuteNonQuery();




                int stat = (int)cmd.Parameters["@status"].Value;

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


        public bool DeleteBankMaster(int mid)
        {
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_bankmaster where fmasterid=" + mid + "";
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


        public bool GetBankMasterFields(int mid, TextBox name, TextBox accno, TextBox ifsccode, TextBox bkname, TextBox bkbranch,TextBox  bkaddress)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetBankMasterFields]";
                cmd.Parameters.AddWithValue("@fmasid", mid);


                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faccno", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fifsccode", SqlDbType.VarChar, 100);
                cmd.Parameters["@fifsccode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbkname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fbkname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbkbranch", SqlDbType.VarChar, 100);
                cmd.Parameters["@fbkbranch"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbkaddress", SqlDbType.VarChar, 2000);
                cmd.Parameters["@fbkaddress"].Direction = ParameterDirection.Output;

                

                cmd.ExecuteNonQuery();




                String fname = (string)cmd.Parameters["@fname"].Value;
                name.Text = fname;

                String faccno = (string)cmd.Parameters["@faccno"].Value;
                accno.Text = faccno;

                String fifsccode = (string)cmd.Parameters["@fifsccode"].Value;
                ifsccode.Text = fifsccode;

                String fbkname = (string)cmd.Parameters["@fbkname"].Value;
                bkname.Text = fbkname;

                String fbkbranch = (string)cmd.Parameters["@fbkbranch"].Value;
                bkbranch.Text = fbkbranch;

                String fbkaddress = (string)cmd.Parameters["@fbkaddress"].Value;
                bkaddress.Text = fbkaddress;

                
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


        public int LoadBankMaster(DataGridView dgv)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_bankmaster where Id<>0 order by Name", con);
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
