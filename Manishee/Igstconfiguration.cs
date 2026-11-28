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
using System.Data.OleDb;
using System.Windows.Forms;

namespace Manishee
{
    interface Igstconfiguration
    {
        bool LoadVoucherType(ComboBox cmb);

        int Insertgstvouchertype(int fmasterid, int fvouchertype, string fbusinesstype, string fnatureofdoc, int fcol1, int fcol2, int fcol3, int fcol4, int fcol5, string fcol6,string fcol7,string fcol8,string fcol9,string fcol10,float fcol11,float fcol12,float fcol13,float fcol14,float fcol15);

        bool Updategstvouchertype(int fmasterid, int fvouchertype, string fbusinesstype, string fnatureofdoc, int fcol1, int fcol2, int fcol3, int fcol4, int fcol5, string fcol6, string fcol7, string fcol8, string fcol9, string fcol10, float fcol11, float fcol12, float fcol13, float fcol14, float fcol15);
        
        int loadlistview(ListView listview);

        int getlistview(int mid, String column);

        bool Delete(string frolname);

        List<string> GetDatabaseNames();

        string GetCompanynameFromDatabase();

        bool Loadtaxpayer(ComboBox cmb);

        bool LoadState(ComboBox cmb);

        bool Getloadd(TextBox fname, TextBox fgstin, DateTimePicker fgstindate,  TextBox fpin, TextBox fTurnover, TextBox fpan);


        int stateload( ComboBox fstate);

        int taxpayerload(ComboBox taxpayer);


        //bool Getloadd(TextBox fname, TextBox fgstin, DateTime fgstindate, TextBox fstate, TextBox fpin, TextBox fTurnover, TextBox fpan, TextBox ftaxpayertype);

        int InsertAccount(int masterid, String fname, String flegalname, String fgstin, DateTime fgstdate, String ftin, int fstate, String fpin, float faggregate1, String fpan, int ftaxpayertype, String fbankname, String fbranch, String faccountno, String fbranchifsc, int finvoiceno, int fgstvoucher, int faccountmaster, DateTime fdateapplyfrom, int feinvoicehsn, int fqrcode, String fcontactperson, String fmobileno, String fphoneno, String faddress1, String faddress2, String fcity, String fdistrict, String femail, int fcol1, int fcol2, int fcol3, int fcol4, int fcol5, int fcol6, int fcol7, int fcol8, int fcol9, int fcol10, String fcol11, String fcol12, String fcol13, String fcol14, String fcol15, String fcol16, String fcol17, String fcol18, String fcol19, String fcol20, float fcol21, float fcol22, float fcol23, float fcol24, float fcol25, float fcol26, float fcol27, float fcol28, float fcol29, float fcol30);


        bool Updatedata(int masid, String fname, String flegalname, String fgstin, DateTime fgstdate, String ftin, int fstate, String fpin, float faggregate1, String fpan, int ftaxpayertype, String fbankname, String fbranch, String faccountno, String fbranchifsc, int finvoiceno, int fgstvoucher, int faccountmaster, DateTime fdateapplyfrom, int feinvoicehsn, int fqrcode, String fcontactperson, String fmobileno, String fphoneno, String faddress1, String faddress2, String fcity, String fdistrict, String femail, int fcol1, int fcol2, int fcol3, int fcol4, int fcol5, int fcol6, int fcol7, int fcol8, int fcol9, int fcol10, String fcol11, String fcol12, String fcol13, String fcol14, String fcol15, String fcol16, String fcol17, String fcol18, String fcol19, String fcol20, float fcol21, float fcol22, float fcol23, float fcol24, float fcol25, float fcol26, float fcol27, float fcol28, float fcol29, float fcol30, int status);

        int taxpaper(string taxp);

        int id(string com);

        string getconfigname(string taxp);

        bool Getloaddgstconfig(string name, TextBox mid, TextBox txt_name, TextBox legalname, TextBox txt_gstin, DateTimePicker dt_gst_date, ComboBox cmb_state, TextBox txt_pin, TextBox txt_aggtumover, TextBox txt_pan, ComboBox cmb_taxpayer, TextBox txt_bankname, TextBox txt_branch, TextBox accno, TextBox txt_branchifsc, TextBox sigpan, TextBox txt_city, TextBox txt_cperson, TextBox txt_district, TextBox txt_email, TextBox txt_legalname, TextBox txt_accno, TextBox txt_address1, TextBox txt_address2, TextBox txt_pno, TextBox mobileno, TextBox txt_sigpan, CheckBox chk_validinvoice, CheckBox chk_vouchervalid, CheckBox chk_accmas, CheckBox chk_cndndelin, CheckBox chk_einvoice, CheckBox chk_qr, DateTimePicker dtpic_miscel, int ste, int taxp, CheckBox chk_eway_api, CheckBox chk_einvoice_api, TextBox ewayuser, TextBox ewaypass, TextBox einvoiceuser, TextBox einvoicepass);

        int Countgetlistview(int vtype, String btype, int id);



    }

    class fl_gstconfiguration : Igstconfiguration
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        IData icomm = new fl_dataClass();
        String chkconnstr = "";
        public bool LoadVoucherType(ComboBox cmb)
        {
            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select fvouchertype,fvouchername from fl_vouchertypes order by fvouchername", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fvouchername";
                cmb.ValueMember = "fvouchertype";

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


        public int Insertgstvouchertype(int fmasterid, int fvouchertype, string fbusinesstype, string fnatureofdoc, int fcol1, int fcol2, int fcol3, int fcol4, int fcol5, string fcol6,string fcol7,string fcol8,string fcol9,string fcol10,float fcol11,float fcol12,float fcol13,float fcol14,float fcol15)
        {
            int id = 0;
           
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertgstvouchertype]";




                //cmd.Parameters.AddWithValue("@fmasid", fmasterid);
                cmd.Parameters.AddWithValue("@fvouchertype", fvouchertype);
                cmd.Parameters.AddWithValue("@fbusinesstype", fbusinesstype);
                cmd.Parameters.AddWithValue("@fnatureofdoc", fnatureofdoc);
                cmd.Parameters.AddWithValue("@fcol1", fcol1);
                cmd.Parameters.AddWithValue("@fcol2", fcol2);


                cmd.Parameters.AddWithValue("@fcol3", fcol3);


                cmd.Parameters.AddWithValue("@fcol4", fcol4);
                cmd.Parameters.AddWithValue("@fcol5", fcol5);
                cmd.Parameters.AddWithValue("@fcol6", fcol6);
                cmd.Parameters.AddWithValue("@fcol7", fcol7);
                cmd.Parameters.AddWithValue("@fcol8", fcol8);
                cmd.Parameters.AddWithValue("@fcol9", fcol9);
                cmd.Parameters.AddWithValue("@fcol10", fcol10);
                cmd.Parameters.AddWithValue("@fcol11", fcol11);
                cmd.Parameters.AddWithValue("@fcol12", fcol12);
                cmd.Parameters.AddWithValue("@fcol13", fcol13);
                cmd.Parameters.AddWithValue("@fcol14", fcol14);
                cmd.Parameters.AddWithValue("@fcol15", fcol15);

                cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
                cmd.Parameters["@fmasterid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                if (returnParameter.Value != DBNull.Value)
                {
                    cmd.ExecuteNonQuery();
                    id = (int)returnParameter.Value;

                }

                con.Close();

                return id;



            }


            catch (SqlException E)
            {
                con.Close();

                if (E.Number == 2627)
                {
                    //Violation of primary key. Handle Exception

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    MessageBox.Show(E.ToString());
                }
                return 0;
            }
        }


         public bool Updategstvouchertype(int fmasterid, int fvouchertype, string fbusinesstype, string fnatureofdoc, int fcol1, int fcol2, int fcol3, int fcol4, int fcol5, string fcol6, string fcol7, string fcol8, string fcol9, string fcol10, float fcol11, float fcol12, float fcol13, float fcol14, float fcol15)
        {
            try
            {
                
                //update the data in table
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updategstvouchertype]";
                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                cmd.Parameters.AddWithValue("@fvouchertype", fvouchertype);
                cmd.Parameters.AddWithValue("@fbusinesstype", fbusinesstype);
                cmd.Parameters.AddWithValue("@fnatureofdoc", fnatureofdoc);
                cmd.Parameters.AddWithValue("@fcol1", fcol1);
                cmd.Parameters.AddWithValue("@fcol2", fcol2);
               

                cmd.Parameters.AddWithValue("@fcol3", fcol3);


                cmd.Parameters.AddWithValue("@fcol4", fcol4);
                cmd.Parameters.AddWithValue("@fcol5", fcol5);
                cmd.Parameters.AddWithValue("@fcol6", fcol6);
                cmd.Parameters.AddWithValue("@fcol7", fcol7);
                cmd.Parameters.AddWithValue("@fcol8", fcol8);
                cmd.Parameters.AddWithValue("@fcol9", fcol9);

                cmd.Parameters.AddWithValue("@fcol10", fcol10);
                cmd.Parameters.AddWithValue("@fcol11", fcol11);
                cmd.Parameters.AddWithValue("@fcol12", fcol12);
                cmd.Parameters.AddWithValue("@fcol13", fcol13);
                cmd.Parameters.AddWithValue("@fcol14", fcol14);
                cmd.Parameters.AddWithValue("@fcol15", fcol15);
               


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

         public int loadlistview(ListView listview)
         {
             try
             {
                 listview.Items.Clear();
                 string sql = "";
                 con = connget.Getcompanyconnection();
                 //sql = "select fmasterid,fcol1,fvouchertype,fbusinesstype,fnatureofdoc from fl_gstvouchertype where fmasterid<>0  order by fl_gstvouchertype.fmasterid";
                 sql = "select (select fvouchername from fl_vouchertypes where fvouchertype=fl_gstvouchertype.fvouchertype) as fvouchertype,fbusinesstype ,fnatureofdoc,fmasterid from fl_gstvouchertype where fmasterid<>0  order by fl_gstvouchertype.fmasterid";
                 SqlCommand cmd = new SqlCommand(sql, con);

                 

                 int serialNumber = 1;
                 using (SqlDataReader reader = cmd.ExecuteReader())
                 {
                     while (reader.Read())
                     {
                         
                         ListViewItem lv = new ListViewItem();


                         //lv.Text = serialNumber.ToString();
                         lv.SubItems.Add(serialNumber.ToString());
                         //lv.SubItems.Add("");

                         
                         lv.SubItems.Add(reader["fvouchertype"].ToString());
                         lv.SubItems.Add(reader["fbusinesstype"].ToString());
                         lv.SubItems.Add(reader["fnatureofdoc"].ToString());
                         lv.SubItems.Add(reader["fmasterid"].ToString());


                         //lv.Checked = reader.GetInt32(0) == 1;

                         listview.Items.Add(lv);
                         int c = listview.Items.Count;
                       
                         serialNumber++;

                       
                     }

                 }
                 con.Close();
                 return 0;
             }
             catch (Exception E)
             {
                 con.Close();
                 return 0;
             }
         }



         public int getlistview(int mid,String column)
         {
            int result = 0;
             try
             {
                 
                 string sql = "";
                 con = connget.Getcompanyconnection();
                 //sql = "select fmasterid,fcol1,fvouchertype,fbusinesstype,fnatureofdoc from fl_gstvouchertype where fmasterid<>0  order by fl_gstvouchertype.fmasterid";
                 sql = "select "+ column + " from fl_gstvouchertype where fmasterid=" + mid + "";
                 SqlCommand cmd = new SqlCommand(sql, con);



                
                 using (SqlDataReader reader = cmd.ExecuteReader())
                 {
                     if (reader.Read())
                     {

                        result = Convert.ToInt32(reader[""+ column + ""]);


                     }

                 }
                 con.Close();
                 return result;
             }
             catch (Exception E)
             {
                 con.Close();
                 return 0;
             }
         }


         public bool Delete(string frolname)
         {
             //delete the data in table
             String sqlqry = "";
             string frolnme = "";
             try
             {
                 con = connget.Getcompanyconnection();
                 sqlqry = "delete from fl_gstvouchertype where fmasterid='" + frolname + "' ";
                 //delete from fl_role where froleid=4 and frolename !='Administrative'
                 SqlCommand cmd = new SqlCommand(sqlqry, con);



                 /*if (frolname.Text != "Administrative")
                 {
                     MessageBox.Show("Deleted Sucessfully", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                 }
                 else
                 {
                     MessageBox.Show("Unable To Delete", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                 }*/
                 cmd.ExecuteNonQuery();
                 MessageBox.Show("Deleted Sucessfully", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                 con.Close();
                 return true;
             }
             catch (Exception E)
             {

                 con.Close();
                 return false;

             }
         }



        

         public List<string> GetDatabaseNames()
         {
             List<string> databaseNames = new List<string>();
             string databaseselect = "";

             try
             {
                 using (SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=" + databaseselect + ";Integrated Security=true"))
                 {
                     con.Open();

                     DataTable databases = con.GetSchema("Databases");

                     foreach (DataRow database in databases.Rows)
                     {
                         string databaseName = database.Field<string>("database_name");
                         if (databaseName.StartsWith("Manishee"))
                         {
                             databaseNames.Add(databaseName);
                         }
                     }
                 }
             }
             catch (Exception ex)
             {
                 MessageBox.Show("Error loading databases: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
             }

             return databaseNames;
         }

         public bool Getloadd(TextBox fname, TextBox fgstin, DateTimePicker fgstindate,  TextBox fpin, TextBox fTurnover, TextBox fpan)
         {
             try
             {
                 string statequery = "";
                 //string taxpayer = "";
                 con = connget.Getcompanyconnection();
                 string cmdquery = "SELECT fname,fgstin,fgstindate,fstate,fpin,fTurnover,fpan,ftaxpayertype FROM fl_companydetails WHERE fstatus=1";
                 SqlCommand cmd = new SqlCommand(cmdquery, con);
                 int ste = 0;
                 int tax = 0;
                 using (SqlDataReader reader = cmd.ExecuteReader())
                 {
                     if (reader.Read())
                     {
                         fname.Text = reader["fname"].ToString();
                         fgstin.Text = reader["fgstin"].ToString();
                         fgstindate.Value = (DateTime)reader["fgstindate"];
                       

                         fpin.Text = reader["fpin"].ToString();
                         fTurnover.Text = reader["fTurnover"].ToString();
                         fpan.Text = reader["fpan"].ToString();
                        


                     }
                 }



                


                /* taxpayer = "select name from flview_taxpayermastersearch WHERE id=" + tax;
                 SqlCommand cmd2 = new SqlCommand(taxpayer, con);

                 using (SqlDataReader reader2 = cmd2.ExecuteReader())
                 {
                     if (reader2.Read())
                     {
                         string b = reader2["name"].ToString();
                         ftaxpayertype.Items.Add(b);
                         ftaxpayertype.SelectedIndex = 0;
                     }
                 }*/
                 return true;
             }
             catch (Exception ex)
             {
                 MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 return false;
             }
         }

         public int taxpaper(string taxp)
         {
             try
             {
                 con = connget.Getcompanyconnection();
                 string taxpayer = "";
                 int b = 0;
                 taxpayer = "select id from flview_taxpayermastersearch WHERE name='" + taxp + "'";
                 SqlCommand cmd2 = new SqlCommand(taxpayer, con);

                 using (SqlDataReader reader2 = cmd2.ExecuteReader())
                 {
                     if (reader2.Read())
                     {
                         b = Convert.ToInt32(reader2["id"]);

                     }
                 }
                 con.Close();
                 return b;
             }
             catch
             {
                 return 0;
             }
         }


         public int stateload(ComboBox fstate)
         {
             try
             {
                 con = connget.Getcompanyconnection();
                 string taxpayer = "";
                 int b = 0;
                 string statequery = "";


                  string cmdquery = "SELECT fstate FROM fl_companydetails WHERE fstatus=1";
                 SqlCommand cmd = new SqlCommand(cmdquery, con);
                 int ste = 0;
                 //int tax = 0;
                 using (SqlDataReader reader = cmd.ExecuteReader())
                 {
                     if (reader.Read())
                     {
                         ste =Convert.ToInt32(reader["fstate"].ToString());
                     }
                 }





                 statequery = "SELECT fname FROM fl_state WHERE fmasterid=" + ste;
                 SqlCommand cmd1 = new SqlCommand(statequery, con);

                 using (SqlDataReader reader1 = cmd1.ExecuteReader())
                 {
                     if (reader1.Read())
                     {
                         string a = reader1["fname"].ToString();
                         fstate.Items.Add(a);
                         fstate.SelectedIndex = 0;
                     }
                 }
                 con.Close();
                 return ste;
             }
             catch
             {
                 return 0;
             }
         }


         public int taxpayerload(ComboBox taxpayer)
         {
             try
             {
                 con = connget.Getcompanyconnection();
                 string tax = "";
                 int b = 0;
                 string statequery = "";

                 int taxp = 0;
                 string cmdquery = "SELECT ftaxpayertype FROM fl_companydetails WHERE fstatus=1";
                 SqlCommand cmd = new SqlCommand(cmdquery, con);
               
                 //int tax = 0;
                 using (SqlDataReader reader = cmd.ExecuteReader())
                 {
                     if (reader.Read())
                     {
                         taxp = Convert.ToInt32(reader["ftaxpayertype"].ToString());
                     }
                 }




                 tax = "select name from flview_taxpayermastersearch WHERE id=" + taxp;
                 SqlCommand cmd1 = new SqlCommand(tax, con);
                 //MessageBox.Show(tax);
                 using (SqlDataReader reader1 = cmd1.ExecuteReader())
                 {
                     if (reader1.Read())
                     {
                         string a = reader1["name"].ToString();
                         taxpayer.Items.Add(a);
                         taxpayer.SelectedIndex = 0;
                     }
                 }
                 con.Close();
                 return taxp;
             }
             catch
             {
                 return 0;
             }
         }

         public int id(string com)
         {
             try
             {
                 con = connget.Getcompanyconnection();
                 string taxpayer = "";
                 int b = 0;
                 taxpayer = "select fmasterid from fl_gstconfiguration WHERE fname='" + com + "'";
                 SqlCommand cmd2 = new SqlCommand(taxpayer, con);
                 //MessageBox.Show("select fmasterid from fl_gstconfiguration WHERE fname='" + com + "'");
                 using (SqlDataReader reader2 = cmd2.ExecuteReader())
                 {
                     if (reader2.Read())
                     {
                         b = Convert.ToInt32(reader2["fmasterid"]);

                     }
                 }
                 con.Close();
                 return b;
             }
             catch
             {
                 return 0;
             }
         }

         public int InsertAccount(int masterid, String fname, String flegalname, String fgstin, DateTime fgstdate, String ftin, int fstate, String fpin, float faggregate1, String fpan, int ftaxpayertype, String fbankname, String fbranch, String faccountno, String fbranchifsc, int finvoiceno, int fgstvoucher, int faccountmaster, DateTime fdateapplyfrom, int feinvoicehsn, int fqrcode, String fcontactperson, String fmobileno, String fphoneno, String faddress1, String faddress2, String fcity, String fdistrict, String femail, int fcol1, int fcol2, int fcol3, int fcol4, int fcol5, int fcol6, int fcol7, int fcol8, int fcol9, int fcol10, String fcol11, String fcol12, String fcol13, String fcol14, String fcol15, String fcol16, String fcol17, String fcol18, String fcol19, String fcol20, float fcol21, float fcol22, float fcol23, float fcol24, float fcol25, float fcol26, float fcol27, float fcol28, float fcol29, float fcol30)
         {

             int id = 0;

             try
             {

                 con = connget.Getcompanyconnection();
                 SqlCommand cmd = new SqlCommand();
                 cmd.Connection = con;
                 cmd.CommandType = CommandType.StoredProcedure;
                 cmd.CommandText = "[dbo].[InsertGstConfiguration]";
                 cmd.Parameters.AddWithValue("@fmasid", masterid);
                 cmd.Parameters.AddWithValue("@fname", fname);
                 cmd.Parameters.AddWithValue("@flegalname", flegalname);
                 cmd.Parameters.AddWithValue("@fgstin", fgstin);
                 cmd.Parameters.AddWithValue("@fgstdate", fgstdate);
                 cmd.Parameters.AddWithValue("@ftin", ftin);
                 cmd.Parameters.AddWithValue("@fstate", fstate);
                 cmd.Parameters.AddWithValue("@fpin", fpin);
                 cmd.Parameters.AddWithValue("@faggregate1", faggregate1);

                 cmd.Parameters.AddWithValue("@fpan", fpan);
                 cmd.Parameters.AddWithValue("@ftaxpayertype", ftaxpayertype);
                 cmd.Parameters.AddWithValue("@fbankname", fbankname);

                 cmd.Parameters.AddWithValue("@fbranch", fbranch);
                 cmd.Parameters.AddWithValue("@faccountno", faccountno);
                 cmd.Parameters.AddWithValue("@fbranchifsc", fbranchifsc);
                 cmd.Parameters.AddWithValue("@finvoiceno", finvoiceno);
                 cmd.Parameters.AddWithValue("@fgstvoucher", fgstvoucher);
                 cmd.Parameters.AddWithValue("@faccountmaster", faccountmaster);
                 cmd.Parameters.AddWithValue("@fdateapplyfrom", fdateapplyfrom);
                 cmd.Parameters.AddWithValue("@feinvoicehsn", feinvoicehsn);
                 cmd.Parameters.AddWithValue("@fqrcode", fqrcode);
                 cmd.Parameters.AddWithValue("@fcontactperson", fcontactperson);
                 cmd.Parameters.AddWithValue("@fmobileno", fmobileno);
                 cmd.Parameters.AddWithValue("@fphoneno", fphoneno);
                 cmd.Parameters.AddWithValue("@faddress1", faddress1);
                 cmd.Parameters.AddWithValue("@faddress2", faddress2);
                 cmd.Parameters.AddWithValue("@fcity", fcity);
                 cmd.Parameters.AddWithValue("@fdistrict", fdistrict);
                 cmd.Parameters.AddWithValue("@femail", femail);
                 cmd.Parameters.AddWithValue("@fcol1", fcol1);
                 cmd.Parameters.AddWithValue("@fcol2", fcol2);
                 cmd.Parameters.AddWithValue("@fcol3", fcol3);
                 cmd.Parameters.AddWithValue("@fcol4", fcol4);
                 cmd.Parameters.AddWithValue("@fcol5", fcol5);
                 cmd.Parameters.AddWithValue("@fcol6", fcol6);
                 cmd.Parameters.AddWithValue("@fcol7", fcol7);

                 cmd.Parameters.AddWithValue("@fcol8", fcol8);
                 cmd.Parameters.AddWithValue("@fcol9", fcol9);
                 cmd.Parameters.AddWithValue("@fcol10", fcol10);
                 cmd.Parameters.AddWithValue("@fcol11", fcol11);
                 cmd.Parameters.AddWithValue("@fcol12", fcol12);
                 cmd.Parameters.AddWithValue("@fcol13", fcol13);
                 cmd.Parameters.AddWithValue("@fcol14", fcol14);
                 cmd.Parameters.AddWithValue("@fcol15", fcol15);
                 cmd.Parameters.AddWithValue("@fcol16", fcol16);
                 cmd.Parameters.AddWithValue("@fcol17", fcol17);

                 cmd.Parameters.AddWithValue("@fcol18", fcol18);
                 cmd.Parameters.AddWithValue("@fcol19", fcol19);


                 cmd.Parameters.AddWithValue("@fcol20", fcol20);
                 cmd.Parameters.AddWithValue("@fcol21", fcol21);
                 cmd.Parameters.AddWithValue("@fcol22", fcol22);
                 cmd.Parameters.AddWithValue("@fcol23", fcol23);
                 cmd.Parameters.AddWithValue("@fcol24", fcol24);
                 cmd.Parameters.AddWithValue("@fcol25", fcol25);
                 cmd.Parameters.AddWithValue("@fcol26", fcol26);
                 cmd.Parameters.AddWithValue("@fcol27", fcol27);

                 cmd.Parameters.AddWithValue("@fcol28", fcol28);
                 cmd.Parameters.AddWithValue("@fcol29", fcol29);
                 cmd.Parameters.AddWithValue("@fcol30", fcol30);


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

                     MessageBox.Show("Not Saved, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                 }
                 else
                 {

                     MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


                 }


                 return 0;

             }



         }


         public bool Updatedata(int masid, String fname, String flegalname, String fgstin, DateTime fgstdate, String ftin, int fstate, String fpin, float faggregate1, String fpan, int ftaxpayertype, String fbankname, String fbranch, String faccountno, String fbranchifsc, int finvoiceno, int fgstvoucher, int faccountmaster, DateTime fdateapplyfrom, int feinvoicehsn, int fqrcode, String fcontactperson, String fmobileno, String fphoneno, String faddress1, String faddress2, String fcity, String fdistrict, String femail, int fcol1, int fcol2, int fcol3, int fcol4, int fcol5, int fcol6, int fcol7, int fcol8, int fcol9, int fcol10, String fcol11, String fcol12, String fcol13, String fcol14, String fcol15, String fcol16, String fcol17, String fcol18, String fcol19, String fcol20, float fcol21, float fcol22, float fcol23, float fcol24, float fcol25, float fcol26, float fcol27, float fcol28, float fcol29, float fcol30, int status)
         {



             try
             {
                 DateTime currdt = DateTime.Now;


                 con = connget.Getcompanyconnection();
                 SqlCommand cmd = new SqlCommand();
                 cmd.Connection = con;
                 cmd.CommandType = CommandType.StoredProcedure;
                 cmd.CommandText = "[dbo].[UpdateGstConfiguration]";
                 cmd.Parameters.AddWithValue("@fmasterid", masid);
                 cmd.Parameters.AddWithValue("@fname", fname);
                 cmd.Parameters.AddWithValue("@flegalname", flegalname);
                 cmd.Parameters.AddWithValue("@fgstin", fgstin);
                 cmd.Parameters.AddWithValue("@fgstdate", fgstdate);
                 cmd.Parameters.AddWithValue("@ftin", ftin);
                 cmd.Parameters.AddWithValue("@fstate", fstate);
                 cmd.Parameters.AddWithValue("@fpin", fpin);
                 cmd.Parameters.AddWithValue("@faggregate1", faggregate1);

                 cmd.Parameters.AddWithValue("@fpan", fpan);
                 cmd.Parameters.AddWithValue("@ftaxpayertype", ftaxpayertype);
                 cmd.Parameters.AddWithValue("@fbankname", fbankname);

                 cmd.Parameters.AddWithValue("@fbranch", fbranch);
                 cmd.Parameters.AddWithValue("@faccountno", faccountno);
                 cmd.Parameters.AddWithValue("@fbranchifsc", fbranchifsc);
                 cmd.Parameters.AddWithValue("@finvoiceno", finvoiceno);
                 cmd.Parameters.AddWithValue("@fgstvoucher", fgstvoucher);
                 cmd.Parameters.AddWithValue("@faccountmaster", faccountmaster);
                 cmd.Parameters.AddWithValue("@fdateapplyfrom", fdateapplyfrom);
                 cmd.Parameters.AddWithValue("@feinvoicehsn", feinvoicehsn);
                 cmd.Parameters.AddWithValue("@fqrcode", fqrcode);
                 cmd.Parameters.AddWithValue("@fcontactperson", fcontactperson);
                 cmd.Parameters.AddWithValue("@fmobileno", fmobileno);
                 cmd.Parameters.AddWithValue("@fphoneno", fphoneno);
                 cmd.Parameters.AddWithValue("@faddress1", faddress1);
                 cmd.Parameters.AddWithValue("@faddress2", faddress2);
                 cmd.Parameters.AddWithValue("@fcity", fcity);
                 cmd.Parameters.AddWithValue("@fdistrict", fdistrict);
                 cmd.Parameters.AddWithValue("@femail", femail);
                 cmd.Parameters.AddWithValue("@fcol1", fcol1);
                 cmd.Parameters.AddWithValue("@fcol2", fcol2);
                 cmd.Parameters.AddWithValue("@fcol3", fcol3);
                 cmd.Parameters.AddWithValue("@fcol4", fcol4);
                 cmd.Parameters.AddWithValue("@fcol5", fcol5);
                 cmd.Parameters.AddWithValue("@fcol6", fcol6);
                 cmd.Parameters.AddWithValue("@fcol7", fcol7);

                 cmd.Parameters.AddWithValue("@fcol8", fcol8);
                 cmd.Parameters.AddWithValue("@fcol9", fcol9);
                 cmd.Parameters.AddWithValue("@fcol10", fcol10);
                 cmd.Parameters.AddWithValue("@fcol11", fcol11);
                 cmd.Parameters.AddWithValue("@fcol12", fcol12);
                 cmd.Parameters.AddWithValue("@fcol13", fcol13);
                 cmd.Parameters.AddWithValue("@fcol14", fcol14);
                 cmd.Parameters.AddWithValue("@fcol15", fcol15);
                 cmd.Parameters.AddWithValue("@fcol16", fcol16);
                 cmd.Parameters.AddWithValue("@fcol17", fcol17);

                 cmd.Parameters.AddWithValue("@fcol18", fcol18);
                 cmd.Parameters.AddWithValue("@fcol19", fcol19);


                 cmd.Parameters.AddWithValue("@fcol20", fcol20);
                 cmd.Parameters.AddWithValue("@fcol21", fcol21);
                 cmd.Parameters.AddWithValue("@fcol22", fcol22);
                 cmd.Parameters.AddWithValue("@fcol23", fcol23);
                 cmd.Parameters.AddWithValue("@fcol24", fcol24);
                 cmd.Parameters.AddWithValue("@fcol25", fcol25);
                 cmd.Parameters.AddWithValue("@fcol26", fcol26);
                 cmd.Parameters.AddWithValue("@fcol27", fcol27);

                 cmd.Parameters.AddWithValue("@fcol28", fcol28);
                 cmd.Parameters.AddWithValue("@fcol29", fcol29);
                 cmd.Parameters.AddWithValue("@fcol30", fcol30);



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

         public bool LoadState(ComboBox cmb)
         {
             try
             {

                 con = connget.Getcompanyconnection();



                 SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_statemastersearch order by name", con);

                 DataTable dt = new DataTable();

                 da.Fill(dt);

                 cmb.DataSource = dt;

                 cmb.DisplayMember = "name";
                 cmb.ValueMember = "id";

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

         public bool Loadtaxpayer(ComboBox cmb)
         {


             try
             {

                 con = connget.Getcompanyconnection();

                 // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                 SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_taxpayermastersearch order by name", con);

                 DataTable dt = new DataTable();

                 da.Fill(dt);

                 cmb.DataSource = dt;

                 cmb.DisplayMember = "name";
                 cmb.ValueMember = "id";
                 cmb.SelectedValue = 1;

                 con.Close();

                 return true;
             }

             catch (Exception E)
             {
                 con.Close();

                 return false;

             }


         }

         public string GetCompanynameFromDatabase()
         {
             try
             {

                 con = connget.Getcompanyconnection();
                 {

                     SqlCommand command = new SqlCommand("SELECT fname,fgstin,fgstindate,fstate,fpin,fTurnover,fpan,ftaxpayertype FROM fl_companydetails WHERE fstatus=1", con);

                     string companyName = command.ExecuteScalar().ToString();

                     return companyName;

                     //string name = command.ExecuteScalar().ToString();

                     //return name;


                 }
             }
             catch (Exception ex)
             {
                 MessageBox.Show("Error retrieving company name:.... " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 return "";
             }
         }



         public bool Getloaddgstconfig(string name, TextBox mid, TextBox txt_name, TextBox legalname, TextBox txt_gstin, DateTimePicker dt_gst_date, ComboBox cmb_state, TextBox txt_pin, TextBox txt_aggtumover, TextBox txt_pan, ComboBox cmb_taxpayer, TextBox txt_bankname, TextBox txt_branch,TextBox accno, TextBox txt_branchifsc,TextBox sigpan, TextBox txt_city, TextBox txt_cperson, TextBox txt_district, TextBox txt_email, TextBox txt_legalname, TextBox txt_accno, TextBox txt_address1, TextBox txt_address2, TextBox txt_pno, TextBox mobileno, TextBox txt_sigpan,  CheckBox chk_validinvoice, CheckBox chk_vouchervalid, CheckBox chk_accmas, CheckBox chk_cndndelin, CheckBox chk_einvoice, CheckBox chk_qr, DateTimePicker dtpic_miscel, int ste, int taxp,CheckBox chk_eway_api,CheckBox chk_einvoice_api,TextBox ewayuser,TextBox ewaypass,TextBox einvoiceuser,TextBox einvoicepass)
         {
            
                try
                 {
                     string statequery = "";
                     string taxpayer = "";
                     con = connget.Getcompanyconnection();
                     string cmdquery = "select fmasterid,fname,flegalname,fgstin,fgstdate,fstate,fpin,faggregate1,fpan,ftaxpayertype,fbankname,fbranch,faccountno,fbranchifsc,finvoiceno,fgstvoucher,faccountmaster,fdateapplyfrom,feinvoicehsn,fqrcode,fcontactperson,fmobileno,fphoneno,faddress1,faddress2,fcity,fdistrict,femail,fcol1,fcol2,fcol3,fcol11,fcol12,fcol13,fcol14 from fl_gstconfiguration WHERE fname='" + name+ "'";
                     SqlCommand cmd = new SqlCommand(cmdquery, con);
                     //int ste = 0;
                     //int tax = 0;
                     using (SqlDataReader reader = cmd.ExecuteReader())
                     {
                         if (reader.Read())
                         {
                             mid.Text = reader["fmasterid"].ToString();
                             txt_name.Text = reader["fname"].ToString();
                             legalname.Text = reader["flegalname"].ToString();
                             txt_gstin.Text = reader["fgstin"].ToString();
                             dt_gst_date.Value = (DateTime)reader["fgstdate"];

                             //txt_tin.Text = reader["ftin"].ToString();
                             ste =Convert.ToInt32(reader["fstate"]);
                            // ste = Convert.ToInt32(state);
                            

                             txt_pin.Text = reader["fpin"].ToString();
                             txt_aggtumover.Text = reader["faggregate1"].ToString();
                             txt_pan.Text = reader["fpan"].ToString();
                             txt_sigpan.Text = reader["fpan"].ToString();
                             taxp = Convert.ToInt32(reader["ftaxpayertype"]);

                            // tax = Convert.ToInt32(taxpa);

                             txt_bankname.Text = reader["fbankname"].ToString();
                             txt_branch.Text = reader["fbranch"].ToString();
                             txt_accno.Text = reader["faccountno"].ToString();
                             txt_branchifsc.Text = reader["fbranchifsc"].ToString();


                             txt_city.Text = reader["fcity"].ToString();

                             txt_cperson.Text = reader["fcontactperson"].ToString();
                             mobileno.Text = reader["fmobileno"].ToString();
                             txt_pno.Text = reader["fphoneno"].ToString();
                             txt_address1.Text = reader["faddress1"].ToString();
                             txt_address2.Text = reader["faddress2"].ToString();
                             txt_district.Text = reader["fdistrict"].ToString();
                             txt_email.Text = reader["femail"].ToString();
                             int invo = Convert.ToInt32(reader["finvoiceno"]);
                             if(invo==1)
                             {
                                 chk_validinvoice.Checked = true;
                             }
                             else if (invo == 0)
                             {
                                 chk_validinvoice.Checked = false;
                             }

                             int getvoucher = Convert.ToInt32(reader["fgstvoucher"]);
                             if (getvoucher == 1)
                             {
                                 chk_vouchervalid.Checked = true;
                             }
                             else if (getvoucher == 0)
                             {
                                 chk_vouchervalid.Checked = false;
                             }

                             int accountmaster = Convert.ToInt32(reader["faccountmaster"]);
                             if (accountmaster == 1)
                             {
                                 chk_accmas.Checked = true;
                             }
                             else if (accountmaster == 0)
                             {
                                 chk_accmas.Checked = false;
                             }

                             int einvoiceh = Convert.ToInt32(reader["feinvoicehsn"]);
                             if (einvoiceh == 1)
                             {
                                 chk_einvoice.Checked = true;
                             }
                             else if (einvoiceh == 0)
                             {
                                 chk_einvoice.Checked = false;
                             }

                             int qrcode = Convert.ToInt32(reader["fqrcode"]);
                             if (qrcode == 1)
                             {
                                 chk_qr.Checked = true;
                             }
                             else if (qrcode == 0)
                             {
                                 chk_qr.Checked = false;
                             }


                             int cndn = Convert.ToInt32(reader["fcol1"]);
                             if (cndn == 1)
                             {
                                 chk_cndndelin.Checked = true;
                             }
                             else if (cndn == 0)
                             {
                                 chk_cndndelin.Checked = false;
                             }


                             dtpic_miscel.Value = (DateTime)reader["fdateapplyfrom"];


                              int ewayapiactive = Convert.ToInt32(reader["fcol2"]);
                              if (ewayapiactive == 1)
                              {
                                    chk_eway_api.Checked = true;
                              }

                              int einvoiceapiactive = Convert.ToInt32(reader["fcol3"]);
                              if (einvoiceapiactive == 1)
                              {
                                 chk_einvoice_api.Checked = true;
                              }

                               ewayuser.Text = reader["fcol11"].ToString();
                               ewaypass.Text = reader["fcol12"].ToString();
                               einvoiceuser.Text = reader["fcol13"].ToString();
                               einvoicepass.Text = reader["fcol14"].ToString();

                          }
                     }






                     statequery = "SELECT fname FROM fl_state WHERE fmasterid=" + ste;
                     SqlCommand cmd1 = new SqlCommand(statequery, con);

                     using (SqlDataReader reader1 = cmd1.ExecuteReader())
                     {
                         if (reader1.Read())
                         {
                             string a = reader1["fname"].ToString();
                             cmb_state.Items.Add(a);
                             cmb_state.SelectedIndex = 0;
                         }
                     }


                     taxpayer = "select name from flview_taxpayermastersearch WHERE id=" + taxp;
                     SqlCommand cmd2 = new SqlCommand(taxpayer, con);

                     using (SqlDataReader reader2 = cmd2.ExecuteReader())
                     {
                         if (reader2.Read())
                         {
                             string b = reader2["name"].ToString();
                             cmb_taxpayer.Items.Add(b);
                             cmb_taxpayer.SelectedIndex = 0;
                         }
                     }
                     return true;
                 }


                catch (Exception ex)
             {
                 MessageBox.Show("Error loadings data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 return false;
             }
         }

         public string getconfigname(string taxp)
         {
             try
             {
                 con = connget.Getcompanyconnection();
                 string taxpayer = "";
                 string b = "";
                 taxpayer = "select fname from fl_gstconfiguration WHERE fname='" + taxp + "'";
                 SqlCommand cmd2 = new SqlCommand(taxpayer, con);

                 using (SqlDataReader reader2 = cmd2.ExecuteReader())
                 {
                     if (reader2.Read())
                     {
                         b = reader2["fname"].ToString();

                     }
                 }
                 con.Close();
                 return b;
             }
             catch
             {
                 return "";
             }
         }


        public int Countgetlistview(int vtype, String btype, int id)
        {
            int result = 0;
            try
            {

                string sql = "";

                con = connget.Getcompanyconnection();
                
                sql = "select count(fmasterid) as fmasterid from fl_gstvouchertype where fvouchertype=" + vtype + " and fbusinesstype='"+ btype + "' and fmasterid not in("+ id + ")";

                SqlCommand cmd = new SqlCommand(sql, con);




                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        result = Convert.ToInt32(reader["fmasterid"]);


                    }

                }
                con.Close();
                return result;
            }
            catch (Exception E)
            {
                con.Close();
                return 0;
            }
        }


    }
}
