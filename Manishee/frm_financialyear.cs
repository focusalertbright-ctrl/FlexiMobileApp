using System;

using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Specialized;
using System.Data.OleDb;
using System.Globalization;
using System.Threading;

namespace Manishee
{
    public partial class frm_financialyear : Form
    {
        public static frm_financialyear instance;
        public TextBox fnameload;
        Connection connget = new Connection();
        public SqlConnection con;

        public SqlCommand cmd;

        ISaveFinancialYear isavf = new FinanceMasterClass();

        ICommonFunctions icomon = new CommonFunctionClass();

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");

         public String varname = "";
         public String varcode = "";
         public DateTime varfrmdt;
         public DateTime vartodt;
         public DateTime varcreatdt;
         public DateTime varlastedit;
        

        



        public frm_financialyear(String mid,String seqid)
        {
            InitializeComponent();

            instance=this;

            txt_mid.Text = mid;

            txt_seqid.Text = seqid;

            
            
        }

       

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Fianacial Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {

                    frm_financesearch.instance.fnamelaod.Text = txt_financyrname.Text.Trim();
                    this.Close();

                    return true;
                }
            }
            return base.ProcessDialogKey(keyData);
        }

        //protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        //{
        //    if ((keyData == Keys.Enter))
        //    {
        //        SendKeys.Send("{Tab}");
        //        return true;
        //    }
        //    //for the rest of the keys, proceed as normal
        //    return base.ProcessCmdKey(ref msg, keyData);
        //}

        private void frm_financialyear_Load(object sender, EventArgs e)
        {

            KeyPreview = true;

           

            if (txt_mid .Text=="")
            {
            SetFinancialYear();
            }

            else
            {
                String fmid = txt_mid.Text;

                int ffmid = int.Parse(fmid);


                GetDetailsFinanceyear(ffmid);

              //  int i = isavf.GetDetails(txt_financyrname, txt_finyr, dt_frmdt.Value ,dt_todt .Value ,ffmid  );

                

              





            //    MessageBox.Show("Return" + i);

            }
           

            
        }

         public int GetDetailsFinanceyear(int mid)
                {
                    

                    try
                    {
                        con = connget.Getcompanyconnection();

                        SqlCommand command = new SqlCommand("select fname,fcode,fstdate,fenddt,fcreationtime,flastedittime from fl_finacialyear where fmasterid=" + mid + "", con);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                varname = reader.GetString(0);
                                varcode = reader.GetString(1);
                                varfrmdt = reader.GetDateTime(2);
                                vartodt = reader.GetDateTime(3);
                                varcreatdt = reader.GetDateTime(4);
                                varlastedit = reader.GetDateTime(5);

                                con.Close();

                                txt_financyrname.Text = varname;
                                txt_finyr.Text = varcode;
                                dt_frmdt.Value = varfrmdt;
                                dt_todt.Value = vartodt;

                                lbl_createdon.Text = "Created On : " + varcreatdt.ToString() +"";

                                lbl_lastediton.Text = "Last Edited On : " + varlastedit.ToString() + ""; 



                                return 1;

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

            

        private void SetFinancialYear()
        {

            String fromdt = dt_frmdt.Text;
                                 
            String getmonth = fromdt.Substring(3, 2);

            int mon = int.Parse(getmonth);

            String getyr = fromdt.Substring(6, 4);

            int yr = int.Parse(getyr);

           

            int arrivyr = 0;

            if (mon > 3)
            {
                arrivyr = yr;

            }

            else if (mon < 4)
            {

                arrivyr = yr - 1;
            }


            String strarrvyr = arrivyr.ToString();

            String arrivfrmdate = "01/04/" + strarrvyr + "";



            DateTime ct = icomon.ConvertManisheeDateFormat(arrivfrmdate);

            dt_frmdt.Value = ct;

            DateTime future = ct.AddMonths(12).AddDays(-1);

            dt_todt.Value = future;

            String finname = "(" + dt_frmdt.Text + ") - (" + dt_todt.Text + ")";

            txt_financyrname.Text = finname;

            txt_finyr.Text = getyr;

          

        }

        private void addmonths()
        {
            DateTime ct = dt_frmdt.Value;

            DateTime future = ct.AddMonths(12).AddDays(-1);

            dt_todt.Value = future;

            String finname = "(" + dt_frmdt.Text + ") - (" + dt_todt.Text + ")";

            txt_financyrname.Text = finname;

            String getyr = dt_frmdt.Text.Substring(6, 4);

            txt_finyr.Text = getyr;

        }

        private void Clear()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is TextBox)
                        (control as TextBox).Clear();
                    else
                        func(control.Controls);
            };

            func(Controls);

          //  SetFinancialYear();


        }
        private void btn_testconnection_Click(object sender, EventArgs e)
        {


            if(txt_financyrname .Text.Trim () =="")
            {
                MessageBox.Show("Financial Year Name Cannot be Empty !!!!!", "Manishee - Finiancial Year");

                txt_financyrname.Focus();

                return;

            }

            if (txt_finyr .Text.Trim ()  == "")
            {
                MessageBox.Show("Financial Year Cannot be Empty !!!!!", "Manishee - Finiancial Year");

                txt_finyr.Focus();

                return;

            }

            int masid = 0;
            try
            {

                masid = int.Parse(txt_mid.Text);
            }

            catch
            {
                masid =0;
                
            }

            int seqid = 0;
            try
            {

                seqid = int.Parse(txt_seqid.Text);
            }

            catch
            {
                seqid = 0;

            }

           // MessageBox.Show("" + masid);

            String chkdup = isavf.CheckDuplicate(txt_financyrname.Text.Trim(), masid);

            if (chkdup == "Y")
            {
                MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - Finiancial Year");

                dt_frmdt.Focus();

                return;
            }

            String chkdupcode = isavf.CheckDuplicateCode(txt_finyr.Text.Trim(), masid);

            if (chkdupcode == "Y")
            {
                MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Finiancial Year");

                dt_frmdt.Focus();

                return;
            }



            if (masid  == 0)
            {


                

                int savefin = 0;

                DateTime currdt = DateTime.Now;

                savefin = isavf.SaveFinancialYear(txt_financyrname.Text.Trim(), txt_finyr.Text.Trim (), 1, dt_frmdt.Value, dt_todt.Value, 1, 1, 1, currdt, currdt, currdt, currdt);


                if (savefin > 0)
                {
                    mfrm.ShowDialog();

                    frm_financesearch.instance.fnamelaod.Text = txt_financyrname.Text.Trim();

                    Clear();

                    dt_frmdt.Focus();

                }

                else
                {
                                      
                    MessageBox.Show("Enrty Not Saved", "Manishee - Financial Year");
                    return;
                }

            }

            else if (masid >0)
            {
                bool updatefin = false;

                DateTime upcurrdt = DateTime.Now;

              

                updatefin = isavf.UpdateFinancialYear(masid, seqid, txt_financyrname.Text.Trim(), txt_finyr.Text.Trim (), 1, dt_frmdt.Value, dt_todt.Value, 1, 1, 1, upcurrdt, upcurrdt);
             
                if (updatefin == true )
                {
                                    
                mfrmu.ShowDialog();
                
                this.Close();

                frm_financesearch.instance.fnamelaod.Text = txt_financyrname .Text .Trim ();

                //frm_financesearch.instance.SearchDatagridview(0,name);

                return;
                 
                }

                else
                {
                    MessageBox.Show("Entry Not Updated", "Manishee - Financial Year");
                    return;

                }
                
            }
            
            //     con = connget.Getcompanyconnection();

            

       //   //  SqlConnection con = new SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\Database.mdf;Integrated Security=True;User Instance=True");  
       // SqlCommand cmd = new SqlCommand();
       // cmd.Connection = con; 
       // cmd.CommandType = CommandType.StoredProcedure;
       // cmd.CommandText = "[dbo].[InsertFinacialyear]";
       // cmd.Parameters.AddWithValue("@fmasid", 1);
       // cmd.Parameters.AddWithValue("@fseqid", 1);
       // cmd.Parameters.AddWithValue("@fname", txt_financyrname .Text );
       // cmd.Parameters.AddWithValue("@fcode", txt_finyr .Text );
       // cmd.Parameters.AddWithValue("@fgrpid", 1);
       // cmd.Parameters.AddWithValue("@fstdate", dt_frmdt .Value );
       // cmd.Parameters.AddWithValue("@fenddt", dt_todt .Value );
       // cmd.Parameters.AddWithValue("@fopenended", 1);
       // cmd.Parameters.AddWithValue("@fuser", 1);
       // cmd.Parameters.AddWithValue("@fstatus", 1);
       // cmd.Parameters.AddWithValue("@fcreationdt", dt_frmdt .Value );
       // cmd.Parameters.AddWithValue("@fcreationtime", dt_frmdt.Value);
       // cmd.Parameters.AddWithValue("@flasteditdt", dt_frmdt.Value);
       // cmd.Parameters.AddWithValue("@flastedittime", dt_frmdt.Value);


       

       // cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
       // cmd.Parameters["@fmasterid"].Direction = ParameterDirection.Output;

       // SqlParameter returnParameter = cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
       // returnParameter.Direction = ParameterDirection.ReturnValue;
     
       //// int k = cmd.ExecuteNonQuery();

       // object k = cmd.ExecuteScalar();

       // int Count = (k == null ? -1 : Convert.ToInt32(k.ToString()));
        
       // //  int message = (int)cmd.Parameters["@fmasterid"].Value;

       // int id = (int)returnParameter.Value;

       // MessageBox.Show("" + id);

         
       // con.Close();

       
            

        }

        private void dt_frmdt_Leave(object sender, EventArgs e)
        {
            addmonths();

          

        }

        private void btn_testconnection_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_testconnection_Click(this, new EventArgs());
            }
        }

        private void dt_frmdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void dt_todt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void but_close_Click(object sender, EventArgs e)
        {
            

                              
        }

        private void btn_modify_Click(object sender, EventArgs e)
        {
            
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_financialyear_Shown(object sender, EventArgs e)
        {
            dt_frmdt.Focus();
        }

        private void frm_financialyear_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {

        }

        private void btn_new_Click(object sender, EventArgs e)
        {

           
        }

        private void pnl_head_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnl_body_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lbl_createdon_Click(object sender, EventArgs e)
        {

        }

        


    }
}
