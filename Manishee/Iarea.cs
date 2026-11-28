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
    interface Iarea
    {
        //Currency table
        //int insert(String Name, String Code, String Symbol, String Change, int AccDecimal, double Convrate, byte[] Image);
        //bool Getcurrency(int id, TextBox Name, TextBox Code, TextBox Symbol, TextBox Change, TextBox AccDecimal, TextBox Convrate);

        //bool GetcurrencyPhoto(PictureBox image, int id);

        //int Loadcurrencymaster(DataGridView dgv);

        //void Getcurrencymaster(DataGridView DGV, String Search, String SearchText, String view);

        //bool Update(int masid, String Name, String Code, String Symbol, String Change, int AccDecimal, double Convrate, byte[] Image);

        //bool Delete(int mid);

        //String CheckDuplicateCode(String code, int masid, String Storeproc);
        //String CheckDuplicate(String name, int masid, String Storeproc);

        //area table

        int insertarea(int Seqid, String Name, String Code, String Printname, String Address, int Grpid, String Pin, int User, int Status);

        bool Updatearea(int masid,int Seqid, String Name, String Code, String Printname, String Address, int Grpid, String Pin, int User, int Status);

        bool Getarea(int mid, TextBox masid, TextBox Name, TextBox Code, TextBox Printname, TextBox Address,TextBox Pin, CheckBox status);

        int Loadarea(DataGridView dgv);

        bool Deletearea(int mid);

        void Getarea(DataGridView DGV, String Search, String SearchText, String view);

        String CheckDuplicateCode(String code, int mid, String Storeproc);
        String CheckDuplicate(String name, int mid, String Storeproc);

    }
    class AreaClass : Iarea
    {

        Connection connget = new Connection();
        public SqlConnection con;
        public SqlCommand cmd;
        ICommonFunctions icomon = new CommonFunctionClass();
        GetRegistryValues getreg = new GetRegistryValues();

        public int insertarea(int Seqid, String Name, String Code, String Printname, String Address, int Grpid, String Pin, int User, int Status)
        {

            int id = 0;
             try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Insertarea]";
                cmd.Parameters.AddWithValue("@fmasid",1);
                cmd.Parameters.AddWithValue("@fseqid", Seqid );
                cmd.Parameters.AddWithValue("@fname", Name );
                cmd.Parameters.AddWithValue("@fcode", Code );
                cmd.Parameters.AddWithValue("@fprintname", Printname );
                cmd.Parameters.AddWithValue("@faddress", Address );
                cmd.Parameters.AddWithValue("@fgrpid", Grpid );
                cmd.Parameters.AddWithValue("@fpin", Pin );
                cmd.Parameters.AddWithValue("@fuser", User );
                cmd.Parameters.AddWithValue("@fstatus", Status );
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

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Not Saved, Try Again", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return 0;
            }
            
        }

        public bool Updatearea(int masid, int Seqid, String Name, String Code, String Printname, String Address, int Grpid, String Pin, int User, int Status)
        {

              try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updatearea]";
                cmd.Parameters.AddWithValue("@fmasterid", masid );
                cmd.Parameters.AddWithValue("@fseqid", Seqid );
                cmd.Parameters.AddWithValue("@fname", Name );
                cmd.Parameters.AddWithValue("@fcode", Code );
            
                cmd.Parameters.AddWithValue("@fprintname", Printname );
                cmd.Parameters.AddWithValue("@faddress", Address );
                cmd.Parameters.AddWithValue("@fgrpid", Grpid );
                cmd.Parameters.AddWithValue("@fpin", Pin );
                cmd.Parameters.AddWithValue("@fuser", User );
                cmd.Parameters.AddWithValue("@fstatus", Status );
                cmd.Parameters.AddWithValue("@fcreationdt", currdt);
                cmd.Parameters.AddWithValue("@fcreationtime", currdt);
               
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);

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

       public  bool Getarea(int mid, TextBox masid, TextBox Name, TextBox Code, TextBox Printname, TextBox Address,TextBox Pin, CheckBox status)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getarea]";
                cmd.Parameters.AddWithValue("@fmasid", mid);


                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 50);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fcode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fcode"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fprintname", SqlDbType.VarChar, 50);
                cmd.Parameters["@fprintname"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@faddress", SqlDbType.VarChar, 50);
                cmd.Parameters["@faddress"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpin", SqlDbType.VarChar, 50);
                cmd.Parameters["@fpin"].Direction = ParameterDirection.Output;



                //cmd.Parameters.Add("@fstatus", SqlDbType.Int);
               // cmd.Parameters["@fstatus"].Direction = ParameterDirection.Output;




                cmd.ExecuteNonQuery();


                String fname = (string)cmd.Parameters["@fname"].Value;
                Name.Text = fname;


                String fcode = (string)cmd.Parameters["@fcode"].Value;
                Code.Text = fcode;


                String fprintname = (string)cmd.Parameters["@fprintname"].Value;
                Printname.Text = fprintname;


                String faddress = (string)cmd.Parameters["@faddress"].Value;
                Address.Text = faddress;

                String fpin = (string)cmd.Parameters["@fpin"].Value;
                Pin.Text = fpin;

                //int fstatus = (int)cmd.Parameters["@fstatus"].Value;

                //if (fstatus == 0)
                //{
                //    status.Checked = false;

                //}
                //else
                //{
                //    status.Checked = true;
                //}

               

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

       public int Loadarea(DataGridView dgv)
       {
           try
           {
               con = connget.Getcompanyconnection();
               SqlDataAdapter da = new SqlDataAdapter("select * from flview_area where id<>0 order by Name", con);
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

       public bool Deletearea(int mid)
       {
           //delete the data in table
           String sqlqry = "";
           try
           {
               con = connget.Getcompanyconnection();
               sqlqry = "delete from dbo.fl_area where fmasterid=" + mid + "";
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

       public void Getarea(DataGridView DGV, String Search, String SearchText, String view)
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

       public String CheckDuplicateCode(String code, int mid, String Storeproc)
       {

           try
           {
               con = connget.Getcompanyconnection();
               SqlCommand cmd = new SqlCommand();
               cmd.Connection = con;
               cmd.CommandType = CommandType.StoredProcedure;
               cmd.CommandText = "[dbo].[" + Storeproc + "]";
               cmd.Parameters.AddWithValue("@master", code);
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


        }
        }

    



         
    

    
    

         
    
   


