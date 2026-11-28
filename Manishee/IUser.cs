using System;
using System.IO;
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
    interface IUser
    {
        //fl_user table
        
        int Insert(String name, String emp, String pass, String cpass, String el, String epassword, String cc, String mobile, String extn, String phone, int bu, String deptid, byte[] pho, byte[] sign, String roleid, int warehouse);
        int LoadUser(DataGridView dgv);
        
        bool GetUserFields(int mid, TextBox masid, TextBox name, ComboBox emp, TextBox pass, TextBox cpass, TextBox el, TextBox epassword, TextBox cc, TextBox mobile, TextBox extn, TextBox phone, CheckBox bu, ComboBox deptid, PictureBox pho, PictureBox sign, ComboBox roleid, ComboBox whouse);
        bool GetUserPhoto(PictureBox image, int mid);
        bool GetUserSignature(PictureBox image, int mid);
        
        bool Update(int masid, String name, String emp, String pass, String cpass, String el, String epassword, String cc, String mobile, String extn, String phone, int bu, String deptid, byte[] pho, byte[] sign, String roleid, int warehouse);
        bool Delete(int mid);
        //completion of fl_user table


        String GetCustomization(TabPage tab_custom1);
        String GetMasterCustomField(String columnname, String table);

        void FormatInteger(TextBox txtbox);
        void GetDecimal(String amt, TextBox amount, int currid);

        int GetAccountDecimal(int currid);

        bool ValidateMaskDate(MaskedTextBox ms);

        bool SetCustomTableDtype(String colname, String dtype, String table);

        bool AlterCustomTableDtype(String colname, String dtype, String table);

        bool UpdateSettings(String sqlqry);

        String GetAttachmentCustomization(TabPage tab_attachments);

        bool LoadState(ComboBox cmb);

        bool LoadCountry(ComboBox cmb);

      
        //fl_city table
        int InsertCityMaster(int seqid, String name, String code, int grpid, String state, String country, int user, int status);

        int LoadCityGridView(DataGridView dgv);

        bool GetCityFields(int mid,TextBox masid,TextBox name,TextBox code,ComboBox state,ComboBox country,CheckBox status);

        bool UpdateCityMaster(int masid,int seqid,String name,String code,int grpid,int state,int country,int user,int status);

        bool DeleteCity(int mid);
        //completion of fl_city table




        //fl_paymentterms table
        int InsertPaymentTermsMaster(int seqid, String name, String code, int grpid, int creditdays, Double discount, int termtype, int user, int status);
        int LoadPaymentTermsGridView(DataGridView dgv);
        bool GetPaymentTermsFields(int mid, TextBox masid, TextBox name, TextBox code, TextBox creditdays, CheckBox status);
        bool UpdatePaymentTermsMaster(int masid, int seqid, String name, String code, int grpid, int creditdays, int user, int status);
        bool DeletePaymentTerms(int mid);
        //completion of fl_paymentterms table


        String CheckDuplicateCode(String code, int mid, String Storeproc);
        String CheckDuplicate(String name, int mid, String Storeproc);

        void GetMasterList(DataGridView DGV, String Search, String SearchText, String view);


        //fl_taxmaster table
        int InsertTaxMaster(int seqid, String name, String code, int grpid, String printname, String tamilname, int taxtype, Double cgst, Double sgst, Double igst, Double cess, Double tax1, Double tax2, Double tax3, Double tax4, Double tax5, Double tax6, Double tax7, Double tax8, Double tax9, Double tax10, int taxvoucher, int user, int status);
        int LoadTaxMaster(DataGridView dgv);
        bool GetTaxMasterFields(int mid, TextBox masid, TextBox name, TextBox code, TextBox printname, TextBox tamilname, ComboBox taxtype, TextBox cgst, TextBox sgst, TextBox igst, TextBox cess, TextBox tax1, TextBox tax2,TextBox tax3,TextBox tax4,TextBox tax5,TextBox tax6,TextBox tax7,TextBox tax8,TextBox tax9,TextBox tax10,ComboBox taxvoucher,CheckBox status);
        bool UpdateTaxMaster(int masid, int seqid, String name, String code, int grpid, String printname, String tamilname, int taxtype, Double cgst, Double sgst, Double igst, Double cess, Double tax1, Double tax2, Double tax3, Double tax4, Double tax5, Double tax6, Double tax7, Double tax8, Double tax9, Double tax10, int taxvoucher, int user, int status);
        bool DeleteTaxMaster(int mid);
        //completion of fl_taxmaster table





        //fl_unitsmaster table 
        int InsertUnitsMaster(int seqid, String name, String code, Double decimalpoints, int user, int status);
        int LoadUnitsMaster(DataGridView dgv);
        bool GetUnitsMasterFields(int mid, TextBox masid, TextBox name, TextBox code, TextBox decimalpoints, CheckBox status);
        bool UpdateUnitsMaster(int masid, int seqid, String name, String code, Double decimalpoints, int user, int status);
        bool DeleteUnitsMaster(int mid);
        //completion of fl_unitsmaster table


        //fl_productpricebook table

        int InsertProductPriceBookMaster(int seqid, String name, String code, int grpid, String printname, Double sellingrate1, Double sellingrate2, Double sellingrate3, Double sellingrate4, Double sellingrate5, int isgrp, int user, int status);

        int LoadProductPriceBook(DataGridView dgv);

        bool GetProductPriceBookMasterFields(int mid, TextBox masid, TextBox name, TextBox code, TextBox printname, TextBox sellingrate1, TextBox sellingrate2, TextBox sellingrate3, TextBox sellingrate4, TextBox sellingrate5, CheckBox status);

        bool UpdateProductPriceBookMaster(int masid, int seqid, String name, String code, int grpid, String printname, Double sellingrate1, Double sellingrate2, Double sellingrate3, Double sellingrate4, Double sellingrate5, int isgrp, int user, int status);

        bool DeleteProductPriceBookMaster(int mid);
        //completion of fl_productpricebook table


        //DashBoard
        bool InsertUserDashboard(int masid, int dashbview, int userallowtyp);


        bool GetUserDashBoardDetails(int mid, CheckBox chkdasboard);

        bool DeleteUserDashboard(int mid);
        //DashBoard
        


       
    }
    class UserClass : IUser
    {
        Connection connget = new Connection();
        public SqlConnection con;
        public SqlCommand cmd;
        ICommonFunctions icomon = new CommonFunctionClass();
        GetRegistryValues getreg = new GetRegistryValues();

        //insert the data in fl_user table
        public int Insert(String name, String emp, String pass, String cpass, String el, String epassword, String cc, String mobile, String extn, String phone, int bu, String deptid, byte[] pho, byte[] sign, String roleid, int warehouse)
        {
            int id = 0;
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertUser]";
                cmd.Parameters.AddWithValue("@fmasid",1);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@empid", emp);
                cmd.Parameters.AddWithValue("@password", pass);
                cmd.Parameters.AddWithValue("@confirmpassword", cpass);
                cmd.Parameters.AddWithValue("@email", el);
                cmd.Parameters.AddWithValue("@emailpassword", epassword);
                cmd.Parameters.AddWithValue("@fcountrycode", cc);
                cmd.Parameters.AddWithValue("@mobile", mobile);
                cmd.Parameters.AddWithValue("@fextn", extn);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@blockuser", bu);
                cmd.Parameters.AddWithValue("@fcostcenter", deptid);
                cmd.Parameters.AddWithValue("@photo", pho);
                cmd.Parameters.AddWithValue("@signature", sign);
                cmd.Parameters.AddWithValue("@roleid", roleid);
                cmd.Parameters.AddWithValue("@fwarehouse", warehouse);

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

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Not Saved, Try Again", "Manishee - User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return 0;
            }
            
        }
        public int LoadUser(DataGridView dgv)
        {
            //load the dgv
           
                try
                {
                    con = connget.Getcompanyconnection();
                    SqlDataAdapter da = new SqlDataAdapter("select * from flview_usermaster order by Name", con);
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
        public bool GetUserFields(int mid, TextBox masid, TextBox name, ComboBox emp, TextBox pass, TextBox cpass, TextBox el, TextBox epassword, TextBox cc, TextBox mobile, TextBox extn, TextBox phone, CheckBox bu, ComboBox deptid, PictureBox pho, PictureBox sign, ComboBox roleid, ComboBox whouse)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetUserMasterFields]";
                cmd.Parameters.AddWithValue("@fmasid", mid);
              
              
                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 70);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@empid",SqlDbType.Int);
                cmd.Parameters["@empid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@password",SqlDbType.VarChar,70);
                cmd.Parameters["@password"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@confirmpassword", SqlDbType.VarChar, 70);
                cmd.Parameters["@confirmpassword"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@email", SqlDbType.VarChar, 150);
                cmd.Parameters["@email"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@emailpassword", SqlDbType.VarChar, 70);
                cmd.Parameters["@emailpassword"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcountrycode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fcountrycode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@mobile", SqlDbType.VarChar, 70);
                cmd.Parameters["@mobile"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextn", SqlDbType.VarChar, 50);
                cmd.Parameters["@fextn"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@phone", SqlDbType.VarChar, 70);
                cmd.Parameters["@phone"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@blockuser", SqlDbType.Int);
                cmd.Parameters["@blockuser"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenter", SqlDbType.Int);
                cmd.Parameters["@fcostcenter"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@roleid", SqlDbType.Int);
                cmd.Parameters["@roleid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehouse", SqlDbType.Int);
                cmd.Parameters["@fwarehouse"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                
                String fname = (string)cmd.Parameters["@fname"].Value;
                name.Text = fname;
                //int empid = (int)cmd.Parameters["@empid"].Value;
               // emp.SelectedValue = empid.ToString();
                String password = (string)cmd.Parameters["@password"].Value;
                pass.Text = password;
                String confirm_password = (string)cmd.Parameters["@confirmpassword"].Value;
                cpass.Text = confirm_password;
                String email = (string)cmd.Parameters["@email"].Value;
                el.Text = email;
                String email_password = (string)cmd.Parameters["@emailpassword"].Value;
                epassword.Text = email_password;
                String fcountrycode = (string)cmd.Parameters["@fcountrycode"].Value;
                cc.Text = fcountrycode;
                String Mobile = (string)cmd.Parameters["@mobile"].Value;
                mobile.Text = Mobile;
                String fextn = (string)cmd.Parameters["@fextn"].Value;
                extn.Text = fextn;
                String Phone = (string)cmd.Parameters["@phone"].Value;
                phone.Text = Phone;
                int Block_User = (int)cmd.Parameters["@blockuser"].Value;
                if (Block_User == 0)
                {
                    bu.Checked = false;
                }
                else
                {
                    bu.Checked = true;
                }

                int costcenter = (int)cmd.Parameters["@fcostcenter"].Value;

                deptid.SelectedValue = costcenter.ToString();

                int RoleId = (int)cmd.Parameters["@roleid"].Value;
                roleid.SelectedValue = RoleId.ToString();

                int warehouse = (int)cmd.Parameters["@fwarehouse"].Value;
                whouse.SelectedValue = warehouse.ToString();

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

        
        public bool GetUserPhoto(PictureBox image, int mid)
        {

            String sqlqry = "";


            //get user photo from table
            try
            {
                con = connget.Getcompanyconnection();

              

                sqlqry = "select Photo from fl_user where fmasterid="+mid+"";



                SqlCommand cmd = new SqlCommand(sqlqry, con);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        byte[] pho = (byte[])(reader[0]);

                        if (pho == null)
                            image.Image = null;

                        {

                            
                            Image Photos = icomon.ConvertByteToImage(pho);
                            image.Image = Photos;
                            image.SizeMode = PictureBoxSizeMode.StretchImage;


                        }
                     

                    }
                }




                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

        public bool GetUserSignature(PictureBox image, int mid)
        {
           String sqlqry = "";


           //get user signature from table
            try
            {
                con = connget.Getcompanyconnection();



                sqlqry = "select Signatures from fl_user where fmasterid="+mid+"";



                SqlCommand cmd = new SqlCommand(sqlqry, con);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        byte[] sign = (byte[])(reader[0]);

                        if (sign == null)
                            image.Image = null;

                        {

                          
                            Image signature = icomon.ConvertByteToImage(sign);
                            image.Image = signature;
                            image.SizeMode = PictureBoxSizeMode.StretchImage;


                        }
                       


                    }
                }




                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

        public bool Update(int masid, String name, String emp, String pass, String cpass, String el, String epassword, String cc, String mobile, String extn, String phone, int bu, String deptid, byte[] pho, byte[] sign, String roleid, int warehouse)
        {
            try
            {
                //update the data in table
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateUser]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@empid", emp);
                cmd.Parameters.AddWithValue("@password", pass);
                cmd.Parameters.AddWithValue("@confirmpassword", cpass);
                cmd.Parameters.AddWithValue("@email", el);
                cmd.Parameters.AddWithValue("@emailpassword", epassword);
                cmd.Parameters.AddWithValue("@fcountrycode", cc);
                cmd.Parameters.AddWithValue("@mobile", mobile);
                cmd.Parameters.AddWithValue("@fextn", extn);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@blockuser", bu);
                cmd.Parameters.AddWithValue("@fcostcenter", deptid);
                cmd.Parameters.AddWithValue("@photo", pho);
                cmd.Parameters.AddWithValue("@signature", sign);
                cmd.Parameters.AddWithValue("@roleid", roleid);
                cmd.Parameters.AddWithValue("@fwarehouse", warehouse);

                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();

                int status = (int)cmd.Parameters["@status"].Value;
                con.Close();
                return true;
            }
            catch(Exception E)
            {
                MessageBox.Show("" + E);
                con.Close();
                return false;
            }
        }

        public bool Delete(int mid)
        {
            //delete the data in table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_user where fmasterid=" + mid + "";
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



        public void FormatInteger(TextBox txtbox)
        {
            try
            {

                int parsedValue;

                if (!int.TryParse(txtbox.Text, out parsedValue))
                {
                    txtbox.Text = "";
                }
            }
            catch { }

        }

        public void GetDecimal(String amt, TextBox amount, int currid)
        {
            String zero = "0";
            String outputzero = "";

            int dec = GetAccountDecimal(currid);

            for (int i = 1; i <= dec; i++)
            {
                outputzero = outputzero + zero;

            }


            try
            {
                String val = "";
                Double vall = 0;

                val = String.Format(new CultureInfo("en-IN", false), "{0:#,0." + outputzero + "}", Convert.ToDouble(amt));

                try
                {


                    vall = Double.Parse(val);

                    if (vall != 0)
                    {
                        amount.Text = val;
                    }

                    else
                    {
                        amount.Text = "";
                    }

                }
                catch (Exception E)
                {
                    vall = 0;
                }

            }


            catch (Exception E)
            {
                amount.Text = "";

            }


        }



        public int GetAccountDecimal(int currid)
        {



            try
            {


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetAccDecimal]";
                cmd.Parameters.AddWithValue("@currid", currid);


                cmd.Parameters.Add("@currdec", SqlDbType.Int);
                cmd.Parameters["@currdec"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();



                int fcurrdec = (int)cmd.Parameters["@currdec"].Value;



                con.Close();

                return fcurrdec;
            }

            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return 0;

            }

        }




        public bool ValidateMaskDate(MaskedTextBox ms)
        {
            try
            {

                String mt = "";

                mt = ms.Text;

                String dd = "";
                String mm = "";
                String yyyy = "";
                String sep = "/";
                String dt = "";

                dd = mt.Substring(0, 2);
                mm = mt.Substring(3, 2);
                yyyy = mt.Substring(6, 4);

                dt = "" + yyyy + "/" + mm + "/" + dd + "";



                DateTime dateValue;
                if (DateTime.TryParseExact(dt, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue))
                {
                    //Parsed Successfully 

                    return true;
                }

                else
                {
                    ms.Text = "";
                    return false;
                }
            }

            catch (Exception E)
            {
                ms.Text = "";
                return false;
            }

        }



        public String GetAttachmentCustomization(TabPage tab_attachments)
        {
            String transaction_mastersettings = "fl_transactionsettings";
            try
            {
                String visiblechk = "";

                int lblx = 30;//20
                int lbly = 15;//15

                int txtx = 150;
                int txty = 10;//10

                for (int i = 0; i <= 9; i++)
                {
                    String colname = "";
                    String filedview = "";

                    colname = GetMasterCustomField("fimage" + (i + 1) + "Text",transaction_mastersettings );
                    filedview = GetMasterCustomField("fimage" + (i + 1) + "View", transaction_mastersettings);

                    if ((colname != "") && (filedview != "Hidden"))
                    {

                        visiblechk = "Yes";

                        Label l = new Label();

                        l.Name = "lfimage" + (i + 1) + "";

                        l.Text = colname.Trim();

                        l.Width = 130;//130

                        l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                        l.ForeColor = Color.WhiteSmoke;

                        l.Location = new Point(lblx, lbly);

                        tab_attachments.Controls.Add(l);

                        lblx = lblx + 355;//lblx+355

                        if (lblx < 741)
                        {

                            lblx = lblx;
                        }
                        else
                        {
                            lblx = 30;//20
                            lbly = lbly + 120;//230
                        }



                        PictureBox a = new PictureBox();

                        a.Name = "fimage" + (i + 1) + "";

                        a.Location = new Point(txtx, txty);

                        a.Width = 220;//220
                        a.Height = 65;//150
                        a.Tag = "0";

                        a.Image = Manishee.Properties.Resources.pictures;
                        a.SizeMode = PictureBoxSizeMode.StretchImage;


                        if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                        {
                            a.Enabled = false;
                        }

                        Button b = new Button();
                        b.Name = "fimageremove" + (i + 1) + "";
                        b.Location = new Point(txtx, txty + 65);//txty+160
                        b.BackColor = Color.White;
                        b.ForeColor = Color.Black;
                        b.Text = "Remove";

                        Button c = new Button();
                        c.Name = "fimagezoom" + (i + 1) + "";
                        c.Location = new Point(txtx + 80, txty + 65);//txty+160
                        c.BackColor = Color.White;
                        c.ForeColor = Color.Black;
                        c.Text = "Zoom";

                        Button d = new Button();
                        d.Name = "fimagedownload" + (i + 1) + "";
                        d.Location = new Point(txtx + 160, txty + 65);//txty+160
                        d.BackColor = Color.White;
                        d.ForeColor = Color.Black;
                        d.Text = "Download";

                        a.DoubleClick += delegate
                        {
                            OpenFileDialog open = new OpenFileDialog();
                            // image filters  
                            open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp)|*.jpg; *.jpeg; *.gif; *.bmp";
                            if (open.ShowDialog() == DialogResult.OK)
                            {
                                // display image in picture box  
                                a.Image = new Bitmap(open.FileName);
                                a.Tag = "1";
                                // image file path  

                            }
                        };

                        b.Click += delegate
                        {

                            a.Image = Manishee.Properties.Resources.pictures;
                            a.Tag = "0";

                        };

                        c.Click += delegate
                        {

                            frm_picturezoom frm = new frm_picturezoom(a);
                            frm.StartPosition = FormStartPosition.CenterParent;
                            frm.ShowDialog();

                        };

                        d.Click += delegate
                        {
                            String dir = "";

                            dir = getreg.GetRegistryName("AttachmentDirectory");

                            //  MessageBox.Show("" + dir +"" + a.Name + ".jpeg");


                            try
                            {
                                MemoryStream ms;
                                ms = new MemoryStream();
                                Bitmap bmp = new Bitmap(a.Image);

                                String nmm = frm_account_master.instance.refname.Text;

                                bmp.Save("" + dir + "" + nmm + "" + a.Name + ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg);

                                //  frm_accountsearch.instance.Commid.SelectedValue = mid;


                                MessageBox.Show("File Downloaded to " + dir + "", "Manishee - Transaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception E)
                            { }

                        };


                        tab_attachments.Controls.Add(a);
                        tab_attachments.Controls.Add(b);
                        tab_attachments.Controls.Add(c);
                        tab_attachments.Controls.Add(d);

                        txtx = txtx + 355;//txtx+355

                        if (txtx < 1141)
                        {

                            txtx = txtx;
                        }

                        else
                        {
                            txtx = 150;
                            txty = txty + 120;//230
                        }




                    }

                }

                return visiblechk;

            }

            catch (Exception E)
            {
                return "";
            }

        }




        public String GetCustomization(TabPage tab_custom1)
        {
            String transaction_mastersettings = "fl_transactionsettings";
            try
            {
                String visiblechk = "";

                int lblx = 20;
                int lbly = 65;//15

                int txtx = 150;
                int txty = 60;

                for (int i = 0; i <= 17; i++)
                {
                    String colname = "";
                    String filedview = "";
                    String dtype = "";
                    colname = GetMasterCustomField("fcustom" + (i + 1) + "Text", transaction_mastersettings);
                    filedview = GetMasterCustomField("fcustom" + (i + 1) + "View", transaction_mastersettings );
                    dtype = GetMasterCustomField("fcustom" + (i + 1) + "dtype", transaction_mastersettings);

                    if ((colname != "") && (filedview != "Hidden"))
                    {
                        visiblechk = "Yes";
                        if ((dtype == "Text") || (dtype == "Number") || (dtype == "Decimal"))
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            tab_custom1.Controls.Add(l);

                            lblx = lblx + 360;

                            if (lblx < 741)
                            {

                                lblx = lblx;
                            }
                            else
                            {
                                lblx = 20;
                                lbly = lbly + 70;
                            }



                            TextBox a = new TextBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;

                            a.MaxLength = 100;

                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }

                            if (dtype == "Number")
                            {

                                a.TextChanged += delegate
                                {
                                    FormatInteger(a);
                                };
                            }

                            if (dtype == "Decimal")
                            {

                                a.Leave += delegate
                                {
                                    GetDecimal(a.Text, a, 1);
                                };
                            }



                            tab_custom1.Controls.Add(a);

                            txtx = txtx + 360;

                            if (txtx < 871)
                            {

                                txtx = txtx;
                            }

                            else
                            {
                                txtx = 150;
                                txty = txty + 70;
                            }
                        }

                        // combobox

                        if (dtype == "Combobox")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            tab_custom1.Controls.Add(l);

                            lblx = lblx + 360;

                            if (lblx < 741)
                            {

                                lblx = lblx;
                            }
                            else
                            {
                                lblx = 20;
                                lbly = lbly + 70;
                            }



                            ComboBox a = new ComboBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;

                            a.AutoCompleteSource = AutoCompleteSource.ListItems;

                            a.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

                            //ListCustomCombobox(a, (i + 1), "1");

                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }


                            tab_custom1.Controls.Add(a);

                            txtx = txtx + 360;

                            if (txtx < 871)
                            {

                                txtx = txtx;
                            }

                            else
                            {
                                txtx = 150;
                                txty = txty + 70;
                            }
                        }

//combobox


// Multi Line Text box

                        else if (dtype == "Multiline Text")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;

                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            tab_custom1.Controls.Add(l);

                            lblx = lblx + 360;

                            if (lblx < 741)
                            {

                                lblx = lblx;
                            }
                            else
                            {
                                lblx = 20;
                                lbly = lbly + 70;
                            }



                            RichTextBox a = new RichTextBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.MaxLength = 1000;

                            a.Width = 213;
                            a.Height = 60;



                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }


                            tab_custom1.Controls.Add(a);

                            txtx = txtx + 360;

                            if (txtx < 871)
                            {

                                txtx = txtx;
                            }

                            else
                            {
                                txtx = 150;
                                txty = txty + 70;
                            }
                        }


//Multi line text box


//Date
                        else if (dtype == "Date")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;




                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            tab_custom1.Controls.Add(l);

                            lblx = lblx + 360;

                            if (lblx < 741)
                            {

                                lblx = lblx;
                            }
                            else
                            {
                                lblx = 20;
                                lbly = lbly + 70;
                            }



                            DateTimePicker a = new DateTimePicker();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;
                            a.Height = 60;

                            a.Format = DateTimePickerFormat.Custom;
                            a.CustomFormat = "dd/MM/yyyy";




                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }


                            tab_custom1.Controls.Add(a);

                            txtx = txtx + 360;

                            if (txtx < 871)
                            {

                                txtx = txtx;
                            }

                            else
                            {
                                txtx = 150;
                                txty = txty + 70;
                            }
                        }

                        //Date

    //Image


                        else if (dtype == "Image")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;




                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            tab_custom1.Controls.Add(l);

                            lblx = lblx + 360;

                            if (lblx < 741)
                            {

                                lblx = lblx;
                            }
                            else
                            {
                                lblx = 20;
                                lbly = lbly + 70;
                            }



                            PictureBox a = new PictureBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;
                            a.Height = 60;





                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }


                            tab_custom1.Controls.Add(a);

                            txtx = txtx + 360;

                            if (txtx < 871)
                            {

                                txtx = txtx;
                            }

                            else
                            {
                                txtx = 150;
                                txty = txty + 70;
                            }
                        }




//Image

//Masked Date

                        else if (dtype == "Masked Date")
                        {
                            Label l = new Label();

                            l.Name = "lfcustom" + (i + 1) + "";

                            l.Text = colname.Trim();

                            l.Width = 130;


                            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                            l.ForeColor = Color.WhiteSmoke;

                            l.Location = new Point(lblx, lbly);

                            tab_custom1.Controls.Add(l);

                            lblx = lblx + 360;

                            if (lblx < 741)
                            {

                                lblx = lblx;
                            }
                            else
                            {
                                lblx = 20;
                                lbly = lbly + 70;
                            }



                            MaskedTextBox a = new MaskedTextBox();

                            a.Name = "fcustom" + (i + 1) + "";

                            a.Location = new Point(txtx, txty);

                            a.Width = 213;
                            a.Height = 60;
                            a.Mask = "00/00/0000";

                            a.Leave += delegate
                            {
                                bool maskchk = ValidateMaskDate(a);
                            };



                            if ((filedview == "ReadOnly and Mandatory") || (filedview == "ReadOnly"))
                            {
                                a.Enabled = false;
                            }


                            tab_custom1.Controls.Add(a);

                            txtx = txtx + 360;

                            if (txtx < 871)
                            {

                                txtx = txtx;
                            }

                            else
                            {
                                txtx = 150;
                                txty = txty + 70;
                            }
                        }

                        // Masked Date



                    }

                }


                return visiblechk;
            }

            catch (Exception E)
            {

                MessageBox.Show("" + E);
                return "";
            }


        }


        public String GetMasterCustomField(String columnname, String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + columnname + " from fl_transactionsettings where fmasterid=0", con);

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


       

        public bool SetCustomTableDtype(String colname, String dtype, String table)
        {


            try
            {
                bool chkflg = false;

                if (dtype == "Text")
                {

                    chkflg = AlterCustomTableDtype(colname, "varchar(200)", table);
                    return chkflg;

                }

                else if (dtype == "Number")
                {
                    chkflg = AlterCustomTableDtype(colname, "int", table);
                    return chkflg;

                }

                else if (dtype == "Decimal")
                {
                    chkflg = AlterCustomTableDtype(colname, "float", table);
                    return chkflg;

                }

                else if (dtype == "Multiline Text")
                {
                    chkflg = AlterCustomTableDtype(colname, "varchar(max)", table);
                    return chkflg;

                }

                else if (dtype == "Combobox")
                {
                    chkflg = AlterCustomTableDtype(colname, "int", table);
                    return chkflg;

                }

                else if ((dtype == "Date") || (dtype == "Masked Date"))
                {
                    chkflg = AlterCustomTableDtype(colname, "Date", table);
                    return chkflg;

                }

                return false;

            }

            catch (Exception E)
            {

                return false;
            }

        }

        public bool AlterCustomTableDtype(String colname, String dtype, String table)
        {

            String sqlqry = "";

            try
            {
                con = connget.Getcompanyconnection();

                sqlqry = "ALTER TABLE " + table + " ALTER COLUMN " + colname + " " + dtype + ";";

                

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

        public bool UpdateSettings(String sqlqry)
        {





            try
            {
                con = connget.Getcompanyconnection();

                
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

        public bool LoadState(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_statemastersearch order by name", con);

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

                return false;

            }


        }


        public bool LoadCountry(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_countrymastersearch order by name", con);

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

      
        
        public int InsertCityMaster(int seqid, String name, String code, int grpid, String state, String country, int user, int status)
        {
            //insert data in city table
            int id = 0;
            try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertCity]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fstate", state);
                cmd.Parameters.AddWithValue("@fcountry", country);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@fcreationdt", currdt);
                cmd.Parameters.AddWithValue("@fcreationtime", currdt);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);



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

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - City", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                

                return 0;

            }
        }



        public int LoadCityGridView(DataGridView dgv)
        {
            //data grid view load
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_citymastersearch where Id<>0 order by Name", con);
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

        public bool GetCityFields(int mid, TextBox masid, TextBox name, TextBox code, ComboBox state, ComboBox country, CheckBox status)
        {
            //load data in form
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetCityMasterFields]";
                cmd.Parameters.AddWithValue("@fmasid", mid);


                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fcode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstate", SqlDbType.Int);
                cmd.Parameters["@fstate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcountry", SqlDbType.Int);
                cmd.Parameters["@fcountry"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstatus", SqlDbType.Int);
                cmd.Parameters["@fstatus"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();


                

                String fname = (string)cmd.Parameters["@fname"].Value;
                name.Text = fname;

                String fcode = (string)cmd.Parameters["@fcode"].Value;
                code.Text = fcode;

                int fstate = (int)cmd.Parameters["@fstate"].Value;
                state.SelectedValue = fstate.ToString();

                int fcountry = (int)cmd.Parameters["@fcountry"].Value;
                country.SelectedValue = fcountry.ToString();


                int fstatus = (int)cmd.Parameters["@fstatus"].Value;

                if (fstatus == 0)
                {
                    status.Checked = false;

                }
                else
                {
                    status.Checked = true;
                }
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

        public bool UpdateCityMaster(int masid, int seqid, String name, String code, int grpid, int state, int country, int user, int status)
        {
            //update the city table
            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateCity]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fstate", state);
                cmd.Parameters.AddWithValue("@fcountry",country);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);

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


        public bool DeleteCity(int mid)
        {
            //delete data in city table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_city where fmasterid=" + mid + "";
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

        public int InsertPaymentTermsMaster(int seqid, String name, String code, int grpid, int creditdays, Double discount, int termtype, int user, int status)
        {
            int id = 0;
            try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertPaymentTerms]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fcreditdays", creditdays);
                cmd.Parameters.AddWithValue("@fdiscount", discount);
                cmd.Parameters.AddWithValue("@ftermtype", termtype);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@fcreationdt", currdt);
                cmd.Parameters.AddWithValue("@fcreationtime", currdt);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);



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

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Payment Terms", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                

                return 0;

            }
        }

        public int LoadPaymentTermsGridView(DataGridView dgv)
        {
            //data grid view load
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_paymentterms where Id<>0 order by Name", con);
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



        public bool GetPaymentTermsFields(int mid, TextBox masid, TextBox name, TextBox code,TextBox creditdays, CheckBox status)
        {
            //load data in form
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetPaymentTermsMasterFields]";
                cmd.Parameters.AddWithValue("@fmasid", mid);


                cmd.Parameters.Add("@fname", SqlDbType.VarChar,100);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcode", SqlDbType.VarChar,50);
                cmd.Parameters["@fcode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditdays",SqlDbType.Int);
                cmd.Parameters["@fcreditdays"].Direction = ParameterDirection.Output;
               
                cmd.Parameters.Add("@fstatus", SqlDbType.Int);
                cmd.Parameters["@fstatus"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();




                String fname = (string)cmd.Parameters["@fname"].Value;
                name.Text = fname;

                String fcode = (string)cmd.Parameters["@fcode"].Value;
                code.Text = fcode;

                int fcreditdays = (int)cmd.Parameters["@fcreditdays"].Value;
                creditdays.Text = fcreditdays.ToString();


                int fstatus = (int)cmd.Parameters["@fstatus"].Value;

                if (fstatus == 0)
                {
                    status.Checked = false;

                }
                else
                {
                    status.Checked = true;
                }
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

      

        public bool UpdatePaymentTermsMaster(int masid, int seqid, String name, String code, int grpid,int creditdays,int user, int status)
        {
            
            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdatePaymentTerms]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fcreditdays", creditdays);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);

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




        public bool DeletePaymentTerms(int mid)
        {

            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_paymentterms where fmasterid=" + mid + "";
                SqlCommand cmd = new SqlCommand(sqlqry, con);
                cmd.ExecuteNonQuery();
                con.Close();
                return true;
            }
            catch (Exception E)
            {
                //testing
                //MessageBox.Show(E);
                con.Close();
                return false;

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




        public void GetMasterList(DataGridView DGV, String Search, String SearchText,String view)
        {
            String query = "";

            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                //  MessageBox.Show("select " + Search + " from flview_financemasterlist WHERE " + Search + " LIKE '%"+ SearchText +" %'  order by " + Search + "");

                query = "select * from " + view + " WHERE " + Search + " LIKE '" + SearchText + "%' and Id<>0  order by " + Search + "  asc";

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



        public int InsertTaxMaster(int seqid, String name, String code, int grpid, String printname, String tamilname, int taxtype, Double cgst, Double sgst, Double igst, Double cess, Double tax1, Double tax2, Double tax3, Double tax4, Double tax5, Double tax6, Double tax7, Double tax8, Double tax9, Double tax10, int taxvoucher, int user, int status)
        {
             int id = 0;
            try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertTaxMaster]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fprintname",printname);
                cmd.Parameters.AddWithValue("@ftamilname",tamilname);
                cmd.Parameters.AddWithValue("@ftaxtype",taxtype);
                cmd.Parameters.AddWithValue("@fCGST",cgst);
                cmd.Parameters.AddWithValue("@fSGST",sgst);
                cmd.Parameters.AddWithValue("@fIGST",igst);
                cmd.Parameters.AddWithValue("@fCESS",cess);
                cmd.Parameters.AddWithValue("@ftax1",tax1);
                cmd.Parameters.AddWithValue("@ftax2",tax2);
                cmd.Parameters.AddWithValue("@ftax3",tax3);
                cmd.Parameters.AddWithValue("@ftax4",tax4);
                cmd.Parameters.AddWithValue("@ftax5",tax5);
                cmd.Parameters.AddWithValue("@ftax6",tax6);
                cmd.Parameters.AddWithValue("@ftax7",tax7);
                cmd.Parameters.AddWithValue("@ftax8",tax8);
                cmd.Parameters.AddWithValue("@ftax9",tax9);
                cmd.Parameters.AddWithValue("@ftax10",tax10);
                cmd.Parameters.AddWithValue("@ftaxvoucher",taxvoucher);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@fcreationdt",currdt);
                cmd.Parameters.AddWithValue("@fcreationtime",currdt);
                cmd.Parameters.AddWithValue("@flasteditdt",currdt);
                cmd.Parameters.AddWithValue("@flastedittime",currdt);
                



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
                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Not Saved, Try Again", "Manishee - Tax Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return 0;
            }
        


        }



        public int LoadTaxMaster(DataGridView dgv)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_taxmaster where Id<>0 order by Name", con);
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



        public bool GetTaxMasterFields(int mid, TextBox masid, TextBox name, TextBox code, TextBox printname, TextBox tamilname, ComboBox taxtype, TextBox cgst, TextBox sgst, TextBox igst, TextBox cess, TextBox tax1, TextBox tax2, TextBox tax3, TextBox tax4, TextBox tax5, TextBox tax6, TextBox tax7, TextBox tax8, TextBox tax9, TextBox tax10, ComboBox taxvoucher, CheckBox status)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetTaxMasterFields]";
                cmd.Parameters.AddWithValue("@fmasid", mid);


                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fcode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fprintname", SqlDbType.VarChar, 2000);
                cmd.Parameters["@fprintname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftamilname", SqlDbType.VarChar, 100);
                cmd.Parameters["@ftamilname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftaxtype", SqlDbType.Int);
                cmd.Parameters["@ftaxtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fCGST", SqlDbType.Float);
                cmd.Parameters["@fCGST"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fSGST", SqlDbType.Float);
                cmd.Parameters["@fSGST"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fIGST", SqlDbType.Float);
                cmd.Parameters["@fIGST"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fCESS", SqlDbType.Float);
                cmd.Parameters["@fCESS"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax1", SqlDbType.Float);
                cmd.Parameters["@ftax1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax2", SqlDbType.Float);
                cmd.Parameters["@ftax2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax3", SqlDbType.Float);
                cmd.Parameters["@ftax3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax4", SqlDbType.Float);
                cmd.Parameters["@ftax4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax5", SqlDbType.Float);
                cmd.Parameters["@ftax5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax6", SqlDbType.Float);
                cmd.Parameters["@ftax6"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax7", SqlDbType.Float);
                cmd.Parameters["@ftax7"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax8", SqlDbType.Float);
                cmd.Parameters["@ftax8"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax9", SqlDbType.Float);
                cmd.Parameters["@ftax9"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax10", SqlDbType.Float);
                cmd.Parameters["@ftax10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftaxvoucher", SqlDbType.Int);
                cmd.Parameters["@ftaxvoucher"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fstatus", SqlDbType.Int);
                cmd.Parameters["@fstatus"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();




                String fname = (string)cmd.Parameters["@fname"].Value;
                name.Text = fname;

                String fcode = (string)cmd.Parameters["@fcode"].Value;
                code.Text = fcode;

                String fprintname = (string)cmd.Parameters["@fprintname"].Value;
                printname.Text = fprintname;

                String ftamilname = (string)cmd.Parameters["@ftamilname"].Value;
                tamilname.Text = ftamilname;

                int ftaxtype = (int)cmd.Parameters["@ftaxtype"].Value;
                taxtype.SelectedIndex = ftaxtype;

                Double fCGST = (Double)cmd.Parameters["@fCGST"].Value;
                
                if (fCGST == 0)
                {
                    cgst.Text = "";
                }
                else
                {
                    cgst.Text = fCGST.ToString();
                }

                Double fSGST = (Double)cmd.Parameters["@fSGST"].Value;
                if (fSGST == 0)
                {
                    sgst.Text = "";
                }
                else
                {
                    sgst.Text = fSGST.ToString();
                }

                Double fIGST = (Double)cmd.Parameters["@fIGST"].Value;
                if (fIGST == 0)
                {
                    igst.Text = "";
                }
                else
                {
                    igst.Text = fIGST.ToString();
                }
                
                Double fCESS = (Double)cmd.Parameters["@fCESS"].Value;
                if (fCESS == 0)
                {
                    cess.Text = "";
                }
                else
                {
                    cess.Text = fCESS.ToString();
                }

                Double ftax1 = (Double)cmd.Parameters["@ftax1"].Value;
                if (ftax1 == 0)
                {
                    tax1.Text = "";
                }
                else
                {
                    tax1.Text = ftax1.ToString();
                }

                Double ftax2 = (Double)cmd.Parameters["@ftax2"].Value;
                
                if (ftax2 == 0)
                {
                    tax2.Text = "";
                }
                else
                {
                    tax2.Text = ftax2.ToString();
                }
                
                

                Double ftax3 = (Double)cmd.Parameters["@ftax3"].Value;
                
                if (ftax3 == 0)
                {
                    tax3.Text = "";
                }
                else
                {
                    tax3.Text = ftax3.ToString();
                }
                
                

                Double ftax4 = (Double)cmd.Parameters["@ftax4"].Value;
                
                if (ftax4 == 0)
                {
                    tax4.Text = "";
                }
                else
                {
                    tax4.Text = ftax4.ToString();
                }
                
                

                Double ftax5 = (Double)cmd.Parameters["@ftax5"].Value;
                
                if (ftax5 == 0)
                {
                    tax5.Text = "";
                }
                else
                {
                    tax5.Text = ftax5.ToString();
                }
                
                

                Double ftax6 = (Double)cmd.Parameters["@ftax6"].Value;
                if (ftax6 == 0)
                {
                    tax6.Text = "";
                }
                else
                {
                    tax6.Text = ftax6.ToString();
                }
                

                Double ftax7 = (Double)cmd.Parameters["@ftax7"].Value;
                if (ftax7 == 0)
                {
                    tax7.Text = "";
                }
                else
                {
                    tax7.Text = ftax7.ToString();
                }
                

                Double ftax8 = (Double)cmd.Parameters["@ftax8"].Value;
                if (ftax8 == 0)
                {
                    tax8.Text = "";
                }
                else
                {
                    tax8.Text = ftax8.ToString();
                }
                

                Double ftax9 = (Double)cmd.Parameters["@ftax9"].Value;
                if (ftax9 == 0)
                {
                    tax9.Text = "";
                }
                else
                {
                    tax9.Text = ftax9.ToString();
                }
                

                Double ftax10 = (Double)cmd.Parameters["@ftax10"].Value;
                if (ftax10 == 0)
                {
                    tax10.Text = "";
                }
                else
                {
                    tax10.Text = ftax10.ToString();
                }
                

                int ftaxvoucher = (int)cmd.Parameters["@ftaxvoucher"].Value;
                taxvoucher.SelectedIndex = ftaxvoucher;
                
                int fstatus = (int)cmd.Parameters["@fstatus"].Value;

                if (fstatus == 0)
                {
                    status.Checked = false;

                }
                else
                {
                    status.Checked = true;
                }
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


        public bool UpdateTaxMaster(int masid, int seqid, String name, String code, int grpid, String printname, String tamilname, int taxtype, Double cgst, Double sgst, Double igst, Double cess, Double tax1, Double tax2, Double tax3, Double tax4, Double tax5, Double tax6, Double tax7, Double tax8, Double tax9, Double tax10, int taxvoucher, int user, int status)
        {
            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateTaxMaster]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fprintname", printname);
                cmd.Parameters.AddWithValue("@ftamilname", tamilname);
                cmd.Parameters.AddWithValue("@ftaxtype", taxtype);
                cmd.Parameters.AddWithValue("@fCGST", cgst);
                cmd.Parameters.AddWithValue("@fSGST", sgst);
                cmd.Parameters.AddWithValue("@fIGST", igst);
                cmd.Parameters.AddWithValue("@fCESS", cess);
                cmd.Parameters.AddWithValue("@ftax1", tax1);
                cmd.Parameters.AddWithValue("@ftax2", tax2);
                cmd.Parameters.AddWithValue("@ftax3", tax3);
                cmd.Parameters.AddWithValue("@ftax4", tax4);
                cmd.Parameters.AddWithValue("@ftax5", tax5);
                cmd.Parameters.AddWithValue("@ftax6", tax6);
                cmd.Parameters.AddWithValue("@ftax7", tax7);
                cmd.Parameters.AddWithValue("@ftax8", tax8);
                cmd.Parameters.AddWithValue("@ftax9", tax9);
                cmd.Parameters.AddWithValue("@ftax10", tax10);
                cmd.Parameters.AddWithValue("@ftaxvoucher", taxvoucher);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);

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

        public bool DeleteTaxMaster(int mid)
        {
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_taxmaster where fmasterid=" + mid + "";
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


        public int InsertUnitsMaster(int seqid, String name, String code, Double decimalpoints, int user, int status)
        {
            int id = 0;
            try
            {
                //insert data in table
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertUnitsMaster]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fdecimalpoints", decimalpoints);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@fcreationdt", currdt);
                cmd.Parameters.AddWithValue("@fcreationtime", currdt);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);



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

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Not Saved, Try Again", "Manishee - Units Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return 0;
            }
        }



        public int LoadUnitsMaster(DataGridView dgv)
        {
            try
            {
                //load data grid view
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_unitsmaster where Id<>0 order by Name", con);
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



        public bool GetUnitsMasterFields(int mid,TextBox masid,TextBox name,TextBox code,TextBox decimalpoints,CheckBox status)
        {
            try
            {
                //get data in table
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetUnitsMasterFields]";
                cmd.Parameters.AddWithValue("@fmasid", mid);


                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fcode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fdecimalpoints", SqlDbType.Float);
                cmd.Parameters["@fdecimalpoints"].Direction = ParameterDirection.Output;

               
                cmd.Parameters.Add("@fstatus", SqlDbType.Int);
                cmd.Parameters["@fstatus"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();




                String fname = (string)cmd.Parameters["@fname"].Value;
                name.Text = fname;

                String fcode = (string)cmd.Parameters["@fcode"].Value;
                code.Text = fcode;

                Double fdecimalpoints = (Double)cmd.Parameters["@fdecimalpoints"].Value;
                decimalpoints.Text = fdecimalpoints.ToString();

                int fstatus = (int)cmd.Parameters["@fstatus"].Value;

                if (fstatus == 0)
                {
                    status.Checked = false;

                }
                else
                {
                    status.Checked = true;
                }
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


        public bool UpdateUnitsMaster(int masid, int seqid, String name, String code, Double decimalpoints, int user, int status)
        {
            try
            {
                //update data in table
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateUnitsMaster]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fdecimalpoints", decimalpoints);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);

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



        public bool DeleteUnitsMaster(int mid)
        {
            //delete data in unitsmaster table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_unitsmaster where fmasterid=" + mid + "";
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



        public int InsertProductPriceBookMaster(int seqid, String name, String code, int grpid, String printname, Double sellingrate1, Double sellingrate2, Double sellingrate3, Double sellingrate4, Double sellingrate5, int isgrp, int user, int status)
        {
            int id = 0;
            try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertProductPriceBook]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fprintname", printname);
                cmd.Parameters.AddWithValue("@fsellingrate1", sellingrate1);
                cmd.Parameters.AddWithValue("@fsellingrate2", sellingrate2);
                cmd.Parameters.AddWithValue("@fsellingrate3", sellingrate3);
                cmd.Parameters.AddWithValue("@fsellingrate4", sellingrate4);
                cmd.Parameters.AddWithValue("@fsellingrate5", sellingrate5);
                cmd.Parameters.AddWithValue("@fIsGrp", isgrp);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@fcreationdt", currdt);
                cmd.Parameters.AddWithValue("@fcreationtime", currdt);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);
                cmd.Parameters.AddWithValue("@fuserc", user);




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
                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Not Saved, Try Again", "Manishee - Product Price Book", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return 0;
            }



        }



        public int LoadProductPriceBook(DataGridView dgv)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlDataAdapter da = new SqlDataAdapter("select * from flview_productpricebook where Id<>0 order by Name", con);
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



        public bool GetProductPriceBookMasterFields(int mid, TextBox masid, TextBox name, TextBox code, TextBox printname, TextBox sellingrate1, TextBox sellingrate2, TextBox sellingrate3, TextBox sellingrate4, TextBox sellingrate5, CheckBox status)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetProductPriceBookFields]";
                cmd.Parameters.AddWithValue("@fmasid", mid);


                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fcode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fprintname", SqlDbType.VarChar, 2000);
                cmd.Parameters["@fprintname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsellingrate1", SqlDbType.Float);
                cmd.Parameters["@fsellingrate1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsellingrate2", SqlDbType.Float);
                cmd.Parameters["@fsellingrate2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsellingrate3", SqlDbType.Float);
                cmd.Parameters["@fsellingrate3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsellingrate4", SqlDbType.Float);
                cmd.Parameters["@fsellingrate4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsellingrate5", SqlDbType.Float);
                cmd.Parameters["@fsellingrate5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstatus", SqlDbType.Int);
                cmd.Parameters["@fstatus"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();




                String fname = (string)cmd.Parameters["@fname"].Value;
                name.Text = fname;

                String fcode = (string)cmd.Parameters["@fcode"].Value;
                code.Text = fcode;

                String fprintname = (string)cmd.Parameters["@fprintname"].Value;
                printname.Text = fprintname;

                Double fsellingrate1 = (Double)cmd.Parameters["@fsellingrate1"].Value;
                sellingrate1.Text = fsellingrate1.ToString();

                Double fsellingrate2 = (Double)cmd.Parameters["@fsellingrate2"].Value;
                sellingrate2.Text = fsellingrate2.ToString();

                Double fsellingrate3 = (Double)cmd.Parameters["@fsellingrate3"].Value;
                sellingrate3.Text = fsellingrate3.ToString();

                Double fsellingrate4 = (Double)cmd.Parameters["@fsellingrate4"].Value;
                sellingrate4.Text = fsellingrate4.ToString();

                Double fsellingrate5 = (Double)cmd.Parameters["@fsellingrate5"].Value;
                sellingrate5.Text = fsellingrate5.ToString();

                int fstatus = (int)cmd.Parameters["@fstatus"].Value;

                if (fstatus == 0)
                {
                    status.Checked = false;

                }
                else
                {
                    status.Checked = true;
                }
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


        public bool UpdateProductPriceBookMaster(int masid, int seqid, String name, String code, int grpid, String printname, Double sellingrate1, Double sellingrate2, Double sellingrate3, Double sellingrate4, Double sellingrate5, int isgrp, int user, int status)
        {
            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateProductPriceBook]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fprintname", printname);
                cmd.Parameters.AddWithValue("@fsellingrate1", sellingrate1);
                cmd.Parameters.AddWithValue("@fsellingrate2", sellingrate2);
                cmd.Parameters.AddWithValue("@fsellingrate3", sellingrate3);
                cmd.Parameters.AddWithValue("@fsellingrate4", sellingrate4);
                cmd.Parameters.AddWithValue("@fsellingrate5", sellingrate5);
                cmd.Parameters.AddWithValue("@fIsGrp", isgrp);
                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);
                cmd.Parameters.AddWithValue("@fuserc", user);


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

        public bool DeleteProductPriceBookMaster(int mid)
        {
            //delete data 
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_productpricebook where fmasterid=" + mid + "";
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



        public bool InsertUserDashboard(int masid, int dashbview, int userallowtyp)
        {
            try
            {
                

                String sqlqry = "";

                con = connget.Getcompanyconnection();


                sqlqry = @"if not exists(select fuserid from fl_userdashboard where fuserid in(" + masid + ")) Begin if exists(select fmasterid from fl_user where fmasterid in(" + masid + ")) Begin Insert into fl_userdashboard(fuserid,fdashboard,fuserallow)values(" + masid + "," + dashbview + "," + userallowtyp + ") end end else Begin update fl_userdashboard set fdashboard=" + dashbview + ",fuserallow=" + userallowtyp + " where fuserid in(" + masid + ") end";


                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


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


        


        public bool GetUserDashBoardDetails(int mid, CheckBox chkdasboard)
        {
            try
            {
                con = connget.Getcompanyconnection();

                String query = "";

                query = @"select fdashboard,fuserallow from fl_userdashboard where fuserid=" + mid + "";


                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int dhboaedresult = reader.GetInt32(0);
                        int userallresult = reader.GetInt32(1);

                        if (dhboaedresult == 0)
                        {
                            chkdasboard.Checked = false;
                        }
                        else
                        {
                            chkdasboard.Checked = true;
                        }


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
        }


        public bool DeleteUserDashboard(int mid)
        {
            //delete the data in table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_userdashboard where fuserid=" + mid + "";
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
