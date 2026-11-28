using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;


namespace Manishee
{
    class GetFirstCompany
    {

        

        public SqlConnection con;

        public SqlCommand cmd;

        Connection connget = new Connection();

        GetRegistryValues getreg = new GetRegistryValues();
        bool regresult = false;
        
        String getcompname = "";

        public bool IsCompanyExists()
        {

            try
            {

              con=  connget.Getconnection();

              SqlCommand command = new SqlCommand("SELECT count(*) FROM sys.databases where name like'%Manishee%'", con);

              using (SqlDataReader reader = command.ExecuteReader())
              {
                  if (reader.Read())
                  {
                      int result = reader.GetInt32(0);

                      if (result>0)

                      {
                          con.Close();
                          return true;

                      }

                      else
                      {
                          con.Close();
                          return false ;
                      }

                      
                      
                  }

                  else
                  {
                      con.Close();
                      return false;
                  }

                 

                  
              }


               
               

                //cmd = new SqlCommand();

                //cmd.Connection = con;



            }

            catch (Exception E)
            {
               // con.Close();
                return false;
            }

        }


        public String Getmaxcompanycode()
        {

            try
            {
                con = connget.Getconnection();

                SqlCommand command = new SqlCommand("SELECT max(name) FROM sys.databases where name like'Manishee%'", con);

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

        public String GetCompanynameUsingDB(String connec)
        {

            try
            {
                con = connget.Getinvidualconnection(connec);

                SqlCommand command = new SqlCommand("select max(fname) from fl_companydetails where fstatus=1", con);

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
       

        public void Getcompanylist(ComboBox combo,ComboBox combo1)
        {
            String result = "";
            try
            {

                con = connget.Getconnection();

               // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'%Manishee%' order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

              foreach (DataRow row in dt.Rows)
              {
                  String connec = "";

                  result = row["name"].ToString();

                  regresult=  getreg.GetServer();

                  if (regresult == true)
                  {

                      if ((getreg.uname == "") && (getreg.pass == ""))
                      {
                          connec = "Data Source=" + getreg.server + ";Initial Catalog=" + result + ";Integrated Security=true";
                      }

                      else
                      {
                          connec = "Data Source=" + getreg.server + ";Initial Catalog=" + result + ";User Id=" + getreg.uname + ";Password=" + getreg.pass + "";
                      }

                      getcompname= GetCompanynameUsingDB(connec);

                      


                      if (getcompname != "")
                      {
                          //MessageBox.Show(result);
                          combo.Items.Add(getcompname);

                          combo1.Items.Add(result);

                          
                      }

                     


                  }

                 
              }

              int compcnt = combo.Items.Count;

              

              if (compcnt ==1)
              {

                  combo.Enabled = false;
              }
                else if (compcnt >1)
              {
                  combo.Enabled = true;
              }




               //cmd = new SqlCommand();

                //cmd.Connection = con;

              
            }

            catch (Exception E)
            {
                con.Close();
               
            }

        }

        public bool CheckDuplicateCompanyName(String companyname)
        {
            String result = "";
            try
            {

                con = connget.Getconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'%Manishee%' order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    String connec = "";

                    result = row["name"].ToString();

                    regresult = getreg.GetServer();

                    if (regresult == true)
                    {

                        if ((getreg.uname == "") && (getreg.pass == ""))
                        {
                            connec = "Data Source=" + getreg.server + ";Initial Catalog=" + result + ";Integrated Security=true";
                        }

                        else
                        {
                            connec = "Data Source=" + getreg.server + ";Initial Catalog=" + result + ";User Id=" + getreg.uname + ";Password=" + getreg.pass + "";
                        }

                        getcompname = GetCompanynameUsingDB(connec);




                        if (getcompname != "")
                        {
                            //MessageBox.Show(result);
                            
                            if (getcompname.ToUpper() ==companyname.ToUpper() )
                            {

                                
                                return true;
                            }

                            

                        }




                    }


                }

                return false;

            }

            catch (Exception E)
            {
                con.Close();
                return false;
            }

        }


    }
}
