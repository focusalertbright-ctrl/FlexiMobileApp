using System;
using System.IO;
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
using System.Threading;

namespace Manishee
{
    interface ICompanyTableCreation
    {

        bool InsertCompany(String compname, String Address, DateTime frmdt, DateTime todt, Byte[] img, int status);
        bool DBCreation(String diectory,String dbname);
        bool DeleteDatabase(String dbname);

        bool RestoreBackup(String database,String path,String mdflocation,String ldflocation);
        bool BackupDatabase(String DatabaseName, String BackUpFileName, String BackUpLocation);
        int GetFinanceIDForCompany();
        bool TableCreation(String qry);

        bool GetCompanyLogo(PictureBox image);
        bool GetAccountingDate(int fmid, DateTimePicker frmdt, DateTimePicker todt);
        bool GetCompanyFields(int fmid, TextBox name, TextBox code, TextBox address, ComboBox city, TextBox pin, ComboBox state, ComboBox country, TextBox gstin, DateTimePicker registdt, TextBox turnover, TextBox pan, ComboBox taxpayer, ComboBox businesstype, TextBox pass, TextBox confirmpass, TextBox email, TextBox extn,TextBox phone,TextBox cc, TextBox mobile, TextBox website,PictureBox img);

        bool UpdateCompanyDetails(int fmid, String name, String code, String address, int fyear, int city, String pin, int state, int country, String gstin, DateTime registdt, Double turnover, String pan, int taxpayer, int businesstype, String pass, String confirmpass, String email, String extn, String phone, String cc, String mobile, String website, int status, Byte[] img);

        String GetAccountingNameUsingID(int @fmid);
    }


    class CompanyTableCreation : ICompanyTableCreation
    {
        Connection connget = new Connection();
        public SqlConnection con;

        public SqlCommand cmd;

        ICommonFunctions icommon = new CommonFunctionClass();

        

        public bool InsertCompany(String compname, String Address, DateTime frmdt, DateTime todt,Byte[] img,int status)
        {

           
                
                try
                {
                    DateTime currdt = DateTime.Now;

                    
                    con = connget.Getcompanyconnection();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[dbo].[InsertCompanydetails]";
                    cmd.Parameters.AddWithValue("@fmasid", 1);
                    cmd.Parameters.AddWithValue("@fseqid", 1);
                    cmd.Parameters.AddWithValue("@fname", compname);
                    cmd.Parameters.AddWithValue("@fcode", "1");
                    cmd.Parameters.AddWithValue("@fgrpid", 0);
                    cmd.Parameters.AddWithValue("@fcompanyaddress", Address);
                    cmd.Parameters.AddWithValue("@ffyear", 0);
                    cmd.Parameters.AddWithValue("@fcity", 0);
                    cmd.Parameters.AddWithValue("@fpin", "");
                    cmd.Parameters.AddWithValue("@fstate", 0);

                    cmd.Parameters.AddWithValue("@fcountry", 0);
                    cmd.Parameters.AddWithValue("@fgstin", "");
                    cmd.Parameters.AddWithValue("@fgstindate", currdt);
                    cmd.Parameters.AddWithValue("@fTurnover", 0);
                    cmd.Parameters.AddWithValue("@fpan", "");
                    cmd.Parameters.AddWithValue("@ftaxpayertype", 0);
                    cmd.Parameters.AddWithValue("@fbusinesstype", 0);
                    cmd.Parameters.AddWithValue("@fpassword", "");
                    cmd.Parameters.AddWithValue("@fcnfrmpass", "");
                    cmd.Parameters.AddWithValue("@femail", "");
                    cmd.Parameters.AddWithValue("@fextn", "");
                    cmd.Parameters.AddWithValue("@fphone", "");
                    cmd.Parameters.AddWithValue("@fcountrycode", "");
                    cmd.Parameters.AddWithValue("@fmobile", "");
                    cmd.Parameters.AddWithValue("@fwebsite", "");
                    cmd.Parameters.AddWithValue("@fuser", 0);
                    cmd.Parameters.AddWithValue("@fStatus", status );

                    cmd.Parameters.AddWithValue("@fcreationdt", currdt );
                    cmd.Parameters.AddWithValue("@fcreationtime", currdt );
                    cmd.Parameters.AddWithValue("@flasteditdt", currdt );
                    cmd.Parameters.AddWithValue("@flastedittime", currdt );
                    cmd.Parameters.AddWithValue("@flogo", img );

                    cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
                    cmd.Parameters["@fmasterid"].Direction = ParameterDirection.Output;

                    SqlParameter returnParameter = cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
                    returnParameter.Direction = ParameterDirection.ReturnValue;

                    cmd.ExecuteNonQuery();

                    int id = (int)returnParameter.Value;

                    

                    con.Close();

                    return true;
                }

                catch (Exception E)
                {

                    MessageBox .Show ("" + E);

                    con.Close();

                    return false;

                }
                       
        }

        public bool GetCompanyFields(int fmid, TextBox name,TextBox code,TextBox  address,ComboBox city,TextBox  pin,ComboBox  state,ComboBox  country,TextBox  gstin,DateTimePicker registdt,TextBox  turnover,TextBox  pan,ComboBox  taxpayer,ComboBox  businesstype,TextBox  pass,TextBox  confirmpass,TextBox  email,TextBox extn,TextBox  phone,TextBox cc,TextBox  mobile,TextBox  website,PictureBox img)
        {



            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetCompanyFields]";
                cmd.Parameters.AddWithValue("@fmasid", fmid);


                cmd.Parameters.Add("@fseqid", SqlDbType.Int);
                cmd.Parameters["@fseqid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fname", SqlDbType.VarChar,100);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;
                                

                cmd.Parameters.Add("@fcode", SqlDbType.VarChar,100);
                cmd.Parameters["@fcode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fgrpid", SqlDbType.Int);
                cmd.Parameters["@fgrpid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcompanyaddress", SqlDbType.VarChar,500);
                cmd.Parameters["@fcompanyaddress"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ffyear", SqlDbType.Int);
                cmd.Parameters["@ffyear"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcity", SqlDbType.Int);
                cmd.Parameters["@fcity"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpin", SqlDbType.VarChar,20);
                cmd.Parameters["@fpin"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstate", SqlDbType.Int);
                cmd.Parameters["@fstate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcountry", SqlDbType.Int);
                cmd.Parameters["@fcountry"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fgstin", SqlDbType.VarChar,20);
                cmd.Parameters["@fgstin"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fgstindate", SqlDbType.Date);
                cmd.Parameters["@fgstindate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fTurnover", SqlDbType.Float);
                cmd.Parameters["@fTurnover"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpan", SqlDbType.VarChar ,15);
                cmd.Parameters["@fpan"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftaxpayertype", SqlDbType.Int);
                cmd.Parameters["@ftaxpayertype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbusinesstype", SqlDbType.Int);
                cmd.Parameters["@fbusinesstype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpassword", SqlDbType.VarChar ,50);
                cmd.Parameters["@fpassword"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcnfrmpass", SqlDbType.VarChar,50);
                cmd.Parameters["@fcnfrmpass"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@femail", SqlDbType.VarChar,200);
                cmd.Parameters["@femail"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextn", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextn"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fphone", SqlDbType.VarChar,100);
                cmd.Parameters["@fphone"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcountrycode", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcountrycode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmobile", SqlDbType.VarChar,100);
                cmd.Parameters["@fmobile"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwebsite", SqlDbType.VarChar,100);
                cmd.Parameters["@fwebsite"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fuser", SqlDbType.Int);
                cmd.Parameters["@fuser"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstatus", SqlDbType.Int);
                cmd.Parameters["@fstatus"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreationdt", SqlDbType.Date);
                cmd.Parameters["@fcreationdt"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreationtime", SqlDbType.DateTime);
                cmd.Parameters["@fcreationtime"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flasteditdt", SqlDbType.Date);
                cmd.Parameters["@flasteditdt"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flastedittime", SqlDbType.DateTime);
                cmd.Parameters["@flastedittime"].Direction = ParameterDirection.Output;

               

              
                               
                cmd.ExecuteNonQuery();

               

                String fname = (string)cmd.Parameters["@fname"].Value;
                String fcode = (string)cmd.Parameters["@fcode"].Value;
                String faddress = (string)cmd.Parameters["@fcompanyaddress"].Value;
                int fcity = (int)cmd.Parameters["@fcity"].Value;
                String fpin = (string)cmd.Parameters["@fpin"].Value;
                int fstate = (int)cmd.Parameters["@fstate"].Value;
                int fcountry = (int)cmd.Parameters["@fcountry"].Value;
                String fgstin = (string)cmd.Parameters["@fgstin"].Value;
                DateTime fgstindate = (DateTime)cmd.Parameters["@fgstindate"].Value;
                Double fTurnover = (Double)cmd.Parameters["@fTurnover"].Value;
                String fpan = (string)cmd.Parameters["@fpan"].Value;
                int ftaxpayertype = (int)cmd.Parameters["@ftaxpayertype"].Value;
                int fbusinesstype = (int)cmd.Parameters["@fbusinesstype"].Value;
              
                String fpassword = (string)cmd.Parameters["@fpassword"].Value;
                String fcnfrmpass = (string)cmd.Parameters["@fcnfrmpass"].Value;
                String femail = (string)cmd.Parameters["@femail"].Value;
                String fextn = (string)cmd.Parameters["@fextn"].Value;
                String fphone = (string)cmd.Parameters["@fphone"].Value;
                String fcountrycode = (string)cmd.Parameters["@fcountrycode"].Value;
                String fmobile = (string)cmd.Parameters["@fmobile"].Value;
                String fwebsite = (string)cmd.Parameters["@fwebsite"].Value;
                int fstatus = (int)cmd.Parameters["@fstatus"].Value;
                

                name.Text = fname.Trim();
                code.Text = fcode.Trim();
                address.Text = faddress.Trim();

               

                city.SelectedValue = fcity ;

                
                pin.Text = fpin.Trim();
                state.SelectedValue = fstate;
                country.SelectedValue = fcountry;
                gstin.Text = fgstin.Trim();
                
                registdt.Value = fgstindate;
                turnover.Text = fTurnover.ToString();
                
                icommon.GetDecimal(turnover.Text, turnover, 1);

                pan.Text = fpan.Trim();
                            


                taxpayer.SelectedValue = ftaxpayertype;

                businesstype.SelectedValue = fbusinesstype;
                
                pass.Text = fpassword.Trim();
                confirmpass.Text = fcnfrmpass.Trim();

               

                email.Text = femail.Trim();
                extn.Text = fextn.Trim();
                phone.Text = fphone.Trim();
                cc.Text = fcountrycode.Trim();
                mobile.Text = fmobile.Trim();
                website.Text = fwebsite.Trim();
                                                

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

        public bool UpdateCompanyDetails(int fmid, String name, String code, String address, int fyear, int city, String pin, int state, int country, String gstin, DateTime registdt, Double turnover, String pan, int taxpayer, int businesstype, String pass, String confirmpass, String email, String extn, String phone, String cc, String mobile, String website, int status, Byte[] img)
        {



            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateCompanydetails]";
                cmd.Parameters.AddWithValue("@fmasterid", fmid);


                cmd.Parameters.AddWithValue("@fseqid", fmid );
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);

                cmd.Parameters.AddWithValue("@fgrpid", 0);

                cmd.Parameters.AddWithValue("@fcompanyaddress", address);

                cmd.Parameters.AddWithValue("@ffyear", fyear );

                cmd.Parameters.AddWithValue("@fcity", city);

                cmd.Parameters.AddWithValue("@fpin", pin);

                cmd.Parameters.AddWithValue("@fstate", state);

                cmd.Parameters.AddWithValue("@fcountry", country);

                cmd.Parameters.AddWithValue("@fgstin", gstin);

                cmd.Parameters.AddWithValue("@fgstindate", registdt );

                cmd.Parameters.AddWithValue("@fTurnover", turnover);

                cmd.Parameters.AddWithValue("@fpan", pan);

                cmd.Parameters.AddWithValue("@ftaxpayertype", taxpayer);

                cmd.Parameters.AddWithValue("@fbusinesstype", businesstype);

                cmd.Parameters.AddWithValue("@fpassword", pass);

                cmd.Parameters.AddWithValue("@fcnfrmpass", confirmpass);

                cmd.Parameters.AddWithValue("@femail", email);

                cmd.Parameters.AddWithValue("@fextn", extn );

                cmd.Parameters.AddWithValue("@fphone", phone);

                cmd.Parameters.AddWithValue("@fcountrycode", cc);

                cmd.Parameters.AddWithValue("@fmobile", mobile);

                cmd.Parameters.AddWithValue("@fwebsite", website);

                cmd.Parameters.AddWithValue("@fuser", 0);

                cmd.Parameters.AddWithValue("@fstatus",status);


               

                cmd.Parameters.AddWithValue("@flasteditdt", currdt);

                cmd.Parameters.AddWithValue("@flastedittime", currdt);

                cmd.Parameters.AddWithValue("@flogo", img);
                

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


        public bool BackupDatabase(String DatabaseName, String BackUpFileName, String BackUpLocation)
        {
            try
            {

            Thread.Sleep(3000);

            string fileUNQ = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + "_" + DateTime.Now.Second.ToString();

            BackUpFileName = BackUpFileName+fileUNQ+"_"+".bak";
            string SQLBackUp = @"BACKUP DATABASE " + DatabaseName + " TO DISK = N'" + BackUpLocation + @"\" + BackUpFileName + @"'";

            // string svr = "Server=" + ServerName + ";Database=master;Integrated Security=True";

            con = connget.Getcompanyconnection();
            SqlCommand cmd = new SqlCommand(SQLBackUp, con);

           

                cmd.ExecuteNonQuery();
                return true;
            }

            catch (Exception ex)
            {

                return false;

            }



        }

        public bool RestoreBackup(String database,String path,String mdflocation,String ldflocation)
        {
            try
            {

                Thread.Sleep(5000);
                con = connget.Getconnection();

                String sqlqry = "RESTORE DATABASE [" + database + "] FROM DISK='" + path + "' WITH " + BackupFiles.MoveClause(con, path, mdflocation, ldflocation) + ",replace";

                SqlCommand cmd = new SqlCommand(sqlqry, con);
                cmd.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch (Exception ex)
            {
                con.Close();

                return false;
                
            }

        }

        public bool DBCreation(String directory,String dbname)
        {

            String sqlqry="";
            
            

            try
            {
                con = connget.Getconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);




                sqlqry = "CREATE DATABASE [" + dbname + "] ON  PRIMARY ( NAME = Manishee_data, FILENAME = N'" + directory + "" + dbname + ".mdf' , SIZE = 6208KB , MAXSIZE = UNLIMITED, FILEGROWTH = 1024KB ) LOG ON ( NAME = Manishee_Log, FILENAME = N'" + directory + "" + dbname + ".ldf' , SIZE = 44096KB , MAXSIZE = 2048GB , FILEGROWTH = 10%)";

                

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

        public bool DeleteDatabase(String dbname)
        {

            String sqlqry = "";



            try
            {
                con = connget.Getconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);




                sqlqry = "ALTER DATABASE " + dbname + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [" + dbname + "]";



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


        public bool GetCompanyLogo(PictureBox image)
        {

            String sqlqry = "";



            try
            {
                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);




                sqlqry = "select flogo from fl_companyDetails where fmasterid=1";



                SqlCommand cmd = new SqlCommand(sqlqry, con);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        
                        byte[] img = (byte[])(reader[0]);
                       
                        if (img == null)
                            image.Image = null;

                        {


                            Image logo = icommon.ConvertByteToImage(img);
                            image.Image = logo;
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
        public int GetFinanceIDForCompany()
        {
            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetFinanceIDForCompany]";


                cmd.Parameters.Add("@Status", SqlDbType.Int);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                int result = (int)cmd.Parameters["@Status"].Value;



                con.Close();

                return result;
            }
            catch { return 0; }
        }

        public String GetAccountingNameUsingID(int @fmid)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetAccountingNameUsingID]";

                cmd.Parameters.AddWithValue("@fmasid", fmid);

                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (String)cmd.Parameters["@fname"].Value;




                con.Close();

                return result;

            }
            catch { return ""; }
        }

        public bool TableCreation(String qry)
        {

           



            try
            {
                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);


               // sqlqry = "IF Not Exists(SELECT TABLE_NAME from INFORMATION_SCHEMA.TABLES where TABLE_NAME = 'fl_companydetails') BEGIN CREATE TABLE [dbo].[fl_companydetails]( [fmasterid] [int] IDENTITY(1,1) NOT NULL,[fseqid] [int] NOT NULL,[fname] [nvarchar](max) NOT NULL,	[fcode] [nvarchar](50) NOT NULL,[fgrpid] [int] NOT NULL,[fcompanyaddress] [nvarchar](max) NOT NULL,	[ffyear] [int] NOT NULL,[fcity] [int] NOT NULL,	[fpin] [nvarchar](50) NOT NULL,	[fstate] [int] NOT NULL,[fcountry] [int] NOT NULL,[fgstin] [nvarchar](50) NOT NULL,	[fpan] [nvarchar](50) NOT NULL,[ftaxpayertype] [int] NOT NULL,[fbusinesstype] [int] NULL,[fpassword] [varchar](50) NULL,[fcnfrmpass] [varchar](50) NULL,[femail] [varchar](max) NULL,[fphone] [nvarchar](50) NOT NULL,[fmobile] [nvarchar](50) NOT NULL,[fwebsite] [nvarchar](max) NOT NULL,[fuser] [int] NULL,	[fstatus] [int] NULL,[fcreationdt] [date] NOT NULL,	[fcreationtime] [datetime] NOT NULL,[flasteditdt] [date] NOT NULL,[flastedittime] [datetime] NOT NULL, CONSTRAINT [PK_fl_companydetails] PRIMARY KEY CLUSTERED ([fmasterid] ASC )WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]END";

                //sqlqry = "IF Not Exists(SELECT TABLE_NAME from INFORMATION_SCHEMA.TABLES where TABLE_NAME = 'fl_companydetails') BEGIN CREATE TABLE [dbo].[fl_companydetails]( [fmasterid] [int] IDENTITY(1,1) NOT NULL,[fseqid] [int] NOT NULL,[fname] [nvarchar](max) NOT NULL,	[fcode] [nvarchar](50) NOT NULL,[fgrpid] [int] NOT NULL,[fcompanyaddress] [nvarchar](max) NOT NULL,	[ffyear] [int] NOT NULL,[fcity] [int] NOT NULL,	[fpin] [nvarchar](50) NOT NULL,	[fstate] [int] NOT NULL,[fcountry] [int] NOT NULL,[fgstin] [nvarchar](50) NOT NULL,	[fpan] [nvarchar](50) NOT NULL,[ftaxpayertype] [int] NOT NULL,[fbusinesstype] [int] NULL,[fpassword] [varchar](50) NULL,[fcnfrmpass] [varchar](50) NULL,[femail] [varchar](max) NULL,[fphone] [nvarchar](50) NOT NULL,[fmobile] [nvarchar](50) NOT NULL,[fwebsite] [nvarchar](max) NOT NULL,[fuser] [int] NULL,	[fstatus] [int] NULL,[fcreationdt] [date] NOT NULL,	[fcreationtime] [datetime] NOT NULL,[flasteditdt] [date] NOT NULL,[flastedittime] [datetime] NOT NULL, CONSTRAINT [PK_fl_companydetails] PRIMARY KEY CLUSTERED ([fmasterid] ASC )WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]END";

                SqlCommand cmd = new SqlCommand(qry, con);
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


        public bool GetAccountingDate(int fmid, DateTimePicker frmdt, DateTimePicker todt)
        {
            
            try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetAccountingDateUsingID]";
                cmd.Parameters.AddWithValue("@fmasid", fmid);


                cmd.Parameters.Add("@fstdate", SqlDbType.Date);
                cmd.Parameters["@fstdate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fenddt", SqlDbType.Date);
                cmd.Parameters["@fenddt"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                
                DateTime stdt = (DateTime)cmd.Parameters["@fstdate"].Value;

                DateTime enddt = (DateTime)cmd.Parameters["@fenddt"].Value;

                frmdt.Value = stdt;

                todt.Value = enddt;

                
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

    /// <summary>
    /// The MOVE clause for RESTORE, from the backup's own logical file names: backups taken before the rename hold
    /// Flexi_data / Flexi_Log, newer ones Manishee_data / Manishee_Log.
    /// </summary>
    static class BackupFiles
    {
        public static String MoveClause(SqlConnection con, String path, String mdflocation, String ldflocation)
        {
            String data = "Manishee_data", log = "Manishee_log";
            try
            {
                SqlCommand cmd = new SqlCommand("RESTORE FILELISTONLY FROM DISK=@path", con);
                cmd.Parameters.AddWithValue("@path", path);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    bool gotData = false, gotLog = false;
                    while (reader.Read())
                    {
                        String type = Convert.ToString(reader["Type"]);
                        if (type == "D" && !gotData) { data = Convert.ToString(reader["LogicalName"]); gotData = true; }
                        else if (type == "L" && !gotLog) { log = Convert.ToString(reader["LogicalName"]); gotLog = true; }
                    }
                }
            }
            catch (Exception)
            {
                // Unreadable here: RESTORE itself reports the problem.
            }
            return "MOVE '" + data.Replace("'", "''") + "' TO '" + mdflocation + "', MOVE '" + log.Replace("'", "''") + "' TO '" + ldflocation + "'";
        }
    }

}
