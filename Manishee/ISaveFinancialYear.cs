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

namespace Manishee
{
    interface ISaveFinancialYear
    {
        
       
           int SaveFinancialYear( String fname, String fcode, int fgrpid, DateTime fromdt, DateTime ToDt, int fopened, int fuser, int fstatus, DateTime fcreationdt, DateTime fcreationtime, DateTime flasteditdate, DateTime flastedittime);

           bool UpdateFinancialYear(int fmasterid,int fseqid,String fname, String fcode, int fgrpid, DateTime fromdt, DateTime ToDt, int fopened, int fuser, int fstatus,DateTime flasteditdate, DateTime flastedittime);

           String CheckDuplicate(String name,int mid);

           String CheckDuplicateCode(String code, int mid);

           int LoadMaster(DataGridView dgv);

           bool SaveZero();

           void GetMasterList(DataGridView DGV, String Search, String SearchText,String active);

         

       // int SaveFinancialYear(DateTime dt);

    }
        class FinanceMasterClass : ISaveFinancialYear
        {
            Connection connget = new Connection();
            public SqlConnection con;

            public SqlCommand cmd;

            public String varname = "";
            public String varcode = "";
            public DateTime varfrmdt;
            public DateTime vartodt;
            public DateTime varcreatdt;
            public DateTime varlastedit;

            public int SaveFinancialYear( String fname, String fcode, int fgrpid, DateTime fromdt, DateTime ToDt, int fopened, int fuser, int fstatus, DateTime fcreationdt, DateTime fcreationtime, DateTime flasteditdate, DateTime flastedittime)
            
       
              {

                  try
                  {
                                          

                      con = connget.Getcompanyconnection();
                      SqlCommand cmd = new SqlCommand();
                      cmd.Connection = con;
                      cmd.CommandType = CommandType.StoredProcedure;
                      cmd.CommandText = "[dbo].[InsertFinancialyear]";
                      cmd.Parameters.AddWithValue("@fmasid", 1);
                      cmd.Parameters.AddWithValue("@fseqid", 1);
                      cmd.Parameters.AddWithValue("@fname", fname);
                      cmd.Parameters.AddWithValue("@fcode", fcode);
                      cmd.Parameters.AddWithValue("@fgrpid", 1);

                      cmd.Parameters.AddWithValue("@fstdate", fromdt);
                      cmd.Parameters.AddWithValue("@fenddt", ToDt);
                      cmd.Parameters.AddWithValue("@fopenended", 1);
                      cmd.Parameters.AddWithValue("@fuser", 1);
                      cmd.Parameters.AddWithValue("@fstatus", 1);
                      cmd.Parameters.AddWithValue("@fcreationdt", fcreationdt);
                      cmd.Parameters.AddWithValue("@fcreationtime", fcreationtime);
                      cmd.Parameters.AddWithValue("@flasteditdt", flasteditdate);
                      cmd.Parameters.AddWithValue("@flastedittime", flastedittime);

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
                      return 0;
                  }

                
            }

            public bool UpdateFinancialYear(int fmasterid,int fseqid,String fname, String fcode, int fgrpid, DateTime fromdt, DateTime ToDt, int fopened, int fuser, int fstatus, DateTime flasteditdate, DateTime flastedittime)
            {

                //  MessageBox.Show("" + fcreationdt);

                try
                {

                    con = connget.Getcompanyconnection();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[dbo].[UpdateFinacialyear]";
                    cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                    cmd.Parameters.AddWithValue("@fseqid", fseqid);
                    cmd.Parameters.AddWithValue("@fname", fname);
                    cmd.Parameters.AddWithValue("@fcode", fcode);
                    cmd.Parameters.AddWithValue("@fgrpid", 1);
                    cmd.Parameters.AddWithValue("@fstdate", fromdt);
                    cmd.Parameters.AddWithValue("@fenddt", ToDt);
                    cmd.Parameters.AddWithValue("@fopenended", 1);
                    cmd.Parameters.AddWithValue("@fuser", 1);
                    cmd.Parameters.AddWithValue("@fstatus", 1);

                    cmd.Parameters.AddWithValue("@flasteditdt", flasteditdate);
                    cmd.Parameters.AddWithValue("@flastedittime", flastedittime);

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
                catch { return false; }

            }

            public String CheckDuplicate(String name,int mid)
            {

                try
                {

                    con = connget.Getcompanyconnection();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[dbo].[FinacialyearExists]";
                    cmd.Parameters.AddWithValue("@financialyear", name);
                    cmd.Parameters.AddWithValue("@fmid", mid);

                    cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                    cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    String result = (string)cmd.Parameters["@Status"].Value;



                    con.Close();

                    return result;

                }
                catch { return ""; }
            }

            public String CheckDuplicateCode(String code,int mid)
            {

                try
                {

                    con = connget.Getcompanyconnection();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[dbo].[FinacialyearExistsCode]";
                    cmd.Parameters.AddWithValue("@financialyear", code);
                    cmd.Parameters.AddWithValue("@fmid", mid);

                    cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                    cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    String result = (string)cmd.Parameters["@Status"].Value;



                    con.Close();

                    return result;
                }
                catch { return ""; }
            }

            public bool SaveZero()
            {

                {
                    String result = "";
                    try
                    {

                        con = connget.Getcompanyconnection();

                        // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                        SqlCommand cmd = new SqlCommand("INSERT INTO fl_finacialyear (fmasterid,fseqid,fname,fcode,fgrpid,fstdate,fenddt,fopenended,fuser,fstatus,fcreationdt,fcreationtime,flasteditdt,flastedittime)VALUES(0,0,'','',0,'','',0,0,1,'','','','')", con);
                        cmd.ExecuteNonQuery();
                                               

                        con.Close();

                        return true;
                    }

                    catch (Exception E)
                    {
                        con.Close();

                        return false ;

                    }

                }
            }

            public int LoadMaster(DataGridView dgv)
            {

                {
                    String result = "";
                    try
                    {

                        con = connget.Getcompanyconnection();

                        // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                        SqlDataAdapter da = new SqlDataAdapter("select * from flview_financemaster order by FinancialYear desc", con);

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


            public void GetMasterList(DataGridView DGV, String Search, String SearchText,String active)
            {
                String query = "";
                
                try
                {

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                  //  MessageBox.Show("select " + Search + " from flview_financemasterlist WHERE " + Search + " LIKE '%"+ SearchText +" %'  order by " + Search + "");


                   

                    if (active == "Both")
                    {

                        query = "select top 10 * from flview_financemaster WHERE " + Search + " LIKE '%" + SearchText + "%'  order by financialyear desc";

                    }
                        

                    else 
                    {
                        query = "select top 10 * from flview_financemaster WHERE " + Search + " LIKE '%" + SearchText + "%' and Status='"+ active +"' order by financialyear desc";

                    }

                    //MessageBox.Show(query);

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);
                    DGV.DataSource = dt;

                    DGV.ClearSelection();

                    

                }

                catch (Exception E)
                {
                    con.Close();

                    

                }

            }

           
          


              

        }


    


    }

