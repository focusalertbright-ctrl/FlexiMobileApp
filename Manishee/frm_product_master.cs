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
    public partial class frm_product_master : Form
    {
        public static frm_product_master instance;
        public TextBox refname;
        ICommonFunctions icomon = new CommonFunctionClass();
        IRateMaster iratemas = new RateMasterClass();
       // IAccountMaster iaccmas = new AccountMasterClass();
        IProductMaster iprtmas = new ProductMasterClass();
        IProductmasterforpname iproductitm = new productmasterpname();

        List<fl_customermastersetting> Setting;

        String master_storeprocexistname = "ProductmasterExists";
        String master_storeprocexistcode = "ProductmasterExistsCode";
        String master_mastersettings = "fl_productmastersettings";
        String master_table = "fl_productmaster";
        String master_storeprocexistbarcode = "ProductmasterbarcodeExists";
        String master_storeprocexistbarcode1 = "Productmasterbarcode1Exists";

        String master_tableheader = "fl_productheader";
        String master_tablecustom = "fl_productmastercustom";
        String master_tableattach = "fl_productmasterAttach";
        String master_view = "flview_productmaster";
        String master_masterproperty = "fl_customerpropertyy";
        String master_groupview = "flview_productgroupsearch";
        String master_search = "ProductSearch";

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

        String barcode1 = "";
        String barcode2 = "";

        int acctype = 0;
        int user = 0;
        int grpmid = 0;
        int grpacctype = 0;
        int acctypemid = 0;
       
        
        int isgrp = 0;
        int defacc = 0;
        int status = 0;
        int isalesitem = 0;
        int allownegastk = 0;
        int isreturnallow = 0;
        int ignoreexpiry = 0;
        int bom = 0;
        int setid = 0;
        int seqid = 0;
        int masid = 0;

        int counter = 0;
        int brand = 0;
        int costcenter = 0;
        int warehouse = 0;
        int productlocation = 0;
        int medicalcategory = 0;
        int ratetype = 0;
        int schedule = 0;
        int indication = 0;
        int pharmocology = 0;
        int formulation = 0;
        int manufacturer = 0;


        int purchaseunit = 0;
        int saleunit = 0;

        int converunit1 = 0;
        int converunit2 = 0;
        int converunit3 = 0;


        Double conunitvalue1 = 0;
        Double conunitvalue2 = 0;
        Double conunitvalue3 = 0;

        Double reorderlevel = 0;
        bool namechk = false;
        bool codechk = false;

        //
        int saveflag = 0;
        int editflag = 0;

        //int tax = 0;
        //

        String names = "";//copy
        //List<fl_customermaster> Custmas;
        //List<fl_customerheader> Custheader;
        //List<fl_customermastercustom> Custcustom;
        //List<fl_customermasterAttach> Custattach;

       // frm_accountsearch tabledetail = new frm_accountsearch();


        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");

        
        public frm_product_master()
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
                  DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Product Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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


                        if (strlist[i] == "Product Master,add")
                        {

                            saveflag = 1;
                        }
                        else if (strlist[i] == "Product Master,edit")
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

            pnl_unit.Hide();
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




            icomon.LoadProductType(cmb_product_type);
            icomon.LoadProductCategory(cmb_product_category);
            icomon.LoadProductValuationMethod(cmb_valuation_method);
            loaddate();
            icomon.LoadUnits(cmb_base_unit);
            icomon.LoadUnits(cmb_purchase_unit);
            icomon.LoadUnits(cmb_sale_unit);
            icomon.LoadTax(cmb_tax);
            icomon.LoadTax(cmb_purchasetax);
            icomon.LoadProductpricebook(cmb_pricebook);
            icomon.Loadaccountgroup(cmb_group,master_groupview, master_search);
            icomon.Loadcostcenter(cmb_costcenter);
            icomon.Loadwarehouse(cmb_warehouse);
            rbtn_overall.Checked = true;




            //unit panel combobox
            iprtmas.LoadUnits(cmb_pnl_baseunit);
            iprtmas.LoadUnits(cmb_pnl_purchaseunit);
            iprtmas.LoadUnits(cmb_pnl_saleunit);
            iprtmas.LoadUnits(cmb_conversion_unit1);
            iprtmas.LoadUnits(cmb_conversion_unit2);
            iprtmas.LoadUnits(cmb_conversion_unit3);
       
           // int srch=iaccmas.AccountSearch();


            if (grpval != "")
            {

                try
                {

                    cmb_group.SelectedValue = grpval;
                }
                catch { }
            }


            try
            {

               cmb_product_type.SelectedValue = accounttype;
               // cmb_product_type.SelectedValue = 1;
            }
            catch { }

         String ipstr = iprtmas.GetSettings();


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



            try
            {

              //  iaccmas.HideColumnForGroup(cmb_type_of_taxpayer, cmb_business_type, mul_txt_address, txt_gstin, txt_pan, cmb_city, cmb_state, cmb_country, txt_pin, txt_extn, txt_phone, txt_countrycode, txt_mobile, txt_email, txt_limit, cmb_payterms, txt_credit_days,addtypechk);
            }
            catch { }
           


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

           
            if (mid!=0)
            {
                try
                {
                    bool sellloadchk = false;
                    bool buyloadchk = false;
                    int sellflag = 0;
                    int buyflag = 0;


                    
                    

                    //rbtn_accountwise.Enabled = true;
                    //rbtn_costcenterwise.Enabled = true;

                    bool accchk = iprtmas.GetProductFields(mid, txt_mid, txt_seqid, txt_Account_Name, txt_Account_Code, cmb_group, txt_Print_Discription, txt_tamilname, cmb_product_type, cmb_product_category, txt_hsn_code, cmb_tax, cmb_brand, cmb_counter, cmb_product_location, cmb_costcenter, cmb_valuation_method, txt_reorder_level, txt_barcode, txt_barcode1,cmb_manufacturer, cmb_pharmcology, cmb_medical_category, cmb_formulation, cmb_schedule, txt_indication, txt_defacc, chk_active, lbl_createdon, lbl_lastediton, lbl_user,cmb_warehouse,rbtn_overall,rbtn_accountwise,rbtn_costcenterwise);

                    int pricebookid = 0;

                    try
                    {

                        pricebookid = int.Parse(cmb_pricebook.SelectedValue.ToString());

                    }
                    catch
                    {



                    }


                    iratemas.GetLastDate(mid, pricebookid, dt_datefrom, "rbtn_overall");


                    String date = "";
                    try
                    {
                        date = dt_datefrom.Text;
                        string day = "";
                        string mon = "";
                        string yr = "";

                        day = date.Substring(0, 2);
                        mon = date.Substring(3, 2);
                        yr = date.Substring(6, 4);
                        date = "" + yr + "-" + mon + "-" + day + "";

                    }
                    catch
                    {

                        date = "";

                    }

                  //  MessageBox.Show(date);

                    

                //    MessageBox.Show(rbtn_overall.Name);

                    sellloadchk = iratemas.GetTextboxItemsSelling(txt_selling_rate, txt_sellingrate1, txt_sellingrate2,cmb_tax,cmb_purchasetax, date, mid, pricebookid, "rbtn_overall");

                    if (sellloadchk == true)
                    {
                        sellflag = 1;
                    }
                    else
                    {
                        sellflag = 0;
                    }

                    buyloadchk = iratemas.GetTextboxItemsBuying(txt_buying_rate, txt_buyingrate1, txt_buyingrate2,cmb_tax,cmb_purchasetax, date, mid, pricebookid, "rbtn_overall");

                    if (buyloadchk == true)
                    {
                        buyflag = 1;
                    }
                    else
                    {
                        buyflag = 0;
                    }



                    bool loadproduct = iprtmas.GetUnitConversionFields(mid, cmb_base_unit, cmb_purchase_unit, cmb_sale_unit, cmb_conversion_unit1, txt_cu_value1, cmb_conversion_unit2, txt_cu_value2, cmb_conversion_unit3, txt_cu_value3);

                    //
                    //bool loadproduct = iprtmas.GetUnitConversionFields(mid, cmb_base_unit, cmb_purchase_unit, cmb_sale_unit, cmb_conversion_unit1, txt_cu_value1, cmb_conversion_unit2, txt_cu_value2, cmb_conversion_unit3, txt_cu_value3);
                    //

                    GetCustomData(mid);

                    GetImageData(mid);
                }
                catch { }
            }


            if ((addtypechk != "1"))
            {
                lbl_product_category.Visible = false;
                cmb_product_category.Visible = false;
                lbl_hsncode.Visible = false;
                txt_hsn_code.Visible = false;
                lbl_valuation_method.Visible = false;
                cmb_valuation_method.Visible = false;
                lbl_tamilname.Visible = false;
                txt_tamilname.Visible = false;
                lbl_barcode.Visible = false;
                txt_barcode.Visible = false;
                lbl_datefrom_tax.Visible = false;
                dt_datefrom.Visible = false;
                lbl_reorder.Visible = false;
                txt_reorder_level.Visible = false;
                lbl_counter.Visible = false;
                cmb_counter.Visible = false;
                lbl_brand.Visible = false;
                cmb_brand.Visible = false;
                lbl_costcenter.Visible = false;
                cmb_costcenter.Visible = false;
                lbl_warehouse.Visible = false;
                cmb_warehouse.Visible = false;
                label6.Visible = false;
                txt_barcode1.Visible = false;
                grp_tax.Visible = false;
                lbl_pricebook2.Visible = false;
                cmb_pricebook.Visible = false;
                grp_ratetype.Visible = false;
                btn_addrate.Visible = false;
                grp_buying.Visible = false;
                grp_sellrate.Visible = false;

                try
                {
                    cmb_base_unit.SelectedValue = 22;
                }
                catch
                {

                }

                try
                {
                    cmb_purchase_unit.SelectedValue = 22;
                }
                catch
                {

                }

                try
                {
                    cmb_sale_unit.SelectedValue = 22;
                }
                catch
                {

                }

                grp_units.Visible = false;

            }
            else
            {
                lbl_product_category.Visible = true;
                cmb_product_category.Visible = true;
                lbl_hsncode.Visible = true;
                txt_hsn_code.Visible = true;
                lbl_valuation_method.Visible = true;
                cmb_valuation_method.Visible = true;
                lbl_tamilname.Visible = true;
                txt_tamilname.Visible = true;
                lbl_barcode.Visible = true;
                txt_barcode.Visible = true;
                lbl_datefrom_tax.Visible = true;
                dt_datefrom.Visible = true;
                lbl_reorder.Visible = true;
                txt_reorder_level.Visible = true;
                lbl_counter.Visible = true;
                cmb_counter.Visible = true;
                lbl_brand.Visible = true;
                cmb_brand.Visible = true;
                lbl_costcenter.Visible = true;
                cmb_costcenter.Visible = true;
                lbl_warehouse.Visible = true;
                cmb_warehouse.Visible = true;
                label6.Visible = true;
                txt_barcode1.Visible = true;
                grp_tax.Visible = true;
                lbl_pricebook2.Visible = true;
                cmb_pricebook.Visible = true;
                grp_ratetype.Visible = true;
                btn_addrate.Visible = true;
                grp_buying.Visible = true;
                grp_sellrate.Visible = true;
            }


            try
            {
                foreach (Control c in grp_ratetype.Controls)
                {
                    if (c.GetType() == typeof(RadioButton))
                    {
                        c.Click += Radio_Click;
                    }

                }
            }
            catch
            {

            }


                           

        }

        void Radio_Click(object sender, EventArgs e)
        {
            RadioButton rbtn = sender as RadioButton;

            //if (rbtn.Checked == true)
            //{
            //     names = rbtn.Name;

            //     MessageBox.Show(names);


            //    //if (names != "OverAll")
            //    //{
            //    //frm_rate_master ratemaster = new frm_rate_master();
            //    //ratemaster.txt_accflag.Text = names;
            //    //ratemaster.ShowDialog();
            //    //}

            //}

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

                    if (colname != "") //07092023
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

                String accset = iprtmas.GetSettings();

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

            Double sellingrate = 0;
            Double srate1 = 0;
            Double srate2 = 0;

            Double buyingrate = 0;
            Double brate1 = 0;
            Double brate2 = 0;

            int salestax = 0;
            int purchasetax = 0;

            try
            {


                acctypemid = 0;
                grpacctype = 0;
                isgrp = 0;
                defacc = 0;
                user = 0;
                status = 0;
                grpmid = 0;
                acctype = 0;
                isalesitem = 0;
                allownegastk = 0;
                isreturnallow = 0;
                ignoreexpiry = 0;
                bom = 0;
                setid = 0;

                reorderlevel = 0;

               counter = 0;
               brand = 0;
               costcenter = 0;
               warehouse = 0;
               productlocation = 0;
               medicalcategory = 0;
               barcode1 = "";
               schedule = 0;
               indication = 0;
               pharmocology = 0;
               formulation = 0;
               manufacturer = 0;

           

                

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

                barcode1 = "";
                barcode2 = "";

                try
                {

                    sellingrate = Double.Parse(txt_selling_rate.Text);

                }

                catch { sellingrate = 0; }

                try
                {

                    srate1 = Double.Parse(txt_sellingrate1.Text);

                }

                catch { srate1 = 0; }

                try
                {

                    srate2 = Double.Parse(txt_sellingrate2.Text);

                }

                catch { srate2 = 0; }

                try
                {

                    buyingrate = Double.Parse(txt_buying_rate.Text);

                }

                catch { buyingrate = 0; }

                try
                {

                    brate1 = Double.Parse(txt_buyingrate1.Text);

                }

                catch { brate1 = 0; }

                try
                {

                    brate2 = Double.Parse(txt_buyingrate2.Text);

                }

                catch { brate2 = 0; }


                try
                {

                    salestax = int.Parse(cmb_tax.SelectedValue.ToString());

                }

                catch { salestax = 0; }

                try
                {

                    purchasetax = int.Parse(cmb_purchasetax.SelectedValue.ToString());

                }

                catch { purchasetax = 0; }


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


                
                try
                {
                    reorderlevel = Double.Parse(txt_reorder_level.Text);
                }
                catch (Exception E)
                {
                    reorderlevel = 0;
                }



                if (chk_active.Checked == true)
                {
                    status = 1;
                }

                else
                {

                    status = 0;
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


                //
                //tax = 0;
                //try
                //{
                //    tax = int.Parse(cmb_tax.SelectedValue.ToString());
                //}
                //catch
                //{
                //    tax = 0;
                //}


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
                    MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - Master");

                    return;
                }



                int barcodeenable = iproductitm.productbarcodeenable();    

                if (barcodeenable == 1)
                {
                    if (txt_barcode.Text == "")
                    {
                        MessageBox.Show("Enter barcode ", "Manishee - Master");
                        return;
                    }

                }
                else
                {

                }


                int barcode1enable = iproductitm.productbarcode1enable();   

                if (barcode1enable == 1)
                {
                    if (txt_barcode1.Text == "")
                    {
                        MessageBox.Show("Enter barcode1 ", "Manishee - Master");
                        return;
                    }

                }
                else
                {

                }


                if (barcode1enable == 1 && barcodeenable == 1)     
                {
                    if (txt_barcode.Text == txt_barcode1.Text)
                    {
                        MessageBox.Show("Duplicate barcode1 Found !!!!!", "Manishee - Master");

                        return;
                    }
                }

                if (txt_barcode.Text != "")
                {
                    String chkdupbarcode = iproductitm.CheckDuplicatebarcode(txt_barcode.Text.Trim(), masid, master_storeprocexistbarcode);    

                    if (chkdupbarcode == "Y")
                    {
                        MessageBox.Show("Duplicate barcode Found !!!!!", "Manishee - Master");

                        return;
                    }
                }


                if (txt_barcode1.Text != "")
                {

                    String chkdupbarcode1 = iproductitm.CheckDuplicatebarcode1(txt_barcode1.Text.Trim(), masid, master_storeprocexistbarcode1);    

                    if (chkdupbarcode1 == "Y")
                    {
                        MessageBox.Show("Duplicate barcode1 Found !!!!!", "Manishee - Master");

                        return;
                    }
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
                        MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Master");

                        return;
                    }

                }

                  if (cmb_product_type.SelectedIndex < 0)
                  {
                      MessageBox.Show("Select Product Type", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                      cmb_product_type.Focus();

                      return;
                  }

                  if (cmb_product_category.SelectedIndex < 0)
                  {
                      MessageBox.Show("Select Product Category", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                      cmb_product_category.Focus();

                      return;
                  }

                  if (cmb_valuation_method.SelectedIndex < 0)
                  {
                      MessageBox.Show("Select Valuation Method", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                      cmb_valuation_method.Focus();

                      return;
                  }

                  if (cmb_group.SelectedIndex < 1)
                  {
                      MessageBox.Show("Select Group", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                      cmb_group.Focus();

                      return;
                  }

                  string dy = "";
                  
                  string dval = "";

                  dval = dt_datefrom.Text;

                  dy = dval.Substring(0, 2);


                  if (String.IsNullOrWhiteSpace(dy))
                  {
                      MessageBox.Show("Enter Effect From Date", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                      dt_datefrom.Focus();

                      return;
                  }

                  if (cmb_pricebook.SelectedIndex < 1)
                  {
                      MessageBox.Show("Select PriceBook", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                      cmb_pricebook.Focus();

                      return;
                  }

                  if (cmb_base_unit.SelectedIndex < 1)
                  {
                      MessageBox.Show("Select Base Unit", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                      cmb_base_unit.Focus();

                      return;
                  }

                  purchaseunit = 0;

                  try
                  {
                      purchaseunit = int.Parse(cmb_purchase_unit.SelectedValue.ToString());
                  }
                  catch
                  {
                      purchaseunit = 0;
                  }

                  saleunit = 0;

                  try
                  {
                      saleunit = int.Parse(cmb_sale_unit.SelectedValue.ToString());
                  }
                  catch
                  {
                      saleunit = 0;
                  }

                  converunit1 = 0;
                  try
                  {
                      converunit1 = int.Parse(cmb_conversion_unit1.SelectedValue.ToString());
                  }
                  catch
                  {
                      converunit1 = 0;
                  }

                  conunitvalue1 = 0;
                  try
                  {
                      conunitvalue1 = Double.Parse(txt_cu_value1.Text);
                  }
                  catch
                  {
                      conunitvalue1 = 0;
                  }


                  converunit2 = 0;
                  try
                  {
                      converunit2 = int.Parse(cmb_conversion_unit2.SelectedValue.ToString());
                  }
                  catch
                  {
                      converunit2 = 0;
                  }


                  conunitvalue2 = 0;
                  try
                  {
                      conunitvalue2 = Double.Parse(txt_cu_value2.Text);
                  }
                  catch
                  {
                      conunitvalue2 = 0;
                  }


                  converunit3 = 0;
                  try
                  {
                      converunit3 = int.Parse(cmb_conversion_unit3.SelectedValue.ToString());
                  }
                  catch
                  {
                      converunit3 = 0;
                  }

                  conunitvalue3 = 0;
                  try
                  {
                      conunitvalue3 = Double.Parse(txt_cu_value3.Text);
                  }
                  catch
                  {
                      conunitvalue3 = 0;
                  }


                  //if ((cmb_group.SelectedIndex < 1) && (cmb_group.Enabled == true))
                  //{
                  //    MessageBox.Show("Select Group", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                  //    cmb_group.Focus();

                  //    return;
                  //}*/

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

                    acctype = int.Parse(cmb_product_type.SelectedValue.ToString());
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

                    acctypemid = int.Parse(cmb_product_type.SelectedValue.ToString());
                }

                catch (Exception E)
                {
                    acctypemid = 0;
                    //MessageBox.Show("" + E);

                }

               
                try
                {
                    grpacctype = icomon.GetAccountTypeUsingID(cmb_group.SelectedValue.ToString(),master_table);

                     
                }

                catch { }


                try
                {

                   counter = int.Parse(cmb_counter.SelectedValue.ToString());
                }

                catch
                {
                    counter = 0;

                }

                try
                {

                    brand = int.Parse(cmb_brand.SelectedValue.ToString());
                }

                catch
                {
                    brand = 0;

                }

                try
                {

                    costcenter = int.Parse(cmb_costcenter.SelectedValue.ToString());
                }

                catch
                {
                    costcenter = 0;

                }

                try
                {

                    warehouse = int.Parse(cmb_warehouse.SelectedValue.ToString());
                }

                catch
                {
                    warehouse = 0;

                }

                try
                {

                    productlocation = int.Parse(cmb_product_location.SelectedValue.ToString());
                }

                catch
                {
                    productlocation = 0;

                }

                try
                {

                    medicalcategory = int.Parse(cmb_medical_category.SelectedValue.ToString());
                }

                catch
                {
                    medicalcategory = 0;

                }

                try
                {

                    schedule = int.Parse(cmb_schedule.SelectedValue.ToString());
                }

                catch
                {
                   schedule = 0;

                }

                try
                {

                    pharmocology = int.Parse(cmb_pharmcology.SelectedValue.ToString());
                }

                catch
                {
                    pharmocology = 0;

                }

                try
                {

                    formulation = int.Parse(cmb_formulation.SelectedValue.ToString());
                }

                catch
                {
                    formulation = 0;

                }

                try
                {

                    manufacturer = int.Parse(cmb_manufacturer.SelectedValue.ToString());
                }

                catch
                {
                    manufacturer = 0;

                }

                barcode2 = txt_barcode1.Text.Trim();


                if (rbtn_overall.Checked==true)
                {
                    ratetype = 0;
                }

                else if(rbtn_accountwise.Checked==true)
                {
                    ratetype = 1;
                }
                
                else if(rbtn_costcenterwise.Checked==true)
                {
                    ratetype = 2;
                }

                else
                {
                    
                    ratetype = 0;

                    

                }




                if (addtypechk == "1")
                {
                    isgrp = 0;
                }

                else
                {
                    isgrp = 1;
                }



                String accset = iprtmas.GetSettings();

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

                

                int savchk = iprtmas.InsertProductMaster(seqid, txt_Account_Name.Text.Trim(), txt_Account_Code.Text.Trim(),cmb_group.SelectedValue.ToString(), txt_Print_Discription.Text.Trim(), txt_tamilname.Text.Trim(),cmb_product_type.SelectedValue.ToString(), grpacctype.ToString(), isgrp,cmb_product_category.SelectedValue.ToString(), txt_hsn_code.Text.Trim(),cmb_tax.SelectedValue.ToString(), brand.ToString(), counter.ToString(), productlocation.ToString(), costcenter.ToString(), isalesitem, allownegastk, isreturnallow,cmb_valuation_method.SelectedValue.ToString(), reorderlevel, ignoreexpiry, txt_barcode.Text.Trim(), barcode1, barcode2, manufacturer.ToString(), pharmocology.ToString(), medicalcategory.ToString(), formulation.ToString(), schedule.ToString(), txt_indication.Text.Trim(), bom, setid, defacc, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, user, status, fimag1, fimag2, fimag3, fimag4, fimag5,warehouse.ToString(),ratetype);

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

                        int productchk = iprtmas.GetProductChk(savchk);

                        if (productchk == 0)
                        {
                           // MessageBox.Show(ratetype.ToString());

                            //iprtmas.InsertUnitConversion(savchk, int.Parse(cmb_base_unit.SelectedValue.ToString()), purchaseunit, saleunit, converunit1, conunitvalue1, converunit2, conunitvalue2, converunit3, conunitvalue3);//original

                            //
                            iprtmas.InsertUnitConversion(savchk, int.Parse(cmb_base_unit.SelectedValue.ToString()), purchaseunit, saleunit, converunit1, conunitvalue1, converunit2, conunitvalue2, converunit3, conunitvalue3);
                            //
                        }
                        else
                        {
                            //iprtmas.UpdateUnitConversion(savchk, int.Parse(cmb_base_unit.SelectedValue.ToString()), purchaseunit, saleunit, converunit1, conunitvalue1, converunit2, conunitvalue2, converunit3, conunitvalue3);//ori

                            //
                            iprtmas.UpdateUnitConversion(savchk, int.Parse(cmb_base_unit.SelectedValue.ToString()), purchaseunit, saleunit, converunit1, conunitvalue1, converunit2, conunitvalue2, converunit3, conunitvalue3);
                            //
                        }

                        int sellloadchk = 0;
                        int buyloadchk = 0;
                        int sellflag = 0;
                        int buyflag = 0;

                        String date = "";
                        try
                        {
                            date = dt_datefrom.Text;
                            string day = "";
                            string mon = "";
                            string yr = "";

                            day = date.Substring(0, 2);
                            mon = date.Substring(3, 2);
                            yr = date.Substring(6, 4);
                            date = "" + yr + "-" + mon + "-" + day + "";

                        }
                        catch
                        {

                            date = "";

                        }

                        int pricebookid = 0;

                        try
                        {

                            pricebookid = int.Parse(cmb_pricebook.SelectedValue.ToString());

                        }
                        catch
                        {



                        }

                        try
                        {
                            sellloadchk = iratemas.GetRateExistFlag(savchk, 1, date, pricebookid, 0, 0);

                            if (sellloadchk >0)
                            {
                                sellflag = 1;
                            }
                            else
                            {
                                sellflag = 0;
                            }

                            buyloadchk = iratemas.GetRateExistFlag(savchk, 2, date, pricebookid, 0, 0); ;

                            if (buyloadchk > 0)
                            {
                                buyflag = 1;
                            }
                            else
                            {
                                buyflag = 0;
                            }


                            if (sellflag==0)
                            {
                                int rtchk = 0;
                                rtchk = iratemas.InsertRateMaster(savchk, pricebookid, 0, 1, 0, date, sellingrate, srate1, srate2, 0, 0, 0, 0, 0, 0, salestax, purchasetax);
                            }

                            if (buyflag == 0)
                            {
                                int rtchk = 0;
                                rtchk = iratemas.InsertRateMaster(savchk, pricebookid, 0, 2, 0, date, buyingrate, brate1, brate2, 0, 0, 0, 0, 0, 0, salestax, purchasetax);
                            }

                        }

                        catch
                        {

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

                  // updtflg = iaccmas.UpdateCustomerMaster(masid, seqid, txt_Account_Name.Text.Trim(), txt_Account_Code.Text.Trim(), ugrpid, txt_Print_Discription.Text.Trim(), txt_countrycode.Text.Trim(), txt_mobile.Text.Trim(), txt_extn.Text.Trim(), txt_phone.Text.Trim(), txt_email.Text.Trim(), dt_dob.Value, dt_anniv.Value, mul_txt_address.Text.Trim(), area, txt_pin.Text.Trim(), int.Parse(cmb_city.SelectedValue.ToString()), int.Parse(cmb_state.SelectedValue.ToString()), int.Parse(cmb_country.SelectedValue.ToString()), txt_gstin.Text.Trim(), txt_pan.Text.Trim(), int.Parse(cmb_type_of_taxpayer.SelectedValue.ToString()), int.Parse(cmb_business_type.SelectedValue.ToString()), int.Parse(cmb_shipto.SelectedValue.ToString()), txt_refername.Text.Trim(), txt_refphone.Text.Trim(), custsource, creddays, limit, txt_tamilname.Text.Trim(), int.Parse(cmb_product_type.SelectedValue.ToString()), grpacctype, isgrp, int.Parse(cmb_payterms.SelectedValue.ToString()), int.Parse(cmb_costcenter.SelectedValue.ToString()), defacc, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, fimag1, fimag2, fimag3, fimag4, fimag5, user, status);

                    updtflg = iprtmas.UpdateProductMaster(masid, seqid, txt_Account_Name.Text.Trim(), txt_Account_Code.Text.Trim(), ugrpid, txt_Print_Discription.Text.Trim(), txt_tamilname.Text.Trim(),int.Parse(cmb_product_type.SelectedValue.ToString()), grpacctype, isgrp,int.Parse(cmb_product_category.SelectedValue.ToString()), txt_hsn_code.Text.Trim(),int.Parse(cmb_tax.SelectedValue.ToString()), "0", "0", "0", "0", isalesitem, allownegastk, isreturnallow,int.Parse(cmb_valuation_method.SelectedValue.ToString()), reorderlevel, ignoreexpiry, txt_barcode.Text.Trim(), barcode1, barcode2, manufacturer.ToString(), pharmocology.ToString(), medicalcategory.ToString(), formulation.ToString(), schedule.ToString(), txt_indication.Text.Trim(), bom, setid, defacc, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, fimag1, fimag2, fimag3, fimag4, fimag5, user, status,warehouse.ToString(),ratetype);

                    int sellloadchk = 0;
                    int buyloadchk = 0;
                    int sellflag = 0;
                    int buyflag = 0;

                    String date = "";
                    try
                    {
                        date = dt_datefrom.Text;
                        string day = "";
                        string mon = "";
                        string yr = "";

                        day = date.Substring(0, 2);
                        mon = date.Substring(3, 2);
                        yr = date.Substring(6, 4);
                        date = "" + yr + "-" + mon + "-" + day + "";

                    }
                    catch
                    {

                        date = "";

                    }

                    int pricebookid = 0;

                    try
                    {

                        pricebookid = int.Parse(cmb_pricebook.SelectedValue.ToString());

                    }
                    catch
                    {



                    }

                    try
                    {
                        sellloadchk = iratemas.GetRateExistFlag(masid, 1, date, pricebookid, 0, 0);

                        if (sellloadchk > 0)
                        {
                            sellflag = 1;
                        }
                        else
                        {
                            sellflag = 0;
                        }

                        buyloadchk = iratemas.GetRateExistFlag(masid, 2, date, pricebookid, 0, 0);

                        if (buyloadchk > 0)
                        {
                            buyflag = 1;
                        }
                        else
                        {
                            buyflag = 0;
                        }


                        if (sellflag == 0)
                        {
                            int rtchk = 0;
                            rtchk = iratemas.InsertRateMaster(masid, pricebookid, 0, 1, 0, date, sellingrate, srate1, srate2, 0, 0, 0, 0, 0, 0, salestax, purchasetax);


                        }
                        else
                        {
                            int rtchk = 0;
                           // rtchk = iratemas.UpdateRateMaster(0, 0, sellingrate, rate1, rate2, rate3, rate4, rate5, rate6, rate7, rate8, salestax, purchasetax, masterid);

                            rtchk = iratemas.UpdateRateMasterThree(sellingrate, srate1, srate2, salestax, purchasetax, sellloadchk);
                        }
                        if (buyflag == 0)
                        {
                            int rtchk = 0;
                            rtchk = iratemas.InsertRateMaster(masid, pricebookid, 0, 2, 0, date, buyingrate, brate1, brate2, 0, 0, 0, 0, 0, 0, salestax, purchasetax);
                        }

                        else
                        {
                            int rtchk = 0;
                            rtchk = iratemas.UpdateRateMasterThree(buyingrate, brate1, brate2, salestax, purchasetax, buyloadchk);

                        }

                    }

                    catch
                    {

                    }

                    try
                    {
                        int productchk = iprtmas.GetProductChk(masid);

                        if (productchk == 0)
                        {
                            // MessageBox.Show(ratetype.ToString());

                            //iprtmas.InsertUnitConversion(savchk, int.Parse(cmb_base_unit.SelectedValue.ToString()), purchaseunit, saleunit, converunit1, conunitvalue1, converunit2, conunitvalue2, converunit3, conunitvalue3);//original

                            //
                            iprtmas.InsertUnitConversion(masid, int.Parse(cmb_base_unit.SelectedValue.ToString()), purchaseunit, saleunit, converunit1, conunitvalue1, converunit2, conunitvalue2, converunit3, conunitvalue3);
                            //
                        }
                        else
                        {
                            //iprtmas.UpdateUnitConversion(savchk, int.Parse(cmb_base_unit.SelectedValue.ToString()), purchaseunit, saleunit, converunit1, conunitvalue1, converunit2, conunitvalue2, converunit3, conunitvalue3);//ori

                            //
                            iprtmas.UpdateUnitConversion(masid, int.Parse(cmb_base_unit.SelectedValue.ToString()), purchaseunit, saleunit, converunit1, conunitvalue1, converunit2, conunitvalue2, converunit3, conunitvalue3);
                            //
                        }
                    }
                    catch
                    {

                    }
                }

                catch (Exception E)
                {
                   // MessageBox.Show("Update Failed", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show("Update Failed");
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
            
            //bool savchk = iaccmas.InsertAccount ()


        }

       private void LoadDefault(int grpid,int acctype)
        {

            tab_master.SelectedTab = tab_main;

            cmb_group.SelectedValue = grpid;

            cmb_group.Enabled = true;

            cmb_product_type.SelectedValue = acctype;

            cmb_pricebook.SelectedValue = "1";

            chk_active.Checked = true;

            txt_user.Text = user.ToString();

             txt_Account_Name.Focus();

           //  cmb_product_type.SelectedValue = 1;

             cmb_product_category.SelectedValue = 1;

             cmb_valuation_method.SelectedValue = 1;

             loaddate();

            // rbtn_overall.Checked = true;
             if (addtypechk != "1")
             {
                 btn_addrate.Visible = false;

                 try
                 {
                     cmb_base_unit.SelectedValue = 22;
                 }
                 catch
                 {

                 }

                 try
                 {
                     cmb_purchase_unit.SelectedValue = 22;
                 }
                 catch
                 {

                 }

                 try
                 {
                     cmb_sale_unit.SelectedValue = 22;
                 }
                 catch
                 {

                 }
             }
             else
             {
                 btn_addrate.Visible = true;
             }

             rbtn_overall.Checked = true;

             //rbtn_accountwise.Enabled = false;
             //rbtn_costcenterwise.Enabled = false;

             //cmb_pricebook1.SelectedValue = 1;
             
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
           
        }

        private void txt_limit_Leave(object sender, EventArgs e)
        {
           
        }

        private void txt_credit_days_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void cmb_type_of_taxpayer_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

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
            Clear();
        }

        private void cmb_payterms_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_email_Leave(object sender, EventArgs e)
        {
          
        }

        private void txt_reorder_level_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_reorder_level.Text, txt_reorder_level, 1);
        }


        private void loaddate()
        {
            String datefrom = icomon.LoadDateFrom("fl_finacialyear");
            dt_datefrom.Text = datefrom;
            
        }

        private void txt_datefrom_tax_Leave(object sender, EventArgs e)
        {
            bool maskchk = icomon.ValidateMaskDate(dt_datefrom);

            try
            {

                String date = "";
                try
                {
                    date = dt_datefrom.Text;
                    string day = "";
                    string mon = "";
                    string yr = "";

                    day = date.Substring(0, 2);
                    mon = date.Substring(3, 2);
                    yr = date.Substring(6, 4);
                    date = "" + yr + "-" + mon + "-" + day + "";

                }
                catch
                {

                    date = "";

                }

                int mid = 0;
                try
                {
                    mid = int.Parse(txt_mid.Text);
                }
                catch { }

                int pricebookid = 0;

                try
                {

                    pricebookid = int.Parse(cmb_pricebook.SelectedValue.ToString());

                }
                catch
                {

                }

                if (mid > 0)
                {

                    iratemas.GetTextboxItemsSelling(txt_selling_rate, txt_sellingrate1, txt_sellingrate2, cmb_tax, cmb_purchasetax, date, mid, pricebookid, "rbtn_overall");

                    iratemas.GetTextboxItemsBuying(txt_buying_rate, txt_buyingrate1, txt_buyingrate2, cmb_tax, cmb_purchasetax, date, mid, pricebookid, "rbtn_overall");
                }

                

            }
            catch { }

            
            
        }

        private void lbl_product_category_Click(object sender, EventArgs e)
        {

        }

        private void lbl_product_location_Click(object sender, EventArgs e)
        {

        }

        private void cmb_pharmcology_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void rbtn_overall_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_overall.Checked == true)
            {
                btn_addrate.Visible = true;
            }

            else if (rbtn_accountwise.Checked == true)
            {
                btn_addrate.Visible = true;
            }

            else if (rbtn_costcenterwise.Checked == true)
            {
                btn_addrate.Visible = true;
            }
        }

        private void rbtn_accountwise_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_overall.Checked == true)
            {
                btn_addrate.Visible = true;
            }

            else if (rbtn_accountwise.Checked == true)
            {
                btn_addrate.Visible = true;
            }

            else if (rbtn_costcenterwise.Checked == true)
            {
                btn_addrate.Visible = true;
            }
        }

        private void rbtn_costcenterwise_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_overall.Checked == true)
            {
                btn_addrate.Visible = true;
            }

            else if (rbtn_accountwise.Checked == true)
            {
                btn_addrate.Visible = true;
            }

            else if (rbtn_costcenterwise.Checked == true)
            {
                btn_addrate.Visible = true;
            }
        }

        private void btn_addrate_Click(object sender, EventArgs e)
        {




            if (rbtn_overall.Checked == true)
            {
                names = rbtn_overall.Name;

               

            }
            else if (rbtn_accountwise.Checked == true)
            {
                names = rbtn_accountwise.Name;
            }

            else if (rbtn_costcenterwise.Checked == true)
            {
                names = rbtn_costcenterwise.Name;
            }


           


            String addflg = "";

            if (rbtn_accountwise.Checked == true)
            {
                addflg = "1";
            }
            else addflg = "2";


            if (txt_mid.Text != "")
            {

                frm_rate_master newMDIChild = new frm_rate_master();


                newMDIChild.StartPosition = FormStartPosition.Manual;
                newMDIChild.Left = 120;
                newMDIChild.Top = 160;
                //this.Size = Screen.PrimaryScreen.WorkingArea.Size;
                int priceid=0;
                try
                {
                priceid = int.Parse (cmb_pricebook.SelectedValue.ToString());
                }catch {}

                int mid = 0;
                try
                {
                    mid = int.Parse(txt_mid.Text);
                }
                catch { }

                iratemas.GetLastDate(mid, priceid, dt_datefrom, names);

                newMDIChild.txt_date.Text = dt_datefrom.Text;
              //  newMDIChild.txt_date.Enabled = false;

                newMDIChild.txt_accflag.Text = names;//change
                newMDIChild.cmb_product.Enabled = false;

               newMDIChild.cmb_pricebook.Enabled = false;
              //  newMDIChild.cmb_purchasetax.Enabled = false;
                //newMDIChild.cmb_salestax.Enabled = false;
                newMDIChild.txt_prdid.Text = txt_mid.Text;

              //  newMDIChild.txt_purtaxid.Text = cmb_purchasetax.SelectedValue.ToString();

               // newMDIChild.txt_saletaxid.Text = cmb_tax.SelectedValue.ToString();

                newMDIChild.txt_pricebookid.Text = cmb_pricebook.SelectedValue.ToString();

                newMDIChild.ShowDialog();

                bool sellloadchk = false;
                bool buyloadchk = false;
                int sellflag = 0;
                int buyflag = 0;

                String date = "";
                try
                {
                    date = dt_datefrom.Text;
                    string day = "";
                    string mon = "";
                    string yr = "";

                    day = date.Substring(0, 2);
                    mon = date.Substring(3, 2);
                    yr = date.Substring(6, 4);
                    date = "" + yr + "-" + mon + "-" + day + "";

                }
                catch
                {

                    date = "";

                }

                int pricebookid = 0;

                try
                {

                    pricebookid = int.Parse(cmb_pricebook.SelectedValue.ToString());

                }
                catch
                {



                }



                try
                {
                    sellloadchk = iratemas.GetTextboxItemsSelling(txt_selling_rate, txt_sellingrate1, txt_sellingrate2, cmb_tax, cmb_purchasetax, date, mid, pricebookid, "rbtn_overall");

                    if (sellloadchk == true)
                    {
                        sellflag = 1;
                    }
                    else
                    {
                        sellflag = 0;
                    }

                    buyloadchk = iratemas.GetTextboxItemsBuying(txt_buying_rate, txt_buyingrate1, txt_buyingrate2, cmb_tax, cmb_purchasetax, date, mid, pricebookid, "rbtn_overall");

                    if (buyloadchk == true)
                    {
                        buyflag = 1;
                    }
                    else
                    {
                        buyflag = 0;
                    }

                }

                catch
                {

                }



            }


        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            try
            {
                converunit1 = 0;
                try
                {
                    converunit1 = int.Parse(cmb_conversion_unit1.SelectedValue.ToString());
                }
                catch
                {
                    converunit1 = 0;
                }

                conunitvalue1 = 0;
                try
                {
                    conunitvalue1 = Double.Parse(txt_cu_value1.Text);
                }
                catch
                {
                    conunitvalue1 = 0;
                }


                converunit2 = 0;
                try
                {
                    converunit2 = int.Parse(cmb_conversion_unit2.SelectedValue.ToString());
                }
                catch
                {
                    converunit2 = 0;
                }


                conunitvalue2 = 0;
                try
                {
                    conunitvalue2 = Double.Parse(txt_cu_value2.Text);
                }
                catch
                {
                    conunitvalue2 = 0;
                }


                converunit3 = 0;
                try
                {
                    converunit3 = int.Parse(cmb_conversion_unit3.SelectedValue.ToString());
                }
                catch
                {
                    converunit3 = 0;
                }

                conunitvalue3 = 0;
                try
                {
                    conunitvalue3 = Double.Parse(txt_cu_value3.Text);
                }
                catch
                {
                    conunitvalue3 = 0;
                }


                if (converunit1 > 0)
                {
                    if (txt_cu_value1.Text == "")
                    {
                        MessageBox.Show("Selected Conversion Unit1 For Conversion Unit Value1", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txt_cu_value1.Focus();

                        return;
                    }
                }

                if ((converunit1 == 0) && (txt_cu_value1.Text != ""))
                {
                    MessageBox.Show("Select Conversion Unit1 For Conversion Unit Value1", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_conversion_unit1.Focus();

                    return;
                }

                if (converunit2 > 0)
                {
                    if (txt_cu_value2.Text == "")
                    {
                        MessageBox.Show("Selected Conversion Unit2 For Conversion Unit Value2", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txt_cu_value2.Focus();

                        return;
                    }
                }

                if ((converunit2 == 0) && (txt_cu_value2.Text != ""))
                {
                    MessageBox.Show("Select Conversion Unit2 For Conversion Unit Value2", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_conversion_unit2.Focus();

                    return;
                }

                if (converunit3 > 0)
                {
                    if (txt_cu_value3.Text == "")
                    {
                        MessageBox.Show("Selected Conversion Unit3 For Conversion Unit Value3", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        txt_cu_value3.Focus();

                        return;
                    }
                }

                if ((converunit3 == 0) && (txt_cu_value3.Text != ""))
                {
                    MessageBox.Show("Select Conversion Unit3 For Conversion Unit Value3", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_conversion_unit3.Focus();

                    return;
                }

                pnl_unit.Hide();

                btn_uc.Enabled = true;

                btn_save.Enabled = true;

                btn_close.Enabled = true;

                btn_clear.Enabled = true;

            }
            catch
            {

            }
        }

        private void btn_uc_Click(object sender, EventArgs e)
        {
            if (txt_Account_Name.Text.Trim() == "")
            {
                MessageBox.Show("Enter Name", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txt_Account_Name.Focus();

                return;
            }

            if (cmb_base_unit.SelectedIndex < 1)
            {
                MessageBox.Show("Select BaseUnit", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txt_Account_Name.Focus();

                return;
            }

            String name = txt_Account_Name.Text.Trim();

            int baseunit = int.Parse(cmb_base_unit.SelectedValue.ToString());

            int purchaseunit = 0;

            try
            {
                purchaseunit = int.Parse(cmb_purchase_unit.SelectedValue.ToString());
            }
            catch
            {
                purchaseunit = 0;
            }

            int saleunit = 0;

            try
            {
                saleunit = int.Parse(cmb_sale_unit.SelectedValue.ToString());
            }
            catch
            {
                saleunit = 0;
            }

            pnl_unit.Visible = true;




            cmb_pnl_baseunit.SelectedValue = baseunit;

            cmb_pnl_purchaseunit.SelectedValue = purchaseunit;

            cmb_pnl_saleunit.SelectedValue = saleunit;


            btn_uc.Enabled = false;

            btn_save.Enabled = false;

            btn_close.Enabled = false;

            btn_clear.Enabled = false;
        }

        private void cmb_base_unit_Leave(object sender, EventArgs e)
        {
            try
            {

                if ((cmb_base_unit.SelectedValue.ToString() != "0"))
                {

                    if (cmb_purchase_unit.SelectedValue.ToString() == "0")
                    {
                        cmb_purchase_unit.SelectedValue = cmb_base_unit.SelectedValue.ToString();
                    }



                    if (cmb_sale_unit.SelectedValue.ToString() == "0")
                    {
                        cmb_sale_unit.SelectedValue = cmb_base_unit.SelectedValue.ToString();
                    }

                }
            }
            catch { }
        }

        private void txt_buying_rate_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_buying_rate.Text , txt_buying_rate,1);
        }

        private void txt_buyingrate1_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_buyingrate1.Text, txt_buyingrate1, 1);
        }

        private void txt_buyingrate2_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_buyingrate2.Text, txt_buyingrate2, 1);
        }

        private void txt_selling_rate_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_selling_rate.Text, txt_selling_rate, 1);
        }

        private void txt_sellingrate1_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_sellingrate1.Text, txt_sellingrate1, 1);
        }

        private void txt_sellingrate2_Leave(object sender, EventArgs e)
        {
            icomon.GetDecimal(txt_sellingrate2.Text, txt_sellingrate2, 1);
        }

        private void cmb_tax_Leave(object sender, EventArgs e)
        {
            try
            {

                if ((cmb_tax.SelectedValue.ToString() != "0"))
                {

                    if (cmb_purchasetax.SelectedValue.ToString() == "0")
                    {
                        cmb_purchasetax.SelectedValue = cmb_tax.SelectedValue.ToString();
                    }


                                    
                  

                }
            }
            catch { }
        }

        private void lbl_baseunit_DoubleClick(object sender, EventArgs e)
        {
            LoadTextboxUnit(cmb_base_unit,"8");
        }

        void LoadTextboxUnit(ComboBox cmb, String lblname)
        {

            int flag = 0;

            int id = 0;

            String acctype = "";

            String nameget = "";

            String table_view = "";

            int cmbpnlbaseunit = 0;
            int cmbpnlpurchaseunit = 0;
            int cmbpnlsaleunit = 0;
            int cmbconversionunit1 = 0;
            int cmbconversionunit2 = 0;
            int cmbconversionunit3 = 0;

            

            if (lblname == "8")
            {

                try
                {
                    cmbpnlbaseunit = int.Parse(cmb_pnl_baseunit.SelectedValue.ToString());
                }
                catch
                {
                    cmbpnlbaseunit = 0;
                }

                try
                {
                    cmbpnlpurchaseunit = int.Parse(cmb_pnl_purchaseunit.SelectedValue.ToString());
                }
                catch
                {
                    cmbpnlpurchaseunit = 0;
                }

                try
                {
                    cmbpnlsaleunit = int.Parse(cmb_pnl_saleunit.SelectedValue.ToString());
                }
                catch
                {
                    cmbpnlsaleunit = 0;
                }

                try
                {
                    cmbconversionunit1 = int.Parse(cmb_conversion_unit1.SelectedValue.ToString());
                }
                catch
                {
                    cmbconversionunit1 = 0;
                }

                try
                {
                    cmbconversionunit2 = int.Parse(cmb_conversion_unit2.SelectedValue.ToString());
                }
                catch
                {
                    cmbconversionunit2 = 0;
                }

                try
                {
                    cmbconversionunit3 = int.Parse(cmb_conversion_unit3.SelectedValue.ToString());
                }
                catch
                {
                    cmbconversionunit3 = 0;
                }

                flag = 8;

                try
                {

                    id = int.Parse(cmb.SelectedValue.ToString());
                }
                catch
                {
                    id = 0;
                }

                try
                {
                    nameget = cmb.Text;
                }
                catch
                {
                    nameget = "";
                }

                table_view = "flview_unitsmaster";

            }

            else if (lblname == "4")
            {
                flag = 4;
                try
                {
                    id = int.Parse(cmb_costcenter.SelectedValue.ToString());
                }
                catch (Exception ex)
                {
                    id = 0;
                }

                try
                {
                    nameget = cmb_costcenter.Text;
                }
                catch
                {
                    nameget = "";
                }


                acctype = "3";
               

               table_view = "flview_costcentermaster";
            }

            else if (lblname == "5")
            {
                flag = 5;
                try
                {
                    id = int.Parse(cmb_warehouse.SelectedValue.ToString());
                }
                catch (Exception ex)
                {
                    id = 0;
                }

                try
                {
                    nameget = cmb_warehouse.Text;
                }
                catch
                {
                    nameget = "";
                }
                
                acctype = "3";
                

                table_view = "flview_warehousemaster";
            }

            icomon.ClickDGVHeaderAndLabel(0, acctype, id, flag, nameget);

            if (flag == 8)
            {
                try
                {

                    icomon.LoadUnits(cmb_base_unit);
                    icomon.LoadUnits(cmb_purchase_unit);
                    icomon.LoadUnits(cmb_sale_unit);

                    iprtmas.LoadUnits(cmb_pnl_baseunit);
                    iprtmas.LoadUnits(cmb_pnl_purchaseunit);
                    iprtmas.LoadUnits(cmb_pnl_saleunit);
                    iprtmas.LoadUnits(cmb_conversion_unit1);
                    iprtmas.LoadUnits(cmb_conversion_unit2);
                    iprtmas.LoadUnits(cmb_conversion_unit3);
                }
                catch { }
            }

            if (flag == 4)
            {
                try
                {
                    icomon.Loadcostcenter(cmb_costcenter);
                    
                }
                catch
                {

                }
                
                //icomon.Loadwarehouse(cmb_warehouse);
            }

            if (flag == 5)
            {
                try
                {
                    icomon.Loadwarehouse(cmb_warehouse);

                }
                catch
                {

                }
            }

            if ((id == 0) || (id != 0))
            {
                try
                {
                    String mid = "0";
                    String acctp = "";
                    String vales = "";
                    if (table_view == "flview_unitsmaster")
                    {
                        if (nameget != "")
                        {
                            vales = icomon.GetSavedNormalMaster(nameget, table_view);

                            if (vales != "")
                            {
                                mid = icomon.Settingvalue(vales, "fmid=");
                            }
                        }
                    }
                    else
                    {
                        if (nameget != "")
                        {
                            vales = icomon.GetSavedDeatilsMaster(nameget, table_view);

                            if (vales != "")
                            {
                                mid = icomon.Settingvalue(vales, "fmid=");
                                acctp = icomon.Settingvalue(vales, "fAccType=");
                            }
                        }
                    }

                    if (lblname == "8")
                    {
                        try
                        {
                            if (id == 0)
                            {
                                cmb.SelectedValue = mid;
                            }
                            else
                            {
                                cmb.SelectedValue = id.ToString();
                            }
                        }
                        catch
                        {
                            cmb.SelectedValue = 0;
                        }

                        try
                        {
                            cmb_pnl_baseunit.SelectedValue = cmbpnlbaseunit;
                        }
                        catch
                        {
                            cmb_pnl_baseunit.SelectedValue = 0;
                        }

                        try
                        {
                            cmb_pnl_purchaseunit.SelectedValue = cmbpnlpurchaseunit;
                        }
                        catch
                        {
                            cmb_pnl_purchaseunit.SelectedValue = 0;
                        }

                        try
                        {
                            cmb_pnl_saleunit.SelectedValue = cmbpnlsaleunit;
                        }
                        catch
                        {
                            cmb_pnl_saleunit.SelectedValue = 0;
                        }

                        try
                        {
                            cmb_conversion_unit1.SelectedValue = cmbconversionunit1;
                        }
                        catch
                        {
                            cmb_conversion_unit1.SelectedValue = 0;
                        }

                        try
                        {
                            cmb_conversion_unit2.SelectedValue = cmbconversionunit2;
                        }
                        catch
                        {
                            cmb_conversion_unit2.SelectedValue = 0;
                        }

                        try
                        {
                            cmb_conversion_unit3.SelectedValue = cmbconversionunit3;
                        }
                        catch
                        {
                            cmb_conversion_unit3.SelectedValue = 0;
                        }
                    }

                    else if (lblname == "4")
                    {
                        try
                        {
                            if (id == 0)
                            {
                                cmb_costcenter.SelectedValue = mid;
                            }
                            else
                            {
                                cmb_costcenter.SelectedValue = id.ToString();
                            }
                        }
                        catch
                        {
                            cmb_costcenter.SelectedValue = 0;
                        }
                    }

                    else if (lblname == "5")
                    {
                        try
                        {
                            if (id == 0)
                            {
                                cmb_warehouse.SelectedValue = mid;
                            }
                            else
                            {
                                cmb_warehouse.SelectedValue = id.ToString();
                            }

                        }
                        catch
                        {
                            cmb_warehouse.SelectedValue = 0;
                        }
                    }

                }
                catch { }


            }
        }

        private void lbl_purchaseunit_DoubleClick(object sender, EventArgs e)
        {
            LoadTextboxUnit(cmb_purchase_unit,"8");
        }

        private void lbl_saleunit_DoubleClick(object sender, EventArgs e)
        {
            LoadTextboxUnit(cmb_sale_unit,"8");
        }

        private void lbl_costcenter_DoubleClick(object sender, EventArgs e)
        {
            LoadTextboxUnit(cmb_sale_unit, "4");
        }

        private void lbl_warehouse_DoubleClick(object sender, EventArgs e)
        {
            LoadTextboxUnit(cmb_sale_unit, "5");
        }


    }



}
