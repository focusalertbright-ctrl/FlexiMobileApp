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
    interface Imprintsetting
    {
        string file();
        string filecontent();
        int InsertPrintSettings(int fmasterid, int fvoucherindex, string ffilename, int fheader, int fshipto, int fcomplogo, int fname, string fhname, int fhsn, string fdgvcustom, string fdgvbody, int fdgvbodycnt, string fdgvfooter, int fdgvfootercnt, string fbody, string fpage, string foverall, int fflg, int fflg1, string fdocname, string fdocformula, int fsdef, int ffootervd, int factive, string ffsname);


        bool UpdatePrintSettings(int fmasterid, int fvoucherindex, string ffilename, int fheader, int fshipto, int fcomplogo, int fname, string fhname, int fhsn, string fdgvcustom, string fdgvbody, int fdgvbodycnt, string fdgvfooter, int fdgvfootercnt, string fbody, string fpage, string foverall, int fflg, int fflg1, string fdocname, string fdocformula, int fsdef, int ffootervd, int factive, string ffsname);

        int loadprintsetting(DataGridView dgv);

        bool getfile(int masid, TextBox txt_mid, TextBox txt_name, CheckBox chk_active, CheckBox chk_setactive, string overall, Label lbl_mulf, ComboBox cmb_vouchertype,TextBox txt_flg);



        void GetfileList(DataGridView DGV, String Search, String SearchText, String view);
        string xmlstring();

        String CheckDuplicate(String name, int vindex, int mid, String Storeproc);

        bool update(int masid, int sdef, int active);
    
    }

    class fl_mprintsetting : Imprintsetting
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
                                MessageBox.Show("File must be XML file", "Manishee - Printsettings", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                MessageBox.Show("Upload failed", "Manishee - PrintSettings", MessageBoxButtons.OK, MessageBoxIcon.Error);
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


        public int InsertPrintSettings(int fmasterid, int fvoucherindex, string ffilename, int fheader,int fshipto,int fcomplogo,int fname,string fhname,int fhsn,string fdgvcustom,string fdgvbody,int fdgvbodycnt,string fdgvfooter,int fdgvfootercnt,string fbody,string fpage,string foverall,int fflg,int fflg1,string fdocname,string fdocformula,int fsdef,int ffootervd,int factive,string ffsname)
        {
            int id = 0;
            BinaryFormatter bf = new BinaryFormatter();
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[InsertPrintSettings]";




                cmd.Parameters.AddWithValue("@fmasid", fmasterid);
                cmd.Parameters.AddWithValue("@fvoucherindex", fvoucherindex);
                cmd.Parameters.AddWithValue("@ffilename", ffilename);
                cmd.Parameters.AddWithValue("@fheader", fheader);
                cmd.Parameters.AddWithValue("@fshipto", fshipto);
                cmd.Parameters.AddWithValue("@fcomplogo", fcomplogo);
                //byte[] bytes = Encoding.ASCII.GetBytes(femailf);
                // cmd.Parameters.AddWithValue("@femailf", SqlDbType.VarBinary).Value = femailf;

                //cmd.Parameters.Add("@FileContents",SqlDbType.VarBinary, femailf.Length).Value = femailf;

                cmd.Parameters.AddWithValue("@fname", fname);


                cmd.Parameters.AddWithValue("@fhname", fhname);
                cmd.Parameters.AddWithValue("@fhsn", fhsn);
                cmd.Parameters.AddWithValue("@fdgvcustom", fdgvcustom);
                cmd.Parameters.AddWithValue("@fdgvbody", fdgvbody);
                cmd.Parameters.AddWithValue("@fdgvbodycnt", fdgvbodycnt);
                cmd.Parameters.AddWithValue("@fdgvfooter", fdgvfooter);

                cmd.Parameters.AddWithValue("@fdgvfootercnt", fdgvfootercnt);
                cmd.Parameters.AddWithValue("@fbody", fbody);
                cmd.Parameters.AddWithValue("@fpage",fpage);
                cmd.Parameters.AddWithValue("@foverall", foverall);
                cmd.Parameters.AddWithValue("@fflg",fflg);
                cmd.Parameters.AddWithValue("@fflg1", fflg1);
                cmd.Parameters.AddWithValue("@fdocname", fdocname);
                cmd.Parameters.AddWithValue("@fdocformula", fdocformula);
                cmd.Parameters.AddWithValue("@fsdef", fsdef);
                cmd.Parameters.AddWithValue("@ffootervd", ffootervd);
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

                    MessageBox.Show("save sucessfully, Resave Again", "Manishee - printsetting", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - printsetting", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                return 0;
            }
        }





        public bool UpdatePrintSettings(int fmasterid, int fvoucherindex, string ffilename, int fheader, int fshipto, int fcomplogo, int fname, string fhname, int fhsn, string fdgvcustom, string fdgvbody, int fdgvbodycnt, string fdgvfooter, int fdgvfootercnt, string fbody, string fpage, string foverall, int fflg, int fflg1, string fdocname, string fdocformula, int fsdef, int ffootervd, int factive, string ffsname)
        {
            try
            {
                
                //update the data in table
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdatePrintSettings]";
                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                cmd.Parameters.AddWithValue("@fvoucherindex", fvoucherindex);
                cmd.Parameters.AddWithValue("@ffilename", ffilename);
                cmd.Parameters.AddWithValue("@fheader", fheader);
                cmd.Parameters.AddWithValue("@fshipto", fshipto);
                cmd.Parameters.AddWithValue("@fcomplogo", fcomplogo);
                //byte[] bytes = Encoding.ASCII.GetBytes(femailf);
                // cmd.Parameters.AddWithValue("@femailf", SqlDbType.VarBinary).Value = femailf;

                //cmd.Parameters.Add("@FileContents",SqlDbType.VarBinary, femailf.Length).Value = femailf;

                cmd.Parameters.AddWithValue("@fname", fname);


                cmd.Parameters.AddWithValue("@fhname", fhname);
                cmd.Parameters.AddWithValue("@fhsn", fhsn);
                cmd.Parameters.AddWithValue("@fdgvcustom", fdgvcustom);
                cmd.Parameters.AddWithValue("@fdgvbody", fdgvbody);
                cmd.Parameters.AddWithValue("@fdgvbodycnt", fdgvbodycnt);
                cmd.Parameters.AddWithValue("@fdgvfooter", fdgvfooter);

                cmd.Parameters.AddWithValue("@fdgvfootercnt", fdgvfootercnt);
                cmd.Parameters.AddWithValue("@fbody", fbody);
                cmd.Parameters.AddWithValue("@fpage", fpage);
                cmd.Parameters.AddWithValue("@foverall", foverall);
                cmd.Parameters.AddWithValue("@fflg", fflg);
                cmd.Parameters.AddWithValue("@fflg1", fflg1);
                cmd.Parameters.AddWithValue("@fdocname", fdocname);
                cmd.Parameters.AddWithValue("@fdocformula", fdocformula);
                cmd.Parameters.AddWithValue("@fsdef", fsdef);
                cmd.Parameters.AddWithValue("@ffootervd", ffootervd);
                cmd.Parameters.AddWithValue("@factive", factive);
                cmd.Parameters.AddWithValue("@ffsname", ffsname);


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
        public int loadprintsetting(DataGridView dgv)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,(select fvouchername from fl_vouchertypes where fl_vouchertypes.fvouchertype=fl_printsettings.fvoucherindex) as 'Voucher Type',ffilename as 'File Name' from fl_printsettings where fmasterid<>0  order by fl_printsettings.fvoucherindex", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
               


                dgv.DataSource = dt;
                int cnt = dgv.Rows.Count;
             
                 // DataGridViewTextBoxColumn newColumn5 = new DataGridViewTextBoxColumn();
    //newColumn5.DataPropertyName = "Voucher Type";
    //dgv.Columns.Add(newColumn5);
               /* for (int i = 0; i < cnt;i++ )
                {
                    int vind =Convert.ToInt32(dgv.Rows[i].Cells[1].ToString());

                }*/
                    con.Close();
                return cnt;
            }
            catch (Exception E)
            {
                con.Close();
                return 0;
            }
        }


        public bool getfile(int masid, TextBox txt_mid, TextBox txt_name, CheckBox chk_active, CheckBox chk_setactive, string overall, Label lbl_mulf, ComboBox cmb_vouchertype,TextBox txt_flg)
        {
            try
            {
                con = connget.Getcompanyconnection();

                string cmdquery = "";
                cmdquery = "select fmasterid,fvoucherindex,ffilename,foverall,fsdef,factive,ffsname,fflg from fl_printsettings where fmasterid='" + masid + "'";



                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        int   mid = (int)(reader["fmasterid"]);
                        txt_mid.Text = Convert.ToString(mid);
                        int voucher = (int)(reader["fvoucherindex"]);
                        string vchr = voucher.ToString();
                      // string name= report.name(vchr); 
                        cmb_vouchertype.SelectedValue = voucher;
                        txt_name.Text = (string)(reader["ffilename"]);

                        overall = (string)(reader["foverall"]);
                        xmlf = overall;
                        int act = (int)(reader["factive"]);
                        if(act==1)
                        {
                            chk_active.Checked = true;
                        }
                        else if(act==0)
                        {
                            chk_active.Checked = false;
                        }
                        int sdef = (int)(reader["fsdef"]);
                        if (sdef == 1)
                        {
                            chk_setactive.Checked = true;
                        }
                        else if (sdef == 0)
                        {
                            chk_setactive.Checked = false;
                        }
                        lbl_mulf.Text = (string)(reader["ffsname"]);

                        int flg = (int)(reader["fflg"]);

                        txt_flg.Text = flg.ToString();

                      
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

                
                query = "select fmasterid,(select fvouchername from fl_vouchertypes where fl_vouchertypes.fvouchertype=fl_printsettings.fvoucherindex) as 'Voucher Type',ffilename as 'File Name' from " + view + " WHERE " + Search + " LIKE '" + SearchText + "%' and fmasterid<>0  order by " + Search + "  asc";

               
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

        public String CheckDuplicate(String name,int vindex, int mid, String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", name);
                cmd.Parameters.AddWithValue("@vindex", vindex);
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


        public bool update(int masid, int sdef, int active)
        {
            String sqlqry = "";

         

            try
            {
                con = connget.Getcompanyconnection();

                sqlqry = "Update fl_printsettings set fsdef="+sdef+",factive="+active+" where fmasterid="+masid+"";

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

    }
}
