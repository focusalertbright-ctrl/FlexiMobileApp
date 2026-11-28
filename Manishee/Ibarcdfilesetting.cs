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
using System.IO;
using System.Net.Mime;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.IO.Compression;
using System.Threading;
using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.Xml.Linq;

namespace Manishee
{
    interface Ibarcdfilesetting
    {

        string file();
        string filecontent();
        int Insertbarcodefile(int fmasterid, int fvoucherindex, string ffilename, string foverall, string fcol1, string fcol2, string fcol3, string fcol4);


        bool Updatebarcodefile(int fmasterid, int fvoucherindex, string ffilename, string foverall, string fcol1, string fcol2, string fcol3, string fcol4);

        int loadbarcode(DataGridView dgv);

        bool getfile(int masid, TextBox txt_mid, TextBox txt_name, string overall, Label lbl_mulf, ComboBox cmb_vouchertype);



        void GetfileList(DataGridView DGV, String Search, String SearchText, String view);
        string xmlstring();

        int Insertfl_mainbarcfile(int fmasterid, string name, string file);

        string getfl_mainbarcfile();


        String CheckDuplicate(String name, int mid, String Storeproc);
    }

    class fl_Xmlfile : Ibarcdfilesetting
    {

        Ireportsetting report = new fl_reportsetting();
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();

        string fileNameWithoutExtt = "";
        string filestring = "";
        string xmlf = "";
        public string file()
        {
            Stream stream = null;
            //string attach = " ";
            //filelist.Clear();

            try
            {



                OpenFileDialog dig = new OpenFileDialog();

                ListBox x = new ListBox();
                byte[] b;
                // dig.Multiselect = true;
                string attachh = " ";
                //att = null;
                string[] filepath;
                string s = "";
                byte[] fileContent;
                byte[] att;
                int counts = 0;

                DialogResult dlgRes = dig.ShowDialog();
                dig.Filter = "Image Files(*.png,*.xls,*.txt)|*.png,*.xls,*.txt";
                if (dlgRes == DialogResult.OK)
                {
                    //Image pic_photo;
                    //pic_photo.Image = new Bitmap(dig.FileName);

                    filepath = dig.FileNames;

                    if (counts != 0)
                    {
                        filestring = "";
                        string fileNameWithoutExtt = "";
                    }
                    counts = filepath.Count();



                    for (int i = 0; i < counts; i++)
                    {

                        //return fileData;
                        if (i == 0)
                        {



                            s = filepath[i].ToString();

                            string stringAfterChar = s.Substring(s.IndexOf(".") + 1);
                            //string fileNameWithoutExt = Path.GetFileName(s);
                            if (stringAfterChar.ToUpper() == "XML")
                            {
                                System.IO.FileStream fs = new System.IO.FileStream(s, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                                System.IO.BinaryReader binaryReader = new System.IO.BinaryReader(fs);
                                long byteLength = new System.IO.FileInfo(s).Length;
                                fileContent = binaryReader.ReadBytes((Int32)byteLength);
                                att = fileContent;

                                //filestring = System.IO.File.ReadAllText(s);




                                //allbytes.Items.Add(att);
                                /*  filelist.Add(att);
                                  // byte[] bt = new byte[20];
                                  // bb.Add(bt);
                                  fs.Close();
                                  fs.Dispose();
                                  binaryReader.Close();

                                  //return fileContent;

                                  //////fs.Close();*/

                                filestring = Encoding.UTF8.GetString(att);
                                //MessageBox.Show(filestring);

                                // string xx = Path.GetFileName(filestring);
                                //File.WriteAllBytes(s, fileContent);
                                //File.WriteAllBytes(s, bytes);
                                //string ss = Path.GetFullPath(s.ToString());

                                // att = filestring + "&&&&&&&&&&&&&&&&";
                                // att += BitConverter.ToString(fileContent) + " ";

                                ////byte[] xx = fileContent;
                                //b = fileContent;
                                // 

                                //string xx = Path.GetFileName(file);
                                fileNameWithoutExtt = Path.GetFileName(s);


                                //attach = fileNameWithoutExtt + ";";

                            }
                            else
                            {
                                MessageBox.Show("File must be XML file", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                return "";
                            }


                        }

                        /* else
                         {
                             s = filepath[i].ToString();

                             System.IO.FileStream fs = new System.IO.FileStream(s, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                             System.IO.BinaryReader binaryReader = new System.IO.BinaryReader(fs);
                             long byteLength = new System.IO.FileInfo(s).Length;
                             byte[] file = binaryReader.ReadBytes((Int32)byteLength);





                             att = file;




                             filelist.Add(att);



                             //byte[] bt = new byte[20];
                             // bb.Add(bt);
                             //allbytes.Items.Add(att);
                             // int c= allbytes.Items.Count;
                             //int c=lst_sve.Items.Count;
                             fs.Close();
                             fs.Dispose();
                             binaryReader.Close();

                             string filestringg = Encoding.UTF8.GetString(file);
                             //string bitString = BitConverter.ToString(filestringg);
                             // att += BitConverter.ToString(file) + " ";
                             // att += filestringg + "&&&&&&&&&&&&&&&&";

                             fileNameWithoutExtt = Path.GetFileName(s);

                             attach += fileNameWithoutExtt + ";";
                             //attach += fileNameWithoutExtt;


                         }
                         // attach=attachh;
                         //string addfile = filestring;

                         //

                     }

                 }
                 //string adff = attach;*/
                    }
                }
                return fileNameWithoutExtt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Upload failed", "Manishee - Barcode Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
            //addfiles += att;
        }


        public string filecontent()
        {
            try
            {
                string filecontent = filestring;
                //MessageBox.Show(filecontent);
                return filecontent;
            }
            catch
            {
                return "";
            }
        }


        public int Insertbarcodefile(int fmasterid, int fvoucherindex, string ffilename, string foverall, string fcol1, string fcol2, string fcol3, string fcol4)
        {
            int id = 0;
            BinaryFormatter bf = new BinaryFormatter();
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertfl_barcodefile]";




                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                cmd.Parameters.AddWithValue("@fvoucherindex", fvoucherindex);
                cmd.Parameters.AddWithValue("@ffilename", ffilename);
              
                cmd.Parameters.AddWithValue("@foverall", foverall);
                cmd.Parameters.AddWithValue("@fcol1", fcol1);
                cmd.Parameters.AddWithValue("@fcol2", fcol2);
                cmd.Parameters.AddWithValue("@fcol3", fcol3);
                cmd.Parameters.AddWithValue("@fcol4", fcol4);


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

                    MessageBox.Show("save sucessfully, Resave Again", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                return 0;
            }
        }





        public bool Updatebarcodefile(int fmasterid, int fvoucherindex, string ffilename, string foverall, string fcol1, string fcol2, string fcol3, string fcol4)
        {
            try
            {

                //update the data in table
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updatefl_barcodefile]";
                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                cmd.Parameters.AddWithValue("@fvoucherindex", fvoucherindex);
                cmd.Parameters.AddWithValue("@ffilename", ffilename);

                cmd.Parameters.AddWithValue("@foverall", foverall);
                cmd.Parameters.AddWithValue("@fcol1", fcol1);
                cmd.Parameters.AddWithValue("@fcol2", fcol2);
                cmd.Parameters.AddWithValue("@fcol3", fcol3);
                cmd.Parameters.AddWithValue("@fcol4", fcol4);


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
        public int loadbarcode(DataGridView dgv)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,fvoucherindex,ffilename as 'Flie Name' from fl_barcodefile where fmasterid<>0", con);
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


        public bool getfile(int masid, TextBox txt_mid, TextBox txt_name,  string overall, Label lbl_mulf, ComboBox cmb_vouchertype)
        {
            try
            {
                con = connget.Getcompanyconnection();

                string cmdquery = "";
                cmdquery = "select fmasterid,fvoucherindex,ffilename ,foverall,fcol4 from fl_barcodefile where fmasterid='" + masid + "'";



                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        int mid = (int)(reader["fmasterid"]);
                        txt_mid.Text = Convert.ToString(mid);
                        int voucher = (int)(reader["fvoucherindex"]);
                        string vchr = voucher.ToString();
                        // string name= report.name(vchr); 
                        cmb_vouchertype.SelectedValue = voucher;
                        txt_name.Text = (string)(reader["ffilename"]);

                        overall = (string)(reader["foverall"]);
                        xmlf = overall;

                        lbl_mulf.Text = (string)(reader["fcol4"]);




                        // String s = Encoding.ASCII.GetString(bytes);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }


        public string xmlstring()
        {
            try
            {
                string stringformt = xmlf;
                return stringformt;
            }
            catch
            {
                return "";
            }
        }
        public void GetfileList(DataGridView DGV, String Search, String SearchText, String view)
        {
            String query = "";

            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                //  MessageBox.Show("select " + Search + " from flview_financemasterlist WHERE " + Search + " LIKE '%"+ SearchText +" %'  order by " + Search + "");

                query = "select fmasterid,ffilename ,fvoucherindex from " + view + " WHERE " + Search + " LIKE '" + SearchText + "%' and fmasterid<>0  order by " + Search + "  asc";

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




        public int Insertfl_mainbarcfile(int fmasterid,string name,string file)
        {
            int id = 0;
            BinaryFormatter bf = new BinaryFormatter();
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertfl_mainbarcfile]";




                cmd.Parameters.AddWithValue("@id", fmasterid);
                cmd.Parameters.AddWithValue("@fbarcodemaintb", name);
                cmd.Parameters.AddWithValue("@ffile", file);

              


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

                    MessageBox.Show("save sucessfully, Resave Again", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Barcode Setting", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                return 0;
            }
        }


        public string  getfl_mainbarcfile()
        {
            string qry="";
             string file="";
           
            try{
                
                    con = connget.Getcompanyconnection();
                    qry = "select foverall from fl_barcodefile where ffilename='Rootfile'";
                SqlCommand cmd = new SqlCommand(qry, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        file = (string)(reader["foverall"]);
                        file = file.Substring(1);
                    
                    }
                   
                }
                return file;
            }
                catch{

                    return "";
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
       
        
    }
}
