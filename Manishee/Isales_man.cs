using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Data.Linq;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace Manishee
{
    interface Isalesman
    {
        //Currency table
        //int insert(String Name, String Code, String Symbol, String Change, int AccDecimal, double Convrate, byte[] Image);
        //bool Getcurrency(int id, TextBox Name, TextBox Code, TextBox Symbol, TextBox Change, TextBox AccDecimal, TextBox Convrate);

        //bool GetcurrencyPhoto(PictureBox image, int id);

        //int Loadcurrencymaster(DataGridView dgv);

        //void Getcurrencymaster(DataGridView DGV, String Search, String SearchText, String view);

        //bool Update(int masid, String Name, String Code, String Symbol, String Change, int AccDecimal, double Convrate, byte[] Image);

        //bool Delete(int mid);

        //String CheckDuplicateCode(String code, int masid, String Storeproc);
        //String CheckDuplicate(String name, int masid, String Storeproc);

        //area table

        //int insertarea(int Seqid, String Name, String Code, String Printname, String Address, int Grpid, String Pin, int User, int Status);

        //bool Updatearea(int masid,int Seqid, String Name, String Code, String Printname, String Address, int Grpid, String Pin, int User, int Status);

        //bool Getarea(int mid, TextBox masid, TextBox Name, TextBox Code, TextBox Printname, TextBox Address,TextBox Pin, CheckBox status);

        //int Loadarea(DataGridView dgv);

        //bool Deletearea(int mid);

        //void Getarea(DataGridView DGV, String Search, String SearchText, String view);

        //String CheckDuplicateCode(String code, int mid, String Storeproc);
        //String CheckDuplicate(String name, int mid, String Storeproc);

        //sales man

        int insertsales(int Seqid, String Name, String Code, int Grpid, String Printname, String CounterCode, String Mobile, String Extn, String AlterPhone, String Mail, String Address, int Area, String PinCode, int City, int State, int Country);
        bool updatesales(int masid, int Seqid, String Name, String Code, int Grpid, String Printname, String CounterCode, String Mobile, String Extn, String AlterPhone, String Mail, String Address, int Area, String PinCode, int City, int State, int Country);

        bool Getsales(int mid, TextBox masid, TextBox Name, TextBox Code, TextBox Printname, TextBox CounterCode, TextBox Mobile, TextBox Extn, TextBox AlterPhone, TextBox Mail, TextBox Address, ComboBox  Area, TextBox PinCode, ComboBox City, ComboBox State, ComboBox Country);

        int Loadarea(DataGridView dgv);

        bool Deletearea(int mid);

        void Getarea(DataGridView DGV, String Search, String SearchText, String view);

        String CheckDuplicateCode(String code, int mid, String Storeproc);

        String CheckDuplicate(String name, int mid, String Storeproc);
        bool LoadArea(ComboBox cmb);
    }
    class salesClass : Isalesman
    {

        Connection connget = new Connection();
        public SqlConnection con;
        public SqlCommand cmd;
        ICommonFunctions icomon = new CommonFunctionClass();
        GetRegistryValues getreg = new GetRegistryValues();

        public int insertsales(int Seqid, String Name, String Code, int Grpid, String Printname, String CounterCode, String Mobile, String Extn, String AlterPhone, String Mail, String Address, int Area, String PinCode, int City, int State, int Country)
        {

            int id = 0;
            try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[insertsales]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fseqid", Seqid);
                cmd.Parameters.AddWithValue("@fname", Name);
                cmd.Parameters.AddWithValue("@fcode", Code);
                cmd.Parameters.AddWithValue("@fgrpid", Grpid);
                cmd.Parameters.AddWithValue("@fprintname", Printname);
                cmd.Parameters.AddWithValue("@fcountercode", CounterCode);
                cmd.Parameters.AddWithValue("@fmobile", Mobile);
                cmd.Parameters.AddWithValue("@fextn", Extn);
                cmd.Parameters.AddWithValue("@falterphone", AlterPhone);
                cmd.Parameters.AddWithValue("@fmail", Mail);
                cmd.Parameters.AddWithValue("@fdob", currdt);
                cmd.Parameters.AddWithValue("@fannivarsary", currdt);
                cmd.Parameters.AddWithValue("@faddress", Address);
                cmd.Parameters.AddWithValue("@farea", Area);
                cmd.Parameters.AddWithValue("@fpincode", PinCode);
                cmd.Parameters.AddWithValue("@fcity", City);
                cmd.Parameters.AddWithValue("@fstate", State);
                cmd.Parameters.AddWithValue("@fcountry", Country);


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

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Sales", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Not Saved, Try Again", "Manishee - Sales", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return 0;
            }

        }

        public bool updatesales(int masid, int Seqid, String Name, String Code, int Grpid, String Printname, String CounterCode, String Mobile, String Extn, String AlterPhone, String Mail, String Address, int Area, String PinCode, int City, int State, int Country)
        {

            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[updatesales]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fseqid", Seqid);
                cmd.Parameters.AddWithValue("@fname", Name);
                cmd.Parameters.AddWithValue("@fcode", Code);

                cmd.Parameters.AddWithValue("@fgrpid", Grpid);
                cmd.Parameters.AddWithValue("@fprintname", Printname);
                cmd.Parameters.AddWithValue("@fcountercode", CounterCode);
                cmd.Parameters.AddWithValue("@fmobile", Mobile);
                cmd.Parameters.AddWithValue("@fextn", Extn);
                cmd.Parameters.AddWithValue("@falterphone", AlterPhone);
                cmd.Parameters.AddWithValue("@fmail", Mail);
                cmd.Parameters.AddWithValue("@fdob", currdt);
                cmd.Parameters.AddWithValue("@fannivarsary", currdt);
                cmd.Parameters.AddWithValue("@faddress", Address);
                cmd.Parameters.AddWithValue("@farea", Area);
                cmd.Parameters.AddWithValue("@fpincode", PinCode);
                cmd.Parameters.AddWithValue("@fcity", City);
                cmd.Parameters.AddWithValue("@fstate", State);
                cmd.Parameters.AddWithValue("@fcountry", Country);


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

        public bool Getsales(int mid, TextBox masid, TextBox Name, TextBox Code, TextBox Printname, TextBox CounterCode, TextBox Mobile, TextBox Extn, TextBox AlterPhone, TextBox Mail, TextBox Address, ComboBox  Area, TextBox PinCode, ComboBox City, ComboBox State, ComboBox Country)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getsales]";
                cmd.Parameters.AddWithValue("@fmasid", mid);


                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fcode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fcode"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fprintname", SqlDbType.VarChar, 50);
                cmd.Parameters["@fprintname"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fcountercode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fcountercode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmobile", SqlDbType.VarChar, 50);
                cmd.Parameters["@fmobile"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextn", SqlDbType.VarChar, 50);
                cmd.Parameters["@fextn"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@falterphone", SqlDbType.VarChar, 50);
                cmd.Parameters["@falterphone"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmail", SqlDbType.VarChar, 50);
                cmd.Parameters["@fmail"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddress", SqlDbType.VarChar, 50);
                cmd.Parameters["@faddress"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@farea", SqlDbType.Int);
                cmd.Parameters["@farea"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpincode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fpincode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcity", SqlDbType.Int);
                cmd.Parameters["@fcity"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstate", SqlDbType.Int);
                cmd.Parameters["@fstate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcountry", SqlDbType.Int);
                cmd.Parameters["@fcountry"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();


                String fname = (string)cmd.Parameters["@fname"].Value;
                Name.Text = fname;


                String fcode = (string)cmd.Parameters["@fcode"].Value;
                Code.Text = fcode;


                String fprintname = (string)cmd.Parameters["@fprintname"].Value;
                Printname.Text = fprintname;

                String fcountercode = (string)cmd.Parameters["@fcountercode"].Value;
                CounterCode.Text = fcountercode;

                String fmobile = (string)cmd.Parameters["@fmobile"].Value;
                Mobile.Text = fmobile;

                String fextn = (string)cmd.Parameters["@fextn"].Value;
                Extn.Text = fextn;

                String falterphone = (string)cmd.Parameters["@falterphone"].Value;
                AlterPhone.Text = falterphone;

                String fmail = (string)cmd.Parameters["@fmail"].Value;
                Mail.Text = fmail;

                String faddress = (string)cmd.Parameters["@faddress"].Value;
                Address.Text = faddress;

                int farea = (int)cmd.Parameters["@farea"].Value;
                Area.SelectedValue = farea.ToString();

                String fpincode = (string)cmd.Parameters["@fpincode"].Value;
                PinCode.Text = fpincode;

                int fcity = (int)cmd.Parameters["@fcity"].Value;
                City.SelectedValue = fcity.ToString();


                int fstate = (int)cmd.Parameters["@fstate"].Value;
                State.SelectedValue = fstate.ToString();


                int fcountry = (int)cmd.Parameters["@fcountry"].Value;
                Country.SelectedValue = fcountry.ToString();

                //int fstatus = (int)cmd.Parameters["@fstatus"].Value;

                //if (fstatus == 0)
                //{
                //    status.Checked = false;

                //}
                //else
                //{
                //    status.Checked = true;
                //}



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

        public int Loadarea(DataGridView dgv)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_salesman where id<>0 order by Name", con);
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

        public bool Deletearea(int mid)
        {
            //delete the data in table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from dbo.fl_sales where fmasterid=" + mid + "";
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

        public void Getarea(DataGridView DGV, String Search, String SearchText, String view)
        {
            String query = "";

            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                //  MessageBox.Show("select " + Search + " from flview_financemasterlist WHERE " + Search + " LIKE '%"+ SearchText +" %'  order by " + Search + "");

                query = "select * from " + view + " WHERE " + Search + " LIKE '" + SearchText + "%' and id<>0  order by " + Search + "  asc";

                // query = "select * from " + view + " WHERE " + Search + " LIKE '%" + SearchText + "%'  order by " + Search + " asc";

                //MessageBox.Show(query);

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();



                da.Fill(dt);
                DGV.DataSource = dt;

                // DGV.ClearSelection();

            }

            catch (Exception E)
            {
                con.Close();



            }

        }



        public String CheckDuplicateCode(String code, int mid, String Storeproc)
        {

            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", code);
                cmd.Parameters.AddWithValue("@fmid", mid);

                cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (string)cmd.Parameters["@Status"].Value;



                con.Close();

                return result;
            }
            catch (Exception E)
            {
                con.Close();

                return "Y";

            }
        }
        public String CheckDuplicate(String name, int mid, String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", name);
                cmd.Parameters.AddWithValue("@fmid", mid);

                cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (string)cmd.Parameters["@Status"].Value;



                con.Close();

                return result;

            }

            catch (Exception E)
            {
                con.Close();

                return "Y";

            }
        }

             public bool LoadArea(ComboBox cmb)
        {
                       
                
                try
                {

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                    SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_areamas order by name", con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmb.DataSource = dt;

                    cmb.DisplayMember = "name";
                    cmb.ValueMember = "id";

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
    }


      
    



         
    

    
    

         
    
   


