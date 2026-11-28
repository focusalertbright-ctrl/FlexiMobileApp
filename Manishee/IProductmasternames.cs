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

using System.Windows.Forms.DataVisualization.Charting;

namespace Manishee
{
    interface IProductmasterforpname
    {
        bool LoadmasterForDgvCmbproduct(DataGridViewComboBoxColumn cmb, String view, String storedprocedure, string pitem);

        int AccountSearch(String StoreProc);

        int LoadmasterForDgvCmbprorbtnselect(string vno, int vindex);

        String CheckDuplicatebarcode(String name, int mid, String Storeproc);



        String CheckDuplicatebarcode1(String name, int mid, String Storeproc);

        int flg();


        int rowcheck(string vno, int vindex);

        int productbarcodeenable();

        int productbarcode1enable();


        int GetMasterproductFieldInteger(String columnname, String table);
    }




    class productmasterpname : IProductmasterforpname
    {

        String decimalzero = "";



        String p1;

        int curencyid = 0;

        //frm_accountsearch tabledetail = new frm_accountsearch();
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;



        IAccountMaster iaccmas = new AccountMasterClass();
        IShiptoMaster ishipto = new ShiptoMasterClass();
        // ICostcenterMaster icostcenter = new CostcenterMasterClass();
        GetRegistryValues getreg = new GetRegistryValues();
        public bool LoadmasterForDgvCmbproduct(DataGridViewComboBoxColumn cmb, String view, String storedprocedure, string pitem)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("" + storedprocedure + "");

                String srrchfld = "";

                if (srch == 0)
                {






                  
                     if (pitem == "1")
                    {
                        srrchfld = "Barcode";
                    }

                    else if (pitem == "2")
                    {
                        srrchfld = "Barcode2";
                    }

                }

                else
                {
                    srrchfld = "code";

                }



                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",mid from " + view + " where GrpChk=0 and  " + srrchfld + " !=''  or mid=0  order by " + srrchfld + "", con);
               
                DataTable dt = new DataTable();
               

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "mid";

            

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public int AccountSearch(String StoreProc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + StoreProc + "]";
                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                int result = (int)cmd.Parameters["@status"].Value;


                con.Close();

                return result;
            }


            catch (Exception E)
            {
                con.Close();

                return 0;

            }

        }

        public int LoadmasterForDgvCmbprorbtnselect(string vno, int vindex)
        {
            string cmdquery = "";
            int addition4 = 0;
            try
            {
                con = connget.Getcompanyconnection();
                cmdquery = "select fcustom1DBname from fl_salesinvoicetransactionsettings where fvoucherindex='" + vindex + "' ";
               


                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                      string  product = (string)(reader["fcustom1DBname"]);

                      addition4 = Convert.ToInt32(product);
                    }


                }

                con.Close();
                return addition4;


            }
            catch
            {
                con.Close();
                return 0;
            }
        }



        public String CheckDuplicatebarcode(String name, int mid, String Storeproc)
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


        public String CheckDuplicatebarcode1(String name, int mid, String Storeproc)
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




      public  int flg()
        {
            try
            {
                int a = 1;

                return a;
            }
            catch
            {
                return 0;
            }
        }


        public int rowcheck(string vno, int vindex)
      {
          string cmdquery = "";
          int addition4 = 0;
          try
          {
              con = connget.Getcompanyconnection();


              SqlDataAdapter da = new SqlDataAdapter("select * from fl_data where fvoucherno='" + vno + "' and   fvchindex=" + vindex + " ", con);
           
              DataTable dt = new DataTable();
             

              da.Fill(dt);

              addition4 = dt.Rows.Count;
              con.Close();
              return addition4;


          }
          catch
          {
              con.Close();
              return 0;
          }
      }


        public int productbarcodeenable()
        {
            string cmdquery = "";
            int addition4 = 0;
            try
            {
                con = connget.Getcompanyconnection();
                cmdquery = "select fset3 from fl_productmastersettings";
                


                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        int barcode = (int)(reader["fset3"]);

                        addition4 = barcode;
                    }


                }

                con.Close();
                return addition4;


            }
            catch
            {
                con.Close();
                return 0;
            }
        }


        public int productbarcode1enable()
        {
            string cmdquery = "";
            int addition4 = 0;
            try
            {
                con = connget.Getcompanyconnection();
                cmdquery = "select fset4 from fl_productmastersettings";
              

                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        int barcode = (int)(reader["fset4"]);

                        addition4 = barcode;
                    }


                }

                con.Close();
                return addition4;


            }
            catch
            {
                con.Close();
                return 0;
            }
        }




        public int GetMasterproductFieldInteger(String columnname, String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + columnname + " from fl_productmastersettings where fmasterid=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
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

    }
}
