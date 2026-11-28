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
    interface IRateMaster
    {

        

        bool LoadSalesTaxAndPurchaseTax(ComboBox cmb);

        int InsertRateMaster(int productid, int pricebookid, int accountid, int accounttype, int costcenterid, String date, Double rate, Double rate1, Double rate2, Double rate3, Double rate4, Double rate5, Double rate6, Double rate7, Double rate8, int saletax, int purchasetax);

        //bool GetDgvItemsSelling(DataGridView dgv, String date, int productid, int pricebookid);
        bool GetDgvItemsSelling(DataGridView dgv, String date, int productid, int pricebookid, String namechk);

        bool GetTextboxItemsSelling(TextBox text1,TextBox text2,TextBox text3,ComboBox salestax,ComboBox purchasetax, String date, int productid, int pricebookid, String namechk);

        //bool GetDgvItemsBuying(DataGridView dgv, String date, int productid, int pricebookid);

        bool GetDgvItemsBuying(DataGridView dgv, String date, int productid, int pricebookid, String namechk);

        bool GetTextboxItemsBuying(TextBox text1, TextBox text2, TextBox text3, ComboBox salestax, ComboBox purchasetax, String date, int productid, int pricebookid, String namechk);

        int UpdateRateMaster(int account, int costcenter, Double rate, Double rate1, Double rate2, Double rate3, Double rate4, Double rate5, Double rate6, Double rate7, Double rate8, int salestax, int purchasetax, int mid);

        int UpdateRateMasterThree(Double rate, Double rate1, Double rate2, int salestax, int purchasetax, int mid);

       

        //void GetTax(String date, int productid, int pricebookid, ComboBox salestax, ComboBox purchasetax);

        void GetTax(String date, int productid, int pricebookid, ComboBox salestax, ComboBox purchasetax, String namechk);

        int GetRateExistFlag(int prdid, int accounttype, String date, int pricebookid, int account, int costcenter);

        void GetLastDate(int productid, int pricebookid, MaskedTextBox lastdt, String namechk);

        int updateratemaster(int fmasterid, int faccounttype, String Date);

        

        //select max(fdate) from fl_ratemaster where fprodid=2 and fpricebookid=1 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and faccountid=0 and fcostcenterid=0
    }


    class RateMasterClass : IRateMaster
    {


        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;

        ICommonFunctions icomon = new CommonFunctionClass();


        



        public bool LoadSalesTaxAndPurchaseTax(ComboBox cmb)
        {




            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select fname,fmasterid from fl_taxmaster order by fname", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fname";
                cmb.ValueMember = "fmasterid";
                cmb.SelectedValue = 0;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }




      





     





        public int InsertRateMaster(int productid, int pricebookid, int accountid, int accounttype, int costcenterid, String date, Double rate, Double rate1, Double rate2, Double rate3, Double rate4, Double rate5, Double rate6, Double rate7, Double rate8, int saletax, int purchasetax)
        {
            int id = 0;
            try
            {
               
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertRateMaster]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fprodid", productid);
                cmd.Parameters.AddWithValue("@fpricebookid", pricebookid);
                cmd.Parameters.AddWithValue("@faccountid", accountid);
                cmd.Parameters.AddWithValue("@faccounttype", accounttype);
                cmd.Parameters.AddWithValue("@fcostcenterid", costcenterid);
                cmd.Parameters.AddWithValue("@fdate", date);
                cmd.Parameters.AddWithValue("@frate", rate);
                cmd.Parameters.AddWithValue("@frate1", rate1);
                cmd.Parameters.AddWithValue("@frate2", rate2);
                cmd.Parameters.AddWithValue("@frate3", rate3);
                cmd.Parameters.AddWithValue("@frate4", rate4);
                cmd.Parameters.AddWithValue("@frate5", rate5);
                cmd.Parameters.AddWithValue("@frate6", rate6);
                cmd.Parameters.AddWithValue("@frate7", rate7);
                cmd.Parameters.AddWithValue("@frate8", rate8);
                cmd.Parameters.AddWithValue("@fsalestax", saletax);
                cmd.Parameters.AddWithValue("@fpurchasetax", purchasetax);
                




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
                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Rate Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Not Saved, Try Again", "Manishee - Rate Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return 0;
            }

        }




        /*public bool GetDgvItemsSelling(DataGridView dgv, String date, int productid, int pricebookid)
        {
            int accid = 0;
            int costcenter = 0;
            Double sellingrate = 0;
            Double rt1 = 0;
            Double rt2 = 0;
            Double rt3 = 0;
            Double rt4 = 0;
            Double rt5 = 0;
            Double rt6 = 0;
            Double rt7 = 0;
            Double rt8 = 0;
            int acctype = 0;

            int i = 0;
            int rows = 0;
            int masterid = 0;


            String amount = "";
            String ramt = "";
            String result = "";



            String rate1amount = "";
            String rate2amount = "";
            String rate3amount = "";
            String rate4amount = "";
            String rate5amount = "";
            String rate6amount = "";
            String rate7amount = "";
            String rate8amount = "";


            String r1amt = "";
            String r2amt = "";
            String r3amt = "";
            String r4amt = "";
            String r5amt = "";
            String r6amt = "";
            String r7amt = "";
            String r8amt = "";
            String decimalzero = "";


            decimalzero = icomon.GetDecimalDGV(1);


            dgv.Rows.Clear();

          
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=1 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0)", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                   while (reader.Read())
                    {


                        accid = reader.GetInt32(0);

                        costcenter = reader.GetInt32(1);

                        sellingrate = reader.GetDouble(2);

                        rt1 = reader.GetDouble(3);

                        rt2 = reader.GetDouble(4);

                        rt3 = reader.GetDouble(5);

                        rt4 = reader.GetDouble(6);

                        rt5 = reader.GetDouble(7);

                        rt6 = reader.GetDouble(8);

                        rt7 = reader.GetDouble(9);

                        rt8 = reader.GetDouble(10);

                        acctype = reader.GetInt32(11);

                        masterid = reader.GetInt32(12);

                     
                            while (i == rows)
                            {
                               

                                dgv.Rows.Add();

                                dgv.Rows[i].Cells[0].Value = accid;

                               

                                dgv.Rows[i].Cells[1].Value = costcenter;




                              

                                amount = sellingrate.ToString();

                                ramt = icomon.LoadDecimalDGV(amount, decimalzero);

                                dgv.Rows[i].Cells[2].Value = ramt;


                                rate1amount = rt1.ToString();

                                r1amt = icomon.LoadDecimalDGV(rate1amount, decimalzero);

                                dgv.Rows[i].Cells[3].Value = r1amt;


                                rate2amount = rt2.ToString();

                                r2amt = icomon.LoadDecimalDGV(rate2amount, decimalzero);

                                dgv.Rows[i].Cells[4].Value = r2amt;


                                rate3amount = rt3.ToString();

                                r3amt = icomon.LoadDecimalDGV(rate3amount, decimalzero);

                                dgv.Rows[i].Cells[5].Value = r3amt;


                                rate4amount = rt4.ToString();

                                r4amt = icomon.LoadDecimalDGV(rate4amount, decimalzero);

                                dgv.Rows[i].Cells[6].Value = r4amt;


                                rate5amount = rt5.ToString();

                                r5amt = icomon.LoadDecimalDGV(rate5amount, decimalzero);

                                dgv.Rows[i].Cells[7].Value = r5amt;


                                rate6amount = rt6.ToString();

                                r6amt = icomon.LoadDecimalDGV(rate6amount, decimalzero);

                                dgv.Rows[i].Cells[8].Value = r6amt;


                                rate7amount = rt7.ToString();

                                r7amt = icomon.LoadDecimalDGV(rate7amount, decimalzero);

                                dgv.Rows[i].Cells[9].Value = r7amt;


                                rate8amount = rt8.ToString();

                                r8amt = icomon.LoadDecimalDGV(rate8amount, decimalzero);

                                dgv.Rows[i].Cells[10].Value = r8amt;


                                dgv.Rows[i].Cells[11].Value = masterid;

                                i++;
                                rows++;

                                break;
                            }
                      
                        

                     

                    }

                   if (acctype == 1)
                   {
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
        }*/

        public bool GetDgvItemsSelling(DataGridView dgv, String date, int productid, int pricebookid, String namechk)
        {
            int accid = 0;
            int costcenter = 0;
            int acctype = 0;

            int masterid = 0;

            String decimalzero = "";

            try
            {
                decimalzero = icomon.GetDecimalDGV(1);

                dgv.Rows.Clear();
            }
            catch
            {

            }

            try
            {
                con = connget.Getcompanyconnection();

                String query = "";
                if (namechk == "rbtn_accountwise")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=1 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and faccountid<>0";
                }
                else if (namechk == "rbtn_costcenterwise")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=1 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and fcostcenterid<>0";
                }
                else if (namechk == "rbtn_overall")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=1  and faccountid=0 and fcostcenterid=0"; //and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0)
                }




                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);


                int cnt = dt.Rows.Count;


                for (int i = 0; i < cnt; i++)
                {


                    var row = new DataGridViewRow();

                    dgv.Rows.Add(row);

                    accid = 0;
                    try
                    {
                        accid = int.Parse(dt.Rows[i]["faccountid"].ToString());
                    }
                    catch
                    {
                        accid = 0;
                    }
                    costcenter = 0;
                    try
                    {
                        costcenter = int.Parse(dt.Rows[i]["fcostcenterid"].ToString());
                    }
                    catch
                    {
                        costcenter = 0;
                    }

                    String sellingrate = "";
                    try
                    {
                        sellingrate = dt.Rows[i]["frate"].ToString();
                    }
                    catch
                    {
                        sellingrate = "";
                    }

                    String rt1 = "";
                    try
                    {
                        rt1 = dt.Rows[i]["frate1"].ToString();
                    }
                    catch
                    {
                        rt1 = "";
                    }

                    String rt2 = "";
                    try
                    {
                        rt2 = dt.Rows[i]["frate2"].ToString();
                    }
                    catch
                    {
                        rt2 = "";
                    }

                    String rt3 = "";
                    try
                    {
                        rt3 = dt.Rows[i]["frate3"].ToString();
                    }
                    catch
                    {
                        rt3 = "";
                    }

                    String rt4 = "";
                    try
                    {
                        rt4 = dt.Rows[i]["frate4"].ToString();
                    }
                    catch
                    {
                        rt4 = "";
                    }

                    String rt5 = "";
                    try
                    {
                        rt5 = dt.Rows[i]["frate5"].ToString();
                    }
                    catch
                    {
                        rt5 = "";
                    }

                    String rt6 = "";
                    try
                    {
                        rt6 = dt.Rows[i]["frate6"].ToString();
                    }
                    catch
                    {
                        rt6 = "";
                    }

                    String rt7 = "";
                    try
                    {
                        rt7 = dt.Rows[i]["frate7"].ToString();
                    }
                    catch
                    {
                        rt7 = "";
                    }

                    String rt8 = "";
                    try
                    {
                        rt8 = dt.Rows[i]["frate8"].ToString();
                    }
                    catch
                    {
                        rt8 = "";
                    }

                    acctype = 0;
                    try
                    {
                        acctype = int.Parse(dt.Rows[i]["faccounttype"].ToString());
                    }
                    catch
                    {
                        acctype = 0;
                    }
                    masterid = 0;
                    try
                    {
                        masterid = int.Parse(dt.Rows[i]["fmasterid"].ToString());
                    }
                    catch
                    {
                        masterid = 0;
                    }

                    if (namechk == "rbtn_accountwise")
                    {

                        dgv.Rows[i].Cells[0].Value = accid;
                    }
                    else if (namechk == "rbtn_costcenterwise")
                    {
                        dgv.Rows[i].Cells[1].Value = costcenter;
                    }

                    sellingrate = icomon.LoadDecimalDGV(sellingrate, decimalzero);

                    dgv.Rows[i].Cells[2].Value = sellingrate;




                    rt1 = icomon.LoadDecimalDGV(rt1, decimalzero);

                    dgv.Rows[i].Cells[3].Value = rt1;




                    rt2 = icomon.LoadDecimalDGV(rt2, decimalzero);

                    dgv.Rows[i].Cells[4].Value = rt2;




                    rt3 = icomon.LoadDecimalDGV(rt3, decimalzero);

                    dgv.Rows[i].Cells[5].Value = rt3;




                    rt4 = icomon.LoadDecimalDGV(rt4, decimalzero);

                    dgv.Rows[i].Cells[6].Value = rt4;




                    rt5 = icomon.LoadDecimalDGV(rt5, decimalzero);

                    dgv.Rows[i].Cells[7].Value = rt5;




                    rt6 = icomon.LoadDecimalDGV(rt6, decimalzero);

                    dgv.Rows[i].Cells[8].Value = rt6;




                    rt7 = icomon.LoadDecimalDGV(rt7, decimalzero);

                    dgv.Rows[i].Cells[9].Value = rt7;




                    rt8 = icomon.LoadDecimalDGV(rt8, decimalzero);

                    dgv.Rows[i].Cells[10].Value = rt8;


                    dgv.Rows[i].Cells[11].Value = masterid;

                }

                if (acctype == 1)
                {
                    con.Close();
                    return true;
                }

                else
                {
                    con.Close();
                    return false;

                }


            }

            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }

        public bool GetTextboxItemsSelling(TextBox text1, TextBox text2, TextBox text3, ComboBox salestax, ComboBox purchasetax, String date, int productid, int pricebookid, String namechk)
        {
            int accid = 0;
            int costcenter = 0;
            int acctype = 0;

            int masterid = 0;

            String decimalzero = "";

            try
            {
                decimalzero = icomon.GetDecimalDGV(1);

              //  dgv.Rows.Clear();
            }
            catch
            {

            }

            try
            {
                con = connget.Getcompanyconnection();

                String query = "";
                if (namechk == "rbtn_accountwise")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,fsalestax,fpurchasetax,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=1 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and faccountid<>0";
                }
                else if (namechk == "rbtn_costcenterwise")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,fsalestax,fpurchasetax,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=1 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and fcostcenterid<>0";
                }
                else if (namechk == "rbtn_overall")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,fsalestax,fpurchasetax,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=1 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and faccountid=0 and fcostcenterid=0";

                   // MessageBox.Show(query);

                }




                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);


                int cnt = dt.Rows.Count;


                for (int i = 0; i < cnt; i++)
                {


                    var row = new DataGridViewRow();

                  //  dgv.Rows.Add(row);

                    accid = 0;
                    try
                    {
                        accid = int.Parse(dt.Rows[i]["faccountid"].ToString());
                    }
                    catch
                    {
                        accid = 0;
                    }
                    costcenter = 0;
                    try
                    {
                        costcenter = int.Parse(dt.Rows[i]["fcostcenterid"].ToString());
                    }
                    catch
                    {
                        costcenter = 0;
                    }

                    String sellingrate = "";
                    try
                    {
                        sellingrate = dt.Rows[i]["frate"].ToString();
                        text1.Text = sellingrate;
                        icomon.GetDecimal(text1.Text, text1, 1);
                    }
                    catch
                    {
                        sellingrate = "";
                    }

                    String rt1 = "";
                    try
                    {
                        rt1 = dt.Rows[i]["frate1"].ToString();
                        text2.Text = rt1;
                        icomon.GetDecimal(text2.Text, text2, 1);
                    }
                    catch
                    {
                        rt1 = "";
                    }

                    String rt2 = "";
                    try
                    {
                        rt2 = dt.Rows[i]["frate2"].ToString();
                        text3.Text = rt2;
                        icomon.GetDecimal(text3.Text, text3, 1);
                    }
                    catch
                    {
                        rt2 = "";
                    }

                    String stax = "";
                    try
                    {
                        stax = dt.Rows[i]["fsalestax"].ToString();

                        salestax.SelectedValue = stax;
                    }
                    catch
                    {
                        stax = "0";
                    }

                    String ptax = "";
                    try
                    {
                        ptax = dt.Rows[i]["fpurchasetax"].ToString();
                        purchasetax.SelectedValue = ptax;
                    }
                    catch
                    {
                        ptax = "0";
                    }


                    //String rt3 = "";
                    //try
                    //{
                    //    rt3 = dt.Rows[i]["frate3"].ToString();
                    //}
                    //catch
                    //{
                    //    rt3 = "";
                    //}

                    //String rt4 = "";
                    //try
                    //{
                    //    rt4 = dt.Rows[i]["frate4"].ToString();
                    //}
                    //catch
                    //{
                    //    rt4 = "";
                    //}

                    //String rt5 = "";
                    //try
                    //{
                    //    rt5 = dt.Rows[i]["frate5"].ToString();
                    //}
                    //catch
                    //{
                    //    rt5 = "";
                    //}

                    //String rt6 = "";
                    //try
                    //{
                    //    rt6 = dt.Rows[i]["frate6"].ToString();
                    //}
                    //catch
                    //{
                    //    rt6 = "";
                    //}

                    //String rt7 = "";
                    //try
                    //{
                    //    rt7 = dt.Rows[i]["frate7"].ToString();
                    //}
                    //catch
                    //{
                    //    rt7 = "";
                    //}

                    //String rt8 = "";
                    //try
                    //{
                    //    rt8 = dt.Rows[i]["frate8"].ToString();
                    //}
                    //catch
                    //{
                    //    rt8 = "";
                    //}

                    acctype = 0;
                    try
                    {
                        acctype = int.Parse(dt.Rows[i]["faccounttype"].ToString());
                    }
                    catch
                    {
                        acctype = 0;
                    }
                    masterid = 0;
                    try
                    {
                        masterid = int.Parse(dt.Rows[i]["fmasterid"].ToString());
                    }
                    catch
                    {
                        masterid = 0;
                    }

                    if (namechk == "rbtn_accountwise")
                    {

                     //   dgv.Rows[i].Cells[0].Value = accid;
                    }
                    else if (namechk == "rbtn_costcenterwise")
                    {
                       // dgv.Rows[i].Cells[1].Value = costcenter;
                    }

                //    sellingrate = icomon.LoadDecimalDGV(sellingrate, decimalzero);

                  //  dgv.Rows[i].Cells[2].Value = sellingrate;




                  //  rt1 = icomon.LoadDecimalDGV(rt1, decimalzero);

                 //   dgv.Rows[i].Cells[3].Value = rt1;




                //    rt2 = icomon.LoadDecimalDGV(rt2, decimalzero);

                 //   dgv.Rows[i].Cells[4].Value = rt2;




                 //   rt3 = icomon.LoadDecimalDGV(rt3, decimalzero);

                //    dgv.Rows[i].Cells[5].Value = rt3;




                 //   rt4 = icomon.LoadDecimalDGV(rt4, decimalzero);

                  //  dgv.Rows[i].Cells[6].Value = rt4;




                   // rt5 = icomon.LoadDecimalDGV(rt5, decimalzero);

                   // dgv.Rows[i].Cells[7].Value = rt5;




                 //   rt6 = icomon.LoadDecimalDGV(rt6, decimalzero);

                  //  dgv.Rows[i].Cells[8].Value = rt6;




                  //  rt7 = icomon.LoadDecimalDGV(rt7, decimalzero);

                //    dgv.Rows[i].Cells[9].Value = rt7;




                  //  rt8 = icomon.LoadDecimalDGV(rt8, decimalzero);

                  //  dgv.Rows[i].Cells[10].Value = rt8;


                  //  dgv.Rows[i].Cells[11].Value = masterid;

                }

                if (acctype == 1)
                {
                    con.Close();
                    return true;
                }

                else
                {
                    con.Close();
                    return false;

                }


            }

            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }


        public bool GetTextboxItemsBuying(TextBox text1, TextBox text2, TextBox text3, ComboBox salestax, ComboBox purchasetax, String date, int productid, int pricebookid, String namechk)
        {
            int accid = 0;
            int costcenter = 0;
            int acctype = 0;

            int masterid = 0;

            String decimalzero = "";

            try
            {
                decimalzero = icomon.GetDecimalDGV(1);

                //  dgv.Rows.Clear();
            }
            catch
            {

            }

            try
            {
                con = connget.Getcompanyconnection();

                String query = "";
                if (namechk == "rbtn_accountwise")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,fsalestax,fpurchasetax,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=2 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and faccountid<>0";
                }
                else if (namechk == "rbtn_costcenterwise")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,fsalestax,fpurchasetax,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=2 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and fcostcenterid<>0";
                }
                else if (namechk == "rbtn_overall")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,fsalestax,fpurchasetax,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=2 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and faccountid=0 and fcostcenterid=0";

                   // MessageBox.Show(query);

                }




                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);


                int cnt = dt.Rows.Count;


                for (int i = 0; i < cnt; i++)
                {


                    var row = new DataGridViewRow();

                    //  dgv.Rows.Add(row);

                    accid = 0;
                    try
                    {
                        accid = int.Parse(dt.Rows[i]["faccountid"].ToString());
                    }
                    catch
                    {
                        accid = 0;
                    }
                    costcenter = 0;
                    try
                    {
                        costcenter = int.Parse(dt.Rows[i]["fcostcenterid"].ToString());
                    }
                    catch
                    {
                        costcenter = 0;
                    }

                    String sellingrate = "";
                    try
                    {
                        sellingrate = dt.Rows[i]["frate"].ToString();
                        text1.Text = sellingrate;
                        icomon.GetDecimal(text1.Text, text1, 1);
                    }
                    catch
                    {
                        sellingrate = "";
                    }

                    String rt1 = "";
                    try
                    {
                        rt1 = dt.Rows[i]["frate1"].ToString();
                        text2.Text = rt1;
                        icomon.GetDecimal(text2.Text, text2, 1);
                    }
                    catch
                    {
                        rt1 = "";
                    }

                    String rt2 = "";
                    try
                    {
                        rt2 = dt.Rows[i]["frate2"].ToString();
                        text3.Text = rt2;
                        icomon.GetDecimal(text3.Text, text3, 1);
                    }
                    catch
                    {
                        rt2 = "";
                    }

                    String stax = "";
                    try
                    {
                        stax = dt.Rows[i]["fsalestax"].ToString();

                        salestax.SelectedValue = stax;
                    }
                    catch
                    {
                        stax = "0";
                    }

                    String ptax = "";
                    try
                    {
                        ptax = dt.Rows[i]["fpurchasetax"].ToString();
                        purchasetax.SelectedValue = ptax;
                    }
                    catch
                    {
                        ptax = "0";
                    }


                    //String rt3 = "";
                    //try
                    //{
                    //    rt3 = dt.Rows[i]["frate3"].ToString();
                    //}
                    //catch
                    //{
                    //    rt3 = "";
                    //}

                    //String rt4 = "";
                    //try
                    //{
                    //    rt4 = dt.Rows[i]["frate4"].ToString();
                    //}
                    //catch
                    //{
                    //    rt4 = "";
                    //}

                    //String rt5 = "";
                    //try
                    //{
                    //    rt5 = dt.Rows[i]["frate5"].ToString();
                    //}
                    //catch
                    //{
                    //    rt5 = "";
                    //}

                    //String rt6 = "";
                    //try
                    //{
                    //    rt6 = dt.Rows[i]["frate6"].ToString();
                    //}
                    //catch
                    //{
                    //    rt6 = "";
                    //}

                    //String rt7 = "";
                    //try
                    //{
                    //    rt7 = dt.Rows[i]["frate7"].ToString();
                    //}
                    //catch
                    //{
                    //    rt7 = "";
                    //}

                    //String rt8 = "";
                    //try
                    //{
                    //    rt8 = dt.Rows[i]["frate8"].ToString();
                    //}
                    //catch
                    //{
                    //    rt8 = "";
                    //}

                    acctype = 0;
                    try
                    {
                        acctype = int.Parse(dt.Rows[i]["faccounttype"].ToString());
                    }
                    catch
                    {
                        acctype = 0;
                    }
                    masterid = 0;
                    try
                    {
                        masterid = int.Parse(dt.Rows[i]["fmasterid"].ToString());
                    }
                    catch
                    {
                        masterid = 0;
                    }

                    if (namechk == "rbtn_accountwise")
                    {

                        //   dgv.Rows[i].Cells[0].Value = accid;
                    }
                    else if (namechk == "rbtn_costcenterwise")
                    {
                        // dgv.Rows[i].Cells[1].Value = costcenter;
                    }

                    //    sellingrate = icomon.LoadDecimalDGV(sellingrate, decimalzero);

                    //  dgv.Rows[i].Cells[2].Value = sellingrate;




                    //  rt1 = icomon.LoadDecimalDGV(rt1, decimalzero);

                    //   dgv.Rows[i].Cells[3].Value = rt1;




                    //    rt2 = icomon.LoadDecimalDGV(rt2, decimalzero);

                    //   dgv.Rows[i].Cells[4].Value = rt2;




                    //   rt3 = icomon.LoadDecimalDGV(rt3, decimalzero);

                    //    dgv.Rows[i].Cells[5].Value = rt3;




                    //   rt4 = icomon.LoadDecimalDGV(rt4, decimalzero);

                    //  dgv.Rows[i].Cells[6].Value = rt4;




                    // rt5 = icomon.LoadDecimalDGV(rt5, decimalzero);

                    // dgv.Rows[i].Cells[7].Value = rt5;




                    //   rt6 = icomon.LoadDecimalDGV(rt6, decimalzero);

                    //  dgv.Rows[i].Cells[8].Value = rt6;




                    //  rt7 = icomon.LoadDecimalDGV(rt7, decimalzero);

                    //    dgv.Rows[i].Cells[9].Value = rt7;




                    //  rt8 = icomon.LoadDecimalDGV(rt8, decimalzero);

                    //  dgv.Rows[i].Cells[10].Value = rt8;


                    //  dgv.Rows[i].Cells[11].Value = masterid;

                }

                if (acctype == 2)
                {
                    con.Close();
                    return true;
                }

                else
                {
                    con.Close();
                    return false;

                }


            }

            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }


        /*public bool GetDgvItemsBuying(DataGridView dgv, String date, int productid, int pricebookid)
        {
            int accid = 0;
            int costcenter = 0;
            Double sellingrate = 0;
            Double rt1 = 0;
            Double rt2 = 0;
            Double rt3 = 0;
            Double rt4 = 0;
            Double rt5 = 0;
            Double rt6 = 0;
            Double rt7 = 0;
            Double rt8 = 0;
            int acctype = 0;

            int i = 0;
            int rows = 0;

            int masterid = 0;

            String amount = "";
            String ramt = "";

            String rate1amount = "";
            String rate2amount = "";
            String rate3amount = "";
            String rate4amount = "";
            String rate5amount = "";
            String rate6amount = "";
            String rate7amount = "";
            String rate8amount = "";


            String r1amt = "";
            String r2amt = "";
            String r3amt = "";
            String r4amt = "";
            String r5amt = "";
            String r6amt = "";
            String r7amt = "";
            String r8amt = "";

            String decimalzero = "";

            decimalzero = icomon.GetDecimalDGV(1);

            dgv.Rows.Clear();

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=2 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0)", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {


                        accid = reader.GetInt32(0);

                        costcenter = reader.GetInt32(1);

                        sellingrate = reader.GetDouble(2);

                        rt1 = reader.GetDouble(3);

                        rt2 = reader.GetDouble(4);

                        rt3 = reader.GetDouble(5);

                        rt4 = reader.GetDouble(6);

                        rt5 = reader.GetDouble(7);

                        rt6 = reader.GetDouble(8);

                        rt7 = reader.GetDouble(9);

                        rt8 = reader.GetDouble(10);

                        acctype = reader.GetInt32(11);

                        masterid = reader.GetInt32(12);

                     
                            while (i == rows)
                            {
                                dgv.Rows.Add();

                                dgv.Rows[i].Cells[0].Value = accid;

                                dgv.Rows[i].Cells[1].Value = costcenter;

                                

                                amount = sellingrate.ToString();

                                ramt = icomon.LoadDecimalDGV(amount, decimalzero);

                                dgv.Rows[i].Cells[2].Value = ramt;


                                rate1amount = rt1.ToString();

                                r1amt = icomon.LoadDecimalDGV(rate1amount, decimalzero);

                                dgv.Rows[i].Cells[3].Value = r1amt;


                                rate2amount = rt2.ToString();

                                r2amt = icomon.LoadDecimalDGV(rate2amount, decimalzero);

                                dgv.Rows[i].Cells[4].Value = r2amt;


                                rate3amount = rt3.ToString();

                                r3amt = icomon.LoadDecimalDGV(rate3amount, decimalzero);

                                dgv.Rows[i].Cells[5].Value = r3amt;
                       

                                rate4amount = rt4.ToString();

                                r4amt = icomon.LoadDecimalDGV(rate4amount, decimalzero);

                                dgv.Rows[i].Cells[6].Value = r4amt;

                              
                                rate5amount = rt5.ToString();

                                r5amt = icomon.LoadDecimalDGV(rate5amount, decimalzero);

                                dgv.Rows[i].Cells[7].Value = r5amt;

                             
                                rate6amount = rt6.ToString();

                                r6amt = icomon.LoadDecimalDGV(rate6amount, decimalzero);

                                dgv.Rows[i].Cells[8].Value = r6amt;


                                rate7amount = rt7.ToString();

                                r7amt = icomon.LoadDecimalDGV(rate7amount, decimalzero);

                                dgv.Rows[i].Cells[9].Value = r7amt;


                                rate8amount = rt8.ToString();

                                r8amt = icomon.LoadDecimalDGV(rate8amount, decimalzero);

                                dgv.Rows[i].Cells[10].Value = r8amt;


                                dgv.Rows[i].Cells[11].Value = masterid;

                                i++;
                                rows++;

                                break;
                            }
                      




                    }

                    if (acctype == 2)
                    {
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
        }*/

        public bool GetDgvItemsBuying(DataGridView dgv, String date, int productid, int pricebookid, String namechk)
        {
            int accid = 0;
            int costcenter = 0;

            int acctype = 0;

            int masterid = 0;

            String decimalzero = "";
            try
            {

                decimalzero = icomon.GetDecimalDGV(1);

                dgv.Rows.Clear();
            }
            catch
            {

            }

            try
            {
                con = connget.Getcompanyconnection();

                String query = "";
                if (namechk == "rbtn_accountwise")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=2 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and faccountid<>0";
                }
                else if (namechk == "rbtn_costcenterwise")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=2 and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0) and fcostcenterid<>0";
                }
                else if (namechk == "rbtn_overall")
                {
                    query = "select faccountid,fcostcenterid,frate,frate1,frate2,frate3,frate4,frate5,frate6,frate7,frate8,faccounttype,fmasterid from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccounttype=2  and faccountid=0 and fcostcenterid=0";//and( frate<>0 or frate1<>0 or frate2<>0 or frate3<>0 or frate4<>0 or frate5<>0 or frate6<>0 or frate7<>0 or frate8<>0)
                }

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                int cnt = dt.Rows.Count;
                for (int i = 0; i < cnt; i++)
                {
                    var row = new DataGridViewRow();

                    dgv.Rows.Add(row);

                    accid = 0;
                    try
                    {
                        accid = int.Parse(dt.Rows[i]["faccountid"].ToString());
                    }
                    catch
                    {
                        accid = 0;
                    }
                    costcenter = 0;
                    try
                    {
                        costcenter = int.Parse(dt.Rows[i]["fcostcenterid"].ToString());
                    }
                    catch
                    {
                        costcenter = 0;
                    }

                    String sellingrate = "";
                    try
                    {
                        sellingrate = dt.Rows[i]["frate"].ToString();
                    }
                    catch
                    {
                        sellingrate = "";
                    }

                    String rt1 = "";
                    try
                    {
                        rt1 = dt.Rows[i]["frate1"].ToString();
                    }
                    catch
                    {
                        rt1 = "";
                    }

                    String rt2 = "";
                    try
                    {
                        rt2 = dt.Rows[i]["frate2"].ToString();
                    }
                    catch
                    {
                        rt2 = "";
                    }

                    String rt3 = "";
                    try
                    {
                        rt3 = dt.Rows[i]["frate3"].ToString();
                    }
                    catch
                    {
                        rt3 = "";
                    }

                    String rt4 = "";
                    try
                    {
                        rt4 = dt.Rows[i]["frate4"].ToString();
                    }
                    catch
                    {
                        rt4 = "";
                    }

                    String rt5 = "";
                    try
                    {
                        rt5 = dt.Rows[i]["frate5"].ToString();
                    }
                    catch
                    {
                        rt5 = "";
                    }

                    String rt6 = "";
                    try
                    {
                        rt6 = dt.Rows[i]["frate6"].ToString();
                    }
                    catch
                    {
                        rt6 = "";
                    }

                    String rt7 = "";
                    try
                    {
                        rt7 = dt.Rows[i]["frate7"].ToString();
                    }
                    catch
                    {
                        rt7 = "";
                    }


                    String rt8 = "";
                    try
                    {
                        rt8 = dt.Rows[i]["frate8"].ToString();
                    }
                    catch
                    {
                        rt8 = "";
                    }

                    acctype = 0;
                    try
                    {
                        acctype = int.Parse(dt.Rows[i]["faccounttype"].ToString());
                    }
                    catch
                    {
                        acctype = 0;
                    }

                    masterid = 0;
                    try
                    {
                        masterid = int.Parse(dt.Rows[i]["fmasterid"].ToString());
                    }
                    catch
                    {
                        masterid = 0;
                    }

                    if (namechk == "rbtn_accountwise")
                    {
                        dgv.Rows[i].Cells[0].Value = accid;
                    }

                    else if (namechk == "rbtn_costcenterwise")
                    {
                        dgv.Rows[i].Cells[1].Value = costcenter;
                    }




                    sellingrate = icomon.LoadDecimalDGV(sellingrate, decimalzero);

                    dgv.Rows[i].Cells[2].Value = sellingrate;




                    rt1 = icomon.LoadDecimalDGV(rt1, decimalzero);

                    dgv.Rows[i].Cells[3].Value = rt1;




                    rt2 = icomon.LoadDecimalDGV(rt2, decimalzero);

                    dgv.Rows[i].Cells[4].Value = rt2;




                    rt3 = icomon.LoadDecimalDGV(rt3, decimalzero);

                    dgv.Rows[i].Cells[5].Value = rt3;




                    rt4 = icomon.LoadDecimalDGV(rt4, decimalzero);

                    dgv.Rows[i].Cells[6].Value = rt4;




                    rt5 = icomon.LoadDecimalDGV(rt5, decimalzero);

                    dgv.Rows[i].Cells[7].Value = rt5;




                    rt6 = icomon.LoadDecimalDGV(rt6, decimalzero);

                    dgv.Rows[i].Cells[8].Value = rt6;




                    rt7 = icomon.LoadDecimalDGV(rt7, decimalzero);

                    dgv.Rows[i].Cells[9].Value = rt7;




                    rt8 = icomon.LoadDecimalDGV(rt8, decimalzero);

                    dgv.Rows[i].Cells[10].Value = rt8;


                    dgv.Rows[i].Cells[11].Value = masterid;

                }

                if (acctype == 2)
                {
                    con.Close();
                    return true;
                }

                else
                {
                    con.Close();
                    return false;

                }




            }

            catch (Exception E)
            {
                con.Close();
                return false;
            }
        }


        



        public int UpdateRateMaster(int account, int costcenter, Double rate, Double rate1, Double rate2, Double rate3, Double rate4, Double rate5, Double rate6, Double rate7, Double rate8, int salestax, int purchasetax, int mid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("update fl_ratemaster set faccountid=" + account + ",fcostcenterid=" + costcenter + ",frate=" + rate + ",frate1=" + rate1 + ",frate2=" + rate2 + ",frate3=" + rate3 + ",frate4=" + rate4 + ",frate5=" + rate5 + ",frate6=" + rate6 + ",frate7=" + rate7 + ",frate8=" + rate8 + ",fsalestax=" + salestax + ",fpurchasetax=" + purchasetax + " where fmasterid=" + mid + "", con);

                command.ExecuteNonQuery();

                con.Close();

                return 1;
            }
            catch
            {
                con.Close();

                return 0;
            }
        }


        public int UpdateRateMasterThree(Double rate, Double rate1, Double rate2, int salestax, int purchasetax, int mid)
        {

            

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("update fl_ratemaster set frate=" + rate + ",frate1=" + rate1 + ",frate2=" + rate2 + ",fsalestax=" + salestax + ",fpurchasetax=" + purchasetax + " where fmasterid=" + mid + "", con);

                command.ExecuteNonQuery();

                con.Close();

                return 1;
            }
            catch
            {
                con.Close();

                return 0;
            }
        }
       



        /*public void GetTax(String date, int productid, int pricebookid, ComboBox salestax, ComboBox purchasetax)
        {
            int saltax = 0;
            int purtax = 0;
            try
            {
                 con = connget.Getcompanyconnection();

                 SqlCommand command = new SqlCommand("select top 1 fsalestax,fpurchasetax from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        saltax = reader.GetInt32(0);
                        purtax = reader.GetInt32(1);

                        salestax.SelectedValue = saltax.ToString();
                        purchasetax.SelectedValue = purtax.ToString();

                       

                        con.Close();
                    }
                    else
                    {
                        con.Close();

                        salestax.SelectedValue = 0;

                        purchasetax.SelectedValue = 0;

                       
                    }
                }
            }
            catch
            {
                con.Close();

                salestax.SelectedValue = 0;

                purchasetax.SelectedValue = 0;
            }
        }*/


        public void GetTax(String date, int productid, int pricebookid, ComboBox salestax, ComboBox purchasetax, String namechk)
        {
            int saltax = 0;
            int purtax = 0;
            try
            {
                con = connget.Getcompanyconnection();

                String query = "";
                if (namechk == "rbtn_accountwise")
                {
                    query = "select top 1 fsalestax,fpurchasetax from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccountid<>0";
                }
                else if (namechk == "rbtn_costcenterwise")
                {
                    query = "select top 1 fsalestax,fpurchasetax from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and fcostcenterid<>0";
                }
                else if (namechk == "rbtn_overall")
                {
                    query = "select top 1 fsalestax,fpurchasetax from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + " and faccountid=0 and fcostcenterid=0";
                }

                // SqlCommand command = new SqlCommand("select top 1 fsalestax,fpurchasetax from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + "", con);//original

                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        saltax = reader.GetInt32(0);
                        purtax = reader.GetInt32(1);

                        salestax.SelectedValue = saltax.ToString();
                        purchasetax.SelectedValue = purtax.ToString();



                        con.Close();
                    }
                    else
                    {
                        con.Close();

                        salestax.SelectedValue = 0;

                        purchasetax.SelectedValue = 0;


                    }
                }
            }
            catch
            {
                con.Close();

                salestax.SelectedValue = 0;

                purchasetax.SelectedValue = 0;
            }
        }

        public int GetRateExistFlag(int prdid,int accounttype,String date,int pricebookid,int account,int costcenter)
        {

            String sqlqry = "";

            try
            {
                con = connget.Getcompanyconnection();


                sqlqry = "select fmasterid from fl_ratemaster where fprodid=" + prdid + " and faccounttype=" + accounttype + " and fdate='" + date + "' and fpricebookid=" + pricebookid + " and faccountid=" + account + " and fcostcenterid=" + costcenter + "";


                SqlCommand command = new SqlCommand(sqlqry, con);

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

        public int updateratemaster(int proid, int accounttype, String Date)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fmasterid   from fl_ratemaster where faccounttype = " + accounttype + " and fprodid = " + proid + " and fdate ='" + Date + "'", con);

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

      

        public void GetLastDate(int productid, int pricebookid, MaskedTextBox lastdt, String namechk)
        {
            String retdt = "";
            try
            {
                con = connget.Getcompanyconnection();

                String query = "";

                if (namechk == "rbtn_overall")
                {

                    query = "select max(fdate) from fl_ratemaster where fprodid=" + productid + " and fpricebookid=" + pricebookid + " and fcostcenterid=0 and faccountid=0";

                }

                else if (namechk == "rbtn_costcenterwise")
                {
                    query = "select max(fdate) from fl_ratemaster where fprodid=" + productid + " and fpricebookid=" + pricebookid + " and fcostcenterid>0 and faccountid=0";
                }

                else if (namechk == "rbtn_accountwise")
                {
                    query = "select max(fdate) from fl_ratemaster where fprodid=" + productid + " and fpricebookid=" + pricebookid + " and fcostcenterid=0 and faccountid>0";

                }


                // SqlCommand command = new SqlCommand("select top 1 fsalestax,fpurchasetax from fl_ratemaster where fdate='" + date + "' and fprodid=" + productid + " and fpricebookid=" + pricebookid + "", con);//original

                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        try
                        {
                            retdt = reader.GetDateTime(0).ToString("dd-MM-yyyy");//add dd-MM-YYYY
                        }
                        catch
                        {
                            

                        }

                        
                        if ((String.IsNullOrWhiteSpace(retdt)) || (String.IsNullOrEmpty(retdt)) || (retdt==""))
                        {

                            String datefrom = icomon.LoadDateFrom("fl_finacialyear");
                            lastdt.Text = datefrom;
                        }


                        retdt = retdt.Substring(0, 10);

                        lastdt.Text = retdt;




                        con.Close();
                    }
                    else
                    {
                        con.Close();

                      

                    }
                }
            }
            catch
            {
                con.Close();

               
            }
        }

    }
}
