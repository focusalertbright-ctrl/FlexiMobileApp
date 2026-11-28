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
   public class Connection
    {
        public SqlConnection con;

        public SqlCommand cmd;

      public bool Checkconnection()
        {

            try
            {

                con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

                con.Open();

                return true;

                //cmd = new SqlCommand();

                //cmd.Connection = con;

                

            }

            catch (Exception E)
            {
                

                return false;
            }

        }

      public SqlConnection Getconnection()
      {

          try
          {

              con = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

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


             

              //cmd = new SqlCommand();

              //cmd.Connection = con;



          }

          catch (SqlException E)
          {
              if (E.Number == -2)
              {
                  
                  MessageBox.Show("Connection Failed");
              }

              else
              {
                  MessageBox.Show("Connection Failed");
              }

              return con;
          }

      }


      public SqlConnection Getcompanyconnection()
      {

          try
          {

              con = new SqlConnection(ConfigurationManager.ConnectionStrings["companycon"].ConnectionString);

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

                  MessageBox.Show("Connection Failed");
              }

              else
              {
                  MessageBox.Show("Connection Failed");
              }
              return con;
          }

      }

      public SqlConnection Getinvidualconnection(String connstr)
      {

          try
          {

              con = new SqlConnection(connstr);

              con.Open();

              return con;

              //cmd = new SqlCommand();

              //cmd.Connection = con;



          }

          catch (SqlException E)
          {
              if (E.Number == -2)
              {

                  MessageBox.Show("Connection Failed");
              }

              else
              {
                  MessageBox.Show("Connection Failed");
              }

              

              return con;
          }

      }


    }
}
