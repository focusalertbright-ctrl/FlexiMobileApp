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
    interface IPrintSettings
    {
        int InsertPrintSettings(int vindex, String filename, int header, int shipto, int complogo, int name, String hname, int hsn, String dgvcustom, String dgvbody, int dgvbodycnt, String dgvfooter, int dgvfootercnt, String body, String page, String overall, int fflg, int fflg1, String docname, String docformula, int sdef, int footervd, int factive, String ffsname);

        bool UpdatePrintSettings(int masid, int vindex, String filename, int header, int shipto, int complogo, int name, String hname, int hsn, String dgvcustom, String dgvbody, int dgvbodycnt, String dgvfooter, int dgvfootercnt, String body, String page, String overall, int fflg, int fflg1, String docname, String docformula, int sdef, int footervd, int factive, String ffsname);

        String GetOverallPS(int mid);

        int GetmasteridPS(String name, int vindex);

        DataTable GetPrintSettingsValues(String filename, int vindex);

        bool LoadFileName(ComboBox cmb, int vindex);
    }
    class PrintsettingsClass : IPrintSettings
    {
        Connection connget = new Connection();
        public SqlConnection con;
        public int InsertPrintSettings(int vindex, String filename, int header, int shipto, int complogo, int name, String hname, int hsn, String dgvcustom, String dgvbody, int dgvbodycnt, String dgvfooter, int dgvfootercnt, String body, String page, String overall, int fflg, int fflg1, String docname, String docformula, int sdef, int footervd, int factive, String ffsname)
        {
            int id = 0;

            try
            {
                
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertPrintSettings]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fvoucherindex", vindex);
                cmd.Parameters.AddWithValue("@ffilename", filename);
                cmd.Parameters.AddWithValue("@fheader", header);
                cmd.Parameters.AddWithValue("@fshipto", shipto);
                cmd.Parameters.AddWithValue("@fcomplogo", complogo);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fhname", hname);
                cmd.Parameters.AddWithValue("@fhsn", hsn);
                cmd.Parameters.AddWithValue("@fdgvcustom", dgvcustom);
                cmd.Parameters.AddWithValue("@fdgvbody", dgvbody);
                cmd.Parameters.AddWithValue("@fdgvbodycnt", dgvbodycnt);

                cmd.Parameters.AddWithValue("@fdgvfooter", dgvfooter);
                cmd.Parameters.AddWithValue("@fdgvfootercnt", dgvfootercnt);
                cmd.Parameters.AddWithValue("@fbody", body);
                cmd.Parameters.AddWithValue("@fpage", page);
                cmd.Parameters.AddWithValue("@foverall", overall);
                cmd.Parameters.AddWithValue("@fflg", fflg);
                cmd.Parameters.AddWithValue("@fflg1", fflg1);

                cmd.Parameters.AddWithValue("@fdocname", docname);
                cmd.Parameters.AddWithValue("@fdocformula", docformula);
                cmd.Parameters.AddWithValue("@fsdef", sdef);
                cmd.Parameters.AddWithValue("@ffootervd", footervd);

                cmd.Parameters.AddWithValue("@factive", factive);
                cmd.Parameters.AddWithValue("@ffsname", ffsname);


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

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Print Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Print Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                

                return 0;

            }
        }

        public bool UpdatePrintSettings(int masid, int vindex, String filename, int header, int shipto, int complogo, int name, String hname, int hsn, String dgvcustom, String dgvbody, int dgvbodycnt, String dgvfooter, int dgvfootercnt, String body, String page, String overall, int fflg, int fflg1, String docname, String docformula, int sdef, int footervd, int factive, String ffsname)
        {
            
            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdatePrintSettings]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fvoucherindex", vindex);
                cmd.Parameters.AddWithValue("@ffilename", filename);
                cmd.Parameters.AddWithValue("@fheader", header);
                cmd.Parameters.AddWithValue("@fshipto", shipto);
                cmd.Parameters.AddWithValue("@fcomplogo", complogo);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fhname", hname);
                cmd.Parameters.AddWithValue("@fhsn", hsn);
                cmd.Parameters.AddWithValue("@fdgvcustom", dgvcustom);
                cmd.Parameters.AddWithValue("@fdgvbody", dgvbody);
                cmd.Parameters.AddWithValue("@fdgvbodycnt", dgvbodycnt);

                cmd.Parameters.AddWithValue("@fdgvfooter", dgvfooter);
                cmd.Parameters.AddWithValue("@fdgvfootercnt", dgvfootercnt);
                cmd.Parameters.AddWithValue("@fbody", body);
                cmd.Parameters.AddWithValue("@fpage", page);
                cmd.Parameters.AddWithValue("@foverall", overall);
                cmd.Parameters.AddWithValue("@fflg", fflg);
                cmd.Parameters.AddWithValue("@fflg1", fflg1);

                cmd.Parameters.AddWithValue("@fdocname", docname);
                cmd.Parameters.AddWithValue("@fdocformula", docformula);
                cmd.Parameters.AddWithValue("@fsdef", sdef);
                cmd.Parameters.AddWithValue("@ffootervd", footervd);

                cmd.Parameters.AddWithValue("@factive", factive);
                cmd.Parameters.AddWithValue("@ffsname", ffsname);


                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;



                cmd.ExecuteNonQuery();




                int stat = (int)cmd.Parameters["@status"].Value;

                con.Close();

                return true;
            }

            catch (SqlException E)
            {
                MessageBox.Show("" + E);

                con.Close();

                return false;

            }
        }


        public String GetOverallPS(int mid)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select foverall from fl_printsettings where fmasterid=" + mid + "", con);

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


        public int GetmasteridPS(String name, int vindex)
        {

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fmasterid from fl_printsettings where ffilename='" + name + "' and fvoucherindex=" + vindex + "", con);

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


        public DataTable GetPrintSettingsValues(String filename, int vindex)
        {
            DataTable dt = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();


                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,fheader,fshipto,fcomplogo,fname,fhname,fhsn,fdgvcustom,fdgvbody,fdgvbodycnt,fdgvfooter,fdgvfootercnt,fflg1,fdocname,fdocformula,fsdef,ffootervd,factive from fl_printsettings where fvoucherindex=" + vindex + " and ffilename='" + filename + "' and fflg<>0 and fflg<>1", con);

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


        public bool LoadFileName(ComboBox cmb, int vindex)
        {
            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,ffilename from fl_printsettings where fflg=2 and fvoucherindex=" + vindex + " order by ffilename", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "ffilename";
                cmb.ValueMember = "fmasterid";

                //cmb.SelectedIndex = -1;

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
