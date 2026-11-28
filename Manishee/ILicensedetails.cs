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
using System.Security.Cryptography;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;

namespace Manishee
{
    
    interface ILicensedetails
    {
        bool insertlocaldb(String licenseid, String licensename, String dealer, String password, String systemid, String fproductname, string fversion, String fusers, String fmodules, string fcaudate, string fsubdate);

        String CheckSystemID(String value);

        String Encryption(String Vkeys, String systemid);

        String Decryption(String Vkeys, String txt);


        bool LoadLicenseDetails(String value, TextBox licenseid, TextBox licensename, TextBox dealer, TextBox licensepassword, DateTimePicker cautiondt, DateTimePicker subscriptiondt, String keys);

        bool Updatelocaldb(String dealer, String fusers, String fmodules, string fcaudate, string fsubdate, String encrytsysid);

        bool DeleteLicenseDetailsLDb(String encrytsysid);

        DataTable FindLicenseDetails();

        DataTable FindLicenseDetailsFromServer(String licenseid, String licensepassword);

        bool UpdateServerLicenseDetails(String systemid, int extraid);

        String EncDecKeys();

        bool UpdateServerLicenseDetails1(String systemid);


        int UserLoginRestrictionChk();

        bool TableCreation(String qry);

        bool BackupDatabase(String DatabaseName, String BackUpFileName, String BackUpLocation);

        //int UserLoginRestrictionChk();

        //SqlConnection Serverconnections();

        //bool insertLicenseDetails(String licenseid, String licensename, String dealer, String password, String systemid, String fproductname, string fversion, int fusers, int fmodules, string fcaudate, string fsubdate);

       
    }

    class LicensedetailsClass : ILicensedetails
    {
        //Connection connget = new Connection();
        public SqlConnection con;
        
        public SqlCommand cmd;

        String localdb = "TFlxy";
        String serverdb = "Focus5010";
        String serverserver = "117.216.140.185";
        String serverusername = "sa";
        String serverpass = "focus@123";
        bool regresult = false;
        GetRegistryValues getreg = new GetRegistryValues();
        ICommonFunctions icomon = new CommonFunctionClass();

        public SqlConnection Localconnections()
        {

            regresult = getreg.GetServer();
            try
            {

                con = new SqlConnection("Data Source=" + getreg.server + ";Initial Catalog=" + localdb + ";User Id=" + getreg.uname + ";Password=" + getreg.pass + "");

                if (con.State != ConnectionState.Open)
                {
                    con.Close();
                    con.Open();

                    return con;
                }

                else
                {
                    con.Open();

                    return con;

                }

            }

            catch (SqlException E)
            {
                if (E.Number == -2)
                {

                    //MessageBox.Show("Connection Failed");
                }

                else
                {
                    //MessageBox.Show("Connection Failed");
                }

                return con;
            }
        }


        public SqlConnection Serverconnections()
        {

            //regresult = getreg.GetServer();
            try
            {

                con = new SqlConnection("Data Source=" + serverserver + ";Initial Catalog=" + serverdb + ";User Id=" + serverusername + ";Password=" + serverpass + "");

                if (con.State != ConnectionState.Open)
                {
                    con.Close();
                    con.Open();

                    return con;
                }

                else
                {
                    con.Open();

                    return con;

                }

            }

            catch (SqlException E)
            {
                if (E.Number == -2)
                {

                    //MessageBox.Show("Connection Failed");
                }

                else
                {
                    //MessageBox.Show("Connection Failed");
                }

                return con;
            }
        }

        public bool insertlocaldb(String licenseid, String licensename, String dealer, String password, String systemid, String fproductname, string fversion, String fusers, String fmodules, string fcaudate, string fsubdate)
        {
            String sqlqry = "";

            //byte[] sysid = Convert.FromBase64String(systemid);

            sqlqry = "insert into fl_licensedetails (flicenseid,flicensename,fdealer,flicensepassword,fsystemid,fproductname,fversion,fusers,fmodules,fcautiondt,fsubscriptiondt) values('" + licenseid + "','" + licensename + "','" + dealer + "',convert(varbinary(max),'" + password + "'),convert(varbinary(max),'" + systemid + "'),'" + fproductname + "','" + fversion + "',convert(varbinary(max),'" + fusers + "'),convert(varbinary(max),'" + fmodules + "'),convert(varbinary(max),'" + fcaudate + "'),convert(varbinary(max),'" + fsubdate + "'))";

            try
            {
                con = Localconnections();

                //sqlqry = query;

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



        public String CheckSystemID(String value)
        {

            //byte[] val = Convert.FromBase64String(value);

            

            try
            {
                con = Localconnections();

                SqlCommand command = new SqlCommand("select Convert(varchar(max),fsystemid) from fl_licensedetails where fsystemid='" + value + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        

                        String r = reader.GetString(0);

                        
                        con.Close();



                        return r;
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



        public String Encryption(String Vkeys, String systemid)
        {
            
            try
            {
                String keyText = Vkeys;

                byte[] data = UTF8Encoding.UTF8.GetBytes(systemid);
                byte[] result;
                String text = "";
                using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
                {
                    byte[] keys = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(keyText));

                    using (TripleDESCryptoServiceProvider tripes = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
                    {
                        ICryptoTransform transform = tripes.CreateEncryptor();
                        result = transform.TransformFinalBlock(data, 0, data.Length);
                        text = Convert.ToBase64String(result, 0, result.Length);
                       
                    }
                }

                return text;
            }
            catch
            {
                return "";
            }
        }


        public String Decryption(String Vkeys, String txt)
        {
            try
            {
                byte[] result;

                byte[] gdata = Convert.FromBase64String(txt);

                String keyText = Vkeys;

                String text = "";

                using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
                {
                    byte[] keys = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(keyText));

                    using (TripleDESCryptoServiceProvider tripes = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
                    {
                        ICryptoTransform transform = tripes.CreateDecryptor();
                        result = transform.TransformFinalBlock(gdata, 0, gdata.Length);

                        text = UTF8Encoding.UTF8.GetString(result);
                        

                    }
                }

                return text;
            }
            catch
            {
                return "";
            }
        }



        public bool LoadLicenseDetails(String value, TextBox licenseid, TextBox licensename, TextBox dealer, TextBox licensepassword, DateTimePicker cautiondt, DateTimePicker subscriptiondt, String keys)
        {

            String licpass = "";

            try
            {
                con = Localconnections();

                SqlCommand command = new SqlCommand("select flicenseid,flicensename,fdealer,Convert(varchar(max),flicensepassword) as flicensepassword,Convert(varchar(max),fsystemid) as fsystemid,Convert(varchar(max),fcautiondt) as fcautiondt,Convert(varchar(max),fsubscriptiondt) as fsubscriptiondt from fl_licensedetails where fsystemid='" + value + "'", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        licenseid.Text = reader.GetString(0);

                        licensename.Text = reader.GetString(1);

                        dealer.Text = reader.GetString(2);

                        //Decryption(keys,licpass)

                        licpass = reader.GetString(3);

                        licensepassword.Text = Decryption(keys,licpass);

                        String cautiodts = reader.GetString(5);

                        cautiodts = Decryption(keys, cautiodts);

                        //cautiodts = Regex.Replace(cautiodts, @"-", "/");

                        //DateTime dttime = DateTime.Parse(cautiodts);

                        DateTime dttime =new DateTime();

                        dttime = Convert.ToDateTime(cautiodts);

                        cautiodts=dttime.Date.ToString("dd-MM-yyyy");

                        //dttime = Convert.ToDateTime(cautiodts);
                        cautiodts = Regex.Replace(cautiodts, @"-", @"/");

                        DateTime dtt;
                        dtt = icomon.ConvertManisheeDateFormat(cautiodts);

                        cautiondt.Value = dttime;

                        

                        String subscriptiondts = reader.GetString(6);

                        subscriptiondts = Decryption(keys, subscriptiondts);

                        dttime = Convert.ToDateTime(subscriptiondts);

                        subscriptiondts = dttime.Date.ToString("dd-MM-yyyy");

                        subscriptiondts = Regex.Replace(subscriptiondts, @"-", @"/");

                        dtt = icomon.ConvertManisheeDateFormat(subscriptiondts);

                        subscriptiondt.Value = dtt;
                       
                        con.Close();



                        return true;
                    }

                    else
                    {
                        con.Close();

                        return false;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return false;
            }

        }



        public bool Updatelocaldb(String dealer, String fusers, String fmodules, string fcaudate, string fsubdate, String encrytsysid)
        {
            String sqlqry = "";

            sqlqry = "update fl_licensedetails set fdealer='" + dealer + "',fusers=convert(varbinary(max),'" + fusers + "'),fmodules=convert(varbinary(max),'" + fmodules + "'),fcautiondt=convert(varbinary(max),'" + fcaudate + "'),fsubscriptiondt=convert(varbinary(max),'" + fsubdate + "') where fsystemid='" + encrytsysid + "'";

            try
            {
                con = Localconnections();

                //sqlqry = query;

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


        public bool DeleteLicenseDetailsLDb(String encrytsysid)
        {
            String sqlqry = "";

            //byte[] sysid = Convert.FromBase64String(encrytsysid);

            sqlqry = "Delete from fl_licensedetails where fsystemid='" + encrytsysid + "'";

            try
            {
                con = Localconnections();

                //sqlqry = query;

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



        //public bool insertLicenseDetails(String licenseid, String licensename, String dealer, String password, String systemid, String fproductname, string fversion, int fusers, int fmodules, string fcaudate, string fsubdate)
        //{
        //    try
        //    {
        //        String sqlqry = "";

        //        byte[] sysid = Convert.FromBase64String(systemid);

        //        //byte[] sysid = Convert.FromBase64String(systemid);

        //        con = Localconnections();
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.Connection = con;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = "[dbo].[InsertLicenseDetails]";
        //        cmd.Parameters.AddWithValue("@flicenseid", licenseid);
        //        cmd.Parameters.AddWithValue("@flicensename", licensename);
        //        cmd.Parameters.AddWithValue("@fdealer", dealer);
        //        cmd.Parameters.AddWithValue("@flicensepassword", sysid);
        //        cmd.Parameters.AddWithValue("@fsystemid", sysid);
        //        cmd.Parameters.AddWithValue("@fproductname", fproductname);
        //        cmd.Parameters.AddWithValue("@fversion", fversion);
        //        cmd.Parameters.AddWithValue("@fusers", fusers);
        //        cmd.Parameters.AddWithValue("@fmodules", fmodules);
        //        cmd.Parameters.AddWithValue("@fcautiondt", fcaudate);
        //        cmd.Parameters.AddWithValue("@fsubscriptiondt", fsubdate);


        //        cmd.ExecuteNonQuery();

        //        con.Close();

        //        return true;
              
                
        //    }
        //    catch(Exception ex)
        //    {
        //        MessageBox.Show(ex.ToString());
        //        return false;
        //    }
           
        //}



        public DataTable FindLicenseDetails()
        {

            DataTable dt = new DataTable();

            try
            {
                con = Localconnections();

                String query = "select flicenseid,flicensename,fdealer,Convert(varchar(max),flicensepassword) as flicensepassword,Convert(varchar(max),fsystemid) as fsystemid,Convert(varchar(max),fcautiondt) as fcautiondt,Convert(varchar(max),fsubscriptiondt) as fsubscriptiondt,CONVERT(varchar(max),fusers) as fusers,CONVERT(varchar(max),fmodules) as fmodules from fl_licensedetails";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);


                con.Close();

                return dt;


            }

            catch (Exception E)
            {
                con.Close();

                return dt;
            }

        }



        public DataTable FindLicenseDetailsFromServer(String licenseid, String licensepassword)
        {

            DataTable dt = new DataTable();

            try
            {
                con = Serverconnections();

                String query = "select * from FlexiLicenseDetails where VoucherNo='" + licenseid + "' or LicensePassword='" + licensepassword + "'";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);


                con.Close();

                return dt;


            }

            catch (Exception E)
            {
                con.Close();

                return dt;
            }

        }


        public bool UpdateServerLicenseDetails(String systemid, int extraid)
        {
            String sqlqry = "";

            sqlqry = "update u0042 set SystemIDYH='" + systemid + "' where ExtraId=" + extraid + "";

            try
            {
                con = Serverconnections();
                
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



        public bool UpdateServerLicenseDetails1(String systemid)
        {
            String sqlqry = "";

            sqlqry = "update u0042 set SystemIDYH='' where SystemIDYH='" + systemid + "'";

            try
            {
                con = Serverconnections();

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


        public String EncDecKeys()
        {
            String keyText = "";

            keyText = "Tera33AAJFTerp@!%23478";

            return keyText;
        }







        //


        public SqlConnection MasterUserconnections()
        {

            regresult = getreg.GetServer();
            try
            {

                con = new SqlConnection("Data Source=" + getreg.server + ";Initial Catalog=master;User Id=" + getreg.uname + ";Password=" + getreg.pass + "");

                if (con.State != ConnectionState.Open)
                {
                    con.Close();
                    con.Open();

                    return con;
                }

                else
                {
                    con.Open();

                    return con;

                }

            }

            catch (SqlException E)
            {
                if (E.Number == -2)
                {

                    //MessageBox.Show("Connection Failed");
                }

                else
                {
                    //MessageBox.Show("Connection Failed");
                }

                return con;
            }
        }


        public int UserLoginRestrictionChk()
        {
            DataTable dt = new DataTable();
            //int result = 0;
            try
            {

                con = MasterUserconnections();

                //con = connget.Getconnection();

                //String query = @"SELECT GETDATE() AS date_time, s.login_name AS LoginName, (Case when c.client_net_address='<local machine>' then 1 else s.host_process_id end) as host_process_id, c.client_net_address AS IPAddress FROM sys.dm_exec_connections c  JOIN sys.dm_exec_sessions s on c.session_id = s.session_id where s.host_process_id!=HOST_ID() and s.login_name!='NT AUTHORITY\SYSTEM' GROUP BY s.login_name, c.client_net_address,(Case when c.client_net_address='<local machine>' then 1 else s.host_process_id end)";//ori191023

                String query = @"SELECT GETDATE() AS date_time, s.login_name AS LoginName, (Case when c.client_net_address='<local machine>' then 1 else s.host_process_id end) as host_process_id, c.client_net_address AS IPAddress FROM sys.dm_exec_connections c  JOIN sys.dm_exec_sessions s on c.session_id = s.session_id where s.host_process_id!=HOST_ID() and c.client_net_address!='<local machine>' and c.client_net_address!='<named pipe>' GROUP BY s.login_name, c.client_net_address,(Case when c.client_net_address='<local machine>' then 1 else s.host_process_id end)";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);

                int cnt = dt.Rows.Count;

                con.Close();

                return cnt;
                
            }

            catch (Exception E)
            {
                con.Close();

                return -1;

            }


        }

        public bool TableCreation(String qry)
        {





            try
            {
                con = Localconnections();

               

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

        public bool BackupDatabase(String DatabaseName, String BackUpFileName, String BackUpLocation)
        {
            try
            {

                Thread.Sleep(3000);

                string fileUNQ = DateTime.Now.Day.ToString() + "_" + DateTime.Now.Month.ToString() + "_" + DateTime.Now.Year.ToString() + "_" + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + "_" + DateTime.Now.Second.ToString();

                BackUpFileName = BackUpFileName + fileUNQ + "_" + ".bak";
                string SQLBackUp = @"BACKUP DATABASE " + DatabaseName + " TO DISK = N'" + BackUpLocation + @"\" + BackUpFileName + @"'";

                

                con = Localconnections();
                SqlCommand cmd = new SqlCommand(SQLBackUp, con);



                cmd.ExecuteNonQuery();
                return true;
            }

            catch (Exception ex)
            {

                return false;

            }



        }


    }
}
