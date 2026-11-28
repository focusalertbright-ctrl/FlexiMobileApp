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
    interface IBrQr
    {

        DataTable printset(string invo, string vtype, string finid, string genbarcode, string cus1, string cus2);
        DataTable printset1();
        DataTable printsetcustom();

        string VBarcodeset(String fvtype);
   
    }


    class BrQR : IBrQr
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();


        public DataTable printset(string invo, string vtype, string finid, string genbarcode, string cus1, string cus2)
        {
            string sqlqry = "";
            DataTable table = new DataTable();
            try
            {
                //where InvoiceNo='PJF001' where InvoiceNo='VII001'



                if (invo != "" && vtype != "" && finid != "" && genbarcode != "" && cus1 != "" && cus2 != "")
                {

                    con = connget.Getcompanyconnection();
                    SqlDataAdapter da = new SqlDataAdapter("select fprodid,fqty,fdebitacc,fcostcenter from fl_data where fvoucherno='" + invo + "' and fvchindex=" + vtype + " and fprodid>0 and ffinid=" + finid, con);

                    // select *from flview_printsettings where InvoiceNo=1 and ffinid=1 and fvchindex=3000
                    //MessageBox.Show("select fprodid,fqty,fdebitacc,fcostcenter from fl_data where fvoucherno='" + invo + "' and fvchindex=" + vtype + " and ffinid=" + finid);

                    da.Fill(table);

                    int a = table.Rows.Count;
                    table.Columns.Add("P1", typeof(string));
                    table.Columns.Add("P2", typeof(string));
                    table.Columns.Add("Rate", typeof(string));

                    for (int i = 0; i < a; i++)
                    {
                        object proid = table.Rows[i][0];
                        int pid = Convert.ToInt32(proid.ToString());
                        con = connget.Getcompanyconnection();
                        SqlDataAdapter pda = new SqlDataAdapter("select " + genbarcode + " from fl_productmaster where fmasterid=" + pid, con);
                        DataTable productTable = new DataTable();
                        pda.Fill(productTable);

                        if (productTable.Rows.Count > 0)
                        {
                            
                                string p1Value = productTable.Rows[0][0].ToString();
                                table.Rows[i]["P1"] = p1Value;// Assuming the first column contains the value for P1
                                // Add the value to the "P1" column of the current row in your main table
                                //string p2Value = productTable.Rows[0][1].ToString();
                                //table.Rows[i]["P2"] = p2Value;
                           
                        }
                    }



                    for (int i = 0; i < a; i++)
                    {
                        string value = "frate";
                        string inputString = cus1;
                        char firstLetter = inputString[0];
                        if (firstLetter == 's')
                        {
                            int fg = 1;
                            //string rate = cus2.Substring(cus2.IndexOf("-") + 1);


                            string rate = cus1;
                            string type = rate.Substring(0, 1);  // First character
                            string acccos = rate.Substring(1, rate.Length - 3);  // From second character to third-last character
                            string RT = rate.Substring(rate.Length - 1);  // Last character

                            object proid = table.Rows[i][0];
                            int pid = Convert.ToInt32(proid.ToString());



                            if (acccos == "acc")
                            {
                                object debit = table.Rows[i][2];
                                int dacc = Convert.ToInt32(debit.ToString());

                                if(RT !="0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                               
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + "  and faccountid=" + dacc, con);
                                DataTable Ptable = new DataTable();
                                //MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=" + dacc);
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                    // for (int c = 0; c < Ptable.Rows.Count; c++)
                                    //{
                                    string rt = Ptable.Rows[0][0].ToString(); // Assuming the first column contains the value for P1
                                    // Add the value to the "P1" column of the current row in your main table
                                    if (rt != "0")
                                    {
                                        table.Rows[i]["P2"] = rt;
                                    }
                                    // }
                                }
                                else
                                {
                                    table.Rows[i]["P2"] = 0;
                                }
                            }



                            else if (acccos == "cos")
                            {
                                object Costcenter = table.Rows[i][3];
                                int Cter = Convert.ToInt32(Costcenter.ToString());


                                if (RT != "0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and fcostcenterid=" + Cter, con);
                                DataTable Ptable = new DataTable();
                                // MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and fcostcenterid=" + Cter);
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                    //  for (int c = 0; c < Ptable.Rows.Count; c++)
                                    // {
                                    string rt = Ptable.Rows[0][0].ToString(); // Assuming the first column contains the value for P1
                                    // Add the value to the "P1" column of the current row in your main table
                                    if (rt != "0")
                                    {
                                        table.Rows[i]["P2"] = rt;
                                    }
                                    //}
                                }
                                else
                                {
                                    table.Rows[i]["P2"] = 0;
                                }
                            }


                            else if (acccos == "ovr")
                            {



                                if (RT != "0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=0 and fcostcenterid=0", con);
                                DataTable Ptable = new DataTable();
                                //MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=0 and fcostcenterid=0");
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                    for (int c = 0; c < Ptable.Rows.Count; c++)
                                    {
                                        string rt = Ptable.Rows[c][0].ToString(); // Assuming the first column contains the value for P1
                                        // Add the value to the "P1" column of the current row in your main table
                                        if (rt != "0")
                                        {
                                            table.Rows[i]["P2"] = rt;
                                        }
                                    }
                                }
                                else
                                {
                                    table.Rows[i]["P2"] = 0;
                                }
                            }


                        }
                        else if (firstLetter == 'b')
                        {
                            int fg = 2;
                            string rate = cus1;
                            string type = rate.Substring(0, 1);  // First character
                            string acccos = rate.Substring(1, rate.Length - 3);  // From second character to third-last character
                            string RT = rate.Substring(rate.Length - 1);  // Last character

                            object proid = table.Rows[i][0];
                            int pid = Convert.ToInt32(proid.ToString());



                            if (acccos == "acc")
                            {
                                object debit = table.Rows[i][2];
                                int dacc = Convert.ToInt32(debit.ToString());


                                if (RT != "0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=" + dacc, con);
                                DataTable Ptable = new DataTable();
                                //MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=" + dacc);
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                    //for (int c = 0; c < Ptable.Rows.Count; c++)
                                    //{
                                    string rt = Ptable.Rows[0][0].ToString(); // Assuming the first column contains the value for P1
                                    // Add the value to the "P1" column of the current row in your main table
                                    if (rt != "0")
                                    {
                                        table.Rows[i]["P2"] = rt;
                                    }
                                    //}
                                }
                                else
                                {
                                    table.Rows[i]["P2"] = 0;
                                }
                            }



                            else if (acccos == "cos")
                            {
                                object Costcenter = table.Rows[i][3];
                                int Cter = Convert.ToInt32(Costcenter.ToString());


                                if (RT != "0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and fcostcenterid=" + Cter, con);
                                DataTable Ptable = new DataTable();
                                //MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and fcostcenterid=" + Cter);
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                    // for (int c = 0; c < Ptable.Rows.Count; c++)
                                    //{
                                    string rt = Ptable.Rows[0][0].ToString(); // Assuming the first column contains the value for P1
                                    // Add the value to the "P1" column of the current row in your main table
                                    if (rt != "0")
                                    {
                                        table.Rows[i]["P2"] = rt;
                                    }
                                    // }
                                }
                                else
                                {
                                    table.Rows[i]["P2"] = 0;
                                }
                            }


                            else if (acccos == "ovr")
                            {



                                if (RT != "0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=0 and fcostcenterid=0", con);
                                DataTable Ptable = new DataTable();
                                //MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=0 and fcostcenterid=0");
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                    for (int c = 0; c < Ptable.Rows.Count; c++)
                                    {
                                        string rt = Ptable.Rows[c][0].ToString(); // Assuming the first column contains the value for P1
                                        // Add the value to the "P1" column of the current row in your main table
                                        if (rt != "0")
                                        {
                                            table.Rows[i]["P2"] = rt;
                                        }
                                    }
                                }
                                else
                                {
                                    table.Rows[i]["P2"] = 0;
                                }
                            }
                        }


                        else 
                        {
                            object proid = table.Rows[i][0];
                            int pid = Convert.ToInt32(proid.ToString());
                            con = connget.Getcompanyconnection();
                            SqlDataAdapter pda = new SqlDataAdapter("select " + cus1 + " from fl_productmaster where fmasterid=" + pid, con);
                            DataTable productTable = new DataTable();
                            pda.Fill(productTable);

                            if (productTable.Rows.Count > 0)
                            {

                               // string p1Value = productTable.Rows[0][0].ToString();
                                //table.Rows[i]["P1"] = p1Value;// Assuming the first column contains the value for P1
                                // Add the value to the "P1" column of the current row in your main table
                                string p2Value = productTable.Rows[0][0].ToString();
                                table.Rows[i]["P2"] = p2Value;

                            }
                        }

                    }








                    for (int i = 0; i < a; i++)
                    {
                        string value = "frate";
                        string inputString = cus2;
                        char firstLetter = inputString[0];
                        if (firstLetter == 's')
                        {
                            int fg = 1;
                            //string rate = cus2.Substring(cus2.IndexOf("-") + 1);
                           

                           string rate  = cus2;
                           string type = rate.Substring(0, 1);  // First character
                           string acccos = rate.Substring(1, rate.Length - 3);  // From second character to third-last character
                           string RT = rate.Substring(rate.Length - 1);  // Last character

                             object proid = table.Rows[i][0];
                            int pid = Convert.ToInt32(proid.ToString());

                             

                            if (acccos == "acc")
                            {
                                 object debit = table.Rows[i][2];
                            int dacc = Convert.ToInt32(debit.ToString());


                            if (RT != "0")
                            {
                                value = value + RT;
                            }
                            else
                            {
                                value = value;
                            }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + "  and faccountid=" + dacc, con);
                                DataTable Ptable = new DataTable();
                                //MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=" + dacc);
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                   // for (int c = 0; c < Ptable.Rows.Count; c++)
                                    //{
                                        string rt = Ptable.Rows[0][0].ToString(); // Assuming the first column contains the value for P1
                                        // Add the value to the "P1" column of the current row in your main table
                                        if (rt != "0")
                                        {
                                            table.Rows[i]["Rate"] = rt;
                                        }
                                   // }
                                }
                                else
                                {
                                    table.Rows[i]["Rate"] = 0;
                                }
                            }



                            else if(acccos == "cos")
                            {
                                object Costcenter = table.Rows[i][3];
                                int Cter = Convert.ToInt32(Costcenter.ToString());


                                if (RT != "0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and fcostcenterid=" + Cter, con);
                                DataTable Ptable = new DataTable();
                               // MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and fcostcenterid=" + Cter);
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                  //  for (int c = 0; c < Ptable.Rows.Count; c++)
                                   // {
                                        string rt = Ptable.Rows[0][0].ToString(); // Assuming the first column contains the value for P1
                                        // Add the value to the "P1" column of the current row in your main table
                                        if (rt != "0")
                                        {
                                            table.Rows[i]["Rate"] = rt;
                                        }
                                    //}
                                }
                                else
                                {
                                    table.Rows[i]["Rate"] = 0;
                                }
                            }


                            else if (acccos == "ovr")
                            {



                                if (RT != "0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=0 and fcostcenterid=0", con);
                                DataTable Ptable = new DataTable();
                                //MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=0 and fcostcenterid=0");
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                    for (int c = 0; c < Ptable.Rows.Count; c++)
                                    {
                                        string rt = Ptable.Rows[c][0].ToString(); // Assuming the first column contains the value for P1
                                        // Add the value to the "P1" column of the current row in your main table
                                        if (rt != "0")
                                        {
                                            table.Rows[i]["Rate"] = rt;
                                        }
                                    }
                                }
                                else
                                {
                                    table.Rows[i]["Rate"] = 0;
                                }
                            }


                        }
                        else if (firstLetter == 'b')
                        {
                            int fg = 2;
                            string rate = cus2;
                            string type = rate.Substring(0, 1);  // First character
                            string acccos = rate.Substring(1, rate.Length - 3);  // From second character to third-last character
                            string RT = rate.Substring(rate.Length - 1);  // Last character

                            object proid = table.Rows[i][0];
                            int pid = Convert.ToInt32(proid.ToString());



                            if (acccos == "acc")
                            {
                                object debit = table.Rows[i][2];
                                int dacc = Convert.ToInt32(debit.ToString());


                                if (RT != "0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=" + dacc, con);
                                DataTable Ptable = new DataTable();
                                //MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=" + dacc);
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                    //for (int c = 0; c < Ptable.Rows.Count; c++)
                                    //{
                                        string rt = Ptable.Rows[0][0].ToString(); // Assuming the first column contains the value for P1
                                        // Add the value to the "P1" column of the current row in your main table
                                        if (rt != "0")
                                        {
                                            table.Rows[i]["Rate"] = rt;
                                        }
                                    //}
                                }
                                else
                                {
                                    table.Rows[i]["Rate"] =0;
                                }
                            }



                            else if (acccos == "cos")
                            {
                                object Costcenter = table.Rows[i][3];
                                int Cter = Convert.ToInt32(Costcenter.ToString());


                                if (RT != "0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and fcostcenterid=" + Cter, con);
                                DataTable Ptable = new DataTable();
                                //MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and fcostcenterid=" + Cter);
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                   // for (int c = 0; c < Ptable.Rows.Count; c++)
                                    //{
                                        string rt = Ptable.Rows[0][0].ToString(); // Assuming the first column contains the value for P1
                                        // Add the value to the "P1" column of the current row in your main table
                                        if (rt != "0")
                                        {
                                            table.Rows[i]["Rate"] = rt;
                                        }
                                   // }
                                }
                                else
                                {
                                    table.Rows[i]["Rate"] = 0;
                                }
                            }


                            else if (acccos == "ovr")
                            {



                                if (RT != "0")
                                {
                                    value = value + RT;
                                }
                                else
                                {
                                    value = value;
                                }
                                con = connget.Getcompanyconnection();
                                SqlDataAdapter pda = new SqlDataAdapter("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg +" and faccountid=0 and fcostcenterid=0", con);
                                DataTable Ptable = new DataTable();
                                //MessageBox.Show("select " + value + " from fl_ratemaster where fprodid=" + pid + " and faccounttype=" + fg + " and faccountid=0 and fcostcenterid=0");
                                pda.Fill(Ptable);

                                if (Ptable.Rows.Count > 0)
                                {
                                    for (int c = 0; c < Ptable.Rows.Count; c++)
                                    {
                                        string rt = Ptable.Rows[c][0].ToString(); // Assuming the first column contains the value for P1
                                        // Add the value to the "P1" column of the current row in your main table
                                        if (rt != "0")
                                        {
                                            table.Rows[i]["Rate"] = rt;
                                        }
                                    }
                                }
                                else
                                {
                                    table.Rows[i]["Rate"] = 0;
                                }
                            }
                        }

                        else
                        {
                            object proid = table.Rows[i][0];
                            int pid = Convert.ToInt32(proid.ToString());
                            con = connget.Getcompanyconnection();
                            SqlDataAdapter pda = new SqlDataAdapter("select "+ cus2 + " from fl_productmaster where fmasterid=" + pid, con);
                            DataTable productTable = new DataTable();
                            pda.Fill(productTable);

                            if (productTable.Rows.Count > 0)
                            {

                                // string p1Value = productTable.Rows[0][0].ToString();
                                //table.Rows[i]["P1"] = p1Value;// Assuming the first column contains the value for P1
                                // Add the value to the "P1" column of the current row in your main table
                                string p2Value = productTable.Rows[0][0].ToString();
                                table.Rows[i]["Rate"] = p2Value;

                            }
                        }

                    }



                    int row = table.Columns.Count;



                    int rowCount = table.Rows.Count;
                    int columnCount = table.Columns.Count;

                    for (int i = 0; i < rowCount; i++)
                    {
                        for (int j = 0; j < columnCount; j++)
                        {
                            string columnName = table.Columns[j].ColumnName;
                            object cellValue = table.Rows[i][j];
                            // Use cellValue as needed, such as printing it or storing it in another data structure
                            string data = cellValue.ToString();
                        }
                    }



                }

                return table;
            }
            catch
            {
                return table;
            }
        }

        public DataTable printset1()
        {
            DataTable table = new DataTable();
            try
            {


                con = connget.Getcompanyconnection();

                SqlDataAdapter das = new SqlDataAdapter("select fname as companyname,fcompanyaddress as Address,(select fname from fl_state where fmasterid=fstate) as state,fgstin as gstin,(select fname from fl_city where fmasterid=fcity)  as city,(select fcode from fl_state where fmasterid=fstate) as code,flogo,fpin as fpin,femail as email,fmobile as mobile from fl_companydetails", con);




                das.Fill(table);
                int a = table.Rows.Count;

                return table;
            }
            catch
            {
                return table;
            }
        }

        public DataTable printsetcustom()
        {
            DataTable table = new DataTable();
            try
            {


                con = connget.Getcompanyconnection();

                SqlDataAdapter das = new SqlDataAdapter("select (select fname from fl_customcombobox where fmasterid=fcustomid) as fcustom1,fcustom2 as fcustom2,fcustom3 as fcustom3,fcustom4 as fcustom4,fcustom5 as fcustom5,fcustom6 as fcustom6,fcustom7 as fcustom7,fcustom8 as fcustom8,fcustom9 as fcustom9,fcustom10 as fcustom10,fcustom11 as fcustom11,fcustom12 as fcustom12,fcustom13 as fcustom13,fcustom14 as fcustom14,fcustom15 as fcustom15,fcustom16 as fcustom16,fcustom17 as fcustom17,fcustom18 as fcustom18,fcustom19 as fcustom19,fcustom20 as fcustom20,fcustom21 as fcustom21,fcustom22 as fcustom22,fcustom23 as fcustom23,fcustom24 as fcustom24,fcustom25 as fcustom25,fcustom26 as fcustom26,fcustom27 as fcustom27,fcustom28 as fcustom28,fcustom29 as fcustom29,fcustom30 as fcustom30 from fl_customheader INNER JOIN fl_header ON fl_customheader.fcustomid = fl_header.hid   where ffinid=1 and vno='1' and vind=1", con);

                //(select fname from fl_customcombobox where fmasterid=fcustomid)


                das.Fill(table);
                int a = table.Rows.Count;

                return table;
            }
            catch
            {
                return table;
            }
        }


        public string VBarcodeset(String fvtype)
        {
            string val = "";
            try
            {
                con = connget.Getcompanyconnection();

                string cmdquery = "select fwidth,fheight,fleftmargin,fgap,fhorizontal,fvertical,fcol1,fcol2 from fl_barcode where fvouchertype="+ fvtype;

                //(select fname from fl_customcombobox where fmasterid=fcustomid)
                SqlCommand cmd = new SqlCommand(cmdquery, con);

               // MessageBox.Show("select fwidth,fheight,fleftmargin,fgap,fhorizontal,fvertical,fcol1,fcol2 from fl_barcode where fvouchertype=" + fvtype);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {


                        string fixedBarcodeWidth = (string)(reader["fwidth"]);
                        string fixedBarcodeHeight = (string)(reader["fheight"]);
                        string Leftmgn = (string)(reader["fleftmargin"]);
                        string Gap = (string)(reader["fgap"]);
                        string colum = (string)(reader["fhorizontal"]);
                        string proname = (string)(reader["fvertical"]);
                        string cus1 = (string)(reader["fcol1"]);
                        string cus2 = (string)(reader["fcol2"]);



                        val = fixedBarcodeWidth + ";" + fixedBarcodeHeight + ";" + Leftmgn + ";" + Gap + ";" + colum+";"+proname+";"+cus1+";"+cus2;

                    }
                }

                return val;
            }
            catch
            {
                return val;
            }
        }


      
    }
}
