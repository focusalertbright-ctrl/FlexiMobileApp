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

namespace Manishee
{
    interface ISalesPriceBook
    {
        int InsertSalesPriceBookMaster(String pricebookid, String productid, String date, String customer, String warehouse, String costcenter, Double sellingrate1, Double sellingrate2, Double sellingrate3, Double sellingrate4, Double sellingrate5, int isgrp, int user, int status);
        bool LoadWarehouseMaster(ComboBox cmb);

        bool LoadCustomerMaster(ComboBox cmb);

        bool LoadMaster(ComboBox cmb, String view);

        String GetDate(int mid1, int mid2, String table);

        bool UpdateSalesPriceBookMaster(int pricebookid, int productid, String date, int customer, int warehouse, int costcenter, Double sellingrate1, Double sellingrate2, Double sellingrate3, Double sellingrate4, Double sellingrate5, int isgrp, int user, int status);

        bool GetSalesPriceBookMasterFields(int mid1, int mid2, MaskedTextBox date, ComboBox customer, ComboBox warehouse, ComboBox costcenter, TextBox sellingrate1, TextBox sellingrate2, TextBox sellingrate3, TextBox sellingrate4, TextBox sellingrate5);
    }
    class SalesPriceBookClass : ISalesPriceBook
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();

        public int InsertSalesPriceBookMaster(String pricebookid, String productid, String date, String customer, String warehouse,String costcenter, Double sellingrate1, Double sellingrate2, Double sellingrate3, Double sellingrate4, Double sellingrate5, int isgrp, int user, int status)
        {
            int id = 0;
            try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertSalesPriceBook]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fpricebookid", pricebookid);
                cmd.Parameters.AddWithValue("@fproductid", productid);
                cmd.Parameters.AddWithValue("@fdate", date);
                cmd.Parameters.AddWithValue("@fcustomer", customer);
                cmd.Parameters.AddWithValue("@fwarehouse", warehouse);
                cmd.Parameters.AddWithValue("@fcostcenter", costcenter);
                cmd.Parameters.AddWithValue("@fsellingrate1", sellingrate1);
                cmd.Parameters.AddWithValue("@fsellingrate2", sellingrate2);
                cmd.Parameters.AddWithValue("@fsellingrate3", sellingrate3);
                cmd.Parameters.AddWithValue("@fsellingrate4", sellingrate4);
                cmd.Parameters.AddWithValue("@fsellingrate5", sellingrate5);
                cmd.Parameters.AddWithValue("@fIsGrp", isgrp);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@fcreationdt", currdt);
                cmd.Parameters.AddWithValue("@fcreationtime", currdt);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);
                cmd.Parameters.AddWithValue("@fuserc", user);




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
                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Price Book", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Not Saved, Try Again", "Manishee - Price Book", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return 0;
            }

        }

        public bool LoadWarehouseMaster(ComboBox cmb)
        {
            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select name,mid from flview_warehousemaster order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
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


        public bool LoadCustomerMaster(ComboBox cmb)
        {
            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select name,mid from flview_accountmaster order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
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



        public String GetDate(int mid1, int mid2, String table)
        {
            String result = "";
            
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select (select convert(varchar,fdate,103)) from " + table + " where fpricebookid=" + mid1 + " and fproductid=" + mid2 +" ", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {




                        result = reader.GetString(0);
                      
                        return result;


                    }

                    else
                    {
                        con.Close();

                        return result;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return result;
            }
        }


        public bool GetSalesPriceBookMasterFields(int mid1, int mid2, MaskedTextBox date, ComboBox customer, ComboBox warehouse, ComboBox costcenter, TextBox sellingrate1, TextBox sellingrate2, TextBox sellingrate3, TextBox sellingrate4, TextBox sellingrate5)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetSalesPriceBookFields]";
                cmd.Parameters.AddWithValue("@fpricebookid", mid1);
                cmd.Parameters.AddWithValue("@fproductid", mid2);


              

                cmd.Parameters.Add("@fcustomer", SqlDbType.Int);
                cmd.Parameters["@fcustomer"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehouse", SqlDbType.Int);
                cmd.Parameters["@fwarehouse"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenter", SqlDbType.Int);
                cmd.Parameters["@fcostcenter"].Direction = ParameterDirection.Output;

                

                cmd.Parameters.Add("@fsellingrate1", SqlDbType.Float);
                cmd.Parameters["@fsellingrate1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsellingrate2", SqlDbType.Float);
                cmd.Parameters["@fsellingrate2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsellingrate3", SqlDbType.Float);
                cmd.Parameters["@fsellingrate3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsellingrate4", SqlDbType.Float);
                cmd.Parameters["@fsellingrate4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsellingrate5", SqlDbType.Float);
                cmd.Parameters["@fsellingrate5"].Direction = ParameterDirection.Output;



                cmd.ExecuteNonQuery();



                
                int fcustomer = (int)cmd.Parameters["@fcustomer"].Value;
                customer.SelectedValue = fcustomer.ToString();
                int fwarehouse = (int)cmd.Parameters["@fwarehouse"].Value;
                warehouse.SelectedValue = fwarehouse.ToString();
                int fcostcenter = (int)cmd.Parameters["@fcostcenter"].Value;
                costcenter.SelectedValue = fcostcenter.ToString();



                Double fsellingrate1 = (Double)cmd.Parameters["@fsellingrate1"].Value;
                sellingrate1.Text = fsellingrate1.ToString();
                icommon.GetDecimal(sellingrate1.Text, sellingrate1, 1);

                Double fsellingrate2 = (Double)cmd.Parameters["@fsellingrate2"].Value;
                sellingrate2.Text = fsellingrate2.ToString();
                icommon.GetDecimal(sellingrate2.Text, sellingrate2, 1);

                Double fsellingrate3 = (Double)cmd.Parameters["@fsellingrate3"].Value;
                sellingrate3.Text = fsellingrate3.ToString();
                icommon.GetDecimal(sellingrate3.Text, sellingrate3, 1);

                Double fsellingrate4 = (Double)cmd.Parameters["@fsellingrate4"].Value;
                sellingrate4.Text = fsellingrate4.ToString();
                icommon.GetDecimal(sellingrate4.Text, sellingrate4, 1);

                Double fsellingrate5 = (Double)cmd.Parameters["@fsellingrate5"].Value;
                sellingrate5.Text = fsellingrate5.ToString();
                icommon.GetDecimal(sellingrate5.Text, sellingrate5, 1);


                con.Close();

                return true;

            }
            catch (Exception E)
            {

                

                con.Close();

                return false;

            }
        }

        public bool UpdateSalesPriceBookMaster(int pricebookid, int productid, String date, int customer, int warehouse, int costcenter,Double sellingrate1, Double sellingrate2, Double sellingrate3, Double sellingrate4, Double sellingrate5, int isgrp, int user, int status)
        {
            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateSalesPriceBook]";
                cmd.Parameters.AddWithValue("@fpricebookid", pricebookid);
                cmd.Parameters.AddWithValue("@fproductid", productid);
                cmd.Parameters.AddWithValue("@fdate", date);
                cmd.Parameters.AddWithValue("@fcustomer", customer);
                cmd.Parameters.AddWithValue("@fwarehouse", warehouse);
                cmd.Parameters.AddWithValue("@fcostcenter", costcenter);

                cmd.Parameters.AddWithValue("@fsellingrate1", sellingrate1);
                cmd.Parameters.AddWithValue("@fsellingrate2", sellingrate2);
                cmd.Parameters.AddWithValue("@fsellingrate3", sellingrate3);
                cmd.Parameters.AddWithValue("@fsellingrate4", sellingrate4);
                cmd.Parameters.AddWithValue("@fsellingrate5", sellingrate5);
                cmd.Parameters.AddWithValue("@fIsGrp", isgrp);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);
                cmd.Parameters.AddWithValue("@fuserc", user);


                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;



                cmd.ExecuteNonQuery();




                int stat = (int)cmd.Parameters["@status"].Value;

                con.Close();

                return true;
            }
            catch (Exception E)
            {

               

                con.Close();

                return false;

            }
        }



        public bool LoadMaster(ComboBox cmb,String view)
        {
            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select name,mid from " + view + " order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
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
    }
}
