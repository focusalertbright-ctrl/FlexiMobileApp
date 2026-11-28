using System;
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
    interface Icurrency
    {
        //Currency table
        int insert(String Name, String Code, String Symbol, String  Change, int AccDecimal, double Convrate, byte[] Image);
        bool Getcurrency(int id,  TextBox Name, TextBox Code, TextBox Symbol, TextBox Change, TextBox AccDecimal, TextBox Convrate);

        bool GetcurrencyPhoto(PictureBox image, int id);

        int Loadcurrencymaster(DataGridView dgv);

        void Getcurrencymaster(DataGridView DGV, String Search, String SearchText, String view);

        bool Update(int masid ,String Name, String Code, String Symbol, String Change, int AccDecimal, double Convrate,byte[] Image);

        bool Delete(int mid);

        String CheckDuplicateCode(String code, int masid, String Storeproc);
        String CheckDuplicate(String name, int masid, String Storeproc);

    }
    class CurrencyClass : Icurrency
    {

        Connection connget = new Connection();
        public SqlConnection con;
        public SqlCommand cmd;
        ICommonFunctions icomon = new CommonFunctionClass();
        GetRegistryValues getreg = new GetRegistryValues();

        public int insert(String Name, String Code, String Symbol,String  Change, int AccDecimal, double Convrate, byte[] Image)
        {
            int id = 0;
            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertcurrency]";
                //cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@currid", 1);
                cmd.Parameters.AddWithValue("@currName", Name);
                cmd.Parameters.AddWithValue("@currCode", Code);
                cmd.Parameters.AddWithValue("@currSymbol", Symbol);
                cmd.Parameters.AddWithValue("@change", Change);
                cmd.Parameters.AddWithValue("@fAccDecimal", AccDecimal);
                cmd.Parameters.AddWithValue("@fconvrate", Convrate);
                cmd.Parameters.AddWithValue("@currImage", Image);
                
                cmd.Parameters.Add("@fcurrencyid", SqlDbType.Int);
                cmd.Parameters["@fcurrencyid"].Direction = ParameterDirection.Output;
                SqlParameter returnParameter = cmd.Parameters.Add("@fcurrencyid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;
                cmd.ExecuteNonQuery();
                id = (int)returnParameter.Value;
                con.Close();
                return id;
            }
            catch (SqlException E)
            {
                con.Close();

              
                return 0;
            }


        }

        public  bool Getcurrency(int id, TextBox Name, TextBox Code,   TextBox Symbol, TextBox Change, TextBox AccDecimal, TextBox Convrate)
        {
            
        try
    {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getcurrency]";
                cmd.Parameters.AddWithValue("@currid", id);


                cmd.Parameters.Add("@currName", SqlDbType.VarChar, 50);
                cmd.Parameters["@currName"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@currCode", SqlDbType.VarChar, 50);
                cmd.Parameters["@currCode"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@currSymbol", SqlDbType.VarChar, 50);
                cmd.Parameters["@currSymbol"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@change", SqlDbType.VarChar, 50);
                cmd.Parameters["@change"].Direction = ParameterDirection.Output;



                cmd.Parameters.Add("@fAccDecimal", SqlDbType.Int);
                cmd.Parameters["@fAccDecimal"].Direction = ParameterDirection.Output;



                cmd.Parameters.Add("@fconvrate", SqlDbType.Float);
                cmd.Parameters["@fconvrate"].Direction = ParameterDirection.Output;


                cmd.ExecuteNonQuery();


                String fName = (string)cmd.Parameters["@currName"].Value;
                Name.Text = fName ;


                String fCode = (string)cmd.Parameters["@currCode"].Value;
                Code.Text = fCode;


                String fSymbol = (string)cmd.Parameters["@currSymbol"].Value;
                Symbol.Text = fSymbol;


                String fChange = (string)cmd.Parameters["@change"].Value;
                Change.Text = fChange;


                int fAccDecimal = (int)cmd.Parameters["@fAccDecimal"].Value;
                AccDecimal.Text = fAccDecimal.ToString ();


                double   fConvrate = (double   )cmd.Parameters["@fconvrate"].Value;
                Convrate.Text = fConvrate.ToString ();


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
    
       
        public bool GetcurrencyPhoto(PictureBox image, int id)
        {

            String sqlqry = "";

            try
            {
                con = connget.Getcompanyconnection();

                sqlqry = "select currImage from dbo.fl_currency where currid=" + id + "";
                SqlCommand cmd = new SqlCommand(sqlqry, con);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        byte[] pho = (byte[])(reader[0]);

                        if (pho == null)
                            image.Image = null;

                        {


                            Image Photos = icomon.ConvertByteToImage(pho);
                            image.Image = Photos;
                            image.SizeMode = PictureBoxSizeMode.StretchImage;


                        }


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


         public int Loadcurrencymaster(DataGridView dgv)
        {
            //load the dgv
           
                try
                {
                    con = connget.Getcompanyconnection();
                    SqlDataAdapter da = new SqlDataAdapter("select * from flview_currencymaster order by Name", con);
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

         public String CheckDuplicateCode(String code, int masid, String Storeproc)
         {

             try
             {
                 con = connget.Getcompanyconnection();
                 SqlCommand cmd = new SqlCommand();
                 cmd.Connection = con;
                 cmd.CommandType = CommandType.StoredProcedure;
                 cmd.CommandText = "[dbo].[" + Storeproc + "]";
                 cmd.Parameters.AddWithValue("@master", code);
                 cmd.Parameters.AddWithValue("@fmid", masid);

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
         public String CheckDuplicate(String name, int masid, String Storeproc)
         {

             try
             {

                 con = connget.Getcompanyconnection();
                 SqlCommand cmd = new SqlCommand();
                 cmd.Connection = con;
                 cmd.CommandType = CommandType.StoredProcedure;
                 cmd.CommandText = "[dbo].[" + Storeproc + "]";
                 cmd.Parameters.AddWithValue("@master", name);
                 cmd.Parameters.AddWithValue("@currid", masid);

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



         public void Getcurrencymaster(DataGridView DGV, String Search, String SearchText, String view)
         {
             String query = "";

             try
             {

                 con = connget.Getcompanyconnection();

                 // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                 //  MessageBox.Show("select " + Search + " from flview_financemasterlist WHERE " + Search + " LIKE '%"+ SearchText +" %'  order by " + Search + "");

                 query = "select * from " + view + " WHERE " + Search + " LIKE '" + SearchText + "%' and id<>0  order by " + Search + "  asc";

                 // query = "select * from " + view + " WHERE " + Search + " LIKE '%" + SearchText + "%'  order by " + Search + " asc";

                 //MessageBox.Show(query);

                 SqlDataAdapter da = new SqlDataAdapter(query, con);

                 DataTable dt = new DataTable();



                 da.Fill(dt);
                 DGV.DataSource = dt;

                 // DGV.ClearSelection();

             }

             catch (Exception E)
             {
                 con.Close();



             }

         }

         public bool Delete(int mid)
         {
             //delete the data in table
             String sqlqry = "";
             try
             {
                 con = connget.Getcompanyconnection();
                 sqlqry = "delete from dbo.fl_currency where currid=" + mid + "";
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

         public bool Update(int masid ,String Name, String Code, String Symbol, String Change, int AccDecimal, double Convrate,byte[] Image)
         {


             try
             {
                 //update the data in table
                 con = connget.Getcompanyconnection();
                 SqlCommand cmd = new SqlCommand();
                 cmd.Connection = con;
                 cmd.CommandType = CommandType.StoredProcedure;
                 cmd.CommandText = "[dbo].[Updatecurrency]";
                 cmd.Parameters.AddWithValue("@currid", masid);
                 cmd.Parameters.AddWithValue("@currName", Name);
                 cmd.Parameters.AddWithValue("@currCode", Code);
                 cmd.Parameters.AddWithValue("@currSymbol", Symbol);
                 cmd.Parameters.AddWithValue("@change", Change);
                 cmd.Parameters.AddWithValue("@fAccDecimal", AccDecimal);
                 cmd.Parameters.AddWithValue("@fconvrate", Convrate);
                 cmd.Parameters.AddWithValue("@currImage", Image);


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


    
      
    
             
            
      
    }
}


         
    

    
    

         
    
   


