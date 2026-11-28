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
    interface Irole
    {

        int Insertfl_role(int froleid,string frolename,string Rights,string restricts);

       int Getfl_role(TextBox froleid, TextBox frolename, ListBox Rights);

       bool Updatefl_role(int froleid, string frolename, string Rights, string restricts);
        bool Delete(int mid,TextBox frolname);
        bool Loadrolname(ComboBox cmb,TreeView tree_role);

       bool Loadrole(DataGridView dgv_role);
       int role(string name, string rights, string ristrict);

        string rolergt();


        string roleristrict();
    }

    class fl_role : Irole
    {

        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        TreeView rol;


        public int Insertfl_role(int froleid, string frolename, string Rights, string restricts)
        {

            int id = 0;
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertfl_role]";
                cmd.Parameters.AddWithValue("@froleid", froleid);
                cmd.Parameters.AddWithValue("@frolename", frolename);
                cmd.Parameters.AddWithValue("@Rights", Rights);
                cmd.Parameters.AddWithValue("@restricts", restricts);

                cmd.Parameters.Add("@dataid", SqlDbType.Int);
                cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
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

                    MessageBox.Show("Data Saved", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                return 0;
            }
        }


        public int Getfl_role(TextBox froleid, TextBox frolename, ListBox Rights)
        {
            int index = 0;
            string qry = "";
            string id = froleid.Text;
            string right = "";
            try
            {
                //index = Convert.ToInt32(froleid.Text);
                con = connget.Getcompanyconnection();
                qry = "select * from flview_role where Id='" + id + "'";
                SqlCommand cmd = new SqlCommand(qry, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        string rolname = (string)(reader["Name"]);
                        frolename.Text = rolname;
                        right = (string)(reader["Rights"]);
                    }
                }


                string rechkk = right;
                //MessageBox.Show(rechkk);
                string[] separators = { ";" };
                String[] strlist = rechkk.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                int a = strlist.Count();
                for (int i = 0; i < a; i++)
                {
                    Rights.Items.Add(strlist[i]);



                }

                con.Close();

                return index;
            }
            catch (SqlException E)
            {
                con.Close();


                return 0;
            }
        }


        public bool Updatefl_role(int froleid, string frolename, string Rights, string restricts)
        {
            try
            {
                //update the data in table
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updatefl_role]";
                cmd.Parameters.AddWithValue("@froleid", froleid);
                cmd.Parameters.AddWithValue("@frolename", frolename);
                cmd.Parameters.AddWithValue("@Rights", Rights);
                cmd.Parameters.AddWithValue("@restricts", restricts);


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
        public bool Delete(int mid,TextBox frolname)
        {
            //delete the data in table
            String sqlqry = "";
            string frolnme = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_role where froleid=" + mid + " ";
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
                con.Close();
                return true;
            }
            catch (Exception E)
            {
                
                con.Close();
                return false;

            }
        }


        public bool Loadrolname(ComboBox cmb, TreeView tree_role)
        {
            rol = tree_role;

            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select Id,Name from flview_role order by Name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }
        public bool Loadrole(DataGridView dgv_role)
        {
            try
            {

                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_role where Id<>0 order by Name", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv_role.DataSource = dt;
                int cnt = dgv_role.Rows.Count;
                con.Close();
                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }
        public int role(string name, string rights, string ristrict)
        {
            //load the dgv
            int id = Convert.ToInt32("1");

            string cmdquery = "";
            try
            {
                con = connget.Getcompanyconnection();

                cmdquery = "select * from fl_role where froleid=" + id + "";



                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        //name=(string) (reader["frolename"]);
                        //if(name=="admin")
                        //{

                        rights = (string)(reader["Rights"]);
                        ristrict = (string)(reader["restricts"]);
                        //  }
                        // MessageBox.Show(rights);

                    }
                }
                string[] separators = { ";" };
                String[] strlist = rights.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                int a = strlist.Count();
                for (int i = 0; i < a; i++)
                {
                    MessageBox.Show(strlist[i]);
                }
                MessageBox.Show(ristrict);
                /*(foreach (TreeNode tn in rol.Nodes)
                {
                    foreach (TreeNode child in tn.Nodes)
                    {

                    }

                }*/

                con.Close();
                return 0;
            }
            catch (Exception E)
            {
                con.Close();
                return 0;
            }
        }
        public string rolergt()
        {
            int id = Convert.ToInt32("4");
            string cmdquery = "";
            string btn = "";
            string bn="";
            string smstr = "";
            string rights = "";
            try
            {
                con = connget.Getcompanyconnection();

                //cmdquery = "select * from fl_role where froleid=" + id + " ";
                cmdquery = "select * from fl_role where frolename='Administrative' ";



                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        //name=(string) (reader["frolename"]);
                        //if(name=="admin")
                        //{

                        rights = (string)(reader["Rights"]);

                        //  }
                        // MessageBox.Show(rights);
                        string[] separators = { ";" };
                        String[] strlist = rights.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        int a = strlist.Count();
                        for (int i = 0; i < a; i++)
                        {
                            // MessageBox.Show(strlist[i]);
                            //var parts = strlist[i].Split(',');
                            //btn = string.Join(",", parts.Skip(1));

                            smstr += strlist[i] + ";";

                            //MessageBox.Show(btn);



                        }
                       /* string[] sep = { ";" };
                        String[] str = rights.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        int cn = str.Count();
                        for (int i = 0; i < cn; i++)
                        {
                            var parts = str[i].Split(',');
                          //  MessageBox.Show(str[i].Substring(0, rights.IndexOf(",")));
                            btn = str[i].Substring(0, rights.IndexOf(",")); 
                            bn = btn;
                            /*string[] sp = { "," };
                            String[] st = str[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);
                            int cnt = st.Count();
                            
                            if ( !btn.Contains(bn))
                                {
                                    smstr += bn + ",";
                                }

                            
                        }*/

                        
                    }
                }
                con.Close();
                return smstr;
            }
            catch (Exception E)
            {
                con.Close();
                return "";
            }
        }

        public string roleristrict()
        {
            int id = Convert.ToInt32("4");
            string cmdquery = "";
            string btn = "";
            string bn = "";
            string smstr = "";
            string ristrict = "";
            try
            {
                con = connget.Getcompanyconnection();

                cmdquery = "select * from fl_role where froleid=" + id + " ";



                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        //name=(string) (reader["frolename"]);
                        //if(name=="admin")
                        //{

                        ristrict = (string)(reader["restricts"]);

                        //  }
                        // MessageBox.Show(rights);
                        string[] separators = { ";" };
                        String[] strlist = ristrict.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        int a = strlist.Count();
                        for (int i = 0; i < a; i++)
                        {
                            // MessageBox.Show(strlist[i]);
                            //var parts = strlist[i].Split(',');
                            //btn = string.Join(",", parts.Skip(1));

                            smstr += strlist[i] + ";";

                            //MessageBox.Show(btn);



                        }
                        /* string[] sep = { ";" };
                         String[] str = rights.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                         int cn = str.Count();
                         for (int i = 0; i < cn; i++)
                         {
                             var parts = str[i].Split(',');
                           //  MessageBox.Show(str[i].Substring(0, rights.IndexOf(",")));
                             btn = str[i].Substring(0, rights.IndexOf(",")); 
                             bn = btn;
                             /*string[] sp = { "," };
                             String[] st = str[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);
                             int cnt = st.Count();
                            
                             if ( !btn.Contains(bn))
                                 {
                                     smstr += bn + ",";
                                 }

                            
                         }*/


                    }
                }
                con.Close();
                return smstr;
            }
            catch (Exception E)
            {
                con.Close();
                return "";
            }
        }
    }
}
