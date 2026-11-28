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
using System.Globalization;

namespace Manishee
{
    interface Isupplychainsetting
    {


        int InsertSupplychainsetting(int fmasterid, int fcustomeronly, int fcostcenteronly, int fwarehouseonly, int fdocumenteenable, string flinkval, Double ftolerence, int fmonetary, int flinkex, int fenable, int comb, int col2, int col3, int prodonly);

        bool UpdateSupplychainsetting(int fmasterid, int fcustomeronly, int fcostcenteronly, int fwarehouseonly, int fdocumenteenable, string flinkval, Double ftolerence, int fmonetary, int flinkex, int fenable, int comb, int col2, int col3, int prodonly);


        bool GetSupplychainsetting(TextBox txtid, int combobox, CheckBox fcustomeronly, CheckBox fcostcenteronly, CheckBox warehouseonly, CheckBox documenteenable, ComboBox linkval, TextBox ftolerence, CheckBox fmonetary, CheckBox linkex, CheckBox enable, int supply, CheckBox fproduct);


        string purchasesearch();
        bool LoadVoucherTypesale(ComboBox cmb);
        bool LoadVoucherTypepurchase(ComboBox cmb);

        bool LoadVoucherTypepurchase1(ComboBox cmb, String index);
    }


    class fl_supplychainsetting : Isupplychainsetting
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();



        public int InsertSupplychainsetting(int fmasterid, int fcustomeronly, int fcostcenteronly, int fwarehouseonly, int fdocumenteenable, string flinkval, Double ftolerence, int fmonetary, int flinkex, int fenable, int comb, int col2, int col3, int prodonly)
        {
            int id = 0;
         
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[InsertSupplychainsetting]";




                cmd.Parameters.AddWithValue("@fmasid", fmasterid);
                cmd.Parameters.AddWithValue("@fcustomeronly", fcustomeronly);
                cmd.Parameters.AddWithValue("@fcostcenteronly", fcostcenteronly);
                cmd.Parameters.AddWithValue("@fwarehouseonly", fwarehouseonly);
                cmd.Parameters.AddWithValue("@fdocumenteenable", fdocumenteenable);
                cmd.Parameters.AddWithValue("@flinkval", flinkval);
                cmd.Parameters.AddWithValue("@ftolerance", ftolerence);
                cmd.Parameters.AddWithValue("@fmandatory", fmonetary);
                cmd.Parameters.AddWithValue("@flinkex", flinkex);
                cmd.Parameters.AddWithValue("@fenable", fenable);
                cmd.Parameters.AddWithValue("@fcol1", comb);
                cmd.Parameters.AddWithValue("@fcol2", col2);
                cmd.Parameters.AddWithValue("@fcol3", col3);
                cmd.Parameters.AddWithValue("@fcol4", 0);
                cmd.Parameters.AddWithValue("@fcol5", 0);
                cmd.Parameters.AddWithValue("@fcol6", "");
                cmd.Parameters.AddWithValue("@fcol7", "");
                cmd.Parameters.AddWithValue("@fcol8", "");
                cmd.Parameters.AddWithValue("@fcol9", "");
                cmd.Parameters.AddWithValue("@fcol10", "");
                cmd.Parameters.AddWithValue("@fproductonly", prodonly);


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

                    MessageBox.Show("save sucessfully, Resave Again", "Manishee - SupplyChainSetting", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - SupplyChainSetting", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                return 0;
            }
        }

        public bool GetSupplychainsetting(TextBox txtid, int combobox, CheckBox fcustomeronly, CheckBox fcostcenteronly, CheckBox warehouseonly, CheckBox documenteenable, ComboBox linkval, TextBox ftolerence, CheckBox fmonetary, CheckBox linkex, CheckBox enable, int supply, CheckBox fproduct)
        {
            //int colIndex = 0;
            try
            {
                int index = 0;
            string qry = "";
           
            string right = "";
           
                //index = Convert.ToInt32(froleid.Text);
                con = connget.Getcompanyconnection();
                qry = "select * from fl_supplychainsetting where fcol1='" + combobox + "' and fcol2='" + supply + "'";
                SqlCommand cmd = new SqlCommand(qry, con);
               // MessageBox.Show(qry);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        int id = (int)(reader["fmasterid"]);
                        txtid.Text=id.ToString();

                       

                        int cusonly = (int)(reader["fcustomeronly"]);
                       if(cusonly==1)
                       {
                           fcustomeronly.Checked=true;
                       }
                       else if(cusonly==0)
                       {
                           fcustomeronly.Checked=false;
                       }


                        


                        int costonly = (int)(reader["fcostcenteronly"]);
                       if(costonly==1)
                       {
                           fcostcenteronly.Checked=true;
                       }
                       else if(costonly==0)
                       {
                           fcostcenteronly.Checked=false;
                       }



                       


                       int warehousonly = (int)(reader["fwarehouseonly"]);
                       if (warehousonly == 1)
                       {
                           warehouseonly.Checked = true;
                       }
                       else if (warehousonly == 0)
                       {
                           warehouseonly.Checked = false;
                       }


                       int fdocumenteebl = (int)(reader["fdocumenteenable"]);
                       if (fdocumenteebl == 1)
                       {
                           documenteenable.Checked = true;
                       }
                       else if (fdocumenteebl == 0)
                       {
                           documenteenable.Checked = false;
                       }



                        string linv=(string) (reader["flinkval"]);
                        int linvidx = linkval.Items.IndexOf(linv);

                        linkval.SelectedIndex=linvidx;



                        Double tole = (Double)(reader["ftolerance"]);

                        ftolerence.Text=tole.ToString();


                        int monetory = (int)(reader["fmandatory"]);
                       if(monetory==1)
                       {
                           fmonetary.Checked=true;
                       }
                       else if(monetory==0)
                       {
                           fmonetary.Checked=false;
                       }


                       int linex = (int)(reader["flinkex"]);
                       if (linex == 1)
                       {
                           linkex.Checked = true;
                       }
                       else if (linex == 0)
                       {
                           linkex.Checked = false;
                       }


                       int enble = (int)(reader["fenable"]);
                       if (enble == 1)
                       {
                           enable.Checked = true;
                       }
                       else if (enble == 0)
                       {
                           enable.Checked = false;
                       }


                       int fproductonly = (int)(reader["fproductonly"]);
                       if (fproductonly == 1)
                       {
                           fproduct.Checked = true;
                       }
                       else if (fproductonly == 0)
                       {
                           fproduct.Checked = false;
                       }
                      
                    }
                }
            


            
                

               

                return true;

            }
            catch (InvalidOperationException E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return false;

            }
        }

        public bool UpdateSupplychainsetting(int fmasterid, int fcustomeronly, int fcostcenteronly, int fwarehouseonly, int fdocumenteenable, string flinkval, Double ftolerence, int fmonetary, int flinkex, int fenable, int comb, int col2, int col3, int prodonly)
        {
            try
            {
                //update the data in table
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateSupplychainsetting]";
                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                cmd.Parameters.AddWithValue("@fcustomeronly", fcustomeronly);
                cmd.Parameters.AddWithValue("@fcostcenteronly", fcostcenteronly);
                cmd.Parameters.AddWithValue("@fwarehouseonly", fwarehouseonly);
                cmd.Parameters.AddWithValue("@fdocumenteenable", fdocumenteenable);
                cmd.Parameters.AddWithValue("@flinkval", flinkval);
                cmd.Parameters.AddWithValue("@ftolerance", ftolerence);
                cmd.Parameters.AddWithValue("@fmandatory", fmonetary);
                cmd.Parameters.AddWithValue("@flinkex", flinkex);
                cmd.Parameters.AddWithValue("@fenable", fenable);
                cmd.Parameters.AddWithValue("@fcol1", comb);
                cmd.Parameters.AddWithValue("@fcol2", col2);
                cmd.Parameters.AddWithValue("@fcol3", col3);
                cmd.Parameters.AddWithValue("@fcol4", 0);
                cmd.Parameters.AddWithValue("@fcol5", 0);
                cmd.Parameters.AddWithValue("@fcol6", "");
                cmd.Parameters.AddWithValue("@fcol7", "");
                cmd.Parameters.AddWithValue("@fcol8", "");
                cmd.Parameters.AddWithValue("@fcol9", "");
                cmd.Parameters.AddWithValue("@fcol10", "");
                cmd.Parameters.AddWithValue("@fproductonly", prodonly);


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



        public string purchasesearch()
        {
            string purindex = "";
            try
            {
                int index = 0;
                string qry = "";

                string right = "";

                //index = Convert.ToInt32(froleid.Text);
                con = connget.Getcompanyconnection();
                qry = "select * from fl_supplychainsetting where fcol1 in(4,5,6) order by fcol1";
                SqlCommand cmd = new SqlCommand(qry, con);
               // MessageBox.Show(qry);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                     int   ind = (int)(reader["fcol1"]);
                     purindex = ind.ToString();

                    }
                }
                return purindex;
            }
            catch
            {
                return "";
            }
        }


        public bool LoadVoucherTypesale(ComboBox cmb)
        {
            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,fname from fl_supplychainsetting1 where fflg=0 order by fname", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fname";
                cmb.ValueMember = "fmasterid";

                cmb.SelectedIndex = -1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public bool LoadVoucherTypepurchase(ComboBox cmb)
        {
            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,fname from fl_supplychainsetting1 where fflg=1 order by fname", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fname";
                cmb.ValueMember = "fmasterid";

                cmb.SelectedIndex = -1;



               

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

        public bool LoadVoucherTypepurchase1(ComboBox cmb, String index)
        {
            try
            {

                con = connget.Getcompanyconnection();



                //SqlDataAdapter da = new SqlDataAdapter("select fmasterid,fname from fl_supplychainsetting1 where fflg=1 and fmasterid="+index+" order by fname", con);

                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,fname from fl_supplychainsetting1 where fflg=1 and fmasterid in(" + index + ") order by fname", con);

                DataTable dt = new DataTable();


                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fname";
                cmb.ValueMember = "fmasterid";
                cmb.SelectedIndex = -1;


               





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
