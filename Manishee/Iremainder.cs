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
    interface Iremainder
    {

        //DataTable LoadDataIntoDataGridView(DataGridView dgv);
        //DataTable GetRemainderDate();
        DataTable GetRemainderData();

        bool clearows(string fmasterid, string fname, string fdescription, DateTime fperiodicremainderdate);

        bool DeleteRecord(string fflagValue);
        bool ClearColumns(int fmasterid, string fname, string fdescription, DateTime fremainderdate);


      //  bool Getloadata(int fmasterid, TextBox mid, TextBox name, TextBox Description, DateTimePicker reaminderdate, ComboBox periodicremainderdate, TextBox fperiodicbefore);
       
        //int insert(string fname, string fdescription,  DateTime  fremainder ,DateTime  fperiodicremainderdate, int fflags);//remainders

        int insert(string fname, string fdescription, DateTime fremainder, DateTime fperiodicremainderdate, int fflags, int fperiodicdays, int fperiodicbefore, int flastdate);

        //bool update(int fmasterid, string fname, string fdescription, DateTime fremainder, DateTime fperiodicremainderdate, int fflags);//remainders
        bool update(int fmasterid, string fname, string fdescription, DateTime fremainder, DateTime fperiodicremainderdate, int fflags, int fperiodicdays, int fperiodicbefore, int flastdate);

        DataTable LoadDataIntoDataGridView(DataGridView dgv);
        DateTime ConvertManisheeDateFormat(String dt);//remainders

        bool Delete(int fmasterid);//remainders

        void GetfileList(DataGridView DGV, String Search, String SearchText, String view);//remainders

        int LoadUser(DataGridView dgv);//remainders

        bool IsToShowRow(DataRow row);

        String CheckDuplicate(String name, int mid, String Storeproc);//remaidners
        //int insertname(string fname, string fdescription, DateTime fremainder, DateTime fperiodicremainderdate, int fflags);//new
       
        
        //bool IsToShowRow(DataRow row);

        String CheckDuplicate(String name, int flg, int mid, String Storeproc);

        int LoadUserdata(DataGridView dgv);

       

        bool Getloadd(int fmasterid, TextBox mid, TextBox name, TextBox Description, DateTimePicker reaminderdate, ComboBox periodicremainderdate, TextBox fperiodicbefore);
    }

    class remainder : Iremainder
    {
        Connection connget = new Connection();
        public SqlConnection con;
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        //string connectionString = "Data Source=.;Initial Catalog=Manishee00001;User ID=sa;Password=focus@123";


        public DataTable LoadDataIntoDataGridView(DataGridView dgv)
        {
            DataTable dt = new DataTable();

            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_remainders  where Flags=1 ORDER BY Remainderdate ASC, PeriodicDate ASC", con);
                da.Fill(dt);
                dgv.DataSource = dt;
                int cnt = dgv.Rows.Count;
                con.Close();
            }
            catch (Exception E)
            {
                MessageBox.Show("Error"+E);
                con.Close();
               
            }

            return dt;
        }

        public DataTable GetRemainderData()
        {
            DataTable dt = new DataTable();
            try
            {
                
                DateTime dy = DateTime.Now;
                String date = dy.Date.ToString("yyyy-MM-dd");
                using (SqlConnection con = connget.Getcompanyconnection())
                {
                    SqlDataAdapter sda = new SqlDataAdapter(@"Declare @fdate date='" + date + "'; WITH CTE AS ( SELECT fmasterid, DATEDIFF(day, @fdate, fremainderdate) AS diff FROM fl_remainder) SELECT fl_remainder.fmasterid AS id, ROW_NUMBER() OVER (ORDER BY fl_remainder.fremainderdate ASC, fl_remainder.fname) AS SNo, fl_remainder.fname AS fname, fl_remainder.fdescription AS fdescription, CONVERT(varchar(max), fl_remainder.fremainderdate, 103) AS fremainderdate, fl_remainder.fperiodicdays, fl_remainder.fperiodicbefore, fl_remainder.flastdate FROM fl_remainder INNER JOIN CTE ON CTE.fmasterid = fl_remainder.fmasterid WHERE CTE.diff <= fl_remainder.fperiodicbefore", con);
                  //  MessageBox.Show("Declare @fdate date='" + date + "'; WITH CTE AS ( SELECT fmasterid, DATEDIFF(day, @fdate, fremainderdate) AS diff FROM fl_remainder) SELECT fl_remainder.fmasterid AS id, ROW_NUMBER() OVER (ORDER BY fl_remainder.fremainderdate ASC, fl_remainder.fname) AS SNo, fl_remainder.fname AS fname, fl_remainder.fdescription AS fdescription, CONVERT(varchar(max), fl_remainder.fremainderdate, 103) AS fremainderdate, fl_remainder.fperiodicdays, fl_remainder.fperiodicbefore, fl_remainder.flastdate FROM fl_remainder INNER JOIN CTE ON CTE.fmasterid = fl_remainder.fmasterid WHERE CTE.diff <= fl_remainder.fperiodicbefore");
                    //SqlDataAdapter sda = new SqlDataAdapter("select * from fl_remainder", con);
                  //MessageBox.Show("Declare @fdate date='" + date + "';Declare @t table(mid int,fremdate date);Declare @t1 table(diff int,mid int);insert into @t(mid,fremdate)select fmasterid,fremainderdate from fl_remainder;insert into @t1(diff,mid)select DATEDIFF(day,@fdate,fremdate) as diff,mid from @t;select fl_remainder.fmasterid as id,ROW_NUMBER() over(order by fl_remainder.fremainderdate ASC,fl_remainder.fname)as SNo,fl_remainder.fname as fname,fl_remainder.fdescription as fdescription,convert(varchar(max),fl_remainder.fremainderdate,103) as fremainderdate,fperiodicdays,fperiodicbefore,flastdate from fl_remainder inner join @t1 t on t.mid=fl_remainder.fmasterid where t.diff<=fl_remainder.fperiodicbefore");
                    sda.Fill(dt);
                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting data: " + ex.Message);
                
            }
            return dt;
        }

        

        public bool DeleteRecord(string fflagValue)
        {
            try
            {
               
                con = connget.Getcompanyconnection();
                string deleteQuery = "DELETE fl_remainder WHERE fflags = @fflags";

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                    { 
                        cmd.Parameters.AddWithValue("@fflags", fflagValue);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record:" + ex.Message);
                return false;
            }
        }

        public bool ClearColumns(int fmasterid, string fname, string fdescription, DateTime fremainderdate)
        {

            try
            {
                string formattedReminderDate = fremainderdate.ToString("yyyy-MM-dd");

                using (SqlConnection con = connget.Getcompanyconnection())
                {
                    string updateQuery = "UPDATE fl_remainder SET fname=@fname, fdescription=@fdescription, fremainderdate=@fremainderdate WHERE fmasterid=@fmasterid";

                    //MessageBox.Show(updateQuery);

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                        cmd.Parameters.AddWithValue("@fname", fname);
                        cmd.Parameters.AddWithValue("@fdescription", fdescription);
                        cmd.Parameters.AddWithValue("@fremainderdate", fremainderdate);
                        //cmd.Parameters.AddWithValue("@fperiodicdays", fperiodicdays); 

                      
                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception: " + ex.Message);
                return false;
            }
        }


        public bool clearows(string fmasterid, string fname, string fdescription, DateTime fperiodicremainderdate)
        {
            try
            {
                con = connget.Getcompanyconnection();
                string updateQuery = "UPDATE fl_remainder SET fflags = 0 WHERE fmasterid = @fmasterid";

                using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                {
                    cmd.Parameters.AddWithValue("@fmasterid", fmasterid);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception: " + ex.Message);
                MessageBox.Show("Error clearing columns: " + ex.Message);
                return false;
            }
        }


        

        public bool IsToShowRow(DataRow row)
        {
            DateTime fremainderDate = Convert.ToDateTime(row["fremainderdate"]);

            DateTime fperiodicDate = row.Table.Columns.Contains("fperiodicremainderdate") && row["fperiodicremainderdate"] != DBNull.Value
                ? Convert.ToDateTime(row["fperiodicremainderdate"])
                : DateTime.MinValue;

            DateTime currentDate = DateTime.Now;

            return (fremainderDate <= currentDate.AddDays(-7) || (fperiodicDate != DateTime.MinValue && fperiodicDate <= currentDate.AddDays(-7)))
                && row["fflags"] != DBNull.Value && row["fflags"].ToString() == "1";
        }

        //frm_remainders start


        public int insert(string fname, string fdescription, DateTime fremainder, DateTime fperiodicremainderdate, int fflags, int fperiodicdays, int fperiodicbefore,int flastdate)
        {
           
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertRemainder]";
                cmd.Parameters.AddWithValue("@fmasid",1);
                cmd.Parameters.AddWithValue("@fname", fname);
                cmd.Parameters.AddWithValue("@fdescription", fdescription);
                cmd.Parameters.AddWithValue("@fremainderdate", fremainder);
                cmd.Parameters.AddWithValue("@fperiodicremainderdate", fperiodicremainderdate);

                cmd.Parameters.AddWithValue("@fflags", 1);
                cmd.Parameters.AddWithValue("@fperiodicdays", fperiodicdays);
                cmd.Parameters.AddWithValue("@fperiodicbefore", fperiodicbefore);
                cmd.Parameters.AddWithValue("@flastdate", 31);



                cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
                cmd.Parameters["@fmasterid"].Direction = ParameterDirection.Output;
                SqlParameter returnParameter = cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                object k = cmd.ExecuteScalar();

                int Count = (k == null ? -1 : Convert.ToInt32(k.ToString()));

                int id = (int)returnParameter.Value;

                con.Close();

                return id;
            }
            catch (Exception E)
            {
                MessageBox.Show("Error"+E);
                return 0;
            }
        }

      

        private int GetMasterId()
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT MAX(fmasterid) FROM fl_remainder";

                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value)
                { 
                    return Convert.ToInt32(result) + 1;
                }
                else
                {
                    return 1;
                }
            }
            catch (Exception ex)
            {
               
                MessageBox.Show("Error getting max fmasid from database: " + ex.Message);
                return -1; 
            }
            
        }

        public bool update(int fmasterid, string fname, string fdescription, DateTime fremainder, DateTime fperiodicremainderdate, int fflags, int fperiodicdays, int fperiodicbefore, int flastdate)
        {
            try
            {
                //update the data in table
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateRemainder]";
                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                cmd.Parameters.AddWithValue("@fname", fname);
                cmd.Parameters.AddWithValue("@fdescription", fdescription);
                cmd.Parameters.AddWithValue("@fremainderdate", fremainder);
                cmd.Parameters.AddWithValue("@fperiodicremainderdate", fperiodicremainderdate);
                cmd.Parameters.AddWithValue("@fflags", fflags);

                cmd.Parameters.AddWithValue("@fperiodicdays", fperiodicdays);
                cmd.Parameters.AddWithValue("@fperiodicbefore", fperiodicbefore);
                cmd.Parameters.AddWithValue("@flastdate", 31);


                cmd.Parameters.Add("@Status", SqlDbType.Int);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@Status", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                object k = cmd.ExecuteScalar();

                int Count = (k == null ? -1 : Convert.ToInt32(k.ToString()));

                int id = (int)returnParameter.Value;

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


        public bool Getloadd(int fmasterid,TextBox mid, TextBox name, TextBox Description, DateTimePicker reaminderdate, ComboBox periodicremainderdate,TextBox fperiodicbefore)
        {
            try
            {
               con = connget.Getcompanyconnection();

                string cmdquery = "";

                cmdquery = "select fmasterid,fname,fdescription,fremainderdate,fperiodicremainderdate,fperiodicdays,fperiodicbefore from fl_remainder where fmasterid='" + fmasterid + "'";

     

                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int masid = (int)(reader["fmasterid"]);
                        mid.Text = Convert.ToString(masid);

                        string nme = (string)(reader["fname"]);
                        name.Text = nme;

                        string des = (string)(reader["fdescription"]);
                        Description.Text = des;

                        DateTime dtrem = (DateTime)(reader["fremainderdate"]);
                        reaminderdate.Value = dtrem;

                        int dtpiriod = (int)(reader["fperiodicdays"]);
                        //string vchr = dtpiriod.ToString();
                       
                        periodicremainderdate.SelectedIndex = dtpiriod;

                        int remainbefore = (int)(reader["fperiodicbefore"]);
                        fperiodicbefore.Text = Convert.ToString(remainbefore);



                    }
                }
                return true;
            }
            catch 
            {
                return false;
            }
        }

        public bool Getloadata(int fmasterid, TextBox mid, TextBox name, TextBox Description, DateTimePicker reaminderdate, ComboBox periodicremainderdate, TextBox fperiodicbefore)
        {
           
             try
            {

                string fname = "";
                string fdescription = "";
                DateTime fremainderdate = DateTime.MinValue;
                DateTime fperiodicremainderdate = DateTime.MinValue;
                int fflags = 0;
                int fperiodicdays = 0;
                int fperiodicbeforeValue = 0;
                int flastdate = 0;
                int fmasteridOut = 0;

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

             using (SqlCommand command = new SqlCommand("GetRemainder", con))
             {
               
                command.CommandType = System.Data.CommandType.StoredProcedure;

               
                command.Parameters.AddWithValue("@fmasid", fmasterid);
                command.Parameters.Add("@fname", System.Data.SqlDbType.VarChar, 100).Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add("@fdescription", System.Data.SqlDbType.VarChar, -1).Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add("@fremainderdate", System.Data.SqlDbType.Date).Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add("@fperiodicremainderdate", System.Data.SqlDbType.Date).Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add("@fflags", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add("@fperiodicdays", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add("@fperiodicbefore", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add("@flastdate", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;
                command.Parameters.Add("@fmasterid", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.Output;


            
                command.ExecuteNonQuery();

               
                fname = command.Parameters["@fname"].Value.ToString();
                fdescription = command.Parameters["@fdescription"].Value.ToString();
                fremainderdate = (DateTime)command.Parameters["@fremainderdate"].Value;
                fperiodicremainderdate = (DateTime)command.Parameters["@fperiodicremainderdate"].Value;
                fflags = (int)command.Parameters["@fflags"].Value;
                fperiodicdays = (int)command.Parameters["@fperiodicdays"].Value;
                fperiodicbeforeValue = (int)command.Parameters["@fperiodicbefore"].Value;
                flastdate = (int)command.Parameters["@flastdate"].Value;
                fmasteridOut = (int)command.Parameters["@fmasterid"].Value;
            }

            
            mid.Text = fmasteridOut.ToString();
            name.Text = fname;
            Description.Text = fdescription;
            reaminderdate.Value = fremainderdate;
           
            periodicremainderdate.SelectedItem = fperiodicremainderdate.ToString();

            fperiodicbefore.Text = (fperiodicbeforeValue == 0) ? "" : fperiodicbeforeValue.ToString();

           
            return true;
            
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }



        public bool Delete(int fmasterid)
        {
            //delete the data in table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_remainder where fmasterid=" + fmasterid + "";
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


        public void GetfileList(DataGridView DGV, String Search, String SearchText, String view)
        {
            String query = "";

            try
            {

                con = connget.Getcompanyconnection();

                //query = "select fmasterid,fname ,fdescription from " + view + " WHERE " + Search + " LIKE '" + SearchText + "%' and fmasterid<>0 and fflg=1 order by " + Search + "  asc";


                query = "select * from " + view + " WHERE " + Search + " LIKE '" + SearchText + "%' and Id<>0 and Flags=1 order by " + Search + "  asc";


                //MessageBox.Show(query);
                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();



                da.Fill(dt);
                DGV.DataSource = dt;

                // DGV.ClearSelection();

            }

            catch (Exception E)
            {
                MessageBox.Show("Error"+E);
                con.Close();



            }

        }


        public int LoadUser(DataGridView dgv)
        {
            //load the dgv

            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_remainders WHERE Flags = 1 ", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                int cnt = dgv.Rows.Count;
                con.Close();
                return cnt;
            }
            catch (Exception E)
            {
                MessageBox.Show("Error" + E);
                con.Close();
                return 0;
            }
        }

        public int LoadUserdata(DataGridView dgv)
        {
            //load the dgv

            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM flview_remainders WHERE Flags = 1 ORDER BY CONVERT(DATE, [Remainder Date], 103) ", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                int cnt = dgv.Rows.Count;
                con.Close();
                return cnt;
            }
            catch (Exception E)
            {
                MessageBox.Show("Error" + E);
                con.Close();
                return 0;
            }
        }


        public DateTime ConvertManisheeDateFormat(String dt)
        {


            // DateTime outtime = DateTime.ParseExact(dt, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            CultureInfo provider = CultureInfo.InvariantCulture;

            DateTime outtime;

            DateTime.TryParseExact(dt, "yyyy/MM/dd", provider, DateTimeStyles.None, out outtime);

            return outtime;
        }

        public String CheckDuplicate(String name, int mid, String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", name);
                cmd.Parameters.AddWithValue("@fmid", mid);

                cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fflags", SqlDbType.Int);
                cmd.Parameters["@fflags"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (string)cmd.Parameters["@Status"].Value;

             


                con.Close();

                return result;

            }

            catch (Exception E)
            {

                MessageBox.Show("Error checking duplicate: " + E);
                con.Close();

                return "Y";

            }


        }



        public String CheckDuplicate(String name,int flg, int mid, String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", name);
                cmd.Parameters.AddWithValue("@flg", flg);
                cmd.Parameters.AddWithValue("@fmid", mid);

                cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (string)cmd.Parameters["@Status"].Value;



                con.Close();

                return result;

            }

            catch (Exception E)
            {
                con.Close();

                return "Y";

            }


        }
       
        //end fl_remainders
    }
}