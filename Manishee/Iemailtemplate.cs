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

namespace Manishee
{
    interface Iemailtemplate
    {
        int Insertfl_emailtemplate(int fmasterid, string fname, string fvindex, string fsubject, string fbody, string femail, byte[] femailf, int fprintformat, string ftoemail, string a);

        // bool email_template( string fsubject, string fbody, string femail, string ftoemail);
        //  bool Updatefl_emailtemplate(int fmasterid, string fname, int fvindex, string fsubject, string fbody, string femail, byte[] femailf, int fprintformat, string ftoemail, int a);


        bool email_template(string mailid,string fsubject, string fbody, string fname, string ftoemail, string lbl_mulf, string vouchertype);

        bool Getfl_emailtemplate(int masterid, TextBox fname, ComboBox fvindex, TextBox fsubject, TextBox fbody, Label femail, Label femailf, ComboBox fprintformat, TextBox ftoemail, RadioButton faction, RadioButton faction2, RadioButton faction3, RadioButton faction4, RadioButton faction5, DataGridView dgv_emailtemplate);

        bool Updatefl_emailtemplate(int fmasterid, string fname, string fvindex, string fsubject, string fbody, string femail, byte[] femailf, int fprintformat, string ftoemail, string a);

        string email_attach();

        List<byte[]> email_attachfull();
        List<byte[]> email_attachfull(Button x);
        int LoadEmailTemplate(DataGridView dgv);

        bool LoadVoucherType(ComboBox cmb);


        string email_addf();
        string email_addf(Button x);

        String CheckDuplicate(String name, int mid, String Storeproc);

        bool Delete(int mid);

        bool ValidateEmail(String emailinput, TextBox emaill);

        bool Email(ComboBox cmb);
       bool Emailcombox(string name);



        int Insertfl_emailhistory(int fmasterid, int ftemplate,DateTime dte, string fvouchertype,int isfailure);


        byte[] emailfle(int mailid);

        

    }
    class fl_emailtemplate : Iemailtemplate
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        string filestring = " ";
        string[] filepath;
        byte[] att;
        
        string fileNameWithoutExtt = " ";
        string s = " ";
        byte[] fileContent;
        Attachment attachment;
        string filestringg = " ";
        string addfile = " ";
        string addfiles = " ";
        string attach = " ";
        string af="";
        string attfile = " ";
        byte[] attfull;
        byte[] fileContentt ;
        Image returnImage = null;
        int succ=1;
        DateTime dte;
        string dtm = " ";
        string femail="";
        string str = "";
        List<byte[]> filelist = new List<byte[]>();
        byte[] femailf;
        byte[] f;
        string uname = "";
        string upass = "";

      
        //ListBox allbytes;
        ListBox allbytes = new ListBox();
        //List<MemoryStream> bt = new List<MemoryStream>();
        //byte[] bytes;
        // public bool email_template( string fsubject, string fbody,string y,  string ftoemail)

        public bool email_template(string mailid,string fsubject, string fbody, string fname, string ftoemail, string lbl_mulf,string vouchertype)
         {


             if (fname == "")
             {
                 MessageBox.Show("Enter Name", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);

                 return  true;
             }
             if (vouchertype == "")
             {
                 MessageBox.Show("Select vouchertype", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);

                 return true;
             }
             if (fsubject == "")
             {
                 MessageBox.Show("Enter Subject", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);

                 return true;
             }
             if (ftoemail == "")
             {
                 MessageBox.Show("Enter MailId", "Manishee - EmailTemplate", MessageBoxButtons.OK, MessageBoxIcon.Information);

                 return true;
             }
            
            
            byte[][] arrays = null;
            ListBox lst = new ListBox();
            List<byte[]> flist = new List<byte[]>();
            byte[] num = null;
            IEnumerable<byte> result = Enumerable.Empty<byte>();

            byte[] newline = Encoding.ASCII.GetBytes(Environment.NewLine);
            try
            {
                string em = " ";

                uname = "";

                upass = "";
                string qury = " ";
                con = connget.Getcompanyconnection();
                qury = "SELECT  fusername, fpassword FROM fl_emailsettings WHERE fmasterid = (SELECT MAX(fmasterid) FROM fl_emailsettings)";



                SqlCommand cmdup = new SqlCommand(qury, con);


                using (SqlDataReader reader = cmdup.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        uname = (string)(reader["fusername"]);

                        upass = (string)(reader["fpassword"]);
                    }
                }



                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(uname);



                //  mail.To.Add(new MailAddress(ftoemail));
                int emc = ftoemail.Count();

                if (emc == 0)
                {

                    mail.To.Add(new MailAddress(ftoemail));
                }
                else
                {


                    //mail.To.Add(new MailAddress(ftoemail));
                    foreach (string m in ftoemail.Split(','))
                    {

                        //em += m;
                        mail.To.Add(new MailAddress(m));
                    }
                }

                mail.Subject = fsubject;
                mail.Body = fbody;
                mail.IsBodyHtml = false;
                mail.Attachments.Clear();
                string cmdquery = " ";
                con = connget.Getcompanyconnection();
                byte[] fil;
                byte[] buff = null;


                String sss = Encoding.ASCII.GetString(newline);
                cmdquery = "select femailf,femail from fl_emailtemplate where fmasterid='" + mailid + "'";



                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        string femail = (string)(reader["femail"]);

                        byte[] bytes = (byte[])reader["femailf"];
                        // String s = Encoding.ASCII.GetString(bytes);
                        string filestring = Encoding.Default.GetString(bytes);
                        int c = bytes.Count();
                        string[] separators = { ";" };
                        // String[] strlist = femail.Split(';');
                        String[] strlist = femail.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        int a = strlist.Count();

                        string[] separatorss = { ")(!@#$%^&*((*&^%$#@!" };
                        String[] strlistt = filestring.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                        //string[] filesp = s.Split(new string[] { "??????????!!!!!!!!!" }, StringSplitOptions.None);
                        int fs = strlistt.Count();
                        int x = 0;


                        foreach (string sfile in filestring.Split(new string[] { ")(!@#$%^&*((*&^%$#@!" }, StringSplitOptions.None))
                        {



                            //byte[] ss = System.Text.Encoding.ASCII.GetBytes(m);
                            byte[] filebytes = Encoding.Default.GetBytes(sfile);
                            //byte[] ss = Encoding.ASCII.GetBytes(m);// code








                            // byte[] ss = m.Split('-').Select(y => byte.Parse(y, NumberStyles.HexNumber)).ToArray();

                            //byte[] byteArray = readerr.ToArray();
                            //byte[] ss = ByteConverter(m);

                            //File.ReadAllText(bytes);


                            if (x < a)
                            {

                                string filename = strlist[x].ToString();




                                MemoryStream ms = new MemoryStream(filebytes);

                                Attachment attachmentt = new Attachment(ms, filename);

                                mail.Attachments.Add(attachmentt);

                            }

                            x++;
                        }

                       
                        
                        /*for (int j = 0; j < a; j++)
                        {



                        
                            MemoryStream ms = new MemoryStream(bytes);
                            //FileStream outStream = File.OpenWrite("ll");
                            //ms.WriteTo(outStream);
                           
                           
                           // Object obj = (Object)binForm.Deserialize(ms);
                           // ms.Write(bytes, 0, bytes.Length);

                           // byte[] bt = bytes;
                           // MemoryStream mss = new MemoryStream(bt);

                            Attachment attachmentt = new Attachment(mss, strlist[j]);
                            mail.Attachments.Add(attachmentt);
                            
                        }*/
                    }

                    con.Close();
                    //MemoryStream pdf = new MemoryStream(bytes);
                    //Attachment data = new Attachment(pdf, str);
                    //mail.Attachments.Add(data);

                    /*foreach (string m in femail.Split(';'))
                    {

                        //byte[] bytes = System.IO.File.ReadAllBytes(m);
                        ////byte[] by = Encoding.ASCII.GetBytes(m);

                        MemoryStream ms = new MemoryStream(bytes);
                        mail.Attachments.Add(new Attachment(ms,m));
                        //string x = Path.GetFileNameWithoutExtension(femail);

                       
                        

                        //Attachment att = new Attachment(m);
                        //mail.Attachments.Add(att);
                       //attachment = new System.Net.Mail.Attachment(m);
                       //string xx = Path.GetFileName(m);
                       ////attachment.Name = m;
                       //mail.Attachments.Add(new Attachment(xx));
                       //mail.Attachments.Add(attachment);
                        
                   }*/




                    SmtpClient clientDetails = new SmtpClient();
                  
                    clientDetails.Port = Convert.ToInt32("587");//465
                    clientDetails.Host = "smtp.gmail.com";



                    clientDetails.DeliveryMethod = SmtpDeliveryMethod.Network;

                    clientDetails.UseDefaultCredentials = false;
                   // clientDetails.Credentials = new NetworkCredential("1992gbvijayalakshmi@gmail.com", "pntisvznojctqejo");
                    clientDetails.Credentials = new NetworkCredential(uname, upass);
                    //ywaw mecv grqd ecbx   vijinavika01@gmail.com
                    //znfn dfiy xmew fjzk    1992gbvijayalakshmi@gmail.com
                    clientDetails.EnableSsl = true;
                    //"1992gbvijayalakshmi@gmail.com"
                    //vijinavika01@gmail.com



                    mail.BodyEncoding = Encoding.UTF8;
                    mail.Priority = MailPriority.Normal;


                    clientDetails.Send(mail);


                 
                    
                   


                    MessageBox.Show("Test Message Sent Successfully", "Manishee - Email Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;

                }
            }
            catch (SmtpException ex)
            {
                MessageBox.Show("Sending Failed", "Manishee - Email Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        public string email_attach()
        {
            Stream stream = null;
            //string attach = " ";
            filelist.Clear();
            try
            {
                

                OpenFileDialog dig = new OpenFileDialog();

                ListBox x = new ListBox();
                byte[] b;
                dig.Multiselect = true;
                string attachh = " ";
                att = null;
                DialogResult dlgRes = dig.ShowDialog();
                dig.Filter = "Image Files(*.png,*.xls,*.txt)|*.png,*.xls,*.txt";
                if (dlgRes == DialogResult.OK)
                {
                    //Image pic_photo;
                    //pic_photo.Image = new Bitmap(dig.FileName);
                  
                    filepath = dig.FileNames;
                   
                    
               
                    int counts = filepath.Count();



                    for (int i = 0; i < counts; i++)
                       
                    {
                        
                        //return fileData;
                        if (i == 0)
                        {


                           
                            s = filepath[i].ToString();

                          
                            //string fileNameWithoutExt = Path.GetFileName(s);
                          
                            System.IO.FileStream fs = new System.IO.FileStream(s, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                            System.IO.BinaryReader binaryReader = new System.IO.BinaryReader(fs);
                            long byteLength = new System.IO.FileInfo(s).Length;
                            fileContent = binaryReader.ReadBytes((Int32)byteLength);
                            att = fileContent;

                           



                        
                            //allbytes.Items.Add(att);
                            filelist.Add(att);
                           // byte[] bt = new byte[20];
                           // bb.Add(bt);
                            fs.Close();
                            fs.Dispose();
                            binaryReader.Close();
                            
                            //return fileContent;

                            //////fs.Close();
                            
                            filestring = Encoding.UTF8.GetString(fileContent);
                            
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


                            attach = fileNameWithoutExtt + ";";


                           

                        }

                        else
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
                //string adff = attach;

                return attach;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Upload failed", "Manishee - Email Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return attach;
            }
            //addfiles += att;
        }
        /*  public byte[] GetData(string att)
          {

              //this method just returns some binary data.
              //it could come from anywhere, such as Sql Server
              string ss = "this is some text";
               bytes = Encoding.ASCII.GetBytes(s);
               return bytes;
          }*/
        public string email_addf()
        {
            
            af += attach;
            //string aff=af+attach;

            return af;
            
        }
        public string email_addf(Button x)
        {
            if (x.Enabled == true)
            {
                af = "";
                //string aff=af+attach;
            }
            return af;

        }

        public List<byte[]>  email_attachfull()
        {

           // lst_sve = allbytes;
                //attfull = att;
              //  attfull = bb;

            return filelist;
        }
        public List<byte[]> email_attachfull(Button x)
        {


           // attfull = att;



            return filelist;
        }

        class MyFile
        {
            public byte[] Data;
            public string FileName;
        }

        

       

        public int Insertfl_emailtemplate(int fmasterid, string fname, string fvindex, string fsubject, string fbody, string femail, byte[] femailf, int fprintformat, string ftoemail, string a)
        {
            int id = 0;
            BinaryFormatter bf = new BinaryFormatter();
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertfl_emailtemplate]";




                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                cmd.Parameters.AddWithValue("@fname", fname);
                cmd.Parameters.AddWithValue("@fvindex", fvindex);
                cmd.Parameters.AddWithValue("@fsubject", fsubject);
                cmd.Parameters.AddWithValue("@fbody", fbody);
                cmd.Parameters.AddWithValue("@femail", femail);
                //byte[] bytes = Encoding.ASCII.GetBytes(femailf);
               // cmd.Parameters.AddWithValue("@femailf", SqlDbType.VarBinary).Value = femailf;

                //cmd.Parameters.Add("@FileContents",SqlDbType.VarBinary, femailf.Length).Value = femailf;
                
                cmd.Parameters.AddWithValue("@femailf", femailf);

               
                cmd.Parameters.AddWithValue("@fprintformat", fprintformat);
                cmd.Parameters.AddWithValue("@ftoemail", ftoemail);
                cmd.Parameters.AddWithValue("@faction", a);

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

                    MessageBox.Show("save sucessfully, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                return 0;
            }
        }

        public bool Getfl_emailtemplate(int masterid, TextBox fname, ComboBox fvindex, TextBox fsubject, TextBox fbody, Label femail, Label femailf, ComboBox fprintformat, TextBox ftoemail, RadioButton faction, RadioButton faction2, RadioButton faction3, RadioButton faction4, RadioButton faction5, DataGridView dgv_emailtemplate)
            {
            //int colIndex = 0;
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getfl_emailtemplate]";
                cmd.Parameters.AddWithValue("@fmasterid", masterid);



                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 70);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fvindex", SqlDbType.VarChar, 70);
                cmd.Parameters["@fvindex"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsubject", SqlDbType.VarChar, 100);
                cmd.Parameters["@fsubject"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbody", SqlDbType.VarChar, 300);
                cmd.Parameters["@fbody"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@femail", SqlDbType.VarChar, 300);
                cmd.Parameters["@femail"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@femailf", SqlDbType.VarBinary, 7000);//original
                cmd.Parameters["@femailf"].Direction = ParameterDirection.Output; //original

                //cmd.Parameters.Add("@femailf", SqlDbType.VarBinary,-1);//original
               // cmd.Parameters["@femailf"].Direction = ParameterDirection.Output; //original

                cmd.Parameters.Add("@fprintformat", SqlDbType.Int);
                cmd.Parameters["@fprintformat"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftoemail", SqlDbType.VarChar, 150);
                cmd.Parameters["@ftoemail"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faction", SqlDbType.VarChar, 70);
                cmd.Parameters["@faction"].Direction = ParameterDirection.Output;



                cmd.ExecuteNonQuery();

                // string name = (string)cmd.Parameters["@fname"].Value;
                //dgv_emailtemplate.Rows[colIndex].Cells["fname"].Value = fname;



                string name = (string)cmd.Parameters["@fname"].Value;
                fname.Text = name.ToString();


                string vindex = (string)cmd.Parameters["@fvindex"].Value;
                fvindex.Text = vindex;


                string subject = (string)cmd.Parameters["@fsubject"].Value;
                fsubject.Text = subject;

                string body = (string)cmd.Parameters["@fbody"].Value;
                fbody.Text = body;

                string email = (string)cmd.Parameters["@femail"].Value;
                femail.Text = email;


                byte[] emailf = (byte[])cmd.Parameters["@femailf"].Value;
                string   strg = Encoding.ASCII.GetString(emailf);
                //byte[] emful=Encoding.ASCII.GetBytes(femailf.Text);
               // femailf.Text = Encoding.ASCII.GetString(emailf);
                
                femailf.Text = strg;

                //femailf.Text = str;
                // string strData = Encoding.UTF8.GetString(emailf);
                // femail.Text=strData;

                int printformat = (int)cmd.Parameters["@fprintformat"].Value;
                fprintformat.SelectedIndex = printformat;

                string toemail = (string)cmd.Parameters["@ftoemail"].Value;
                ftoemail.Text = toemail;

                string action = (string)cmd.Parameters["@faction"].Value;
                if (action == "OnSave")
                {
                    faction.Checked = true;
                }
                else if (action == "OnUpdate")
                {
                    faction2.Checked = true;
                }
                else if (action == "OnDelete")
                {
                    faction3.Checked = true;
                }
                else if (action == "OnSave/OnUpdate")
                {
                    faction4.Checked = true;
                }
                else
                {
                    faction5.Checked = true;

                    action = "All";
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

        public bool Email(ComboBox cmb)
        {
            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select fname from fl_emailtemplate order by fname", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fname";
                //cmb.ValueMember = "fvouchertype";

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


        public int LoadEmailTemplate(DataGridView dgv)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_emailtemplate order by Name", con);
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

        public bool Delete(int mid)
        {
            //delete the data in table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_emailtemplate where fmasterid=" + mid + "";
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

        public bool Updatefl_emailtemplate(int fmasterid, string fname, string fvindex, string fsubject, string fbody, string femail, byte[] femailf, int fprintformat, string ftoemail, string a)
        {
            try
            {
                //update the data in table
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updatefl_emailtemplate]";
                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                cmd.Parameters.AddWithValue("@fname", fname);
                cmd.Parameters.AddWithValue("@fvindex", fvindex);
                cmd.Parameters.AddWithValue("@fsubject", fsubject);
                cmd.Parameters.AddWithValue("@fbody", fbody);
                cmd.Parameters.AddWithValue("@femail", femail);
                cmd.Parameters.AddWithValue("@femailf", femailf);
                cmd.Parameters.AddWithValue("@fprintformat", fprintformat);
                cmd.Parameters.AddWithValue("@ftoemail", ftoemail);
                cmd.Parameters.AddWithValue("@faction", a);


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

        public bool ValidateEmail(String emailinput, TextBox emaill)
        {
            try
            {

                string email = emailinput;
                Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                Match match = regex.Match(email);
                if (match.Success)
                {
                    return true;
                }

                else
                {
                    //MessageBox.Show("Invalid Email", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //emaill.Focus();
                    return false;

                }

            }
            catch { return false; }

        }
        public bool Emailcombox(string name)
        {
            try
            {
                string unamehistory = "";
                string upasshistory = "";

                string qury = " ";
                con = connget.Getcompanyconnection();
                qury = "SELECT  fusername, fpassword FROM fl_emailsettings WHERE fmasterid = (SELECT MAX(fmasterid) FROM fl_emailsettings)";



                SqlCommand cmdup = new SqlCommand(qury, con);


                using (SqlDataReader reader = cmdup.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        unamehistory = (string)(reader["fusername"]);

                        upasshistory = (string)(reader["fpassword"]);
                    }
                }





                con = connget.Getcompanyconnection();

                string cmdquery = " ";

                cmdquery = "select fname,fsubject,fbody,femailf,femail,ftoemail from fl_emailtemplate  where fname='" + name + "'";
                SqlCommand cmd = new SqlCommand(cmdquery, con);
                
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        //string fnamee = (string)(reader["fname"]);
                        string femail = (string)(reader["femail"]);

                        string toemail = (string)(reader["ftoemail"]);
                        string subject = (string)(reader["fsubject"]);
                        string body = (string)(reader["fbody"]);





                        MailMessage mailid = new MailMessage();
                        mailid.From = new MailAddress(unamehistory);
                        mailid.To.Add(new MailAddress(toemail));
                        mailid.Subject = subject;
                        mailid.Body = body;
                        mailid.IsBodyHtml = false;
                        mailid.Attachments.Clear();
                        //for (int i = 0; i <= fnamee.Length; i++)
                        //{

                        //    string na = fnamee[i].ToString();
                        //    if (name == na)
                        //    {
                       

                        byte[] bytes = (byte[])reader["femailf"];
                        // String s = Encoding.ASCII.GetString(bytes);
                        string filestring = Encoding.Default.GetString(bytes);
                        int c = bytes.Count();
                        string[] separators = { ";" };
                        // String[] strlist = femail.Split(';');
                        String[] strlist = femail.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        int a = strlist.Count();

                        string[] separatorss = { ")(!@#$%^&*((*&^%$#@!" };
                        String[] strlistt = filestring.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                        //string[] filesp = s.Split(new string[] { "??????????!!!!!!!!!" }, StringSplitOptions.None);
                        int fs = strlistt.Count();
                        int x = 0;


                        foreach (string sfile in filestring.Split(new string[] { ")(!@#$%^&*((*&^%$#@!" }, StringSplitOptions.None))
                        {



                            //byte[] ss = System.Text.Encoding.ASCII.GetBytes(m);
                            byte[] filebytes = Encoding.Default.GetBytes(sfile);
                            //byte[] ss = Encoding.ASCII.GetBytes(m);// code








                            // byte[] ss = m.Split('-').Select(y => byte.Parse(y, NumberStyles.HexNumber)).ToArray();

                            //byte[] byteArray = readerr.ToArray();
                            //byte[] ss = ByteConverter(m);

                            //File.ReadAllText(bytes);


                            if (x < a)
                            {

                                string filename = strlist[x].ToString();




                                MemoryStream ms = new MemoryStream(filebytes);

                                Attachment attachmentt = new Attachment(ms, filename);

                                mailid.Attachments.Add(attachmentt);

                            }

                            x++;
                        }







                        con.Close();
                        SmtpClient clientDetails = new SmtpClient();

                        clientDetails.Port = Convert.ToInt32("587");//465
                        clientDetails.Host = "smtp.gmail.com";



                        clientDetails.DeliveryMethod = SmtpDeliveryMethod.Network;

                        clientDetails.UseDefaultCredentials = false;
                        clientDetails.Credentials = new NetworkCredential(unamehistory, upasshistory);


                        clientDetails.EnableSsl = true;
                        //"1992gbvijayalakshmi@gmail.com"
                        //vijinavika01@gmail.com



                        mailid.BodyEncoding = Encoding.UTF8;
                        mailid.Priority = MailPriority.Normal;


                        clientDetails.Send(mailid);


                        if (succ == 1)
                        {
                           MessageBox.Show("Test Message Sent Successfully", "Manishee - Email Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                           succ = 1;
                           // DateTime dte=DateTime.Now;
                        }
                        else
                        {
                            succ = 0;
                        }

                         
                        return true;
                       
                    }
                    return true;

                }
            }


            catch (SmtpException ex)
            {
                MessageBox.Show("Sending Failed", "Manishee - Email Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                return false;
            }

        }

           public int Insertfl_emailhistory(int fmasterid, int ftemplate,DateTime dte,string fvouchertype,int isfailure)
            {
                int id = 0;
               
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertfl_emailhistory]";




                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                cmd.Parameters.AddWithValue("@ftemplate", ftemplate);
                cmd.Parameters.AddWithValue("@femail", dte);
                cmd.Parameters.AddWithValue("@fvouchertype", fvouchertype);
                cmd.Parameters.AddWithValue("@fisfailure", succ);
               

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

                    MessageBox.Show("save sucessfully, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                return 0;
            }
        }



        public byte[] emailfle(int mailid)
           {
               byte[] bytes1 = new byte[0];
               try
               {
                   string cmdquery = "";
                   con = connget.Getcompanyconnection();
                    cmdquery = "select femailf,femail from fl_emailtemplate where fmasterid='" + mailid + "'";



                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        string femail = (string)(reader["femail"]);

                        bytes1 = (byte[])reader["femailf"];
                    }
                }
                return bytes1;
               }
               catch
               {
                   return bytes1;
               }
           }

       
            }


        

    }

