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
    interface Ireportsetting
    {

       // int reportsetting(DataGridView dgv_report,int i);

        String Getreport(String columnname, String table,string vouchertype);

        bool Insertfl_reportsetting(int id, string name, string query1, string query2,string query3, string type, string index);
        String Settingvalue(String value, String FirstString);

        string Settingname(String value, String FirstString);
        string name(string vouchertype);
        string index(string vouchertype);
       // bool Updatefl_reportsetting(int id, string query, string type, string index);

        string  cusheader();

        string salesinvname(int cn);

    }



    class fl_reportsetting : Ireportsetting
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        IData icomm = new fl_dataClass();
        /*public int reportsetting(DataGridView dgv_report,int i)
        {
            
            try
            {
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select  from fl_salesinvoicetransactionsettings ", con);

                //SqlDataAdapter d = new SqlDataAdapter("select fRef  from fl_billadjust ", con);
                
                DataTable dt = new DataTable();
                
               // dt.Rows.Add(row);
                da.Fill(dt);
                
                dgv_report.DataSource=dt;
               

              

                
                con.Close();
                return 0;

            }
            catch
            {
                con.Close();
                return 0;
            }
        }*/

        public String Getreport(String columnname, String table, string vouchertype)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + columnname + " from " + table + " where fvoucherindex="+vouchertype+"", con);

                

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return "";
            }

        }
        public string name(string vouchertype)
        {
            string nme = "";
            string rolname = "";
            try
            {


                con = connget.Getcompanyconnection();
                nme = "select name from fl_reportsetting where id="+vouchertype+"";
                SqlCommand cmd = new SqlCommand(nme, con);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        rolname = (string)(reader["name"]);
                       
                    }
                }
                cmd.ExecuteNonQuery();
                con.Close();
                return rolname;
            }
            catch (Exception E)
            {
                con.Close();
                return rolname;

            }
        }

        public string index(string vouchertype)
        {
            string idx = "";
            string indx = "";
            
            try
            {


                con = connget.Getcompanyconnection();
                idx = "select indexs from fl_reportsetting where id=" + vouchertype + "";
                SqlCommand cmd = new SqlCommand(idx, con);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        indx = (string)(reader["indexs"]);

                    }
                }
                cmd.ExecuteNonQuery();
                con.Close();
                return indx;
            }
            catch (Exception E)
            {
                con.Close();
                return indx;

            }
        }
        public bool Insertfl_reportsetting(int id,string name, string query1,string query2,string query3,string type,string index)
        {
           
            int i = 0;
            string res = "";
             
             /*con = connget.Getcompanyconnection();

             SqlCommand command = new SqlCommand("select indexs from fl_reportsetting ", con);



                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        String result = reader.GetString(0);
                       
                            res += result + ",";
                        
                        

                    }
                }
                string[] separators = { "," };
                // String[] strlist = femail.Split(';');
                String[] strlist = res.Split(separators, StringSplitOptions.RemoveEmptyEntries);

                int a = strlist.Count();
                for (int j = 0; j < a;j++ )

                {
                    if (strlist[j].ToString() == index)
                    {
                        return i;
                    }
                }*/
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertfl_reportsetting]";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@query1", query1);
                cmd.Parameters.AddWithValue("@query2", query2);
                cmd.Parameters.AddWithValue("@query3", query3);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@indexs", index);

                cmd.Parameters.Add("@dataid", SqlDbType.Int);
                cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                cmd.ExecuteNonQuery();
                i = (int)returnParameter.Value;



                con.Close();

                return true;


              

            }
            catch (SqlException E)
            {
                con.Close();

                if (E.Number == 2627)
                {
                    //Violation of primary key. Handle Exception

                    MessageBox.Show("Data Saved", "Manishee - Reportsetting", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Reportsetting", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                return false;
            }

        }


       /* public bool Updatefl_reportsetting(int id, string query, string type, string index)
        {
            try
            {
                //update the data in table
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updatefl_reportsetting]";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@query", query);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@indexs", index);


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
        }*/


        public String Settingvalue(String value, String FirstString)
        {
            try
            {


                String middle = "";
                String LastString = ",";

                string FinalString;
                int Pos1 = value.IndexOf(FirstString);
                if (Pos1 == -1)
                {
                    FinalString = "";
                }
                else
                {
                    Pos1 = value.IndexOf(FirstString) + FirstString.Length;
                    middle = value.Substring(Pos1);

                    // MessageBox.Show(middle);


                    int Pos2 = middle.IndexOf(LastString);
                    FinalString = value.Substring(Pos1, Pos2);
                }
                return FinalString;

            }

            catch (Exception E)
            {
                return "";
            }
        }



        public String Settingname(String value, String FirstString)
        {
            try
            {


                String middle = "";
                String LastString = ",";

                string FinalString;
                int Pos1 = value.IndexOf(FirstString);
                if (Pos1 == -1)
                {
                    FinalString = "";
                }
                else
                {
                    Pos1 = value.IndexOf(FirstString) + FirstString.Length;
                    middle = value.Substring(Pos1);

                    // MessageBox.Show(middle);


                    int Pos2 = middle.IndexOf(LastString);
                    FinalString = value.Substring(Pos1, Pos2);
                }
                return FinalString;

            }

            catch (Exception E)
            {
                return "";
            }
        }


        public string cusheader()
        {
            string cushead = "";
            try
            {


                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select  *from fl_customheader where fcustomid=1 ", con);



                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {

                        String result1 = (string)(reader["fcustom1"]);
                        String result2 = (string)(reader["fcustom2"]);
                        String result3 = (string)(reader["fcustom3"]);
                        String result4 = (string)(reader["fcustom4"]);

                        String result5 = (string)(reader["fcustom5"]);
                        String result6 = (string)(reader["fcustom6"]);
                        String result7 = (string)(reader["fcustom7"]);
                        String result8 = (string)(reader["fcustom8"]);
                        String result9 = (string)(reader["fcustom9"]);
                        String result10 = (string)(reader["fcustom10"]);
                        String result11 = (string)(reader["fcustom11"]);
                        String result12 = (string)(reader["fcustom12"]);
                        String result13 = (string)(reader["fcustom13"]);
                        String result14 = (string)(reader["fcustom14"]);
                        String result15 = (string)(reader["fcustom15"]);
                        String result16 = (string)(reader["fcustom16"]);
                        String result17 = (string)(reader["fcustom17"]);
                        String result18 = (string)(reader["fcustom18"]);
                        String result19 = (string)(reader["fcustom19"]);
                        String result20 = (string)(reader["fcustom20"]);
                        String result21 = (string)(reader["fcustom21"]);
                        String result22 = (string)(reader["fcustom22"]);
                        String result23 = (string)(reader["fcustom23"]);
                        String result24 = (string)(reader["fcustom24"]);
                        String result25 = (string)(reader["fcustom25"]);
                        String result26 = (string)(reader["fcustom26"]);
                        String result27 = (string)(reader["fcustom27"]);
                        String result28 = (string)(reader["fcustom28"]);
                        String result29 = (string)(reader["fcustom29"]);
                        String result30 = (string)(reader["fcustom30"]);



           cushead += result1 + "," + result2 + "," + result3 + "," + result4 + "," + result5 + "," + result6 + "," + result7 + "," + result8 + "," + result9 + "," + result10 + ","
                            + result11 + "," + result12 + "," + result13 + "," + result14 + "," + result15 + "," + result16 + "," + result17 + "," + result18 + "," + result19+
                            "," + result20 + "," + result21 + "," + result22 + "," + result23 + "," + result24 + "," + result25 + "," + result26 + "," + result27 + "," + result28+
                            "," + result29 + "," + result30;
                            



                    }
                }
                return cushead;
            }
            catch (Exception E)
    {
        return "";
    }
        }

        public string salesinvname(int cn)
        {
             string cushead = "";
             try
             {


                 con = connget.Getcompanyconnection();

                 SqlCommand command = new SqlCommand("select  *from fl_salesinvoicetransactionsettings where fvoucherindex=3000 ", con);



                 using (SqlDataReader reader = command.ExecuteReader())
                 {
                     while (reader.Read())
                     {
                          cushead = (string)(reader["fcustom"+cn+"Text"]);
                     }
                 }
             
             return cushead;
            }
            catch (Exception E)
    {
        return "";
    }
        }
        }
        
    

}
