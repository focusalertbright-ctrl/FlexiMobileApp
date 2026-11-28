using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Configuration;



namespace Manishee
{
    public partial class frm_costcenter_master : Form
    {
        public static frm_costcenter_master instance;
        public TextBox refname;
        ICommonFunctions icomon = new CommonFunctionClass();
       // IAccountMaster iaccmas = new AccountMasterClass();
        ICostcenterMaster iccm = new CostcenterMasterClass();
      //  List<fl_customermastersetting> Setting;

        String master_storeprocexistname = "CostcentermasterExists";
        String master_storeprocexistcode = "CostcentermasterExistsCode";
        String master_mastersettings = "fl_costcentermastersettings";
        String master_table = "fl_costcentermaster";
        String master_tableheader = "fl_costcenterheader";
        String master_tablecustom = "fl_costcentermastercustom";
        String master_tableattach = "fl_costcentermasterAttach";
        String master_view = "flview_costcentermaster";
        String master_masterproperty = "fl_customerpropertyy";
        String master_groupview = "flview_costcentergroupsearch";
        String master_search = "CostcenterSearch";

        String grpval = "";
        String accounttype = "";
        String addtypechk = "";
        String fromtreef = "";
        String title = "";
        String fcustom1 = "";
        String fcustom2 = "";
        String fcustom3 = "";
        String fcustom4 = "";
        String fcustom5 = "";
        String fcustom6 = "";
        String fcustom7 = "";
        String fcustom8 = "";
        String fcustom9 = "";
        String fcustom10 = "";
        String custstring = "";
        String custset = "";

        String refername = "";
        String refphone = "";

        int acctype = 0;
        int user = 0;
        int grpmid = 0;
        int grpacctype = 0;
        int acctypemid = 0;
        int creddays = 0;
        
        int isgrp = 0;
        int defacc = 0;
        int status = 0;
        int custsource = 0;
        int area = 0;
        int seqid = 0;
        int masid = 0;
        int taxpayer = 0;
        int businesstype = 0;
        int shipto = 0;

        int city = 0; 
        int state = 0; 
        int country = 0;

        int payterms = 0;
        int costcenter = 0;
        Double budget = 0;
        Double limit = 0;
        bool namechk = false;
        bool codechk = false;

        //
        int saveflag = 0;
        int editflag = 0;
        //


        //List<fl_customermaster> Custmas;
        //List<fl_customerheader> Custheader;
        //List<fl_customermastercustom> Custcustom;
        //List<fl_customermasterAttach> Custattach;

       // frm_accountsearch tabledetail = new frm_accountsearch();


        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");

        
        public frm_costcenter_master()
        {
            InitializeComponent();

            instance = this;

            KeyPreview = true;


            refname = txt_Account_Name;
            
        }

      
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                  DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Costcenter Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                  if (dialogResult == DialogResult.Yes)
                  {



                      this.Close();

                      return true;

                  }


            }

            if ((keyData == Keys.Enter))
            {
                SendKeys.Send("{Tab}");
                return true;
            }
            //for the rest of the keys, proceed as normal
          

            return base.ProcessDialogKey(keyData);
        }
      

        private void FormTest_Load(object sender, EventArgs e)
        {
            //
            try
            {
                if (frm_accountsearch.instance.transuser == "1")
                {
                    saveflag = 1;
                    editflag = 1;
                }
                else
                {

                    
                    string bn = "";

                    bn = frm_main.instance.lbl_rights.Text;
                    string[] separators = { ";" };
                    String[] strlist = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    int a = strlist.Count();



                    for (int i = 0; i < a; i++)
                    {


                        if (strlist[i] == "Costcenter Master,add")
                        {
                            saveflag = 1;


                        }
                        else if (strlist[i] == "Costcenter Master,edit")
                        {
                            editflag = 1;
                        }


                    }

                }

                
            }
            catch
            {

            }

            //

            try
            {
                if (frm_accountsearch.instance.transfrmtree == "1")
                {
                    txt_mid.Text = frm_accountsearch.instance.transmid;

                    if ((txt_mid.Text == "") && (frm_accountsearch.instance.cmbvarflg == ""))
                    {
                        Clear();
                    }

                    txt_grpval.Text = frm_accountsearch.instance.transgrpid;
                    grpval = txt_grpval.Text;

                    txt_acctype.Text = frm_accountsearch.instance.transacctype;
                    accounttype = txt_acctype.Text;

                    txt_addtype.Text = frm_accountsearch.instance.transaddtype;
                    addtypechk = txt_addtype.Text;

                    txt_frmtree.Text = frm_accountsearch.instance.transfrmtree;
                    fromtreef = txt_frmtree.Text;

                    

                    txt_seqid.Text = frm_accountsearch.instance.transseqid;

                    txt_defacc.Text = frm_accountsearch.instance.transDefaultacc;

                    txt_user.Text = frm_accountsearch.instance.transuser;
                }

                else
                {
                    grpval = txt_grpval.Text;
                    accounttype = txt_acctype.Text;
                    addtypechk = txt_addtype.Text;
                    fromtreef = txt_frmtree.Text;
                }

                
            }
            catch { }

           


            icomon.LoadCity(cmb_city);
            icomon.LoadState(cmb_state);
            icomon.LoadCountry(cmb_country);
            icomon.Loadaccountgroup(cmb_group, master_groupview,master_search);
           // int srch=iaccmas.AccountSearch();

            try
            {

                cmb_country.SelectedIndex = 1;

            }
            catch { }



            if (grpval != "")
            {

                try
                {

                    cmb_group.SelectedValue = grpval;
                }
                catch { }
            }


            


         String ipstr = iccm.GetSettings();


       // String srch = "";
        String srch = icomon.Settingvalue(ipstr,"fcustomer=");
    //   String fset2 = "";

       
      String fset2 = icomon.Settingvalue(ipstr, "fset2=");

       //String chkconnstr = "";

       //chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
       //ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);
       ////  String tab = from E in manisheedb.fl_customerproperties where E.fmasterid == 27 select E.fsortgroup;

       ////  var result = from row in Setting.AsEnumerable() where row.fmasterid==27;

       //Setting = manisheedb.fl_customermastersettings.ToList();

       //int midd = 0;


       //var q = from c in manisheedb.GetTable<fl_customermastersetting>()
       //        where c.fmasterid == midd
       //        select new
       //        {
       //            c.fcustomer,
       //            c.fset2,
       //            c.fTitle
       //        };

       //foreach (var item in q)
       //{
       //    srch = item.fcustomer.ToString();
       //    fset2 = item.fset2.ToString();
       //    custset = item.fTitle;

       //}







            if (fset2 == "1")
            {
                lbl_tamilname.Visible = true;
                txt_tamilname.Visible = true;

            }



            /*try
            {

                //iaccmas.HideColumnForGroup(cmb_type_of_taxpayer, cmb_business_type, mul_txt_address, txt_gstin, txt_pan, cmb_city, cmb_state, cmb_country, txt_pin, txt_extn, txt_phone, txt_countrycode, txt_mobile, txt_email, txt_limit, cmb_payterms, txt_credit_days,addtypechk);
                
            }
            catch { }*/
           


          //  String custset = iaccmas.GetAccountTitle();

            custset ="";

            if (custset .Trim ()!="")
            {

                btn_nexttab.Visible = true ;
                btn_prevtab.Visible = true ;
                btn_next.Visible = true;
                         
                               

            }

            String cvisiblechk = icomon.GetCustomization(tab_custom);
            String visiblchk = icomon.GetAttachmentCustomization(tab_attachments);

            if (cvisiblechk == "Yes")
            {

                tab_custom.Text = "Custom";
            }

            else
            {
                tab_custom.Text = "";

            }

            if (visiblchk == "Yes")
            {

                tab_attachments.Text = "Attachment";

                btn_prev.Visible = true;
            }

            else
            {
                tab_attachments.Text = "";

            }

            int mid = 0;

            try
            {
                mid = int.Parse(txt_mid .Text);
               
            }
            catch (Exception E)
            {
                mid =0;
            }

            lbl_createdon.Text = "";
            lbl_lastediton.Text = ""; 
            lbl_user.Text = "";



            if (mid!=0)
            {
                try
                {

                    bool accchk = iccm.GetCostcenterFields(mid, txt_mid, txt_seqid, txt_Account_Name, txt_Account_Code, cmb_group, txt_Print_Discription, txt_countrycode, txt_mobile, txt_extn, txt_phone, txt_email, mul_txt_address,txt_budget, txt_pin, cmb_city, cmb_state, cmb_country, txt_gstin, txt_pan, txt_tamilname, txt_defacc, chk_active, lbl_createdon, lbl_lastediton, lbl_user);

                    GetCustomData(mid);

                    GetImageData(mid);

                
                }
                catch { }
            }
            

                           

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {


            

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txt_Account_Name_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_Account_Code_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_Print_Discription_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_account_type_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_business_type_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_type_of_taxpayer_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void mul_txt_address_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        private void txt_gstin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_pan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_city_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_state_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_country_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_pin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_mobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_email_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_limit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_credit_days_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_payterms_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void frm_account_master_Shown(object sender, EventArgs e)
        {
            txt_Account_Name.Focus();
        }

        private void comboBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void chk_active_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_pin_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmb_city_SelectedIndexChanged(object sender, EventArgs e)
        {
           /* if (cmb_city.SelectedValue == null)
            {
                MessageBox.Show("Select City");

                return;
            }*/


            try
            {

                String city = cmb_city.SelectedValue.ToString();

                int stat = icomon.GetStateUsingCity(city);
                cmb_state.SelectedValue = stat;
            }
            catch { }
        }

        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lbl_country_Click(object sender, EventArgs e)
        {

        }

        private void cmb_country_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void lbl_city_Click(object sender, EventArgs e)
        {

        }

        private void lbl_limit_Click(object sender, EventArgs e)
        {

        }

        private void txt_limit_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void lbl_pan_Click(object sender, EventArgs e)
        {

        }

        private void lbl_gstin_Click(object sender, EventArgs e)
        {

        }

        private void lbl_add_Click(object sender, EventArgs e)
        {

        }

        private void lbl_taxpayertype_Click(object sender, EventArgs e)
        {

        }

        private void lbl_acctype_Click(object sender, EventArgs e)
        {

        }

        private void tab_main_Click(object sender, EventArgs e)
        {

        }

        private void GetImageData(int mid)
        {

            try
            {

                byte[] defimg = icomon.ImageToStream(pic_logo);


                for (int i = 0; i <= 4; i++)
                {
                    String colname = "";
                    String filedview = "";


                    colname = icomon.GetMasterCustomField("fimage" + (i + 1) + "Text", master_mastersettings);
                    filedview = icomon.GetMasterCustomField("fimage" + (i + 1) + "View", master_mastersettings);

                    if ((colname != "")) //07092023
                    {




                        if ("fimage1" == "fimage" + (i + 1) + "")
                        {
                            String tag = "0";
                            if ((filedview == "Mandatory") || (filedview == "ReadOnly and Mandatory"))
                            {
                                tag = "1";
                            }


                            icomon.GetImage(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]), "fimage1", master_tableattach, mid.ToString(), defimg);
                        }

                        if ("fimage2" == "fimage" + (i + 1) + "")
                        {

                            String tag = "0";
                            if ((filedview == "Mandatory") || (filedview == "ReadOnly and Mandatory"))
                            {
                                tag = "1";
                            }


                            icomon.GetImage(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]), "fimage2", master_tableattach, mid.ToString(), defimg);
                        }

                        if ("fimage3" == "fimage" + (i + 1) + "")
                        {

                            String tag = "0";
                            if ((filedview == "Mandatory") || (filedview == "ReadOnly and Mandatory"))
                            {
                                tag = "1";
                            }


                            icomon.GetImage(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]), "fimage3", master_tableattach, mid.ToString(), defimg);
                        }

                        if ("fimage4" == "fimage" + (i + 1) + "")
                        {

                            String tag = "0";
                            if ((filedview == "Mandatory") || (filedview == "ReadOnly and Mandatory"))
                            {
                                tag = "1";
                            }


                            icomon.GetImage(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]), "fimage4", master_tableattach, mid.ToString(), defimg);
                        }

                        if ("fimage5" == "fimage" + (i + 1) + "")
                        {

                            String tag = "0";
                            if ((filedview == "Mandatory") || (filedview == "ReadOnly and Mandatory"))
                            {
                                tag = "1";
                            }


                            icomon.GetImage(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]), "fimage5", master_tableattach, mid.ToString(), defimg);
                        }

                    }
                }

            }
            catch { }
        }
        private void GetCustomData(int mid)
        {
            try
            {

                String title = "";

                String accset = iccm.GetSettings();

                title = icomon.Settingvalue(accset, "fTitle=");



                if (title != "")
                {
                    for (int i = 0; i <= 9; i++)
                    {
                        String fcustview = "";
                        String fcolumn = "";
                        String dtype = "";
                        dtype = icomon.Settingvalue(accset, "fcustom" + (i + 1) + "dtype=");

                        fcustview = icomon.Settingvalue(accset, "fcustom" + (i + 1) + "View=");
                        fcolumn = icomon.Settingvalue(accset, "fcustom" + (i + 1) + "Text=");

                        if ((fcolumn != "")) //07092023
                        {


                            if (dtype == "Text")
                            {

                                TextBox txt = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);

                                String val = "";

                                val = icomon.GetExtraColumnData(mid, "fcustom" + (i + 1) + "", master_tablecustom);

                                txt.Text = val;

                            }


                            else if (dtype == "Decimal")
                            {

                                TextBox txt = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);

                                String val = "";

                                Double vall = 0;

                                val = icomon.GetExtraColumnData(mid, "fcustom" + (i + 1) + "", master_tablecustom);

                                try
                                {
                                    vall = Double.Parse(val);
                                }

                                catch (Exception E)
                                {
                                    vall = 0;
                                }


                                if (vall != 0)
                                {
                                    icomon.GetDecimal(vall.ToString(), txt, 1);


                                }

                                else
                                {
                                    txt.Text = "";
                                }

                            }


                            else if (dtype == "Number")
                            {
                                TextBox txt = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);
                                String val = "";

                                val = icomon.GetExtraColumnData(mid, "fcustom" + (i + 1) + "", master_tablecustom);

                                if ((val != "") && (val !="0"))
                                {

                                    txt.Text = val.ToString();
                                }

                                else
                                {
                                    txt.Text = "";
                                }
                            }


                            else if (dtype == "Multiline Text")
                            {
                                RichTextBox richtxt = ((RichTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);

                                String val = "";

                                val = icomon.GetExtraColumnData(mid, "fcustom" + (i + 1) + "", master_tablecustom);

                                richtxt.Text = val;
                            }


                            else if (dtype == "Combobox")
                            {

                                ComboBox cmb = ((ComboBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);

                                icomon.ListCustomCombobox(cmb, (i + 1), "1");


                                String val = "";

                                val = icomon.GetExtraColumnData(mid, "fcustom" + (i + 1) + "", master_tablecustom);

                                cmb.SelectedValue = val;

                                //  int c = cmb.Items.Count;
                            }



                            else if (dtype == "Date")
                            {

                                DateTimePicker dt = ((DateTimePicker)tab_custom.Controls["fcustom" + (i + 1) + ""]);

                                String val = "";

                                val = icomon.GetExtraColumnDataDate(mid, "fcustom" + (i + 1) + "", master_tablecustom);

                                if ((val == "") || (val == "01-01-1950") || (val == "01/01/1950") || (val == "01-01-1900") || (val == "01/01/1900"))
                                {
                                    dt.Value = DateTime.Now;
                                }

                                else
                                {
                                    DateTime dtt;
                                    dtt = icomon.ConvertManisheeDateFormat(val);

                                    dt.Value = dtt;


                                    // dt.Value = dtt;

                                    // dt.Text = val;
                                }


                            }

                            else if (dtype == "Masked Date")
                            {

                                MaskedTextBox mdt = ((MaskedTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);

                                String val = "";
                                //DateTime chkdt = DateTime.Parse("1950-01-01");
                                String dval = "";
                                string day = "";
                                string mon = "";
                                string yr = "";



                                val = icomon.GetExtraColumnDataDate(mid, "fcustom" + (i + 1) + "", master_tablecustom);



                                if ((val == "") || (val == "01-01-1950") || (val == "01/01/1950") || (val == "01-01-1900") || (val == "01/01/1900"))
                                {
                                    mdt.Text = "";
                                }

                                else
                                {
                                    val = val.Substring(0, 10);

                                    day = val.Substring(0, 2);
                                    mon = val.Substring(3, 2);
                                    yr = val.Substring(6, 4);

                                    dval = "" + day + "-" + mon + "-" + yr + "";

                                    mdt.Text = dval;
                                }

                            }

                        }

                        else if ((dtype == "Text") || (dtype == "Multiline Text"))
                        {

                        }

                        else if ((dtype == "Number") || (dtype == "Decimal") || (dtype == "Combobox"))
                        {

                        }

                        else if ((dtype == "Date") || (dtype == "Masked Date"))
                        {


                        }

                    }

                }

            }
            catch { }
        }

        private void Clear()
        {
            try
            {

                ClearTextbox();
                ClearCombobox();
                ClearRichTextbox();
                ClearDate();
                ClearMaskedDate();
                ClearPictureBox();
                LoadDefault(grpmid, acctype);
            }
            catch { }
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            byte[] fimag1 = icomon.ImageToStream(pic_logo);
            byte[] fimag2 = icomon.ImageToStream(pic_logo);
            byte[] fimag3 = icomon.ImageToStream(pic_logo);
            byte[] fimag4 = icomon.ImageToStream(pic_logo);
            byte[] fimag5 = icomon.ImageToStream(pic_logo);

            try
            {


                acctypemid = 0;
                grpacctype = 0;
                creddays = 0;
                isgrp = 0;
                defacc = 0;
                user = 0;
                status = 0;
                custsource = 0;
                area = 0;
                grpmid = 0;
                acctype = 0;
                taxpayer = 0;
                businesstype = 0;
                shipto = 0;
                payterms = 0;
                costcenter = 0;

                budget = 0;
                limit = 0;

                refername = "";
                refphone = "";

                fcustom1 = "";
                fcustom2 = "";
                fcustom3 = "";
                fcustom4 = "";
                fcustom5 = "";
                fcustom6 = "";
                fcustom7 = "";
                fcustom8 = "";
                fcustom9 = "";
                fcustom10 = "";
                custstring = "";

                city = 0;
                state = 0;
                country = 0;

                try
                {
                    creddays = 0;

                }

                catch (Exception E)
                {
                    creddays = 0;
                }

                try
                {
                    budget = Double.Parse(txt_budget.Text);
                }

                catch (Exception E)
                {
                    budget = 0;
                }

                try
                {
                    taxpayer = 0;
                }
                catch (Exception E)
                {
                    taxpayer = 0;
                }

                try
                {
                    businesstype = 0;
                }
                catch (Exception E)
                {
                    businesstype = 0;
                }

                try
                {
                    shipto = 0;
                }
                catch (Exception E)
                {
                    shipto = 0;
                }

                try
                {
                    payterms = 0;
                }
                catch (Exception E)
                {
                    payterms = 0;
                }
                try
                {
                    costcenter = 0;
                }
                catch (Exception E)
                {
                    costcenter = 0;
                }

                try
                {
                    limit = 0;
                }

                catch (Exception E)
                {
                    limit = 0;
                }

                try
                {
                    defacc = int.Parse(txt_defacc.Text);
                }

                catch (Exception E)
                {
                    defacc = 0;
                }

                try
                {
                    user = int.Parse(txt_user.Text);
                }

                catch (Exception E)
                {
                    user = 0;
                }



                if (chk_active.Checked == true)
                {
                    status = 1;
                }

                else
                {

                    status = 0;
                }


                
                try
                {
                    city = int.Parse(cmb_city.SelectedValue.ToString());
                    
                }
                catch
                {
                    city = 0;
                }
                
                try
                {
                    state = int.Parse(cmb_state.SelectedValue.ToString());
                }
                catch
                {
                    state = 0;
                }
                
                try
                {
                    country = int.Parse(cmb_country.SelectedValue.ToString());
                }
                catch
                {
                    country = 0;
                }



                masid = 0;
                try
                {

                    masid = int.Parse(txt_mid.Text);
                }

                catch
                {
                    masid = 0;

                }


                //
                if (masid == 0)
                {
                    //
                    if (saveflag == 0)
                    {
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                    //

                }
                else if (masid > 0)
                {
                    //
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                    //

                }

                //




                String minval = DateTime.Now.ToString();

                namechk = icomon.Textboxempty(txt_Account_Name.Text);


                if (namechk == true)
                {

                    MessageBox.Show("Enter Name", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txt_Account_Name.Focus();

                    return;

                }



                String chkdup = icomon.CheckDuplicate(txt_Account_Name.Text.Trim(), masid, master_storeprocexistname);

                if (chkdup == "Y")
                {
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - Finiancial Year");

                    return;
                }


                if (txt_Account_Code.Text.Trim() != "")
                {

                    codechk = icomon.Textboxempty(txt_Account_Code.Text);

                    if (codechk == true)
                    {

                        MessageBox.Show("Enter Code", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txt_Account_Code.Focus();

                        return;

                    }

                }

                if (txt_Account_Code.Text.Trim() != "")
                {

                    String chkdupcode = icomon.CheckDuplicateCode(txt_Account_Code.Text.Trim(), masid, master_storeprocexistcode);

                    if (chkdupcode == "Y")
                    {
                        MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Finiancial Year");

                        return;
                    }

                }
                if ((cmb_group.SelectedIndex < 1) && (cmb_group.Enabled == true))
                {
                    MessageBox.Show("Select Group", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_group.Focus();

                    return;
                }

                try
                {

                    grpmid = int.Parse(cmb_group.SelectedValue.ToString());
                }

                catch
                {
                    grpmid = 0;

                }

                try
                {

                    acctype = 0;
                }

                catch
                {
                    acctype = 0;

                }



                seqid = 0;

                if (txt_seqid.Text == "")
                {

                    seqid = icomon.GetSeqid(cmb_group.SelectedValue.ToString(), master_table);
                    seqid = seqid + 1;
                }

                else
                {

                    seqid = int.Parse(txt_seqid.Text);
                }

                try
                {

                    acctypemid = 0;
                }

                catch (Exception E)
                {
                    acctypemid = 0;
                    //MessageBox.Show("" + E);

                }

                try
                {

                    custsource = 0;
                }

                catch (Exception E)
                {
                    custsource = 0;


                }

                try
                {

                    area = 0;
                }

                catch (Exception E)
                {
                    area = 0;


                }




                try
                {
                    grpacctype = icomon.GetAccountTypeUsingID(cmb_group.SelectedValue.ToString(),master_table);

                     
                }

                catch { }







                if (addtypechk == "1")
                {
                    isgrp = 0;
                }

                else
                {
                    isgrp = 1;
                }



                String accset = iccm.GetSettings();

                title = icomon.Settingvalue(accset, "fTitle=");



                if (title != "")
                {
                    for (int i = 0; i <= 9; i++)
                    {
                        String fcustview = "";
                        String fcolumn = "";
                        String dtype = "";
                        dtype = icomon.Settingvalue(accset, "fcustom" + (i + 1) + "dtype=");

                        fcustview = icomon.Settingvalue(accset, "fcustom" + (i + 1) + "View=");
                        fcolumn = icomon.Settingvalue(accset, "fcustom" + (i + 1) + "Text=");

                        if (fcolumn != "") //07092023
                        {


                            if (dtype == "Text")
                            {
                                String val = "";
                                val = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).Text.ToString();
                                if ((fcustview == "Mandatory") || (fcustview == "ReadOnly and Mandatory"))
                                {

                                    if ((val == "") && (addtypechk == "1") && (acctype > 6) && (acctype < 10))
                                    {
                                        MessageBox.Show("Enter " + fcolumn + "", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        tab_master.SelectedTab = tab_custom;

                                        TextBox txt = (TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""];

                                        txt.Focus();


                                        return;


                                    }





                                }

                                custstring = "" + custstring + "fcustom" + (i + 1) + "=" + val + ",,";

                            }

                            else if (dtype == "Decimal")
                            {

                                String val = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).Text.ToString();
                                Double vall = 0;
                                try
                                {
                                    vall = Double.Parse(val);
                                }

                                catch (Exception E)
                                {
                                    vall = 0;
                                }

                                if ((fcustview == "Mandatory") || (fcustview == "ReadOnly and Mandatory"))
                                {
                                    if ((vall == 0) && (addtypechk == "1") && (acctype > 6) && (acctype < 10))
                                    {
                                        MessageBox.Show("Enter " + fcolumn + "", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        tab_master.SelectedTab = tab_custom;

                                        TextBox txt = (TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""];

                                        txt.Focus();


                                        return;

                                    }




                                }

                                val = vall.ToString();

                                custstring = "" + custstring + "fcustom" + (i + 1) + "=" + val + ",,";

                            }

                            else if (dtype == "Number")
                            {
                                int vall = 0;
                                String val = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).Text.ToString();

                                try
                                {
                                    vall = int.Parse(val);
                                }

                                catch (Exception E)
                                {
                                    vall = 0;
                                }

                                if ((fcustview == "Mandatory") || (fcustview == "ReadOnly and Mandatory"))
                                {
                                    if ((vall == 0) && (addtypechk == "1") && (acctype > 6) && (acctype < 10))
                                    {
                                        MessageBox.Show("Enter " + fcolumn + "", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        tab_master.SelectedTab = tab_custom;

                                        TextBox txt = (TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""];

                                        txt.Focus();


                                        return;

                                    }




                                }

                                custstring = "" + custstring + "fcustom" + (i + 1) + "=" + vall + ",,";
                            }


                            else if (dtype == "Multiline Text")
                            {
                                String val = ((RichTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).Text.ToString();

                                if ((fcustview == "Mandatory") || (fcustview == "ReadOnly and Mandatory"))
                                {
                                    if ((val == "") && (addtypechk == "1") && (acctype > 6) && (acctype < 10))
                                    {
                                        MessageBox.Show("Enter " + fcolumn + "", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        tab_master.SelectedTab = tab_custom;

                                        RichTextBox txt = (RichTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""];

                                        txt.Focus();


                                        return;


                                    }




                                }


                                custstring = "" + custstring + "fcustom" + (i + 1) + "=" + val + ",,";


                            }

                            else if (dtype == "Combobox")
                            {
                                String val = "";
                                try
                                {
                                    val = ((ComboBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).SelectedValue.ToString();

                                }

                                catch (Exception E)
                                {
                                    val = "0";
                                }

                                if ((fcustview == "Mandatory") || (fcustview == "ReadOnly and Mandatory"))
                                {
                                    if ((val == "0") && (addtypechk == "1") && (acctype > 6) && (acctype < 10))
                                    {
                                        MessageBox.Show("Select " + fcolumn + "", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        tab_master.SelectedTab = tab_custom;

                                        ComboBox txt = (ComboBox)tab_custom.Controls["fcustom" + (i + 1) + ""];

                                        txt.Focus();

                                        return;

                                    }



                                }

                                custstring = "" + custstring + "fcustom" + (i + 1) + "=" + val + ",,";
                            }

                            else if (dtype == "Date")
                            {
                                String val = "";

                                DateTime vall = ((DateTimePicker)tab_custom.Controls["fcustom" + (i + 1) + ""]).Value;


                                string day = "";
                                string mon = "";
                                string yr = "";

                                day = vall.Day.ToString();
                                mon = vall.Month.ToString();
                                yr = vall.Year.ToString();

                                val = "" + yr + "-" + mon + "-" + day + "";



                                // String vall = "";
                                // vall = val.Substring(0, 10);

                                //    val = val.Substring(0, 10);

                                //   custstring = "" + custstring + "fcustom" + (i + 1) + "=" + val + ",,";

                                custstring = "" + custstring + "fcustom" + (i + 1) + "=" + val + ",,";


                            }

                            else if (dtype == "Masked Date")
                            {
                                String val = "";

                                val = ((MaskedTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).Text;

                                MaskedTextBox vall = ((MaskedTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);

                                string day = "";
                                string mon = "";
                                string yr = "";

                                day = val.Substring(0, 2);

                                if ((fcustview == "Mandatory") || (fcustview == "ReadOnly and Mandatory"))
                                {
                                    if ((String.IsNullOrWhiteSpace(day)) && (addtypechk == "1") && (acctype > 6) && (acctype < 10))
                                    {
                                        MessageBox.Show("Enter " + fcolumn + "", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        tab_master.SelectedTab = tab_custom;

                                        vall.Focus();

                                        return;
                                    }

                                    else if ((addtypechk == "1") && (acctype > 6) && (acctype < 10))
                                    {
                                        mon = val.Substring(3, 2);
                                        yr = val.Substring(6, 4);
                                        val = "" + yr + "-" + mon + "-" + day + "";
                                    }

                                    else if (addtypechk == "0")
                                    {
                                        val = "1950-01-01";
                                    }

                                    else if ((addtypechk == "1") && ((acctype < 7) || (acctype > 9)))
                                    {
                                        val = "1950-01-01";
                                    }

                                }

                                else
                                {
                                    if (String.IsNullOrWhiteSpace(day))
                                    {
                                        val = "1950-01-01";
                                    }

                                    else
                                    {
                                        mon = val.Substring(3, 2);
                                        yr = val.Substring(6, 4);
                                        val = "" + yr + "-" + mon + "-" + day + "";
                                    }

                                }










                                // String vall = "";
                                // vall = val.Substring(0, 10);

                                //    val = val.Substring(0, 10);

                                //   custstring = "" + custstring + "fcustom" + (i + 1) + "=" + val + ",,";

                                custstring = "" + custstring + "fcustom" + (i + 1) + "=" + val + ",,";


                            }

                        }

                        else if ((dtype == "Text") || (dtype == "Multiline Text"))
                        {
                            custstring = "" + custstring + "fcustom" + (i + 1) + "=,,";
                        }

                        else if ((dtype == "Number") || (dtype == "Decimal") || (dtype == "Combobox"))
                        {
                            custstring = "" + custstring + "fcustom" + (i + 1) + "=0,,";
                        }

                        else if ((dtype == "Date") || (dtype == "Masked Date"))
                        {
                            String val = "";


                            custstring = "" + custstring + "fcustom" + (i + 1) + "=" + val + ",,";


                        }

                    }

                }

                // MessageBox.Show(custstring);



                fcustom1 = icomon.SettingvalueDouble(custstring, "fcustom1=");
                fcustom2 = icomon.SettingvalueDouble(custstring, "fcustom2=");
                fcustom3 = icomon.SettingvalueDouble(custstring, "fcustom3=");
                fcustom4 = icomon.SettingvalueDouble(custstring, "fcustom4=");
                fcustom5 = icomon.SettingvalueDouble(custstring, "fcustom5=");
                fcustom6 = icomon.SettingvalueDouble(custstring, "fcustom6=");
                fcustom7 = icomon.SettingvalueDouble(custstring, "fcustom7=");
                fcustom8 = icomon.SettingvalueDouble(custstring, "fcustom8=");
                fcustom9 = icomon.SettingvalueDouble(custstring, "fcustom9=");
                fcustom10 = icomon.SettingvalueDouble(custstring, "fcustom10=");


                //MessageBox.Show(fcustom6);

                //   DateTime s = ((DateTimePicker)tab_custom.Controls["fcustom1"]).Value;

                // MessageBox .Show ("" + s);



                


                for (int i = 0; i <= 4; i++)
                {
                    String colname = "";
                    String filedview = "";


                    colname = icomon.GetMasterCustomField("fimage" + (i + 1) + "Text", master_mastersettings);
                    filedview = icomon.GetMasterCustomField("fimage" + (i + 1) + "View", master_mastersettings);

                    if (colname != "") //07092023
                    {


                        if ((filedview == "ReadOnly and Mandatory") || (filedview == "Mandatory"))
                        {

                            String mcheck = ((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]).Tag.ToString();

                            if ((mcheck == "0") && (addtypechk == "1") && (acctype > 6) && (acctype < 10))
                            {
                                MessageBox.Show("" + colname + " Attachment Mandatory", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                tab_master.SelectedTab = tab_attachments;
                                return;

                            }

                        }

                        if ("fimage1" == "fimage" + (i + 1) + "")
                        {

                            fimag1 = icomon.ImageToStream(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]));
                        }

                        if ("fimage2" == "fimage" + (i + 1) + "")
                        {

                            fimag2 = icomon.ImageToStream(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]));
                        }

                        if ("fimage3" == "fimage" + (i + 1) + "")
                        {

                            fimag3 = icomon.ImageToStream(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]));
                        }

                        if ("fimage4" == "fimage" + (i + 1) + "")
                        {

                            fimag4 = icomon.ImageToStream(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]));
                        }

                        if ("fimage5" == "fimage" + (i + 1) + "")
                        {

                            fimag5 = icomon.ImageToStream(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]));
                        }

                    }
                }


            }
            catch { }
           


            //    byte[] s = icomon.ImageToStream(pic_logo);


            if (masid ==0)
            {
                

                //int savchk = iaccmas.InsertAccount(seqid, txt_Account_Name.Text.Trim(), txt_Account_Code.Text.Trim(), cmb_group.SelectedValue.ToString(), txt_Print_Discription.Text.Trim(),txt_countrycode.Text .Trim (), txt_mobile.Text.Trim(),txt_extn .Text .Trim (), txt_phone.Text.Trim(), txt_email.Text.Trim(), dt_dob.Value, dt_anniv .Value, mul_txt_address.Text.Trim(), area.ToString (), txt_pin.Text.Trim(), cmb_city.SelectedValue.ToString(), cmb_state.SelectedValue.ToString(), cmb_country.SelectedValue.ToString(), txt_gstin.Text.Trim(), txt_pan.Text.Trim(), cmb_type_of_taxpayer.SelectedValue.ToString(), cmb_business_type.SelectedValue.ToString(),cmb_shipto.SelectedValue .ToString (), txt_refername.Text.Trim(),txt_refphone.Text.Trim (), custsource.ToString(), creddays, limit, txt_tamilname.Text.Trim(), cmb_account_type.SelectedValue.ToString(), grpacctype.ToString(), isgrp, cmb_payterms.SelectedValue.ToString(), cmb_costcenter.SelectedValue.ToString(), defacc, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, user, status,fimag1,fimag2,fimag3,fimag4,fimag5);
                int savchk = iccm.InsertCostcenter(seqid, txt_Account_Name.Text.Trim(), txt_Account_Code.Text.Trim(), cmb_group.SelectedValue.ToString(), txt_Print_Discription.Text.Trim(), txt_countrycode.Text.Trim(), txt_mobile.Text.Trim(), txt_extn.Text.Trim(), txt_phone.Text.Trim(), txt_email.Text.Trim(), mul_txt_address.Text.Trim(), budget, area.ToString(), txt_pin.Text.Trim(), city.ToString(), state.ToString(), country.ToString(), txt_gstin.Text.Trim(), txt_pan.Text.Trim(), taxpayer.ToString(), businesstype.ToString(), shipto.ToString(), refername, refphone, custsource.ToString(), creddays, limit, txt_tamilname.Text.Trim(), acctype.ToString(), grpacctype.ToString(), isgrp, payterms.ToString(), costcenter.ToString(), defacc, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, user, status, fimag1, fimag2, fimag3, fimag4, fimag5);

                if (savchk>0 )
                {
                    bool updchk = icomon.UpdateAccountsSequence(seqid, savchk, master_table);

                    tab_master.SelectedTab = tab_main;

                    if(updchk==true )
                    {

                        int cnt = 0;

                        try
                        {

                            cnt = icomon.GetGroupCountForSorting(grpmid.ToString(), master_view);
                        }
                        catch { }

                        String sortype = "";

                        if (cnt == 0)
                        {

                            try
                            {

                                sortype = icomon.GetSortType(grpmid.ToString(),master_masterproperty);
                            }
                            catch { }

                        }

                        if ((cnt == 0) && (sortype != "") && (sortype != "None"))
                       {
                            if(sortype =="Name")
                            {
                                sortype = "fname";
                            }

                            else
                            {
                                sortype = "fcode";
                            }

                           try
                           {
                               icomon.UpdateAccountsSequenceOrderBy(grpmid, seqid - 1, sortype, master_table);
                           }
                           catch { }
                       }


                        mfrm.StartPosition = FormStartPosition.CenterScreen;
                        mfrm.ShowDialog();
                       
                                              
                    }

                    else
                    {

                        MessageBox.Show("Saved, Not Updated Sequence", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }


                    Clear();

                }


               

            }

            else if (masid>0)
            {
               // DateTime currdt = DateTime.Now ;
               // String chkconnstr = "";
               // chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
               // ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);

               

                try
                {

                    int hed = icomon.IsMasterHeaderIdExist(masid, master_tableheader);

                    if (hed == 0)
                    {
                        icomon.InsertEmptyMasterHeader(masid,master_tableheader);
                    }


                    int cus = icomon.IsMasterCustomFieldIdExist(masid, master_tablecustom);

                    if (cus == 0)
                    {
                        icomon.InsertEmptyMasterCustomField(masid,master_tablecustom);
                    }


                    int att = icomon.IsMasterAttachIdExist(masid, master_tableattach);

                    if (att == 0)
                    {
                        icomon.InsertEmptyMasterAttach(masid,master_tableattach);
                    }
                }
                catch { }

                bool updtflg = false;

                int ugrpid = -1;

                try
                {
                    ugrpid = int.Parse(cmb_group.SelectedValue.ToString());
                }
                catch { ugrpid = -1; }


                try
                {

                    updtflg = iccm.UpdateCostcenterMaster(masid, seqid, txt_Account_Name.Text.Trim(), txt_Account_Code.Text.Trim(), ugrpid, txt_Print_Discription.Text.Trim(), txt_countrycode.Text.Trim(), txt_mobile.Text.Trim(), txt_extn.Text.Trim(), txt_phone.Text.Trim(), txt_email.Text.Trim(), mul_txt_address.Text.Trim(), budget, area, txt_pin.Text.Trim(), city, state, country, txt_gstin.Text.Trim(), txt_pan.Text.Trim(), taxpayer, businesstype, shipto, refername, refphone, custsource, creddays, limit, txt_tamilname.Text.Trim(), acctype, grpacctype, isgrp, payterms, costcenter, defacc, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, fimag1, fimag2, fimag3, fimag4, fimag5, user, status);

                }

                catch (Exception E)
                {
                   // MessageBox.Show("Update Failed", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show("" + E);
                    return;
                }



                if (updtflg == true)
                {
                    tab_master.SelectedTab = tab_main;
                    mfrmu.StartPosition = FormStartPosition.CenterScreen;
                    mfrmu.ShowDialog();
                    this.Close();

                }

                else
                {
                    MessageBox.Show("Update Failed", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                
                

                //Custmas = manisheedb.fl_customermasters.ToList();
                //Custheader = manisheedb.fl_customerheaders.ToList();
                

                //fl_customermaster obj = manisheedb.fl_customermasters.SingleOrDefault(E => E.fmasterid == int.Parse(txt_mid.Text));
                //fl_customermastercustom obj1 = manisheedb.fl_customermastercustoms.SingleOrDefault(E => E.fcustomid == int.Parse(txt_mid.Text));
                //fl_customerheader obj2 = manisheedb.fl_customerheaders.SingleOrDefault(E => E.fheaderid == int.Parse(txt_mid.Text));
                

                //obj.fseqid = int.Parse (txt_seqid .Text);
                //obj.fname = txt_Account_Name.Text.Trim();
                //obj.fcode = txt_Account_Code.Text.Trim();
                //obj.fgrpid = int.Parse(cmb_group.SelectedValue.ToString());
                //obj.fprintname = txt_Print_Discription.Text.Trim();
                //obj.fcountrycode = txt_countrycode.Text.Trim();
                //obj.fmobile = txt_mobile.Text.Trim();
                //obj.fextn = txt_extn.Text.Trim();
                //obj.falterphone = txt_phone.Text.Trim();
                //obj.femail = txt_email.Text.Trim();
                //obj.fdob = dt_dob.Value;
                //obj.fannivarsary = dt_anniv.Value;
                //obj.faddress = mul_txt_address.Text.Trim();
                //obj.farea = int.Parse(txt_area.Text);
                //obj.fpincode = txt_pin.Text.Trim();
                //obj.fcity = int.Parse(cmb_city.SelectedValue.ToString());
                //obj.fstate = int.Parse(cmb_state.SelectedValue.ToString());
                //obj.fcountry = int.Parse(cmb_country.SelectedValue.ToString());
                //obj.fGSTIN = txt_gstin.Text.Trim();
                //obj.fpan = txt_pan.Text.Trim();
                //obj.ftypeoftexpayer = int.Parse(cmb_type_of_taxpayer.SelectedValue.ToString());
                //obj.fbusinesstype = int.Parse(cmb_business_type.SelectedValue.ToString());
                //obj.fshipto = int.Parse(cmb_shipto.SelectedValue.ToString());
                //obj.freffername = txt_refername.Text.Trim();
                //obj.freffernamemobileno = txt_refphone.Text.Trim();
                //obj.fcustomersource = int.Parse(txt_custsource.Text);
                //obj.fcreditdays = int.Parse(txt_credit_days.Text);
                //obj.fcreditlimit = Double.Parse(txt_limit.Text);
                //obj.ftamilname = txt_tamilname.Text.Trim();
                //obj.fAccounType = int.Parse(cmb_account_type.SelectedValue.ToString());
                //obj.fGtype = grpacctype;
                //obj.fIsGrp = isgrp;
                //obj.fPayTerms = int.Parse(cmb_payterms.SelectedValue.ToString());
                //obj.fcostcenter = int.Parse(cmb_costcenter.SelectedValue.ToString());
                //obj.fdefaultacc = int.Parse(txt_defacc.Text);
                            
                   

                //manisheedb.SubmitChanges();




               // MessageBox.Show("Need To Update");

            }
            
            //bool savchk = iaccmas.InsertAccount ()*/


        }

       private void LoadDefault(int grpid,int acctype)
        {

            tab_master.SelectedTab = tab_main;

            cmb_group.SelectedValue = grpid;

            cmb_group.Enabled = true;

            cmb_country.SelectedValue = "1";

            chk_active.Checked = true;

            txt_user.Text = user.ToString();

             txt_Account_Name.Focus();
        }
        private void ClearTextbox()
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

        private void ClearPictureBox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is PictureBox)
                    {
                        (control as PictureBox).Image = Manishee.Properties.Resources.pictures;
                        (control as PictureBox).Tag = 0;
                    }

                    else
                    {
                        func(control.Controls);
                    }
            };

            func(Controls);

            //  SetFinancialYear();


        }


        private void ClearRichTextbox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is RichTextBox)
                        (control as RichTextBox).Clear();
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }

        private void ClearDate()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is DateTimePicker)
                        (control as DateTimePicker).Value=DateTime.Now;
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }

        private void ClearMaskedDate()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is MaskedTextBox)
                        (control as MaskedTextBox).Text = "";
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }

        private void ClearCombobox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is ComboBox)
                        (control as ComboBox).SelectedValue = 0;
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }
       
        private void txt_Account_Name_Leave(object sender, EventArgs e)
        {

            if (addtypechk == "0")
            {

                String nm = txt_Account_Name.Text.Trim().ToUpper();

                txt_Account_Name.Text = nm;

            }

            int desc = 0;

            desc = icomon.Dontrefreshprintname(master_mastersettings);

            if (desc == 0)
            {
                txt_Print_Discription.Text = txt_Account_Name.Text.Trim();

            }


         
           

        }

        private void cmb_payterms_Leave(object sender, EventArgs e)
        {
           /* if (cmb_payterms.SelectedValue == null)
            {
                MessageBox.Show("Select Payment Terms");

                return;
            }

           
            int creddays = icomon.GetCreditDays(cmb_payterms.SelectedValue.ToString());

            try
            {
                if (creddays != 0)
                {

                    txt_credit_days.Text = creddays.ToString();
                }
            }
            catch { }*/
        }

        /*private void txt_limit_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_limit.Text, txt_limit, 1);
        }

        private void txt_credit_days_TextChanged(object sender, EventArgs e)
        {
            icomon.FormatInteger(txt_credit_days);
        }

        private void cmb_type_of_taxpayer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_type_of_taxpayer.SelectedValue.ToString() == "10")
            {

                cmb_business_type.SelectedValue = "2";
            }

            if (cmb_type_of_taxpayer.SelectedValue.ToString() != "10")
            {

                cmb_business_type.SelectedValue = "1";
            }

            if (cmb_type_of_taxpayer.SelectedValue.ToString() == "11")
            {

                cmb_business_type.SelectedValue = "0";
            }
        }*/

        private void tab_custom_Click(object sender, EventArgs e)
        {

        }

        private void btn_nexttab_Click(object sender, EventArgs e)
        {
           

            tab_master.SelectedTab = tab_custom;
        }

        private void btn_prevtab_Click(object sender, EventArgs e)
        {
            tab_master.SelectedTab = tab_main;
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

        }

        private void tab_attachments_Click(object sender, EventArgs e)
        {

        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            //String chkconnstr = "";

            //chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
            
            //ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);
            //Custmas = manisheedb.fl_customermasters.ToList();

            //String name = "";

            //int mid = int.Parse(txt_mid.Text);

            //name = Custmas[mid].fname;

            //MessageBox.Show(name);


           // fl_customermaster obj = manisheedb.fl_customermasters.SingleOrDefault(E => E.fmasterid == int.Parse(txt_mid.Text));

           // obj.fname = txt_Account_Name.Text.Trim();
           // obj.fcode = txt_Account_Code.Text.Trim();
           // manisheedb.SubmitChanges();


           Clear();

        }

        private void maskedTextBox1_Validating(object sender, CancelEventArgs e)
        {
           
        }

        private void maskedTextBox1_Leave(object sender, EventArgs e)
        {

           

           

            //try
            //{
            
            //String mt = "";

            //mt = maskedTextBox1.Text;

            //String dd = "";
            //    String mm = "";
            //    String yyyy = "";
            //    String sep = "/";
            //    String dt = "";

            //    dd = mt.Substring(0, 2);
            //    mm = mt.Substring(3, 2);
            //    yyyy = mt.Substring(6, 4);

            //    dt = ""+ yyyy+"/"+mm +"/"+dd+"";

            
                              
            //        DateTime dateValue;
            //        if (DateTime.TryParseExact(dt, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue))
            //        {
            //            //Parsed Successfully  
            //            return;
            //        }

            //        else
            //        {
            //            MessageBox.Show("Invalid Date", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //            maskedTextBox1.Text = "";
            //        }
            //    }

            //    catch (Exception E)
            //    {
            //        MessageBox.Show("Invalid Date", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        maskedTextBox1.Text = "";
            //    }

            


        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            tab_master.SelectedTab = tab_attachments;
        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
            tab_master.SelectedTab = tab_custom;
        }

        private void txt_seqid_Leave(object sender, EventArgs e)
        {
           
        }

        private void txt_limit_Validating(object sender, CancelEventArgs e)
        {
            
        }

        private void frm_account_master_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void cmb_payterms_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_email_Leave(object sender, EventArgs e)
        {
            if (txt_email.Text != "")
            {

                bool vemail = icomon.ValidateEmail(txt_email.Text.Trim(), txt_email);

                if (vemail == false)
                {
                    MessageBox.Show("Invalid Email", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_email.Focus();
                    return;

                }

            }
        }

       



    }



}
