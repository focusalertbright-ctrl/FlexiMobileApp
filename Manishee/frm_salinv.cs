
using Newtonsoft.Json.Linq;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services.Description;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Net.Mime.MediaTypeNames;



//using static System.Windows.Forms.VisualStyles.VisualStyleElement;




namespace Manishee
{
    public partial class frm_salinv : Form
    {

        public static frm_salinv instance;
        public int payamentid = 0;

        
        

        ICommonFunctions icomon = new CommonFunctionClass();

        Ibilladjust billadj = new fl_billadjust();

        IData dlist = new fl_dataClass();

        Iheader ihead = new HeaderClass();

        GetRegistryValues getreg = new GetRegistryValues();
        ILicensedetails ilcen = new LicensedetailsClass();


        Isearchorder searchorder = new search();

        
        Iserialnotrack serialTrack = new fl_serialtrack();

        IProductmasterforpname iproductitm = new productmasterpname();
        

        int leaveflg = 0;

        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl tb;

        int cbflg = 0;

        String transaction_salesinvoicesettings = "fl_salesinvoicetransactionsettings";
        String costcenter_mastersettings = "fl_costcentermastersettings";
        String warehouse_mastersettings = "fl_warehousemastersettings";
        
        String transaction_attachheader = "fl_attachheader";
        String footnme = "";

        String fdebitaccdef = "";
        String fcreditAccdef = "";
        String costcenterdef = "";
        String warehousedef = "";

        int currencyid = 0;
        int custmerflag = 0;
        int warehouseflag = 0;
        int accountflag = 0;

        String costcentertitle = "";
        String warehousetitle = "";

        int sflag = 0;
        int costcenterflag = 0;
        int unitflag = 1;
        int taxflagchange = 1;

        int finyid = 0;

        int userid = 0;

        int roleid = 0;

        String accset = "";

        String visfalseaccstindex = "";

        String vistruecount = "";

        
        int cnt = 0;
        
        int visfalseindexcnt = 0;

        String accst="";

        String etran = "";

        String footersettings = "";

        int vouchertype = 0;

        String vouchername = "";

        String type = "";

        int froundoff = 0;

        int froundoffaccpost = 0;
        int savefroundoffaccpost = 0;

        int summaryflag = 0;

        List<int> arr = new List<int>();

        int decvalues = 0;
        String dcm = "";

        
        int formtflag = 0;
        int searchcolindex = 0;
        String colsearchname = "";

        String decimalzerovalue = "";

        

        String insertper = "";
        String insertvalue = "";

        String accpostcolname = "";
        String accpostvalue = "";

        String perscreendata = "";
        String valscreendata = "";

        String extracolname = "";
        String extravalues = "";

        int loadingflag=0;

        DataTable dt=new DataTable();

        DataTable dtcustom = new DataTable();

        int datatablecount = 0;
        

        String duedate = "";

        String date = "";

        Double taxable = 0;

        int extracount = 0;

        int compid = 0;

        int shiptoid = 0;

        int state = 0;

        int seqid = 0;

        int customer = 0;

        int acctype = 0;

        int taxpayer = 0;

        int businesstype = 0;

        int limit = 0;

        int creddays = 0;

        int account = 0;

        int pricebooid = 0;

        int costcenter = 0;

        int warehouse = 0;

        int paymtterms = 0;

        Double debitamount = 0;

        int ffproductid = 0;

        int producttype = 0;

        int productcategory = 0;

        int valuationmethd = 0;

        int counter = 0;

        int brand = 0;

        int productloc = 0;

        int medicalcategory = 0;

        int schedule = 0;

        int pharmacology = 0;

        int formulation = 0;

        int manufacturer = 0;

        Double creditamount = 0;

        int firstrowflags = 0;

        int agent = 0;

        int salesman = 0;

        int customid = 0;
        int screenid = 0;
        int custombid = 0;
        int batchid = 0;

        int finanupdate = 0;

        int finanvupdate = 0;

        public int suspendflag = 0;

        int schemeid = 0;

        int serialnoid = 0;

        int reservid = 0;

        int reservflag = 0;

        double exchanggerate = 0;

        int makereceipt = 0;

        int tax = 0;

        int unit = 0;

        Double conv = 0;

        int baseunit = 0;

        Double qty = 0;

        Double qty2 = 0;

        Double postqty = 0;

        Double freeqty = 0;

        int isinclusivetax = 0;

        Double ffrate = 0;

        Double ffgross = 0;


        int billoff = 0;

        Double mrp = 0;

        int tag0 = 0;
        int tag1 = 0;
        int tag2 = 0;
        int tag3 = 0;
        int tag4 = 0;
        int tag5 = 0;
        int tag6 = 0;
        int tag7 = 0;
        int tag8 = 0;
        int tag9 = 0;
        int tag10 = 0;
        int link = 0;
        int link1 = 0;
        int link2 = 0;
        int link3 = 0;
        int link4 = 0;
        int link5 = 0;
        int link6 = 0;
        int link7 = 0;
        int link8 = 0;
        int link9 = 0;

        int addition1 = 0;
        int addition2 = 0;
        int addition3 = 0;
        int addition4 = 0;
        int addition5 = 0;
        int addition6 = 0;
        int addition7 = 0;
        int addition8 = 0;
        int addition9 = 0;
        int addition10 = 0;
        int addition11 = 0;
        int addition12 = 0;
        int addition13 = 0;
        int addition14 = 0;
        int addition15 = 0;

        int prodtflag = 1;

        Double saveroff = 0;

        int hid = 0;

        List<string> accpostarr = new List<string>();

       

        int closedgvrowcntflag = 0;

        

        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        frm_message dfrmu = new frm_message("Deleted Sucessfully");
        frm_message Suspfrm = new frm_message("Suspended Sucessfully");
        frm_message mfrmrs = new frm_message("Resaved Sucessfully");

        String vouchvalues = "";

        int savdata = 0;

        int indexfirstid = 0;

        public int SaveorSuspendFlag = 0;

        String accsign = "";
        String inventorysign = "";
        String asign = "";
        String isign = "";

        String customtable = "";
        String extratables = "";


        String customerordernochk = "";

        string cellclickn = "";

        int bid = 0;
        int maxbid = 0;
        int rid = 0;

        int prevnextflag = 0;


        
        int grpchk = 0;
        int ccid = 0;
        int whid = 0;

        List<DGVHelper> proware = new List<DGVHelper>();

        String GetDate = "";

        int newcflag = 0;

        int costcenterwiseflg = 0;

        int costids = 0;

        int costcenlflag = 0;

        int editflag = 0;

        int editindex = 0;

        int edtindex = 0;

        int rowdflag = 0;
        int rowinsertflg = 0;

        int Editflg = 0;
        int saveflg = 0;
        int suspndflg = 0;
        int deleteflg = 0;
        int printflg = 0;
        int user_allow_negative_stock = 0;

        int currenttabpage = 0;

        int adminflag = 0;
        int adminvflag = 0;

        String unitinfo = "";

        int printsetflg = 0;

        
        int uroweditflag = 0;

        
        List<DGVList> list = new List<DGVList>();

        List<DGVgrosslist> grosslist = new List<DGVgrosslist>();

        List<DGVSaveBodylist> SaveBodylist = new List<DGVSaveBodylist>();


        List<DGVpreloadchk> preloadchk = new List<DGVpreloadchk>();

        List<DGVmandatorychk> mandatorychk = new List<DGVmandatorychk>();

        List<Footer> footerlist = new List<Footer>();

        
        List<DGVExtraInfo> ExtraListInfo = new List<DGVExtraInfo>();
        
        

        int voucherfdflg = 0;

        public int continrflg = 0;

        public String reportfinid = "";
        public String reportvno = "";


        bool clsflg = false;

        public int reportfbid = 0;

        int rowsel = 0;

        bool picloadflg = false;

        int threadflg = 0;

        int duedtflg = 0;

        int paymntflg = 0;

        int orderflg = 0;

        Double linkqty = 0;


        String qtycolsername = "";

        

        int qtycolnmeflg = 0;

        int linkstatflg = 0;

        int netflagggg = 0;

        int grosspayrecflg = 1;


        int add4value = 0;

        public int v=0;

        public static string payacc = "";


        public static double paydebitamnt=0;

        public static string paydate = "";

        public static int payrid=0;

        public static string paysign = "";

        public static String paydecimalzerovalue = "";


        int voufail = 0;

        public DataGridView dgvscreendata;


        private bool validateWithKeyboard = false;


        public int billfocustxtflag = 0;

        public ComboBox _combobox;

        private TransportTabBuilder transportTabBuilder;

        int einvoiceflg = 0;
        int ewayflg = 0;
        int eexportflg = 0;


        String SellerDtlsgst = "";
        String SellerDtlsname = "";
        String SellerDtlsaddress = "";
        String SellerDtlslocation = "";
        String SellerDtlspin = "";
        String SellerDtlsstcd = "";
        String BuyerDtlsGstin = "";
        String BuyerDtlsLglNm = "";
        String BuyerDtlsAddr1 = "";
        String BuyerDtlsLoc = "";
        String BuyerDtlsPin = "";
        String BuyerDtlsPos = "";
        String BuyerDtlsStcd = "";
        String ShipDtlsGstin = "";
        String ShipDtlsLglNm = "";
        String ShipDtlsTrdNm = "";
        String ShipDtlsAddr1 = "";
        String ShipDtlsAddr2 = "";
        String ShipDtlsLoc = "";
        String ShipDtlsPin = "";
        String ShipDtlsStcd = "";

        Button btn_einv;

        public frm_salinv(int voucherind)
        {
            InitializeComponent();
            instance = this;

            vouchertype = voucherind;

            
        }




        


        

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        
        
        

        

       

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void textBox18_TextChanged(object sender, EventArgs e)
        {

        }

        

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void textBox26_TextChanged(object sender, EventArgs e)
        {

        }

        private void label35_Click(object sender, EventArgs e)
        {

        }

        

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkb_add_shipping.Checked == true)
            {
                if ((voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6))
                {
                    cmb_shipto.Visible = true;
                }
               
            }
            else
            {
                cmb_shipto.Visible = false;
                cmb_shipto.SelectedValue = 0;
            }
        }

        private void textBox29_TextChanged(object sender, EventArgs e)
        {

        }

        

        

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
            {
                try
                {
                    if (cmb_payment_terms.SelectedItem == "Online Transfer")
                    {
                        if ((dgv_salinv.Columns["fextra1"].HeaderText == "cash no") || (dgv_salinv.Columns["fextra2"].HeaderText == "cash date"))
                        {
                            dgv_salinv.Columns["fextra1"].Visible = true;
                            dgv_salinv.Columns["fextra2"].Visible = true;
                        }
                        dgv_salinv.Columns["fextra1"].HeaderText = "Reference No";
                        dgv_salinv.Columns["fextra2"].HeaderText = "Reference Date";

                        cleardgvextra();
                    }
                    else if (cmb_payment_terms.SelectedItem == "Cheque")
                    {
                        if ((dgv_salinv.Columns["fextra1"].HeaderText == "cash no") || (dgv_salinv.Columns["fextra2"].HeaderText == "cash date"))
                        {
                            dgv_salinv.Columns["fextra1"].Visible = true;
                            dgv_salinv.Columns["fextra2"].Visible = true;
                        }

                        dgv_salinv.Columns["fextra1"].HeaderText = "Cheque No";
                        dgv_salinv.Columns["fextra2"].HeaderText = "Cheque Date";

                        cleardgvextra();
                        
                    }
                    else
                    {
                        dgv_salinv.Columns["fextra1"].HeaderText = "cash no";
                        dgv_salinv.Columns["fextra2"].HeaderText = "cash date";

                        dgv_salinv.Columns["fextra1"].Visible = false;
                        dgv_salinv.Columns["fextra2"].Visible = false;

                        cleardgvextra();
                    }
                }
                catch
                {

                }
            }
            else
            {



                int creddays = icomon.GetCreditDays(cmb_payment_terms.SelectedValue.ToString());

                try
                {
                    if (creddays != 0)
                    {

                        if (paymntflg != int.Parse(cmb_payment_terms.SelectedValue.ToString()))
                        {
                            if (duedtflg == 0)
                            {
                                DateTime currdt = new DateTime();

                                currdt = dt_duedate.Value.Date;

                                currdt = currdt.AddDays(creddays);

                                String curr = currdt.Date.ToString("dd-MM-yyyy");

                                curr = curr.Replace("-", "/");

                                dt_duedate.Text = curr;
                            }
                        }
                    }

                    paymntflg = int.Parse(cmb_payment_terms.SelectedValue.ToString());
                }
                catch { }
            }
            
        }


        public void cleardgvextra()
        {
            for (int i = 0; i < dgv_salinv.Rows.Count; i++)
            {
                dgv_salinv.Rows[i].Cells["fextra1"].Value = "";
                dgv_salinv.Rows[i].Cells["fextra2"].Value = "";
            }
        }

        /*protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((keyData == Keys.Enter))
            {

                SendKeys.Send("{Tab}");
                return true;
            }
            

            //for the rest of the keys, proceed as normal
            return base.ProcessCmdKey(ref msg, keyData);
        }*/




       

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            try
            {
                Keys key = keyData & Keys.KeyCode;

                // =====================================================
                // TAB / ENTER
                // =====================================================
                if (key == Keys.Tab || key == Keys.Enter)
                {
                    // Check current DataGridView cell
                    if (dgv_salinv != null &&
                        dgv_salinv.CurrentCell != null)
                    {
                        // =============================================
                        // READONLY CELL
                        // =============================================
                        if (dgv_salinv.CurrentCell.ReadOnly)
                        {
                            validateWithKeyboard = false;
                        }
                        // =============================================
                        // EDITABLE CELL
                        // =============================================
                        else
                        {
                            validateWithKeyboard = true;
                        }
                    }
                    else
                    {
                        validateWithKeyboard = false;
                    }


                    // =================================================
                    // ENTER = TAB
                    // =================================================
                    if (key == Keys.Enter)
                    {

                        // EXCEPTION: Let address textboxes handle Enter normally (for new lines)
                        if (this.ActiveControl == transportTabBuilder.txt_despatchaddress1 || this.ActiveControl == transportTabBuilder.txt_despatchaddress2)
                        {
                           return base.ProcessCmdKey(ref msg, keyData);
                        }

                        SendKeys.Send("{TAB}");

                        return true;
                    }


                    // =================================================
                    // TAB
                    // Let Windows/DataGridView handle normal Tab
                    // =================================================
                    return base.ProcessCmdKey(ref msg, keyData);
                }


                // =====================================================
                // OTHER KEYS
                // =====================================================
                return base.ProcessCmdKey(ref msg, keyData);
            }
            catch
            {
                validateWithKeyboard = false;

                return base.ProcessCmdKey(ref msg, keyData);
            }
        }




        private void frm_salinv_Load(object sender, EventArgs e)
        {

            

            

        }

        

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }



        


        
        private void frm_salinv_Load_1(object sender, EventArgs e)
        {
            /* int screenWidth = Screen.PrimaryScreen.Bounds.Width;
              int screenHeight = Screen.PrimaryScreen.Bounds.Height;
              int defaultFormWidth = 1651;
              int defaultFormHeight = 842;

              if (screenWidth != 1920 && screenHeight != 1080)
              {
                  Rectangle bounds = this.Bounds;
                  int formWidth = 1242;
                  int formHeight = 710;


                  this.Bounds = new Rectangle(bounds.X, bounds.Y, formWidth, formHeight);
                  this.MaximumSize = new Size(formWidth, formHeight);
                  this.MinimumSize = new Size(formWidth, formHeight);
              }*/

            //2026

            DataTable dteinvoiceeway = icomon.getEinvoiceEwayview(vouchertype, "fl_gstvouchertype", "fvouchertype");

            if (dteinvoiceeway.Rows.Count > 0)
            {
                DataTable dteinvoiceewayconfig = icomon.getEinvoiceEwayview(1, "fl_gstconfiguration", "fmasterid");

                if (dteinvoiceewayconfig.Rows.Count > 0)
                {
                    String ewayactive = dteinvoiceewayconfig.Rows[0]["fcol2"].ToString();

                    String einvactive = dteinvoiceewayconfig.Rows[0]["fcol3"].ToString();

                    transportTabBuilder = new TransportTabBuilder();
                    if (ewayactive == "1")
                    {
                        transportTabBuilder.BuildTransportTab(tabControl_header);

                        ewayflg = 1;

                        

                    }
                    if (einvactive == "1")
                    {
                        transportTabBuilder.BuildEinvoiceTab(tabControl_header);

                        icomon.LoadCity(transportTabBuilder.cmb_despatchcity);
                        icomon.LoadState(transportTabBuilder.cmb_despatchstate);

                        einvoiceflg = 1;


                    }

                    DataRow row = dteinvoiceeway
    .AsEnumerable()
    .FirstOrDefault(r => r["fbusinesstype"].ToString() == "EXP");

                    if (row != null)
                    {
                        eexportflg = 1;
                        transportTabBuilder.BuildTransportTabExport(tabControl_header);
                    }

                    
                   


                    


                }
            }
            //2026

            lbl_whatsapp.Text = "";
            lbl_prodcuct_list.Text = "";
            lbl_customer_list.Text = "";
            lbl_account_list.Text = "";
            if (frm_main.instance.lbl_versioncontrol.Text == "1.1")
            {
                btn_barcode.Visible = false;
                
            }

             int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;



            // Default resolution (1920x1080)
            int defaultScreenWidth = 1920;
            int defaultScreenHeight = 1080;

            // Default form size (1651x842) for 1920x1080 resolution
            int defaultFormWidth = 1651;
            int defaultFormHeight = 842;

            // Size to use for other resolutions (1242x710)
            int fallbackFormWidth = 1242;
            int fallbackFormHeight = 710;

            // If the screen resolution is 1920x1080, keep the form size constant
            if (screenWidth == defaultScreenWidth && screenHeight == defaultScreenHeight)
            {
                // No change needed for default resolution
                this.Bounds = new Rectangle(this.Bounds.X, this.Bounds.Y, defaultFormWidth, defaultFormHeight);
            }
            else if (screenWidth == 1680 && screenHeight == 1050)
            {
                this.Bounds = new Rectangle(this.Bounds.X, this.Bounds.Y, defaultFormWidth, defaultFormHeight);
            }
            else if (screenWidth == 2000 && screenHeight == 1125)
            {
                this.Bounds = new Rectangle(this.Bounds.X, this.Bounds.Y, defaultFormWidth, defaultFormHeight);
            }
            else if (screenWidth == 1440 && screenHeight == 900)
            {
                this.Bounds = new Rectangle(this.Bounds.X, this.Bounds.Y, fallbackFormWidth, fallbackFormHeight);
            }
            
          
            else
            {
                // Set to a fallback size for all resolutions other than 1920x1080
                this.Bounds = new Rectangle(this.Bounds.X, this.Bounds.Y, fallbackFormWidth, fallbackFormHeight);
            }

            // Optionally set maximum and minimum sizes for the form (to prevent it from becoming too small or large)
            this.MaximumSize = new Size((int)(defaultFormWidth * 2), (int)(defaultFormHeight * 2));
            this.MinimumSize = new Size((int)(defaultFormWidth * 0.5), (int)(defaultFormHeight * 0.5));


            KeyPreview = true;

            
            try
            {
                
                pnl_loading.Hide();
                pnl_loading.Location = new Point(txt_customer_order_no.Location.X, txt_customer_order_no.Location.Y);
                pictureBox1.Image = Properties.Resources.ManisheeLoad;
                
                
            }
            catch
            {

            }
            

            
            lbl_tcsperval.Text = "";
            lbl_overalldisperval.Text = "";
            lbl_overallfreightperval.Text = "";

            grp_productnamebox.Visible = true;
            

            if ((vouchertype >= 1) && (vouchertype < 101))//purchase bill
            {
                lab_invoice_no.Text = "Document No";
                lab_sales_ac.Text = "Purchase A/c";
                lab_customer.Text = "Vendor";
                lab_customer_order_no.Text = "Bill No";
                lab_customer_order_date.Text = "Bill Date";
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Purchase Bill";


                voucherfdflg = 1;

                lab_invoice_date.Text = "Date";

                

                int enable = icomon.LoadLinkEnable("4", "fenable");

                if (enable == 1)
                {
                    btn_link.Visible = true;
                }
                enable = icomon.LoadLinkEnable("6", "fenable");
                if (enable == 1)
                {
                    btn_link.Visible = true;
                }

                billfocustxtflag = 0;

            }
            if ((vouchertype > 2999) && (vouchertype < 3101)) //>= 2999 sales invoice
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Sales Invoice";


                voucherfdflg = 2;

                

                int enable = icomon.LoadLinkEnable("2", "fenable");

                if (enable == 1)
                {
                    btn_link.Visible = true;
                }
                enable = icomon.LoadLinkEnable("3", "fenable");
                if (enable == 1)
                {
                    btn_link.Visible = true;
                }

                billfocustxtflag = 0;
            }

            if ((vouchertype >= 101) && (vouchertype < 201)) //sales return
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                lab_customer_order_no.Text = "Invoice No";
                lab_customer_order_date.Text = "Invoice Date";

                vouchername = "Sales Return";

                voucherfdflg = 3;

                

                lab_invoice_no.Text = "Return No";
                lab_invoice_date.Text = "Return Date";

                billfocustxtflag = 1;
            }

            if ((vouchertype >= 201) && (vouchertype < 301)) //Opening Stock
            {
                lab_invoice_no.Text = "Document No";
                lab_sales_ac.Text = "Purchase A/c";
                lab_customer.Text = "Vendor";

                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Opening Stock";

                voucherfdflg = 4;

                

                lab_invoice_date.Text = "Date";

                
            }

            if ((vouchertype >= 301) && (vouchertype < 401)) //Stock excess
            {
                lab_invoice_no.Text = "Document No";
                lab_sales_ac.Text = "Purchase A/c";
                lab_customer.Text = "Vendor";

                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Stock Excess";

                voucherfdflg = 5;

                lab_invoice_date.Text = "Date";

                
            }

            if ((vouchertype >= 1001) && (vouchertype < 1101))//stock shortage
            {
                lab_invoice_no.Text = "Document No";
                lab_sales_ac.Text = "Purchase A/c";
                lab_customer.Text = "Vendor";

                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Stock Shortage";


                voucherfdflg = 6;

                lab_invoice_date.Text = "Date";

               

            }

            if ((vouchertype >= 3101) && (vouchertype < 3201))//Purchase return
            {
                lab_sales_ac.Text = "Purchase A/c";
                lab_customer.Text = "Vendor";
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Purchase Return";

                lab_customer_order_no.Text = "Invoice No";
                lab_customer_order_date.Text = "Invoice Date";


                voucherfdflg = 7;

                

                lab_invoice_no.Text = "Return No";
                lab_invoice_date.Text = "Return Date";

                billfocustxtflag = 1;

            }

            if ((vouchertype >= 3201) && (vouchertype < 3301)) //Estimation
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Estimation";


                voucherfdflg = 8;

                lab_invoice_no.Text = "Estimation No";
                lab_invoice_date.Text = "Estimation Date";

                billfocustxtflag = 0;
            }

            if ((vouchertype >= 501) && (vouchertype < 601))//Purchase Order
            {
                lab_invoice_no.Text = "Document No";
                lab_sales_ac.Text = "Purchase A/c";
                lab_customer.Text = "Vendor";
                
                
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Purchase Order";


                voucherfdflg = 9;

                lab_invoice_no.Text = "Purchase Order No";
                lab_invoice_date.Text = "Purchase Order Date";

                billfocustxtflag = 0;

            }

            if ((vouchertype >= 601) && (vouchertype < 701))//Material Receipt Note
            {
                lab_invoice_no.Text = "Document No";
                lab_sales_ac.Text = "Purchase A/c";
                lab_customer.Text = "Vendor";
                
                
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Material Receipt Note";


                voucherfdflg = 10;

                lab_invoice_no.Text = "MRN No";
                lab_invoice_date.Text = "MRN Date";


                int enable = icomon.LoadLinkEnable("5", "fenable");

                if (enable == 1)
                {
                    btn_link.Visible = true;
                }

                billfocustxtflag = 0;

            }

            if ((vouchertype >= 3301) && (vouchertype < 3401)) //Sales Order
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Sales Order";


                voucherfdflg = 11;

                orderflg = 11;

                lab_invoice_no.Text = "Sales Order No";
                lab_invoice_date.Text = "Sales Order Date";


                int enable = icomon.LoadLinkEnable("1", "fenable");

                if (enable == 1)
                {
                    btn_link.Visible = true;
                }

                billfocustxtflag = 0;

            }

            if ((vouchertype >= 3401) && (vouchertype < 3501)) //Delivery Note
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Delivery Note";


                voucherfdflg = 12;

                lab_invoice_no.Text = "Delivery Note No";
                lab_invoice_date.Text = "Delivery Note Date";


                billfocustxtflag = 0;

            }
            if ((vouchertype >= 3501) && (vouchertype < 3601)) //Sales Quotation
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Sales Quotation";


                voucherfdflg = 13;

                lab_invoice_no.Text = "Quotation No";
                lab_invoice_date.Text = "Quotation Date";

                billfocustxtflag = 0;

            }
            if ((vouchertype >= 3601) && (vouchertype < 3701)) //Link Closed Entry
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Link Closed Entry";


                voucherfdflg = 14;

                billfocustxtflag = 0;

            }

            if ((vouchertype >= 701) && (vouchertype < 801)) //Receipts
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Receipts";

                lab_payment_terms.Text = "Payment Type";

                lab_customer_order_no.Text = "Customer Bank";

                lab_sales_ac.Text = "Cash/Bank";

                lab_customer.Text = "Account";

                lab_invoice_no.Text = "Receipt No";

                lab_invoice_date.Text = "Receipt Date";

                

                voucherfdflg = 15;

                grp_productnamebox.Visible = false;

                btn_summary.Visible = false;

                billfocustxtflag = 1;

            }

            if ((vouchertype >= 3701) && (vouchertype < 3801)) //Payments
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Payments";

                lab_payment_terms.Text = "Payment Type";

                lab_sales_ac.Text = "Cash/Bank";

                lab_customer.Text = "Account";

                lab_invoice_no.Text = "Payment No";

                lab_invoice_date.Text = "Payment Date";

                

                voucherfdflg = 16;

                grp_productnamebox.Visible = false;

                btn_summary.Visible = false;

                billfocustxtflag = 1;

            }



            if ((vouchertype >= 3801) && (vouchertype < 3901)) //Petty Cash
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Petty Cash";

                lab_payment_terms.Text = "Payment Type";

                lab_sales_ac.Text = "Cash/Bank";

                lab_customer.Text = "Account";

                lab_invoice_no.Text = "Petty Cash No";

                lab_invoice_date.Text = "Petty Cash Date";

                

                voucherfdflg = 17;


                grp_productnamebox.Visible = false;

                btn_summary.Visible = false;

                billfocustxtflag = 1;
            }


            if ((vouchertype >= 3901) && (vouchertype < 4001))
            {
                lab_invoice_no.Text = "Document No";
                
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Journal";

                voucherfdflg = 18;

                lab_invoice_no.Text = "Journal No";
                lab_invoice_date.Text = "Journal Date";

                grp_productnamebox.Visible = false;


                billfocustxtflag = 1;

            }

            if ((vouchertype >= 801) && (vouchertype < 901))
            {
                lab_invoice_no.Text = "Document No";

                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Contra";

                voucherfdflg = 19;

                lab_invoice_no.Text = "Contra No";
                lab_invoice_date.Text = "Contra Date";

                grp_productnamebox.Visible = false;

                billfocustxtflag = 1;

            }

            if ((vouchertype >= 4001) && (vouchertype < 4101))//Debit Note
            {
                lab_sales_ac.Text = "Credit A/c";
                lab_customer.Text = "Debit A/c";
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Debit Note";

                lab_customer_order_no.Text = "Invoice No";
                lab_customer_order_date.Text = "Invoice Date";


                voucherfdflg = 20;

                lab_invoice_no.Text = "Debit No";
                lab_invoice_date.Text = "Debit Date";

                billfocustxtflag = 1;
            }

            if ((vouchertype >= 901) && (vouchertype < 1001)) //Credit Note
            {
                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                lab_sales_ac.Text = "Debit A/c";
                lab_customer.Text = "Credit A/c";

                lab_customer_order_no.Text = "Invoice No";
                lab_customer_order_date.Text = "Invoice Date";

                vouchername = "Credit Note";

                voucherfdflg = 21;

               

                lab_invoice_no.Text = "Credit No";
                lab_invoice_date.Text = "Credit Date";

                billfocustxtflag = 1;
            }


            if ((vouchertype >= 4201) && (vouchertype < 4301)) //Opening Balance
            {
                lab_invoice_no.Text = "Document No";

                customtable = "fl_customheader" + vouchertype + "";
                extratables = "fl_extrabody" + vouchertype + "";

                vouchername = "Opening Balance";

                voucherfdflg = 22;

                lab_invoice_no.Text = "Opening Balance No";
                lab_invoice_date.Text = "Opening Balance Date";

                grp_productnamebox.Visible = false;

                billfocustxtflag = 1;

            }



            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
            {
                netflagggg = 1;
            }
            
            string bn = "";
            bn = frm_main.instance.lbl_rights.Text;
            btn_allowuser.Visible = false;
            
            try
            {
               
                try
                {
                    vistruecount = icomon.GetString(transaction_salesinvoicesettings, vouchertype, "fdgvcount");

                    if (vistruecount == "")
                    {
                        

                        frm_salesinvoice_transactionsettings Transset = new frm_salesinvoice_transactionsettings(vouchertype,1);

                        Transset.StartPosition = FormStartPosition.Manual;
                        Transset.Left = 100;
                        Transset.Top = 70;
                        

                        Transset.ShowDialog();

                        int r_value = Transset.r_value;
                        if (r_value == 0)
                        {
                            clsflg = true;

                            this.Close();
                        }
                        else
                        {
                            vistruecount = icomon.GetString(transaction_salesinvoicesettings, vouchertype, "fdgvcount");
                        }
                        
                    }

                    
                        String chksigns = icomon.GetVoucherTypeDetails(vouchertype);

                        if (chksigns != "")
                        {
                            accsign = icomon.Settingvalue(chksigns, "AccountSign=");
                            inventorysign = icomon.Settingvalue(chksigns, "InventorySign=");
                        }
                    

                    //vouchernumberload
                    String yearid = "";
                    try
                    {
                        
                        yearid = frm_main.instance.lbl_finid.Text;

                    }
                    catch
                    {
                        yearid = "";
                    }

                    //Load From Report
                    if (continrflg == 2)
                    {
                        yearid = reportfinid;
                    }
                    //Load From Report

                    finyid = 0;
                    try
                    {
                        finyid = int.Parse(yearid);
                    }
                    catch
                    {
                        finyid = 0;
                    }

                    userid = 0;
                    try
                    {
                        userid = int.Parse(frm_main.instance.usrid);
                    }
                    catch
                    {
                        userid = 0;
                    }

                    
                    roleid = 0;
                    try
                    {
                        roleid = int.Parse(frm_main.instance.rolid);
                    }
                    catch
                    {
                        roleid = 0;
                    }


                   
                    cnt = int.Parse(vistruecount);

                    accst = icomon.GetString(transaction_salesinvoicesettings, vouchertype, "fdgvsettings");

                    pnl_custom_summary.Visible = false;

                    icomon.LoadState(cmb_Place_fo_supply);

                    if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                    {
                        cmb_payment_terms.Items.Add("");
                        cmb_payment_terms.Items.Add("Online Transfer");
                        cmb_payment_terms.Items.Add("Cheque");
                        cmb_payment_terms.Items.Add("Cash");
                    }
                    else
                    {
                        icomon.Loadpaymentterms(cmb_payment_terms);
                    }

                    

                    icomon.LoadCurrency(cmb_currency);

                    //icomon.LoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch");//product master load

                    icomon.LoadTaxmasterForDgvCmb(ftax, "flview_taxmaster");

                    icomon.LoadPriceBook(cmb_pricebook);//load pricebook

                    cmb_pricebook.SelectedValue = 1;

                  
                }
                catch
                {

                }

                try
                {

                    

                    costcentertitle = "";

                    costcentertitle = icomon.GetMasterCustomField("fTitle", costcenter_mastersettings);

                    warehousetitle = "";

                    warehousetitle = icomon.GetMasterCustomField("fTitle", warehouse_mastersettings);


                    



                    String title = "";

                    accset = icomon.GetTransactionISettings(vouchertype);

                    title = icomon.Settingvalue(accset, "fTitle=");


                    if (voucherfdflg != 15 && voucherfdflg != 16 && voucherfdflg != 17 && voucherfdflg != 18 && voucherfdflg != 19 && voucherfdflg != 22)
                    {
                        productnameclear();

                    }



                    // user restriction 

                    try
                    {
                        if (userid == 1)
                        {
                            btn_allowuser.Visible = true;
                            saveflg = 1;
                            Editflg = 1;
                            printflg = 1;
                            suspndflg = 1;
                            deleteflg = 1;
                            user_allow_negative_stock = 0;

                            adminflag = 1;
                        }
                        else
                        {

                            string[] separators = { ";" };

                            String[] strlists = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);

                            int ac = strlists.Count();

                            
                            if (title != "")
                            {
                                vouchername = title;
                            }
                            

                            string nmes = "";
                            UserControlSettings(ac, nmes, strlists);

                            adminflag = 0;

                        }


                    }
                    catch
                    {

                    }



                    if (title != "")
                    {
                        lab_salesinvoice.Text = title;

                        this.Text = title;



                        String cvisiblechk = icomon.GetTransactionCustomization(tab_custom, tab_custom1, vouchertype, accset);

                        String avisiblechk = icomon.GetTransactionAttachmentCustomization(tab_attachments, vouchertype, accset);



                        if (cvisiblechk == "Yes")
                        {

                            tab_custom.Text = "Custom";

                            tab_custom1.Text = "";
                        }

                        else if (cvisiblechk == "Morethan15")
                        {
                            tab_custom.Text = "Custom";

                            tab_custom1.Text = "Custom1";

                        }
                        else
                        {
                            tab_custom.Text = "";

                            tab_custom1.Text = "";
                        }

                        if (avisiblechk == "Yes")
                        {
                            tab_attachments.Text = "Attachment";

                        }
                        else
                        {
                            tab_attachments.Text = "";
                        }
                    }
                    else
                    {
                        tab_custom.Text = "";

                        tab_custom1.Text = "";

                        tab_attachments.Text = "";
                    }

                        

                        fdebitaccdef = icomon.Settingvalue(accset, "fdebitAccdef=");

                        
                      
                        String fdebitaccview = icomon.Settingvalue(accset, "fdebitAccview=");

                        
                        if (fdebitaccview == "1")
                        {
                            
                            cmb_customer.Enabled = false;
                        }
                        else if (fdebitaccview == "2")
                        {
                            lab_customer.Visible = false;
                            cmb_customer.Visible = false;
                           
                        }
                        else
                        {
                            cmb_customer.Enabled = true;
                            
                        }


                            LoadCustomerMaster("");

                            custmerflag = 0;

                        if (fdebitaccview == "2")
                        {
                            if (fdebitaccdef == "0")
                            {


                                custmerflag = 1;
                            }
                            else
                            {
                                

                                custmerflag = 1;


                            }
                        }


                        fcreditAccdef = icomon.Settingvalue(accset, "fcreditAccdef=");

                       
                        


                        String fcreditAccview = icomon.Settingvalue(accset, "fcreditAccview=");

                        if (fcreditAccview == "1")
                        {
                            cmb_sales_ac.Enabled = false;
                        }

                        else if (fcreditAccview == "2")
                        {
                            lab_sales_ac.Visible = false;
                            cmb_sales_ac.Visible = false;
                           
                        }
                        else
                        {
                            cmb_sales_ac.Enabled = true;
                           
                        }

                        
                        LoadAccountMaster("");
                        accountflag = 0;

                        if (fcreditAccview == "2")
                        {
                            
                            if (fcreditAccdef == "0")
                            {
                                

                                accountflag = 1;
                            }
                            else
                            {
                                

                                accountflag = 1;
                            }
                        }

                        costcenterdef = icomon.Settingvalue(accset, "fcostcenterdef=");

                        

                        String costcenterview = icomon.Settingvalue(accset, "fcostcenterview=");

                        if (costcentertitle != "")
                        {
                            lbl_costcenter.Text = costcentertitle;
                        }
                        else
                        {
                            lbl_costcenter.Text = lbl_costcenter.Text;
                        }

                        if (costcenterview == "0")
                        {
                            
                            cmb_costcenter.Enabled = true;
                           
                        }

                        if (costcenterview == "1")
                        {
                            cmb_costcenter.Enabled = false;
                            
                        }

                        else if (costcenterview == "2")
                        {
                            lbl_costcenter.Visible = false;
                            cmb_costcenter.Visible = false;
                          
                        }

                        else if (costcenterview == "3")
                        {
                            lbl_costcenter.Visible = false;
                            cmb_costcenter.Visible = false;
                            
                        }

                        
                            LoadCostCenterMaster();
                            costcenterflag = 0;

                            

                        
                        if (costcenterview == "3")
                        {
                            if (costcenterdef == "0")
                            {
                               

                                costcenterflag = 1;
                            }
                            else
                            {
                                

                                costcenterflag = 1;
                            }
                        }
                        else if (costcenterview == "2")
                        {
                            costcenterflag = 2;
                        }

                        

                        costcenterwiseflg = icomon.GetCostCenterVnoDetails(vouchertype, finyid);

                        int costids = 0;

                        ccid = 0;
                        if (costcenterflag == 0 || costcenterflag == 2)
                        {
                            if (costcenterwiseflg > 0)
                            {

                                
                                try
                                {
                                    ccid = int.Parse(frm_main.instance.lbl_cost_center.Text);
                                }
                                catch
                                {
                                    ccid = 0;
                                }

                                try
                                {
                                    cmb_costcenter.SelectedValue = ccid;
                                }
                                catch
                                {
                                    cmb_costcenter.SelectedValue = "0";
                                }

                                costids = 0;
                                try
                                {
                                    costids = int.Parse(cmb_costcenter.SelectedValue.ToString());
                                }
                                catch
                                {
                                    costids = 0;
                                }

                                String vnumber = icomon.LoadVnoCostCenterWise(0, costids, vouchertype, finyid, txt_Invoice_No.Text);//load vno
                                txt_Invoice_No.Text = vnumber;

                                
                                icomon.DeleteVnochk(txt_Invoice_No.Text, vouchertype, finyid, customtable, "fl_attachheader", "fl_headerpost", "fl_screenfooter");
                                

                                
                                if (adminflag == 0)
                                {
                                    grpchk = icomon.LoadChainGroupCount(ccid.ToString(), "flview_costcentermaster");
                                }
                                else
                                {
                                    
                                    grpchk = 2;
                                    
                                }
                                
                            }
                            else
                            {
                               

                                String vnumber = icomon.NextGetVno(0, vouchertype, finyid, txt_Invoice_No.Text);
                                txt_Invoice_No.Text = vnumber;

                                
                                icomon.DeleteVnochk(txt_Invoice_No.Text, vouchertype, finyid, customtable, "fl_attachheader", "fl_headerpost", "fl_screenfooter");
                                

                                
                                grpchk = 2;
                                
                            }
                        }
                        else
                        {
                            

                            String vnumber = icomon.NextGetVno(0, vouchertype, finyid, txt_Invoice_No.Text);
                            txt_Invoice_No.Text = vnumber;

                            
                            icomon.DeleteVnochk(txt_Invoice_No.Text, vouchertype, finyid, customtable, "fl_attachheader", "fl_headerpost", "fl_screenfooter");
                            

                            
                            grpchk = 2;
                            
                        }
                        

                        
                        
                       


                        warehousedef = icomon.Settingvalue(accset, "fwarehousedef=");

                        

                        

                        String warehouseview = icomon.Settingvalue(accset, "fwarehouseview=");


                        if (warehousetitle != "")
                        {
                            lbl_warehouse.Text = warehousetitle;
                        }
                        else
                        {
                            lbl_warehouse.Text = lbl_warehouse.Text;
                        }

                        if (warehouseview == "0")
                        {
                            cmb_warehouse.Enabled = true;
                           
                        }
                        else if (warehouseview == "1")
                        {
                            cmb_warehouse.Enabled = false;
                            
                        }

                        else if (warehouseview == "2")
                        {
                            lbl_warehouse.Visible = false;
                            cmb_warehouse.Visible = false;
                            
                        }
                        else if (warehouseview == "3")
                        {
                            lbl_warehouse.Visible = false;
                            cmb_warehouse.Visible = false;
                        }

                        
                            LoadWareHouseMaster();
                            warehouseflag = 0;
                        
                        if ((warehouseview == "3"))
                        {
                            if (warehousedef == "0")
                            {
                                

                                warehouseflag = 1;
                            }
                            else
                            {
                               

                                warehouseflag = 1;
                            }
                        }

                        else if ((warehouseview == "2"))
                        {
                            warehouseflag = 2;
                        }

                        if (warehouseflag == 0 || warehouseflag == 2)
                        {
                            
                                try
                                {
                                    whid = int.Parse(frm_main.instance.lbl_warehouse_master.Text);
                                }
                                catch
                                {
                                    whid = 0;
                                }

                                try
                                {
                                    cmb_warehouse.SelectedValue = whid.ToString();
                                }
                                catch
                                {
                                    cmb_warehouse.SelectedValue = "0";
                                }
                            
                            
                        }

                        if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                        {

                        }
                        else
                        {


                            String paymenttermsdef = icomon.Settingvalue(accset, "fpaymenttermsdef=");


                            try
                            {
                                cmb_payment_terms.SelectedValue = paymenttermsdef;
                            }
                            catch
                            {

                            }




                            String paymenttermsview = icomon.Settingvalue(accset, "fpaymenttermsview=");

                            if (paymenttermsview == "1")
                            {
                                cmb_payment_terms.Enabled = false;
                            }
                            else
                            {
                                cmb_payment_terms.Enabled = true;
                            }
                        }
                        


                        String currencydef = icomon.Settingvalue(accset, "fcurrencydef=");

                        if (currencydef != "0")
                        {
                            cmb_currency.SelectedValue = currencydef;

                            currencyid = 0;
                            try
                            {
                                currencyid = int.Parse(currencydef);
                            }
                            catch
                            {
                                currencyid = 0;
                            }

                            icomon.LoadConversionForCurrency(txt_conv, currencyid.ToString());

                            decimalzerovalue = icomon.GetCurrencyDecimalValue(currencyid);
                        }

                      
                        String currencyview = icomon.Settingvalue(accset, "fcurrencyview=");

                        if (currencyview == "1")
                        {
                            cmb_currency.Enabled = false;
                        }
                        else
                        {
                            cmb_currency.Enabled = true;
                        }


                        String placeofsupplydef = icomon.Settingvalue(accset, "fplaceofsupplydef=");

                        

                        if (placeofsupplydef != "0")
                        {
                            cmb_Place_fo_supply.SelectedValue = placeofsupplydef;
                        }
                        

                        String placeofsupplyview = icomon.Settingvalue(accset, "fplaceofsupplyview=");

                        if (placeofsupplyview == "1")
                        {
                            cmb_Place_fo_supply.Enabled = false;
                        }
                        else
                        {
                            cmb_Place_fo_supply.Enabled = true;
                        }

                        if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                        {

                        }
                        else
                        {


                            String shiptodef = icomon.Settingvalue(accset, "fshiptodef=");



                            if (shiptodef == "0")
                            {
                                chkb_add_shipping.Checked = false;
                            }
                            else
                            {
                                chkb_add_shipping.Checked = true;
                            }
                        }

                        

                        String shiptoview = icomon.Settingvalue(accset, "fshiptoview=");

                        if (shiptoview == "1")
                        {
                            cmb_shipto.Enabled = false;
                        }
                        else
                        {
                            cmb_shipto.Enabled = true;
                        }
                        

                        String customerorderno = icomon.Settingvalue(accset, "fcustomerorderno=");
                        customerordernochk = customerorderno;
                        if (customerorderno == "1")
                        {
                            txt_customer_order_no.Enabled = false;
                           
                        }
                        else
                        {
                            txt_customer_order_no.Enabled = true;
                            
                        }

                        String orderdate = icomon.Settingvalue(accset, "forderdate=");

                        if (orderdate == "1")
                        {
                            dt_custorddate.Enabled = false;
                        }

                        else
                        {
                            dt_custorddate.Enabled = true;
                        }

                        String updatestockdef = icomon.Settingvalue(accset, "fupdatestockdef=");

                        if (updatestockdef == "1")
                        {
                            chkb_update_stock.Checked = true;
                        }
                        else
                        {
                            chkb_update_stock.Checked = false;
                        }

                        String updatestockview = icomon.Settingvalue(accset, "fupdatestockview=");

                        if (updatestockview == "0")
                        {
                            
                            chkb_update_stock.Visible = true;
                        }
                        else
                        {
                            chkb_update_stock.Visible= false;
                        }

                        String makereceiptdef = icomon.Settingvalue(accset, "fmakereceiptdef=");

                        if (makereceiptdef == "1")
                        {
                            chkb_make_receipt.Checked = true;
                        }
                        else
                        {
                            chkb_make_receipt.Checked = false;
                        }

                        String makereceiptview = icomon.Settingvalue(accset, "fmakereceiptview=");

                        if (makereceiptview == "0")
                        {
                            
                            chkb_make_receipt.Visible = true;
                        }
                        else
                        {
                            chkb_make_receipt.Visible = false;
                        }

                        String invoicedate = icomon.Settingvalue(accset, "finvoicedate=");

                        if (invoicedate == "1")
                        {
                            dt_invoice_date.Enabled = false;
                            
                        }
                        else
                        {
                            dt_invoice_date.Enabled = true;
                        }

                        String invoiceno = icomon.Settingvalue(accset, "finvoiceno=");

                        if (invoiceno == "1")
                        {
                            txt_Invoice_No.Enabled = false;
                        }
                        else
                        {
                            txt_Invoice_No.Enabled = true;
                        }

                        String updfinance = icomon.Settingvalue(accset, "fupdatefinance=");

                        if (updfinance == "1")
                        {
                            chk_update_finance.Checked = true;
                        }
                        else
                        {
                            chk_update_finance.Checked = false;
                        }



                        //Voucherflg is 4,5,6 means stock voucher flag

                        if ((voucherfdflg == 4) || (voucherfdflg == 5) || (voucherfdflg == 6))
                        {
                            labdue_date.Visible = false;
                            dt_duedate.Visible = false;

                            lab_customer.Visible = false;
                            cmb_customer.Visible = false;

                            lbl_costcenter.Location = new Point(lab_customer.Location.X, lab_customer.Location.Y);
                            cmb_costcenter.Location = new Point(cmb_customer.Location.X, cmb_customer.Location.Y);

                            lab_sales_ac.Visible = false;
                            cmb_sales_ac.Visible = false;

                            lab_customer_order_no.Location = new Point(lab_sales_ac.Location.X, lab_sales_ac.Location.Y);
                            txt_customer_order_no.Location = new Point(cmb_sales_ac.Location.X, cmb_sales_ac.Location.Y);

                            lab_customer_order_no.Text = "Narration";

                            lab_placeofsupply.Visible = false;
                            cmb_Place_fo_supply.Visible = false;

                            lbl_warehouse.Location = new Point(lab_payment_terms.Location.X, lab_payment_terms.Location.Y);
                            cmb_warehouse.Location = new Point(cmb_payment_terms.Location.X, cmb_payment_terms.Location.Y);

                            lab_payment_terms.Visible = false;
                            cmb_payment_terms.Visible = false;

                            lab_customer_order_date.Visible = false;
                            dt_custorddate.Visible = false;

                            chkb_add_shipping.Visible = false;
                            chkb_add_shipping.Checked = false;
                            cmb_shipto.Visible = false;

                            lab_currency.Visible = false;
                            cmb_currency.Visible = false;

                            lab_conversion.Visible = false;
                            txt_conv.Visible = false;

                            lbl_shipto_lbl.Visible = false;

                            lab_roff.Visible = false;
                            txt_roff.Visible = false;

                            chk_update_finance.Checked = false;
                        }


                        if (voucherfdflg == 4)
                        {
                            String findate = icomon.GetPreviousDateFromFinYear(finyid);

                            dt_invoice_date.Text = findate;

                            dt_invoice_date.Enabled = false;
                        }

                        


                        String rndoff = icomon.Settingvalue(accset, "froundoffauto=");

                        froundoff = 0;

                        try
                        {
                            froundoff = int.Parse(rndoff);
                        }
                        catch
                        {
                            froundoff = 0;
                        }


                        String rndoffaccpost = icomon.Settingvalue(accset, "froundoffaccpost=");

                        froundoffaccpost = 0;

                        try
                        {
                            froundoffaccpost = int.Parse(rndoffaccpost);
                        }
                        catch
                        {
                            froundoffaccpost = 0;
                        }

                      
                      
                        try
                        {
                            indexfirstid = icomon.ActivateDgvForExtraColumnDGV(dgv_salinv, accst, cnt, costcentertitle, warehousetitle, visfalseaccstindex, visfalseindexcnt, vouchertype);//extra load

                            
                        }
                        catch
                        {

                        }

                        try
                        {
                            footersettings = icomon.GetFooterSettings(vouchertype);
                            footnme = icomon.GetCustomizationForFooter(pnl_footer, vouchertype, dgv_salinv, lbl_totalvalper, txt_netamount, accst, cnt, lbl_tcsperval, txt_tcspercentage, lbl_overalldisperval, txt_overalldis, lbl_overallfreightperval, txt_overallfreight, btn_clear, txt_roff, froundoff, lab_tcspercentage, lab_overalldis, lab_overallfreight, decimalzerovalue, footersettings, netflagggg, grp_aftertaxinput);
                        }
                        catch
                        {

                        }

                        if ((voucherfdflg == 1) || (voucherfdflg == 7) || (voucherfdflg == 8) || (voucherfdflg == 9) || (voucherfdflg == 11) || (voucherfdflg == 13))
                        {
                            if (voucherfdflg != 11)
                            {
                                lbl_shipto_lbl.Visible = false;

                                chkb_add_shipping.Visible = false;

                                chkb_add_shipping.Checked = false;
                            }

                            if ((voucherfdflg == 9) || (voucherfdflg == 11) || (voucherfdflg == 13))
                            {
                                chkb_update_stock.Visible = false;

                                chkb_update_stock.Checked = false;

                                chk_update_finance.Visible = false;

                                chk_update_finance.Checked = false;
                            }
                        }

                        if ((voucherfdflg == 10) || (voucherfdflg == 12))
                        {
                            chk_update_finance.Visible = false;

                            chk_update_finance.Checked = false;
                        }

                        
                        if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17) || (voucherfdflg == 18) || (voucherfdflg == 19) || (voucherfdflg == 22))
                        {

                            labdue_date.Visible = false;

                            dt_duedate.Visible = false;

                            lab_customer_order_date.Visible = false;

                            dt_custorddate.Visible = false;

                            lbl_shipto_lbl.Visible = false;

                            chkb_add_shipping.Visible = false;

                            chkb_add_shipping.Checked = false;

                            grp_aftertaxinput.Visible = false;

                            lab_roff.Visible = false;

                            txt_roff.Visible = false;

                            lab_placeofsupply.Visible = false;

                            cmb_Place_fo_supply.Visible = false;

                            lab_currency.Visible = false;

                            cmb_currency.Visible = false;

                            lab_conversion.Visible = false;

                            txt_conv.Visible = false;

                            chkb_update_stock.Visible = false;

                            chkb_update_stock.Checked = false;


                            if ((voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                lab_customer_order_no.Visible = false;

                                txt_customer_order_no.Visible = false;
                            }

                            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                dgv_salinv.Columns["fdebitacc"].Visible = false;
                                dgv_salinv.Columns["fcreditacc"].Visible = false;
                            }

                            if ((voucherfdflg == 18) || (voucherfdflg == 19) || (voucherfdflg == 22))
                            {
                                lab_customer_order_no.Location = new Point(lab_sales_ac.Location.X, lab_sales_ac.Location.Y);
                                txt_customer_order_no.Location = new Point(cmb_sales_ac.Location.X, cmb_sales_ac.Location.Y);

                                lab_customer_order_no.Text = "Narration";

                                

                                lab_sales_ac.Visible = false;
                                cmb_sales_ac.Visible = false;

                                lab_customer.Visible = false;
                                cmb_customer.Visible = false;

                                try
                                {
                                    cmb_customer.SelectedValue = 0;
                                }
                                catch
                                {

                                }


                                lab_payment_terms.Visible = false;

                                cmb_payment_terms.Visible = false;

                                btn_summary.Visible = false;

                                lbl_debit.Visible = true;
                                txt_debit_amount.Visible = true;
                                lbl_credit.Visible = true;
                                txt_credit_amount.Visible = true;

                                txt_debit_amount.Text = "";
                                txt_credit_amount.Text = "";

                                lbl_debit.Text = dgv_salinv.Columns["fdebitamount"].HeaderText;

                                lbl_credit.Text = dgv_salinv.Columns["fcreditamount"].HeaderText;
                            }
                        }

                        if ((voucherfdflg == 20) || (voucherfdflg == 21))
                        {
                            if (cmb_sales_ac.Visible == false)
                            {

                                lab_placeofsupply.Location = new Point(lab_customer.Location.X, lab_customer.Location.Y);
                                cmb_Place_fo_supply.Location = new Point(cmb_customer.Location.X, cmb_customer.Location.Y);


                                lab_customer.Location = new Point(lab_sales_ac.Location.X, lab_sales_ac.Location.Y);
                                cmb_customer.Location = new Point(cmb_sales_ac.Location.X, cmb_sales_ac.Location.Y);

                            }

                            chkb_update_stock.Visible = false;

                            chkb_update_stock.Checked = false;
                        }



                        try
                        {
                            foreach (DataGridViewColumn col in dgv_salinv.Columns)
                            {
                                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                                
                            }

                            
                        }
                        catch
                        {

                        }

                        try
                        {
                           
                            decvalues = icomon.GetDecimalFromInventorySetting();
                            dcm = icomon.GetQuantityDecimalDGV(decvalues);
                        }
                        catch
                        {

                        }

                        if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
                        {
                            addrow();
                        }
                        else
                        {
                            dgv_salinv.AllowUserToAddRows = false;

                            for (int i = 0; i < 1; i++)
                            {
                                var row = new DataGridViewRow();

                                dgv_salinv.Rows.Add(row);
                            }

                            try
                            {
                                cmb_payment_terms.SelectedIndex = 0;
                            }
                            catch
                            {

                            }
                            
                        }
                        
                        AutogenerateSno();
                        clearLabel();
                    

                }
                catch
                {

                }


                this.tabControl_header.KeyDown += new KeyEventHandler(Tab_KeyDown);
                

                foreach (Control c in tab_Header.Controls)
                {
                    if (c.GetType() == typeof(Label))
                    {
                        c.DoubleClick -= lbl_Click;
                        c.DoubleClick += lbl_Click;
                    }
                    if ((c.GetType() == typeof(ComboBox)) || (c.GetType() == typeof(TextBox)))
                    {
                        c.KeyDown -= keypress;
                        
                        c.KeyDown += keypress;

                       
                    }
                    if (c.GetType() == typeof(CheckBox))
                    {
                        c.KeyDown -= keypress;
                       
                        c.KeyDown += keypress;

                        
                    }

                    
                    
                }

                foreach (Control c in pnl_footer.Controls)
                {
                   
                    if ((c.GetType() == typeof(TextBox)))
                    {
                        String n = c.Name;
                        c.KeyDown -= keypress;
                        
                        c.KeyDown += keypress;

                        
                    }

                }

                

                this.MaximizeBox = false;

                try
                {
                    txt_Invoice_No.Focus();
                }
                catch
                {

                }

                
                
            }
            catch
            {

            }


            try
            {
                lbl_closingstock.Text = "";//closing stock Label

                if (continrflg == 1) //continue insert voucher
                {
                    
                    btn_prev.Visible = false;
                    btn_clear.Visible = false;
                    btn_delete.Visible = false;
                    btn_allowuser.Visible = false;
                    btn_print.Visible = false;
                    btn_suspend.Visible = false;
                    btn_close.Visible = false;
                    btn_barcode.Visible = false;

                    btn_next.Location = new Point(btn_prev.Location.X, btn_next.Location.Y);
                    btn_next.BackColor = Color.FromArgb(0, 95, 216);
                    btn_next.Size = new Size(0, 0);

                    btn_save.Text = "       Re&save";
                    btn_next.Text = "       Next";
                }

                //Load From Report
                if (continrflg == 2)
                {
                    txt_Invoice_No.Text = reportvno;

                    LoadVnoLClick();

                    if (loadingflag == 1)
                    {
                        try
                        {
                            dgv_salinv.CurrentCell = dgv_salinv.Rows[rowsel].Cells["fprodid"];
                            dgv_salinv.BeginEdit(true);
                        }
                        catch
                        {

                        }
                        
                    }
                    

                }
                //Load From Report

                //2026//
                
                    dgvscreendata = new DataGridView
                    {

                        Width = 50,
                        Height = 50,
                        AllowUserToAddRows = true,
                        AllowUserToDeleteRows = true,
                        AutoGenerateColumns = true,
                        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                        Visible = false
                    };

                pnl_footer.Controls.Add(dgvscreendata);
                icomon.LoadScreendataDGV(dgvscreendata);
                //2026//

            }
            catch
            {

            }
           
        }


        public void UserControlSettings(int a, String nme, String[] strlist)
        {
            for (int i = 0; i < a; i++)
            {

                

                if (strlist[i] == "" + vouchername + ",add")
                {
                    saveflg = 1;


                }
                else if (strlist[i] == "" + vouchername + ",edit")
                {
                    Editflg = 1;


                }



                if (strlist[i] == "" + vouchername + ",print")
                {
                    printflg = 1;


                }

                if (strlist[i] == "" + vouchername + ",suspend")
                {
                    suspndflg = 1;


                }

                if (strlist[i] == "" + vouchername + ",delete")
                {
                    deleteflg = 1;


                }

                if (strlist[i] == "" + vouchername + ",allowusercontrol")
                {
                    btn_allowuser.Visible = true;


                }

                if (strlist[i] == "" + vouchername + ",alownegativestock")
                {
                    user_allow_negative_stock = 1;


                }
               


            }
        }
        


        
        private void Tab_KeyDown(object sender, KeyEventArgs e)
        {
            
            TabControl tabControl = sender as TabControl;
            
            if ((e.Modifiers == Keys.Alt) && (e.KeyCode == Keys.Left))
            {
                

                ArrowKeyTabControl(1);
            }

            else if ((e.Modifiers == Keys.Alt) && (e.KeyCode == Keys.Right))
            {
                
                ArrowKeyTabControl(2);
                
            }
        }


        public void ArrowKeyTabControl(int pnflag)
        {
            if (pnflag == 1)
            {
                
                currenttabpage = tabControl_header.SelectedIndex;
                
                if (currenttabpage > 0)
                {
                    currenttabpage = currenttabpage - 1;
                    tabControl_header.SelectedTab = tabControl_header.TabPages[currenttabpage];

                    tabControl_header.TabPages[currenttabpage].Focus();

                }
            }
            else
            {
                int numberOfPages = tabControl_header.TabPages.Count;

                currenttabpage = tabControl_header.SelectedIndex;
                if (currenttabpage < numberOfPages - 1)
                {
                    currenttabpage = currenttabpage + 1;
                    tabControl_header.SelectedTab = tabControl_header.TabPages[currenttabpage];

                    tabControl_header.TabPages[currenttabpage].Focus();

                }
            }
        }
       

        void keypress(object sender, KeyEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            TextBox tbb = sender as TextBox;
            CheckBox chkbox = sender as CheckBox;
            if ((e.Control) && (e.KeyCode == Keys.H))
            {
               
                txt_Invoice_No.Focus();

                
            }

            if ((e.Control) && (e.KeyCode == Keys.B))
            {


                
                this.dgv_salinv.CurrentCell = this.dgv_salinv[indexfirstid, 0];
                dgv_salinv.BeginEdit(true);

            }

            if ((e.Control) && (e.KeyCode == Keys.F))
            {
                if (footnme == "input12")
                {
                    txt_tcspercentage.Focus();
                }
                else if (footnme == "input13")
                {
                    txt_overalldis.Focus();
                }
                else if (footnme == "input14")
                {
                    txt_overallfreight.Focus();
                }
                else
                {
                    if (footnme != "")
                    {
                        TextBox txtbox = (TextBox)pnl_footer.Controls[footnme];

                        txtbox.Focus();
                    }
                }
                
            }

            if ((e.Control) && (e.KeyCode == Keys.M))
            {
               

            }

           
            if ((e.Control) && (e.KeyCode == Keys.U))
            {
                summarydetails();
                
            }

            if ((e.Control) && (e.KeyCode == Keys.E))
            {
                String lb = "";
                String nme="";
                try
                {
                    lb = cmb.Name;
                }
                catch
                {
                    lb = "";
                }

                if (lb != "")
                {
                    if (lb == "cmb_customer")
                    {
                        nme = "lab_customer";
                    }
                    else if (lb == "cmb_sales_ac")
                    {
                        nme = "lab_sales_ac";
                    }
                    else if (lb == "cmb_payment_terms")
                    {
                        nme = "lab_payment_terms";
                    }
                    else if (lb == "cmb_costcenter")
                    {
                        nme = "lbl_costcenter";
                    }
                    else if (lb == "cmb_warehouse")
                    {
                        nme = "lbl_warehouse";
                    }
                    else if (lb == "cmb_shipto")
                    {
                        nme = "lbl_shipto";
                    }


                    if (nme != "")
                    {
                        MasterFunctionLabel(nme);
                    }
                }
            }


            //2026//
            if (e.KeyCode == Keys.F1)
            {
                String lb = "";
                String nme = "";
                try
                {
                    lb = cmb.Name;
                }
                catch
                {
                    lb = "";
                }
                if (lb == "cmb_customer")
                {
                    AccountSearch formacc = new AccountSearch(0, cmb, tbb, "-1", (voucherfdflg+","+fdebitaccdef));
                    formacc.ShowDialog();
                    if (AccountSearch.instance.cmbid != "")
                    {
                        try
                        {
                            LoadCustomerMaster(AccountSearch.instance.cmbText);
                            cmb.SelectedValue = int.Parse(AccountSearch.instance.cmbid);
                        }
                        catch
                        {

                        }
                        

                    }
                       
                }
            }
            //2026//


        }

        
        
        void lbl_Click(object sender, EventArgs e)
         {
            
            Label lbl = sender as Label;
            String lbln = lbl.Name;

            MasterFunctionLabel(lbln);
                    
                   
        }


        public void MasterFunctionLabel(String lblname)
        {
            int flag = 0;
            

            int id = 0;
            String acctype = "";
            String nameget = "";
            String table_view = "";

            if (lblname == "lab_customer")
            {
                flag = 1;
                try
                {
                    id = int.Parse(cmb_customer.SelectedValue.ToString());
                }
                catch (Exception ex)
                {
                    id = 0;
                }

                try
                {
                    nameget = cmb_customer.Text;
                }
                catch
                {
                    nameget = "";
                }
                
                if (voucherfdflg == 1) //Purchase bill flag
                {
                    acctype = "8";
                }
                else if (voucherfdflg == 2) //sales invoice flag
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 3) //sales return flag
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 7) //purchase return flag
                {
                    acctype = "8";
                }
                else if (voucherfdflg == 8) //estimation flag
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 9)
                {
                    acctype = "8";
                }
                else if (voucherfdflg == 10)
                {
                    acctype = "8";
                }
                else if (voucherfdflg == 11)
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 12)
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 13)
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 15)
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 16)
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 18)
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 20)
                {
                    acctype = "8";
                }
                else if (voucherfdflg == 21)
                {
                    acctype = "7";
                }

                table_view = "flview_accountmaster";

            }
            else if (lblname == "lab_sales_ac")
            {
                flag = 1;
                try
                {
                    id = int.Parse(cmb_sales_ac.SelectedValue.ToString());
                }
                catch (Exception ex)
                {
                    id = 0;
                }

                try
                {
                    nameget = cmb_sales_ac.Text;
                }
                catch
                {
                    nameget = "";
                }

                if (voucherfdflg == 1)//Purchase bill flag
                {
                    acctype = "16";
                }
                else if (voucherfdflg == 2)//sales invoice flag
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 3)//sales return flag
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 7)//purchase return flag
                {
                    acctype = "16";
                }
                else if (voucherfdflg == 8)//estimation flag
                {
                    acctype = "17";
                }
                else if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                {
                    acctype = "4";
                }
                else if (voucherfdflg == 9)
                {
                    acctype = "16";
                }
                else if (voucherfdflg == 10)
                {
                    acctype = "16";
                }
                else if (voucherfdflg == 11)
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 12)
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 13)
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 20)
                {
                    acctype = "16";
                }
                else if (voucherfdflg == 21)
                {
                    acctype = "17";
                }

                table_view = "flview_accountmaster";
            }

            else if (lblname == "lbl_costcenter")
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
            else if (lblname == "lbl_warehouse")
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

            else if (lblname == "lab_payment_terms")
            {
                if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                {

                }
                else
                {


                    flag = 6;

                    try
                    {

                        id = int.Parse(cmb_payment_terms.SelectedValue.ToString());
                    }
                    catch
                    {
                        id = 0;
                    }

                    try
                    {
                        nameget = cmb_payment_terms.Text;
                    }
                    catch
                    {
                        nameget = "";
                    }
                    table_view = "flview_paymentterms";
                }
            }

            else if (lblname == "lbl_shipto")
            {
                flag = 2;

                try
                {

                    id = int.Parse(cmb_shipto.SelectedValue.ToString());
                }
                catch
                {
                    id = 0;
                }

                try
                {
                    nameget = cmb_shipto.Text;
                }
                catch
                {
                    nameget = "";
                }

                
                    acctype = "1";
                

                table_view = "flview_shiptomaster";

            }



            icomon.ClickDGVHeaderAndLabel(vouchertype, acctype, id, flag, nameget);

            if (flag == 1)
            {

                if (lblname == "lab_customer")
                {

                    

                    LoadCustomerMaster(cmb_customer.Text.Trim());
                }

                else if (lblname == "lab_sales_ac")
                {

                    LoadAccountMaster(cmb_sales_ac.Text.Trim());
                }


            }


            else if (flag == 4)
            {
                

                LoadCostCenterMaster();
            }


            else if (flag == 5)
            {
                
                LoadWareHouseMaster();


            }

            else if (flag == 6)
            {
                try
                {
                    icomon.Loadpaymentterms(cmb_payment_terms);

                }
                catch { }


            }


            if ((id == 0) || (id != 0))
            {

                try
                {
                    String mid = "";
                    String acctp = "";
                    String vales = "";
                    if (table_view == "flview_paymentterms")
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
                    
                    if (lblname == "lab_customer")
                    {
                        try
                        {
                            if (id == 0)
                            {
                                cmb_customer.SelectedValue = mid;
                            }
                            else
                            {
                                cmb_customer.SelectedValue = id.ToString();
                            }
                        }
                        catch
                        {
                            cmb_customer.SelectedValue = 0;
                        }
                    }
                    else if (lblname == "lab_sales_ac")
                    {
                        try
                        {
                            if (id == 0)
                            {

                                cmb_sales_ac.SelectedValue = mid;
                            }
                            else
                            {
                                cmb_sales_ac.SelectedValue = id.ToString();
                            }
                        }
                        catch
                        {
                            cmb_sales_ac.SelectedValue = 0;
                        }
                    }
                    else if (lblname == "lbl_costcenter")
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
                    else if (lblname == "lbl_warehouse")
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
                    else if (lblname == "lab_payment_terms")
                    {
                        try
                        {
                            if (id != 0)
                            {
                                cmb_payment_terms.SelectedValue = id.ToString();
                            }


                        }
                        catch
                        {
                            cmb_payment_terms.SelectedValue = 0;
                        }
                    }
                    else if (lblname == "lbl_shipto")
                    {
                        try
                        {
                            int cusid = 0;
                            try
                            {
                                cusid = int.Parse(cmb_customer.SelectedValue.ToString());
                            }
                            catch
                            {
                                cusid = 0;
                            }

                            mid = cusid.ToString();


                            icomon.Loadshiptomaster(cmb_shipto, mid);
                        }

                        catch
                        {

                        }
                    }


                }
                catch
                {

                }

            }
        }


        public void LoadSavedData()
        {

            dt = icomon.GetPreviousLoad(vouchertype, finyid, grpchk, ccid);

            datatablecount = dt.Rows.Count;
        }

        public void AutogenerateSno()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgv_salinv.Rows)
            {
                row.Cells["SNo"].Value = i;
                i++;
            }
        }
        

        private void txt_roff_TextChanged(object sender, EventArgs e)
        {
            
        }

        

        private void frm_salinv_Shown(object sender, EventArgs e)
        {
            
            
        }


        void addrow()
        {
            

            for (int i = 0; i < 100; i++) 
            {
                var row = new DataGridViewRow();

                dgv_salinv.Rows.Add(row);
            }
        }

        


        private void txt_Invoice_No_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void tex_invoice_date_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void due_date_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_button_sales_ac_KeyPress(object sender, KeyPressEventArgs e)
        {
          

            
        }

        private void cmb_button_customer_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        private void txt_payment_terms_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_Place_fo_supply_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_customer_order_no_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void customer_order_date_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void chkb_add_shipping_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_freight_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_warehouse_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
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

        private void cmb_currency_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_conv_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_button_sales_ac_KeyDown(object sender, KeyEventArgs e)
        {
           
                
        }

        private void cmb_button_sales_ac_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
           
            
        }

        private void cmb_button_sales_ac_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void cmb_button_customer_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void cmb_freight_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            
        }

        private void cmb_transport_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void cmb_vehicle_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txt_lrno_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void dt_lrdate_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txt_destination_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txt_dcno_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void dt_dcdate_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txt_delivterms_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txt_ewaybillno_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void btn_nexttab_Click(object sender, EventArgs e)
        {





          


        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void dgv_salinv_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btn_nexttab_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void btn_nexttab_Enter(object sender, EventArgs e)
        {
            
        }

        private void btn_prevtab_Enter(object sender, EventArgs e)
        {
            
        }

        private void dgv_salinv_KeyDown(object sender, KeyEventArgs e)
        {

           
        }

        

        

        

        private void cmb_currency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                String mid = "";

                int id = 0;
                try
                {
                    id = int.Parse(cmb_currency.SelectedValue.ToString());
                }
                catch
                {
                    id = 0;
                }

                mid = id.ToString();

                if (mid != "0")
                {
                    icomon.LoadConversionForCurrency(txt_conv, mid);

                    currencyid = int.Parse(mid);

                    decimalzerovalue = icomon.GetCurrencyDecimalValue(currencyid);

                   
                }



            }
            catch
            {

            }
        }

        private void cmb_currency_Leave(object sender, EventArgs e)
        {
            
        }

       

        private void cmb_customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            sflag = 0;
            String mid = "";

            int id = 0;
            try
            {
                id = int.Parse(cmb_customer.SelectedValue.ToString());
            }
            catch
            {
                id = 0;
            }

            mid = id.ToString();

            if (mid != "0")
            {
                icomon.Loadshiptomaster(cmb_shipto, mid);

                int state = icomon.LoadPlaceOfSupply(mid);

                int compstate = icomon.LoadCompanyState();

              
                cmb_Place_fo_supply.SelectedValue = state.ToString();

                if (state == compstate)
                {
                    sflag = 0;
                }
                else
                {
                    sflag = 1;
                }

                
                int paymentid = icomon.Loadpaymentterms(mid);
                cmb_payment_terms.SelectedValue = paymentid.ToString();
                
            }

            
        }

        int index = 0;
        private void dgv_salinv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
               

                string name = "";
                try
                {
                    name = dgv_salinv.CurrentCell.OwningColumn.Name;
                }
                catch
                {
                    name = "";
                }

                String date = "";
                try
                {
                    date = dt_invoice_date.Value.ToString("yyyy-MM-dd");
                }
                catch
                {
                    date = "";
                }

                

                if (editflag == 1)
                {
                    
                    editindex = index;

                    return;
                }

                try
                {
                    index = dgv_salinv.CurrentRow.Index;
                }
                catch
                {
                    index = 0;
                }

                
                lbl_closingstock.Text = "";
                lbl_closingstock.BackColor = Color.FromArgb(61, 140, 240);
                
               

                int prid = 0;
                try
                {
                    prid = Convert.ToInt32(dgv_salinv.Rows[index].Cells["fprodid"].Value.ToString());
                }
                catch
                {
                    prid = 0;
                }
                //2026
                if (prid > 0)
                {
                    
                    try
                    {
                        int searchprod = prid;

                        if (lbl_prodcuct_list.Text == "")
                        {
                            lbl_prodcuct_list.Text = searchprod.ToString();
                        }
                        else
                        {
                            lbl_prodcuct_list.Text = icomon.AddIdIfNotExists(lbl_prodcuct_list.Text, searchprod);
                        }
                    }
                    catch
                    {

                    }
                    
                }
                //2026

                int accid = 0;
                
                if (custmerflag == 0)
                {
                    accid = 0;
                    try
                    {
                        accid = int.Parse(cmb_customer.SelectedValue.ToString());
                    }
                    catch
                    {
                        accid = 0;
                    }

                    
                }
                else
                {
                    accid = 0;
                    try
                    {
                        accid = Convert.ToInt32(dgv_salinv.Rows[index].Cells["fdebitacc"].Value.ToString());
                    }
                    catch
                    {
                        accid = 0;
                    }


                    
                }

                //2026//

                if (accid > 0)
                {
                    try
                    {
                        int searchprod = accid;

                        if (lbl_customer_list.Text == "")
                        {
                            lbl_customer_list.Text = searchprod.ToString();
                        }
                        else
                        {
                            lbl_customer_list.Text = icomon.AddIdIfNotExists(lbl_customer_list.Text, searchprod);
                        }
                    }
                    catch
                    {

                    }
                }

                int salaccid = 0;
                if (accountflag == 0)
                {
                    try
                    {
                        salaccid = int.Parse(cmb_sales_ac.SelectedValue.ToString());
                    }
                    catch
                    {
                        salaccid = 0;
                    }
                }
                else
                {
                    salaccid = 0;
                    try
                    {
                        salaccid = Convert.ToInt32(dgv_salinv.Rows[index].Cells["fcreditacc"].Value.ToString());
                    }
                    catch
                    {
                        salaccid = 0;
                    }
                }


                if (salaccid > 0)
                {
                    try
                    {
                        int searchprod = salaccid;

                        if (lbl_account_list.Text == "")
                        {
                            lbl_account_list.Text = searchprod.ToString();
                        }
                        else
                        {
                            lbl_account_list.Text = icomon.AddIdIfNotExists(lbl_account_list.Text, searchprod);
                        }
                    }
                    catch
                    {

                    }
                }

                //2026//


                int costid = 0;
                if (costcenterflag == 0)
                {
                    costid = 0;
                    try
                    {
                        costid = int.Parse(cmb_costcenter.SelectedValue.ToString());
                    }
                    catch
                    {
                        costid = 0;
                    }
                }
                else
                {
                    costid = 0;
                    try
                    {
                        costid = Convert.ToInt32(dgv_salinv.Rows[index].Cells["fcostcenter"].Value.ToString());
                    }
                    catch
                    {
                        costid = 0;
                    }
                }


                int warehouseids = 0;
                if (warehouseflag == 0)
                {
                    warehouseids = 0;
                    try
                    {
                        warehouseids = int.Parse(cmb_warehouse.SelectedValue.ToString());
                    }
                    catch
                    {
                        warehouseids = 0;
                    }
                }
                else
                {
                    warehouseids = 0;
                    try
                    {
                        warehouseids = Convert.ToInt32(dgv_salinv.Rows[index].Cells["fwarehouse"].Value.ToString());
                    }
                    catch
                    {
                        warehouseids = 0;
                    }
                }


                int pricebookid = 0;
                try
                {
                    pricebookid = int.Parse(cmb_pricebook.SelectedValue.ToString());
                }
                catch
                {
                    pricebookid = 0;
                }

                int productflag = 0;
                
                int compstate = icomon.LoadCompanyState();

                int state = 0;
                try
                {
                    state = int.Parse(cmb_Place_fo_supply.SelectedValue.ToString());
                }
                catch
                {
                    state = 0;
                }
               

                if (prodtflag == 0)
                {
                    if (name == "fprodid")
                    {
                        try
                        {
                            String desctext = "";
                            try
                            {
                                desctext = dgv_salinv.Rows[index].Cells["fdesc"].Value.ToString();
                            }
                            catch
                            {
                                desctext = "";
                            }

                            if (desctext == "")
                            {

                                String description = icomon.GetDescriptionString("fl_productmaster", prid, "fprintname");

                                dgv_salinv.Rows[index].Cells["fdesc"].Value = description;
                            }
                        }
                        catch
                        {
                            dgv_salinv.Rows[index].Cells["fdesc"].Value = "";
                        }
                        
                        dgv_salinv.Rows[index].Cells["funit"].Value = "";
                        

                        int baseunit = icomon.GetUnitForProduct(prid, "funit1");//baseunit

                        if (baseunit != 0)
                        {
                            dgv_salinv.Rows[index].Cells["fbaseunit"].Value = baseunit;
                        }

                        icomon.LoadUnitmasterForDgvCmb(prid, dgv_salinv, index, 0);//zero extra

                        int unitsp = 0;

                        if ((voucherfdflg == 1) || (voucherfdflg == 7))//1=>purchase bill & 7=>purchase return
                        {
                            unitsp = icomon.GetUnitForProduct(prid, "funit2");//purchaseunit
                        }

                        else if ((voucherfdflg == 2) || (voucherfdflg == 3) || (voucherfdflg == 8))//2=>sales invoice & 3=>sales return & 8=>estimation
                        {

                            unitsp = icomon.GetUnitForProduct(prid, "funit3");//saleunit
                        }
                        else //opening stock,stockexcess,stockshortage
                        {
                            unitsp = baseunit;
                        }

                        try
                        {
                            
                            String unitid = icomon.LoadSalesUnitInUnitDgv(prid, unitsp);

                            dgv_salinv.Rows[index].Cells["funit"].Value = unitid;

                            
                            icomon.SettingvalueForUnit(prid, unitid, "=", dgv_salinv, index, decimalzerovalue);
                        }
                        catch
                        {

                        }

                        String taxname = "";
                        if (accsign == "dr")
                        {
                            taxname = "fsalestax";
                        }
                        else if (accsign == "cr")
                        {
                            taxname = "fpurchasetax";
                        }

                            //load Tax for date and Product for dgvcmb
                        int tax = icomon.LoadTaxForDateAndProductinDGVcmb(prid, date, taxname);
                            try
                            {
                                if (tax != 0)
                                {
                                    dgv_salinv.Rows[index].Cells["ftax"].Value = tax;
                                }
                                else
                                {
                                    dgv_salinv.Rows[index].Cells["ftax"].Value = 0;
                                }
                            }
                            catch
                            {

                            }

                            
                            if (custmerflag == 0)
                            {
                                try
                                {
                                    int taxid = 0;
                                    try
                                    {
                                        taxid = Convert.ToInt32(dgv_salinv.Rows[index].Cells["ftax"].Value.ToString());
                                    }
                                    catch
                                    {
                                        taxid = 0;
                                    }
                                    if (state > 0)
                                    {

                                        if (state == compstate)
                                        {
                                            sflag = 0;
                                        }
                                        else
                                        {
                                            sflag = 1;
                                        }

                                        if (sflag == 0)
                                        {
                                            icomon.LoadSGSTCGSTIGST(sflag, taxid, dgv_salinv, index);


                                            taxflagchange = 1;
                                        }
                                        else
                                        {
                                            icomon.LoadSGSTCGSTIGST(sflag, taxid, dgv_salinv, index);

                                            taxflagchange = 1;
                                        }
                                    }

                                    else
                                    {
                                        dgv_salinv.Rows[index].Cells["fcgstper"].Value = "";

                                        dgv_salinv.Rows[index].Cells["fsgstper"].Value = "";

                                        dgv_salinv.Rows[index].Cells["figstper"].Value = "";
                                    }
                                }
                                catch
                                {

                                }
                            }

                        


                        prodtflag = 1;
                    }

                }

                if (prid > 0)
                {
                    if ((chkb_update_stock.Checked == true) && (continrflg != 1))
                    {

                        int allow_negative_stock = 0;

                        allow_negative_stock = icomon.Getinventorysetting("fdisablestockcheck");

                        if (allow_negative_stock == 1)
                        {
                            //Pending of Stock
                            Double pending = 0;

                            pending = icomon.UpdateProductQtyChk(prid, date, warehouseids.ToString(), txt_Invoice_No.Text, finyid, vouchertype);

                            if (pending <= 0)
                            {
                                lbl_closingstock.BackColor = Color.Red;

                                lbl_closingstock.Text = "Closing Stock : " + pending + "";
                            }
                            else
                            {
                                lbl_closingstock.BackColor = Color.Green;

                                lbl_closingstock.Text = "Closing Stock : " + pending + "";
                            }
                        }
                    }
                }

                String unitname = "";
                if (name == "funit")
                {
                    if (unitflag == 0)
                    {
                        unitname = "";
                        try
                        {
                            unitname = dgv_salinv.Rows[index].Cells["funit"].Value.ToString();
                        }
                        catch
                        {
                            unitname = "";
                        }

                        

                        if (unitname != "")
                        {
                            try
                            {
                               
                                icomon.SettingvalueForUnit(prid, unitname, "=", dgv_salinv, index, decimalzerovalue);//unit conversion rate.

                                unitflag = 1;

                                
                            }
                            catch
                            {
                                
                            }
                        }
                        else if (unitname == "")
                        {
                            

                            dgv_salinv.Rows[index].Cells["fconv"].Value = "";

                            
                        }
                    }


                    else if (unitflag == 1)
                    {
                        
                        unitname = "";
                        try
                        {
                            unitname = dgv_salinv.Rows[index].Cells["funit"].Value.ToString();
                        }
                        catch
                        {
                            unitname = "";
                        }

                        if (unitname == "")
                        {
                            dgv_salinv.Rows[index].Cells["fconv"].Value = "";

                            
                        }

                        
                    }

                    
                    unitflag = 1;

                }

                

                if (name == "ftax")
                {
                   
                    if (taxflagchange == 0)
                    {

                        if (custmerflag == 0)
                        {
                            try
                            {
                                int taxid = 0;
                                try
                                {
                                    taxid = Convert.ToInt32(dgv_salinv.Rows[index].Cells["ftax"].Value.ToString());
                                }
                                catch
                                {
                                    taxid = 0;
                                }
                                if (state > 0)
                                {
                                    if (state == compstate)
                                    {
                                        sflag = 0;
                                    }
                                    else
                                    {
                                        sflag = 1;
                                    }

                                    if (sflag == 0)
                                    {
                                        icomon.LoadSGSTCGSTIGST(sflag, taxid, dgv_salinv, index);


                                        taxflagchange = 1;
                                    }
                                    else
                                    {
                                        icomon.LoadSGSTCGSTIGST(sflag, taxid, dgv_salinv, index);

                                        taxflagchange = 1;
                                    }
                                }
                                else
                                {
                                    dgv_salinv.Rows[index].Cells["fcgstper"].Value = "";

                                    dgv_salinv.Rows[index].Cells["fsgstper"].Value = "";

                                    dgv_salinv.Rows[index].Cells["figstper"].Value = "";
                                }


                            }
                            catch
                            {

                            }
                        }

                        taxflagchange = 1;
                    }
                    

                }

                if ((name == "fcgstper") || (name == "fsgstper") || (name == "figstper"))
                {
                    if (custmerflag == 0)
                    {
                        try
                        {
                            int taxid = 0;
                            try
                            {
                                taxid = Convert.ToInt32(dgv_salinv.Rows[index].Cells["ftax"].Value.ToString());
                            }
                            catch
                            {
                                taxid = 0;
                            }
                            if (state > 0)
                            {
                                if (state == compstate)
                                {
                                    sflag = 0;
                                }
                                else
                                {
                                    sflag = 1;
                                }

                                if (sflag == 0)
                                {
                                    icomon.LoadSGSTCGSTIGST(sflag, taxid, dgv_salinv, index);


                                    taxflagchange = 1;
                                }
                                else
                                {
                                    icomon.LoadSGSTCGSTIGST(sflag, taxid, dgv_salinv, index);

                                    taxflagchange = 1;
                                }
                            }
                            else
                            {
                                dgv_salinv.Rows[index].Cells["fcgstper"].Value = "";

                                dgv_salinv.Rows[index].Cells["fsgstper"].Value = "";

                                dgv_salinv.Rows[index].Cells["figstper"].Value = "";
                            }


                        }
                        catch
                        {

                        }
                    }
                }


                if (name == "fconv")
                {
                    
                    unitname = "";
                    try
                    {
                        unitname = dgv_salinv.Rows[index].Cells["funit"].Value.ToString();
                    }
                    catch
                    {
                        unitname = "";
                    }

                    if (unitname == "")
                    {
                        dgv_salinv.Rows[index].Cells["fconv"].Value = "";

                        
                    }

                    

                    String conval = "";
                    try
                    {
                        conval = dgv_salinv.Rows[index].Cells["" + name + ""].Value.ToString();
                    }
                    catch
                    {
                        conval = "";
                    }

                    try
                    {
                        conval = (Math.Abs(Double.Parse(conval))).ToString();
                    }
                    catch
                    {
                        conval = "";
                    }
                    String decval = icomon.LoadDecimalDGV(conval, decimalzerovalue);
                    dgv_salinv.Rows[index].Cells["" + name + ""].Value = decval;
                }


               


                try
                {
                    
                            productflag = 1;
                            icomon.ActivateDgvForPreload(dgv_salinv, prid, date, accid, costid, pricebookid, index, name, accst, cnt, productflag, decimalzerovalue);
                        
                }
                catch
                {

                }



               



               
                    String val = "";
                    try
                    {
                        val = dgv_salinv.Rows[index].Cells["fqty"].Value.ToString();
                    }
                    catch
                    {
                        val = "";
                    }

                    try
                    {
                        val = (Math.Abs(Double.Parse(val))).ToString();
                    }
                    catch
                    {
                        val = "";
                    }
                    String decival = icomon.LoadDecimalDGV(val, dcm);
                    dgv_salinv.Rows[index].Cells["fqty"].Value = decival;


                    if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                    {
                        String val1 = "";
                        try
                        {
                            val1 = dgv_salinv.Rows[index].Cells["fgross"].Value.ToString();
                        }
                        catch
                        {
                            val1 = "";
                        }

                        try
                        {
                            val1 = (Math.Abs(Double.Parse(val1))).ToString();
                        }
                        catch
                        {
                            val1 = "";
                        }
                        String decival1 = icomon.LoadDecimalDGV(val1, dcm);
                        dgv_salinv.Rows[index].Cells["fgross"].Value = decival1;
                    }
                    else
                    {


                        try
                        {
                            icomon.RateQtyGrossDgvColumn(dgv_salinv, index, name, decimalzerovalue);
                        }
                        catch
                        {

                        }
                    }




                Double qty = 0;
                try
                {
                    qty = Convert.ToDouble(dgv_salinv.Rows[index].Cells["fqty"].Value.ToString());

                }
                catch
                {
                    qty = 0;
                }


                Double gross = 0;
                try
                {
                    gross = Convert.ToDouble(dgv_salinv.Rows[index].Cells["fgross"].Value.ToString());

                }
                catch
                {
                    gross = 0;
                }


                if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
                {
                    if (gross != 0)
                    {
                        if (qty == 0)
                        {
                            dgv_salinv.Rows[index].Cells["fgross"].Value = "";


                        }
                    }

                }
                else
                {
                    if (gross == 0)
                    {
                        grosspayrecflg = 1;
                    }
                    
                }

                if (rowdflag == 0)
                {
                    if (name == "fqty")
                    {
                        Double istockqty = qty;


                        if ((prid > 0) && (qty > 0))
                        {

                            if ((chkb_update_stock.Checked == true) && (continrflg != 1))
                            {
                                if (inventorysign == "-")
                                {
                                    int allow_negative_stock = 0;

                                    allow_negative_stock = icomon.Getinventorysetting("fdisablestockcheck");

                                    int maintain_warehousewise_stock = 0;

                                    maintain_warehousewise_stock = icomon.Getinventorysetting("fenablewarehousestock");

                                    


                                    if (allow_negative_stock == 1)
                                    {
                                        int chkqty = 0;
                                        if (user_allow_negative_stock == 1)
                                        {
                                            if (rowinsertflg == 0)
                                            {
                                                chkqty = icomon.StockCheck(prid, date, warehouseids.ToString(), txt_Invoice_No.Text, finyid, vouchertype, istockqty, loadingflag, user_allow_negative_stock);
                                                if (chkqty == 1)
                                                {
                                                    editflag = 1;


                                                    try
                                                    {


                                                        editindex = index;
                                                        DataGridViewCell cell1 = dgv_salinv.Rows[index].Cells["fqty"];
                                                        dgv_salinv.CurrentCell = cell1;
                                                        dgv_salinv.BeginEdit(true);
                                                        dgv_salinv.CellMouseEnter += new DataGridViewCellEventHandler(dgv_salinv_CellMouseEnter);


                                                    }
                                                    catch
                                                    {

                                                    }
                                                }
                                            }
                                            
                                        }
                                        else
                                        {
                                            if (rowinsertflg == 0)
                                            {
                                                chkqty = icomon.StockCheck(prid, date, warehouseids.ToString(), txt_Invoice_No.Text, finyid, vouchertype, istockqty, loadingflag, user_allow_negative_stock);
                                                if (chkqty == 1)
                                                {



                                                    editflag = 1;


                                                    try
                                                    {


                                                        editindex = index;
                                                        DataGridViewCell cell1 = dgv_salinv.Rows[index].Cells["fqty"];
                                                        dgv_salinv.CurrentCell = cell1;
                                                        dgv_salinv.BeginEdit(true);
                                                        dgv_salinv.CellMouseEnter += new DataGridViewCellEventHandler(dgv_salinv_CellMouseEnter);


                                                    }
                                                    catch
                                                    {

                                                    }
                                                }
                                            }
                                        }
                                    }

                                }//inventorysign

                            }//chkb_update_stock.Checked

                        }



                        //SnoT

                        if (qty > 0)
                        {
                            if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
                            {
                                if (editflag != 1)
                                {
                                    int snotrack = 0;
                                    snotrack = icomon.Getinventorysetting("fenableserialno");
                                    int snotrackflg = 0;
                                    if (snotrack > 0)
                                    {
                                        if (chkb_update_stock.Checked == true)
                                        {
                                            if (inventorysign == "-")
                                            {
                                                snotrackflg = 1;
                                            }
                                            else
                                            {
                                                snotrackflg = 0;
                                            }

                                            String track = "";
                                            try
                                            {
                                                track = dgv_salinv.Rows[index].Cells["faddition2"].Value.ToString();
                                            }
                                            catch
                                            {
                                                track = "";
                                            }

                                            int selflg = 0;
                                            if (track != "")
                                            {
                                                String fproductid = icomon.PrintRemoveTextboxSettings(track, "fproductid=", ";");

                                                fproductid = fproductid.Replace(@";", string.Empty);

                                                fproductid = fproductid.Replace(@"fproductid=", string.Empty);

                                                String fwarid = icomon.PrintRemoveTextboxSettings(track, "fwarid=", ";");

                                                fwarid = fwarid.Replace(@";", string.Empty);

                                                fwarid = fwarid.Replace(@"fwarid=", string.Empty);

                                                String fquantity = icomon.PrintRemoveTextboxSettings(track, "fquantity=", ";");

                                                fquantity = fquantity.Replace(@";", string.Empty);

                                                fquantity = fquantity.Replace(@"fquantity=", string.Empty);

                                                string[] separatorss = { "," };
                                                String[] ffproductid = fproductid.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                                                String[] ffwarid = fwarid.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                                                String[] ffquantity = fquantity.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                                int serialnocnt = ffproductid.Count();

                                                for (int sn = 0; sn < serialnocnt; sn++)
                                                {
                                                    fproductid = ffproductid[sn];
                                                    fwarid = ffwarid[sn];
                                                    fquantity = ffquantity[sn];

                                                    if (int.Parse(fproductid) != prid)
                                                    {
                                                        dgv_salinv.Rows[index].Cells["faddition2"].Value = "";

                                                        break;
                                                    }
                                                    if (int.Parse(fwarid) != warehouseids)
                                                    {
                                                        dgv_salinv.Rows[index].Cells["faddition2"].Value = "";

                                                        break;
                                                    }

                                                    if (fquantity == qty.ToString())
                                                    {
                                                        if (snotrackflg == 1)
                                                        {
                                                            selflg = 1;

                                                            break;
                                                        }

                                                    }
                                                    
                                                }

                                            }

                                            frm_Serialnotrack frm = new frm_Serialnotrack();

                                            frm.snotrackflg = snotrackflg;
                                            frm.snoqty = qty;
                                            frm.snoprodid = prid;
                                            frm.snovno = txt_Invoice_No.Text;
                                            frm.snovnodate = date;
                                            frm.snovindex = vouchertype;
                                            frm.snocostcenter = costid;
                                            frm.snowarehouse = warehouseids;
                                            frm.snoaccid = accid;
                                            
                                            frm.dgv = dgv_salinv;
                                            frm.index = index;
                                            frm.loadingflg = loadingflag;
                                            frm.ffinid = finyid;
                                            frm.selflg = selflg;
                                            frm.ShowDialog();

                                            if (frm.okflg == 0)
                                            {

                                                dgv_salinv.Rows[index].Cells["faddition2"].Value = frm.addition2 + ",;" + frm.addition3 + ",;" + frm.addition4 + ",;" + frm.addition5 + ",;" + frm.addition6 + ",;" + frm.addition7 + ",;" + frm.addition8 + ",;" + frm.addition9 + ",;" + frm.addition10 + ",;" + frm.addition11 + ",;";

                                            }

                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            dgv_salinv.Rows[index].Cells["faddition2"].Value = "";
                        }

                        //SnoT


                        

                    }

                }
                else
                {
                    rowdflag = 0;
                }



                
                





                if (name =="fmrp")
                {
                    String vals = "";
                    try
                    {
                        vals = dgv_salinv.Rows[index].Cells["" + name + ""].Value.ToString();
                    }
                    catch
                    {
                        vals = "";
                    }

                    try
                    {
                        vals = (Math.Abs(Double.Parse(vals))).ToString();
                    }
                    catch
                    {
                        vals = "";
                    }
                    String decval = icomon.LoadDecimalDGV(vals, decimalzerovalue);
                    dgv_salinv.Rows[index].Cells["" + name + ""].Value = decval;
                }

               

                
                if (name == etran)
                {
                    if ((type == "Date") || (type == "Masked Date"))
                    {
                        String dateschk = "";
                        try
                        {
                            dateschk = dgv_salinv.Rows[index].Cells["" + etran + ""].Value.ToString();

                            bool chkdate = icomon.ConvertManisheeDateFormatDGV(dateschk);

                            if (chkdate == false)
                            {
                                dgv_salinv.Rows[index].Cells["" + etran + ""].Value = "";
                            }
                        }
                        catch
                        {
                            dateschk = "";
                        }
                    }
                    else if (type == "Decimal")
                    {
                        try
                        {
                            val = "";
                            val = dgv_salinv.Rows[index].Cells["" + etran + ""].Value.ToString();

                            String value = icomon.LoadDecimalDGV(val, decimalzerovalue);

                            dgv_salinv.Rows[index].Cells["" + etran + ""].Value = value;
                        }
                        catch
                        {
                            dgv_salinv.Rows[index].Cells["" + etran + ""].Value = "";
                        }
                    }
                  
                    else if (type == "Number")
                    {
                        try
                        {
                            val = "";
                            val = dgv_salinv.Rows[index].Cells["" + etran + ""].Value.ToString();

                            icomon.FormatIntegerDgv(etran, val, dgv_salinv, index);
                        }
                        catch
                        {
                            dgv_salinv.Rows[index].Cells["" + etran + ""].Value = "";
                        }
                    }
                }




                try
                {
                    icomon.ActivateDgvFormulaTypeForTaxableValAdd(accst, cnt, dgv_salinv, index, decimalzerovalue, 1);//taxableval only
                }
                catch
                {

                }


                try
                {
                    if (name == "fqty")
                    {
                        if (qtycolnmeflg == 1)
                        {
                            btn_link.PerformClick();

                            qtycolnmeflg = 0;
                        }
                        else
                        {
                            btn_link.PerformClick();
                        }
                    }
                }
                catch
                {

                }


                if ((voucherfdflg == 18) || (voucherfdflg == 19) || (voucherfdflg == 22))
                {
                    if ((name == "fcreditamount") || (name == "fdebitamount") || (name == "fdebitacc"))
                    {


                        Double credamt = 0;
                        Double dbtamt = 0;
                        Double amt = 0;
                        String amtsign = "";
                        Double credamtt = 0;
                        Double tcredamtt = 0;
                        Double dbtamtt = 0;
                        Double tdbtamtt = 0;

                        int frowflg = -1;
                        

                        for (int i = 0; i < dgv_salinv.Rows.Count; i++)
                        {
                            int iaccid = 0;
                            try
                            {
                                iaccid = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fdebitacc"].Value.ToString());
                            }
                            catch
                            {
                                iaccid = 0;
                            }
                            if (iaccid > 0)
                            {

                                if (frowflg == -1)
                                {
                                    frowflg = i;

                                    try
                                    {
                                        credamt = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fcreditamount"].Value);
                                    }
                                    catch
                                    {
                                        credamt = 0;
                                    }

                                    if (credamt != 0)
                                    {
                                        amtsign = "cr";
                                    }
                                    else
                                    {
                                        try
                                        {
                                            dbtamt = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fdebitamount"].Value);
                                        }
                                        catch
                                        {
                                            dbtamt = 0;
                                        }

                                        amtsign = "dr";
                                    }
                                    

                                    
                                }

                                

                                
                                    for (int q = i + 1; q < dgv_salinv.Rows.Count; q++)
                                    {
                                        int qaccid = 0;
                                        try
                                        {
                                            qaccid = Convert.ToInt32(dgv_salinv.Rows[q].Cells["fdebitacc"].Value.ToString());
                                        }
                                        catch
                                        {
                                            qaccid = 0;
                                        }

                                       //2026 ori
                                       /* if (frowflg != q)
                                        {
                                            if (amtsign == "dr")
                                            {
                                                dgv_salinv.Rows[q].Cells["fdebitamount"].Value = "";

                                                
                                            }
                                            else if (amtsign == "cr")
                                            {
                                                dgv_salinv.Rows[q].Cells["fcreditamount"].Value = "";

                                                
                                            }
                                        }*/
                                        //2026 ori

                                        if (qaccid > 0)
                                        {
                                        //2026 ori
                                        /*if (iaccid == qaccid)
                                        {
                                            dgv_salinv.Rows[q].Cells["fdebitamount"].Value = "";

                                            dgv_salinv.Rows[q].Cells["fcreditamount"].Value = "";

                                            dgv_salinv.Rows[q].Cells["faddition1"].Value = "";

                                            dgv_salinv.Rows[q].Cells["fdebitacc"].Value = "";



                                            break;
                                        }*/
                                        //2026 ori

                                        //2026
                                        int acctye = icomon.GetSavedDeatilsMasterActype(qaccid, "flview_accountmaster");

                                        if ((acctye == 7) || (acctye == 8) || (acctye == 9))
                                        {
                                            dgv_salinv.Rows[q].Cells["fdebitamount"].Value = "";

                                            dgv_salinv.Rows[q].Cells["fcreditamount"].Value = "";

                                            dgv_salinv.Rows[q].Cells["faddition1"].Value = "";

                                            dgv_salinv.Rows[q].Cells["fdebitacc"].Value = "";



                                            break;
                                        }
                                        //2026
                                        }
                                    }
                                
                            }
                            else
                            {
                                dgv_salinv.Rows[i].Cells["fdebitamount"].Value = "";

                                dgv_salinv.Rows[i].Cells["fcreditamount"].Value = "";

                                dgv_salinv.Rows[i].Cells["faddition1"].Value = "";
                            }

                            if (i == index)
                            {

                                amtsign = "";

                                if ((name == "fcreditamount") || (name == "fdebitamount"))
                                {

                                    if (name == "fcreditamount")
                                    {


                                        try
                                        {
                                            credamt = Convert.ToDouble(dgv_salinv.Rows[index].Cells["fcreditamount"].Value);
                                        }
                                        catch
                                        {
                                            credamt = 0;
                                        }

                                        if (credamt != 0)
                                        {
                                            dgv_salinv.Rows[index].Cells["fdebitamount"].Value = "";
                                        }

                                        amt = credamt;

                                        amtsign = "cr";


                                    }
                                    else
                                    {

                                        try
                                        {
                                            dbtamt = Convert.ToDouble(dgv_salinv.Rows[index].Cells["fdebitamount"].Value);
                                        }
                                        catch
                                        {
                                            dbtamt = 0;
                                        }

                                        if (dbtamt != 0)
                                        {
                                            dgv_salinv.Rows[index].Cells["fcreditamount"].Value = "";
                                        }

                                        amt = dbtamt;

                                        amtsign = "dr";



                                    }


                                    if (amt != 0)
                                    {

                                        String get_string = "";
                                        try
                                        {
                                            get_string = Convert.ToString(dgv_salinv.Rows[index].Cells["faddition1"].Value);
                                        }
                                        catch
                                        {
                                            get_string = "";
                                        }

                                        String chkaccid = icomon.PrintRemoveTextboxSettings(get_string, "accid=", ";");

                                        chkaccid = chkaccid.Replace(@";", string.Empty);

                                        chkaccid = chkaccid.Replace(@"accid=", string.Empty);

                                        if (chkaccid != accid.ToString())
                                        {
                                            get_string = "";

                                            dgv_salinv.Rows[index].Cells["faddition1"].Value = "";
                                        }


                                        String fdrcr = icomon.PrintRemoveTextboxSettings(get_string, "refformula=", ";");

                                        fdrcr = fdrcr.Replace(@";", string.Empty);

                                        fdrcr = fdrcr.Replace(@"refformula=", string.Empty);

                                        if (amtsign != fdrcr)
                                        {
                                            dgv_salinv.Rows[index].Cells["faddition1"].Value = "";

                                            get_string = "";
                                        }

                                        String refstr = "";
                                        String DueDatestr = "";



                                        int newrefflg = 0;
                                        int onaccrefflg = 0;
                                        int dgvamtrefflg = 0;

                                        String refvvalue = "";
                                        String refformula = "";

                                        String Adjamtvalue = "";
                                        

                                        String VNBid = "0";
                                        if (loadingflag == 1)
                                        {
                                            VNBid = icomon.GetVoucherBid(txt_Invoice_No.Text, vouchertype, finyid);

                                            if ((VNBid == null) || (VNBid == ""))
                                            {
                                                VNBid = "0";
                                            }



                                        }


                                        int acctye = icomon.GetSavedDeatilsMasterActype(accid, "flview_accountmaster");

                                        if ((acctye == 7) || (acctye == 8) || (acctye == 9))
                                        {
                                            if (chk_update_finance.Checked == true)
                                            {

                                                Frm_billadjustment billajust = new Frm_billadjustment(rid, amtsign, amt, accid, date, duedate, costid);


                                                billajust.txt_amnt.Text = icomon.LoadDecimalDGV(amt.ToString(), decimalzerovalue);
                                                billajust.txt_decimalpoint.Text = decimalzerovalue;

                                                billajust.flgchk = 2;

                                                billajust.indexx = index;



                                                billajust.Get_string = get_string;

                                                billajust.Tdgv = dgv_salinv;

                                                billajust.ovrrefids = VNBid;

                                                billajust.ShowDialog();

                                                if (billajust.cancelflag == 1)
                                                {


                                                    refvvalue = billajust.totstr;
                                                    newrefflg = billajust.newrefflag;
                                                    onaccrefflg = billajust.onaccflag;
                                                    dgvamtrefflg = billajust.dgvamtflag;
                                                    refformula = billajust.drcr;
                                                    refstr = billajust.refstr;
                                                    DueDatestr = billajust.Datestr;


                                                    Adjamtvalue = billajust.Adjamtvalue;
                                                    

                                                    dgv_salinv.Rows[index].Cells["faddition1"].Value = "refvvalue=" + refvvalue + ";" + "newrefflg=" + newrefflg + ";" + "onaccrefflg=" + onaccrefflg + ";" + "dgvamtrefflg=" + dgvamtrefflg + ";" + "refformula=" + refformula + ";" + "refstr=" + refstr + ";" + "DueDatestr=" + DueDatestr + ";" + "Adjamtvalue=" + Adjamtvalue + ";" + "accid=" + accid + ";";





                                                }
                                            }

                                        }

                                    }

                                }
                            }


                            try
                            {
                                credamtt = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fcreditamount"].Value);
                            }
                            catch
                            {
                                credamtt = 0;
                            }

                            tcredamtt = tcredamtt + credamtt;

                            txt_credit_amount.Text = icomon.LoadDecimalDGV(tcredamtt.ToString(), decimalzerovalue);

                            try
                            {
                                dbtamtt = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fdebitamount"].Value);
                            }
                            catch
                            {
                                dbtamtt = 0;
                            }

                            tdbtamtt = tdbtamtt + dbtamtt;

                            txt_debit_amount.Text = icomon.LoadDecimalDGV(tdbtamtt.ToString(), decimalzerovalue);

                            txt_netamount.Text = icomon.LoadDecimalDGV((tcredamtt - tdbtamtt).ToString(), decimalzerovalue);
                        }

                        


                    }

                   
                    
                }
               
            }
            catch
            {

            }


            

            
            
        }

        private void cmb_customer_Leave(object sender, EventArgs e)
        {
            int accid = 0;
            try
            {
                accid = int.Parse(cmb_customer.SelectedValue.ToString());
            }
            catch
            {
                accid = 0;
            }
            if (accid > 0)
            {
                try
                {
                    int searchprod = accid;

                    if (lbl_customer_list.Text == "")
                    {
                        lbl_customer_list.Text = searchprod.ToString();
                    }
                    else
                    {
                        lbl_customer_list.Text = icomon.AddIdIfNotExists(lbl_customer_list.Text, searchprod);
                    }
                }
                catch
                {

                }
            }
        }

        private void dgv_salinv_CellLeave(object sender, DataGridViewCellEventArgs e)
        {

            formtflag = 1;

            
               
        }

        private void dgv_salinv_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        
        private void dgv_salinv_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {


            
            try
            {

                try
                {
                    if (e.Control is ComboBox)
                    {

                        cb = (DataGridViewComboBoxEditingControl)e.Control;

                        if (cb != null)
                        {
                            formtflag = 0;

                            searchcolindex = dgv_salinv.CurrentCell.ColumnIndex;
                            int index = dgv_salinv.CurrentRow.Index;
                            colsearchname = "";
                            colsearchname = dgv_salinv.Columns[searchcolindex].Name.ToString();

                            if ((colsearchname != "fprodid") && (colsearchname != "fdebitacc") && (colsearchname != "fcreditacc")) ;
                            {


                                cb.DropDownStyle = ComboBoxStyle.DropDown;
                                cb.AutoCompleteSource = AutoCompleteSource.ListItems;
                                cb.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
                            }


                            cb.DropDownHeight = 106;






                            if ((colsearchname == "fprodid") || (colsearchname == "fdebitacc") || (colsearchname == "fcreditacc"))
                            {
                                //if (e.Control is ComboBox combo)
                                //{
                                    // Enable dynamic async search inside DataGridView cell


                                    cb.DropDownStyle = ComboBoxStyle.DropDown;

                                    cb.AutoCompleteMode = AutoCompleteMode.None;

                                cb.TextUpdate -= OnTextUpdate;
                                cb.TextUpdate += OnTextUpdate;

                                //new FastSearchComboBox(cb, "fl_productmaster");
                                //}
                            }


                            cb.TextChanged -= new EventHandler(cb_TextChanged);
                            cb.TextChanged += new EventHandler(cb_TextChanged);




                            formtflag = 0;

                            
                            cb.SelectionChangeCommitted -= new EventHandler(cb_selectedindex);
                            cb.SelectionChangeCommitted += new EventHandler(cb_selectedindex);
                            


                        }

                        cb.KeyDown -= dgv_salinv_KeyDown_1;
                        cb.KeyDown += dgv_salinv_KeyDown_1;

                        cbflg = 0;

                        
                        cb.KeyPress -= dgv_salinv_KeyPress;
                        cb.KeyPress += dgv_salinv_KeyPress;
                        

                    }
                    else
                    {

                        colsearchname = "";
                        tb = (DataGridViewTextBoxEditingControl)e.Control;
                        tb.KeyDown -= dgv_salinv_KeyDown_1;
                        tb.KeyDown += dgv_salinv_KeyDown_1;

                        cbflg = 1;

                        
                        tb.KeyPress -= dgv_salinv_KeyPress;
                        tb.KeyPress += dgv_salinv_KeyPress;
                        

                        //textbox to multiline textbox
                        searchcolindex = dgv_salinv.CurrentCell.ColumnIndex;
                        int index = dgv_salinv.CurrentRow.Index;
                        if ("fdesc" == dgv_salinv.Columns[searchcolindex].Name.ToString())
                        {
                            
                            dgv_salinv.Columns[searchcolindex].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                        }
                        
                    }



                }
                catch
                {

                }

                
            }
            catch
            {

            }

            try
            {
                qtycolsername = dgv_salinv.Columns[dgv_salinv.CurrentCell.ColumnIndex].Name.ToString();
            }
            catch
            {
                qtycolsername = "";
            }
            
        }

        
        void OnTextUpdate(object sender, EventArgs e)
        {
            string searchText = cb.Text;
            int selectionStart = cb.SelectionStart;

            try
            {

                cb.BeginUpdate();
                bool chkloadprod = false;

                if (colsearchname == "fprodid")
                {
                    chkloadprod = icomon.TransactionLoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch", searchText, lbl_prodcuct_list.Text.Trim(), _combobox, 1);
                }
                if (colsearchname == "fdebitacc")
                {
                    chkloadprod = LoadCustomerMaster(searchText);
                }
                if (colsearchname == "fcreditacc")
                {
                    chkloadprod = LoadAccountMaster(searchText);
                }
                cb.EndUpdate();


                // Restore cursor placement
                cb.Text = searchText;
                cb.SelectionStart = selectionStart;
                cb.SelectionLength = 0;

                if (!cb.DroppedDown && chkloadprod == true)
                {
                    cb.DroppedDown = true;
                    System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                }
                
            }
            
            catch
            {
                
            }
        }



        void cb_selectedindex(object sender, EventArgs e)
        {
            try
            {
                
                uroweditflag = 1;

            }
            catch
            {

            }
        }



        
        void cb_TextChanged(object sender, EventArgs e)
        {
            

            int index = dgv_salinv.CurrentRow.Index;

            try
            {
                if (formtflag == 0)
                {
                    if (colsearchname != "funit")
                    {
                        

                            if (cb.SelectedValue == null)
                            {
                                dgv_salinv.Rows[index].Cells["" + colsearchname + ""].Value = 0;

                                if (colsearchname == "fprodid")
                                {
                                
                                     prodtflag = 0;

                                }
                                if (colsearchname == "ftax")
                                {
                                     taxflagchange = 0;

                                }
                                

                            }

                       
                        


                    }

                    else if (colsearchname == "funit")
                    {
                       

                        if (cb.SelectedValue == null)
                        {
                            
                            dgv_salinv.Rows[index].Cells["" + colsearchname + ""].Value = "";

                            if (colsearchname == "funit")
                            {
                                unitflag = 0;

                            }
                            
                        }
                    }




                }

               
            }
            catch
            {
                if (colsearchname != "funit")
                {
                    dgv_salinv.Rows[index].Cells["" + colsearchname + ""].Value = 0;

                    if (colsearchname == "fprodid")
                    {
                        
                        prodtflag = 0;

                        taxflagchange = 0;

                    }
                    if (colsearchname == "ftax")
                    {
                        taxflagchange = 0;

                    }
                    
                }
                else if (colsearchname == "funit")
                {
                    dgv_salinv.Rows[index].Cells["" + colsearchname + ""].Value = "";

                    if (colsearchname == "funit")
                    {
                        unitflag = 0;

                    }
                }

            }

            
        }

        


       
        

        private void dgv_salinv_CellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            
        }

        private void dgv_salinv_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            
        }

        private void dgv_salinv_KeyDown_1(object sender, KeyEventArgs e)
        {
            int index = 0;
            try
            {
                index = dgv_salinv.CurrentRow.Index;

            }
            catch { }

            String name = "";
            try
            {
                name = dgv_salinv.Rows[index].Cells["fprodid"].FormattedValue.ToString();
            }
            catch { }

            
            try
            {
                if (dgv_salinv.CurrentRow.Selected == true)
                {
                    
                    if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                    {
                        
                        validateWithKeyboard = true;
                    }
                    else
                    {
                        validateWithKeyboard = false;
                    }
                    


                    if (e.KeyCode == Keys.D && e.Modifiers == Keys.Control)
                    {
                        try
                        {

                          
                            DeleteIndexDgv(index, name);

                            
                        }
                        catch { }

                    }

                    if ((e.Modifiers == Keys.Control) && (e.KeyCode == Keys.I))
                    {
                        try
                        {
                            InsertIndexDgv(index, name);
                        }
                        catch
                        {

                        }
                    }

                    if ((e.Control) && (e.KeyCode == Keys.U))
                    {
                        try
                        {
                            summarydetails();
                        }
                        catch
                        {

                        }
                    }

                    if ((e.Control) && (e.KeyCode == Keys.E))
                    {
                        try
                        {
                           
                            
                            int ind = dgv_salinv.CurrentCell.ColumnIndex;
                            String s = dgv_salinv.Columns[ind].Name.ToString();
                            
                            MasterFunction(index, s);
                        }
                        catch
                        {

                        }
                    }

                    //2026//
                    if (e.KeyCode == Keys.F1)
                    {
                        try
                        {


                            int ind = dgv_salinv.CurrentCell.ColumnIndex;
                            String s = dgv_salinv.Columns[ind].Name.ToString();

                            TextBox tox = new TextBox();
                            ComboBox com = new ComboBox();

                            if (s == "fdebitacc")
                            {
                                AccountSearch formacc = new AccountSearch(0, com, tox, "-1", (voucherfdflg + "," + fdebitaccdef));
                                formacc.ShowDialog();
                                try
                                {
                                    if (AccountSearch.instance.cmbid != "")
                                    {
                                        LoadCustomerMaster(AccountSearch.instance.cmbText);

                                        cb.SelectedValue = AccountSearch.instance.cmbid;

                                        dgv_salinv.Rows[index].Cells["" + s + ""].Value = int.Parse(cb.SelectedValue.ToString());
                                    }
                                    
                                   
                                }
                                catch
                                {

                                }
                            }
                            else if (s == "fprodid")
                            {
                                AccountSearch formacc = new AccountSearch(0, com, tox, "-2", "");
                                formacc.ShowDialog();
                                try
                                {
                                    if (AccountSearch.instance.cmbid != "")
                                    {

                                        if (add4value == 1)
                                        {
                                            rbtn_barcodenme.Checked = true;
                                            iproductitm.LoadmasterForDgvCmbproduct(fprodid, "flview_productmaster", "ProductSearch", add4value.ToString());

                                        }

                                        else if (add4value == 2)
                                        {
                                            rbtn_pbarcode1.Checked = true;
                                            iproductitm.LoadmasterForDgvCmbproduct(fprodid, "flview_productmaster", "ProductSearch", add4value.ToString());

                                        }
                                        else if (add4value == 0)
                                        {

                                            icomon.TransactionLoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch", AccountSearch.instance.cmbText, lbl_prodcuct_list.Text.Trim(), _combobox, 1);
                                        }

                                        cb.SelectedValue = AccountSearch.instance.cmbid;

                                        dgv_salinv.Rows[index].Cells["" + s + ""].Value = int.Parse(cb.SelectedValue.ToString());
                                    }


                                }
                                catch
                                {

                                }
                            }


                        }
                        catch
                        {

                        }
                        
                    }
                    //2026//





                }


            }
            catch
            {

            }


            
        }


        private void DeleteIndexDgv(int index, string name)
        {
            try
            {


                if (index >= 0)
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete  " + name + "?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        
                        rowdflag = 1;

                        

                        dgv_salinv.Rows.RemoveAt(index);

                        
                        dgv_salinv.Rows.Add();
                            

                        if (cbflg == 0)
                        {

                            dgv_salinv.NotifyCurrentCellDirty(true);
                            prodtflag = 1;
                            taxflagchange = 1;
                            unitflag = 1;
                            
                        }


                    }
                }
            }
            catch
            {

            }
        }

        private void InsertIndexDgv(int index, string name)
        {
            try
            {
                if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
                {

                    if (index >= 0)
                    {
                        DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Insert The Row Before " + name + "?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dialogresult == DialogResult.Yes)
                        {

                            rowinsertflg = 1;

                            dgv_salinv.Rows.Insert(index);

                            rowinsertflg = 0;

                        }
                    }
                }
            }
            catch 
            {
               
            }
        }

        private void dgv_salinv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cellclickn = dgv_salinv.CurrentCell.OwningColumn.Name;
        }

        
       

        private void dgv_salinv_Scroll(object sender, ScrollEventArgs e)
        {
           
            
        }

        private void dgv_salinv_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
        {


        }

        private void txt_tcspercentage_Leave(object sender, EventArgs e)
        {
            
            
        }

        private void dgv_salinv_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            int index = 0;
            try
            {
                index = dgv_salinv.CurrentRow.Index;
            }
            catch
            {
                
            }

          

            etran = "";
            type = "";

            switch (dgv_salinv.Columns[e.ColumnIndex].Name)
            {
                case "fextra1":
                    etran = "fextra1";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra1", index);
                    break;

                case "fextra2":
                    etran = "fextra2";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra2", index);
                    break;

                case "fextra3":
                    etran = "fextra3";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra3", index);
                    break;

                case "fextra4":
                    etran = "fextra4";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra4", index);
                    break;

                case "fextra5":
                    etran = "fextra5";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra5", index);
                    break;

                case "fextra6":
                    etran = "fextra6";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra6", index);
                    break;

                case "fextra7":
                    etran = "fextra7";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra7", index);
                    break;

                case "fextra8":
                    etran = "fextra8";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra8", index);
                    break;

                case "fextra9":
                    etran = "fextra9";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra9", index);
                    break;

                case "fextra10":
                    etran = "fextra10";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra10", index);
                    break;

                case "fextra11":
                    etran = "fextra11";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra11", index);
                    break;

                case "fextra12":
                    etran = "fextra12";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra12", index);
                    break;

                case "fextra13":
                    etran = "fextra13";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra13", index);
                    break;

                case "fextra14":
                    etran = "fextra14";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra14", index);
                    break;

                case "fextra15":
                    etran = "fextra15";
                    type = icomon.ActivateDgvToGetColumnName(dgv_salinv, accst, cnt, "fextra15", index);
                    break;
            }


            if (dgv_salinv.Columns[e.ColumnIndex].Name == "fqty")
            {
                linkqty = 0;
                try
                {
                    linkqty = Convert.ToDouble(dgv_salinv.Rows[index].Cells["fqty"].Value.ToString());
                }
                catch
                {
                    linkqty = 0;
                }
            }


            




        }

        private void dgv_salinv_MouseDown(object sender, MouseEventArgs e)
        {
            int index = 0;
            try
            {
                index = dgv_salinv.CurrentRow.Index;

            }
            catch 
            {
                index = 0;
            }

            
            String name = "";
            try
            {
                name = dgv_salinv.Rows[index].Cells["fprodid"].FormattedValue.ToString();
            }
            catch { }


            if (e.Button == MouseButtons.Right)
            {

                try
                {

                    

                    if (dgv_salinv.Rows[index].Selected == true)
                    {
                        DeleteIndexDgv(index, name);
                    }

                }
                catch { }
            }


            
           
        }

        private void dgv_salinv_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void dgv_salinv_ColumnDisplayIndexChanged(object sender, DataGridViewColumnEventArgs e)
        {
            
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            clsflg = false;

            DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Close the Screen?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogresult == DialogResult.Yes)
            {
                clsflg = true;

                this.Close();
            }
            
        }

        private void btn_summary_Click(object sender, EventArgs e)
        {
            

            
            summarydetails();


        }

        public void summarydetails()
        {
            if (summaryflag == 0)
            {
                tabControl_Body.SelectedTab = tab_body_custom;

                SummaryPanelInfo();

                summaryflag = 1;
            }
            else
            {
                tabControl_Body.SelectedTab = tab_Product;

                pnl_custom_summary.Visible = false;

                pnl_custom_summary.AutoScroll = false;

                summaryflag = 0;
            }
        }

        public void SummaryPanelInfo()
        {
            pnl_custom_summary.Visible = true;

            pnl_custom_summary.AutoScroll = true;

            icomon.SummaryDetails(accst, cnt, pnl_custom_summary, dgv_salinv, pnl_footer, lbl_tcsperval, lbl_overalldisperval, lbl_overallfreightperval, vouchertype, decimalzerovalue, voucherfdflg);
        }

        private void btn_sum_close_Click(object sender, EventArgs e)
        {
            
        }

        private void txt_roff_Leave(object sender, EventArgs e)
        {
            

            Double fnettotamt = 0;
            try
            {
                fnettotamt = icomon.GetBodyTotal(dgv_salinv, lbl_totalvalper, accst, cnt, netflagggg);//froundoff
            }
            catch
            {
                fnettotamt = 0;
            }

            icomon.AutoMaticROFFWithoutAutoMaticRoff(froundoff, txt_roff, txt_netamount, decimalzerovalue, fnettotamt);
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            add4value = 0;

            loadingflag = 0;
            newcflag = 1;
            costcenlflag = 0;
            clear();
            
            try
            {
                TabControlOriginalPosition();
                dgv_salinv.HorizontalScrollingOffset = 0;

                dgv_salinv.FirstDisplayedScrollingRowIndex = 0;
                
            }
            catch { }

            newcflag = 0;


            uroweditflag = 0;

            linkstatflg = 0;
        }

        public void produnittaxflag()
        {
            
            unitflag = 1;
            taxflagchange = 1;
            prodtflag = 1;
            editflag = 0;
            
        }

        public void clearLabel()
        {
            lbl_createdon.Text = "";
            lbl_lastediton.Text = "";
            lbl_username.Text = "";
            lbl_createdondt.Text = "";
            lbl_lasteditondt.Text = "";

           
        }

        public void clear()
        {
            if (newcflag != 2)
            {
                txt_Invoice_No.ReadOnly = true;
            }
            

            String txtboxvno = txt_Invoice_No.Text;
            int costcenteru = 0;
            ClearTextbox();
            ClearPictureBox();
            ClearRichTextbox();
            if (voucherfdflg != 4)
            {
                ClearDate();
            }
            
            ClearMaskedDate();
            ClearCombobox();
            clearLabel();

            
            ClearDGV();

            
            ClearFooterLabel();
            

            
            if (newcflag == 1)
            {
                lbl_customer_list.Text = "";

                lbl_account_list.Text = "";

                LoadCustomerMaster("");

                LoadAccountMaster("");

                LoadCostCenterMaster();

                LoadWareHouseMaster();

                icomon.LoadState(cmb_Place_fo_supply);

                if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                {

                }
                else
                {

                    icomon.Loadpaymentterms(cmb_payment_terms);
                }

                icomon.LoadCurrency(cmb_currency);

                //icomon.LoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch");//product master load

                icomon.LoadTaxmasterForDgvCmb(ftax, "flview_taxmaster");

                icomon.LoadPriceBook(cmb_pricebook);//load pricebook

               

                
            }


           

            LoadSettings();

            if (newcflag == 1 || newcflag == 5)
            {
                if (costcenterflag == 0 || costcenterflag == 2)
                {
                    if (costcenterwiseflg > 0)
                    {
                        

                        costcenteru = 0;
                        try
                        {
                            costcenteru = int.Parse(cmb_costcenter.SelectedValue.ToString());
                        }
                        catch
                        {
                            costcenteru = 0;
                        }

                        String vnumber = icomon.LoadVnoCostCenterWise(2, costcenteru, vouchertype, finyid, txtboxvno);
                        txt_Invoice_No.Text = vnumber;

                    }

                    else
                    {
                        
                        String vnumber = icomon.NextGetVno(2, vouchertype, finyid, txtboxvno);
                        txt_Invoice_No.Text = vnumber;
                    }
                }
                else
                {
                    
                    String vnumber = icomon.NextGetVno(2, vouchertype, finyid, txtboxvno);
                    txt_Invoice_No.Text = vnumber;
                }
                
                
            }


            
            if (newcflag == 0)
            {

                if (costcenterflag == 0 || costcenterflag == 2)
                {
                    if (costcenterwiseflg > 0)
                    {
                        

                        costcenteru = 0;
                        try
                        {
                            costcenteru = int.Parse(cmb_costcenter.SelectedValue.ToString());
                        }
                        catch
                        {
                            costcenteru = 0;
                        }
                        String vnumber = icomon.LoadVnoCostCenterWise(1, costcenteru, vouchertype, finyid, txtboxvno);
                        txt_Invoice_No.Text = vnumber;
                    }

                    else
                    {
                        

                        String vnumber = icomon.NextGetVno(1, vouchertype, finyid, txtboxvno);
                        txt_Invoice_No.Text = vnumber;
                    }
                }
                else
                {
                    

                    String vnumber = icomon.NextGetVno(1, vouchertype, finyid, txtboxvno);
                    txt_Invoice_No.Text = vnumber;
                }

                
            }

            
            hid = 0;

            suspendflag = 0;

            

            vouchvalues = "";

            prevnextflag = 0;

         
            GetDate = "";

            newcflag = 0;

            
            produnittaxflag();

            paymntflg = 0;


            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
            {
                try
                {
                    cmb_payment_terms.SelectedIndex = 0;
                }
                catch
                {

                }

                grosspayrecflg = 1;
            }

            txt_debit_amount.Text = "";
            txt_credit_amount.Text = "";


            if ((voucherfdflg == 1) || (voucherfdflg == 7) || (voucherfdflg == 8) || (voucherfdflg == 9) || (voucherfdflg == 11) || (voucherfdflg == 13))
            {
                if (voucherfdflg != 11)
                {
                  
                    chkb_add_shipping.Checked = false;
                }

                if ((voucherfdflg == 9) || (voucherfdflg == 11) || (voucherfdflg == 13))
                {
                    chkb_update_stock.Checked = false;

                    chk_update_finance.Checked = false;
                }
            }

            if ((voucherfdflg == 10) || (voucherfdflg == 12))
            {
                chk_update_finance.Checked = false;
            }

            if ((voucherfdflg == 4) || (voucherfdflg == 5) || (voucherfdflg == 6))
            {
                chkb_add_shipping.Checked = false;

                chk_update_finance.Checked = false;
            }

            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17) || (voucherfdflg == 18) || (voucherfdflg == 19))
            {
                chkb_add_shipping.Checked = false;

                chkb_update_stock.Checked = false;
            }

            if ((voucherfdflg == 20) || (voucherfdflg == 21))
            {
                chkb_update_stock.Checked = false;
            }

            if (voucherfdflg != 15 && voucherfdflg != 16 && voucherfdflg != 17 && voucherfdflg != 18 && voucherfdflg != 19)
            {
                productnameclear();

                lbl_closingstock.Text = "";
                lbl_closingstock.BackColor = Color.FromArgb(61, 140, 240);
            }

            lbl_whatsapp.Text = "";

            validateWithKeyboard = false;

            lbl_prodcuct_list.Text = "";

            lbl_customer_list.Text = "";

            lbl_account_list.Text = "";

            if (einvoiceflg == 1)
            {
                transportTabBuilder.cmb_einvtransType.SelectedIndex = 0;
            }
            if (ewayflg == 1)
            {
                transportTabBuilder.cmb_TransportMode.SelectedIndex = 0;
                transportTabBuilder.cmb_subType.SelectedIndex = 0;
                transportTabBuilder.cmb_SubSupplyType.SelectedIndex = 0;
                transportTabBuilder.cmb_Doctype.SelectedIndex = 0;
                transportTabBuilder.cmb_ewbcanrea.SelectedIndex = 0;
                transportTabBuilder.cmb_eTransType.SelectedIndex = 0;
            }
            if (eexportflg == 1)
            {
                transportTabBuilder.cmb_claimrefund.SelectedIndex = 0;
                transportTabBuilder.cmb_exporttype.SelectedIndex = 0;
            }
        }


        public void LoadSettings()
        {
            lbl_pending.Text = "Pending";
            lbl_pending.ForeColor = Color.Lime;

            String updatestockdef = icomon.Settingvalue(accset, "fupdatestockdef=");
            if (updatestockdef == "1")
            {
                chkb_update_stock.Checked = true;
            }
            else
            {
                chkb_update_stock.Checked = false;
            }



            String makereceiptdef = icomon.Settingvalue(accset, "fmakereceiptdef=");
            if (makereceiptdef == "1")
            {
                chkb_make_receipt.Checked = true;
            }
            else
            {
                chkb_make_receipt.Checked = false;
            }

            String shiptodef = icomon.Settingvalue(accset, "fshiptodef=");
            if (shiptodef == "0")
            {
                chkb_add_shipping.Checked = false;
            }
            else
            {
                chkb_add_shipping.Checked = true;
            }


            String currencydef = icomon.Settingvalue(accset, "fcurrencydef=");
            if (currencydef != "0")
            {
                cmb_currency.SelectedValue = currencydef;

                currencyid = 0;
                try
                {
                    currencyid = int.Parse(currencydef);
                }
                catch
                {
                    currencyid = 0;
                }

                icomon.LoadConversionForCurrency(txt_conv, currencyid.ToString());

                
                
            }

            try
            {
                cmb_pricebook.SelectedValue = 1;
            }
            catch
            {

            }

            
            if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
            {


                String paymenttermsdef = icomon.Settingvalue(accset, "fpaymenttermsdef=");



                try
                {
                    cmb_payment_terms.SelectedValue = paymenttermsdef;
                }
                catch
                {

                }
            }
           
                    try
                    {
                        cmb_customer.SelectedValue = fdebitaccdef;
                    }
                    catch
                    {

                    }
                
                    try
                    {
                        cmb_sales_ac.SelectedValue = fcreditAccdef;
                    }
                    catch
                    {

                    }
               
                   
                        if (costcenterdef != "")
                        {
                            //normal user
                            if (costcenterflag == 0 || costcenterflag == 2)
                            {
                                if (costcenterwiseflg > 0)
                                {

                                    if (costcenlflag == 1)
                                    {


                                        try
                                        {
                                            cmb_costcenter.SelectedValue = costids.ToString();
                                        }
                                        catch
                                        {

                                        }
                                    }
                                    else
                                    {

                                        try
                                        {
                                            cmb_costcenter.SelectedValue = ccid.ToString();
                                        }
                                        catch
                                        {

                                        }
                                    }
                                }

                                else
                                {
                                    try
                                    {
                                        cmb_costcenter.SelectedValue = costcenterdef;
                                    }
                                    catch
                                    {

                                    }
                                }
                            }
                            else
                            {
                                try
                                {
                                    cmb_costcenter.SelectedValue = costcenterdef;
                                }
                                catch
                                {

                                }
                            }


                        }
                   
                if (warehousedef != "")
                {
                    try
                    {
                        cmb_warehouse.SelectedValue = warehousedef;
                    }
                    catch
                    {

                    }
                }

                if (warehouseflag == 0 || warehouseflag == 2)
                {
                    
                    try
                    {
                        cmb_warehouse.SelectedValue = whid.ToString();
                    }
                    catch
                    {
                        cmb_warehouse.SelectedValue = "0";
                    }
                    

                }
                
            
            
        }

        

        public bool LoadCustomerMaster(String searchText)
        {
            bool chkload = false;
            if (voucherfdflg != 19)
            {

                if (fdebitaccdef == "0")
                {

                    /* icomon.Loadaccountmaster(cmb_customer);

                     icomon.LoadmasterForDgvCmb(fdebitacc, "flview_accountmaster", "CustomerSearch");*/

                    chkload = icomon.TransactionLoadmasterForDgvCmb(fdebitacc, "flview_accountmaster", "CustomerSearch", searchText, lbl_customer_list.Text.Trim(), cmb_customer, 3);

                }
                else
                {
                    /*icomon.LoadChainGroup(cmb_customer, fdebitaccdef, "flview_accountmaster", "fl_customermaster", "CustomerSearch");

                    icomon.LoadChainGroupFordgvCmb(fdebitacc, fdebitaccdef, "flview_accountmaster", "fl_customermaster", "CustomerSearch");*/

                    chkload= icomon.TransactionLoadChainGroup(fdebitacc, fdebitaccdef, "flview_accountmaster", "fl_customermaster", "CustomerSearch", cmb_customer, searchText, lbl_customer_list.Text.Trim());

                }
            }
            else
            {
                if (fdebitaccdef == "0")
                {
                    /*icomon.LoadChainGroupPRPC(cmb_customer, "flview_accountmaster", "fl_customermaster", "CustomerSearch");

                    icomon.LoadChainGroupFordgvCmbPRPC(fdebitacc, "flview_accountmaster", "fl_customermaster", "CustomerSearch");*/

                    icomon.TransactionLoadChainGroupPRPC(fdebitacc, "flview_accountmaster", "fl_customermaster", "CustomerSearch", cmb_customer, searchText, lbl_customer_list.Text.Trim());

                }
            }
            return chkload;
        }


        public bool LoadAccountMaster(String searchText)
        {
            bool chkload = false;

            if (fcreditAccdef == "0")
            {
                if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
                {

                    /* icomon.Loadaccountmaster(cmb_sales_ac);

                     icomon.LoadmasterForDgvCmb(fcreditacc, "flview_accountmaster", "CustomerSearch");*/


                    chkload = icomon.TransactionLoadmasterForDgvCmb(fcreditacc, "flview_accountmaster", "CustomerSearch", searchText, lbl_account_list.Text.Trim(), cmb_sales_ac, 3);

                }
                else
                {
                    /* icomon.LoadChainGroupPRPC(cmb_sales_ac, "flview_accountmaster", "fl_customermaster", "CustomerSearch");

                     icomon.LoadChainGroupFordgvCmbPRPC(fcreditacc, "flview_accountmaster", "fl_customermaster", "CustomerSearch");*/

                    icomon.TransactionLoadChainGroupPRPC(fcreditacc, "flview_accountmaster", "fl_customermaster", "CustomerSearch", cmb_sales_ac, searchText, lbl_account_list.Text.Trim());

                }
            }
            else
            {
                /* icomon.LoadChainGroup(cmb_sales_ac, fcreditAccdef, "flview_accountmaster", "fl_customermaster", "CustomerSearch");

                 icomon.LoadChainGroupFordgvCmb(fcreditacc, fcreditAccdef, "flview_accountmaster", "fl_customermaster", "CustomerSearch");*/

                chkload = icomon.TransactionLoadChainGroup(fcreditacc, fcreditAccdef, "flview_accountmaster", "fl_customermaster", "CustomerSearch", cmb_sales_ac, searchText, lbl_account_list.Text.Trim());

            }

            return chkload;
        }

        public void LoadCostCenterMaster()
        {
            if (costcenterdef == "0")
            {
                icomon.Loadcostcenter(cmb_costcenter);

                icomon.LoadmasterForDgvCmb(fcostcenter, "flview_costcentermaster", "CostcenterSearch");

                
            }
            else
            {
                icomon.LoadChainGroup(cmb_costcenter, costcenterdef, "flview_costcentermaster", "fl_costcentermaster", "CostcenterSearch");

                icomon.LoadChainGroupFordgvCmb(fcostcenter, costcenterdef, "flview_costcentermaster", "fl_costcentermaster", "CostcenterSearch");

                
            }
        }


        public void LoadWareHouseMaster()
        {
            if (warehousedef == "0")
            {
                icomon.Loadwarehouse(cmb_warehouse);

                icomon.LoadmasterForDgvCmb(fwarehouse, "flview_warehousemaster", "WarehouseSearch");

                
            }

            else
            {
                icomon.LoadChainGroup(cmb_warehouse, warehousedef, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");

                icomon.LoadChainGroupFordgvCmb(fwarehouse, warehousedef, "flview_warehousemaster", "fl_warehouse", "WarehouseSearch");

               
            }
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

           
        }

        private void ClearDate()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is DateTimePicker)
                        (control as DateTimePicker).Value = DateTime.Now;
                    else
                        func(control.Controls);
            };

            func(Controls);

            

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

           
        }

        private void tab_body_custom_Click(object sender, EventArgs e)
        {
            
        }

        private void tabControl_Body_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl_Body.SelectedTab == tab_Product)
            {
                pnl_custom_summary.Visible = false;

                pnl_custom_summary.AutoScroll = false;

                summaryflag = 0;
            }
        }

        
        private void dgv_salinv_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            uroweditflag = 1;

            int ind = dgv_salinv.CurrentRow.Index;
            try
            {
                if (colsearchname != "")
                {
                    if (dgv_salinv.IsCurrentCellDirty)
                    {
                        try
                        {
                           

                            dgv_salinv.CommitEdit(DataGridViewDataErrorContexts.Commit);

                            

                            if (colsearchname == "fprodid")
                            {
                                prodtflag = 0;
                                
                            }
                            if (colsearchname == "ftax")
                            {
                                taxflagchange = 0;
                            }
                            if (colsearchname == "funit")
                            {

                                unitflag = 0;

                            }



                        }
                        catch
                        {

                        }
                    }
                }
            }
            catch
            {

            }

            try
            {
                if (qtycolsername == "fqty")
                {
                    try
                    {
                        dgv_salinv.CommitEdit(DataGridViewDataErrorContexts.Commit);

                        qtycolnmeflg = 1;
                    }
                    catch
                    {

                    }
                }
            }
            catch
            {

            }


            

            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
            {
                try
                {
                    if (qtycolsername == "fgross")
                    {
                        try
                        {
                            dgv_salinv.CommitEdit(DataGridViewDataErrorContexts.Commit);

                            grosspayrecflg = 0;
                        }
                        catch
                        {

                        }
                    }
                }
                catch
                {

                }
            }

            
            
        }

        

        private void dgv_salinv_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            
            
        }

        private void dgv_salinv_MouseMove(object sender, MouseEventArgs e)
        {
            
        }

        public void SaveFunction()
        {
            int billwiseflag = 0;
            String refstr = "";
            String DueDatestr = "";
            int refid = 0;
            int refaccid = 0; 
            int refcostid = 0;
            int newrefflg = 0;
            int onaccrefflg = 0;
            int dgvamtrefflg = 0;
            
            String refvvalue = "";
            String refformula = "";
            int rcounts = 0;

            //payment&receipt
            String tdspayrec_str = "";
            String debamtpayrec_str = "";


            

            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
            {

                String extra1 = "";
                try
                {
                    extra1 = dgv_salinv.Rows[0].Cells["fextra1"].Value.ToString();
                }
                catch
                {
                    extra1 = "";
                }

                String extra1ht = "";
                try
                {
                    extra1ht = dgv_salinv.Columns["fextra1"].HeaderText;
                }
                catch
                {
                    extra1ht = "";
                }

                String extra2 = "";
                try
                {
                    extra2 = dgv_salinv.Rows[0].Cells["fextra2"].Value.ToString();
                }
                catch
                {
                    extra2 = "";
                }

                String extra2ht = "";
                try
                {
                    extra2ht = dgv_salinv.Columns["fextra2"].HeaderText;
                }
                catch
                {
                    extra2ht = "";
                }

                if (cmb_payment_terms.SelectedItem == "Online Transfer")
                {
                    if (extra1 == "")
                    {
                        MessageBox.Show("Please enter " + extra1ht + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        try
                        {
                            DataGridViewCell cell1 = dgv_salinv.Rows[0].Cells["fextra1"];
                            dgv_salinv.CurrentCell = cell1;
                            dgv_salinv.BeginEdit(true);
                        }
                        catch
                        {

                        }
                        return;
                    }

                    if (extra2 == "")
                    {
                        MessageBox.Show("Please enter " + extra2ht + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        try
                        {
                            DataGridViewCell cell1 = dgv_salinv.Rows[0].Cells["fextra2"];
                            dgv_salinv.CurrentCell = cell1;
                            dgv_salinv.BeginEdit(true);
                        }
                        catch
                        {

                        }
                        return;
                    }
                }
                else if (cmb_payment_terms.SelectedItem == "Cheque")
                {
                    if (extra1 == "")
                    {
                        MessageBox.Show("Please enter " + extra1ht + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        try
                        {
                            DataGridViewCell cell1 = dgv_salinv.Rows[0].Cells["fextra1"];
                            dgv_salinv.CurrentCell = cell1;
                            dgv_salinv.BeginEdit(true);
                        }
                        catch
                        {

                        }
                        return;
                    }

                    if (extra2 == "")
                    {
                        MessageBox.Show("Please enter " + extra2ht + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        try
                        {
                            DataGridViewCell cell1 = dgv_salinv.Rows[0].Cells["fextra2"];
                            dgv_salinv.CurrentCell = cell1;
                            dgv_salinv.BeginEdit(true);
                        }
                        catch
                        {

                        }
                        return;
                    }
                }
                else if (cmb_payment_terms.SelectedItem != "Cash")
                {
                    MessageBox.Show("Please select " + lab_payment_terms.Text + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_payment_terms.Focus();

                    return;
                }

                if ((SaveorSuspendFlag == 0) && (suspendflag == 0))
                {

                    Double tds = 0;
                    try
                    {
                        tds = Convert.ToDouble(dgv_salinv.Rows[0].Cells["fdisper"].Value.ToString());
                    }
                    catch
                    {
                        tds = 0;
                    }


                    Double debit = 0;
                    try
                    {
                        debit = Convert.ToDouble(dgv_salinv.Rows[0].Cells["fdisvalueper"].Value.ToString());
                    }
                    catch
                    {
                        debit = 0;
                    }

                    String chk_string = "";
                    try
                    {
                        chk_string = dgv_salinv.Rows[0].Cells["faddition1"].Value.ToString();
                    }
                    catch
                    {
                        chk_string = "";
                    }

                    if (chk_string != "")
                    {
                        String tdspayrecstr = icomon.PrintRemoveTextboxSettings(chk_string, "tdsper=", ";");

                        tdspayrecstr = tdspayrecstr.Replace(@";", string.Empty);

                        tdspayrecstr = tdspayrecstr.Replace(@"tdsper=", string.Empty);


                        if (tdspayrecstr != tds.ToString())
                        {
                            MessageBox.Show("Adjustment Not Valid", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }


                        String debitperstr = icomon.PrintRemoveTextboxSettings(chk_string, "debitper=", ";");

                        debitperstr = debitperstr.Replace(@";", string.Empty);

                        debitperstr = debitperstr.Replace(@"debitper=", string.Empty);


                        if (debitperstr != debit.ToString())
                        {
                            MessageBox.Show("Adjustment Not Valid", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                    }

                }


            }


            //payment&receipt
            
            hid = 0;
            


            
            userid = 0;
            try
            {
                userid = int.Parse(frm_main.instance.usrid);
            }
            catch
            {
                userid = 0;
            }

            
            roleid = 0;
            try
            {
                roleid = int.Parse(frm_main.instance.rolid);
            }
            catch
            {
                roleid = 0;
            }

            
            

            String yearid = "";
            try
            {

                yearid = frm_main.instance.lbl_finid.Text;

            }
            catch
            {
                yearid = "";
            }

            
            try
            {
                finyid = int.Parse(yearid);
            }
            catch
            {
                
            }




            if ((voucherfdflg == 4) || (voucherfdflg == 5) || (voucherfdflg == 6) || (voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17) || (voucherfdflg == 18) || (voucherfdflg == 19) || (voucherfdflg == 22))
            {
                dt_duedate.Value = dt_invoice_date.Value;
            }
            

            

            

            date = "";
            try
            {
                date = dt_invoice_date.Value.ToString("yyyy-MM-dd");
            }
            catch
            {
                
                MessageBox.Show("Date Error");

                return;
            }


            

            try
            {
                DateTime invoiceDate = dt_invoice_date.Value.Date;
                DateTime currentDate = DateTime.Today;

               

                // =====================================================
                // CHECK INVOICE DATE WITH CURRENT DATE
                // =====================================================

                if (invoiceDate > currentDate)
                {
                    MessageBox.Show(
                        ""+lab_invoice_date.Text+" cannot be a future date.",
                        "Invalid Date",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    dt_invoice_date.Focus();
                    return;
                }

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Date Error\r\n\r\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }



            duedate = "";
            try
            {
                duedate = dt_duedate.Value.ToString("yyyy-MM-dd");
            }
            catch
            {
                
                MessageBox.Show("Duedate Error");

                return;
            }


            if ((voucherfdflg == 4) || (voucherfdflg == 22))
            {
                String findate = icomon.GetPreviousDateFromFinYear(finyid);

                if (findate == "")
                {
                    MessageBox.Show("Date Error");

                    return;
                }
                else
                {
                    String day = "";
                    String month = "";
                    String year = "";

                    year = date.Substring(0, 4);
                    month = date.Substring(5, 2);
                    day = date.Substring(8, 2);

                    String chk_date_v = "" + day + "/" + month + "/" + year + "";

                    if (chk_date_v != findate)
                    {
                        MessageBox.Show("Date Error");

                        return;
                    }
                    
                }
            }
            else
            {
                
                string msg = "";
                DateTime dt = DateTime.Parse(date);
                msg = icomon.finyear(dt, yearid);
                if (msg != "")
                {
                    MessageBox.Show("" + lab_invoice_date.Text + " cannot be greater or lesser from financial year date", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            

            
            String datechk = icomon.DateDueDate(date, duedate);
            if (datechk != "")
            {
                MessageBox.Show("" + lab_invoice_date.Text + " cannot be greater than " + labdue_date.Text + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            

            
            DataTable ldt = new DataTable();

            ldt = ilcen.FindLicenseDetails();
            String licenseid = "";

            try
            {
                licenseid = ldt.Rows[0]["flicenseid"].ToString();
            }
            catch
            {
                licenseid = "";
            }

            String licensepassword = "";

            try
            {
                licensepassword = ldt.Rows[0]["flicensepassword"].ToString();
            }
            catch
            {
                licensepassword = "";
            }

            String keyText = ilcen.EncDecKeys();

            if (licensepassword != "")
            {
                licensepassword = ilcen.Decryption(keyText, licensepassword);
            }


            String subscriptiondt = "";

            try
            {
                subscriptiondt = ldt.Rows[0]["fsubscriptiondt"].ToString();
            }
            catch
            {
                subscriptiondt = "";
            }

            if (subscriptiondt != "")
            {
                subscriptiondt = ilcen.Decryption(keyText, subscriptiondt);

                try
                {
                    subscriptiondt = Convert.ToDateTime(subscriptiondt).ToString("dd-MM-yyyy");

                    subscriptiondt = subscriptiondt.Substring(0, 10);

                    String day = subscriptiondt.Substring(0, 2);
                    String mon = subscriptiondt.Substring(3, 2);
                    String yr = subscriptiondt.Substring(6, 4);

                    subscriptiondt = "" + day + "/" + mon + "/" + yr + "";

                    
                }
                catch
                {
                    subscriptiondt = "";
                }


            }
            String servertype = getreg.GetRegistryName("ServerType");
            if (servertype != "Server")
            {
                if (licenseid == "")
                {
                    MessageBox.Show("License problem,please contact our technical support", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                if (licensepassword == "")
                {
                    MessageBox.Show("License problem,please contact our technical support", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                if (subscriptiondt == "")
                {
                    MessageBox.Show("License problem,please contact our technical support", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }
            }

            if (subscriptiondt != "")
            {
                DateTime currdt = DateTime.Now;

                String currentdt = currdt.Date.ToString("dd-MM-yyyy");

                currentdt = Regex.Replace(currentdt, @"-", @"/");

                
                currdt = icomon.ConvertManisheeDateFormat(currentdt);

                DateTime subdate = new DateTime();

                

                subdate = Convert.ToDateTime(subscriptiondt);

                String subdatedt = subdate.Date.ToString("dd-MM-yyyy");

                subdatedt = Regex.Replace(subdatedt, @"-", @"/");

                subdate = icomon.ConvertManisheeDateFormat(subdatedt);

                if (subdate < currdt)
                {
                    MessageBox.Show("your subscription expired, please contanct our technical support", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                
            }
            else
            {
                

                DateTime chkdate = new DateTime();

                chkdate = Convert.ToDateTime(date);

                String dmydate = chkdate.Date.ToString("dd-MM-yyyy");

                String day = dmydate.Substring(0, 2);
                

                if ((int.Parse(day) != 1))
                {
                    MessageBox.Show("Demo version allows first date of month only", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }
            }

            int ewinvsavflg = 0;
            //Einvoiceewayvalidation

            if ((ewayflg == 1) || (einvoiceflg == 1))
            {


                if ((transportTabBuilder.txt_ewaybillno.Text.Trim() == "") || (transportTabBuilder.txt_IRN_Number.Text.Trim() == ""))
                {

                    int evbconflg = transportTabBuilder.ShowOptionSelectionDialog(this);
                    if (evbconflg == -1)
                    {
                        return;
                    }
                    if (ewayflg != 1)
                    {
                        if ((evbconflg == 2) || (evbconflg == 3))
                        {
                            MessageBox.Show("Gst config e-waybill active is off,please turn on");
                            return;
                        }
                    }

                    if (einvoiceflg != 1)
                    {
                        if ((evbconflg == 1) || (evbconflg == 3))
                        {
                            MessageBox.Show("Gst config e-invoice active is off,please turn on");
                            return;
                        }
                    }

                    ewinvsavflg = evbconflg;
                }
                else
                {
                    DialogResult dialogresult = MessageBox.Show("Irn and ewaybill already generated for this document,update in database only", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        ewinvsavflg = 0;
                    }
                    else
                    {
                        return;
                    }

                }
            }
            
            //Einvoiceewayvalidation



            exchanggerate = 0;
            try
            {
                exchanggerate = double.Parse(txt_conv.Text);
            }
            catch
            {
                exchanggerate = 0;
            }

            if ((voucherfdflg == 4) || (voucherfdflg == 5) || (voucherfdflg == 6))
            {
                exchanggerate = 1;

                decimalzerovalue = "00";
            }


            taxable = 0;

            savdata = 0;

            byte[] fimag1 = icomon.ImageToStream(pic_logo);
            byte[] fimag2 = icomon.ImageToStream(pic_logo);
            byte[] fimag3 = icomon.ImageToStream(pic_logo);
            byte[] fimag4 = icomon.ImageToStream(pic_logo);
            byte[] fimag5 = icomon.ImageToStream(pic_logo);

            

            
            
            accpostarr.Clear();
            list.Clear();
            grosslist.Clear();
            SaveBodylist.Clear();
            preloadchk.Clear();
            mandatorychk.Clear();
            footerlist.Clear();
            ExtraListInfo.Clear();



            JArray itemListJson = new JArray();


            accpostcolname = "";
            accpostvalue = "";

            
            String accpostupdate = "";
            


            insertper = "";

            insertvalue = "";

            
            String upfootperval = "";
            

            String title = "";

            String headaccset = icomon.GetTransactionISettings(vouchertype);

            String customcolname = "";
            String customcolvalue = "";

            
            String upcuscolnwval = ""; //update custom colname with value
            

            try
            {
                title = icomon.Settingvalue(headaccset, "fTitle=");

                int count = 0;

                if (title != "")
                {
                    //header custom
                    for (int i = 0; i <= 29; i++)
                    {
                        String fcustview = "";
                        String fcolumn = "";
                        String dtype = "";
                        dtype = icomon.Settingvalue(headaccset, "fcustom" + (i + 1) + "dtype=");

                        fcustview = icomon.Settingvalue(headaccset, "fcustom" + (i + 1) + "View=");
                        fcolumn = icomon.Settingvalue(headaccset, "fcustom" + (i + 1) + "Text=");

                        String comma = ",";
                        if (i == 29)
                        {
                            comma = "";
                        }

                        if (fcolumn != "")
                        {
                            if (dtype == "Text")
                            {
                                String val = "";

                                if (count <= 14)
                                {
                                    try
                                    {
                                        val = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).Text.ToString();
                                    }
                                    catch
                                    {
                                        val = "";
                                    }

                                }
                                else
                                {
                                    try
                                    {
                                        val = ((TextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]).Text.ToString();
                                    }
                                    catch
                                    {
                                        val = "";
                                    }

                                }



                                if ((fcustview == "Mandatory") || (fcustview == "ReadOnly and Mandatory"))
                                {

                                    if (val == "")
                                    {
                                        MessageBox.Show("Enter " + fcolumn + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        if (count <= 14)
                                        {
                                            tabControl_header.SelectedTab = tab_custom;


                                            TextBox txt = (TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""];

                                            txt.Focus();

                                            
                                        }
                                        else
                                        {
                                            tabControl_header.SelectedTab = tab_custom1;

                                            TextBox txt = (TextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""];

                                            txt.Focus();
                                        }

                                        return;


                                    }
                                }

                                
                                String reults = icomon.WithApostropheAndComma(val);

                                val = "'" + reults + "'";

                                customcolname = customcolname + "fcustom" + (i + 1) + comma;

                                customcolvalue = customcolvalue + val + comma;

                                
                                upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;

                            }

                            else if (dtype == "Decimal")
                            {

                                String val = "";

                                if (count <= 14)
                                {
                                    try
                                    {
                                        val = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).Text.ToString();
                                    }
                                    catch
                                    {
                                        val = "";
                                    }
                                }
                                else
                                {
                                    try
                                    {
                                        val = ((TextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]).Text.ToString();
                                    }
                                    catch
                                    {
                                        val = "";
                                    }
                                }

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
                                    if (vall == 0)
                                    {
                                        MessageBox.Show("Enter " + fcolumn + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        if (count <= 14)
                                        {
                                            tabControl_header.SelectedTab = tab_custom;

                                            TextBox txt = (TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""];

                                            txt.Focus();
                                        }
                                        else
                                        {
                                            tabControl_header.SelectedTab = tab_custom1;

                                            TextBox txt = (TextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""];

                                            txt.Focus();
                                        }

                                        return;

                                    }




                                }

                                try
                                {
                                    val = vall.ToString();
                                }
                                catch
                                {
                                    val = "0";
                                }
                               

                                
                                val = "'" + val + "'";
                                

                                customcolname = customcolname + "fcustom" + (i + 1) + comma;

                                customcolvalue = customcolvalue + val + comma;

                                

                                upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;

                            }

                            else if (dtype == "Number")
                            {
                                int vall = 0;

                                String val = "";

                                if (count <= 14)
                                {
                                    try
                                    {
                                        val = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).Text.ToString();
                                    }
                                    catch
                                    {
                                        val = "";
                                    }
                                }
                                else
                                {
                                    try
                                    {
                                        val = ((TextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]).Text.ToString();
                                    }
                                    catch
                                    {
                                        val = "";
                                    }
                                }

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
                                    if (vall == 0)
                                    {
                                        MessageBox.Show("Enter " + fcolumn + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        if (count <= 14)
                                        {
                                            tabControl_header.SelectedTab = tab_custom;

                                            TextBox txt = (TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""];

                                            txt.Focus();
                                        }
                                        else
                                        {
                                            tabControl_header.SelectedTab = tab_custom1;

                                            TextBox txt = (TextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""];

                                            txt.Focus();
                                        }

                                        return;

                                    }




                                }

                                
                                try
                                {
                                    val = vall.ToString();
                                }
                                catch
                                {
                                    val = "0";
                                }

                                val = "'" + val + "'";
                                

                                customcolname = customcolname + "fcustom" + (i + 1) + comma;

                                customcolvalue = customcolvalue + val + comma;

                                

                                upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;
                            }

                            else if (dtype == "Multiline Text")
                            {


                                String val = "";

                                if (count <= 14)
                                {
                                    try
                                    {
                                        val = ((RichTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).Text.ToString();
                                    }
                                    catch
                                    {
                                        val = "";
                                    }
                                }
                                else
                                {
                                    try
                                    {
                                        val = ((RichTextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]).Text.ToString();
                                    }
                                    catch
                                    {
                                        val = "";
                                    }
                                }

                                if ((fcustview == "Mandatory") || (fcustview == "ReadOnly and Mandatory"))
                                {
                                    if (val == "")
                                    {
                                        MessageBox.Show("Enter " + fcolumn + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        if (count <= 14)
                                        {
                                            tabControl_header.SelectedTab = tab_custom;

                                            RichTextBox txt = (RichTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""];

                                            txt.Focus();
                                        }
                                        else
                                        {
                                            tabControl_header.SelectedTab = tab_custom1;

                                            RichTextBox txt = (RichTextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""];

                                            txt.Focus();
                                        }

                                        return;



                                    }




                                }

                                String reults = icomon.WithApostropheAndComma(val);

                                val = "'" + reults + "'";

                                customcolname = customcolname + "fcustom" + (i + 1) + comma;

                                customcolvalue = customcolvalue + val + comma;


                                

                                upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;

                            }

                            else if (dtype == "Combobox")
                            {
                                String val = "";

                                if (count <= 14)
                                {
                                    try
                                    {
                                        val = ((ComboBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).SelectedValue.ToString();

                                    }

                                    catch
                                    {
                                        val = "0";
                                    }
                                }
                                else
                                {
                                    try
                                    {
                                        val = ((ComboBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]).SelectedValue.ToString();

                                    }

                                    catch
                                    {
                                        val = "0";
                                    }
                                }

                                if ((fcustview == "Mandatory") || (fcustview == "ReadOnly and Mandatory"))
                                {
                                    if (val == "0")
                                    {
                                        MessageBox.Show("Select " + fcolumn + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        if (count <= 14)
                                        {
                                            tabControl_header.SelectedTab = tab_custom;

                                            ComboBox txt = (ComboBox)tab_custom.Controls["fcustom" + (i + 1) + ""];

                                            txt.Focus();
                                        }
                                        else
                                        {
                                            tabControl_header.SelectedTab = tab_custom1;

                                            ComboBox txt = (ComboBox)tab_custom1.Controls["fcustom" + (i + 1) + ""];

                                            txt.Focus();
                                        }

                                        return;

                                    }



                                }
                                
                                val = "'" + val + "'";
                                
                                customcolname = customcolname + "fcustom" + (i + 1) + comma;

                                customcolvalue = customcolvalue + val + comma;

                                

                                upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;
                            }

                            else if (dtype == "Date")
                            {
                                String val = "";

                                DateTime vall = new DateTime();

                                if (count <= 14)
                                {
                                    try
                                    {
                                        vall = ((DateTimePicker)tab_custom.Controls["fcustom" + (i + 1) + ""]).Value;
                                    }
                                    catch
                                    {
                                        vall = DateTime.Now;
                                    }

                                }
                                else
                                {
                                    try
                                    {
                                        vall = ((DateTimePicker)tab_custom1.Controls["fcustom" + (i + 1) + ""]).Value;
                                    }
                                    catch
                                    {
                                        vall = DateTime.Now;
                                    }


                                }

                                string day = "";
                                string mon = "";
                                string yr = "";

                                day = vall.Day.ToString();
                                mon = vall.Month.ToString();
                                yr = vall.Year.ToString();

                                val = "" + yr + "-" + mon + "-" + day + "";

                                val = "'" + val + "'";

                                customcolname = customcolname + "fcustom" + (i + 1) + comma;

                                customcolvalue = customcolvalue + val + comma;

                                

                                upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;

                            }

                            else if (dtype == "Masked Date")
                            {
                                String val = "";

                                if (count <= 14)
                                {
                                    try
                                    {
                                        val = ((MaskedTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]).Text;

                                        
                                    }
                                    catch
                                    {
                                        val = "";
                                    }

                                }
                                else
                                {
                                    try
                                    {
                                        val = ((MaskedTextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]).Text;
                                    }
                                    catch
                                    {
                                        val = "";
                                    }
                                }

                                string day = "";
                                string mon = "";
                                string yr = "";

                                try
                                {
                                    day = val.Substring(0, 2);
                                }
                                catch
                                {
                                    day = "";
                                }

                                if ((fcustview == "Mandatory") || (fcustview == "ReadOnly and Mandatory"))
                                {
                                    if (String.IsNullOrWhiteSpace(day))
                                    {
                                        MessageBox.Show("Enter " + fcolumn + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        if (count <= 14)
                                        {
                                            tabControl_header.SelectedTab = tab_custom;

                                            MaskedTextBox txt = ((MaskedTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);

                                            txt.Focus();
                                        }
                                        else
                                        {
                                            tabControl_header.SelectedTab = tab_custom1;

                                            MaskedTextBox txt = ((MaskedTextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]);

                                            txt.Focus();
                                        }

                                        return;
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

                                val = "'" + val + "'";

                                customcolname = customcolname + "fcustom" + (i + 1) + comma;

                                customcolvalue = customcolvalue + val + comma;

                                

                                upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;

                            }

                            if (fcustview != "Hidden")
                            {
                                count = count + 1;
                            }
                        }

                        else if ((dtype == "Text") || (dtype == "Multiline Text"))
                        {
                            String val = "''";

                            customcolname = customcolname + "fcustom" + (i + 1) + comma;

                            customcolvalue = customcolvalue + val + comma;

                            

                            upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;
                        }

                        else if ((dtype == "Number") || (dtype == "Decimal") || (dtype == "Combobox"))
                        {
                            String val = "0";

                            val = "'" + val + "'";

                            customcolname = customcolname + "fcustom" + (i + 1) + comma;

                            customcolvalue = customcolvalue + val + comma;

                            

                            upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;
                        }

                        else if ((dtype == "Date") || (dtype == "Masked Date"))
                        {
                            String val = "''";

                            customcolname = customcolname + "fcustom" + (i + 1) + comma;

                            customcolvalue = customcolvalue + val + comma;

                            

                            upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;

                        }

                    }
                }
                else 
                {
                    for (int i = 0; i <= 29; i++)
                    {
                        String fcustview = "";
                        String fcolumn = "";
                        String dtype = "";
                        dtype = icomon.Settingvalue(headaccset, "fcustom" + (i + 1) + "dtype=");

                        fcustview = icomon.Settingvalue(headaccset, "fcustom" + (i + 1) + "View=");
                        fcolumn = icomon.Settingvalue(headaccset, "fcustom" + (i + 1) + "Text=");

                        String comma = ",";
                        if (i == 29)
                        {
                            comma = "";
                        }

                        String val = @"''";

                        customcolname = customcolname + "fcustom" + (i + 1) + comma;

                        customcolvalue = customcolvalue + val + comma;

                        upcuscolnwval = upcuscolnwval + "fcustom" + (i + 1) + "=" + val + comma;
                    }
                }
            }

            catch
            {

            }

            
           
            try
            {
                for (int i = 0; i <= 4; i++)
                {
                    String colname = "";
                    String filedview = "";


                    colname = icomon.Settingvalue(headaccset, "fimage" + (i + 1) + "Text=");
                    filedview = icomon.Settingvalue(headaccset, "fimage" + (i + 1) + "View=");

                    if (colname != "")
                    {


                        if ((filedview == "ReadOnly and Mandatory") || (filedview == "Mandatory"))
                        {

                            String mcheck = ((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]).Tag.ToString();

                            if (mcheck == "0")
                            {
                                MessageBox.Show("" + colname + " Attachment Mandatory", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                tabControl_header.SelectedTab = tab_attachments;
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
            catch
            {

            }

            String saveaccst = icomon.GetString(transaction_salesinvoicesettings, vouchertype, "fdgvsettings");
            String savecount = icomon.GetString(transaction_salesinvoicesettings, vouchertype, "fdgvcount");
            int savcnt = 0;
            try
            {
                savcnt = int.Parse(savecount);
            }
            catch
            {
                savcnt = 0;
            }

            int valo = 0;
            int ovrcnt = 0;




            String fstackformula = icomon.Settingvalue(headaccset, "fstockvalue=");

            

            //body
            

            for (int i = 0; i <= savcnt; i++)
            {
                String comma = "";
                String fdbname = "";
                String fview = "";
                String faccpost = "";
                String addtonet = "";
                String formulatype = "";
                String formula = "";
                String preload = "";
                String valname = "";
                String fieldtypes="";
                fdbname = icomon.Settingvalue(saveaccst, "DBname" + (i + 1) + "=");
                fview = icomon.Settingvalue(saveaccst, "view" + (i + 1) + "=");
                faccpost = icomon.Settingvalue(saveaccst, "postaccount" + (i + 1) + "=");
                addtonet = icomon.Settingvalue(saveaccst, "addtonet" + (i + 1) + "=");
                formulatype = icomon.Settingvalue(saveaccst, "formulatype" + (i + 1) + "=");
                formula = icomon.Settingvalue(saveaccst, "formula" + (i + 1) + "=");
                preload = icomon.Settingvalue(saveaccst, "preload" + (i + 1) + "=");
                fieldtypes=icomon.Settingvalue(saveaccst, "fieldtypes" + (i + 1) + "=");
                
                
                ExtraListInfo.Add(new DGVExtraInfo { dbname = fdbname, fieldtypes = fieldtypes });
                

                if (preload != "")
                {
                    
                    preloadchk.Add(new DGVpreloadchk { DGVdbname = fdbname, DGVpreload = preload });
                }
                if (fview == "Mandatory")
                {
                   
                    mandatorychk.Add(new DGVmandatorychk { DGVdbname = fdbname, DGVview = fview });
                }
                

                

                int accpost = 0;
                try
                {
                    accpost = int.Parse(faccpost);
                }
                catch
                {
                    accpost = 0;
                }

                

                comma = ",";

                if (fdbname == "fqty")
                {
                    
                }

                else if (fdbname == "frate")
                {

                    
                }

                else if (fdbname == "fgross")
                {

                    
                    if (addtonet == "Yes")
                    {
                        

                        grosslist.Add(new DGVgrosslist { DGVdbname = fdbname });
                    }
                }

                else if (fdbname == "fdisper")
                {
                    
                    valname = "fdisval";
                }



                else if (fdbname == "fdisvalueper")
                {
                    
                    valname = "fdisvalueval";
                }



                else if (fdbname == "fpackingper")
                {
                    
                    valname = "fpackingval";
                }



                else if (fdbname == "ffreightper")
                {
                    
                    valname = "ffrieightval";
                }




                else if (fdbname == "ftaxableper")
                {
                    

                }



                else if (fdbname == "fcgstper")
                {
                    
                    valname = "fcgstval";
                }



                else if (fdbname == "fsgstper")
                {
                    
                    valname = "fsgstval";
                }



                else if (fdbname == "figstper")
                {
                    
                    valname = "figstval";
                }



                else if (fdbname == "fcessper")
                {
                    
                    valname = "fcessval";
                }



                else
                {
                    String beforetaxper = icomon.SettingValueForFieldType("fbeforetaxper", fdbname);//dgvname"fbeforetaxper"

                    if (beforetaxper != "")
                    {
                        
                        valname = "fbeforetaxval" + beforetaxper;
                    }



                    String taxper = icomon.SettingValueForFieldType("ftaxper", fdbname);

                    if (taxper != "")
                    {
                        
                        valname = "ftaxval" + taxper;
                    }

                    String aftertaxper = icomon.SettingValueForFieldType("faftertaxper", fdbname);

                    if (aftertaxper != "")
                    {
                       
                        valname = "faftertaxval" + aftertaxper;
                    }



                }



                if (fdbname == "fdisval")
                {
                    

                    accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                    valo++;
                    ovrcnt++;
                   
                    list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });
                }

                else if (fdbname == "fdisvalueval")
                {
                    

                    accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                    valo++;
                    ovrcnt++;
                    
                    list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });
                }

                else if (fdbname == "fpackingval")
                {
                    

                    accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                    valo++;
                    ovrcnt++;
                   
                    list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });

                }
                else if (fdbname == "ffrieightval")
                {
                    

                    accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                    valo++;
                    ovrcnt++;
                   
                    list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });

                }
                else
                {
                    String beforetaxval = icomon.SettingValueForFieldType("fbeforetaxval", fdbname);

                    if (beforetaxval != "")
                    {
                        

                        accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                        valo++;
                        ovrcnt++;
                      
                        list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });
                    }


                    if (fdbname == "ftaxableval")
                    {
                        

                        accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                        valo++;
                        ovrcnt++;
                       
                        list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });
                    }

                    else if (fdbname == "fcgstval")
                    {
                        

                        accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                        valo++;
                        ovrcnt++;
                        
                        list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });
                    }

                    else if (fdbname == "fsgstval")
                    {
                        

                        accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                        valo++;
                        ovrcnt++;
                        
                        list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });
                    }
                    else if (fdbname == "figstval")
                    {
                        

                        accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                        valo++;
                        ovrcnt++;
                       
                        list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });
                    }
                    else if (fdbname == "fcessval")
                    {
                        

                        accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                        valo++;
                        ovrcnt++;
                        
                        list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });
                    }


                    String taxval = icomon.SettingValueForFieldType("ftaxval", fdbname);

                    if (taxval != "")
                    {
                        

                        accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                        valo++;
                        ovrcnt++;
                        
                        list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });
                    }

                    String aftertaxval = icomon.SettingValueForFieldType("faftertaxval", fdbname);

                    if (aftertaxval != "")
                    {
                        

                        accpostupdate = accpostupdate + "fval" + valo + "accts=" + accpost.ToString() + comma;

                        valo++;
                        ovrcnt++;
                        
                        list.Add(new DGVList { DGVaccpost = accpost, DGVdbname = fdbname, DGVaddtonet = addtonet });
                    }

                    
                }

            }

            String accpostinfo = "";
            String accpostvinfo = "";
            String upaccpostinfo = "";
            for (int i = 0; i < 55; i++) //AccPost
            {
                String comma = ",";
                if (i == 54)
                {
                    comma = "";
                }
                String chkaccpost = icomon.Settingvalue(accpostupdate, "fval" + i + "accts=");
                if (chkaccpost == "")
                {
                    accpostinfo = accpostinfo + "fval" + i + "accts" + comma; //insert
                    accpostvinfo = accpostvinfo + "0" + comma; //insert
                    upaccpostinfo = upaccpostinfo + "fval" + i + "accts=0" + comma; //update
                }
                else
                {
                    accpostinfo = accpostinfo + "fval" + i + "accts" + comma; //insert
                    accpostvinfo = accpostvinfo + chkaccpost + comma; //insert
                    upaccpostinfo = upaccpostinfo + "fval" + i + "accts=" + chkaccpost + comma;  //update
                }
            }

            accpostcolname = accpostinfo;
            accpostvalue = accpostvinfo;
            accpostupdate = upaccpostinfo;

            


           
            int allow_negative_stock = 0;

            allow_negative_stock = icomon.Getinventorysetting("fdisablestockcheck");

            int maintain_warehousewise_stock = 0;

            maintain_warehousewise_stock = icomon.Getinventorysetting("fenablewarehousestock");

            
            
            String vno = "";

            String SSMsg = "";
            if (SaveorSuspendFlag == 0)
            {
                SSMsg = "Save";
            }
            else
            {
                SSMsg = "Suspend";
            }
            if (loadingflag == 0)//insert
            {
                String txtboxvno = txt_Invoice_No.Text;

                int costcenteru = 0;


                if (costcenterflag == 0 || costcenterflag == 2)
                {
                    if (costcenterwiseflg > 0)
                    {


                        costcenteru = 0;
                        try
                        {
                            costcenteru = int.Parse(cmb_costcenter.SelectedValue.ToString());
                        }
                        catch
                        {
                            costcenteru = 0;
                        }
                        vno = icomon.LoadVnoCostCenterWise(1, costcenteru, vouchertype, finyid, txtboxvno);

                    }

                    else
                    {


                        vno = icomon.NextGetVno(1, vouchertype, finyid, txtboxvno);

                    }
                }
                else
                {


                    vno = icomon.NextGetVno(1, vouchertype, finyid, txtboxvno);

                }

                if (vno == "")
                {

                    MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;


                }
            }
            if (loadingflag == 1)
            {
                try
                {
                    vno = txt_Invoice_No.Text;
                }
                catch
                {
                    vno = "";
                }

                if (vno == "")
                {
                    MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
            }
            else if (loadingflag == 2)
            {
                try
                {
                    vno = txt_Invoice_No.Text;
                }
                catch
                {
                    vno = "";
                }

                if (vno == "")
                {
                    MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            
            

           
            String cusname = "";
            String Accname = "";
            

            int rowflag = 0;
            List<int> findrow = new List<int>();

            
            int scompystate = icomon.LoadCompanyState();

            
            Double ftolerance = 0;
            int fedit = 0;
            int fedit1 = 0;
            int fdocumenteenable = 0;
            int flinkflg = 0;
            String flnk = "";

            int linkexc = 0;

            
            
            if (voucherfdflg == 13)
            {
                
                
                fedit = icomon.LoadLinkEnable("1", "fenable");
                fdocumenteenable = icomon.LoadLinkEnable("1", "fdocumenteenable");

                flinkflg = 1;

                flnk = "";

                
            }

            if (voucherfdflg == 11)
            {
                fedit = icomon.LoadLinkEnable("2", "fenable");
                fdocumenteenable = icomon.LoadLinkEnable("2", "fdocumenteenable");

                flinkflg = 1;

                flnk = "1";

                
            }

            if (voucherfdflg == 12)
            {

                
                fedit = icomon.LoadLinkEnable("3", "fenable");
                fdocumenteenable = icomon.LoadLinkEnable("3", "fdocumenteenable");

                flinkflg = 1;

                flnk = "2";

               
            }

            if (voucherfdflg == 9)
            {
                
                fedit = icomon.LoadLinkEnable("4", "fenable");
                fdocumenteenable = icomon.LoadLinkEnable("4", "fdocumenteenable");

                flinkflg = 1;

                flnk = "3";

                if (loadingflag == 1)
                {
                    if (flinkflg == 1)
                    {
                        if (fedit == 1)
                        {
                            if (fdocumenteenable == 1)
                            {
                                DataTable dtlink = icomon.CheckDocumentLinkEdit(vouchertype, finyid, vno, flnk);

                                if (dtlink.Rows.Count > 0)
                                {
                                    MessageBox.Show("Not allowed to change", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                    return;
                                }
                            }
                        }

                        flinkflg = 2;
                    }
                }

                
            }
            if (voucherfdflg == 10)
            {
                
                fedit = icomon.LoadLinkEnable("6", "fenable");
                fdocumenteenable = icomon.LoadLinkEnable("6", "fdocumenteenable");

                flinkflg = 1;

                flnk = "3";

                
            }

            if (voucherfdflg == 9)
            {
                
                fedit = icomon.LoadLinkEnable("5", "fenable");
                fdocumenteenable = icomon.LoadLinkEnable("5", "fdocumenteenable");

                flinkflg = 1;

                flnk = "4";

                
                
            }

            




            if (loadingflag == 1)
            {
                if (flinkflg == 1)
                {
                    if (fedit == 1)
                    {
                        if (fdocumenteenable == 1)
                        {
                            DataTable dtlink = icomon.CheckDocumentLinkEdit(vouchertype, finyid, vno, flnk);

                            if (dtlink.Rows.Count > 0)
                            {
                                MessageBox.Show("Not allowed to change", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                return;
                            }
                        }
                    }
                }
            }
            
            



            //SNOT

            DataTable SNOTdt = new DataTable();
            int snotflg = 0;
            String snotgetval = "";

            if ((SaveorSuspendFlag == 0) && (suspendflag == 0))
            {

                if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18) && (voucherfdflg != 19) && (voucherfdflg != 22))
                {
                    if (chkb_update_stock.Checked == true)
                    {
                        snotflg = icomon.Getinventorysetting("fenableserialno");

                        if (snotflg > 0)
                        {
                            try
                            {
                                SNOTdt = icomon.GetSNOT(vno, vouchertype, finyid);
                            }
                            catch
                            {

                            }
                        }
                    }

                }
                
            }
            else
            {
                try
                {
                    SNOTdt = icomon.GetSNOT(vno, vouchertype, finyid);
                }
                catch
                {

                }

                
            }

            DataTable billval = new DataTable();
            
            billval = icomon.BillWiseValidation(vno, vouchertype, finyid);
            


            for (int sn = 0; sn < SNOTdt.Rows.Count; sn++)
            {
                DataRow row = SNOTdt.Rows[sn];
                int snotval = 0;
                try
                {
                    snotval = int.Parse(SNOTdt.Rows[sn]["fserialnoid"].ToString());
                }
                catch
                {
                    snotval = 0;
                }

                if (snotgetval == "")
                {
                    snotgetval = snotgetval + snotval;
                }
                else
                {
                    snotgetval = snotgetval + "," + snotval;
                }


            }

            if (snotgetval == "")
            {
                snotgetval = "0";
            }

            //SNOT


            int warehouseid = 0;

            int dgvcrflg = 0;
            int dgvdrflg = 0;
            int dgvcount = 0;
            Double crdrbalance = 0;

            String gbid = icomon.GetVoucherBid(vno, vouchertype, finyid);

            if (gbid == "")
            {
                gbid = "0";
            }



            //Link Validation
            int lenb = 0;
            int lenb1 = 0;
            int customeronly = 0;
            int costcenteronly = 0;
            int warehouseonly = 0;
            int productonly = 0;



            String customeroly = "";
            String costcenteroly = "";
            String warehouseoly = "";
            String productoly = "";

            String Linkvalname = "";
            if ((voucherfdflg == 11) || (voucherfdflg == 2) || (voucherfdflg == 1) || (voucherfdflg == 10))
            {
                String flnk1 = "";
                String flnk2 = "";

                if ((voucherfdflg == 11))
                {


                    fedit1 = icomon.LoadLinkEnable("1", "fenable");

                    if (fedit1 != 0)
                    {
                        ftolerance = icomon.LoadToleranceLink("1", "ftolerance");

                        customeronly = icomon.LoadLinkEnable("1", "fcustomeronly");
                        costcenteronly = icomon.LoadLinkEnable("1", "fcostcenteronly");
                        warehouseonly = icomon.LoadLinkEnable("1", "fwarehouseonly");
                        productonly = icomon.LoadLinkEnable("1", "fproductonly");

                        linkexc = icomon.LoadLinkEnable("1", "flinkex");

                        Linkvalname = icomon.LoadLinkVal("1", "flinkval");
                    }
                }
                if (voucherfdflg == 2)
                {
                   

                    
                    lenb = icomon.LoadLinkEnable("2", "fenable");
                    



                    if (lenb == 0)
                    {
                        flnk1 = "";
                    }
                    else
                    {
                        flnk1 = "1";
                    }

                    if (flnk1 == "1")
                    {

                        fedit1 = lenb;

                        ftolerance = icomon.LoadToleranceLink("2", "ftolerance");

                        linkexc = icomon.LoadLinkEnable("2", "flinkex");

                        Linkvalname = icomon.LoadLinkVal("2", "flinkval");

                        customeronly = icomon.LoadLinkEnable("2", "fcustomeronly");
                        costcenteronly = icomon.LoadLinkEnable("2", "fcostcenteronly");
                        warehouseonly = icomon.LoadLinkEnable("2", "fwarehouseonly");
                        productonly = icomon.LoadLinkEnable("2", "fproductonly");
                    }


                   

                    lenb1 = icomon.LoadLinkEnable("3", "fenable");
                    if (lenb1 == 0)
                    {
                        flnk2 = "";
                    }
                    else
                    {
                        flnk2 = "2";
                    }

                    if (flnk2 == "2")
                    {

                        fedit1 = lenb1;

                        ftolerance = icomon.LoadToleranceLink("3", "ftolerance");

                        linkexc = icomon.LoadLinkEnable("3", "flinkex");

                        Linkvalname = icomon.LoadLinkVal("3", "flinkval");

                        customeronly = icomon.LoadLinkEnable("3", "fcustomeronly");

                        costcenteronly = icomon.LoadLinkEnable("3", "fcostcenteronly");


                        warehouseonly = icomon.LoadLinkEnable("3", "fwarehouseonly");

                        productonly = icomon.LoadLinkEnable("3", "fproductonly");
                    }




                 }

                if (voucherfdflg == 1)
                {
                    
                    String lid = "";
                    String lid1 = "";

                    lid = "4";
                    lid1 = "6";

                    lenb = icomon.LoadLinkEnable(lid, "fenable");
                    if (lenb == 0)
                    {
                        flnk1 = "";
                    }
                    else
                    {
                        flnk1 = "3";
                    }

                    fedit1 = lenb;
                    if (flnk1 == "3")
                    {
                        ftolerance = icomon.LoadToleranceLink(lid, "ftolerance");

                        linkexc = icomon.LoadLinkEnable(lid, "flinkex");

                        Linkvalname = icomon.LoadLinkVal(lid, "flinkval");

                        customeronly = icomon.LoadLinkEnable(lid, "fcustomeronly");
                        costcenteronly = icomon.LoadLinkEnable(lid, "fcostcenteronly");
                        warehouseonly = icomon.LoadLinkEnable(lid, "fwarehouseonly");
                        productonly = icomon.LoadLinkEnable(lid, "fproductonly");
                    }

                    lenb1 = icomon.LoadLinkEnable(lid1, "fenable");

                    if (lenb1 != 0)
                    {
                        lid = lid1;
                        flnk1 = "4";

                        linkexc = icomon.LoadLinkEnable(lid1, "flinkex");

                        Linkvalname = icomon.LoadLinkVal(lid1, "flinkval");

                        fedit1 = lenb1;

                        ftolerance = icomon.LoadToleranceLink(lid1, "ftolerance");

                        customeronly = icomon.LoadLinkEnable(lid, "fcustomeronly");
                        costcenteronly = icomon.LoadLinkEnable(lid, "fcostcenteronly");
                        warehouseonly = icomon.LoadLinkEnable(lid, "fwarehouseonly");
                        productonly = icomon.LoadLinkEnable(lid, "fproductonly");
                    }


                    
                }
                if (voucherfdflg == 10)
                {
                    
                    flnk1 = "3";

                    fedit1 = icomon.LoadLinkEnable("5", "fenable");


                    if (fedit1 != 0)
                    {

                        ftolerance = icomon.LoadToleranceLink("5", "ftolerance");

                        customeronly = icomon.LoadLinkEnable("5", "fcustomeronly");

                        costcenteronly = icomon.LoadLinkEnable("5", "fcostcenteronly");

                        warehouseonly = icomon.LoadLinkEnable("5", "fwarehouseonly");

                        productonly = icomon.LoadLinkEnable("5", "fproductonly");

                        linkexc = icomon.LoadLinkEnable("5", "flinkex");

                        Linkvalname = icomon.LoadLinkVal("5", "flinkval");
                    }
                }

            }



            for (int j = 0; j < dgv_salinv.Rows.Count; j++)
            {
                int produtid = 0;
                int valflag = 0;
                Double recpaygross = 0;
                int custid = 0;
                if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18) && (voucherfdflg != 19) && (voucherfdflg != 22))
                {
                    try
                    {
                        produtid = Convert.ToInt32(dgv_salinv.Rows[j].Cells["fprodid"].Value.ToString());
                    }
                    catch
                    {
                        produtid = 0;
                    }

                    if (produtid > 0)
                    {
                        valflag = 1;
                    }

                   
                }
                else if ((voucherfdflg == 18) || (voucherfdflg == 19) || (voucherfdflg == 22))
                {
                    custid = 0;
                    try
                    {
                        custid = Convert.ToInt32(dgv_salinv.Rows[j].Cells["fdebitacc"].Value.ToString());
                    }
                    catch
                    {
                        custid = 0;
                    }
                    if (custid > 0)
                    {
                        valflag = 1;
                    }
                }
                else
                {
                    try
                    {
                        recpaygross = Convert.ToDouble(dgv_salinv.Rows[j].Cells["fgross"].Value.ToString());
                    }
                    catch
                    {
                        recpaygross = 0;
                    }

                    if (recpaygross > 0)
                    {
                        valflag = 1;
                    }
                }




                if (valflag > 0)
                {
                    
                    if (custmerflag == 0)
                    {
                        custid = 0;
                        try
                        {
                            custid = int.Parse(cmb_customer.SelectedValue.ToString());
                        }
                        catch
                        {
                            custid = 0;
                        }

                 
                        dgv_salinv.Rows[j].Cells["fdebitacc"].Value = custid;

                        custid = 0;
                        try
                        {
                            custid = Convert.ToInt32(dgv_salinv.Rows[j].Cells["fdebitacc"].Value.ToString());
                        }
                        catch
                        {
                            custid = 0;
                        }

                       
                        cusname = lab_customer.Text;
                        
                    }
                    else
                    {
                        custid = 0;
                        try
                        {
                            custid = Convert.ToInt32(dgv_salinv.Rows[j].Cells["fdebitacc"].Value.ToString());
                        }
                        catch
                        {
                            custid = 0;
                        }


                        if (custid <= 0)
                        {
                            if ((voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6))
                            {
                                try
                                {
                                    String colnames = dgv_salinv.Columns["fdebitacc"].HeaderText;

                                    MessageBox.Show("Please Select " + colnames + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                    int colmind = dgv_salinv.Columns["fdebitacc"].Index;

                                    this.dgv_salinv.CurrentCell = this.dgv_salinv[colmind, j];

                                    dgv_salinv.BeginEdit(true);


                                }
                                catch
                                {

                                }

                                return;
                            }
                        }

                        
                        cusname = dgv_salinv.Columns["fdebitacc"].HeaderText;
                        
                    }


                    int credaccid = 0;

                    if (accountflag == 0)
                    {
                        credaccid = 0;
                        try
                        {
                            credaccid = int.Parse(cmb_sales_ac.SelectedValue.ToString());
                        }
                        catch
                        {
                            credaccid = 0;
                        }
                       
                       
                        dgv_salinv.Rows[j].Cells["fcreditacc"].Value = credaccid;

                        credaccid = 0;
                        try
                        {
                            credaccid = Convert.ToInt32(dgv_salinv.Rows[j].Cells["fcreditacc"].Value.ToString());
                        }
                        catch
                        {
                            credaccid = 0;
                        }

                        
                        Accname = lab_sales_ac.Text;
                        
                    }

                    else
                    {
                        credaccid = 0;
                        try
                        {
                            credaccid = Convert.ToInt32(dgv_salinv.Rows[j].Cells["fcreditacc"].Value.ToString());
                        }
                        catch
                        {
                            credaccid = 0;
                        }

                        if (credaccid <= 0)
                        {
                            if ((voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6) && (voucherfdflg != 18) && (voucherfdflg != 19) && (voucherfdflg != 22))
                            {
                                try
                                {
                                    String colnames = dgv_salinv.Columns["fcreditacc"].HeaderText;

                                    MessageBox.Show("Please Select " + colnames + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                    int colmind = dgv_salinv.Columns["fcreditacc"].Index;

                                    this.dgv_salinv.CurrentCell = this.dgv_salinv[colmind, j];

                                    dgv_salinv.BeginEdit(true);

                                    
                                }
                                catch
                                {

                                }

                                return;
                            }

                            if (voucherfdflg == 22)
                            {
                                dgv_salinv.Rows[j].Cells["fcreditacc"].Value = 2;
                            }
                        }

                       
                        Accname = dgv_salinv.Columns["fcreditacc"].HeaderText;
                        
                    }

                    
                    if (j == 0)
                    {
                        
                        if ((custmerflag != 1) || (accountflag != 1))
                        {
                            if ((custid != 0) && (credaccid != 0)) 
                            {
                                if (custid == credaccid)
                                {
                                    MessageBox.Show("Please change " + Accname + " or " + cusname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                    return;
                                }
                            }
                        }
                    }
                    

                    

                    int costid = 0;
                    if (costcenterflag == 0)
                    {
                        costid = 0;
                        try
                        {
                            costid = int.Parse(cmb_costcenter.SelectedValue.ToString());
                        }
                        catch
                        {
                            costid = 0;
                        }

                        dgv_salinv.Rows[j].Cells["fcostcenter"].Value = costid;

                       
                    }
                        
                    else if (costcenterflag == 2)
                    {
                        costid = 0;
                        try
                        {
                            costid = int.Parse(cmb_costcenter.SelectedValue.ToString());
                        }
                        catch
                        {
                            costid = 0;
                        }

                        dgv_salinv.Rows[j].Cells["fcostcenter"].Value = costid;
                    }
                        
                    else
                    {
                        costid = 0;
                        try
                        {
                            costid = Convert.ToInt32(dgv_salinv.Rows[j].Cells["fcostcenter"].Value.ToString());
                        }
                        catch
                        {
                            costid = 0;
                        }
                    }

                    warehouseid = 0;
                    if (warehouseflag == 0)
                    {
                        warehouseid = 0;
                        try
                        {
                            warehouseid = int.Parse(cmb_warehouse.SelectedValue.ToString());
                        }
                        catch
                        {
                            warehouseid = 0;
                        }
                        
                        try
                        {
                            dgv_salinv.Rows[j].Cells["fwarehouse"].Value = warehouseid;
                        }
                        catch { }
                        
                    }

                        
                    else if (warehouseflag == 2)
                    {
                        warehouseid = 0;
                        try
                        {
                            warehouseid = int.Parse(cmb_warehouse.SelectedValue.ToString());
                        }
                        catch
                        {
                            warehouseid = 0;
                        }

                        try
                        {
                            dgv_salinv.Rows[j].Cells["fwarehouse"].Value = warehouseid;
                        }
                        catch { }
                    }
                        
                    else
                    {
                        warehouseid = 0;
                        try
                        {
                            warehouseid = Convert.ToInt32(dgv_salinv.Rows[j].Cells["fwarehouse"].Value.ToString());
                        }
                        catch
                        {
                            warehouseid = 0;
                        }
                    }



                    int pricebookid = 0;
                    try
                    {
                        pricebookid = int.Parse(cmb_pricebook.SelectedValue.ToString());
                    }
                    catch
                    {
                        pricebookid = 0;
                    }

                    int preloadflgs = 0;

                    foreach (var item in preloadchk)
                    {
                        String fdbname = "";
                        String preload = "";
                        
                        
                        fdbname = item.DGVdbname.ToString();
                        preload = item.DGVpreload.ToString();

                        

                        if (preload != "")//preload validation
                        {

                            try
                            {
                               

                                String getdollar = "";
                                try
                                {
                                    getdollar = preload.Substring(0, 1);
                                }
                                catch
                                {
                                    getdollar = "";
                                }

                                if (getdollar == "$")
                                {
                                    icomon.SettingvalueforRatesWithDollar(preload, produtid, date, custid, costid, pricebookid, j, fdbname, dgv_salinv, "", decimalzerovalue);
                                    
                                }
                                
                            }
                            catch
                            {

                            }

                            if ((fdbname == "fgross") || (fdbname == "fqty") || (fdbname == "frate"))
                            {

                                preloadflgs = 1;

                                string names = "";
                                if (fdbname == "fgross")
                                {
                                    names = fdbname;
                                }
                                else
                                {
                                    names = fdbname;
                                }
                                
                                String val = "";
                                try
                                {
                                    val = dgv_salinv.Rows[j].Cells["fqty"].Value.ToString();
                                }
                                catch
                                {
                                    val = "";
                                }

                                try
                                {
                                    val = (Math.Abs(Double.Parse(val))).ToString();
                                }
                                catch
                                {
                                    val = "";
                                }
                                String decval = icomon.LoadDecimalDGV(val, dcm);
                                dgv_salinv.Rows[j].Cells["fqty"].Value = decval;


                                try
                                {
                                    icomon.RateQtyGrossDgvColumn(dgv_salinv, j, names, decimalzerovalue);
                                }
                                catch
                                {

                                }

                                

                            }
                        }

                    }


                    
                    if (preloadflgs == 0)
                    {
                        try
                        {
                            icomon.RateQtyGrossDgvColumn(dgv_salinv, j, "fgross", decimalzerovalue);
                        }
                        catch
                        {

                        }
                    }
                    

                    
                    state = 0;
                    try
                    {
                        state = int.Parse(cmb_Place_fo_supply.SelectedValue.ToString());
                    }
                    catch
                    {
                        state = 0;
                    }

                    int taxid = 0;
                    try
                    {
                        taxid = Convert.ToInt32(dgv_salinv.Rows[j].Cells["ftax"].Value.ToString());
                    }
                    catch
                    {
                        taxid = 0;
                    }

                    if ((state > 0) && (taxid > 0))
                    {
                        if (state == scompystate)
                        {
                            sflag = 0;
                        }
                        else
                        {
                            sflag = 1;
                        }

                        if (sflag == 0)
                        {
                            icomon.LoadSGSTCGSTIGST(sflag, taxid, dgv_salinv, j);

                        }
                        else
                        {
                            icomon.LoadSGSTCGSTIGST(sflag, taxid, dgv_salinv, j);
                        }
                    }
                    else
                    {
                        dgv_salinv.Rows[j].Cells["fcgstper"].Value = "";

                        dgv_salinv.Rows[j].Cells["fcgstval"].Value = "";

                        dgv_salinv.Rows[j].Cells["fsgstper"].Value = "";

                        dgv_salinv.Rows[j].Cells["fsgstval"].Value = "";

                        dgv_salinv.Rows[j].Cells["figstper"].Value = "";

                        dgv_salinv.Rows[j].Cells["figstval"].Value = "";
                    }

                    if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18) && (voucherfdflg != 19) && (voucherfdflg != 22))
                    {

                        qty = 0;
                        try
                        {
                            qty = Convert.ToDouble(dgv_salinv.Rows[j].Cells["fqty"].Value.ToString());
                        }
                        catch
                        {
                            qty = 0;
                        }

                        if (qty == 0)
                        {

                            try
                            {
                                String colnames = dgv_salinv.Columns["fqty"].HeaderText;

                                MessageBox.Show("Please Enter " + colnames + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                int colmind = dgv_salinv.Columns["fqty"].Index;

                                this.dgv_salinv.CurrentCell = this.dgv_salinv[colmind, j];

                                dgv_salinv.BeginEdit(true);


                            }
                            catch
                            {

                            }

                            return;
                        }
                    }

                    if ((voucherfdflg == 18) || (voucherfdflg == 19) || (voucherfdflg == 22))
                    {

                        Double dbtamt = 0;
                        try
                        {
                            dbtamt = Convert.ToDouble(dgv_salinv.Rows[j].Cells["fdebitamount"].Value.ToString());
                        }
                        catch
                        {
                            dbtamt = 0;
                        }

                        Double cdtamt = 0;
                        try
                        {
                            cdtamt = Convert.ToDouble(dgv_salinv.Rows[j].Cells["fcreditamount"].Value.ToString());
                        }
                        catch
                        {
                            cdtamt = 0;
                        }

                        if ((dbtamt == 0) && (cdtamt == 0))
                        {
                            try
                            {
                                String colnames = dgv_salinv.Columns["fdebitamount"].HeaderText;

                                MessageBox.Show("Please Enter " + colnames + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                int colmind = dgv_salinv.Columns["fdebitamount"].Index;

                                this.dgv_salinv.CurrentCell = this.dgv_salinv[colmind, j];

                                dgv_salinv.BeginEdit(true);


                            }
                            catch
                            {

                            }

                            return;
                        }

                        crdrbalance = crdrbalance + (cdtamt - dbtamt);

                        if (dgvcount == 1)
                        {
                            dgvcrflg = custid;

                            dgvcount = dgvcount + 1;
                        }

                        if (dgvcount == 0)
                        {
                            dgvdrflg = custid;

                            dgvcount = dgvcount + 1;
                        }
                        
                    }
                    


                    foreach (var item in mandatorychk)
                    {
                        String fdbname = "";
                        String fview = "";
                        

                        fdbname = item.DGVdbname.ToString();
                        fview = item.DGVview.ToString();

                        if (fview == "Mandatory")
                        {

                            String chk = "";

                            try
                            {
                                chk = dgv_salinv.Rows[j].Cells["" + fdbname + ""].Value.ToString();
                            }
                            catch
                            {
                                chk = "";
                            }

                            if (chk == "")
                            {
                                String htname = dgv_salinv.Columns["" + fdbname + ""].HeaderText.ToString();

                                MessageBox.Show("Please Give the Values in " + htname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                try
                                {
                                    int dispalyindex = dgv_salinv.Columns["" + fdbname + ""].Index;

                                    this.dgv_salinv.CurrentCell = this.dgv_salinv[dispalyindex, j];

                                    dgv_salinv.BeginEdit(true);

                                    
                                }
                                catch
                                {

                                }
                                return;
                               
                            }
                        }
                    }

                    double istockqty = 0;
                    istockqty = qty;
                    double istockqty2 = 0;
                    rowflag = 0;
                    if ((produtid != 0) && (qty != 0))
                    {
                        if (j == 0)
                        {
                            
                            rcounts = j;
                        }
                        else
                        {
                            
                            rcounts = j;
                        }

                        if (findrow.Contains(j))
                        {
                            rowflag = 1;
                        }

                        if ((suspendflag == 0) && (continrflg != 1))
                        {
                            if (chkb_update_stock.Checked == true)
                            {
                                //enable Warehouse checking concept
                                if (maintain_warehousewise_stock == 1)
                                {
                                    if (warehouseid == 0)
                                    {
                                        if ((warehouseflag == 0) || (warehouseflag == 2))
                                        {
                                            MessageBox.Show("Please select " + lbl_warehouse.Text + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                            return;
                                        }
                                        else
                                        {
                                            String warehdgvname = dgv_salinv.Columns["fwarehouse"].HeaderText;

                                            MessageBox.Show("Please select " + warehdgvname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    if (warehouseid != 0)
                                    {
                                        if ((warehouseflag == 0) || (warehouseflag == 2))
                                        {
                                            MessageBox.Show("Please unselect " + lbl_warehouse.Text + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                            return;
                                        }
                                        else
                                        {
                                            String warehdgvname = dgv_salinv.Columns["fwarehouse"].HeaderText;

                                            MessageBox.Show("Please unselect " + warehdgvname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                            return;
                                        }
                                    }
                                }
                                //enable Warehouse checking concept

                                if (inventorysign == "-")
                                {
                                    if (allow_negative_stock == 1)
                                    {

                                        int flig = 0;
                                        if (rowflag == 0)
                                        {
                                            for (int k = j + 1; k < dgv_salinv.Rows.Count; k++)
                                            {
                                                int produtid2 = 0;
                                                try
                                                {
                                                    produtid2 = Convert.ToInt32(dgv_salinv.Rows[k].Cells["fprodid"].Value.ToString());
                                                }
                                                catch
                                                {
                                                    produtid2 = 0;
                                                }

                                                Double qty2 = 0;
                                                try
                                                {
                                                    qty2 = Convert.ToDouble(dgv_salinv.Rows[k].Cells["fqty"].Value.ToString());
                                                }
                                                catch
                                                {
                                                    qty2 = 0;
                                                }

                                                if (produtid2 > 0)
                                                {

                                                    if (produtid == produtid2)
                                                    {
                                                        findrow.Add(k);

                                                        istockqty = istockqty + qty2;

                                                        flig = 1;
                                                    }
                                                   

                                                }
                                            }

                                            if (flig == 0)
                                            {


                                                int chkqty = 0;
                                                if (user_allow_negative_stock == 1)
                                                {
                                                    chkqty = icomon.StockCheck(produtid, date, warehouseid.ToString(), vno, finyid, vouchertype, istockqty, loadingflag, user_allow_negative_stock);
                                                    if (chkqty == 1)
                                                    {
                                                        

                                                        try
                                                        {
                                                            int dispalyindex = dgv_salinv.Columns["fqty"].Index;

                                                            this.dgv_salinv.CurrentCell = this.dgv_salinv[dispalyindex, j];

                                                            dgv_salinv.BeginEdit(true);
                                                        }
                                                        catch
                                                        {

                                                        }

                                                        return;
                                                    }

                                                    
                                                }
                                                else
                                                {
                                                    chkqty = icomon.StockCheck(produtid, date, warehouseid.ToString(), vno, finyid, vouchertype, istockqty, loadingflag, user_allow_negative_stock);
                                                    if (chkqty == 1)
                                                    {

                                                        try
                                                        {
                                                            int dispalyindex = dgv_salinv.Columns["fqty"].Index;

                                                            this.dgv_salinv.CurrentCell = this.dgv_salinv[dispalyindex, j];

                                                            dgv_salinv.BeginEdit(true);
                                                        }
                                                        catch
                                                        {

                                                        }
                                                       
                                                        return;
                                                       
                                                    }
                                                    
                                                }
                                            }
                                            else if (flig == 1)
                                            {

                                                int chkqty = 0;
                                                if (user_allow_negative_stock == 1)
                                                {
                                                    chkqty = icomon.StockCheck(produtid, date, warehouseid.ToString(), vno, finyid, vouchertype, istockqty, loadingflag, user_allow_negative_stock);
                                                    if (chkqty == 1)
                                                    {
                                                        
                                                        try
                                                        {
                                                            int dispalyindex = dgv_salinv.Columns["fqty"].Index;

                                                            this.dgv_salinv.CurrentCell = this.dgv_salinv[dispalyindex, j];

                                                            dgv_salinv.BeginEdit(true);
                                                        }
                                                        catch
                                                        {

                                                        }

                                                        return;
                                                    }
                                                    
                                                }
                                                else
                                                {
                                                    chkqty = icomon.StockCheck(produtid, date, warehouseid.ToString(), vno, finyid, vouchertype, istockqty, loadingflag, user_allow_negative_stock);
                                                    if (chkqty == 1)
                                                    {

                                                        
                                                        try
                                                        {
                                                            int dispalyindex = dgv_salinv.Columns["fqty"].Index;

                                                            this.dgv_salinv.CurrentCell = this.dgv_salinv[dispalyindex, j];

                                                            dgv_salinv.BeginEdit(true);
                                                        }
                                                        catch
                                                        {

                                                        }
                                                            return;
                                                        
                                                    }
                                                    
                                                }
                                            }
                                        }

                                    }//allow_negative_stock

                                }//inventorysign

                            }//chkb_update_stock.Checked

                        }//suspendflag


                    }
                    
                }

                else
                {
                    if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18) && (voucherfdflg != 19) && (voucherfdflg != 22))
                    {


                        qty = 0;
                        try
                        {
                            qty = Convert.ToDouble(dgv_salinv.Rows[j].Cells["fqty"].Value.ToString());
                        }
                        catch
                        {
                            qty = 0;
                        }

                        if (j == 0)
                        {
                            if ((qty == 0) && (produtid == 0))
                            {
                                String htname = dgv_salinv.Columns["fprodid"].HeaderText;

                                MessageBox.Show("Please Select " + htname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                try
                                {
                                    int colmindex = dgv_salinv.Columns["fprodid"].Index;

                                    this.dgv_salinv.CurrentCell = this.dgv_salinv[colmindex, j];

                                    dgv_salinv.BeginEdit(true);
                                }
                                catch
                                {

                                }
                                return;
                            }
                        }


                        if (qty != 0)
                        {
                            if (produtid == 0)
                            {
                                String htname = dgv_salinv.Columns["fprodid"].HeaderText;

                                MessageBox.Show("Please Select " + htname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                try
                                {
                                    int colmindex = dgv_salinv.Columns["fprodid"].Index;

                                    this.dgv_salinv.CurrentCell = this.dgv_salinv[colmindex, j];

                                    dgv_salinv.BeginEdit(true);
                                }
                                catch
                                {

                                }
                                return;
                            }
                        }
                    }
                    else if (voucherfdflg == 18 || voucherfdflg == 19 || voucherfdflg == 22)
                    {
                        Double dbtamt = 0;
                        try
                        {
                            dbtamt = Convert.ToDouble(dgv_salinv.Rows[j].Cells["fdebitamount"].Value.ToString());
                        }
                        catch
                        {
                            dbtamt = 0;
                        }

                        Double cdtamt = 0;
                        try
                        {
                            cdtamt = Convert.ToDouble(dgv_salinv.Rows[j].Cells["fcreditamount"].Value.ToString());
                        }
                        catch
                        {
                            cdtamt = 0;
                        }

                        if (j == 0)
                        {
                            if ((dbtamt == 0) && (cdtamt == 0))
                            {
                                MessageBox.Show("Please Enter " + dgv_salinv.Columns["fdebitamount"].HeaderText + " Or " + dgv_salinv.Columns["fcreditamount"].HeaderText + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                try
                                {
                                    int colmindex = dgv_salinv.Columns["fdebitamount"].Index;

                                    this.dgv_salinv.CurrentCell = this.dgv_salinv[colmindex, j];

                                    dgv_salinv.BeginEdit(true);
                                }
                                catch
                                {

                                }
                                return;

                            }
                        }
                    }
                    else
                    {
                        if (j == 0)
                        {
                            recpaygross = 0;
                            try
                            {
                                recpaygross = Convert.ToDouble(dgv_salinv.Rows[j].Cells["fgross"].Value.ToString());
                            }
                            catch
                            {
                                recpaygross = 0;
                            }

                            if ((recpaygross == 0))
                            {
                                String htname = dgv_salinv.Columns["fgross"].HeaderText;

                                MessageBox.Show("Please Select " + htname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                try
                                {
                                    int colmindex = dgv_salinv.Columns["fgross"].Index;

                                    this.dgv_salinv.CurrentCell = this.dgv_salinv[colmindex, j];

                                    dgv_salinv.BeginEdit(true);
                                }
                                catch
                                {

                                }
                                return;
                            }
                        }
                    }
                }



                //Link Validation
                if ((voucherfdflg == 11) || (voucherfdflg == 2) || (voucherfdflg == 1) || (voucherfdflg == 10))
                {
                    String vlink = "";
                    String flnk1 = "";
                    String flnk2 = "";
                    int fromindex = 0;
                    int toindex = 0;
                    int slnkflg = 0;

                    int fromindex1 = 0;
                    int toindex1 = 0;

                    int linkexc1 = 0;

                    //int customeronly = 0;
                    //int costcenteronly = 0;
                    //int warehouseonly = 0;
                   // int productonly = 0;
                    
                    

                    //String customeroly = "";
                    //String costcenteroly = "";
                    //String warehouseoly = "";
                    //String productoly = "";

                    

                    //String Linkvalname = "";
                    

                    if ((voucherfdflg == 11))
                    {
                        vlink = "flink";
                        fromindex = 3501;
                        toindex = 3301;


                        //ftolerance = icomon.LoadToleranceLink("1", "ftolerance");
                        //fedit1 = icomon.LoadLinkEnable("1", "fenable");


                        //customeronly = icomon.LoadLinkEnable("1", "fcustomeronly");

                        if (fedit1 != 0)
                        {
                            if (customeronly == 1)
                            {
                                try
                                {
                                    customeronly = int.Parse(cmb_customer.SelectedValue.ToString());
                                }
                                catch
                                {
                                    customeronly = 0;
                                }

                                customeroly = " and Max(cte.fdebitacc)=" + customeronly + "";

                            }
                            //costcenteronly = icomon.LoadLinkEnable("1", "fcostcenteronly");
                            if (costcenteronly == 1)
                            {
                                try
                                {
                                    costcenteronly = int.Parse(cmb_costcenter.SelectedValue.ToString());
                                }
                                catch
                                {
                                    costcenteronly = 0;
                                }

                                costcenteroly = " and Max(cte.fcostcenter)=" + costcenteronly + "";
                            }

                            //warehouseonly = icomon.LoadLinkEnable("1", "fwarehouseonly");
                            if (warehouseonly == 1)
                            {
                                try
                                {
                                    warehouseonly = int.Parse(cmb_warehouse.SelectedValue.ToString());
                                }
                                catch
                                {
                                    warehouseonly = 0;
                                }

                                warehouseoly = " and Max(cte.fwarehouse)=" + warehouseonly + "";
                            }

                            //productonly = icomon.LoadLinkEnable("1", "fproductonly");
                            if (productonly == 1)
                            {
                                try
                                {
                                    productonly = int.Parse(dgv_salinv.Rows[j].Cells["fprodid"].Value.ToString());
                                }
                                catch
                                {
                                    productonly = 0;
                                }

                                productoly = " and Max(cte.Product)=" + productonly + "";
                            }



                            //linkexc = icomon.LoadLinkEnable("1", "flinkex");

                            //Linkvalname = icomon.LoadLinkVal("1", "flinkval");

                            int chktol = 0;

                            if ((produtid > 0) && (qty != 0))
                            {
                                try
                                {
                                    link1 = Convert.ToInt32(dgv_salinv.Rows[j].Cells["flink"].Value.ToString());

                                }
                                catch
                                {
                                    link1 = 0;
                                }

                                chktol = searchorder.GetToleranceFunc("", fromindex, toindex, "", customeroly, costcenteroly, link1.ToString(), productoly, warehouseoly, Linkvalname, fedit1, linkexc, linkexc1, ftolerance, qty, gbid);

                                if (chktol == 0)
                                {
                                    return;
                                }
                            }
                        }
                    }

                    if (voucherfdflg == 2)
                    {
                        fromindex = 3301;
                        toindex = 3000;


                        //if ((produtid > 0) && (qty != 0))
                        //{
                            //lenb = icomon.LoadLinkEnable("2", "fenable");
                        //}

                        

                        if (lenb == 0)
                        {
                            flnk1 = "";
                        }
                        else
                        {
                            flnk1 = "1";
                        }

                        int chktol = 0;
                        int chktol1 = 0;

                        if (flnk1 == "1")
                        {

                            //fedit1 = lenb;

                            //ftolerance = icomon.LoadToleranceLink("2", "ftolerance");

                            //linkexc = icomon.LoadLinkEnable("2", "flinkex");

                            //Linkvalname = icomon.LoadLinkVal("2", "flinkval");

                            //customeronly = icomon.LoadLinkEnable("2", "fcustomeronly");

                            if (customeronly == 1)
                            {
                                try
                                {
                                    customeronly = int.Parse(cmb_customer.SelectedValue.ToString());
                                }
                                catch
                                {
                                    customeronly = 0;
                                }

                                customeroly = " and Max(cte.fdebitacc)=" + customeronly + "";

                            }
                            //costcenteronly = icomon.LoadLinkEnable("2", "fcostcenteronly");
                            if (costcenteronly == 1)
                            {
                                try
                                {
                                    costcenteronly = int.Parse(cmb_costcenter.SelectedValue.ToString());
                                }
                                catch
                                {
                                    costcenteronly = 0;
                                }

                                costcenteroly = " and Max(cte.fcostcenter)=" + costcenteronly + "";
                            }

                            //warehouseonly = icomon.LoadLinkEnable("2", "fwarehouseonly");
                            if (warehouseonly == 1)
                            {
                                try
                                {
                                    warehouseonly = int.Parse(cmb_warehouse.SelectedValue.ToString());
                                }
                                catch
                                {
                                    warehouseonly = 0;
                                }

                                warehouseoly = " and Max(cte.fwarehouse)=" + warehouseonly + "";
                            }

                            //productonly = icomon.LoadLinkEnable("2", "fproductonly");
                            if (productonly == 1)
                            {
                                try
                                {
                                    productonly = int.Parse(dgv_salinv.Rows[j].Cells["fprodid"].Value.ToString());
                                }
                                catch
                                {
                                    productonly = 0;
                                }

                                productoly = " and Max(cte.Product)=" + productonly + "";
                            }
                            
                            if ((produtid > 0) && (qty != 0))
                            {
                                try
                                {
                                    link1 = Convert.ToInt32(dgv_salinv.Rows[j].Cells["flink" + flnk1 + ""].Value.ToString());

                                }
                                catch
                                {
                                    link1 = 0;
                                }

                                chktol = searchorder.GetToleranceFunc(flnk1, fromindex, toindex, "", customeroly, costcenteroly, link1.ToString(), productoly, warehouseoly, Linkvalname, fedit1, linkexc, linkexc1, ftolerance, qty, gbid);
                            }
                        }

                        fromindex1 = 3401;
                        toindex1 = 3000;

                        //int lenb1 = icomon.LoadLinkEnable("3", "fenable");
                        if (lenb1 == 0)
                        {
                            flnk2 = "";
                        }
                        else
                        {
                            flnk2 = "2";
                        }

                        if (flnk2 == "2")
                        {

                            //fedit1 = lenb1;

                            //ftolerance = icomon.LoadToleranceLink("3", "ftolerance");

                            //linkexc = icomon.LoadLinkEnable("3", "flinkex");

                            //Linkvalname = icomon.LoadLinkVal("3", "flinkval");

                            //customeronly = icomon.LoadLinkEnable("3", "fcustomeronly");

                            if (customeronly == 1)
                            {
                                try
                                {
                                    customeronly = int.Parse(cmb_customer.SelectedValue.ToString());
                                }
                                catch
                                {
                                    customeronly = 0;
                                }

                                customeroly = " and Max(cte.fdebitacc)=" + customeronly + "";

                            }
                            //costcenteronly = icomon.LoadLinkEnable("3", "fcostcenteronly");
                            if (costcenteronly == 1)
                            {
                                try
                                {
                                    costcenteronly = int.Parse(cmb_costcenter.SelectedValue.ToString());
                                }
                                catch
                                {
                                    costcenteronly = 0;
                                }

                                costcenteroly = " and Max(cte.fcostcenter)=" + costcenteronly + "";
                            }

                            //warehouseonly = icomon.LoadLinkEnable("3", "fwarehouseonly");
                            if (warehouseonly == 1)
                            {
                                try
                                {
                                    warehouseonly = int.Parse(cmb_warehouse.SelectedValue.ToString());
                                }
                                catch
                                {
                                    warehouseonly = 0;
                                }

                                warehouseoly = " and Max(cte.fwarehouse)=" + warehouseonly + "";
                            }

                            //productonly = icomon.LoadLinkEnable("3", "fproductonly");
                            if (productonly == 1)
                            {
                                try
                                {
                                    productonly = int.Parse(dgv_salinv.Rows[j].Cells["fprodid"].Value.ToString());
                                }
                                catch
                                {
                                    productonly = 0;
                                }

                                productoly = " and Max(cte.Product)=" + productonly + "";
                            }

                            if ((produtid > 0) && (qty != 0))
                            {
                                try
                                {
                                    link1 = Convert.ToInt32(dgv_salinv.Rows[j].Cells["flink" + flnk2 + ""].Value.ToString());

                                }
                                catch
                                {
                                    link1 = 0;
                                }

                                chktol1 = searchorder.GetToleranceFunc(flnk2, fromindex1, toindex1, "", customeroly, costcenteroly, link1.ToString(), productoly, warehouseoly, Linkvalname, fedit1, linkexc, linkexc1, ftolerance, qty, gbid);


                                if (chktol == 0 || chktol1 == 0)
                                {
                                    return;
                                }
                            }
                        }
                        
                    }
                    if (voucherfdflg == 1)
                    {
                        fromindex = 501;
                        toindex = 1;
                        String lid = "";
                        String lid1 = "";

                        lid = "4";
                        lid1 = "6";

                        //lenb = icomon.LoadLinkEnable(lid, "fenable");
                        if (lenb == 0)
                        {
                            flnk1 = "";
                        }
                        else
                        {
                            flnk1 = "3";
                        }

                        //fedit1 = lenb;

                        //ftolerance = icomon.LoadToleranceLink(lid, "ftolerance");

                        //linkexc = icomon.LoadLinkEnable(lid, "flinkex");

                        //Linkvalname = icomon.LoadLinkVal(lid, "flinkval");

                        //int lenb1 = icomon.LoadLinkEnable(lid1, "fenable");
                        
                        if (lenb1 != 0)
                        {
                            lid = lid1;
                            fromindex = 601;
                            toindex = 1;
                            flnk1 = "4";

                            //linkexc = icomon.LoadLinkEnable(lid1, "flinkex");

                            //Linkvalname = icomon.LoadLinkVal(lid1, "flinkval");

                            //fedit1 = lenb1;

                            //ftolerance = icomon.LoadToleranceLink(lid1, "ftolerance");
                        }


                        //customeronly = icomon.LoadLinkEnable(lid, "fcustomeronly");

                        if (flnk1 != "")
                        {

                            if (customeronly == 1)
                            {
                                try
                                {
                                    customeronly = int.Parse(cmb_customer.SelectedValue.ToString());
                                }
                                catch
                                {
                                    customeronly = 0;
                                }

                                customeroly = " and Max(cte.fdebitacc)=" + customeronly + "";

                            }
                            // costcenteronly = icomon.LoadLinkEnable(lid, "fcostcenteronly");
                            if (costcenteronly == 1)
                            {
                                try
                                {
                                    costcenteronly = int.Parse(cmb_costcenter.SelectedValue.ToString());
                                }
                                catch
                                {
                                    costcenteronly = 0;
                                }

                                costcenteroly = " and Max(cte.fcostcenter)=" + costcenteronly + "";
                            }

                            //warehouseonly = icomon.LoadLinkEnable(lid, "fwarehouseonly");
                            if (warehouseonly == 1)
                            {
                                try
                                {
                                    warehouseonly = int.Parse(cmb_warehouse.SelectedValue.ToString());
                                }
                                catch
                                {
                                    warehouseonly = 0;
                                }

                                warehouseoly = " and Max(cte.fwarehouse)=" + warehouseonly + "";
                            }

                            //productonly = icomon.LoadLinkEnable(lid, "fproductonly");
                            if (productonly == 1)
                            {
                                try
                                {
                                    productonly = int.Parse(dgv_salinv.Rows[j].Cells["fprodid"].Value.ToString());
                                }
                                catch
                                {
                                    productonly = 0;
                                }

                                productoly = " and Max(cte.Product)=" + productonly + "";
                            }

                            int chktol = 0;

                            if ((produtid > 0) && (qty != 0))
                            {
                                try
                                {
                                    link1 = Convert.ToInt32(dgv_salinv.Rows[j].Cells["flink" + flnk1 + ""].Value.ToString());

                                }
                                catch
                                {
                                    link1 = 0;
                                }

                                chktol = searchorder.GetToleranceFunc(flnk1, fromindex, toindex, "", customeroly, costcenteroly, link1.ToString(), productoly, warehouseoly, Linkvalname, fedit1, linkexc, linkexc1, ftolerance, qty, gbid);

                                if (chktol == 0)
                                {
                                    return;
                                }
                            }
                        }
                       
                    }

                    if (voucherfdflg == 10)
                    {
                        fromindex = 501;
                        toindex = 601;

                        
                        flnk1 = "3";


                        //ftolerance = icomon.LoadToleranceLink("5", "ftolerance");
                        //fedit1 = icomon.LoadLinkEnable("5", "fenable");


                        //customeronly = icomon.LoadLinkEnable("5", "fcustomeronly");
                        if (fedit1 != 0)
                        {


                            if (customeronly == 1)
                            {
                                try
                                {
                                    customeronly = int.Parse(cmb_customer.SelectedValue.ToString());
                                }
                                catch
                                {
                                    customeronly = 0;
                                }

                                customeroly = " and Max(cte.fdebitacc)=" + customeronly + "";

                            }
                            //costcenteronly = icomon.LoadLinkEnable("5", "fcostcenteronly");
                            if (costcenteronly == 1)
                            {
                                try
                                {
                                    costcenteronly = int.Parse(cmb_costcenter.SelectedValue.ToString());
                                }
                                catch
                                {
                                    costcenteronly = 0;
                                }

                                costcenteroly = " and Max(cte.fcostcenter)=" + costcenteronly + "";
                            }

                            //warehouseonly = icomon.LoadLinkEnable("5", "fwarehouseonly");
                            if (warehouseonly == 1)
                            {
                                try
                                {
                                    warehouseonly = int.Parse(cmb_warehouse.SelectedValue.ToString());
                                }
                                catch
                                {
                                    warehouseonly = 0;
                                }

                                warehouseoly = " and Max(cte.fwarehouse)=" + warehouseonly + "";
                            }

                            //productonly = icomon.LoadLinkEnable("5", "fproductonly");
                            if (productonly == 1)
                            {
                                try
                                {
                                    productonly = int.Parse(dgv_salinv.Rows[j].Cells["fprodid"].Value.ToString());
                                }
                                catch
                                {
                                    productonly = 0;
                                }

                                productoly = " and Max(cte.Product)=" + productonly + "";
                            }

                            //linkexc = icomon.LoadLinkEnable("5", "flinkex");

                            // Linkvalname = icomon.LoadLinkVal("5", "flinkval");

                            int chktol = 0;
                            if ((produtid > 0) && (qty != 0))
                            {
                                try
                                {
                                    link1 = Convert.ToInt32(dgv_salinv.Rows[j].Cells["flink" + flnk1 + ""].Value.ToString());

                                }
                                catch
                                {
                                    link1 = 0;
                                }

                                chktol = searchorder.GetToleranceFunc(flnk1, fromindex, toindex, "", customeroly, costcenteroly, link1.ToString(), productoly, warehouseoly, Linkvalname, fedit1, linkexc, linkexc1, ftolerance, qty, gbid);

                                if (chktol == 0)
                                {
                                    return;
                                }
                            }
                        }

                    }

                    

                    
                }

                
                //Link Validation


                //SNOT
               
                    if (snotflg > 0)
                    {
                        try
                        {

                            if (produtid > 0)
                            {

                                String track = "";
                                try
                                {
                                    track = dgv_salinv.Rows[j].Cells["faddition2"].Value.ToString();
                                }
                                catch
                                {
                                    track = "";
                                }

                                if (track == "")
                                {
                                    MessageBox.Show("Please Enter Serial Number", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                    return;
                                }

                                

                                String fserialno = icomon.PrintRemoveTextboxSettings(track, "fserialno=", ";");

                                fserialno = fserialno.Replace(@";", string.Empty);

                                fserialno = fserialno.Replace(@"fserialno=", string.Empty);

                                if (inventorysign == "+")
                                {

                                    if (fserialno == "")
                                    {
                                        return;
                                    }
                                    else
                                    {
                                        fserialno = fserialno.Remove(fserialno.Length - 1);

                                        fserialno = fserialno.Replace(@",", "','");

                                        fserialno = "'" + fserialno + "'";
                                    }

                                    int GetSNOTFind = serialTrack.GetSNOTFind(snotgetval, fserialno);

                                    if (GetSNOTFind != 0)
                                    {
                                        int snoqty = serialTrack.GetSNOTFindQTY(GetSNOTFind.ToString());

                                        if (qty < Math.Abs(snoqty))
                                        {

                                            MessageBox.Show("Serial Number "+dgv_salinv.Columns["fqty"].HeaderText+" Does Not Match", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                            return;
                                        }

                                        SNOTdt.AsEnumerable().Where(r => r.Field<int>("fserialnoid") == GetSNOTFind).ToList().ForEach(row => row.Delete());

                                        SNOTdt.AcceptChanges();

                                    }
                                }


                            }


                        }
                        catch
                        {

                        }
                    }
                     
                //SNOT


                    if ((voucherfdflg == 18) || (voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17) || (voucherfdflg == 22))
                    {
                        String chkfin = "";
                        try
                        {
                            chkfin = dgv_salinv.Rows[j].Cells["faddition1"].Value.ToString();
                        }
                        catch
                        {
                            chkfin = "";
                        }
                        if ((SaveorSuspendFlag == 0) && (suspendflag == 0))//SaveSuspendFlag = 0 is Save
                        {
                            if (chk_update_finance.Checked == true)
                            {
                                
                                int acctye = icomon.GetSavedDeatilsMasterActype(custid, "flview_accountmaster");

                                if ((acctye == 7) || (acctye == 8) || (acctye == 9))
                                {
                                    
                                    if (chkfin == "")
                                    {
                                        MessageBox.Show("Please Enter BillWise Adjustments", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        return;
                                    }
                                    else
                                    {
                                        String custids = icomon.PrintRemoveTextboxSettings(chkfin, "accid=", ";");

                                        custids = custids.Replace(@";", string.Empty);

                                        custids = custids.Replace(@"accid=", string.Empty);

                                        if (custids != custid.ToString())
                                        {
                                            MessageBox.Show("Re-enter BillWise Adjustments", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            return;
                                        }
                                    }
                                    
                                }
                            }


                        }
                        
                        if (billval.Rows.Count > 0)
                        {
                            
                            try
                            {
                                DataRow[] foundRows = billval.Select("faccid= " + custid + "");
                                foreach (DataRow row in foundRows)
                                {
                                    Double billfAmount = Convert.ToDouble(row.Field<Double>("fAmount").ToString());


                                    refvvalue = icomon.PrintRemoveTextboxSettings(chkfin, "refvvalue=", ";");



                                    refvvalue = refvvalue.Replace(@";", string.Empty);

                                    refvvalue = refvvalue.Replace(@"refvvalue=", string.Empty);

                                    String newrefflggg = icomon.PrintRemoveTextboxSettings(chkfin, "newrefflg=", ";");

                                    newrefflggg = newrefflggg.Replace(@";", string.Empty);

                                    newrefflggg = newrefflggg.Replace(@"newrefflg=", string.Empty);
                                    try
                                    {
                                        newrefflg = int.Parse(newrefflggg);
                                    }
                                    catch
                                    {
                                        newrefflg = 0;
                                    }

                                    String fdrcr = icomon.PrintRemoveTextboxSettings(chkfin, "refformula=", ";");

                                    fdrcr = fdrcr.Replace(@";", string.Empty);

                                    fdrcr = fdrcr.Replace(@"refformula=", string.Empty);


                                    string[] separatorss = { "," };
                                    String[] strlistt = refvvalue.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                    int cnt = strlistt.Count();

                                    Double billchkamt = 0;
                                    
                                    if (billfAmount > 0)
                                    {

                                        for (int b = 0; b < cnt; b++)
                                        {

                                            if (newrefflg != 0)
                                            {

                                                billchkamt = Convert.ToDouble(strlistt[b]);

                                                newrefflg = 0;

                                                break;

                                            }
                                        }
                                        
                                        if (fdrcr == "dr")
                                        {
                                            if (billchkamt < billfAmount)
                                            {
                                                MessageBox.Show("This Bill Amount Is Adjusted, Not Less than " + billfAmount.ToString() + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("This Bill No already adjusted with " + billval.Rows[0]["bvoucher"].ToString() + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            return;
                                        }



                                        billval.Rows.Remove(row);

                                        billval.AcceptChanges();
                                    }
                                    else if (billfAmount < 0)
                                    {
                                        for (int i = 0; i < cnt; i++)
                                        {

                                            if (newrefflg != 0)
                                            {

                                                billchkamt = Convert.ToDouble(strlistt[i]);

                                                newrefflg = 0;

                                                break;

                                            }
                                        }
                                       
                                        if (fdrcr == "cr")
                                        {
                                            if (billchkamt < Math.Abs(billfAmount))
                                            {
                                                MessageBox.Show("This Bill Amount Is Adjusted, Not Less than " + Math.Abs(billfAmount).ToString() + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("This Bill No already adjusted with " + billval.Rows[0]["bvoucher"].ToString() + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            return;
                                        }

                                        billval.Rows.Remove(row);

                                        billval.AcceptChanges();
                                    }
                                }
                            }
                            catch
                            {

                            }
                        }
                        
                        
                    }

            }

            if ((voucherfdflg == 18) || (voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17) || (voucherfdflg == 19))
            {
                if ((voucherfdflg == 18) || (voucherfdflg == 19))
                {
                    if (crdrbalance != 0)
                    {
                        MessageBox.Show("Debit Does Not Equal to Credit Amount", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }
                }

                if (voucherfdflg != 19)
                {
                    if (billval.Rows.Count > 0)
                    {

                        MessageBox.Show("This Bill No already adjusted with " + billval.Rows[0]["bvoucher"].ToString() + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }

            //SNOT


            if (snotflg > 0)
            {

                if (inventorysign == "+")
                {
                    for (int sn = 0; sn < SNOTdt.Rows.Count; sn++)
                    {
                        int snotval = int.Parse(SNOTdt.Rows[sn]["fserialnoid"].ToString());

                        string sno = serialTrack.CheckSNOTracking(snotval.ToString(), "SNOTrackingFind");

                        if (sno == "Y")
                        {
                            MessageBox.Show("Serial Number Issued Please check", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            return;
                        }


                    }
                }
            }

            //SNOT



            //EwayandEinvoice
            DataSet ds = new DataSet();
            if ((ewayflg == 1) || (einvoiceflg == 1))
            {

                SellerDtlsgst = "";
                SellerDtlsname = "";
                SellerDtlsaddress = "";
                SellerDtlslocation = "";
                SellerDtlspin = "";
                SellerDtlsstcd = "";
                BuyerDtlsGstin = "";
                BuyerDtlsLglNm = "";
                BuyerDtlsAddr1 = "";
                BuyerDtlsLoc = "";
                BuyerDtlsPin = "";
                BuyerDtlsPos = "";
                BuyerDtlsStcd = "";
                ShipDtlsGstin = "";
                ShipDtlsLglNm = "";
                ShipDtlsTrdNm = "";
                ShipDtlsAddr1 = "";
                ShipDtlsAddr2 = "";
                ShipDtlsLoc = "";
                ShipDtlsPin = "";
                ShipDtlsStcd = "";

                ds = icomon.GetEwayEinvMasterDetails(int.Parse(cmb_customer.SelectedValue.ToString()), int.Parse(cmb_shipto.SelectedValue.ToString()));

                DataTable dtcompany = ds.Tables["fl_companydetails"];
                if (dtcompany.Rows.Count > 0)
                {
                    SellerDtlsgst = dtcompany.Rows[0]["fgstin"].ToString();
                    SellerDtlsname = dtcompany.Rows[0]["fname"].ToString();
                    SellerDtlsaddress = dtcompany.Rows[0]["fcompanyaddress"].ToString();
                    SellerDtlslocation = dtcompany.Rows[0]["fcity"].ToString();
                    SellerDtlspin = dtcompany.Rows[0]["fpin"].ToString();
                    SellerDtlsstcd = dtcompany.Rows[0]["fstate"].ToString();
                }
                else
                {

                }

                DataTable dtcustomer = ds.Tables["fl_customermaster"];
                if (dtcustomer.Rows.Count > 0)
                {
                    BuyerDtlsGstin = dtcustomer.Rows[0]["fGSTIN"].ToString();
                    BuyerDtlsLglNm = dtcustomer.Rows[0]["fname"].ToString();
                    BuyerDtlsAddr1 = dtcustomer.Rows[0]["faddress"].ToString();
                    BuyerDtlsLoc = dtcustomer.Rows[0]["fcity"].ToString();
                    BuyerDtlsPin = dtcustomer.Rows[0]["fpincode"].ToString();
                    BuyerDtlsPos = dtcustomer.Rows[0]["fstate"].ToString();
                    BuyerDtlsStcd = dtcustomer.Rows[0]["fstate"].ToString();
                }
                else
                {

                }

                if (transportTabBuilder.cmb_einvtransType.SelectedIndex == 1)
                {
                    ShipDtlsGstin = BuyerDtlsGstin;
                    ShipDtlsLglNm = BuyerDtlsLglNm;
                    ShipDtlsTrdNm = BuyerDtlsLglNm;
                    ShipDtlsAddr1 = BuyerDtlsAddr1;
                    ShipDtlsAddr2 = BuyerDtlsAddr1;
                    ShipDtlsLoc = BuyerDtlsLoc;
                    ShipDtlsPin = BuyerDtlsPin;
                    ShipDtlsStcd = BuyerDtlsStcd;
                }
                else if (transportTabBuilder.cmb_einvtransType.SelectedIndex == 2)
                {
                    DataTable dtshipto = ds.Tables["fl_shiptomaster"];
                    if (dtshipto.Rows.Count > 0)
                    {
                        ShipDtlsGstin = dtshipto.Rows[0]["fGSTIN"].ToString();
                        ShipDtlsLglNm = dtshipto.Rows[0]["fname"].ToString();
                        ShipDtlsTrdNm = dtshipto.Rows[0]["fname"].ToString();
                        ShipDtlsAddr1 = dtshipto.Rows[0]["faddress"].ToString();
                        ShipDtlsAddr2 = dtshipto.Rows[0]["faddress"].ToString();
                        ShipDtlsLoc = dtshipto.Rows[0]["fcity"].ToString();
                        ShipDtlsPin = dtshipto.Rows[0]["fpincode"].ToString();
                        ShipDtlsStcd = dtshipto.Rows[0]["fstate"].ToString();
                    }
                    else
                    {

                    }
                }
                else if (transportTabBuilder.cmb_einvtransType.SelectedIndex == 3)
                {
                    ShipDtlsGstin = BuyerDtlsGstin;
                    ShipDtlsLglNm = transportTabBuilder.txt_despatchname.Text.Trim();
                    ShipDtlsTrdNm = transportTabBuilder.txt_despatchname.Text.Trim();
                    ShipDtlsAddr1 = transportTabBuilder.txt_despatchaddress1.Text.Trim();
                    ShipDtlsAddr2 = transportTabBuilder.txt_despatchaddress2.Text.Trim();
                    ShipDtlsLoc = transportTabBuilder.cmb_despatchcity.Text;
                    ShipDtlsPin = transportTabBuilder.txt_despatchpin.Text.Trim();
                    ShipDtlsStcd = transportTabBuilder.cmb_despatchstate.SelectedValue.ToString();
                }
            }


            JObject expDtls = new JObject();

            if (eexportflg == 1)
            {
                
                string cntCode = "";
                DataTable dtcustomer = ds.Tables["fl_customermaster"];
                if (dtcustomer.Rows.Count > 0)
                {
                    cntCode = dtcustomer.Rows[0]["fcountry"].ToString();
                }

                expDtls = new JObject(
                    
                    new JProperty("CntCode", cntCode)
                );

            }

            //EwayandEinvoice


            //footer Validation
            String footersettings = icomon.GetFooterSettings(vouchertype);
            for (int i = 0; i <= 14; i++)
            {
                String colname = "";
                String view = "";
                String dtype = "";
                String dbname = "";
                String addtonet = "";
                String accountposting = "";
                String formulatype = "";
                String formula = "";

                colname = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "Text=");
                view = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "View=");
                dtype = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "dtype=");
                dbname = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "dbname=");
                addtonet = icomon.Settingvalue(footersettings, "faddtonet" + (i + 1) + "=");
                accountposting = icomon.Settingvalue(footersettings, "faccountposting" + (i + 1) + "=");
                formulatype = icomon.Settingvalue(footersettings, "fformulatype" + (i + 1) + "=");
                formula = icomon.Settingvalue(footersettings, "fformula" + (i + 1) + "=");

                if (colname != "")
                {

                    if ((dbname != "input12") && (dbname != "input13") && (dbname != "input14"))
                    {


                        Double val = 0;
                        try
                        {
                            val = double.Parse(((TextBox)pnl_footer.Controls[dbname]).Text.ToString());//textbox
                        }
                        catch
                        {
                            val = 0;
                        }


                        if ((view == "Mandatory") || (view == "ReadOnly and Mandatory"))
                        {
                            if (val == 0)
                            {
                                MessageBox.Show("Enter " + colname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                TextBox txt = (TextBox)pnl_footer.Controls[dbname];

                                txt.Focus();

                                return;
                            }
                        }



                    }

                    else if (dbname == "input12")
                    {


                        Double val = 0;
                        try
                        {
                            val = double.Parse(txt_tcspercentage.Text);
                        }
                        catch
                        {
                            val = 0;
                        }

                        if ((view == "Mandatory") || (view == "ReadOnly and Mandatory"))
                        {
                            if (val == 0)
                            {
                                MessageBox.Show("Enter " + colname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                txt_tcspercentage.Focus();

                                return;
                            }
                        }




                    }

                    else if (dbname == "input13")
                    {



                        Double val = 0;
                        try
                        {
                            val = double.Parse(txt_overalldis.Text);
                        }
                        catch
                        {
                            val = 0;
                        }


                        if ((view == "Mandatory") || (view == "ReadOnly and Mandatory"))
                        {
                            if (val == 0)
                            {
                                MessageBox.Show("Enter " + colname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                txt_overalldis.Focus();

                                return;
                            }
                        }



                    }


                    else if (dbname == "input14")
                    {



                        Double val = 0;
                        try
                        {
                            val = double.Parse(txt_overallfreight.Text);
                        }
                        catch
                        {
                            val = 0;
                        }

                        if ((view == "Mandatory") || (view == "ReadOnly and Mandatory"))
                        {
                            if (val == 0)
                            {
                                MessageBox.Show("Enter " + colname + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                txt_overallfreight.Focus();

                                return;
                            }
                        }



                    }

                }
            }




            int Nofitems = 0;

            int fcurrency = 0;
            try
            {

                fcurrency = int.Parse(cmb_currency.SelectedValue.ToString());
            }

            catch
            {
                fcurrency = 0;

            }


            




            int authorflag1 = 0;


            int authorflag2 = 0;

            int authorflag3 = 0;


            int appr0 = 0;



            int appr1 = 0;



            int appr2 = 0;


            int appr3 = 0;


            int appr4 = 0;


            int appr5 = 0;


            double fffgross = 0;


            double finvoicetot = 0;

            int fscreeno = 0;
            try
            {

                
            }

            catch
            {
                fscreeno = 0;

            }

            int isprint = 0;
            try
            {

                
            }

            catch
            {
                isprint = 0;

            }


            int printlayoutno = 0;
            try
            {

                
            }

            catch
            {
                printlayoutno = 0;

            }
            String version = "Manishee "+ frm_main.instance.lbl_versioncontrol.Text + "";
            String computername = "";
            try
            {
                computername = System.Windows.Forms.SystemInformation.ComputerName.ToString();
            }
            catch
            {
                computername = "";
            }


            String customerorderno = "";
            try
            {
                customerorderno = txt_customer_order_no.Text;
            }
            catch
            {
                customerorderno = "";
            }

            String customerorderdate = "";
            try
            {
                customerorderdate = dt_custorddate.Value.ToString("yyyy-MM-dd");
            }
            catch
            {
                customerorderdate = "";
            }

            //double entry validation

            

            Double gvalues = 0;
            Double value1 = 0;
            Double crdtamount = 0;
            Double netamnt = 0;
            Double rowcrdamount = 0;
            Double chkcreditamount = 0;

            Double totgrossvalue = 0;
            Double grossval = 0;
            Double totatnbody = 0;

            

            foreach (var items in grosslist)
            {
                String name = "";
                
                name = items.DGVdbname.ToString();

                if (name == "fgross")
                {
                    for (int a = 0; a < dgv_salinv.Rows.Count; a++)
                    {
                        int produtid = 0;
                        Double payrecgross = 0;
                        int deflag = 0;
                        if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
                        {
                            try
                            {
                                produtid = Convert.ToInt32(dgv_salinv.Rows[a].Cells["fprodid"].Value.ToString());
                            }
                            catch
                            {
                                produtid = 0;
                            }

                            if (produtid > 0)
                            {
                                deflag = 1;
                            }
                        }
                        else
                        {
                            
                                try
                                {
                                    payrecgross = Convert.ToDouble(dgv_salinv.Rows[a].Cells["fgross"].Value.ToString());
                                }
                                catch
                                {
                                    payrecgross = 0;
                                }

                                if (payrecgross > 0)
                                {
                                    deflag = 1;
                                }
                            
                        }


                        if (deflag > 0)
                        {
                            grossval = 0;
                            try
                            {
                                grossval = Convert.ToDouble(dgv_salinv.Rows[a].Cells["" + name + ""].Value.ToString());
                            }
                            catch
                            {
                                grossval = 0;
                            }


                            totgrossvalue = totgrossvalue + grossval;
                        }

                    }
                }

            }

            totgrossvalue = totgrossvalue * exchanggerate;


            int listcount = 0;
            try
            {
                listcount = list.Count;
            }
            catch
            {
                listcount = 0;
            }
            

            int countl = 0;
            foreach (var item in list)
            {
                countl = countl + 1;
                rowcrdamount = 0;
                int accid = 0;
                String name = "";
                String addtonet = "";
                

                accid = item.DGVaccpost;
                name = item.DGVdbname.ToString();
                addtonet = item.DGVaddtonet.ToString();

                String pername = "";

                if (name == "fdisval")
                {
                    pername = "fdisper";
                }
                else if (name == "fdisvalueval")
                {
                    pername = "fdisvalueper";
                }
                else if (name == "fpackingval")
                {
                    pername = "fpackingper";
                }
                else if (name == "ffrieightval")
                {
                    pername = "ffreightper";
                }
                else if (name == "fcgstval")
                {
                    pername = "fcgstper";
                }

                else if (name == "fsgstval")
                {
                    pername = "fsgstper";
                }
                else if (name == "figstval")
                {
                    pername = "figstper";
                }
                else if (name == "fcessval")
                {
                    pername = "fcessper";
                }
                else
                {
                    String beforetaxval = icomon.SettingValueForFieldType("fbeforetaxval", name);

                    if (beforetaxval != "")
                    {
                        pername = "fbeforetaxper" + beforetaxval + "";
                    }

                    String taxval = icomon.SettingValueForFieldType("ftaxval", name);

                    if (taxval != "")
                    {
                        pername = "ftaxper" + taxval + "";
                    }

                    String aftertaxval = icomon.SettingValueForFieldType("faftertaxval", name);

                    if (aftertaxval != "")
                    {
                        pername = "faftertaxper" + aftertaxval + "";
                    }
                }



                for (int a = 0; a < dgv_salinv.Rows.Count; a++)
                {

                    
                    int produtid = 0;
                    Double payrecgross = 0;
                    int deflag = 0;
                    if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
                    {
                        try
                        {
                            produtid = Convert.ToInt32(dgv_salinv.Rows[a].Cells["fprodid"].Value.ToString());
                        }
                        catch
                        {
                            produtid = 0;
                        }

                        if (produtid > 0)
                        {
                            deflag = 1;
                        }
                    }
                    else
                    {
                        try
                        {
                            payrecgross = Convert.ToDouble(dgv_salinv.Rows[a].Cells["fgross"].Value.ToString());
                        }
                        catch
                        {
                            payrecgross = 0;
                        }

                        if (payrecgross > 0)
                        {
                            deflag = 1;
                        }
                    }

                    if (deflag > 0)
                    {

                        if (name != "ftaxableval")
                        {
                            try
                            {

                                icomon.ActivateDgvForFormulaType(accst, pername, cnt, dgv_salinv, name, a, decimalzerovalue, exchanggerate);
                            }
                            catch
                            {

                            }
                        }


                        icomon.ActivateDgvFormulaTypeForTaxableValAdd(saveaccst, savcnt, dgv_salinv, a, decimalzerovalue, exchanggerate);

                        if (listcount == countl)
                        {
                            Double taxableval = 0;
                            try
                            {
                                taxableval = Convert.ToDouble(dgv_salinv.Rows[a].Cells["ftaxableval"].Value.ToString());
                            }
                            catch
                            {
                                taxableval = 0;
                            }
                            taxable = taxable + taxableval;
                        }

                        if (addtonet == "Yes")
                        {

                            if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
                            {

                                gvalues = 0;
                                try
                                {
                                    gvalues = Convert.ToDouble(dgv_salinv.Rows[a].Cells["" + name + ""].Value.ToString());
                                }
                                catch
                                {
                                    gvalues = 0;
                                }

                                totatnbody = totatnbody + gvalues;
                            }
                            else
                            {
                                if ((name != "fdisval") && (name != "fdisvalueval"))
                                {
                                    gvalues = 0;
                                    try
                                    {
                                        gvalues = Convert.ToDouble(dgv_salinv.Rows[a].Cells["" + name + ""].Value.ToString());
                                    }
                                    catch
                                    {
                                        gvalues = 0;
                                    }

                                    totatnbody = totatnbody + gvalues;
                                }
                                else
                                {

                                    if ((name == "fdisval"))
                                    {

                                        String tdsvalue = "";

                                        //2026//
                                        try
                                        {
                                            tdsvalue = icomon.PrintRemoveTextboxSettings(dgv_salinv.Rows[a].Cells["faddition1"].Value.ToString(), "tdsvalue=", ";");
                                        }
                                        catch
                                        {

                                        }
                                        //2026//

                                        tdsvalue = tdsvalue.Replace(@",;", string.Empty);

                                        tdsvalue = tdsvalue.Replace(@"tdsvalue=", string.Empty);



                                        dgv_salinv.Rows[a].Cells["" + name + ""].Value = icomon.LoadDecimalDGV(tdsvalue, decimalzerovalue);

                                    }

                                    gvalues = 0;
                                    try
                                    {
                                        gvalues = Convert.ToDouble(dgv_salinv.Rows[a].Cells["" + name + ""].Value.ToString());
                                    }
                                    catch
                                    {
                                        gvalues = 0;
                                    }

                                    if (grosspayrecflg == 1)
                                    {
                                        

                                        totatnbody = totatnbody + gvalues;

                                        
                                    }
                                    else
                                    {
                                        totatnbody = totatnbody + gvalues;
                                    }
                                }
                            }
                            
                        }


                        if (addtonet == "Yes")
                        {
                            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                if ((name == "fdisvalueval"))
                                {
                                    if (accid == 0)
                                    {
                                        try
                                        {
                                            accid = int.Parse(dgv_salinv.Rows[a].Cells["fcreditacc"].Value.ToString());
                                        }
                                        catch
                                        {

                                        }
                                    }
                                }
                                
                            }

                            if (accid > 0)
                            {
                                if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
                                {
                                    value1 = 0;
                                    try
                                    {
                                        value1 = Convert.ToDouble(dgv_salinv.Rows[a].Cells["" + name + ""].Value.ToString());
                                    }
                                    catch
                                    {
                                        value1 = 0;
                                    }


                                    rowcrdamount = rowcrdamount + value1;

                                    crdtamount = crdtamount + value1;
                                }
                                else
                                {
                                    
                                        value1 = 0;
                                        try
                                        {
                                            value1 = Convert.ToDouble(dgv_salinv.Rows[a].Cells["" + name + ""].Value.ToString());
                                        }
                                        catch
                                        {
                                            value1 = 0;
                                        }


                                        rowcrdamount = rowcrdamount + value1;

                                        crdtamount = crdtamount + value1;
                                    
                                }
                            }
                        }
                    }
                }

                if (addtonet == "Yes")
                {
                    if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                    {
                        if ((name == "fdisvalueval"))
                        {
                            if (accid == 0)
                            {
                                try
                                {
                                    accid = int.Parse(dgv_salinv.Rows[0].Cells["fcreditacc"].Value.ToString());
                                }
                                catch
                                {

                                }
                            }
                        }

                    }
                    if (accid > 0)
                    {
                        
                        SaveBodylist.Add(new DGVSaveBodylist { DGVaccpost = accid, DGVdbname = name, DGVRowValue = rowcrdamount });
                    }
                }


            }


            Double footerval1 = 0;

            //footer
            String Tval = "";
            String Lval = "";
            String Accpost = "";

            

            for (int i = 0; i <= 14; i++)
            {
                String colname = "";
                String view = "";
                String dtype = "";
                String dbname = "";
                String addtonet = "";
                String accountposting = "";
                String formulatype = "";
                String formula = "";

                colname = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "Text=");
                view = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "View=");
                dtype = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "dtype=");
                dbname = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "dbname=");
                addtonet = icomon.Settingvalue(footersettings, "faddtonet" + (i + 1) + "=");
                accountposting = icomon.Settingvalue(footersettings, "faccountposting" + (i + 1) + "=");
                formulatype = icomon.Settingvalue(footersettings, "fformulatype" + (i + 1) + "=");
                formula = icomon.Settingvalue(footersettings, "fformula" + (i + 1) + "=");

                if (colname != "")
                {
                    int accpost = 0;
                    try
                    {
                        accpost = int.Parse(accountposting);
                    }
                    catch
                    {
                        accpost = 0;
                    }

                    if (addtonet == "Yes")
                    {

                        if (accpost == 0)
                        {
                            if (accountflag == 0)
                            {
                                try
                                {
                                    accpost = int.Parse(cmb_sales_ac.SelectedValue.ToString());
                                }
                                catch
                                {
                                    accpost = 0;
                                }
                            }
                            else
                            {
                                try
                                {
                                    accpost = Convert.ToInt32(dgv_salinv.Rows[0].Cells["fcreditacc"].Value.ToString());
                                }
                                catch
                                {
                                    accpost = 0;
                                }
                            }

                        }

                        
                        footerlist.Add(new Footer { FooterAccPost = accpost, Footerdbname = dbname, Footerformulatype = formulatype, Footerformula = formula });
                    }



                    String val1 = "";
                    String val2 = "";
                    String val3 = "";
                    if ((dbname != "input12") && (dbname != "input13") && (dbname != "input14"))
                    {

                        TextBox txt = ((TextBox)pnl_footer.Controls[dbname]);

                        Label li = ((Label)pnl_footer.Controls["l" + dbname + "i"]);


                        icomon.FooterCalculation(dgv_salinv, txt, li, formula, formulatype, decimalzerovalue, exchanggerate);

                        Double val = 0;
                        try
                        {
                            val = double.Parse(((TextBox)pnl_footer.Controls[dbname]).Text.ToString());//textbox
                        }
                        catch
                        {
                            val = 0;
                        }




                        Double vals = 0;
                        try
                        {
                            vals = double.Parse(((Label)pnl_footer.Controls["l" + dbname + "i"]).Text.ToString());//label
                        }
                        catch
                        {
                            vals = 0;
                        }

                        if (addtonet == "Yes")
                        {
                            gvalues = 0;
                            try
                            {
                                gvalues = vals;
                            }
                            catch
                            {
                                gvalues = 0;
                            }

                            footerval1 = footerval1 + gvalues;
                        }


                        Tval = "";
                        Lval = "";
                        Accpost = "";
                        val1 = "fscreenper" + i;
                        val2 = "fscreenvalue" + i;
                        val3 = "fscreenAccpost" + i;



                        try
                        {
                            Tval = val.ToString();
                        }
                        catch
                        {
                            Tval = "0";
                        }

                        try
                        {
                            Lval = vals.ToString();
                        }
                        catch
                        {
                            Lval = "0";
                        }

                        try
                        {
                            Accpost = accpost.ToString();
                        }
                        catch
                        {
                            Accpost = "0";
                        }


                        insertper = insertper + val1 + "," + val2 + "," + val3 + ",";

                        insertvalue = insertvalue + Tval + "," + Lval + "," + Accpost + ",";


                        upfootperval = upfootperval + val1 + "=" + Tval + "," + val2 + "=" + Lval + "," + val3 + "=" + Accpost + ",";


                    }

                    else if (dbname == "input12")
                    {
                        icomon.FooterCalculationForTCSDisFreight(dgv_salinv, txt_tcspercentage, lbl_tcsperval, formula, formulatype, decimalzerovalue, exchanggerate);

                        Double val = 0;
                        try
                        {
                            val = double.Parse(txt_tcspercentage.Text);
                        }
                        catch
                        {
                            val = 0;
                        }



                        Double vals = 0;
                        try
                        {
                            vals = double.Parse(lbl_tcsperval.Text);
                        }
                        catch
                        {
                            vals = 0;
                        }

                        if (addtonet == "Yes")
                        {
                            gvalues = 0;
                            try
                            {
                                gvalues = vals;
                            }
                            catch
                            {
                                gvalues = 0;
                            }


                            footerval1 = footerval1 + gvalues;
                        }


                        Tval = "";
                        Lval = "";
                        Accpost = "";

                        val1 = "fscreenper" + i;
                        val2 = "fscreenvalue" + i;
                        val3 = "fscreenAccpost" + i;

                        

                        try
                        {
                            Tval = val.ToString();
                        }
                        catch
                        {
                            Tval = "0";
                        }

                        try
                        {
                            Lval = vals.ToString();
                        }
                        catch
                        {
                            Lval = "0";
                        }

                        try
                        {
                            Accpost = accpost.ToString();
                        }
                        catch
                        {
                            Accpost = "0";
                        }

                        insertper = insertper + val1 + "," + val2 + "," + val3 + ",";

                        insertvalue = insertvalue + Tval + "," + Lval + "," + Accpost + ",";

                        upfootperval = upfootperval + val1 + "=" + Tval + "," + val2 + "=" + Lval + "," + val3 + "=" + Accpost + ",";

                    }

                    else if (dbname == "input13")
                    {

                        icomon.FooterCalculationForTCSDisFreight(dgv_salinv, txt_overalldis, lbl_overalldisperval, formula, formulatype, decimalzerovalue, exchanggerate);

                        Double val = 0;
                        try
                        {
                            val = double.Parse(txt_overalldis.Text);
                        }
                        catch
                        {
                            val = 0;
                        }




                        Double vals = 0;
                        try
                        {
                            vals = double.Parse(lbl_overalldisperval.Text);
                        }
                        catch
                        {
                            vals = 0;
                        }

                        if (addtonet == "Yes")
                        {
                            gvalues = 0;
                            try
                            {
                                gvalues = vals;
                            }
                            catch
                            {
                                gvalues = 0;
                            }


                            footerval1 = footerval1 + gvalues;
                        }

                        Tval = "";
                        Lval = "";
                        Accpost = "";

                        val1 = "fscreenper" + i;
                        val2 = "fscreenvalue" + i;
                        val3 = "fscreenAccpost" + i;

                        



                        try
                        {
                            Tval = val.ToString();
                        }
                        catch
                        {
                            Tval = "0";
                        }


                        try
                        {
                            Lval = vals.ToString();
                        }
                        catch
                        {
                            Lval = "0";
                        }

                        try
                        {
                            Accpost = accpost.ToString();
                        }
                        catch
                        {
                            Accpost = "0";
                        }

                        insertper = insertper + val1 + "," + val2 + "," + val3 + ",";

                        insertvalue = insertvalue + Tval + "," + Lval + "," + Accpost + ",";

                        upfootperval = upfootperval + val1 + "=" + Tval + "," + val2 + "=" + Lval + "," + val3 + "=" + Accpost + ",";

                    }


                    else if (dbname == "input14")
                    {

                        icomon.FooterCalculationForTCSDisFreight(dgv_salinv, txt_overallfreight, lbl_overallfreightperval, formula, formulatype, decimalzerovalue, exchanggerate);

                        Double val = 0;
                        try
                        {
                            val = double.Parse(txt_overallfreight.Text);
                        }
                        catch
                        {
                            val = 0;
                        }




                        Double vals = 0;
                        try
                        {
                            vals = double.Parse(lbl_overallfreightperval.Text);
                        }
                        catch
                        {
                            vals = 0;
                        }

                        if (addtonet == "Yes")
                        {
                            gvalues = 0;
                            try
                            {
                                gvalues = vals;
                            }
                            catch
                            {
                                gvalues = 0;
                            }


                            footerval1 = footerval1 + gvalues;
                        }


                        Tval = "";
                        Lval = "";
                        Accpost = "";

                        val1 = "fscreenper" + i;
                        val2 = "fscreenvalue" + i;
                        val3 = "fscreenAccpost" + i;

                        


                        try
                        {
                            Tval = val.ToString();
                        }
                        catch
                        {
                            Tval = "0";
                        }


                        try
                        {
                            Lval = vals.ToString();
                        }
                        catch
                        {
                            Lval = "0";
                        }

                        try
                        {
                            Accpost = accpost.ToString();
                        }
                        catch
                        {
                            Accpost = "0";
                        }

                        insertper = insertper + val1 + "," + val2 + "," + val3 + ",";

                        insertvalue = insertvalue + Tval + "," + Lval + "," + Accpost + ",";

                        upfootperval = upfootperval + val1 + "=" + Tval + "," + val2 + "=" + Lval + "," + val3 + "=" + Accpost + ",";
                    }

                }

                else
                {
                    String val1 = "";
                    String val2 = "";
                    String val3 = "";

                    val1 = "fscreenper" + i;
                    val2 = "fscreenvalue" + i;
                    val3 = "fscreenAccpost" + i;

                    

                    insertper = insertper + val1 + "," + val2 + "," + val3 + ",";

                    insertvalue = insertvalue + "0," + "0," + "0,";

                    upfootperval = upfootperval + val1 + "=0," + val2 + "=0," + val3 + "=0,";

                }

            }

            

            try
            {
                netamnt = totgrossvalue + totatnbody + footerval1;
            }
            catch
            {
                netamnt = 0;
            }

            
            saveroff = 0;

            if (froundoff == 1)
            {
                Double roffamt = 0;

                Double balance = 0;
                try
                {
                    roffamt = Math.Round(netamnt);



                    balance = roffamt - netamnt;

                    String getroff = "";
                    try
                    {
                        getroff = icomon.LoadDecimalDGV(balance.ToString(), decimalzerovalue);
                    }
                    catch
                    {
                        getroff = "";
                    }

                    saveroff = 0;
                    try
                    {
                        saveroff = double.Parse(getroff);
                    }
                    catch
                    {
                        saveroff = 0;
                    }

                    String getnetamount = "";
                    try
                    {
                        getnetamount = icomon.LoadDecimalDGV(roffamt.ToString(), decimalzerovalue);
                    }
                    catch
                    {
                        getnetamount = "";
                    }

                    try
                    {
                        netamnt = double.Parse(getnetamount);
                    }
                    catch
                    {
                        netamnt = 0;
                    }



                }
                catch
                {

                }
            }
            else
            {
                saveroff = 0;
                try
                {
                    saveroff = double.Parse(txt_roff.Text);
                }
                catch
                {
                    saveroff = 0;
                }
                
                try
                {
                    netamnt = netamnt + saveroff;
                }
                catch
                {
                    netamnt = 0;
                }

            }

            debitamount = 0;
            try
            {
                debitamount = netamnt;
            }
            catch
            {
                debitamount = 0;
            }
            debitamount = ((1) * debitamount);


            creditamount = 0;
            
            creditamount = netamnt - crdtamount;
            
            creditamount = creditamount - footerval1;
            

            creditamount = creditamount - saveroff;


            chkcreditamount = creditamount + crdtamount + footerval1 + saveroff;

            

            if (debitamount.ToString() != chkcreditamount.ToString())
            {
                MessageBox.Show("Double entry not equal", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                return;
            }

           

            try
            {

                fffgross = creditamount;
            }

            catch
            {
                fffgross = 0;

            }


            try
            {

                finvoicetot = debitamount;

                
                if (accsign == "dr")
                {
                    finvoicetot = ((-1) * (finvoicetot));
                }
                else if (accsign == "cr")
                {
                    finvoicetot = ((1) * (finvoicetot));
                }
            }

            catch
            {
                finvoicetot = 0;

            }


            //footer roff and total

            String rndoffaccpost = icomon.Settingvalue(headaccset, "froundoffaccpost=");

            savefroundoffaccpost = 0;
            try
            {
                savefroundoffaccpost = int.Parse(rndoffaccpost);
            }
            catch
            {
                savefroundoffaccpost = 0;
            }

            String Troff = "";
            String TroffValue = "";
            String Accroffvalue = "";
            String Tnet = "";
            String Tnetvalue = "";

            String roffstr1 = "fscreenper15";
            String roffstr2 = "fscreenvalue15";
            String roffstr3 = "fscreenAccpost15";
            Double roffper = 0;
            try
            {
                roffper = saveroff;
            }
            catch
            {
                roffper = 0;
            }

            try
            {
                Troff = roffper.ToString();
            }
            catch
            {
                Troff = "0";
            }

            Double roffvalue = 0;
            try
            {
                roffvalue = saveroff;
            }
            catch
            {
                roffvalue = 0;
            }

            try
            {
                TroffValue = roffvalue.ToString();
            }
            catch
            {
                TroffValue = "0";
            }


            Double roffacc = 0;

            if (savefroundoffaccpost == 0)
            {
                if (accountflag == 0)
                {
                    try
                    {
                        roffacc = int.Parse(cmb_sales_ac.SelectedValue.ToString());
                    }
                    catch
                    {
                        roffacc = 0;
                    }
                }
                else
                {
                    try
                    {
                        roffacc = Convert.ToInt32(dgv_salinv.Rows[0].Cells["fcreditacc"].Value.ToString());
                    }
                    catch
                    {
                        roffacc = 0;
                    }
                }

            }
            else
            {
                try
                {
                    roffacc = savefroundoffaccpost;
                }
                catch
                {
                    roffacc = 0;
                }
            }

            

            try
            {
                Accroffvalue = roffacc.ToString();
            }
            catch
            {
                Accroffvalue = "0";
            }

            String netamtstr1 = "fscreenper16";
            String netamtstr2 = "fscreenvalue16";
            String netamtstr3 = "fscreenAccpost16";
            Double netamtper = 0;
            try
            {
                netamtper = debitamount;
            }
            catch
            {
                netamtper = 0;
            }

            try
            {
                Tnet = netamtper.ToString();
            }
            catch
            {
                Tnet = "0";
            }


            Double netvalue = 0;
            try
            {
                netvalue = debitamount;
            }
            catch
            {
                netvalue = 0;
            }

            try
            {
                Tnetvalue = netvalue.ToString();
            }
            catch
            {
                Tnetvalue = "0";
            }


            Double netacc = 0;
            try
            {
                netacc = 0;
            }
            catch
            {
                netacc = 0;
            }


            insertper = insertper + roffstr1 + "," + roffstr2 + "," + roffstr3 + "," + netamtstr1 + "," + netamtstr2 + "," + netamtstr3;

            insertvalue = insertvalue + Troff + "," + TroffValue + "," + Accroffvalue + "," + Tnet + "," + Tnetvalue + "," + netacc.ToString();

            upfootperval = upfootperval + roffstr1 + "=" + Troff + "," + roffstr2 + "=" + TroffValue + "," + roffstr3 + "=" + Accroffvalue + "," + netamtstr1 + "=" + Tnet + "," + netamtstr2 + "=" + Tnetvalue + "," + netamtstr3 + "=" + netacc.ToString();


            //footer roff and total completion

            

            


            int maxbodyid = 0;
            

            if (loadingflag == 1)
            {
                
                    maxbodyid = icomon.GetMaxBodyid(vno, vouchertype, finyid);
               
            }


            if (loadingflag == 1)
            {
                rid = 0;
                try
                {
                    rid = icomon.GetFirstRowFlagData(vno, vouchertype, finyid);
                }
                catch
                {
                    rid = 0;
                }
            }
            else
            {
                rid = 0;
            }


            if (custmerflag == 0)
            {
                int custmeracc = 0;
                try
                {
                    custmeracc = int.Parse(cmb_customer.SelectedValue.ToString());
                }
                catch
                {
                    custmeracc = 0;
                }

                int costid = 0;
                try
                {
                    costid = int.Parse(cmb_costcenter.SelectedValue.ToString());
                }
                catch
                {
                    costid = 0;
                }

                
                

                int acctye = icomon.GetSavedDeatilsMasterActype(custmeracc, "flview_accountmaster");

                if ((acctye == 7) || (acctye == 8) || (acctye == 9))
                {

                    if ((SaveorSuspendFlag == 0) && (suspendflag == 0))//SaveSuspendFlag = 0 is Save
                    {
                        //2026 before code
                        if (debitamount.ToString() == chkcreditamount.ToString() && ((debitamount.ToString()!="0") && (chkcreditamount.ToString() != "0")))
                        {
                            if (chk_update_finance.Checked == true)
                            {
                                if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18) && (voucherfdflg != 19) && (voucherfdflg != 22))
                                {
                                    

                                    Frm_billadjustment billajust = new Frm_billadjustment(rid, accsign, debitamount, custmeracc, date, duedate, costid);


                                    billajust.txt_amnt.Text = icomon.LoadDecimalDGV(debitamount.ToString(), decimalzerovalue);
                                    billajust.txt_decimalpoint.Text = decimalzerovalue;

                                    billajust.vno = vno;
                                    billajust.vouchertype = vouchertype;
                                    billajust.finyid = finyid;
                                   

                                    billajust.ShowDialog();
                                    if (billajust.cancelflag == 0)
                                    {
                                        return;
                                    }
                                    else if (billajust.cancelflag == 1)
                                    {
                                        billwiseflag = 1;
                                        refvvalue = billajust.totstr;
                                        newrefflg = billajust.newrefflag;
                                        onaccrefflg = billajust.onaccflag;
                                        dgvamtrefflg = billajust.dgvamtflag;
                                        refformula = billajust.drcr;
                                        refstr = billajust.refstr;
                                        DueDatestr = billajust.Datestr;

                                        //payment&receipt
                                        tdspayrec_str = billajust.tdspayrecstr;
                                        debamtpayrec_str = billajust.debamtpayrecstr;
                                        //payment&receipt


                                        
                                        


                                    }

                                }
                                //payment&receipt
                                Double chkpamt = 0;
                                if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                                {
                                    

                                    String get_string = dgv_salinv.Rows[0].Cells["faddition1"].Value.ToString();

                                    if (get_string != "")
                                    {
                                        billwiseflag = 1;
                                        refvvalue = icomon.PrintRemoveTextboxSettings(get_string, "refvvalue=", ";");

                                        

                                        refvvalue = refvvalue.Replace(@";", string.Empty);

                                        refvvalue = refvvalue.Replace(@"refvvalue=", string.Empty);

                                        String newrefflggg = icomon.PrintRemoveTextboxSettings(get_string, "newrefflg=", ";");

                                        newrefflggg = newrefflggg.Replace(@";", string.Empty);

                                        newrefflggg = newrefflggg.Replace(@"newrefflg=", string.Empty);
                                        try
                                        {
                                            newrefflg = int.Parse(newrefflggg);
                                        }
                                        catch
                                        {

                                        }
                                        

                                        String onaccrefflggg = icomon.PrintRemoveTextboxSettings(get_string, "onaccrefflg=", ";");

                                        onaccrefflggg = onaccrefflggg.Replace(@";", string.Empty);

                                        onaccrefflggg = onaccrefflggg.Replace(@"onaccrefflg=", string.Empty);

                                        try
                                        {
                                            onaccrefflg = int.Parse(onaccrefflggg);
                                        }
                                        catch
                                        {

                                        }

                                        String dgvamtrefflggg = icomon.PrintRemoveTextboxSettings(get_string, "dgvamtrefflg=", ";");

                                        dgvamtrefflggg = dgvamtrefflggg.Replace(@";", string.Empty);

                                        dgvamtrefflggg = dgvamtrefflggg.Replace(@"dgvamtrefflg=", string.Empty);

                                        try
                                        {
                                            dgvamtrefflg = int.Parse(dgvamtrefflggg);
                                        }
                                        catch
                                        {

                                        }

                                        

                                        refformula = icomon.PrintRemoveTextboxSettings(get_string, "refformula=", ";");

                                        refformula = refformula.Replace(@";", string.Empty);

                                        refformula = refformula.Replace(@"refformula=", string.Empty);


                                        refstr = icomon.PrintRemoveTextboxSettings(get_string, "refstr=", ";");

                                        refstr = refstr.Replace(@";", string.Empty);

                                        refstr = refstr.Replace(@"refstr=", string.Empty);


                                        DueDatestr = icomon.PrintRemoveTextboxSettings(get_string, "DueDatestr=", ";");

                                        DueDatestr = DueDatestr.Replace(@";", string.Empty);

                                        DueDatestr = DueDatestr.Replace(@"DueDatestr=", string.Empty);


                                        tdspayrec_str = icomon.PrintRemoveTextboxSettings(get_string, "tds=", ";");

                                        tdspayrec_str = tdspayrec_str.Replace(@";", string.Empty);

                                        tdspayrec_str = tdspayrec_str.Replace(@"tds=", string.Empty);

                                        debamtpayrec_str = icomon.PrintRemoveTextboxSettings(get_string, "debitamt=", ";");

                                        debamtpayrec_str = debamtpayrec_str.Replace(@";", string.Empty);

                                        debamtpayrec_str = debamtpayrec_str.Replace(@"debitamt=", string.Empty);



                                        string[] separatorss = { "," };
                                        String[] strlistt = refvvalue.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);


                                        String[] refstrrr = refstr.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                        String[] tdsstr = tdspayrec_str.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);



                                        String[] debtamtstr = debamtpayrec_str.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                        int cnt = strlistt.Count();
                                        int refcnt = refstr.Count();


                                        try
                                        {
                                            int pnewfflg = newrefflg;
                                            int ponaccrefflg = onaccrefflg;
                                            int pdgvamtrefflg = dgvamtrefflg;
                                            for (int i = 0; i < cnt; i++)
                                            {

                                                if (pnewfflg != 0)
                                                {

                                                    chkpamt = chkpamt + Convert.ToDouble(strlistt[i]);

                                                    pnewfflg = 0;

                                                    continue;

                                                }
                                                if (ponaccrefflg != 0)
                                                {
                                                    chkpamt = chkpamt + Convert.ToDouble(strlistt[i]);

                                                    ponaccrefflg = 0;

                                                    continue;

                                                }
                                                if (pdgvamtrefflg != 0)
                                                {
                                                    long frefs = 0;
                                                    try
                                                    {
                                                        frefs = Convert.ToInt64(refstrrr[i]);
                                                    }
                                                    catch
                                                    {
                                                        frefs = 0;
                                                    }

                                                   

                                                    Double pamount = Convert.ToDouble(strlistt[i]);


                                                    chkpamt = chkpamt + pamount + Convert.ToDouble(tdsstr[i]) + Convert.ToDouble(debtamtstr[i]);

                                                    Double value11 = 0;
                                                    value11 = icomon.GetPendingAmount(frefs, custmeracc, rid);

                                                    try
                                                    {

                                                        value11 = Math.Abs(value11);
                                                    }
                                                    catch
                                                    {
                                                        value11 = 0;
                                                    }

                                                   

                                                    if (pamount > value11)
                                                    {

                                                        MessageBox.Show("Invalid Bill Adjustment", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                                        
                                                        return;
                                                    }
                                                    
                                                    continue;

                                                }

                                            }


                                        }
                                        catch
                                        {

                                        }
                                       
                                    }


                                    
                                    Double pamt = 0;
                                    try
                                    {
                                        pamt = Convert.ToDouble(dgv_salinv.Rows[0].Cells["fgross"].Value.ToString());
                                    }
                                    catch
                                    {
                                        pamt = 0;
                                    }

                                    if (grosspayrecflg == 1)
                                    {
                                        Double tdsvalue = 0;
                                        try
                                        {
                                            tdsvalue = Convert.ToDouble(dgv_salinv.Rows[0].Cells["fdisval"].Value.ToString());
                                        }
                                        catch
                                        {
                                            tdsvalue = 0;
                                        }

                                        Double debitvalue = 0;
                                        try
                                        {
                                            debitvalue = Convert.ToDouble(dgv_salinv.Rows[0].Cells["fdisvalueval"].Value.ToString());
                                        }
                                        catch
                                        {
                                            debitvalue = 0;
                                        }

                                        pamt = pamt + tdsvalue + debitvalue;
                                    }

                                    if (pamt.ToString() != chkpamt.ToString())
                                    {
                                        MessageBox.Show("Invalid Bill Adjustment", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        return;
                                    }
                                }
                                //payment&receipt
                            }
                            else
                            {
                                if (billval.Rows.Count > 0)
                                {

                                    MessageBox.Show("This Bill No already adjusted with " + billval.Rows[0]["bvoucher"].ToString() + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return;
                                }
                            }
                        }

                    }
                }
                else
                {
                    if (billval.Rows.Count > 0)
                    {

                        MessageBox.Show("This Bill No already adjusted with " + billval.Rows[0]["bvoucher"].ToString() + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }


            }
            else
            {
                if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18) && (voucherfdflg != 19) && (voucherfdflg != 22))
                {
                    if (billval.Rows.Count > 0)
                    {

                        MessageBox.Show("This Bill No already adjusted with " + billval.Rows[0]["bvoucher"].ToString() + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }//billwise adjustment completed




            proware.Clear();

            int savechk = 0;

            int inupflg = 0;//This Flag To Find Voucher Is New Save or Update.

            if (loadingflag == 0)//insert
            {
                
                
                if (custmerflag == 0)
                {
                    int custmeracc = 0;
                    try
                    {
                        custmeracc = int.Parse(cmb_customer.SelectedValue.ToString());
                    }
                    catch
                    {
                        custmeracc = 0;
                    }

                    if (voucherfdflg == 1)
                    {
                        int billno = icomon.GetCustomerOrderno(custmeracc, txt_customer_order_no.Text, vno, finyid, vouchertype);
                        if (billno != 0)
                        {
                            MessageBox.Show("Already Bill No Exists", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txt_customer_order_no.Focus();
                            return;
                        }
                    }

                }
                

                savechk = icomon.insertheader(version, Nofitems, fcurrency, userid, roleid, authorflag1, authorflag2, authorflag3, vouchertype, vno, appr0, appr1, appr2, appr3, appr4, appr5, fffgross, taxable, finvoicetot, fscreeno, isprint, printlayoutno, computername, finyid, customerorderno, customerorderdate);

                if (savechk == 0)
                {
                    if (voufail != -1)
                    {
                        voufail = -2;

                        return;
                    }

                }
                else
                {
                    voufail = 0;
                }
                
                inupflg = 0;
                

            }
            else if (loadingflag == 1)//update
            {


                
                hid = icomon.GetheaderID(vno, vouchertype, finyid);

                
                if (custmerflag == 0)
                {
                    int custmeracc = 0;
                    try
                    {
                        custmeracc = int.Parse(cmb_customer.SelectedValue.ToString());
                    }
                    catch
                    {
                        custmeracc = 0;
                    }

                    if (voucherfdflg == 1)
                    {
                        int billno = icomon.GetCustomerOrderno(custmeracc, txt_customer_order_no.Text, vno, finyid, vouchertype);
                        if (billno != 0)
                        {
                            MessageBox.Show("Already Bill No Exists", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txt_customer_order_no.Focus();
                            return;
                        }
                    }

                }
                

                if (hid > 0)
                {
                    
                    savechk = hid;
                    
                    GetProductWareHouse(vno);

                    inupflg = 1;
                    
                }
                else
                {
                    savechk = icomon.insertheader(version, Nofitems, fcurrency, userid, roleid, authorflag1, authorflag2, authorflag3, vouchertype, vno, appr0, appr1, appr2, appr3, appr4, appr5, fffgross, taxable, finvoicetot, fscreeno, isprint, printlayoutno, computername, finyid, customerorderno, customerorderdate);

                    
                    inupflg = 0;
                    
                }


            }
            else if (loadingflag == 2)//Allow User insert
            {

                hid = icomon.GetheaderID(vno, vouchertype, finyid);

                if (custmerflag == 0)
                {
                    int custmeracc = 0;
                    try
                    {
                        custmeracc = int.Parse(cmb_customer.SelectedValue.ToString());
                    }
                    catch
                    {
                        custmeracc = 0;
                    }

                    if (voucherfdflg == 1)
                    {
                        int billno = icomon.GetCustomerOrderno(custmeracc, txt_customer_order_no.Text, vno, finyid, vouchertype);
                        if (billno != 0)
                        {
                            MessageBox.Show("Already Bill No Exists", "Manishee - " + lab_salesinvoice.Text.Trim() + "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txt_customer_order_no.Focus();
                            return;
                        }
                    }

                }


                if (hid > 0)
                {

                    savechk = hid;
                    
                    GetProductWareHouse(vno);

                    inupflg = 1;
                    
                }
                else
                {
                    savechk = icomon.insertheader(version, Nofitems, fcurrency, userid, roleid, authorflag1, authorflag2, authorflag3, vouchertype, vno, appr0, appr1, appr2, appr3, appr4, appr5, fffgross, taxable, finvoicetot, fscreeno, isprint, printlayoutno, computername, finyid, customerorderno, customerorderdate);

                    
                    inupflg = 0;
                    
                }
            }


            //2026//
            var filterColumns = dgvscreendata.Columns
                                 .Cast<DataGridViewColumn>()
                                 .Select(c => c.Name)
                                 .ToHashSet(StringComparer.OrdinalIgnoreCase);
            //2026//


            if (savechk > 0)
            {

                //insert fl_headerposttable

                if (inupflg == 0)
                {

                    bool chkheaderpost = icomon.InsertAccountPost(savechk, "fl_headerpost", accpostcolname, accpostvalue, accpostupdate);

                    if (chkheaderpost == false)
                    {

                        icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);

                        MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }
                }

                //insert custom header
                

                bool chkcustominsert = icomon.insertcustomheader(savechk, customtable, customcolname, customcolvalue, upcuscolnwval);

                if (chkcustominsert == false)
                {
                    if (inupflg == 0)
                    {
                        icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                    }

                    MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }


                //insert attach header
                int chkattachinsert = icomon.insertattachheader(savechk, fimag1, fimag2, fimag3, fimag4, fimag5);

                if (chkattachinsert <= 0)
                {
                    if (inupflg == 0)
                    {
                        icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                    }

                    MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }



                //insert fl_insertfooter

                if (inupflg == 0)
                {

                    bool chkscreenfoot = icomon.InsertScreenFooter(savechk, "fl_screenfooter", insertper, insertvalue, upfootperval);

                    if (chkscreenfoot == false)
                    {

                        icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);

                        MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }
                }




                int pdflag = 0;

                ////insert fl_screendata table
                bid = 0;
                maxbid = 0;
                rid = 0;

                String VNBid = "";
                String VNBid1 = "";
                String savids = "";
                int edtchkflg = 0;

                int flgstk1 = 0;


                int countwhatsapp = 0;
                int countemail = 0;


                //Thread 

                threadflg = 0;

                String snotsave = "";

                dgvcount = 0;

                Double etotcgst = 0;
                Double etotsgst = 0;
                Double etotigst = 0;
                Double etotgross = 0;
                Double etotdisval = 0;
                Double etottaxable = 0;
                

                int eserialNo = 1;


                Thread th = new Thread(() => {

                    

                   for (int i = 0; i < dgv_salinv.Rows.Count; i++)
                   {
                       int savevhrflg = 0;
                       if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18) && (voucherfdflg != 19) && (voucherfdflg != 22))
                       {
                           ffproductid = 0;
                           try
                           {
                               ffproductid = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fprodid"].Value.ToString());
                           }
                           catch
                           {
                               ffproductid = 0;
                           }

                           if (ffproductid > 0)
                           {
                               savevhrflg = 1;
                           }
                       }
                       else if (voucherfdflg == 18 || voucherfdflg == 19 || voucherfdflg == 22)
                       {
                           customer = 0;
                           try
                           {
                               customer = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fdebitacc"].Value.ToString());
                           }
                           catch
                           {
                               customer = 0;
                           }
                           if (customer > 0)
                           {
                               savevhrflg = 1;
                           }
                       }
                       else
                       {
                           Double recpaygross = 0;
                           try
                           {
                               recpaygross = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fgross"].Value.ToString());
                           }
                           catch
                           {
                               recpaygross = 0;
                           }

                           if (recpaygross > 0)
                           {
                               savevhrflg = 1;
                           }
                       }

                    if (loadingflag == 1)//loading flag==1 means update
                    {
                        try
                        {
                            bid = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fbid"].Value.ToString());
                        }
                        catch
                        {
                            bid = 0;
                        }

                        
                        if (rcounts == i)
                        {
                           
                            maxbid = maxbodyid;
                            
                            pdflag = 1;
                        }

                        if (i == 0)
                        {
                            rid = 0;
                            try
                            {
                                rid = icomon.GetFirstRowFlagData(vno, vouchertype, finyid);
                            }
                            catch
                            {
                                rid = 0;
                            }


                            
                        }

                    }



                    if (savevhrflg > 0)
                    {
                        
                        hid = icomon.GetheaderID(vno, vouchertype, finyid);

                        if (hid == 0)
                        {
                            
                            icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);

                            

                            threadflg = 1;

                            return;
                        }
                        
                        

                        compid = 0;

                        shiptoid = 0;

                        state = 0;

                        seqid = 0;
                        try
                        {
                            seqid = i + 1;
                        }
                        catch
                        {
                            seqid = 0;
                        }

                        

                        if (custmerflag == 0)
                        {
                            

                            shiptoid = 0;
                            try
                            {
                                shiptoid = int.Parse(cmb_shipto.SelectedValue.ToString());
                            }
                            catch
                            {
                                shiptoid = 0;
                            }

                            

                        }
                        else if (custmerflag == 1)
                        {
                            shiptoid = 0;
                        }

                        state = 0;
                        try
                        {
                            state = int.Parse(cmb_Place_fo_supply.SelectedValue.ToString());
                        }
                        catch
                        {
                            state = 0;
                        }

                        customer = 0;
                        try
                        {
                            customer = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fdebitacc"].Value.ToString());
                        }
                        catch
                        {
                            customer = 0;
                        }



                        String details = icomon.GetCustomerMasterinformation(customer);

                        String acctyp = icomon.Settingvalue(details, "facctype=");

                        acctype = 0;
                        try
                        {
                            acctype = int.Parse(acctyp);
                        }
                        catch
                        {
                            acctype = 0;
                        }

                        String ftaxpayer = icomon.Settingvalue(details, "ftaxpayer=");

                        taxpayer = 0;
                        try
                        {
                            taxpayer = int.Parse(ftaxpayer);
                        }
                        catch
                        {
                            taxpayer = 0;
                        }


                        String fbusinesstype = icomon.Settingvalue(details, "fbusinesstype=");

                        businesstype = 0;
                        try
                        {
                            businesstype = int.Parse(fbusinesstype);
                        }
                        catch
                        {
                            businesstype = 0;
                        }

                        String flimit = icomon.Settingvalue(details, "flimit=");

                        limit = 0;
                        try
                        {
                            limit = int.Parse(flimit);
                        }
                        catch
                        {
                            limit = 0;
                        }


                        String fcreddays = icomon.Settingvalue(details, "fcreddays=");

                        creddays = 0;
                        try
                        {
                            creddays = int.Parse(flimit);
                        }
                        catch
                        {
                            creddays = 0;
                        }

                        if (accountflag == 0)
                        {
                            
                           
                        }

                        account = 0;
                        try
                        {
                            account = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fcreditacc"].Value.ToString());
                        }
                        catch
                        {
                            account = 0;
                        }



                        pricebooid = 0;
                        try
                        {
                            pricebooid = int.Parse(cmb_pricebook.SelectedValue.ToString());
                        }
                        catch
                        {
                            pricebooid = 0;
                        }

                        if (costcenterflag == 0)
                        {
                           
                            
                        }

                        costcenter = 0;
                        try
                        {
                            costcenter = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fcostcenter"].Value.ToString());
                        }
                        catch
                        {
                            costcenter = 0;
                        }


                        if (warehouseflag == 0)
                        {
                            
                        }

                        warehouse = 0;
                        try
                        {
                            warehouse = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fwarehouse"].Value.ToString());
                        }
                        catch
                        {
                            warehouse = 0;
                        }


                        
                        if (proware.Count > 0)
                        {
                            DGVHelper element = proware.FirstOrDefault(l => l.fpdid == ffproductid && l.fwhouse == warehouse);
                            if (element != null)
                            {
                                if (GetDate != "")
                                {
                                    if (date == GetDate)
                                    {
                                        proware.Remove(element);
                                    }
                                }

                            }
                        }
                        

                        if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17))
                        {

                            paymtterms = 0;
                            try
                            {
                                paymtterms = int.Parse(cmb_payment_terms.SelectedValue.ToString());
                            }
                            catch
                            {
                                paymtterms = 0;
                            }
                        }
                        else
                        {
                            paymtterms = 0;
                            try
                            {
                                paymtterms = int.Parse(cmb_payment_terms.SelectedIndex.ToString());
                            }
                            catch
                            {
                                paymtterms = 0;
                            }
                        }

                        String prdname = icomon.Getproduct(ffproductid);

                        String prodtype = icomon.Settingvalue(prdname, "fprodtype=");

                        producttype = 0;
                        try
                        {
                            producttype = int.Parse(prodtype);
                        }
                        catch
                        {
                            producttype = 0;
                        }


                        String prodcatg = icomon.Settingvalue(prdname, "fprodcategory=");

                        productcategory = 0;
                        try
                        {
                            productcategory = int.Parse(prodcatg);
                        }
                        catch
                        {
                            productcategory = 0;
                        }


                        String valuationmethod = icomon.Settingvalue(prdname, "fvaluationmethod =");

                        valuationmethd = 0;
                        try
                        {
                            valuationmethd = int.Parse(valuationmethod);
                        }
                        catch
                        {
                            valuationmethd = 0;
                        }



                        String counters = icomon.Settingvalue(prdname, "fcounter=");

                        counter = 0;
                        try
                        {
                            counter = int.Parse(counters);
                        }
                        catch
                        {
                            counter = 0;
                        }

                        String brands = icomon.Settingvalue(prdname, "fbrand=");

                        brand = 0;
                        try
                        {
                            brand = int.Parse(brands);
                        }
                        catch
                        {
                            brand = 0;
                        }

                        String productlocation = icomon.Settingvalue(prdname, "fprodloc=");

                        productloc = 0;
                        try
                        {
                            productloc = int.Parse(productlocation);
                        }
                        catch
                        {
                            productloc = 0;
                        }

                        String medcalcategory = icomon.Settingvalue(prdname, "fmedicalcategory=");

                        medicalcategory = 0;
                        try
                        {
                            medicalcategory = int.Parse(medcalcategory);
                        }
                        catch
                        {
                            medicalcategory = 0;
                        }

                        String fschedules = icomon.Settingvalue(prdname, "fschedule=");

                        schedule = 0;
                        try
                        {
                            schedule = int.Parse(fschedules);
                        }
                        catch
                        {
                            schedule = 0;
                        }


                        String fpharmacology = icomon.Settingvalue(prdname, "fpharmacology=");

                        pharmacology = 0;
                        try
                        {
                            pharmacology = int.Parse(fpharmacology);
                        }
                        catch
                        {
                            pharmacology = 0;
                        }


                        String fformulation = icomon.Settingvalue(prdname, "fformulation=");

                        formulation = 0;
                        try
                        {
                            formulation = int.Parse(fformulation);
                        }
                        catch
                        {
                            formulation = 0;
                        }

                        String fmanufacturer = icomon.Settingvalue(prdname, "fmanufacturer=");

                        manufacturer = 0;
                        try
                        {
                            manufacturer = int.Parse(fformulation);
                        }
                        catch
                        {
                            manufacturer = 0;
                        }


                            String fhsncode = "";
                            try
                            {
                                fhsncode = icomon.GetSavedMasterIdsHSN(ffproductid, "fmasterid", "fl_productmaster", "fHSNCode");
                            }
                            catch
                            {

                            }

                            



                        if (i == 0)
                        {

                            if (accsign == "dr")
                            {
                                debitamount = ((-1) * debitamount);

                                creditamount = ((1) * creditamount);
                            }
                            else if (accsign == "cr")
                            {
                                debitamount = ((1) * debitamount);

                                creditamount = ((-1) * creditamount);
                            }


                            firstrowflags = 0;
                        }
                        else
                        {
                            creditamount = 0;

                            debitamount = 0;

                            firstrowflags = 1;
                        }


                        agent = 0;

                        salesman = 0;

                        tag0 = 0;
                        tag1 = 0;
                        tag2 = 0;
                        tag3 = 0;
                        tag4 = 0;
                        tag5 = 0;
                        tag6 = 0;
                        tag7 = 0;
                        tag8 = 0;
                        tag9 = 0;
                        tag10 = 0;
                        link = 0;
                        link1 = 0;
                        link2 = 0;
                        link3 = 0;
                        link4 = 0;
                        link5 = 0;
                        link6 = 0;
                        link7 = 0;
                        link8 = 0;
                        link9 = 0;

                        customid = 0;
                        screenid = 0;
                        custombid = 0;
                        batchid = 0;

                        finanupdate = 0;
                        if (chk_update_finance.Checked == true)
                        {
                            finanupdate = 1;
                        }
                        else
                        {
                            finanupdate = 0;
                        }

                        finanvupdate = 0;
                        if (chkb_update_stock.Checked == true)
                        {
                            finanvupdate = 1;
                        }
                        else
                        {
                            finanvupdate = 0;
                        }



                        schemeid = 0;

                        serialnoid = 0;

                        reservid = 0;

                        reservflag = 0;


                        makereceipt = 0;
                        if (chkb_make_receipt.Checked == true)
                        {
                            makereceipt = 1;
                        }
                        else
                        {
                            makereceipt = 0;
                        }

                        addition1 = 0;
                        addition2 = 0;
                        addition3 = grosspayrecflg;
                        addition4 = 0;
                        addition5 = 0;

                            
                        addition6 = 0;
                        addition7 = 0;
                        addition8 = 0;
                        addition9 = 0;
                        addition10 = 0;
                        addition11 = 0;
                        addition12 = 0;
                        addition13 = 0;
                        addition14 = 0;
                        addition15 = 0;

                        tax = 0;
                        try
                        {
                            tax = Convert.ToInt32(dgv_salinv.Rows[i].Cells["ftax"].Value.ToString());
                        }
                        catch
                        {
                            tax = 0;
                        }

                        String untname = "";
                        try
                        {
                            untname = dgv_salinv.Rows[i].Cells["funit"].Value.ToString();
                        }
                        catch
                        {
                            untname = "";
                        }

                        
                        String getid = icomon.GetUnitId(untname);

                        unit = 0;
                        try
                        {
                            unit = int.Parse(getid);
                        }
                        catch
                        {
                            unit = 0;
                        }


                        

                        conv = 1;
                        if (unit == 0)
                        {
                            conv = 1;
                        }
                        else
                        {
                            try
                            {
                                conv = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fconv"].Value.ToString());
                            }
                            catch
                            {
                                conv = 1;
                            }
                        }
                        

                        

                        baseunit = 0;
                        try
                        {
                            baseunit = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fbaseunit"].Value.ToString());
                        }
                        catch
                        {
                            baseunit = 0;
                        }

                        qty = 0;
                        try
                        {
                            qty = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fqty"].Value.ToString());
                        }
                        catch
                        {
                            qty = 0;
                        }

                        qty2 = 0;

                        if (inventorysign == "-")
                        {
                            qty2 = ((-1) * (qty));
                        }
                        else if (inventorysign == "+")
                        {
                            qty2 = ((1) * (qty));
                        }

                        

                        postqty = 0;

                        postqty = conv * qty2;

                        freeqty = 0;

                        

                        isinclusivetax = 0;

                        ffrate = 0;

                        try
                        {
                            ffrate = Convert.ToDouble(dgv_salinv.Rows[i].Cells["frate"].Value.ToString());
                        }
                        catch
                        {
                            ffrate = 0;
                        }


                        ffgross = 0;

                        try
                        {
                            ffgross = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fgross"].Value.ToString());
                        }
                        catch
                        {
                            ffgross = 0;
                        }

                        billoff = 0;

                        mrp = 0;
                        try
                        {
                            mrp = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fmrp"].Value.ToString());
                        }
                        catch
                        {
                            mrp = 0;
                        }

                        double stockvalue = 0;

                        int Prodvalmtd = 0;
                        Prodvalmtd = icomon.GetProductValuationMethodId(ffproductid);

                        Double frpostqty = icomon.GetVoucherStockValue(ffproductid, vno, finyid, vouchertype, date, warehouse);


                        int sreturnflg = 0;
                        
                        if (i == 0)
                        {
                            VNBid = icomon.GetVoucherBid(vno, vouchertype, finyid);

                            if (inupflg == 1)
                            {
                                if (lbl_pending.Text == "Suspended")
                                {
                                    VNBid1 = "1";
                                }
                                else if (lbl_pending.Text == "Import")
                                {
                                    VNBid1 = "3";
                                }
                                else
                                {
                                    VNBid1 = "0";
                                }

                                icomon.UpdateSUSpendflag(VNBid, vno, vouchertype, finyid, 2);
                            }

                                //2026
                                
                                DataTable whatsappemaildt = icomon.GetEmailAndWhatsappDataTable(vno, vouchertype, finyid);
                                if (whatsappemaildt.Rows.Count > 0)
                                {
                                    countwhatsapp = int.Parse(whatsappemaildt.Rows[0]["faddition4"].ToString());
                                    countemail = int.Parse(whatsappemaildt.Rows[0]["faddition5"].ToString());

                                    
                                }
                                //2026

                            }

                            //2026
                            addition4 = countwhatsapp;
                            addition5 = countemail;
                            //2026

                            if ((voucherfdflg == 1) || (voucherfdflg == 4) || (voucherfdflg == 9) || (voucherfdflg == 10)) //purchase and opening stock voucher,Purchase Order,Material Receipt Note
                        {


                            try
                            {
                                
                                String formulaminuschk = "";
                                try
                                {
                                    formulaminuschk = fstackformula.Substring(0, 1);
                                }
                                catch
                                {

                                }

                               

                                stockvalue = icomon.GetDgvColumnValuesFormulaSum(dgv_salinv, i, fstackformula, exchanggerate);

                                
                                if (formulaminuschk == "-")
                                {
                                    stockvalue = -(stockvalue);
                                }
                                
                            }
                            catch
                            {
                                stockvalue = 0;
                            }
                        }
                        else if ((voucherfdflg == 3) || (voucherfdflg == 2) || (voucherfdflg == 7) || (voucherfdflg == 8) || (voucherfdflg == 11) || (voucherfdflg == 12) || (voucherfdflg == 13)) //sales return,invoive,purchase return,Sales Order,Delivery Note,Sales Quotation
                        {
                            

                            if (Prodvalmtd == 1)//Weighted Avg 
                            {
                                

                                sreturnflg = 0;

                            }
                            else if ((Prodvalmtd == 2) || (Prodvalmtd == 4))// 2 - Fifo // 4 - Fifo Based On Time 
                            {
                                sreturnflg = 0;
                                if ((voucherfdflg == 3))
                                {
                                    sreturnflg = 0;
                                }
                                else
                                {
                                    sreturnflg = 1;
                                }
                               
                                
                            }
                            else if (Prodvalmtd == 3)//3-Lifo
                            {
                                if ((voucherfdflg == 3))
                                {
                                    
                                    sreturnflg = 0;

                                }
                                else
                                {
                                    sreturnflg = 1;
                                }
                            }
                            else
                            {
                                stockvalue = 0;
                            }
                            
                            

                        }
                        else if ((voucherfdflg == 5) || (voucherfdflg == 6))//Stock excess and stock shortage
                        {

                            sreturnflg = 0;
                        }


                        double avgrate = 0;
                        try
                        {
                            avgrate = 0;
                        }
                        catch
                        {
                            avgrate = 0;
                        }

                        
                        try
                        {
                            link = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink"].Value.ToString());

                        }
                        catch
                        {
                            
                        }

                        try
                        {
                            link1 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink1"].Value.ToString());
                        }
                        catch
                        {

                        }

                        try
                        {
                            link2 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink2"].Value.ToString());
                        }
                        catch
                        {

                        }

                        try
                        {
                            link3 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink3"].Value.ToString());
                        }
                        catch
                        {

                        }

                        try
                        {
                            link4 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink4"].Value.ToString());
                        }
                        catch
                        {

                        }

                        try
                        {
                            link5 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink5"].Value.ToString());
                        }
                        catch
                        {

                        }

                        try
                        {
                            link6 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink6"].Value.ToString());
                        }
                        catch
                        {

                        }

                        try
                        {
                            link7 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink7"].Value.ToString());
                        }
                        catch
                        {

                        }

                        try
                        {
                            link8 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink8"].Value.ToString());
                        }
                        catch
                        {

                        }

                        try
                        {
                            link9 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink9"].Value.ToString());
                        }
                        catch
                        {

                        }

                        if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                        {

                            int temp = 0;

                            temp = customer;

                            customer = account;

                            account = temp;

                            Double tempamt = 0;

                            tempamt = debitamount;

                            debitamount = creditamount;

                            creditamount = tempamt;
                           
                        }

                        //SNOT
                        
                        
                        if (snotflg > 0)
                        {
                            
                            serialnoid = icomon.GetSerialNoTracking();
                        }       
                        //SNOT

                        if ((voucherfdflg == 18) || (voucherfdflg == 19) || (voucherfdflg == 22))
                        {
                            try
                            {
                                debitamount = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fdebitamount"].Value.ToString());
                            }
                            catch
                            {
                                debitamount = 0;
                            }

                            if (Math.Abs(debitamount) > 0)
                            {
                                debitamount = -1 * debitamount;
                            }
                            else
                            {
                                try
                                {
                                    debitamount = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fcreditamount"].Value.ToString());
                                }
                                catch
                                {
                                    debitamount = 0;
                                }

                            }

                                if ((voucherfdflg != 22))
                                {

                                    if (dgvcount > 0)
                                    {
                                        account = dgvdrflg;
                                    }

                                    if (dgvcount == 0)
                                    {
                                        account = dgvcrflg;

                                        dgvcount = dgvcount + 1;
                                    }

                                    
                                }
                                else
                                {
                                    account = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fcreditacc"].Value.ToString());

                                    creditamount = -1 * debitamount;
                                }
                        }

                        savdata = icomon.Insertfl_data(seqid, compid, finyid, vouchertype, vno, date, duedate, customer, account, debitamount, creditamount, shiptoid, acctype, taxpayer, businesstype, state, limit, creddays, ffproductid, firstrowflags, producttype, productcategory, valuationmethd, pricebooid, costcenter, warehouse, paymtterms, counter, brand, agent, productloc, salesman, medicalcategory, schedule, pharmacology, formulation, manufacturer, tag0, tag1, tag2, tag3, tag4, tag5, tag6, tag7, tag8, tag9, tag10, link, link1, link2, link3, link4, link5, link6, link7, link8, link9, billoff, finanupdate, finanvupdate, suspendflag, schemeid, serialnoid, reservid, reservflag, exchanggerate, makereceipt, addition1, addition2, addition3, addition4, addition5, addition6, addition7, addition8, addition9, addition10, addition11, addition12, addition13, addition14, addition15, tax, unit, conv, baseunit, qty, qty2, postqty, freeqty, mrp, isinclusivetax, ffrate, ffgross, customid, screenid, custombid, batchid, savechk, stockvalue, avgrate, bid, maxbid, rid);


                        if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                        {
                            int temp = 0;

                            temp = customer;

                            customer = account;

                            account = temp;

                            
                        }


                        if (savdata > 0)
                        {

                            edtchkflg = 1;


                            if (savids == "")
                            {
                                savids = savdata.ToString();
                            }
                            else
                            {
                                savids = savids + "," + savdata.ToString();
                            }
                            

                            if (i == 0)
                            {
                                refid = savdata;
                                refaccid = customer;
                                refcostid = costcenter;
                            }





                            //SNOT
                            if (snotflg > 0)
                            {
                                String track = "";
                                try
                                {
                                    track = dgv_salinv.Rows[i].Cells["faddition2"].Value.ToString();
                                }
                                catch
                                {
                                    track = "";
                                }

                                
                                String fserialno = icomon.PrintRemoveTextboxSettings(track, "fserialno=", ";");

                                fserialno = fserialno.Replace(@";", string.Empty);

                                fserialno = fserialno.Replace(@"fserialno=", string.Empty);


                                String faliasno = icomon.PrintRemoveTextboxSettings(track, "faliasno=", ";");

                                faliasno = faliasno.Replace(@";", string.Empty);

                                faliasno = faliasno.Replace(@"faliasno=", string.Empty);


                                String ffvoucherno = icomon.PrintRemoveTextboxSettings(track, "fvoucherno=", ";");

                                ffvoucherno = ffvoucherno.Replace(@";", string.Empty);

                                ffvoucherno = ffvoucherno.Replace(@"fvoucherno=", string.Empty);

                                String ffdate = icomon.PrintRemoveTextboxSettings(track, "fdate=", ";");

                                ffdate = ffdate.Replace(@";", string.Empty);

                                ffdate = ffdate.Replace(@"fdate=", string.Empty);

                                String ffvoucherinfo = icomon.PrintRemoveTextboxSettings(track, "fvoucherinfo=", ";");

                                ffvoucherinfo = ffvoucherinfo.Replace(@";", string.Empty);

                                ffvoucherinfo = ffvoucherinfo.Replace(@"fvoucherinfo=", string.Empty);

                                

                                String ffcostid = icomon.PrintRemoveTextboxSettings(track, "fcostid=", ";");

                                ffcostid = ffcostid.Replace(@";", string.Empty);

                                ffcostid = ffcostid.Replace(@"fcostid=", string.Empty);

                                String ffvindex = icomon.PrintRemoveTextboxSettings(track, "fvindex=", ";");

                                ffvindex = ffvindex.Replace(@";", string.Empty);

                                ffvindex = ffvindex.Replace(@"fvindex=", string.Empty);

                               

                                string[] separatorss = { "," };
                                String[] serialno = fserialno.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                                String[] aliasno = faliasno.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                                String[] vouchernoa = ffvoucherno.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                                String[] voucherinfoa = ffvoucherinfo.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                               
                                String[] costida = ffcostid.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                                String[] vindexa = ffvindex.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
                                String[] ffdatea = ffdate.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                int serialnocnt = serialno.Count();

                                for (int sn = 0; sn < serialnocnt; sn++)
                                {
                                    fserialno = serialno[sn];
                                    faliasno = aliasno[sn];

                                    faliasno = faliasno.Replace(@"''", string.Empty);

                                    int fstyle = 1;
                                    if (inventorysign == "+")
                                    {
                                        fstyle = 0;
                                        ffvoucherno = vno;
                                        ffvoucherinfo = customer.ToString();
                                        
                                        ffcostid = costcenter.ToString();
                                        ffvindex = vouchertype.ToString();
                                        ffdate = date;
                                    }
                                    else
                                    {
                                       
                                        ffvoucherno = vouchernoa[sn];
                                        ffvoucherinfo = voucherinfoa[sn];
                                        
                                       
                                        ffcostid = costida[sn];
                                        
                                        ffvindex = vindexa[sn];
                                       
                                        ffdate = ffdatea[sn];
                                       
                                    }

                                    

                                    String chkdup = serialTrack.CheckDuplicateSNOTrack(fserialno, snotgetval.ToString(), fstyle);
                                    
                                    if (inventorysign == "-")
                                    {
                                        if (chkdup != "Y")
                                        {
                                            String chkdup1 = serialTrack.CheckDuplicateSNOTrack1(fserialno, snotgetval.ToString(), 0, ffproductid, warehouse);

                                            if (chkdup1 != "Y")
                                            {
                                                chkdup = "Y";
                                            }
                                            
                                        }
                                    }


                                    if (chkdup == "Y")
                                    {
                                        if (inupflg == 0)
                                        {
                                            icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);

                                            
                                        }
                                        else
                                        {
                                            flgstk1 = 1;

                                            icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                                           
                                        }

                                        serialTrack.DeleteSNOT(snotsave);

                                        threadflg = 1;

                                        MessageBox.Show("Duplicate Found", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                        return;
                                    }
                                    int snotint = serialTrack.InsertAccount(serialnoid, ffproductid, fserialno, faliasno, ffvoucherno, DateTime.Parse(ffdate), ffvoucherinfo, warehouse, int.Parse(ffcostid), qty, fstyle, 1, 1, 1, 1, 1, int.Parse(ffvindex));

                                    if (snotint > 0)
                                    {
                                        if (snotsave == "")
                                        {
                                            snotsave = snotsave + serialnoid;
                                        }
                                        else
                                        {
                                            snotsave = snotsave + "," + serialnoid;
                                        }
                                    }
                                }
                            }
                            //SNOT


                            
                            if ((voucherfdflg == 18) && (voucherfdflg == 22))
                            {

                                int acctye = icomon.GetSavedDeatilsMasterActype(customer, "flview_accountmaster");

                                if ((acctye == 7) || (acctye == 8) || (acctye == 9))
                                {

                                    if ((SaveorSuspendFlag == 0) && (suspendflag == 0))//SaveSuspendFlag = 0 is Save
                                    {
                                        String get_string = dgv_salinv.Rows[i].Cells["faddition1"].Value.ToString();

                                        if (get_string != "")
                                        {
                                            
                                            refvvalue = icomon.PrintRemoveTextboxSettings(get_string, "refvvalue=", ";");



                                            refvvalue = refvvalue.Replace(@";", string.Empty);

                                            refvvalue = refvvalue.Replace(@"refvvalue=", string.Empty);

                                            String newrefflggg = icomon.PrintRemoveTextboxSettings(get_string, "newrefflg=", ";");

                                            newrefflggg = newrefflggg.Replace(@";", string.Empty);

                                            newrefflggg = newrefflggg.Replace(@"newrefflg=", string.Empty);
                                            try
                                            {
                                                newrefflg = int.Parse(newrefflggg);
                                            }
                                            catch
                                            {

                                            }


                                            String onaccrefflggg = icomon.PrintRemoveTextboxSettings(get_string, "onaccrefflg=", ";");

                                            onaccrefflggg = onaccrefflggg.Replace(@";", string.Empty);

                                            onaccrefflggg = onaccrefflggg.Replace(@"onaccrefflg=", string.Empty);

                                            try
                                            {
                                                onaccrefflg = int.Parse(onaccrefflggg);
                                            }
                                            catch
                                            {

                                            }

                                            String dgvamtrefflggg = icomon.PrintRemoveTextboxSettings(get_string, "dgvamtrefflg=", ";");

                                            dgvamtrefflggg = dgvamtrefflggg.Replace(@";", string.Empty);

                                            dgvamtrefflggg = dgvamtrefflggg.Replace(@"dgvamtrefflg=", string.Empty);

                                            try
                                            {
                                                dgvamtrefflg = int.Parse(dgvamtrefflggg);
                                            }
                                            catch
                                            {

                                            }



                                            refformula = icomon.PrintRemoveTextboxSettings(get_string, "refformula=", ";");

                                            refformula = refformula.Replace(@";", string.Empty);

                                            refformula = refformula.Replace(@"refformula=", string.Empty);


                                            refstr = icomon.PrintRemoveTextboxSettings(get_string, "refstr=", ";");

                                            refstr = refstr.Replace(@";", string.Empty);

                                            refstr = refstr.Replace(@"refstr=", string.Empty);


                                            DueDatestr = icomon.PrintRemoveTextboxSettings(get_string, "DueDatestr=", ";");

                                            DueDatestr = DueDatestr.Replace(@";", string.Empty);

                                            DueDatestr = DueDatestr.Replace(@"DueDatestr=", string.Empty);


                                           


                                            string[] separatorss = { "," };
                                            String[] strlistt = refvvalue.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);


                                            String[] refstrrr = refstr.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                                            

                                            int cnt = strlistt.Count();
                                            int refcnt = refstr.Count();


                                            try
                                            {
                                                int pnewfflg = newrefflg;
                                                int ponaccrefflg = onaccrefflg;
                                                int pdgvamtrefflg = dgvamtrefflg;
                                                for (int q = 0; q < cnt; q++)
                                                {

                                                    if (pnewfflg != 0)
                                                    {

                                                        

                                                        pnewfflg = 0;

                                                        continue;

                                                    }
                                                    if (ponaccrefflg != 0)
                                                    {
                                                        

                                                        ponaccrefflg = 0;

                                                        continue;

                                                    }
                                                    if (pdgvamtrefflg != 0)
                                                    {
                                                        long frefs = 0;
                                                        try
                                                        {
                                                            frefs = Convert.ToInt64(refstrrr[q]);
                                                        }
                                                        catch
                                                        {
                                                            frefs = 0;
                                                        }



                                                        Double pamount = Convert.ToDouble(strlistt[i]);

                                                        Double value11 = 0;
                                                        value11 = icomon.GetPendingAmount(frefs, customer, rid);

                                                        try
                                                        {

                                                            value11 = Math.Abs(value11);
                                                        }
                                                        catch
                                                        {
                                                            value11 = 0;
                                                        }



                                                        if (pamount > value11)
                                                        {

                                                            MessageBox.Show("Invalid Bill Adjustment", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                                            
                                                        }

                                                        continue;

                                                    }

                                                }


                                            }
                                            catch
                                            {

                                            }

                                            tdspayrec_str = "";
                                            debamtpayrec_str = "";
                                            refaccid = customer;
                                            refcostid = costcenter;
                                            refid = savdata;
                                            int billajt = billadj.Insertfl_billadjust(refid, refstr, date, refaccid, refcostid, DueDatestr, refvvalue, refformula, newrefflg, onaccrefflg, dgvamtrefflg, tdspayrec_str, debamtpayrec_str, vno, vouchertype, finyid, duedate);

                                            if (billajt <= 0)
                                            {
                                                if (inupflg == 0)
                                                {
                                                    icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                                                }
                                                else
                                                {
                                                    flgstk1 = 1;

                                                    icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert


                                                }

                                                
                                                MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                                return;
                                            }

                                        }
                                    }
                                }
                            }
                            





                            //insert Stock Value 

                            if (SaveorSuspendFlag == 0)
                            {

                                if ((voucherfdflg == 2) || (voucherfdflg == 7) || (voucherfdflg == 8) || (voucherfdflg == 11) || (voucherfdflg == 12) || (voucherfdflg == 13))
                                {
                                    if ((Prodvalmtd == 2) || (Prodvalmtd == 4))// 2 - Fifo // 4 - Fifo Based On Time 
                                    {
                                        
                                        icomon.GetandInsertTransactionFIFOStockValue(ffproductid, date, warehouse, "asc", vno, vouchertype, finyid, savdata);//Stock value and Avg rate insert in fl_data table using FIFO.
                                        
                                    }
                                    else if (Prodvalmtd == 3)//3-Lifo
                                    {
                                        icomon.GetandInsertTransactionLIFOStockValue(ffproductid, date, warehouse, "desc", vno, vouchertype, finyid, savdata, VNBid);//Stock value and Avg rate insert in fl_data table using LIFO.

                                    }

                                    else if (Prodvalmtd == 1)
                                    {
                                        if (inventorysign == "-")
                                        {
                                            stockvalue = (-1 * postqty);


                                        }
                                        else if (inventorysign == "+")
                                        {
                                            stockvalue = postqty;


                                        }
                                        
                                        
                                        icomon.GetStockValueForSalesReturn(ffproductid, date, warehouse, vno, vouchertype, finyid, stockvalue, savdata, VNBid);//Stock value and Avg rate insert in fl_data table.
                                    }
                                }
                                else if ((voucherfdflg == 3))
                                {

                                    if (sreturnflg == 0)
                                    {

                                        if (inventorysign == "-")
                                        {
                                            stockvalue = (-1 * postqty);


                                        }
                                        else if (inventorysign == "+")
                                        {
                                            stockvalue = postqty;


                                        }

                                        icomon.GetStockValueForSalesReturn(ffproductid, date, warehouse, vno, vouchertype, finyid, stockvalue, savdata, VNBid);//Stock value and Avg rate insert in fl_data table.
                                    }
                                }
                                else if ((voucherfdflg == 5) || (voucherfdflg == 6))
                                {

                                    if (sreturnflg == 0)
                                    {

                                        if (inventorysign == "-")
                                        {
                                            stockvalue = (-1 * postqty);


                                        }
                                        else if (inventorysign == "+")
                                        {
                                            stockvalue = postqty;


                                        }

                                        icomon.GetStockValueForSalesReturn(ffproductid, date, warehouse, vno, vouchertype, finyid, stockvalue, savdata, VNBid);//Stock value and Avg rate insert in fl_data table.


                                        icomon.GetStockValueAndInsertRateGross(savdata, stockvalue);//insert rate and gross for excess and shortage voucher in fl_data table.

                                    }
                                }
                            }
                            
                            //insert Stock Value


                            if (voucherfdflg == 13)
                            {
                                int lenbb = icomon.LoadLinkEnable("1", "fenable");
                                if (lenbb != 0)
                                {
                                    if (link == 0)
                                    {
                                        icomon.UpdateSupplyLink(savdata, "");
                                    }
                                }
                                
                            }

                            if (voucherfdflg == 11)
                            {
                                int lenbb = icomon.LoadLinkEnable("2", "fenable");

                                if (lenbb != 0)
                                {
                                    if (link1 == 0)
                                    {
                                        icomon.UpdateSupplyLink(savdata, "1");
                                    }
                                }

                                
                            }

                            if (voucherfdflg == 12)
                            {
                                int lenbb = icomon.LoadLinkEnable("3", "fenable");

                                if (lenbb != 0)
                                {
                                    if (link2 == 0)
                                    {
                                        icomon.UpdateSupplyLink(savdata, "2");
                                    }
                                }

                                
                            }

                            if (voucherfdflg == 9)
                            {
                                int lenbb = icomon.LoadLinkEnable("5", "fenable");

                                if (lenbb != 0)
                                {
                                    if (link3 == 0)
                                    {
                                        icomon.UpdateSupplyLink(savdata, "3");
                                    }
                                }

                                lenbb = icomon.LoadLinkEnable("4", "fenable");

                                if (lenbb != 0)
                                {
                                    if (link3 == 0)
                                    {
                                        icomon.UpdateSupplyLink(savdata, "3");
                                    }
                                }
                            }

                            if (voucherfdflg == 10)
                            {
                                int lenbb = icomon.LoadLinkEnable("6", "fenable");

                                if (lenbb != 0)
                                {
                                    if (link4 == 0)
                                    {
                                        icomon.UpdateSupplyLink(savdata, "4");
                                    }
                                }

                                
                            }


                                //2026
                                if (ewayflg == 1 || einvoiceflg == 1)
                                {
                                    /*try
                                    {

                                        var filteredItems = (list)
                                            .Where(c => c.DGVaddtonet != null && c.DGVaddtonet.Trim().Equals("Yes", StringComparison.OrdinalIgnoreCase))
                                            .ToList();

                                        
                                        string einvoicecolumns = string.Join(",",
                                            filteredItems.Select(c =>
                                            {
                                                object value = dgv_salinv.Rows[i].Cells[c.DGVdbname]?.Value;

                                                if (value == null ||
                                                    value == DBNull.Value ||
                                                    string.IsNullOrWhiteSpace(value?.ToString()))
                                                {
                                                    return "0";
                                                }

                                                if (double.TryParse(value.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double doubleValue))
                                                {
                                                    return doubleValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
                                                }

                                                return "0";
                                            }));

                                        double sum = einvoicecolumns.Split(',')
                                  .Select(s => double.Parse(s, CultureInfo.InvariantCulture))
                                  .Sum();

                                       

                                    }
                                    catch (Exception ex)
                                    {
                                        
                                    }*/

                                    Double ecgst = 0;
                                    var varcgst = list.Find(s => s.DGVdbname == "fcgstval" && s.DGVaddtonet == "Yes");
                                    if (varcgst != null)
                                    {
                                        
                                        try
                                        {
                                            ecgst = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fcgstval"].Value.ToString().Trim());
                                        }
                                        catch
                                        {

                                        }

                                        etotcgst = etotcgst + ecgst;
                                    }
                                    Double esgst = 0;
                                    var varsgst = list.Find(s => s.DGVdbname == "fsgstval" && s.DGVaddtonet == "Yes");
                                    if (varsgst != null)
                                    {
                                        
                                        try
                                        {
                                            esgst = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fsgstval"].Value.ToString().Trim());
                                        }
                                        catch
                                        {
                                            
                                        }

                                        etotsgst = etotsgst + esgst;
                                    }
                                    Double eigst = 0;
                                    var varigst = list.Find(s => s.DGVdbname == "figstval" && s.DGVaddtonet == "Yes");
                                    if (varigst != null)
                                    {
                                        
                                        try
                                        {
                                            eigst = Convert.ToDouble(dgv_salinv.Rows[i].Cells["figstval"].Value.ToString().Trim());
                                        }
                                        catch
                                        {

                                        }

                                        etotigst = etotigst + eigst;
                                    }

                                    Double egross = 0;
                                    var vargross = grosslist.Find(s => s.DGVdbname == "fgross");
                                    if (vargross != null)
                                    {
                                        
                                        try
                                        {
                                            egross = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fgross"].Value.ToString().Trim());
                                        }
                                        catch
                                        {

                                        }

                                        etotgross = etotgross + egross;
                                    }
                                    Double edisval = 0;
                                    var vardisval = list.Find(s => s.DGVdbname == "fdisval" && s.DGVaddtonet == "Yes");
                                    if (vardisval != null)
                                    {

                                        /*try
                                        {
                                            edisval= Convert.ToDouble(dgv_salinv.Rows[i].Cells["fdisval"].Value.ToString().Trim());
                                        }
                                        catch
                                        {

                                        }*/

                                        decimal d;
                                        string txt = Convert.ToString(dgv_salinv.Rows[i].Cells["fdisval"].Value)?.Trim();

                                        if (decimal.TryParse(txt,
                                                System.Globalization.NumberStyles.Any,
                                                System.Globalization.CultureInfo.InvariantCulture,
                                                out d))
                                        {
                                            edisval = (double)Math.Round(Math.Abs(d), 2);
                                        }


                                        etotdisval = etotdisval + edisval;
                                    }


                                    Double etaxable = 0;
                                    try
                                    {
                                        etaxable = Convert.ToDouble(dgv_salinv.Rows[i].Cells["ftaxableval"].Value.ToString().Trim());
                                    }
                                    catch
                                    {

                                    }

                                    etottaxable = etottaxable + etaxable;


                                    

                                    String edesc = "";
                                    try
                                    {
                                        edesc = dgv_salinv.Rows[i].Cells["fdesc"].Value.ToString().Trim();
                                    }
                                    catch
                                    {

                                    }
                                    
                                    
                                    string ehsnCd = fhsncode;
                                    decimal eqty = Convert.ToDecimal(qty);
                                    decimal eunitPrice = Convert.ToDecimal(ffrate);

                                    Double ecgstper = 0;
                                    try
                                    {
                                        ecgstper = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fcgstper"].Value.ToString().Trim());
                                    }
                                    catch
                                    {

                                    }

                                    Double esgstper = 0;
                                    try
                                    {
                                        esgstper = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fsgstper"].Value.ToString().Trim());
                                    }
                                    catch
                                    {

                                    }


                                    Double eigstper = 0;
                                    try
                                    {
                                        eigstper = Convert.ToDouble(dgv_salinv.Rows[i].Cells["figstper"].Value.ToString().Trim());
                                    }
                                    catch
                                    {

                                    }

                                    

                                    String unitfname = "";
                                    try
                                    {
                                        unitfname = icomon.GetSavedMasterIdsHSN(unit, "fmasterid", "fl_unitsmaster", "fname");
                                    }
                                    catch
                                    {

                                    }
                                    String IsServc = "N";
                                    if (producttype == 5)
                                    {
                                        IsServc = "Y";
                                    }

                                    // Add item to JSON array
                                    JObject itemObj = new JObject(
                                        new JProperty("SlNo", eserialNo.ToString()),
                                        new JProperty("PrdDesc", edesc),
                                        new JProperty("IsServc", IsServc),
                                        new JProperty("HsnCd", ehsnCd),
                                        new JProperty("Qty", eqty),
                                        new JProperty("Unit", unitfname),
                                        new JProperty("UnitPrice", eunitPrice.ToString()),
                                        new JProperty("TotAmt", Convert.ToDecimal(egross).ToString()),
                                        new JProperty("Discount", Convert.ToDecimal(edisval).ToString()),
                                        new JProperty("AssAmt", Convert.ToDecimal(etaxable).ToString()),
                                        new JProperty("GstRt", Convert.ToDecimal(ecgstper+ esgstper + eigstper).ToString()),
                                        new JProperty("CgstAmt", Convert.ToDecimal(ecgst).ToString()),
                                        new JProperty("SgstAmt", Convert.ToDecimal(esgst).ToString()),
                                        new JProperty("IgstAmt", Convert.ToDecimal(eigst).ToString()),
                                        new JProperty("TotItemVal", Convert.ToDecimal(etaxable + ecgst + esgst + eigst).ToString())
                                    );

                                    itemListJson.Add(itemObj);
                                    eserialNo++;



                                }

                                //2026





                                perscreendata = "";
                            valscreendata = "";
                                /*
                                //2026//
                                for (int j = 0; j < dgv_salinv.Columns.Count; j++)
                            {
                                String colname = "";
                                Double val = 0;
                                colname = dgv_salinv.Columns[j].Name.ToString();

                                val = 0;
                                try
                                {
                                    val = Convert.ToDouble(dgv_salinv.Rows[i].Cells["" + colname + ""].Value.ToString());
                                }
                                catch
                                {
                                    val = 0;
                                }

                                if (colname == "fdisper")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fdisval")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fdisvalueper")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fdisvalueval")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fpackingper")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fpackingval")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "ffreightper")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "ffrieightval")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }


                                else if (colname == "ftaxableper")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "ftaxableval")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fcgstper")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fcgstval")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fsgstper")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fsgstval")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "figstper")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "figstval")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fcessper")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fcessval")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }

                                else if (colname == "fnettotalper")
                                {
                                    perscreendata = perscreendata + colname + ",";

                                    valscreendata = valscreendata + val.ToString() + ",";

                                    continue;
                                }
                                else if (colname == "fnettotalval")
                                {
                                    perscreendata = perscreendata + colname;

                                    valscreendata = valscreendata + val.ToString();

                                    continue;
                                }


                                else
                                {
                                    String beforetaxper = icomon.SettingValueForFieldType("fbeforetaxper", colname);

                                    if (beforetaxper != "")
                                    {
                                        perscreendata = perscreendata + colname + ",";

                                        valscreendata = valscreendata + val.ToString() + ",";

                                        continue;
                                    }

                                    String beforetaxval = icomon.SettingValueForFieldType("fbeforetaxval", colname);

                                    if (beforetaxval != "")
                                    {
                                        perscreendata = perscreendata + colname + ",";

                                        valscreendata = valscreendata + val.ToString() + ",";

                                        continue;
                                    }





                                    String taxper = icomon.SettingValueForFieldType("ftaxper", colname);

                                    if (taxper != "")
                                    {
                                        perscreendata = perscreendata + colname + ",";

                                        valscreendata = valscreendata + val.ToString() + ",";

                                        continue;
                                    }

                                    String taxval = icomon.SettingValueForFieldType("ftaxval", colname);

                                    if (taxval != "")
                                    {
                                        perscreendata = perscreendata + colname + ",";

                                        valscreendata = valscreendata + val.ToString() + ",";

                                        continue;
                                    }

                                    String aftertaxper = icomon.SettingValueForFieldType("faftertaxper", colname);

                                    if (aftertaxper != "")
                                    {
                                        perscreendata = perscreendata + colname + ",";

                                        valscreendata = valscreendata + val.ToString() + ",";

                                        continue;
                                    }

                                    String aftertaxval = icomon.SettingValueForFieldType("faftertaxval", colname);

                                    if (aftertaxval != "")
                                    {
                                        perscreendata = perscreendata + colname + ",";

                                        valscreendata = valscreendata + val.ToString() + ",";

                                        continue;
                                    }



                                }

                            }

                            //2026//
                            */

                                

                                var columns = dgv_salinv.Columns
                                    .Cast<DataGridViewColumn>()
                                    .Where(c => filterColumns.Contains(c.Name))
                                    .ToList();

                                // Column names
                                perscreendata = string.Join(",",
                                    columns.Select(c => $"[{c.Name}]"));

                                // Values
                                valscreendata = string.Join(",",
                                    columns.Select(c =>
                                    {
                                        object value = dgv_salinv.Rows[i].Cells[c.Index].Value;

                                        if (value == null ||
                                            value == DBNull.Value ||
                                            string.IsNullOrWhiteSpace(value?.ToString()))
                                        {
                                            return "0";
                                        }

                                        if (double.TryParse(value.ToString(), out double doubleValue))
                                        {
                                            return doubleValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
                                        }

                                        return "0";
                                    }));
                                

                                //2026//


                                bool iscreendata = icomon.InsertScreenData(savdata, "fl_screendata", "fscreenid", perscreendata, valscreendata);//insert screendata
                            if (iscreendata == false)
                            {

                                if (inupflg == 0)
                                {
                                    icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                                }
                                else
                                {
                                    if (edtchkflg == 1)
                                    {
                                        flgstk1 = 1;

                                        icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                                        
                                    }
                                }



                                //SNOT
                                serialTrack.DeleteSNOT(snotsave);
                                //SNOT

                                threadflg = 1;

                                return;
                                
                            }

                            extracolname = "";
                            String extracolvalue = "";

                            String extduplcolinst = "";
                            String extduplinstval = "";
                            try
                            {
                                
                                //transactioninfo
                                

                                for (int k = 0; k < 15; k++)
                                {
                                    String fdbname = "";

                                    fdbname = "fextra" + (k + 1) + "";

                                    String cextraname = "";

                                    cextraname = fdbname;

                                    String comma = ",";

                                    if (fdbname == "fextra15")
                                    {
                                        comma = "";
                                    }

                                    extduplcolinst = "" + extduplcolinst + fdbname + comma + "";
                                    extduplinstval = "" + extduplinstval + "''" + comma + "";



                                    DGVExtraInfo element = ExtraListInfo.FirstOrDefault(s => s.dbname == fdbname);
                                    if (element == null)
                                    {
                                        String value = "''";
                                        if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18))
                                        {

                                            //fdbname=fextra1 is decription
                                            if (fdbname == "fextra1")
                                            {

                                                String val = "";
                                                try
                                                {
                                                    val = dgv_salinv.Rows[i].Cells["fdesc"].Value.ToString();
                                                }
                                                catch
                                                {
                                                    val = "";
                                                }

                                                val = icomon.WithApostropheAndComma(val);

                                                value = "'" + val + "'";
                                            }
                                        }
                                        else
                                        {
                                            String val = "";
                                            try
                                            {
                                                val = dgv_salinv.Rows[i].Cells["" + cextraname + ""].Value.ToString();
                                            }
                                            catch
                                            {
                                                val = "";
                                            }

                                            val = icomon.WithApostropheAndComma(val);

                                            value = "'" + val + "'";
                                        }
                                        
                                        extracolname = "" + extracolname + fdbname + comma + "";
                                        extracolvalue = "" + extracolvalue + value + comma + "";
                                    }
                                    else
                                    {
                                        //fdbname=fextra1 is decription
                                        if (cextraname == "fextra1")
                                        {
                                            if ((voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18))
                                            {


                                                cextraname = "fdesc";
                                            }
                                            else
                                            {
                                                cextraname = "fextra1";
                                            }
                                        }
                                        

                                        String ffieldtype = "";

                                        ffieldtype = element.fieldtypes;

                                        if (ffieldtype != "")
                                        {
                                            
                                            

                                            if (ffieldtype == "Text")
                                            {
                                                String val = "";
                                                try
                                                {
                                                    val = dgv_salinv.Rows[i].Cells["" + cextraname + ""].Value.ToString();
                                                }
                                                catch
                                                {
                                                    val = "";
                                                }

                                                String reults = icomon.WithApostropheAndComma(val);

                                                val = "'" + reults + "'";

                                                extracolname = "" + extracolname + fdbname + comma + "";
                                                extracolvalue = "" + extracolvalue + val + comma + "";
                                                

                                                continue;

                                            }
                                            else if (ffieldtype == "Decimal")
                                            {

                                                Double val = 0;
                                                try
                                                {
                                                    val = Convert.ToDouble(dgv_salinv.Rows[i].Cells["" + cextraname + ""].Value.ToString());
                                                }
                                                catch
                                                {
                                                    val = 0;
                                                }

                                                String vals = "";
                                                try
                                                {
                                                    vals = val.ToString();
                                                }
                                                catch
                                                {
                                                    vals = "0";
                                                }

                                                vals = "'" + vals + "'";

                                                extracolname = "" + extracolname + fdbname + comma + "";
                                                extracolvalue = "" + extracolvalue + vals + comma + "";
                                                

                                                continue;
                                            }

                                            else if (ffieldtype == "Number")
                                            {
                                                int val = 0;
                                                try
                                                {
                                                    val = Convert.ToInt32(dgv_salinv.Rows[i].Cells["" + cextraname + ""].Value.ToString());
                                                }
                                                catch
                                                {
                                                    val = 0;
                                                }

                                                String vals = "";
                                                try
                                                {
                                                    vals = val.ToString();
                                                }
                                                catch
                                                {
                                                    vals = "0";
                                                }

                                                vals = "'" + vals + "'";

                                                extracolname = "" + extracolname + fdbname + comma + "";
                                                extracolvalue = "" + extracolvalue + vals + comma + "";
                                                

                                                continue;
                                            }

                                            else if (ffieldtype == "Multiline Text")
                                            {
                                                String val = "";
                                                try
                                                {
                                                    val = dgv_salinv.Rows[i].Cells["" + cextraname + ""].Value.ToString();
                                                }
                                                catch
                                                {
                                                    val = "";
                                                }

                                                
                                                String reults = icomon.WithApostropheAndComma(val);

                                                val = "'" + reults + "'";

                                                

                                                extracolname = "" + extracolname + fdbname + comma + "";
                                                extracolvalue = "" + extracolvalue + val + comma + "";
                                                

                                                continue;
                                            }

                                            else if (ffieldtype == "Date")
                                            {
                                                String val = "";
                                                try
                                                {
                                                    val = dgv_salinv.Rows[i].Cells["" + cextraname + ""].Value.ToString();
                                                }
                                                catch
                                                {
                                                    val = "";
                                                }

                                                String value = "";
                                                if (val != "")
                                                {
                                                    try
                                                    {
                                                        String fyear = val.Substring(6, 4);
                                                        String fmonth = val.Substring(3, 2);
                                                        String fday = val.Substring(0, 2);

                                                        value = fyear + "-" + fmonth + "-" + fday;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }


                                                    
                                                }
                                                else
                                                {
                                                    value = "1950-01-01";
                                                }

                                                String reults = icomon.WithApostropheAndComma(value);

                                                value = "'" + reults + "'";

                                                extracolname = "" + extracolname + fdbname + comma + "";
                                                extracolvalue = "" + extracolvalue + value + comma + "";
                                                

                                                continue;
                                            }

                                            else if (ffieldtype == "Masked Date")
                                            {
                                                String val = "";
                                                try
                                                {
                                                    val = dgv_salinv.Rows[i].Cells["" + cextraname + ""].Value.ToString();
                                                }
                                                catch
                                                {
                                                    val = "";
                                                }

                                                String value = "";
                                                if (val != "")
                                                {
                                                    try
                                                    {
                                                        String fyear = val.Substring(6, 4);
                                                        String fmonth = val.Substring(3, 2);
                                                        String fday = val.Substring(0, 2);

                                                        value = fyear + "-" + fmonth + "-" + fday;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }



                                                }
                                                else
                                                {
                                                    value = "1950-01-01";
                                                }

                                                String reults = icomon.WithApostropheAndComma(value);

                                                value = "'" + reults + "'";

                                                extracolname = "" + extracolname + fdbname + comma + "";
                                                extracolvalue = "" + extracolvalue + value + comma + "";
                                                

                                                continue;

                                            }

                                            else if (ffieldtype == "Combobox")
                                            {
                                                int val = 0;
                                                try
                                                {
                                                    val = Convert.ToInt32(dgv_salinv.Rows[i].Cells["" + cextraname + ""].Value.ToString());
                                                }
                                                catch
                                                {
                                                    val = 0;
                                                }

                                                String vals = "";
                                                try
                                                {
                                                    vals = val.ToString();
                                                }
                                                catch
                                                {
                                                    vals = "0";
                                                }

                                                vals = "'" + vals + "'";

                                                extracolname = "" + extracolname + fdbname + comma + "";
                                                extracolvalue = "" + extracolvalue + vals + comma + "";
                                                

                                                continue;
                                            }

                                        }
                                        else
                                        {
                                            String value = "''";
                                            extracolname = "" + extracolname + fdbname + comma + "";
                                            extracolvalue = "" + extracolvalue + value + comma + "";
                                        }
                                    }
                                }

                            }
                            catch {  }

                            

                            bool iextra = icomon.insertextra(savdata, extratables, extracolname, extracolvalue);
                            if (iextra == false)
                            {
                                if (inupflg == 0)
                                {
                                    icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);

                                }
                                else
                                {
                                    

                                    if (edtchkflg == 1)
                                    {
                                        flgstk1 = 1;

                                        icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                                    }
                                }

                                //SNOT
                                serialTrack.DeleteSNOT(snotsave);
                                //SNOT

                                threadflg = 1;

                                return;

                            }
                            
                            if (rcounts == i)
                            {
                                

                                bool chkheaderpost = false;
                                bool chkscreenfoot = false;
                                bool chkheader = false;
                                if (inupflg == 1)
                                {

                                    isprint = icomon.Checkisprint(savechk);

                                    chkheader = icomon.updateheader(savechk, version, Nofitems, fcurrency, userid, roleid, authorflag1, authorflag2, authorflag3, vouchertype, vno, appr0, appr1, appr2, appr3, appr4, appr5, fffgross, taxable, finvoicetot, fscreeno, isprint, printlayoutno, computername, finyid, customerorderno, dt_custorddate.Value);

                                    if ((chkheader == true))
                                    {
                                        chkheaderpost = icomon.InsertAccountPost(savechk, "fl_headerpost", accpostcolname, accpostvalue, accpostupdate);

                                        if (chkheaderpost == true)
                                        {
                                            chkscreenfoot = icomon.InsertScreenFooter(savechk, "fl_screenfooter", insertper, insertvalue, upfootperval);
                                        }
                                    }

                                    
                                    if ((chkheaderpost == false) || (chkscreenfoot == false) || (chkheader == false))
                                    {
                                        flgstk1 = 1;

                                        icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert


                                        //SNOT
                                        serialTrack.DeleteSNOT(snotsave);
                                        //SNOT

                                        

                                        threadflg = 1;

                                        return;
                                    }
                                }

                                
                            }

                        }
                        else
                        {
                            if (inupflg == 0)
                            {
                                icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);

                                //SNOT
                                serialTrack.DeleteSNOT(snotsave);
                                //SNOT
                            }
                            else
                            {
                                //if (edtchkflg == 1)
                                //{
                                    flgstk1 = 1;

                                    String rbid = "";
                                    if (savids == "")
                                    {
                                        rbid = "0";
                                    }
                                    else
                                    {
                                        rbid = savids;
                                    }

                                    icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, rbid, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                                    //SNOT
                                    serialTrack.DeleteSNOT(snotsave);
                                    //SNOT
                                    
                               // }
                            }

                            

                            

                            threadflg = 1;

                            return;
                        }

                    }
                }


                });

                th.Start();
                
                pnl_loading.Show();
                pictureBox1.Show();

                th.Join(); //Thread completed.

                pnl_loading.Hide();
                pictureBox1.Hide();


                
                if (threadflg == 1)
                {
                    return;
                }
                
                

                compid = 0;


                seqid = 0;

                pricebooid = 0;


                debitamount = 0;
                ffproductid = 0;
                producttype = 0;
                productcategory = 0;
                valuationmethd = 0;
                counter = 0;
                brand = 0;
                productloc = 0;
                medicalcategory = 0;
                schedule = 0;
                pharmacology = 0;
                formulation = 0;
                manufacturer = 0;

                creditamount = 0;

                firstrowflags = 2;


                agent = 0;

                salesman = 0;

                tag0 = 0;
                tag1 = 0;
                tag2 = 0;
                tag3 = 0;
                tag4 = 0;
                tag5 = 0;
                tag6 = 0;
                tag7 = 0;
                tag8 = 0;
                tag9 = 0;
                tag10 = 0;
                link = 0;
                link1 = 0;
                link2 = 0;
                link3 = 0;
                link4 = 0;
                link5 = 0;
                link6 = 0;
                link7 = 0;
                link8 = 0;
                link9 = 0;

                customid = 0;
                screenid = 0;
                custombid = 0;
                batchid = 0;



                schemeid = 0;

                serialnoid = 0;

                reservid = 0;

                reservflag = 0;



                addition1 = 0;
                addition2 = 0;
                addition3 = 0;
                addition4 = 0;
                addition5 = 0;
                addition6 = 0;
                addition7 = 0;
                addition8 = 0;
                addition9 = 0;
                addition10 = 0;
                addition11 = 0;
                addition12 = 0;
                addition13 = 0;
                addition14 = 0;
                addition15 = 0;

                tax = 0;

                unit = 0;

                conv = 0;

                baseunit = 0;

                qty = 0;

                qty2 = 0;

                postqty = 0;

                freeqty = 0;

                isinclusivetax = 0;

                ffrate = 0;

                ffgross = 0;

                billoff = 0;

                mrp = 0;

                bid=0;
                maxbid = 0;
                

                foreach (var item in SaveBodylist)
                {
                    customid = 0;
                    screenid = 0;
                    custombid = 0;
                    batchid = 0;
                    ffrate = 0;

                    

                    String postid = item.DGVaccpost.ToString();
                    String name = item.DGVdbname.ToString();

                    creditamount = item.DGVRowValue;


                    if (creditamount != 0)
                    {
                        if (accsign == "dr")
                        {
                            

                            creditamount = ((1) * creditamount);
                        }
                        else if (accsign == "cr")
                        {
                            

                            creditamount = ((-1) * creditamount);
                        }
                        try
                        {
                            ffrate = creditamount / exchanggerate;
                        }
                        catch
                        {

                        }

                        account = 0;
                        try
                        {
                            account = int.Parse(postid);
                        }
                        catch
                        {
                            account = 0;
                        }

                        if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                        {
                            int temp = 0;

                            temp = customer;

                            customer = account;

                            account = temp;

                            ffrate = 0;
                        }

                        int savedata = icomon.Insertfl_data(seqid, compid, finyid, vouchertype, vno, date, duedate, customer, account, debitamount, creditamount, shiptoid, acctype, taxpayer, businesstype, state, limit, creddays, ffproductid, firstrowflags, producttype, productcategory, valuationmethd, pricebooid, costcenter, warehouse, paymtterms, counter, brand, agent, productloc, salesman, medicalcategory, schedule, pharmacology, formulation, manufacturer, tag0, tag1, tag2, tag3, tag4, tag5, tag6, tag7, tag8, tag9, tag10, link, link1, link2, link3, link4, link5, link6, link7, link8, link9, billoff, finanupdate, finanvupdate, suspendflag, schemeid, serialnoid, reservid, reservflag, exchanggerate, makereceipt, addition1, addition2, addition3, addition4, addition5, addition6, addition7, addition8, addition9, addition10, addition11, addition12, addition13, addition14, addition15, tax, unit, conv, baseunit, qty, qty2, postqty, freeqty, mrp, isinclusivetax, ffrate, ffgross, customid, screenid, custombid, batchid, savechk, 0, 0, bid, maxbid, 0);

                        if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                        {
                            int temp = 0;

                            temp = customer;

                            customer = account;

                            account = temp;

                            ffrate = 0;
                        }


                        if (savedata <= 0)
                        {
                            savids = savids + "," + savedata.ToString();

                            if (inupflg == 0)
                            {
                                icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                            }
                            else
                            {
                                flgstk1 = 1;

                                icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                                
                            }

                           //SNOT
                            serialTrack.DeleteSNOT(snotsave);
                            //SNOT

                            MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            return;
                        }

                       
                    }

                }



                foreach (var item in footerlist)
                {
                    customid = 0;
                    screenid = 0;
                    custombid = 0;
                    batchid = 0;
                    ffrate = 0;
                    

                    String name = "";
                    name = item.Footerdbname.ToString();
                    String id = "";
                    id = item.FooterAccPost.ToString();

                    account = 0;
                    try
                    {
                        account = int.Parse(id);
                    }
                    catch
                    {
                        account = 0;
                    }


                    if ((name != "input12") && (name != "input13") && (name != "input14"))
                    {
                        creditamount = 0;
                        try
                        {
                            creditamount = double.Parse(((Label)pnl_footer.Controls["l" + name + "i"]).Text.ToString());//label
                        }
                        catch
                        {
                            creditamount = 0;
                        }


                        if (creditamount != 0)
                        {

                            if (accsign == "dr")
                            {
                               

                                creditamount = ((1) * creditamount);
                            }
                            else if (accsign == "cr")
                            {
                               

                                creditamount = ((-1) * creditamount);
                            }
                            try
                            {
                                ffrate = creditamount / exchanggerate;
                            }
                            catch
                            {

                            }


                            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                int temp = 0;

                                temp = customer;

                                customer = account;

                                account = temp;

                                ffrate = 0;
                            }

                            int savedata = icomon.Insertfl_data(seqid, compid, finyid, vouchertype, vno, date, duedate, customer, account, debitamount, creditamount, shiptoid, acctype, taxpayer, businesstype, state, limit, creddays, ffproductid, firstrowflags, producttype, productcategory, valuationmethd, pricebooid, costcenter, warehouse, paymtterms, counter, brand, agent, productloc, salesman, medicalcategory, schedule, pharmacology, formulation, manufacturer, tag0, tag1, tag2, tag3, tag4, tag5, tag6, tag7, tag8, tag9, tag10, link, link1, link2, link3, link4, link5, link6, link7, link8, link9, billoff, finanupdate, finanvupdate, suspendflag, schemeid, serialnoid, reservid, reservflag, exchanggerate, makereceipt, addition1, addition2, addition3, addition4, addition5, addition6, addition7, addition8, addition9, addition10, addition11, addition12, addition13, addition14, addition15, tax, unit, conv, baseunit, qty, qty2, postqty, freeqty, mrp, isinclusivetax, ffrate, ffgross, customid, screenid, custombid, batchid, savechk, 0, 0, bid, maxbid, 0);

                            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                int temp = 0;

                                temp = customer;

                                customer = account;

                                account = temp;

                                ffrate = 0;
                            }


                            if (savedata <= 0)
                            {
                                savids = savids + "," + savedata.ToString();

                                if (inupflg == 0)
                                {
                                    icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                                }
                                else
                                {
                                    flgstk1 = 1;

                                    icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                                    
                                }

                                //SNOT
                                serialTrack.DeleteSNOT(snotsave);
                                //SNOT

                                MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                return;
                            }
                            
                        }

                    }
                    else if ((name == "input12"))
                    {
                        creditamount = 0;
                        try
                        {
                            creditamount = double.Parse(lbl_tcsperval.Text);
                        }
                        catch
                        {
                            creditamount = 0;
                        }




                        if (creditamount != 0)
                        {
                            if (accsign == "dr")
                            {
                                

                                creditamount = ((1) * creditamount);
                            }
                            else if (accsign == "cr")
                            {
                                

                                creditamount = ((-1) * creditamount);
                            }
                            try
                            {
                                ffrate = creditamount / exchanggerate;
                            }
                            catch
                            {

                            }

                            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                int temp = 0;

                                temp = customer;

                                customer = account;

                                account = temp;

                                ffrate = 0;
                            }

                            int savedata = icomon.Insertfl_data(seqid, compid, finyid, vouchertype, vno, date, duedate, customer, account, debitamount, creditamount, shiptoid, acctype, taxpayer, businesstype, state, limit, creddays, ffproductid, firstrowflags, producttype, productcategory, valuationmethd, pricebooid, costcenter, warehouse, paymtterms, counter, brand, agent, productloc, salesman, medicalcategory, schedule, pharmacology, formulation, manufacturer, tag0, tag1, tag2, tag3, tag4, tag5, tag6, tag7, tag8, tag9, tag10, link, link1, link2, link3, link4, link5, link6, link7, link8, link9, billoff, finanupdate, finanvupdate, suspendflag, schemeid, serialnoid, reservid, reservflag, exchanggerate, makereceipt, addition1, addition2, addition3, addition4, addition5, addition6, addition7, addition8, addition9, addition10, addition11, addition12, addition13, addition14, addition15, tax, unit, conv, baseunit, qty, qty2, postqty, freeqty, mrp, isinclusivetax, ffrate, ffgross, customid, screenid, custombid, batchid, savechk, 0, 0, bid, maxbid, 0);


                            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                int temp = 0;

                                temp = customer;

                                customer = account;

                                account = temp;

                                ffrate = 0;
                            }


                            if (savedata <= 0)
                            {
                                savids = savids + "," + savedata.ToString();

                                if (inupflg == 0)
                                {
                                    icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                                }
                                else
                                {
                                    flgstk1 = 1;

                                    icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                                    
                                }

                                //SNOT
                                serialTrack.DeleteSNOT(snotsave);
                                //SNOT
                                
                                MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                return;
                            }
                        }
                    }
                    else if ((name == "input13"))
                    {
                        creditamount = 0;
                        try
                        {
                            creditamount = double.Parse(lbl_overalldisperval.Text);
                        }
                        catch
                        {
                            creditamount = 0;
                        }


                        if (creditamount != 0)
                        {
                            if (accsign == "dr")
                            {
                                

                                creditamount = ((1) * creditamount);
                            }
                            else if (accsign == "cr")
                            {
                                

                                creditamount = ((-1) * creditamount);
                            }
                            try
                            {
                                ffrate = creditamount / exchanggerate;
                            }
                            catch
                            {

                            }

                            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                int temp = 0;

                                temp = customer;

                                customer = account;

                                account = temp;

                                ffrate = 0;
                            }

                            int savedata = icomon.Insertfl_data(seqid, compid, finyid, vouchertype, vno, date, duedate, customer, account, debitamount, creditamount, shiptoid, acctype, taxpayer, businesstype, state, limit, creddays, ffproductid, firstrowflags, producttype, productcategory, valuationmethd, pricebooid, costcenter, warehouse, paymtterms, counter, brand, agent, productloc, salesman, medicalcategory, schedule, pharmacology, formulation, manufacturer, tag0, tag1, tag2, tag3, tag4, tag5, tag6, tag7, tag8, tag9, tag10, link, link1, link2, link3, link4, link5, link6, link7, link8, link9, billoff, finanupdate, finanvupdate, suspendflag, schemeid, serialnoid, reservid, reservflag, exchanggerate, makereceipt, addition1, addition2, addition3, addition4, addition5, addition6, addition7, addition8, addition9, addition10, addition11, addition12, addition13, addition14, addition15, tax, unit, conv, baseunit, qty, qty2, postqty, freeqty, mrp, isinclusivetax, ffrate, ffgross, customid, screenid, custombid, batchid, savechk, 0, 0, bid, maxbid, 0);


                            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                int temp = 0;

                                temp = customer;

                                customer = account;

                                account = temp;

                                ffrate = 0;
                            }


                            if (savedata <= 0)
                            {
                                savids = savids + "," + savedata.ToString();

                                if (inupflg == 0)
                                {
                                    icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                                }
                                else
                                {
                                    flgstk1 = 1;

                                    icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                                    
                                }

                                //SNOT
                                serialTrack.DeleteSNOT(snotsave);
                                //SNOT

                                MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                return;
                            }
                            
                        }
                    }
                    else if ((name == "input14"))
                    {
                        creditamount = 0;
                        try
                        {
                            creditamount = double.Parse(lbl_overallfreightperval.Text);
                        }
                        catch
                        {
                            creditamount = 0;
                        }



                        if (creditamount != 0)
                        {
                            if (accsign == "dr")
                            {
                                

                                creditamount = ((1) * creditamount);
                            }
                            else if (accsign == "cr")
                            {
                               

                                creditamount = ((-1) * creditamount);
                            }
                            try
                            {
                                ffrate = creditamount / exchanggerate;
                            }
                            catch
                            {

                            }


                            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                int temp = 0;

                                temp = customer;

                                customer = account;

                                account = temp;

                                ffrate = 0;
                            }


                            int savedata = icomon.Insertfl_data(seqid, compid, finyid, vouchertype, vno, date, duedate, customer, account, debitamount, creditamount, shiptoid, acctype, taxpayer, businesstype, state, limit, creddays, ffproductid, firstrowflags, producttype, productcategory, valuationmethd, pricebooid, costcenter, warehouse, paymtterms, counter, brand, agent, productloc, salesman, medicalcategory, schedule, pharmacology, formulation, manufacturer, tag0, tag1, tag2, tag3, tag4, tag5, tag6, tag7, tag8, tag9, tag10, link, link1, link2, link3, link4, link5, link6, link7, link8, link9, billoff, finanupdate, finanvupdate, suspendflag, schemeid, serialnoid, reservid, reservflag, exchanggerate, makereceipt, addition1, addition2, addition3, addition4, addition5, addition6, addition7, addition8, addition9, addition10, addition11, addition12, addition13, addition14, addition15, tax, unit, conv, baseunit, qty, qty2, postqty, freeqty, mrp, isinclusivetax, ffrate, ffgross, customid, screenid, custombid, batchid, savechk, 0, 0, bid, maxbid, 0);

                            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                            {
                                int temp = 0;

                                temp = customer;

                                customer = account;

                                account = temp;

                                ffrate = 0;
                            }


                            if (savedata <= 0)
                            {
                               
                                savids = savids + "," + savedata.ToString();

                                if (inupflg == 0)
                                {
                                    icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                                }
                                else
                                {
                                    flgstk1 = 1;

                                    icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                                    
                                }

                                //SNOT
                                serialTrack.DeleteSNOT(snotsave);
                                //SNOT

                                MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                return;
                            }
                           
                        }
                    }
                }

                if (saveroff != 0)
                {

                    if (savefroundoffaccpost == 0)
                    {
                        account = 0;
                        try
                        {
                            account = Convert.ToInt32(dgv_salinv.Rows[0].Cells["fcreditacc"].Value.ToString());
                        }
                        catch
                        {
                            account = 0;
                        }
                    }
                    else
                    {
                        account = 0;
                        try
                        {
                            account = savefroundoffaccpost;
                        }
                        catch
                        {
                            account = 0;
                        }
                    }

                    customid = 0;
                    screenid = 0;
                    custombid = 0;
                    batchid = 0;
                    ffrate = 0;
                    creditamount = 0;
                    
                    creditamount = saveroff;
                    

                        if (accsign == "dr")
                        {
                           

                            creditamount = ((1) * creditamount);
                        }
                        else if (accsign == "cr")
                        {
                           

                            creditamount = ((-1) * creditamount);
                        }
                       
                    try
                    {
                        ffrate = creditamount / exchanggerate;
                    }
                    catch
                    {

                    }


                    if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                    {
                        int temp = 0;

                        temp = customer;

                        customer = account;

                        account = temp;

                        ffrate = 0;
                    }

                    int savedata = icomon.Insertfl_data(seqid, compid, finyid, vouchertype, vno, date, duedate, customer, account, debitamount, creditamount, shiptoid, acctype, taxpayer, businesstype, state, limit, creddays, ffproductid, firstrowflags, producttype, productcategory, valuationmethd, pricebooid, costcenter, warehouse, paymtterms, counter, brand, agent, productloc, salesman, medicalcategory, schedule, pharmacology, formulation, manufacturer, tag0, tag1, tag2, tag3, tag4, tag5, tag6, tag7, tag8, tag9, tag10, link, link1, link2, link3, link4, link5, link6, link7, link8, link9, billoff, finanupdate, finanvupdate, suspendflag, schemeid, serialnoid, reservid, reservflag, exchanggerate, makereceipt, addition1, addition2, addition3, addition4, addition5, addition6, addition7, addition8, addition9, addition10, addition11, addition12, addition13, addition14, addition15, tax, unit, conv, baseunit, qty, qty2, postqty, freeqty, mrp, isinclusivetax, ffrate, ffgross, customid, screenid, custombid, batchid, savechk, 0, 0, bid, maxbid, 0);

                    if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
                    {
                        int temp = 0;

                        temp = customer;

                        customer = account;

                        account = temp;

                        ffrate = 0;
                    }

                    if (savedata <= 0)
                    {
                        savids = savids + "," + savedata.ToString();

                        if (inupflg == 0)
                        {
                            icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                        }
                        else
                        {
                            flgstk1 = 1;

                            icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                            
                        }

                        //SNOT
                        serialTrack.DeleteSNOT(snotsave);
                        //SNOT
                       
                        MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }
                    
                }

                

                    if (savdata > 0) 
                    {
                        if (SaveorSuspendFlag == 0)
                        {

                            if (billwiseflag == 1)
                            {

                                int billajt = billadj.Insertfl_billadjust(refid, refstr, date, refaccid, refcostid, DueDatestr, refvvalue, refformula, newrefflg, onaccrefflg, dgvamtrefflg, tdspayrec_str, debamtpayrec_str, vno, vouchertype, finyid, duedate);

                                if (billajt <= 0)
                                {
                                    if (inupflg == 0)
                                    {
                                        icomon.DeleteUnsavedVoucher(savechk, vno, vouchertype, finyid, customtable, extratables);
                                    }
                                    else
                                    {
                                        flgstk1 = 1;

                                        icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", savids, vouchertype, vno, finyid, 0, savids, flgstk1, VNBid, int.Parse(VNBid1));//delete new insert

                                        
                                    }

                                    //SNOT
                                    serialTrack.DeleteSNOT(snotsave);
                                    //SNOT

                                    MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                    return;
                                }
                            }

                            flgstk1 = 0;

                            if (voucherfdflg == 18)
                            {
                                String ridbid = "";
                                if ((VNBid == "") || (VNBid == null))
                                {
                                    ridbid = "0";
                                }
                                else
                                {
                                    ridbid = VNBid;
                                }
                                icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", VNBid, vouchertype, vno, finyid, maxbid, ridbid, flgstk1, savids, 0);//delete old bid
                            }
                            else
                            {
                                icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", VNBid, vouchertype, vno, finyid, maxbid, rid.ToString(), flgstk1, savids, 0);//delete old bid
                            }

                           //SNOT
                            serialTrack.DeleteSNOT(snotgetval);
                            //SNOT

                            if ((continrflg == 0) || (continrflg == 2))
                            {
                            //2026
                            if (einvoiceflg == 1)
                            {
                                

                                String EinvoiceCancel_Dt = "";
                                try
                                {
                                    EinvoiceCancel_Dt = icomon.changeDate1(transportTabBuilder.Dtp_EinvoiceCancel_Dt);

                                }
                                catch
                                {

                                }

                               



                                PeriOneEInvoiceService service =
                                         new PeriOneEInvoiceService();

                                string irn = "";

                                string einvdate = dt_invoice_date.Value.Date.ToString("dd'/'MM'/'yyyy");


                                if (ewinvsavflg != 0)
                                {
                                    
                                    try
                                    {
                                        if (transportTabBuilder.txt_IRN_Number.Text.Trim() == "")
                                        {
                                            Decimal erndoff = 0;
                                            try
                                            {
                                                erndoff = Convert.ToDecimal(txt_roff.Text.Trim());
                                            }
                                            catch
                                            {
                                                erndoff = 0;
                                            }

                                            

                                            string irnResponse = service.TestEInvoiceFlow(vno, einvdate, itemListJson, Convert.ToDecimal(etottaxable), Convert.ToDecimal(etotigst), Convert.ToDecimal(etotcgst + etotsgst + etotigst + etottaxable), SellerDtlsgst, SellerDtlsname, SellerDtlsaddress, SellerDtlslocation, SellerDtlspin, SellerDtlsstcd, BuyerDtlsGstin, BuyerDtlsLglNm, BuyerDtlsAddr1, BuyerDtlsLoc, BuyerDtlsPin, BuyerDtlsPos, BuyerDtlsStcd, ShipDtlsGstin, ShipDtlsLglNm, ShipDtlsTrdNm, ShipDtlsAddr1, ShipDtlsAddr2, ShipDtlsLoc, ShipDtlsPin, ShipDtlsStcd, Convert.ToDecimal(etotcgst), Convert.ToDecimal(etotsgst), eexportflg, expDtls, erndoff);

                                            JObject json = JObject.Parse(irnResponse);

                                            if (json["status_cd"]?.ToString() == "1")
                                            {
                                                var data = json["data"];

                                                irn = data["Irn"]?.ToString();
                                                long ackNo = data["AckNo"]?.Value<long>() ?? 0;
                                                string ackDt = data["AckDt"]?.ToString();
                                                string qrCodeJwt = data["SignedQRCode"]?.ToString();

                                                // TODO: Save irn, ackNo, ackDt, and qrCodeJwt to your database table

                                                //MessageBox.Show($"IRN Generated Successfully!\nIRN: {irn}", "Success");

                                                transportTabBuilder.txt_IRN_Number.Text = irn;
                                                transportTabBuilder.txt_Ack_No.Text = ackNo.ToString();
                                                if (DateTime.TryParse(ackDt, out DateTime ackDate))
                                                {
                                                    transportTabBuilder.Dtp_Ack_Date.Value = ackDate;

                                                    
                                                }
                                                transportTabBuilder.txt_QRSigned_Code.Text = qrCodeJwt;


                                                if (ewinvsavflg != 1)
                                                {
                                                    EwayBillFunc(transportTabBuilder.txt_IRN_Number.Text.Trim());

                                                }


                                            }

                                            else
                                            {
                                                string errorMessage = json["status_desc"]?.ToString();

                                                // If status_desc is an array of error objects, format them cleanly
                                                if (json["status_desc"] is JArray errorArray)
                                                {
                                                    StringBuilder sb = new StringBuilder();
                                                    foreach (var err in errorArray)
                                                    {
                                                        string code = err["ErrorCode"]?.ToString();
                                                        string msg = err["ErrorMessage"]?.ToString();
                                                        sb.AppendLine($"• [{code}] {msg}");
                                                    }
                                                    errorMessage = sb.ToString();
                                                }

                                                MessageBox.Show(
                                                    $"IRN Generation Failed:\n\n{errorMessage}",
                                                    "Error",
                                                    MessageBoxButtons.OK,
                                                    MessageBoxIcon.Error
                                                );




                                            }
                                        }
                                        else
                                        {
                                            if (ewinvsavflg != 1)
                                            {
                                                EwayBillFunc(transportTabBuilder.txt_IRN_Number.Text.Trim());

                                            }
                                        }


                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show(
                                            ex.Message,
                                            "Error",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                                    }
                                    finally
                                    {

                                    }
                                }

                                String Ack_Date = "";
                                try
                                {
                                    Ack_Date = icomon.changeDate(transportTabBuilder.Dtp_Ack_Date);

                                }
                                catch
                                {

                                }

                                icomon.SaveOrUpdateEInvoice(savechk, transportTabBuilder.cmb_einvtransType.SelectedIndex, transportTabBuilder.txt_IRN_Number.Text.Trim(), transportTabBuilder.txt_Ack_No.Text.Trim(), Ack_Date, transportTabBuilder.txt_QRSigned_Code.Text.Trim(), EinvoiceCancel_Dt, transportTabBuilder.cmb_Einvoice_Reason.SelectedIndex, transportTabBuilder.txt_despatchname.Text.Trim(), transportTabBuilder.txt_despatchaddress1.Text.Trim(), transportTabBuilder.txt_despatchaddress2.Text.Trim(), int.Parse(transportTabBuilder.cmb_despatchcity.SelectedValue.ToString()), transportTabBuilder.txt_despatchpin.Text.Trim(), int.Parse(transportTabBuilder.cmb_despatchstate.SelectedValue.ToString()), transportTabBuilder.txt_QR_Code.Text.Trim());
                            }

                            if (ewayflg == 1)
                            {
                                String dumval = "0";
                                try
                                {
                                    if (transportTabBuilder.txt_Distance.Text.Trim() == "")
                                    {
                                        transportTabBuilder.txt_Distance.Text = "0";
                                    }
                                    if (transportTabBuilder.txt_Remaingdistance.Text.Trim() == "")
                                    {
                                        transportTabBuilder.txt_Remaingdistance.Text = "0";
                                    }

                                    icomon.SaveOrUpdateEWayBill(savechk, int.Parse(transportTabBuilder.cmb_TransportMode.SelectedIndex.ToString()), int.Parse(transportTabBuilder.cmb_eTransType.SelectedIndex.ToString()), int.Parse(transportTabBuilder.cmb_subType.SelectedIndex.ToString()), int.Parse(transportTabBuilder.cmb_SubSupplyType.SelectedIndex.ToString()), int.Parse(transportTabBuilder.cmb_Doctype.SelectedIndex.ToString()), int.Parse(transportTabBuilder.cmb_ewbcanrea.SelectedIndex.ToString()), Double.Parse(transportTabBuilder.txt_Distance.Text.Trim()), Double.Parse(transportTabBuilder.txt_Remaingdistance.Text.Trim()),Double.Parse(dumval), Double.Parse(dumval), Double.Parse(dumval), Double.Parse(dumval), Double.Parse(dumval), transportTabBuilder.txt_TransporterId.Text.Trim(), transportTabBuilder.txt_TransDocNo.Text.Trim(), transportTabBuilder.txt_VehicleNo.Text.Trim(), transportTabBuilder.txt_ewaybillno.Text.Trim(), transportTabBuilder.txt_EWB_Validupto.Text.Trim(), "", transportTabBuilder.txt_TripSheetNo.Text.Trim(), "", "", "", "", "", 0, 0, 0, 0, 0, transportTabBuilder.Dtp_TransDocDate, transportTabBuilder.Dtp_EWB_Gendt, transportTabBuilder.Dtp_EWBCancel_dt, transportTabBuilder.Dtp_EWBReject_dt, transportTabBuilder.Dtp_TripSheet_Date, transportTabBuilder.txt_Transporterame.Text.Trim());
                                }
                                catch(Exception ex)
                                {
                                    MessageBox.Show(ex.ToString());
                                }

                                
                            }

                            if (eexportflg == 1)
                            {
                                String dumval = "0";
                                try
                                {


                                    icomon.SaveOrUpdateEexport(savechk, Double.Parse(dumval), Double.Parse(dumval), Double.Parse(dumval), Double.Parse(dumval), Double.Parse(dumval), transportTabBuilder.txt_Port_Code.Text.Trim(), transportTabBuilder.txt_Shipping_BillNo.Text.Trim(), transportTabBuilder.txt_Port_of_Loading.Text.Trim(), transportTabBuilder.txt_Destination.Text.Trim(), transportTabBuilder.txt_Mode_of_Shipment.Text.Trim(), "", "", "", "", "", 0, 0, 0, 0, 0, transportTabBuilder.Dtp_Shipping_BillDate, int.Parse(transportTabBuilder.cmb_claimrefund.SelectedIndex.ToString()), int.Parse(transportTabBuilder.cmb_exporttype.SelectedIndex.ToString()));
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                            //2026

                                mfrm.StartPosition = FormStartPosition.CenterScreen;
                                mfrm.ShowDialog();

                                voufail = 0;
                            }
                            else
                            {
                                String getprefix = icomon.GetMaxPrefix(txt_Invoice_No.Text.Trim());
                                String like = "";
                                if (getprefix == "")
                                {
                                    getprefix = "%[^0-9a-zA-Z $@$.$-$''''$,]";
                                    like = "not like";
                                }
                                else
                                {

                                    like = "like";
                                }

                                String MaxVoucherno = icomon.GetPrefixMaxno(vouchertype, finyid, getprefix, like);

                                MaxVoucherno = icomon.ToUpperCharacter(MaxVoucherno);

                                String txtvoucherno = icomon.ToUpperCharacter(txt_Invoice_No.Text.Trim());

                                if (MaxVoucherno == txtvoucherno)
                                {
                                    mfrmrs.StartPosition = FormStartPosition.CenterScreen;
                                    mfrmrs.ShowDialog();

                                    voufail = 0;

                                }
                            }

                            printsetflg = 0;



                        }
                        else if (SaveorSuspendFlag == 1)
                        {
                            flgstk1 = 0;


                            if (voucherfdflg == 18)
                            {
                                String ridbid = "";
                                if ((VNBid == "") || (VNBid == null))
                                {
                                    ridbid = "0";
                                }
                                else
                                {
                                    ridbid = VNBid;
                                }
                                icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", VNBid, vouchertype, vno, finyid, maxbid, ridbid, flgstk1, savids, 0);//delete old bid
                            }
                            else
                            {
                                icomon.DeleteBidAndInsertUpdateStock(extratables, "feid", VNBid, vouchertype, vno, finyid, maxbid, rid.ToString(), flgstk1, savids, 0);//delete old bid
                            }

                            //SNOT
                            serialTrack.DeleteSNOT(snotgetval);
                            //SNOT
                            
                            if ((continrflg == 0) || (continrflg == 2))
                            {

                                if ((einvoiceflg == 1) || (ewayflg == 1))
                                {
                                   cancelewayandirn();
                                }
                           
                                
                                Suspfrm.StartPosition = FormStartPosition.CenterScreen;
                                Suspfrm.ShowDialog();

                                voufail = 0;
                            }
                            else
                            {
                                String getprefix = icomon.GetMaxPrefix(txt_Invoice_No.Text.Trim());
                                String like = "";
                                if (getprefix == "")
                                {
                                    getprefix = "%[^0-9a-zA-Z $@$.$-$''''$,]";
                                    like = "not like";
                                }
                                else
                                {

                                    like = "like";
                                }

                                String MaxVoucherno = icomon.GetPrefixMaxno(vouchertype, finyid, getprefix, like);

                                MaxVoucherno = icomon.ToUpperCharacter(MaxVoucherno);

                                String txtvoucherno = icomon.ToUpperCharacter(txt_Invoice_No.Text.Trim());

                                if (MaxVoucherno == txtvoucherno)
                                {
                                    mfrmrs.StartPosition = FormStartPosition.CenterScreen;
                                    mfrmrs.ShowDialog();

                                    voufail = 0;
                                }
                            }
                        }


                        uroweditflag = 0;

                        TabControlOriginalPosition();

                        loadingflag = 0;

                        if (prevnextflag == 1)
                        {
                            btn_next.PerformClick();
                        }
                        else
                        {
                            clear();
                        }



                        return;
                    }
                    

                

                

            }

            else
            {

                MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
                
            }
        }


        public void TabControlOriginalPosition()
        {
            
            HeaderTab();
            BodyTab();
               
        }


        public void EwayBillFunc(String irn)
        {

            PeriOneEInvoiceService service =
                                         new PeriOneEInvoiceService();

            service.Authenticate();

            service.GetGstinDetails();

            if (transportTabBuilder.txt_Remaingdistance.Text.Trim() == "")
            {
                transportTabBuilder.txt_Remaingdistance.Text = "0";
            }

            int transpflag = 0;
            if ((transportTabBuilder.txt_TransporterId.Text.Trim() == "") && (transportTabBuilder.txt_TransDocNo.Text.Trim() == ""))
            {
                transpflag = 1;
            }

            string ewayBillResponse = service.GenerateEwayBill(irn, transportTabBuilder.txt_Distance.Text.Trim(), transportTabBuilder.cmb_TransportMode.SelectedIndex.ToString(), transportTabBuilder.txt_TransporterId.Text.Trim(), transportTabBuilder.txt_Transporterame.Text.Trim(), transportTabBuilder.txt_TransDocNo.Text.Trim(), transportTabBuilder.Dtp_TransDocDate.Value.Date.ToString("dd'/'MM'/'yyyy"), transportTabBuilder.txt_VehicleNo.Text.Trim(), transpflag);

            JObject jsonbill = JObject.Parse(ewayBillResponse);

            if (jsonbill["status_cd"]?.ToString() == "1")
            {
                var databill = jsonbill["data"];

                String ewaybillno = databill["EwbNo"]?.ToString();
                //long ackNo = databill["AckNo"]?.Value<long>() ?? 0;
                string ewaybilldate = databill["EwbDt"]?.ToString();
                string EwbValidTill = databill["EwbValidTill"]?.ToString();


                transportTabBuilder.txt_ewaybillno.Text = ewaybillno;

                if (DateTime.TryParse(ewaybilldate, out DateTime billDate))
                {
                    transportTabBuilder.Dtp_EWB_Gendt.Value = billDate;


                }

                DateTime dt = DateTime.Parse(EwbValidTill);

                
                transportTabBuilder.txt_EWB_Validupto.Text = dt.ToString("dd'/'MM'/'yyyy hh:mm:ss");
            }
            else
            {
                string errorMessage = jsonbill["status_desc"]?.ToString();

                // If status_desc is an array of error objects, format them cleanly
                if (jsonbill["status_desc"] is JArray errorArray)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (var err in errorArray)
                    {
                        string code = err["ErrorCode"]?.ToString();
                        string msg = err["ErrorMessage"]?.ToString();
                        sb.AppendLine($"• [{code}] {msg}");
                    }
                    errorMessage = sb.ToString();
                }

                MessageBox.Show(
                    $"EwayBill Generation Failed:\n\n{errorMessage}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

            }
        }


        public void cancelewayandirn()
        {
            if (transportTabBuilder.txt_ewaybillno.Text.Trim() != "")
            {
                PeriOneEInvoiceService service =
                     new PeriOneEInvoiceService();

                service.Authenticate();
                service.GetGstinDetails();
                String ewayresult = service.CancelEwayBill(transportTabBuilder.txt_ewaybillno.Text.Trim(), "1", "Order cancelled");
                MessageBox.Show(ewayresult);
                JObject jsonbill = JObject.Parse(ewayresult);
                if (jsonbill["status_cd"]?.ToString() == "1")
                {
                    var databill = jsonbill["data"];

                    String ewaybillno = databill["EwbNo"]?.ToString();
                    //long ackNo = databill["AckNo"]?.Value<long>() ?? 0;
                    string ewaybilldate = databill["EwbDt"]?.ToString();
                    string EwbValidTill = databill["EwbValidTill"]?.ToString();


                    /*transportTabBuilder.txt_ewaybillno.Text = ewaybillno;

                    if (DateTime.TryParse(ewaybilldate, out DateTime billDate))
                    {
                        transportTabBuilder.Dtp_EWB_Gendt.Value = billDate;


                    }

                    DateTime dt = DateTime.Parse(EwbValidTill);


                    transportTabBuilder.txt_EWB_Validupto.Text = dt.ToString("dd'/'MM'/'yyyy hh:mm:ss");*/
                }
            }
            if (transportTabBuilder.txt_IRN_Number.Text.Trim() != "")
            {
                PeriOneEInvoiceService service =
                     new PeriOneEInvoiceService();

                service.Authenticate();
                service.GetGstinDetails();
                String result = service.CancelIrn(transportTabBuilder.txt_IRN_Number.Text.Trim(), "2", "Wrong data entered in application");

                MessageBox.Show($"{result}");

            }
        }


        public void HeaderTab()
        {
            int numberOfPages = 0;
            numberOfPages = tabControl_header.TabPages.Count;

            int currenttabpages = tabControl_header.SelectedIndex;
            if (currenttabpages > 0)
            {
                tabControl_header.SelectedTab = tabControl_header.TabPages[0];

                tabControl_header.TabPages[0].Focus();

            }
        }

        public void BodyTab()
        {
            int numberOfPages = 0;
            numberOfPages = tabControl_Body.TabPages.Count;

            int bodycurrenttabpages = tabControl_Body.SelectedIndex;
            if (bodycurrenttabpages > 0)
            {
                tabControl_Body.SelectedTab = tabControl_Body.TabPages[0];

                tabControl_Body.TabPages[0].Focus();

            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            
            picloadflg = false;
            
           
            

            try
            {
                this.dgv_salinv.ClearSelection();
                this.dgv_salinv.CurrentCell = null;
            }
            catch
            {

            }
            
            try
            {

                if (loadingflag == 1)
                {
                    if (Editflg == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this " + lab_invoice_no.Text + ".", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                else if (loadingflag == 0)
                {
                    if (saveflg == 0)
                    {
                        MessageBox.Show("You dont have rights to save this " + lab_invoice_no.Text + ".", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                else if (loadingflag == 2) 
                {
                    if (saveflg == 0)
                    {
                        MessageBox.Show("You dont have rights to save this " + lab_invoice_no.Text + ".", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                //continue insert voucher
                if (continrflg == 1)
                {
                    if (loadingflag == 0)
                    {
                        if (txt_Invoice_No.Text.Trim() != "")
                        {
                            MessageBox.Show("New save is not allowed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                    }
                }
                //continue insert voucher

                if (accountflag == 0)
                {
                    //sales account validation

                    if ((voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6)) //voucherfdflg != 1
                    {
                        if (cmb_sales_ac.SelectedIndex <= 0)
                        {
                            MessageBox.Show("Please Select Values " + lab_sales_ac.Text + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            cmb_sales_ac.Focus();
                            return;
                        }
                    }
                    
                }

                if (custmerflag == 0)
                {
                    //customer validation
                    if ((voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6)) //voucherfdflg != 1
                    {
                        if (cmb_customer.SelectedIndex <= 0)
                        {
                            MessageBox.Show("Please Select Values " + lab_customer.Text + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            cmb_customer.Focus();
                            return;
                        }
                    }
                    
                }

                if (chkb_add_shipping.Checked == true)
                {
                    if ((voucherfdflg != 1) && (voucherfdflg != 7) && (voucherfdflg != 8) && (voucherfdflg != 9)  && (voucherfdflg != 13) && (voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6) && (voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18) && (voucherfdflg != 19)) 
                    {
                        if (cmb_shipto.SelectedIndex <= 0)
                        {
                            MessageBox.Show("Please select shipto", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            cmb_shipto.Focus();
                            return;
                        }
                    }
                }


                int currency = 0;
                try
                {
                    currency = int.Parse(cmb_currency.SelectedValue.ToString());
                }
                catch
                {
                    currency = 0;
                }

                if ((voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6))
                {
                    if (currency <= 0)
                    {
                        MessageBox.Show("Please Select currency", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmb_currency.Focus();
                        return;
                    }
                }



                if (voucherfdflg == 1)
                {
                    if (custmerflag == 0)
                    {
                        if (txt_customer_order_no.Text == "")
                        {
                            MessageBox.Show("Enter Bill No", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txt_customer_order_no.Focus();
                            return;
                        }
                    }
                }


                suspendflag = 0;
                
                SaveorSuspendFlag = 0;
                
                if (loadingflag == 1)
                {
                    
                    if (lbl_pending.Text == "Suspended")
                    {
                        if (continrflg == 1)
                        {
                            suspendflag = 1;

                            SaveorSuspendFlag = 1;
                        }
                        else
                        {
                            DialogResult dialogresult = MessageBox.Show("This " + lab_invoice_no.Text + " suspended,Are you sure want to approved?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (dialogresult == DialogResult.No)
                            {
                                suspendflag = 1;

                                SaveorSuspendFlag = 1;

                            }
                            else if (dialogresult == DialogResult.Yes)
                            {
                                suspendflag = 0;

                                SaveorSuspendFlag = 0;

                            }
                        }
                    }
                }



                pictureBox1.Image = Manishee.Properties.Resources.ManisheeLoad;



                SaveFunction();


                if (voufail == -2)
                {
                    voufail = -1;

                    btn_save.PerformClick();

                    voufail = 0;
                }

                String SSMsg = "";
                if (SaveorSuspendFlag == 0)
                {
                    SSMsg = "Save";
                }
                else
                {
                    SSMsg = "Suspend";
                }

                if (threadflg == 1)
                {
                    MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    threadflg = 0;
                }
                
            }
            catch
            {

            }

            try
            {
                produnittaxflag();
            }
            catch
            {

            }

            
           
        }



        
        
        
        private void btn_prev_Click(object sender, EventArgs e)
        {
            try
            {

                 String txtno = txt_Invoice_No.Text;
                 if (txtno == "")
                 {
                     return;
                 }


                     if (loadingflag == 1)
                     {

                         int rowcntclose = 0;

                         for (int i = 0; i < dgv_salinv.Rows.Count; i++)
                         {
                             int pid = 0;
                             try
                             {
                                 pid = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fprodid"].Value.ToString());
                             }
                             catch
                             {
                                 pid = 0;
                             }

                             qty = 0;
                             try
                             {
                                 qty = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fqty"].Value.ToString());
                             }
                             catch
                             {
                                 qty = 0;
                             }

                             if ((pid > 0) || (qty > 0))
                             {
                                 rowcntclose = rowcntclose + 1;
                             }
                         }

                         if (rowcntclose != closedgvrowcntflag)
                         {
                             DialogResult dialogresult = MessageBox.Show("Discard Changes?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                             if (dialogresult == DialogResult.No)
                             {

                                 return;
                             }
                             else if (dialogresult == DialogResult.Yes)
                             {
                                 uroweditflag = 0;
                             }
                         }
                         
                         if (uroweditflag == 1)
                         {
                             DialogResult dialogresult = MessageBox.Show("Discard Changes?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                             if (dialogresult == DialogResult.No)
                             {
                                 return;
                             }
                         }
                         

                     }
                     else  
                     {
                         int disflag = 0;
                         if ((loadingflag == 0) || (loadingflag == 2))
                         {

                             for (int i = 0; i < dgv_salinv.Rows.Count; i++)
                             {
                                 int productid = 0;
                                 try
                                 {
                                     productid = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fprodid"].Value.ToString());
                                 }
                                 catch
                                 {
                                     productid = 0;
                                 }

                                 qty = 0;
                                 try
                                 {
                                     qty = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fqty"].Value.ToString());
                                 }
                                 catch
                                 {
                                     qty = 0;
                                 }


                                 if ((productid > 0) || (qty > 0))
                                 {

                                     disflag = 1;


                                 }

                             }

                             if (disflag == 1)
                             {
                                 DialogResult dialogresult = MessageBox.Show("Discard Changes?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                 if (dialogresult == DialogResult.No)
                                 {
                                     return;
                                 }

                                 disflag = 0;
                             }



                         }
                     }
                 



                 String getprefix = icomon.GetMaxPrefix(txtno);
                 String like = "";
                 if (getprefix == "")
                 {
                     getprefix = "%[^0-9a-zA-Z $@$.$-$''''$,]";
                     like = "not like";
                 }
                 else
                 {
                     
                     like = "like";
                 }

                 String MinVoucherno = icomon.GetPrefixMinno(vouchertype, finyid, getprefix, like);

                 MinVoucherno = icomon.ToUpperCharacter(MinVoucherno);

                 
                 LoadSavedData();

                 if (MinVoucherno == "")
                 {
                     
                     newcflag = 5;
                     costcenlflag = 0;
                     clear();
                     closedgvrowcntflag = 0;
                     return;

                  
                 }

                 
                
                     txtno = txt_Invoice_No.Text;
                    

                     String Maxnumber = icomon.MaxNo(txtno);
                     String minnumber = icomon.MaxNo(MinVoucherno);
                     Int64 max = 0;
                     try
                     {
                         max = Int64.Parse(Maxnumber);
                     }
                     catch
                     {
                         max = 0;
                     }

                     Int64 min = 0;
                     try
                     {
                         min = Int64.Parse(minnumber);
                     }
                     catch
                     {
                         min = 0;
                     }

                     
                     int flg = 0;
                     for (Int64 i = max; i >= min; i--)
                     {
                         if (MinVoucherno == txtno)
                         {
                             vouchvalues = txtno;
                         }
                         else
                         {
                             vouchvalues = icomon.MinusVouchernumber(txtno, minnumber);
                         }

                         
                         var rows = dt.Select("vno='" + vouchvalues + "'");

                            
                             if (rows.Length == 1)
                             {

                                 
                                 String invoiceno = rows[0].Field<string>("vno");
                                 hid = rows[0].Field<int>("hid");

                                
                                 hid = icomon.CheckingVnoInTable(invoiceno, vouchertype, finyid, extratables);

                                 if (hid <= 0)
                                 {
                                     txtno = vouchvalues;
                                     continue;
                                 }
                                 
                                 
                                 bool headerchk = icomon.Getheader(hid, cmb_currency, txt_customer_order_no, dt_custorddate, lbl_createdondt, lbl_lasteditondt, lbl_createdon, lbl_lastediton, lbl_username);

                                 if (headerchk == true)
                                 {
                                     txt_Invoice_No.Text = invoiceno;

                                     

                                     uroweditflag = 0;

                                     
                                     duedtflg = 1;

                                     LoadingFunction();

                                     
                                     duedtflg = 0;

                                     prevnextflag = 1;

                                     break;

                                 }
                                 else
                                 {
                                     txtno = vouchvalues;
                                     continue;
                                 }

                                

                             }
                             else
                             {
                                 txtno = vouchvalues;
                                 continue;
                             }
                         
                     }
               

                    if (loadingflag == 2)
                    {
                        txt_Invoice_No.ReadOnly = true;
                    }

                    

                    try
                    {
                        produnittaxflag();
                    }
                    catch { }
                   
                   
            }
            catch
            {

            }
        }

        private void dgv_salinv_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            
           
        }

        private void dgv_salinv_Leave(object sender, EventArgs e)
        {

           
           
        }



        public void formula(int index)
        {


            icomon.ActivateDgvForFormulaType(accst, "fdisper", cnt, dgv_salinv, "fdisval", index, decimalzerovalue, 1);




            icomon.ActivateDgvForFormulaType(accst, "fdisvalueper", cnt, dgv_salinv, "fdisvalueval", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fpackingper", cnt, dgv_salinv, "fpackingval", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "ffreightper", cnt, dgv_salinv, "ffrieightval", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper0", cnt, dgv_salinv, "fbeforetaxval0", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper1", cnt, dgv_salinv, "fbeforetaxval1", index, decimalzerovalue, 1);


            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper2", cnt, dgv_salinv, "fbeforetaxval2", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper3", cnt, dgv_salinv, "fbeforetaxval3", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper4", cnt, dgv_salinv, "fbeforetaxval4", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper5", cnt, dgv_salinv, "fbeforetaxval5", index, decimalzerovalue, 1);


            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper6", cnt, dgv_salinv, "fbeforetaxval6", index, decimalzerovalue, 1);


            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper7", cnt, dgv_salinv, "fbeforetaxval7", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper8", cnt, dgv_salinv, "fbeforetaxval8", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper9", cnt, dgv_salinv, "fbeforetaxval9", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper10", cnt, dgv_salinv, "fbeforetaxval10", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper11", cnt, dgv_salinv, "fbeforetaxval11", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper12", cnt, dgv_salinv, "fbeforetaxval12", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper13", cnt, dgv_salinv, "fbeforetaxval13", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper14", cnt, dgv_salinv, "fbeforetaxval14", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper15", cnt, dgv_salinv, "fbeforetaxval15", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper16", cnt, dgv_salinv, "fbeforetaxval16", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper17", cnt, dgv_salinv, "fbeforetaxval17", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper18", cnt, dgv_salinv, "fbeforetaxval18", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper19", cnt, dgv_salinv, "fbeforetaxval19", index, decimalzerovalue, 1);



            icomon.ActivateDgvForFormulaType(accst, "fbeforetaxper20", cnt, dgv_salinv, "fbeforetaxval20", index, decimalzerovalue, 1);




            try
            {
                icomon.ActivateDgvFormulaTypeForTaxableValAdd(accst, cnt, dgv_salinv, index, decimalzerovalue,1);//taxableval only
            }
            catch
            {

            }

            icomon.ActivateDgvForFormulaType(accst, "fcgstper", cnt, dgv_salinv, "fcgstval", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "fsgstper", cnt, dgv_salinv, "fsgstval", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "figstper", cnt, dgv_salinv, "figstval", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "fcessper", cnt, dgv_salinv, "fcessval", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "ftaxper1", cnt, dgv_salinv, "ftaxval1", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "ftaxper2", cnt, dgv_salinv, "ftaxval2", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "ftaxper3", cnt, dgv_salinv, "ftaxval3", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "ftaxper4", cnt, dgv_salinv, "ftaxval4", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "ftaxper5", cnt, dgv_salinv, "ftaxval5", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "ftaxper6", cnt, dgv_salinv, "ftaxval6", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "ftaxper7", cnt, dgv_salinv, "ftaxval7", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "ftaxper8", cnt, dgv_salinv, "ftaxval8", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "ftaxper9", cnt, dgv_salinv, "ftaxval9", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "ftaxper10", cnt, dgv_salinv, "ftaxval10", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper1", cnt, dgv_salinv, "faftertaxval1", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper2", cnt, dgv_salinv, "faftertaxval2", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper3", cnt, dgv_salinv, "faftertaxval3", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper4", cnt, dgv_salinv, "faftertaxval4", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper5", cnt, dgv_salinv, "faftertaxval5", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper6", cnt, dgv_salinv, "faftertaxval6", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper7", cnt, dgv_salinv, "faftertaxval7", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper8", cnt, dgv_salinv, "faftertaxval8", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper9", cnt, dgv_salinv, "faftertaxval9", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper10", cnt, dgv_salinv, "faftertaxval10", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper11", cnt, dgv_salinv, "faftertaxval11", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper12", cnt, dgv_salinv, "faftertaxval12", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper13", cnt, dgv_salinv, "faftertaxval13", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper14", cnt, dgv_salinv, "faftertaxval14", index, decimalzerovalue, 1);

            icomon.ActivateDgvForFormulaType(accst, "faftertaxper15", cnt, dgv_salinv, "faftertaxval15", index, decimalzerovalue, 1);

            if (voucherfdflg != 18)
            {

                Double fnettotamt = 0;
                try
                {
                    fnettotamt = icomon.GetBodyTotal(dgv_salinv, lbl_totalvalper, accst, cnt, netflagggg);
                }
                catch
                {
                    fnettotamt = 0;
                }

                icomon.AutoMaticROFFWithoutAutoMaticRoff(froundoff, txt_roff, txt_netamount, decimalzerovalue, fnettotamt);

            }
            
        }

        private void dgv_salinv_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            
        }

        private void dgv_salinv_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgv_salinv_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgv_salinv_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            int index = 0;
            try
            {
                index = dgv_salinv.CurrentRow.Index;
            }
            catch
            {
                index = 0;
            }

            formula(index);

           
        }


        public void NextButtonClick(String txtno)
        {
            try
            {
                String getprefix = icomon.GetMaxPrefix(txtno);
                String like = "";
                if (getprefix == "")
                {
                    getprefix = "%[^0-9a-zA-Z $@$.$-$''''$,]";
                    like = "not like";
                }
                else
                {
                    
                    like = "like";
                }

                String MaxVoucherno = icomon.GetPrefixMaxno(vouchertype, finyid, getprefix, like);

                MaxVoucherno = icomon.ToUpperCharacter(MaxVoucherno);


                LoadSavedData();

                if (MaxVoucherno == "")
                {
                    newcflag = 5;
                    costcenlflag = 0;
                    clear();
                    closedgvrowcntflag = 0;
                    return;
                }



                String Minnumber = icomon.MaxNo(txtno);
                String Maxnumber = icomon.MaxNo(MaxVoucherno);

                Int64 max = 0;
                try
                {
                    max = Int64.Parse(Maxnumber);
                }
                catch
                {
                    max = 0;
                }

                Int64 min = 0;
                try
                {
                    min = Int64.Parse(Minnumber);
                }
                catch
                {
                    min = 0;
                }

                int flg = 0;
                Int64 i = 0;
                for (i = min; i <= max; i++)
                {

                    vouchvalues = icomon.GetNextCode(txtno);
                    

                    var rows = dt.Select("vno='" + vouchvalues + "'");


                    if (rows.Length == 1)
                    {

                        

                        String invoiceno = rows[0].Field<string>("vno");

                        hid = rows[0].Field<int>("hid");

                        
                        hid = icomon.CheckingVnoInTable(invoiceno, vouchertype, finyid, extratables);

                        if (hid <= 0)
                        {
                            txtno = vouchvalues;
                            flg = 0;
                            continue;
                        }
                        
                        
                        bool headerchk = icomon.Getheader(hid, cmb_currency, txt_customer_order_no, dt_custorddate, lbl_createdondt, lbl_lasteditondt, lbl_createdon, lbl_lastediton, lbl_username);

                        if (headerchk == true)
                        {
                            txt_Invoice_No.Text = invoiceno;

                            uroweditflag = 0;

                            
                            duedtflg = 1;

                            LoadingFunction();

                            
                            duedtflg = 0;

                            prevnextflag = 1;

                            break;

                        }
                        else
                        {
                            txtno = vouchvalues;
                            flg = 0;
                            continue;
                        }

                        
                        

                    }
                    else
                    {
                        txtno = vouchvalues;
                        flg = 0;
                        continue;
                    }
                    
                }

                if (i > max)
                {
                    
                    loadingflag = 0;
                    newcflag = 5;
                    costcenlflag = 0;
                    clear();
                    closedgvrowcntflag = 0;
                    return;
                }



                if (loadingflag == 2)
                {
                    txt_Invoice_No.ReadOnly = true;
                }


                
                try
                {
                    produnittaxflag();
                }
                catch { }
                
            }
            catch { }
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            
            try
            {
                String txtno = txt_Invoice_No.Text;
                if (txtno == "")
                {
                    return;
                }

               
                    if (loadingflag == 1)
                    {

                        int rowcntclose = 0;

                        for (int i = 0; i < dgv_salinv.Rows.Count; i++)
                        {
                            int pid = 0;
                            try
                            {
                                pid = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fprodid"].Value.ToString());
                            }
                            catch
                            {
                                pid = 0;
                            }

                            qty = 0;
                            try
                            {
                                qty = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fqty"].Value.ToString());
                            }
                            catch
                            {
                                qty = 0;
                            }

                            if ((pid > 0) || (qty > 0))
                            {
                                rowcntclose = rowcntclose + 1;
                            }
                        }

                        if (rowcntclose != closedgvrowcntflag)
                        {
                            DialogResult dialogresult = MessageBox.Show("Discard Changes?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (dialogresult == DialogResult.No)
                            {

                                return;
                            }
                            else if (dialogresult == DialogResult.Yes)
                            {
                                uroweditflag = 0;
                            }

                        }
                        if (uroweditflag == 1)
                        {
                            DialogResult dialogresult = MessageBox.Show("Discard Changes?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (dialogresult == DialogResult.No)
                            {

                                return;
                            }
                        }

                    }
                    else 
                    {
                        int disflag = 0;
                        if ((loadingflag == 0) || (loadingflag == 2))
                        {
                            if (uroweditflag == 1)
                            {

                                for (int i = 0; i < dgv_salinv.Rows.Count; i++)
                                {
                                    int productid = 0;
                                    try
                                    {
                                        productid = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fprodid"].Value.ToString());
                                    }
                                    catch
                                    {
                                        productid = 0;
                                    }

                                    qty = 0;
                                    try
                                    {
                                        qty = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fqty"].Value.ToString());
                                    }
                                    catch
                                    {
                                        qty = 0;
                                    }


                                    if ((productid > 0) || (qty > 0))
                                    {
                                        disflag = 1;
                                    }

                                }

                                if (disflag == 1)
                                {
                                    DialogResult dialogresult = MessageBox.Show("Discard Changes?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                    if (dialogresult == DialogResult.No)
                                    {
                                        return;
                                    }

                                    disflag = 0;
                                }
                            }

                        }
                    }
                

                NextButtonClick(txtno);


                if (continrflg == 1) //continue insert voucher
                {
                    if (loadingflag == 1) 
                    {
                        btn_save.PerformClick();
                    }
                }

                 
            }
            catch
            {

            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (loadingflag == 1)
            {
                if (deleteflg == 0)
                {
                    MessageBox.Show("You dont have rights to delete this " + lab_invoice_no.Text + ".", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    return;
                }

                
                hid = icomon.GetheaderID(txt_Invoice_No.Text, vouchertype, finyid);
                

                if (hid != 0)
                {

                    try
                    {
                        
                        int fedit = 0;
                        int fedit1 = 0;
                        int fdocumenteenable = 0;
                        int flinkflg = 0;
                        String flnk = "";

                        int linkexc = 0;



                        if (voucherfdflg == 13)
                        {

                            
                            fedit = icomon.LoadLinkEnable("1", "fenable");
                            fdocumenteenable = icomon.LoadLinkEnable("1", "fdocumenteenable");

                            flinkflg = 1;

                            flnk = "";


                        }

                        if (voucherfdflg == 11)
                        {

                            
                            fedit1 = icomon.LoadLinkEnable("1", "fenable");
                            fedit = icomon.LoadLinkEnable("2", "fenable");
                            fdocumenteenable = icomon.LoadLinkEnable("2", "fdocumenteenable");

                            flinkflg = 1;

                            flnk = "1";


                        }

                        if (voucherfdflg == 12)
                        {

                            
                            fedit = icomon.LoadLinkEnable("3", "fenable");
                            fdocumenteenable = icomon.LoadLinkEnable("3", "fdocumenteenable");

                            flinkflg = 1;

                            flnk = "2";


                        }

                        if (voucherfdflg == 9)
                        {
                            
                            fedit = icomon.LoadLinkEnable("4", "fenable");
                            fdocumenteenable = icomon.LoadLinkEnable("4", "fdocumenteenable");

                            flinkflg = 1;

                            flnk = "3";

                            if (loadingflag == 1)
                            {
                                if (flinkflg == 1)
                                {
                                    if (fedit == 1)
                                    {
                                        if (fdocumenteenable == 1)
                                        {
                                            DataTable dtlink = icomon.CheckDocumentLinkEdit(vouchertype, finyid, txt_Invoice_No.Text.Trim(), flnk);

                                            if (dtlink.Rows.Count > 0)
                                            {
                                                MessageBox.Show("Not allowed to delete", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                                return;
                                            }
                                        }
                                    }

                                    flinkflg = 2;
                                }
                            }


                        }
                        if (voucherfdflg == 10)
                        {
                            
                            fedit1 = icomon.LoadLinkEnable("5", "fenable");
                            fedit = icomon.LoadLinkEnable("6", "fenable");
                            fdocumenteenable = icomon.LoadLinkEnable("6", "fdocumenteenable");

                            flinkflg = 1;

                            flnk = "3";


                        }

                        if (voucherfdflg == 9)
                        {
                            
                            fedit = icomon.LoadLinkEnable("5", "fenable");
                            fdocumenteenable = icomon.LoadLinkEnable("5", "fdocumenteenable");

                            flinkflg = 1;

                            flnk = "4";



                        }

                        if (voucherfdflg == 2)
                        {
                            
                            fedit1 = icomon.LoadLinkEnable("2", "fenable");

                            int fedit2 = icomon.LoadLinkEnable("3", "fenable");
                            
                            if ((fedit2 != 0))
                            {

                                fedit1 = fedit2;
                            }
                            
                            flinkflg = 0;
                        }

                        if (voucherfdflg == 1)
                        {
                            
                            fedit1 = icomon.LoadLinkEnable("4", "fenable");

                            int fedit2 = icomon.LoadLinkEnable("6", "fenable");
                            int ftolerance1 = icomon.LoadLinkEnable("6", "ftolerance");


                            if ((fedit2 != 0))
                            {
                                
                                fedit1 = fedit2;
                            }


                            flinkflg = 0;
                        }




                        if (loadingflag == 1)
                        {
                            if (flinkflg == 1)
                            {
                                if (fedit == 1)
                                {
                                    if (fdocumenteenable == 1)
                                    {
                                        DataTable dtlink = icomon.CheckDocumentLinkEdit(vouchertype, finyid, txt_Invoice_No.Text.Trim(), flnk);

                                        if (dtlink.Rows.Count > 0)
                                        {
                                            MessageBox.Show("Not allowed to delete", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {

                    }



                    try
                    {
                        DialogResult dialogresult = MessageBox.Show("Are you sure want to delete Selected " + lab_invoice_no.Text + " :" + txt_Invoice_No.Text + "?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dialogresult == DialogResult.Yes)
                        {
                            bool deletechk = false;

                            DataTable billval = new DataTable();

                            billval = icomon.BillWiseValidation(txt_Invoice_No.Text, vouchertype, finyid);

                            if (billval.Rows.Count > 0)
                            {
                                MessageBox.Show("This Bill No already adjusted with " + billval.Rows[0]["bvoucher"].ToString() + "", "Manishee - Bill Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }


                            proware.Clear();
                            GetProductWareHouse(txt_Invoice_No.Text);


                            
                            
                            userid = 0;
                            try
                            {
                                userid = int.Parse(frm_main.instance.usrid);
                            }
                            catch
                            {
                                userid = 0;
                            }

                            
                            roleid = 0;
                            try
                            {
                                roleid = int.Parse(frm_main.instance.rolid);
                            }
                            catch
                            {
                                roleid = 0;
                            }
                            
                            
                            String fserialid = "0";
                            if (inventorysign == "+")
                            {
                                fserialid = serialTrack.Getfserialnoid(txt_Invoice_No.Text, vouchertype, finyid);

                                int fchk = serialTrack.GetCheck(fserialid);

                                if (fchk > 0)
                                {
                                    MessageBox.Show("Serial No Issued", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                    return;
                                }
                            }
                            else
                            {
                                fserialid = serialTrack.Getfserialnoid(txt_Invoice_No.Text, vouchertype, finyid);
                            }
                            

                            deletechk = icomon.DeleteAll(hid, txt_Invoice_No.Text, vouchertype, finyid, customtable, extratables, userid, roleid);
                            if (deletechk == true)
                            {

                                serialTrack.DeleteSNOT(fserialid);
                                
                                dfrmu.StartPosition = FormStartPosition.CenterScreen;
                                dfrmu.ShowDialog();
                                
                                
                                foreach (var item in proware)
                                {
                                    int prid = item.fpdid;
                                    int warhouse = item.fwhouse;
                                    icomon.InsertUpdateStock(prid, GetDate, warhouse);
                                }
                               
                                loadingflag = 0;

                                
                                uroweditflag = 0;

                                btn_next.PerformClick();

                                return;
                            }
                            else
                            {
                                MessageBox.Show("Failed to Delete", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                        }
                    }
                    catch { }

                    try
                    {
                        produnittaxflag();
                    }
                    catch { }
                }
                
            }
        }

        public void GetProductWareHouse(String voucherno)
        {
            try
            {
                DataTable pwdt = new DataTable();
                pwdt = icomon.GetProductWarehouse(voucherno, vouchertype, finyid);

                proware = (from DataRow dr in pwdt.Rows
                           select new DGVHelper()
                           {
                               fpdid = Convert.ToInt32(dr["fprodid"]),
                               fwhouse = Convert.ToInt32(dr["fwarehouse"])
                           }).ToList();

            }
            catch
            {

            }
            
        }

        private void dgv_salinv_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            
            
                AutogenerateSno();
            
        }

        private void dgv_salinv_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            RowsDeletedSnoDecrement();
           
        }

        public void RowsDeletedSnoDecrement()
        {
            for (int i = 0; i < dgv_salinv.Rows.Count; i++)
            {
                dgv_salinv.Rows[i].Cells["SNo"].Value = (i + 1).ToString();
            }
        }

        private void btn_suspend_Click(object sender, EventArgs e)
        {
            picloadflg = false;

            try
            {
                if (suspndflg == 0)
                {
                    MessageBox.Show("You dont have rights to suspend this " + lab_invoice_no.Text + ".", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (accountflag == 0)
                {
                    //sales account validation

                    if ((voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6)) //voucherfdflg != 1
                    {

                        if (cmb_sales_ac.SelectedIndex <= 0)
                        {
                            MessageBox.Show("Please Select Values " + lab_sales_ac.Text + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            cmb_sales_ac.Focus();
                            return;
                        }
                    }
                }

                if (custmerflag == 0)
                {
                    //customer validation

                    if ((voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6))//voucherfdflg != 1
                    {
                        if (cmb_customer.SelectedIndex <= 0)
                        {
                            MessageBox.Show("Please Select Values " + lab_customer.Text + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            cmb_customer.Focus();
                            return;
                        }
                    }
                }


                if (chkb_add_shipping.Checked == true)
                {
                    if ((voucherfdflg != 1) && (voucherfdflg != 7) && (voucherfdflg != 8) && (voucherfdflg != 9) && (voucherfdflg != 13) && (voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6) && (voucherfdflg != 15) && (voucherfdflg != 16) && (voucherfdflg != 17) && (voucherfdflg != 18) && (voucherfdflg != 19))
                    {
                        if (cmb_shipto.SelectedIndex <= 0)
                        {
                            MessageBox.Show("Please select shipto", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            cmb_shipto.Focus();
                            return;
                        }
                    }
                }


                int currency = 0;
                try
                {
                    currency = int.Parse(cmb_currency.SelectedValue.ToString());
                }
                catch
                {
                    currency = 0;
                }

                if ((voucherfdflg != 4) && (voucherfdflg != 5) && (voucherfdflg != 6))
                {
                    if (currency <= 0)
                    {
                        MessageBox.Show("Please Select currency", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmb_currency.Focus();
                        return;
                    }
                }



                if (voucherfdflg == 1)
                {
                    if (custmerflag == 0)
                    {
                        if (txt_customer_order_no.Text == "")
                        {
                            MessageBox.Show("Enter Bill No", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txt_customer_order_no.Focus();
                            return;
                        }
                    }
                }



                
             
                    string txtvno = "";
                    try
                    {
                        txtvno = txt_Invoice_No.Text;
                    }
                    catch
                    {
                        txtvno = "";
                    }

                    DialogResult dialogresult = MessageBox.Show("Are you sure want to suspend this " + lab_invoice_no.Text + ":" + txtvno + "?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                        suspendflag = 1;
                        SaveorSuspendFlag = 1;
                        

                        

                        DataTable billval = new DataTable();

                        billval = icomon.BillWiseValidation(txt_Invoice_No.Text, vouchertype, finyid);

                        if (billval.Rows.Count > 0)
                        {
                            MessageBox.Show("This Bill No already adjusted with " + billval.Rows[0]["bvoucher"].ToString() + "", "Manishee - Bill Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }



                        
                        String fserialid = "0";
                        if (inventorysign == "+")
                        {
                            fserialid = serialTrack.Getfserialnoid(txt_Invoice_No.Text, vouchertype, finyid);

                            int fchk = serialTrack.GetCheck(fserialid);

                            if (fchk > 0)
                            {
                                MessageBox.Show("Serial No Issued Cannot Be Suspended", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                return;
                            }
                        }





                    pictureBox1.Image = Manishee.Properties.Resources.ManisheeLoad;

                    SaveFunction();

                        if (voufail == -2)
                        {
                            voufail = -1;

                            btn_save.PerformClick();

                            voufail = 0;
                        }

                        String SSMsg = "";
                        if (SaveorSuspendFlag == 0)
                        {
                            SSMsg = "Save";
                        }
                        else
                        {
                            SSMsg = "Suspend";
                        }

                        if (threadflg == 1)
                        {
                            MessageBox.Show("" + SSMsg + " Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            threadflg = 0;
                        }

                        
                    }
                    else if (dialogresult == DialogResult.No)
                    {
                        return;
                    }
                  
            }
            catch
            {

            }

            try
            {
                produnittaxflag();
            }
            catch
            {

            }
        }

        
        private void btn_allowuser_Click(object sender, EventArgs e)
        {
            loadingflag = 2;
            
            txt_Invoice_No.ReadOnly = false;
            txt_Invoice_No.Text = "";
            newcflag = 2;
            clear();
            leaveflg = 0;
        }

        private void txt_Invoice_No_Leave(object sender, EventArgs e)
        {
            if (loadingflag == 2)
            {
                if(txt_Invoice_No.Text.Trim()!="")
                {
                    if (leaveflg == 0)
                    {
                        
                        String vnochk = txt_Invoice_No.Text.Trim();
                        try
                        {
                            vnochk = Regex.Replace(vnochk, @"\s", "");
                        }
                        catch
                        {
                            return;
                        }

                        txt_Invoice_No.Text = vnochk;
                        

                        String chknumber = icomon.MaxNo(txt_Invoice_No.Text);
                        if (chknumber == "")
                        {

                            txt_Invoice_No.Text = txt_Invoice_No.Text + "1";
                        }

                        
                        try
                        {
                            string input = txt_Invoice_No.Text;
                            string pattern = "'";
                            
                            Regex rgx = new Regex(pattern);
                            Match match = rgx.Match(txt_Invoice_No.Text);

                            if (match.Success)
                            {
                                txt_Invoice_No.Text = "";
                                return;
                            }
                        }
                        catch
                        {

                        }
                        

                        txt_Invoice_No.Text = icomon.ToUpperCharacter(txt_Invoice_No.Text);

                        hid = 0;

                        hid = icomon.CheckingVnoInTable(txt_Invoice_No.Text, vouchertype, finyid, extratables);

                        if (hid > 0)
                        {
                            txt_Invoice_No.ReadOnly = true;
                            try
                            {
                                

                                bool headerchk = icomon.Getheader(hid, cmb_currency, txt_customer_order_no, dt_custorddate, lbl_createdondt, lbl_lasteditondt, lbl_createdon, lbl_lastediton, lbl_username);

                                if (headerchk == true)
                                {
                                    duedtflg = 1;
                                    
                                    LoadingFunction();

                                    duedtflg = 0;

                                    leaveflg = 1;
                                }

                                
                            }
                            catch
                            {

                            }
                        }

                        else
                        {
                            
                            loadingflag = 2;
                            String vnumber = txt_Invoice_No.Text;
                            
                            newcflag = 3;
                            clear();
                            vnumber = icomon.ToUpperCharacter(vnumber);
                            txt_Invoice_No.Text = vnumber;

                            leaveflg = 1;
                        }
                    }
                }

                
                try
                {
                    produnittaxflag();
                }
                catch
                {

                }

                
            }


        }

        private void lab_invoice_no_DoubleClick(object sender, EventArgs e)
        {
            add4value = 0;

            frm_searchvoucherno search = new frm_searchvoucherno(vouchertype,finyid);

            if (costcenterflag == 0 || costcenterflag == 2)
            {
                if (costcenterwiseflg > 0)
                {
                  
                    int costid = 0;
                    try
                    {
                        costid = int.Parse(cmb_costcenter.SelectedValue.ToString());
                    }
                    catch
                    {
                        costid = 0;
                    }
                    search.txt_costcenter.Text = costid.ToString();
                }
                else
                {
                    search.txt_costcenter.Text = "";
                }
            }
            else
            {
                search.txt_costcenter.Text = "";
            }
           
           
           
            search.lblname = lab_customer.Text;
            search.DGVlblname = lab_sales_ac.Text;
            search.vname = lab_invoice_no.Text;
            
           
            search.ShowDialog();
            

           
            
            String searchvno = "";
            searchvno = search.searchvoucherno;
            if (searchvno != "")
            {
                
                newcflag = 3;
                clear();

                txt_Invoice_No.Text = searchvno;

                loadingflag = 2;

                leaveflg = 0;

                txt_Invoice_No.Focus();

                prevnextflag = 1;

                //If Enabled False Voucher Textbox

                if (txt_Invoice_No.Enabled == false)
                {
                    LoadVnoLClick();

                    try
                    {
                        produnittaxflag();
                    }
                    catch
                    {

                    }
                }

                //If Enabled False Voucher Textbox
                
            }
        }


        public void LoadVnoLClick()
        {
            try
            {

                txt_Invoice_No.Text = icomon.ToUpperCharacter(txt_Invoice_No.Text);


                int hid = icomon.CheckingVnoInTable(txt_Invoice_No.Text, vouchertype, finyid, extratables);
                if (hid > 0)
                {
                    txt_Invoice_No.ReadOnly = true;
                    try
                    {


                        bool headerchk = icomon.Getheader(hid, cmb_currency, txt_customer_order_no, dt_custorddate, lbl_createdondt, lbl_lasteditondt, lbl_createdon, lbl_lastediton, lbl_username);

                        if (headerchk == true)
                        {
                            duedtflg = 1;

                            LoadingFunction();

                            duedtflg = 0;

                            leaveflg = 1;
                        }


                    }
                    catch
                    {

                    }
                }

                else
                {

                    loadingflag = 2;
                    String vnumber = txt_Invoice_No.Text;

                    newcflag = 3;
                    clear();
                    vnumber = icomon.ToUpperCharacter(vnumber);
                    txt_Invoice_No.Text = vnumber;

                    leaveflg = 1;
                }
            }
            catch
            {

            }
        }


        public void LoadingFunction()
        {
            try
            {

                String title = "";
                title = icomon.Settingvalue(accset, "fTitle=");
                int count = 0;
                if (title != "")
                {
                    

                    dtcustom = icomon.Getcustom(hid, customtable);

                    
                    for (int i = 0; i <= 29; i++)
                    {
                        String fcustview = "";
                        String fcolumn = "";
                        String dtype = "";
                        dtype = icomon.Settingvalue(accset, "fcustom" + (i + 1) + "dtype=");

                        fcustview = icomon.Settingvalue(accset, "fcustom" + (i + 1) + "View=");
                        fcolumn = icomon.Settingvalue(accset, "fcustom" + (i + 1) + "Text=");

                        if (fcolumn != "")
                        {


                            if (dtype == "Text")
                            {
                                TextBox txt;
                                if (count <= 14)
                                {
                                    txt = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);


                                }
                                else
                                {
                                    txt = ((TextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]);


                                }

                                

                                String val = "";
                                try
                                {
                                    
                                    val = dtcustom.Rows[0]["fcustom" + (i + 1) + ""].ToString();
                                }
                                catch
                                {
                                    val = "";
                                }

                                
                                txt.Text = val;

                            }


                            else if (dtype == "Decimal")
                            {
                                TextBox txt;
                                if (count <= 14)
                                {
                                    txt = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);


                                }
                                else
                                {
                                    txt = ((TextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]);


                                }
                                

                                String val = "";

                                Double vall = 0;


                                try
                                {
                                    
                                    val = dtcustom.Rows[0]["fcustom" + (i + 1) + ""].ToString();
                                }
                                catch
                                {
                                    val = "";
                                }

                               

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
                                TextBox txt;
                                if (count <= 14)
                                {
                                    txt = ((TextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);


                                }
                                else
                                {
                                    txt = ((TextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]);


                                }
                                
                                String val = "";

                                try
                                {
                                    
                                    val = dtcustom.Rows[0]["fcustom" + (i + 1) + ""].ToString();
                                }
                                catch
                                {
                                    val = "";
                                }

                               

                                if ((val != "") && (val != "0"))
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
                                RichTextBox richtxt;
                                if (count <= 14)
                                {
                                    richtxt = ((RichTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);
                                }
                                else
                                {
                                    richtxt = ((RichTextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]);
                                }

                                

                                String val = "";
                                try
                                {
                                    
                                    val = dtcustom.Rows[0]["fcustom" + (i + 1) + ""].ToString();
                                }
                                catch
                                {
                                    val = "";
                                }
                                
                                richtxt.Text = val;
                            }


                            else if (dtype == "Combobox")
                            {
                                ComboBox cmb;
                                if (count <= 14)
                                {
                                    cmb = ((ComboBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);

                                }
                                else
                                {
                                    cmb = ((ComboBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]);
                                }

                                

                                icomon.ListCustomComboboxVoucher(cmb, (i + 1), vouchertype.ToString());


                                String val = "";
                                try
                                {
                                   
                                    val = dtcustom.Rows[0]["fcustom" + (i + 1) + ""].ToString();
                                }
                                catch
                                {
                                    val = "";
                                }
                               
                                try
                                {
                                    cmb.SelectedValue = val;
                                }
                                catch
                                {
                                    cmb.SelectedValue = 0;
                                }


                               
                            }



                            else if (dtype == "Date")
                            {
                                DateTimePicker dtp;
                                if (count <= 14)
                                {
                                    dtp = ((DateTimePicker)tab_custom.Controls["fcustom" + (i + 1) + ""]);


                                }
                                else
                                {
                                    dtp = ((DateTimePicker)tab_custom1.Controls["fcustom" + (i + 1) + ""]);


                                }

                                

                                String val = "";
                                try
                                {
                                    
                                    val = dtcustom.Rows[0]["fcustom" + (i + 1) + ""].ToString();
                                }
                                catch
                                {
                                    val = "";
                                }
                               
                                try
                                {
                                    
                                    val = Convert.ToDateTime(val).ToString("dd-MM-yyyy");
                                }
                                catch
                                {
                                    val = "";
                                }

                                

                                if ((val == "") || (val == "01-01-1950") || (val == "01/01/1950") || (val == "01.01.1950") || (val == "01-01-1900") || (val == "01/01/1900") || (val == "01.01.1900"))
                                {
                                    dtp.Value = DateTime.Now;
                                }

                                else
                                {
                                    try
                                    {


                                        val = val.Substring(0, 10);

                                        String day = val.Substring(0, 2);
                                        String mon = val.Substring(3, 2);
                                        String yr = val.Substring(6, 4);

                                        val = "" + day + "/" + mon + "/" + yr + "";

                                        DateTime dtt;
                                        dtt = icomon.ConvertManisheeDateFormat(val);

                                        dtp.Value = dtt;
                                    }
                                    catch
                                    {

                                    }

                                    
                                }


                            }

                            else if (dtype == "Masked Date")
                            {
                                MaskedTextBox mdt;
                                if (count <= 14)
                                {
                                    mdt = ((MaskedTextBox)tab_custom.Controls["fcustom" + (i + 1) + ""]);
                                }
                                else
                                {
                                    mdt = ((MaskedTextBox)tab_custom1.Controls["fcustom" + (i + 1) + ""]);
                                }
                                

                                String val = "";
                                
                                String dval = "";
                                string day = "";
                                string mon = "";
                                string yr = "";


                                try
                                {
                                    
                                    val = dtcustom.Rows[0]["fcustom" + (i + 1) + ""].ToString();
                                }
                                catch
                                {
                                    val = "";
                                }
                               
                                try
                                {
                                   

                                    val = Convert.ToDateTime(val).ToString("dd-MM-yyyy");
                                }
                                catch
                                {
                                    val = "";
                                }

                                if ((val == "") || (val == "01-01-1950") || (val == "01/01/1950") || (val == "01.01.1950") || (val == "01-01-1900") || (val == "01/01/1900") || (val == "01.01.1900"))
                                {
                                    mdt.Text = "";
                                }

                                else
                                {
                                    try
                                    {
                                        val = val.Substring(0, 10);

                                        day = val.Substring(0, 2);
                                        mon = val.Substring(3, 2);
                                        yr = val.Substring(6, 4);

                                        dval = "" + day + "-" + mon + "-" + yr + "";

                                        mdt.Text = dval;
                                    }
                                    catch
                                    {

                                    }
                                }

                            }

                            if (fcustview != "Hidden")
                            {
                                count = count + 1;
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

            try
            {

                byte[] defimg = icomon.ImageToStream(pic_logo);


                for (int i = 0; i <= 4; i++)
                {
                    String colname = "";
                    String filedview = "";

                    colname = icomon.Settingvalue(accset, "fimage" + (i + 1) + "Text=");

                    filedview = icomon.Settingvalue(accset, "fimage" + (i + 1) + "View=");


                    if (colname != "")
                    {
                        if ("fimage1" == "fimage" + (i + 1) + "")
                        {
                            String tag = "0";
                            if ((filedview == "Mandatory") || (filedview == "ReadOnly and Mandatory"))
                            {
                                tag = "1";
                            }


                            icomon.GetImage(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]), "fimage1", transaction_attachheader, hid.ToString(), defimg);
                        }

                        if ("fimage2" == "fimage" + (i + 1) + "")
                        {

                            String tag = "0";
                            if ((filedview == "Mandatory") || (filedview == "ReadOnly and Mandatory"))
                            {
                                tag = "1";
                            }


                            icomon.GetImage(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]), "fimage2", transaction_attachheader, hid.ToString(), defimg);
                        }

                        if ("fimage3" == "fimage" + (i + 1) + "")
                        {

                            String tag = "0";
                            if ((filedview == "Mandatory") || (filedview == "ReadOnly and Mandatory"))
                            {
                                tag = "1";
                            }


                            icomon.GetImage(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]), "fimage3", transaction_attachheader, hid.ToString(), defimg);
                        }

                        if ("fimage4" == "fimage" + (i + 1) + "")
                        {

                            String tag = "0";
                            if ((filedview == "Mandatory") || (filedview == "ReadOnly and Mandatory"))
                            {
                                tag = "1";
                            }


                            icomon.GetImage(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]), "fimage4", transaction_attachheader, hid.ToString(), defimg);
                        }

                        if ("fimage5" == "fimage" + (i + 1) + "")
                        {

                            String tag = "0";
                            if ((filedview == "Mandatory") || (filedview == "ReadOnly and Mandatory"))
                            {
                                tag = "1";
                            }


                            icomon.GetImage(((PictureBox)tab_attachments.Controls["fimage" + (i + 1) + ""]), "fimage5", transaction_attachheader, hid.ToString(), defimg);
                        }

                    }
                }

            }
            catch { }

            try
            {
                
                ClearDGV();
            }
            catch { }

            String fieldtypes = "";

            fieldtypes = icomon.GetExtraFieldTypes(cnt, accst);

            int vhrflag = 0;
            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
            {
                vhrflag = 1;
            }
            else if (voucherfdflg == 18 || voucherfdflg == 19 || voucherfdflg == 22)
            {
                vhrflag = 2;
            }
            else
            {
                vhrflag = 0;
            }



            if (voucherfdflg != 15 && voucherfdflg != 16 && voucherfdflg != 17 && voucherfdflg != 18 && voucherfdflg != 19 && voucherfdflg != 22)
            {

                lbl_closingstock.Text = "";
                lbl_closingstock.BackColor = Color.FromArgb(61, 140, 240);

                int prowcount = iproductitm.rowcheck(txt_Invoice_No.Text, vouchertype);


                 if (add4value == 0 || prowcount != 0)
                {
                    rbtn_pitem.Checked = true;
                    rbtn_barcodenme.Checked = false;
                    rbtn_pbarcode1.Checked = false;

                    //2026
                    //icomon.LoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch");
                    //2026

                    //2026
                    String prodloadvalue = icomon.GetSavedMasterIds(txt_Invoice_No.Text, vouchertype, finyid, "fprodid");

                    lbl_prodcuct_list.Text = prodloadvalue;
                    

                    icomon.TransactionLoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch", "", lbl_prodcuct_list.Text.Trim(),_combobox,1);

                    //2026
                }

                else 
                {

                    //2026
                    //productnameclear();
                    //2026


                }
            }

            if (vhrflag == 1)
            {
                String LdAccount = icomon.GetSavedMasterIds(txt_Invoice_No.Text, vouchertype, finyid, "fcreditacc");

                lbl_customer_list.Text = LdAccount;

                LoadCustomerMaster("");


                String Ldcustomer = icomon.GetSavedMasterIds(txt_Invoice_No.Text, vouchertype, finyid, "fdebitacc");

                lbl_account_list.Text = Ldcustomer;

                LoadAccountMaster("");

            }
            else
            {
                String Ldcustomer = icomon.GetSavedMasterIds(txt_Invoice_No.Text, vouchertype, finyid, "fdebitacc");

                lbl_customer_list.Text = Ldcustomer;

                LoadCustomerMaster("");


                String LdAccount = icomon.GetSavedMasterIds(txt_Invoice_No.Text, vouchertype, finyid, "fcreditacc");

                lbl_account_list.Text = LdAccount;

                LoadAccountMaster("");
            }

            if (einvoiceflg == 1 || ewayflg == 1)
            {
               
                try
                {


                    DataSet ds = icomon.Geteinvoiceandewaybilldata(hid);

                    if (ewayflg == 1)
                    {
                        DataTable dtEWayBillTable = ds.Tables["fl_ewaybill"];

                        if (dtEWayBillTable.Rows.Count > 0)
                        {


                            transportTabBuilder.cmb_TransportMode.SelectedIndex = int.Parse(dtEWayBillTable.Rows[0]["ftransport_mode"].ToString());
                            transportTabBuilder.cmb_eTransType.SelectedIndex = int.Parse(dtEWayBillTable.Rows[0]["feTransType"].ToString());
                            transportTabBuilder.cmb_subType.SelectedIndex = int.Parse(dtEWayBillTable.Rows[0]["fsupplytype"].ToString());
                            transportTabBuilder.cmb_SubSupplyType.SelectedIndex = int.Parse(dtEWayBillTable.Rows[0]["fsub_supply_type"].ToString());
                            transportTabBuilder.cmb_Doctype.SelectedIndex = int.Parse(dtEWayBillTable.Rows[0]["fdoctype"].ToString());
                            transportTabBuilder.cmb_ewbcanrea.SelectedIndex = int.Parse(dtEWayBillTable.Rows[0]["fewbcancelreason"].ToString());
                            


                            transportTabBuilder.txt_Distance.Text = dtEWayBillTable.Rows[0]["fdistance"].ToString();
                            transportTabBuilder.txt_Transporterame.Text = dtEWayBillTable.Rows[0]["ftransporter_name"].ToString();
                            transportTabBuilder.txt_TransporterId.Text = dtEWayBillTable.Rows[0]["ftransporter_id"].ToString();
                            transportTabBuilder.txt_TransDocNo.Text = dtEWayBillTable.Rows[0]["ftrans_doc_no"].ToString();
                            transportTabBuilder.txt_VehicleNo.Text = dtEWayBillTable.Rows[0]["fvehicle_no"].ToString();
                            transportTabBuilder.txt_Remaingdistance.Text = dtEWayBillTable.Rows[0]["fremaingdistance"].ToString();
                            transportTabBuilder.txt_EWB_Validupto.Text = dtEWayBillTable.Rows[0]["fewb_valid_till"].ToString();
                            transportTabBuilder.txt_TripSheetNo.Text = dtEWayBillTable.Rows[0]["ftripsheetno"].ToString();
                            transportTabBuilder.txt_ewaybillno.Text = dtEWayBillTable.Rows[0]["fewb_no"].ToString();

                            transportTabBuilder.Dtp_TransDocDate.Text = dtEWayBillTable.Rows[0]["ftrans_doc_date"].ToString();
                            transportTabBuilder.Dtp_EWB_Gendt.Text = dtEWayBillTable.Rows[0]["fewb_gendt"].ToString();
                            transportTabBuilder.Dtp_EWBCancel_dt.Text = dtEWayBillTable.Rows[0]["fewbcanceldt"].ToString();
                            transportTabBuilder.Dtp_EWBReject_dt.Text = dtEWayBillTable.Rows[0]["fewbrejectdt"].ToString();
                            transportTabBuilder.Dtp_TripSheet_Date.Text = dtEWayBillTable.Rows[0]["ftripsheetdate"].ToString();
                            


                        }
                    }
                    if (einvoiceflg == 1)
                    {
                        DataTable dtEInvoiceTable = ds.Tables["fl_einvoice"];
                        if (dtEInvoiceTable.Rows.Count > 0)
                        {
                            transportTabBuilder.cmb_einvtransType.SelectedIndex= int.Parse(dtEInvoiceTable.Rows[0]["fTransactionType"].ToString());
                            transportTabBuilder.cmb_despatchcity.SelectedValue = int.Parse(dtEInvoiceTable.Rows[0]["fdespatchcity"].ToString());
                            transportTabBuilder.cmb_despatchstate.SelectedValue = int.Parse(dtEInvoiceTable.Rows[0]["fdespatchstate"].ToString());
                            transportTabBuilder.cmb_Einvoice_Reason.SelectedIndex = int.Parse(dtEInvoiceTable.Rows[0]["feinvoicereason"].ToString());

                            transportTabBuilder.txt_IRN_Number.Text = dtEInvoiceTable.Rows[0]["firn"].ToString();
                            transportTabBuilder.txt_Ack_No.Text = dtEInvoiceTable.Rows[0]["fack_no"].ToString();
                            transportTabBuilder.txt_QRSigned_Code.Text = dtEInvoiceTable.Rows[0]["fsigned_qr_code"].ToString();
                            transportTabBuilder.txt_QR_Code.Text = dtEInvoiceTable.Rows[0]["fqr_code"].ToString();
                            transportTabBuilder.txt_despatchname.Text = dtEInvoiceTable.Rows[0]["fdespatchname"].ToString();
                            transportTabBuilder.txt_despatchaddress1.Text = dtEInvoiceTable.Rows[0]["fdespatchaddress1"].ToString();
                            transportTabBuilder.txt_despatchaddress2.Text = dtEInvoiceTable.Rows[0]["fdespatchaddress2"].ToString();
                            transportTabBuilder.txt_despatchpin.Text = dtEInvoiceTable.Rows[0]["fdespatchpin"].ToString();


                            transportTabBuilder.Dtp_EinvoiceCancel_Dt.Text = dtEInvoiceTable.Rows[0]["feinvoicecanceldt"].ToString();
                            transportTabBuilder.Dtp_Ack_Date.Text = dtEInvoiceTable.Rows[0]["fack_dt"].ToString();
                        }
                    }

                    if (eexportflg  == 1)
                    {
                        DataTable dtEExportBillTable = ds.Tables["fl_eexport"];

                        if (dtEExportBillTable.Rows.Count > 0)
                        {


                            transportTabBuilder.Dtp_Shipping_BillDate.Text = dtEExportBillTable.Rows[0]["fshippingbilldate"].ToString();
                            transportTabBuilder.txt_Port_Code.Text = dtEExportBillTable.Rows[0]["fportcode"].ToString();
                            transportTabBuilder.txt_Port_of_Loading.Text = dtEExportBillTable.Rows[0]["fportofloading"].ToString();
                            transportTabBuilder.txt_Shipping_BillNo.Text = dtEExportBillTable.Rows[0]["fshippingbillno"].ToString();
                            transportTabBuilder.txt_Destination.Text = dtEExportBillTable.Rows[0]["fdestination"].ToString();
                            transportTabBuilder.txt_Mode_of_Shipment.Text = dtEExportBillTable.Rows[0]["fmodeofshipment"].ToString();
                            transportTabBuilder.cmb_claimrefund.SelectedIndex = int.Parse(dtEExportBillTable.Rows[0]["fclaimrefund"].ToString());
                            transportTabBuilder.cmb_exporttype.SelectedIndex = int.Parse(dtEExportBillTable.Rows[0]["fexporttype"].ToString());


                        }
                    }


                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                
            }



            bool getdatase = icomon.GetDataScreenExtra(dgv_salinv, cmb_payment_terms, dt_invoice_date, dt_duedate, cmb_Place_fo_supply, txt_Invoice_No.Text, vouchertype, finyid, cmb_sales_ac, cmb_customer, cmb_warehouse, cmb_costcenter, cmb_shipto, chkb_update_stock, chkb_make_receipt, chk_update_finance, cmb_pricebook, txt_conv, dcm, decimalzerovalue, lbl_pending, chkb_add_shipping, decimalzerovalue, cnt, accst, fieldtypes, extratables, vhrflag, accsign);

            
            if (getdatase == true)
            {
                closedgvrowcntflag = 0;

                int rowselflg = -1;

                if (vhrflag == 1)
                {
                    int cdgvcnt = dgv_salinv.Rows.Count;

                    
                    if (dgv_salinv.Rows.Count == 2)
                    {
                        dgv_salinv.Rows.RemoveAt(1);
                    }
                }

                Double credamtt = 0;
                Double tcredamtt = 0;
                Double dbtamtt = 0;
                Double tdbtamtt = 0;

                for (int i = 0; i < dgv_salinv.Rows.Count; i++)
                {
                    int pid = 0;
                    try
                    {
                        pid = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fprodid"].Value.ToString());
                    }
                    catch
                    {
                        pid = 0;
                    }

                    int warehose = 0;
                    try
                    {
                        warehose = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fwarehouse"].Value.ToString());
                    }
                    catch
                    {
                        warehose = 0;
                    }

                    qty = 0;
                    try
                    {
                        qty = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fqty"].Value.ToString());
                    }
                    catch
                    {
                        qty = 0;
                    }

                    if (i == 0)
                    {
                        int dgvfaddition4 = 0;
                        int dgvfaddition5 = 0;
                        String lblvalues = "";
                        try
                        {
                            dgvfaddition4= Convert.ToInt32(dgv_salinv.Rows[i].Cells["faddition4"].Value.ToString());
                        }
                        catch
                        {

                        }

                        try
                        {
                            dgvfaddition5 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["faddition5"].Value.ToString());
                        }
                        catch
                        {

                        }

                        if (dgvfaddition4 > 0)
                        {
                            lblvalues = "WhatsApp Print Is: " + dgvfaddition4 + "";
                        }
                        if (dgvfaddition5 > 0)
                        {
                            if (lblvalues == "")
                            {
                                lblvalues = "Email Print Is: " + dgvfaddition5 + "";
                            }
                            else
                            {
                                lblvalues = lblvalues+ "\r\n"+"Email Print Is: " + dgvfaddition5 + "";
                            }
                            
                        }
                        lbl_whatsapp.Text = lblvalues;
                    }

                    if ((pid > 0) || (qty > 0))
                    {
                        closedgvrowcntflag = closedgvrowcntflag + 1;
                    }

                    if (vhrflag == 2)
                    {
                        int accid = 0;
                        try
                        {
                            accid = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fdebitacc"].Value.ToString());
                        }
                        catch
                        {
                            accid = 0;
                        }
                        if (accid > 0)
                        {
                           
                            try
                            {
                                credamtt = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fcreditamount"].Value);
                            }
                            catch
                            {
                                credamtt = 0;
                            }

                            tcredamtt = tcredamtt + credamtt;

                            txt_credit_amount.Text = icomon.LoadDecimalDGV(tcredamtt.ToString(), decimalzerovalue);

                            try
                            {
                                dbtamtt = Convert.ToDouble(dgv_salinv.Rows[i].Cells["fdebitamount"].Value);
                            }
                            catch
                            {
                                dbtamtt = 0;
                            }

                            tdbtamtt = tdbtamtt + dbtamtt;

                            txt_debit_amount.Text = icomon.LoadDecimalDGV(tdbtamtt.ToString(), decimalzerovalue);

                            txt_netamount.Text = icomon.LoadDecimalDGV((tcredamtt - tdbtamtt).ToString(), decimalzerovalue);
                        }
                        
                    }

                    int ffbid = 0;
                    try
                    {
                        ffbid = Convert.ToInt32(dgv_salinv.Rows[i].Cells["fbid"].Value.ToString());
                    }
                    catch
                    {
                        ffbid = 0;
                    }

                    if ((ffbid > 0) && ((pid > 0) || (qty > 0)))
                    {
                        if (ffbid == reportfbid)
                        {
                            rowsel = i;

                            rowselflg = 0;

                        }
                        else
                        {
                            if (rowselflg == -1)
                            {
                                rowsel = i;
                            }
                            
                        }
                    }

                    if ((pid > 0) || (qty > 0))
                    {
                        if ((voucherfdflg == 11) || (voucherfdflg == 2) || (voucherfdflg == 10) || (voucherfdflg == 1))
                        {
                            int link = 0;
                            int link1 = 0;
                            int link2 = 0;
                            int link3 = 0;
                            int link4 = 0;
                            String linkname = "";
                            try
                            {
                                link = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink"].Value.ToString());
                            }
                            catch
                            {

                            }

                            try
                            {
                                link1 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink1"].Value.ToString());
                            }
                            catch
                            {

                            }

                            try
                            {
                                link2 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink2"].Value.ToString());
                            }
                            catch
                            {

                            }

                            try
                            {
                                link3 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink3"].Value.ToString());
                            }
                            catch
                            {

                            }

                            try
                            {
                                link4 = Convert.ToInt32(dgv_salinv.Rows[i].Cells["flink4"].Value.ToString());
                            }
                            catch
                            {

                            }

                            
                            if (voucherfdflg == 11)
                            {
                                if (link != 0)
                                {
                                    linkname = icomon.LinkName("flink=" + link + " and fvchindex<>" + vouchertype + "");
                                }
                            }
                            if (voucherfdflg == 2)
                            {
                                if (link1 != 0)
                                {
                                    linkname = icomon.LinkName("flink1=" + link1 + " and fvchindex<>" + vouchertype + "");
                                }
                                if (link2 != 0)
                                {
                                    linkname = icomon.LinkName("flink2=" + link2 + " and fvchindex<>" + vouchertype + "");
                                }
                            }
                            if (voucherfdflg == 10)
                            {
                                if (link3 != 0)
                                {
                                    linkname = icomon.LinkName("flink3=" + link3 + " and fvchindex<>" + vouchertype + "");
                                }
                            }
                            if (voucherfdflg == 1)
                            {
                                if (link3 != 0)
                                {
                                    linkname = icomon.LinkName("flink3=" + link3 + " and fvchindex<>" + vouchertype + "");
                                }
                                if (link4 != 0)
                                {
                                    linkname = icomon.LinkName("flink4=" + link4 + " and fvchindex<>" + vouchertype + "");
                                }
                            }

                            dgv_salinv.Rows[i].Cells["flinkstatus0"].Value = linkname;
                        }
                    }


                    if (vhrflag == 1)
                    {
                        grosspayrecflg = int.Parse(dgv_salinv.Rows[i].Cells["faddition3"].Value.ToString());

                        

                    }
                    
                }

                GetDate = dt_invoice_date.Value.ToString("yyyy-MM-dd");


                String fname = icomon.Getscreenfooter(hid);

                List<string> footername = new List<string>();

                

                try
                {
                    for (int i = 0; i <= 14; i++)
                    {
                        String colname = "";
                        String view = "";
                        String dtype = "";
                        String dbname = "";
                        String addtonet = "";

                        String formulatype = "";
                        String formula = "";


                        colname = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "Text=");
                        view = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "View=");
                        dtype = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "dtype=");
                        dbname = icomon.Settingvalue(footersettings, "finput" + (i + 1) + "dbname=");
                        addtonet = icomon.Settingvalue(footersettings, "faddtonet" + (i + 1) + "=");

                        formulatype = icomon.Settingvalue(footersettings, "fformulatype" + (i + 1) + "=");
                        formula = icomon.Settingvalue(footersettings, "fformula" + (i + 1) + "=");

                        if (colname != "")
                        {
                            if (addtonet == "Yes")
                            {
                                footername.Add(dbname);
                            }
                            if ((dbname != "input12") && (dbname != "input13") && (dbname != "input14"))
                            {
                                String value = "";
                                try
                                {
                                    value = icomon.Settingvalue(fname, dbname + "=");
                                }
                                catch
                                {
                                    value = "";
                                }

                                TextBox txt = new TextBox();
                                try
                                {
                                    txt = ((TextBox)pnl_footer.Controls[dbname]);
                                }
                                catch
                                {

                                }

                                Label lbl = new Label();
                                try
                                {

                                    lbl = ((Label)pnl_footer.Controls["l" + dbname + "i"]);
                                }
                                catch
                                {

                                }

                                try
                                {
                                    txt.Text = value;

                                    icomon.FooterCalculation(dgv_salinv, txt, lbl, formula, formulatype, decimalzerovalue, 1);
                                }
                                catch
                                {

                                }

                            }
                            else if (dbname == "input12")
                            {
                                String value = "";
                                try
                                {
                                    value = icomon.Settingvalue(fname, dbname + "=");
                                }
                                catch
                                {
                                    value = "";
                                }

                                txt_tcspercentage.Text = value;

                                icomon.FooterCalculationForTCSDisFreight(dgv_salinv, txt_tcspercentage, lbl_tcsperval, formula, formulatype, decimalzerovalue, 1);
                            }
                            else if (dbname == "input13")
                            {
                                String value = "";
                                try
                                {
                                    value = icomon.Settingvalue(fname, dbname + "=");
                                }
                                catch
                                {
                                    value = "";
                                }

                                txt_overalldis.Text = value;

                                icomon.FooterCalculationForTCSDisFreight(dgv_salinv, txt_overalldis, lbl_overalldisperval, formula, formulatype, decimalzerovalue, 1);
                            }
                            else if (dbname == "input14")
                            {
                                String value = "";
                                try
                                {
                                    value = icomon.Settingvalue(fname, dbname + "=");
                                }
                                catch
                                {
                                    value = "";
                                }

                                txt_overallfreight.Text = value;

                                icomon.FooterCalculationForTCSDisFreight(dgv_salinv, txt_overallfreight, lbl_overallfreightperval, formula, formulatype, decimalzerovalue, 1);
                            }
                        }

                    }

                }

                catch
                {

                }

                try
                {
                    icomon.FooterLabelAddition(pnl_footer, footername, lbl_totalvalper, decimalzerovalue, lbl_tcsperval, lbl_overalldisperval, lbl_overallfreightperval);
                }
                catch
                {

                }

                

                Double fnettotamt = 0;
                try
                {
                    fnettotamt = icomon.GetBodyTotal(dgv_salinv, lbl_totalvalper, accst, cnt, netflagggg);
                }
                catch
                {
                    fnettotamt = 0;
                }

                if (froundoff == 0)
                {

                    String value = "";
                    try
                    {
                        value = icomon.Settingvalue(fname, "input15=");
                    }
                    catch
                    {
                        value = "";
                    }

                    txt_roff.Text = value;
                }

                icomon.AutoMaticROFFWithoutAutoMaticRoff(froundoff, txt_roff, txt_netamount, decimalzerovalue, fnettotamt);


                loadingflag = 1;


                if (summaryflag == 0)
                {
                    BodyTab();
                }
                else if (summaryflag == 1)
                {
                    SummaryPanelInfo();
                }
               
            }
        }

        private void lbl_next_Click(object sender, EventArgs e)
        {
            
            ArrowKeyTabControl(2);
        }

        
        private void dgv_salinv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

          
        }

        private void dgv_salinv_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {

            if (e.Button == MouseButtons.Left)
            {
                
                String cn = dgv_salinv.Columns[e.ColumnIndex].Name.ToString();

                
                
                int index = 0;
                try
                {
                    index = dgv_salinv.CurrentRow.Index;
                }
                catch
                {
                    index = 0;
                }
                MasterFunction(index, cn);

                
                if ((e.ColumnIndex >= 105) && (e.ColumnIndex <= 208))
                {
                    if (index == 0)
                    {
                        this.dgv_salinv.CurrentCell = this.dgv_salinv[e.ColumnIndex, index];
                        dgv_salinv.BeginEdit(true);
                    }
                    frm_Calulator fm = new frm_Calulator(dgv_salinv, index, cellclickn, tb,cn);
                    fm.ShowDialog();
                    
                }
                else if ((cn == "fdebitamount") || (cn == "fcreditamount"))
                {
                    if (index == 0)
                    {
                        this.dgv_salinv.CurrentCell = this.dgv_salinv[e.ColumnIndex, index];
                        dgv_salinv.BeginEdit(true);
                    }
                    frm_Calulator fm = new frm_Calulator(dgv_salinv, index, cellclickn, tb, cn);
                    fm.ShowDialog();
                }
            }



        }

        public void MasterFunction(int index,String s)
        {
            String view = "";
            int flag = 0;
            String acctype = "";
            String nameget = "";
            int id = 0;
            
            if (s == "fdebitacc")
            {

                if (voucherfdflg == 1)//purchase bill flag
                {
                    acctype = "8";
                }
                else if (voucherfdflg == 2)//sales invoice flag
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 3)//sales return flag
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 7)//purchase return flag
                {
                    acctype = "8";
                }
                else if (voucherfdflg == 8)//estimation flag
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 9)
                {
                    acctype = "8";
                }
                else if (voucherfdflg == 10)
                {
                    acctype = "8";
                }
                else if (voucherfdflg == 11)
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 12)
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 13)
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 18)
                {
                    acctype = "7";
                }
                else if (voucherfdflg == 20)
                {
                    acctype = "8";
                }
                else if (voucherfdflg == 21)
                {
                    acctype = "7";
                }

                flag = 1;
                id = 0;
                try
                {
                    id = Convert.ToInt32(dgv_salinv.Rows[index].Cells["" + s + ""].Value.ToString());
                }
                catch
                {
                    id = 0;
                }

                try
                {
                    nameget = dgv_salinv.Rows[index].Cells["" + s + ""].EditedFormattedValue.ToString();
                }
                catch
                {
                    nameget = "";
                }

                view = "flview_accountmaster";
            }
            else if (s == "fcreditacc")
            {

                if (voucherfdflg == 1)//purchase bill flag
                {
                    acctype = "16";
                }
                else if (voucherfdflg == 2)//sales invoice flag
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 3)//sales return flag
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 7)//purchase return flag
                {
                    acctype = "16";
                }
                else if (voucherfdflg == 8)//estimation flag
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 9)
                {
                    acctype = "16";
                }
                else if (voucherfdflg == 10)
                {
                    acctype = "16";
                }
                else if (voucherfdflg == 11)
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 12)
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 13)
                {
                    acctype = "17";
                }
                else if (voucherfdflg == 20)
                {
                    acctype = "16";
                }
                else if (voucherfdflg == 21)
                {
                    acctype = "17";
                }


                flag = 1;
                id = 0;
                try
                {
                    id = Convert.ToInt32(dgv_salinv.Rows[index].Cells["" + s + ""].Value.ToString());
                }
                catch
                {
                    id = 0;
                }

                try
                {
                    nameget = dgv_salinv.Rows[index].Cells["" + s + ""].EditedFormattedValue.ToString();
                }
                catch
                {
                    nameget = "";
                }
                view = "flview_accountmaster";
            }

            else if (s == "fprodid")
            {

                acctype = "2";
                flag = 3;
                id = 0;
                try
                {
                    id = Convert.ToInt32(dgv_salinv.Rows[index].Cells["" + s + ""].Value.ToString());
                }
                catch
                {
                    id = 0;
                }

                nameget = "";
                try
                {
                    nameget = dgv_salinv.Rows[index].Cells["" + s + ""].EditedFormattedValue.ToString();
                }
                catch
                {
                    nameget = "";
                }
                view = "flview_productmaster";
            }

            else if (s == "fcostcenter")
            {

                acctype = "0";
                flag = 4;
                id = 0;
                try
                {
                    id = Convert.ToInt32(dgv_salinv.Rows[index].Cells["" + s + ""].Value.ToString());
                }
                catch
                {
                    id = 0;
                }

                nameget = "";
                try
                {
                    nameget = dgv_salinv.Rows[index].Cells["" + s + ""].EditedFormattedValue.ToString();
                }
                catch
                {
                    nameget = "";
                }
                view = "flview_costcentermaster";
            }

            else if (s == "fwarehouse")
            {

                acctype = "0";
                flag = 5;
                id = 0;
                try
                {
                    id = Convert.ToInt32(dgv_salinv.Rows[index].Cells["" + s + ""].Value.ToString());
                }
                catch
                {
                    id = 0;
                }

                nameget = "";
                try
                {
                    nameget = dgv_salinv.Rows[index].Cells["" + s + ""].EditedFormattedValue.ToString();
                }
                catch
                {
                    nameget = "";
                }
                view = "flview_warehousemaster";
            }

            else if (s == "ftax")
            {

                flag = 7;
                id = 0;
                try
                {
                    id = Convert.ToInt32(dgv_salinv.Rows[index].Cells["" + s + ""].Value.ToString());
                }
                catch
                {
                    id = 0;
                }

                nameget = "";
                try
                {
                    nameget = dgv_salinv.Rows[index].Cells["" + s + ""].EditedFormattedValue.ToString();
                }
                catch
                {
                    nameget = "";
                }
                view = "flview_taxmaster";

            }

            icomon.ClickDGVHeaderAndLabel(vouchertype, acctype, id, flag, nameget);

            if (flag == 1)
            {

                if (s == "fdebitacc")
                {
                    String search = "";
                    if (cmb_customer.Visible == true)
                    {
                        search = cmb_customer.Text.Trim();
                    }
                    else
                    {
                        try
                        {
                            search = cb.Text;
                        }
                        catch
                        {

                        }
                        
                    }

                    if (id > 0)
                    {

                        try
                        {
                            int searchprod = id;

                            if (lbl_customer_list.Text == "")
                            {
                                lbl_customer_list.Text = searchprod.ToString();
                            }
                            else
                            {
                                lbl_customer_list.Text = icomon.AddIdIfNotExists(lbl_customer_list.Text, searchprod);
                            }
                        }
                        catch
                        {

                        }

                    }


                    LoadCustomerMaster(search);
                }

                if (s == "fcreditacc")
                {
                    String search = "";
                    if (cmb_sales_ac.Visible == true)
                    {
                        search = cmb_sales_ac.Text.Trim();
                    }
                    else
                    {
                        try
                        {
                            search = cb.Text;
                        }
                        catch
                        {

                        }

                    }

                    if (id > 0)
                    {

                        try
                        {
                            int searchprod = id;

                            if (lbl_account_list.Text == "")
                            {
                                lbl_account_list.Text = searchprod.ToString();
                            }
                            else
                            {
                                lbl_account_list.Text = icomon.AddIdIfNotExists(lbl_account_list.Text, searchprod);
                            }
                        }
                        catch
                        {

                        }

                    }


                    LoadAccountMaster(search);
                }
               

            }

            else if (flag == 3)
            {
               // icomon.LoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch");//product master load

                if (add4value == 1)
                {
                    rbtn_barcodenme.Checked = true;
                    iproductitm.LoadmasterForDgvCmbproduct(fprodid, "flview_productmaster", "ProductSearch", add4value.ToString());

                }

                else if (add4value == 2)
                {
                    rbtn_pbarcode1.Checked = true;
                    iproductitm.LoadmasterForDgvCmbproduct(fprodid, "flview_productmaster", "ProductSearch", add4value.ToString());

                }
                else if (add4value == 0)
                {
                    //2026
                    //icomon.LoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch");
                    //2026

                    //2026
                    if (id > 0)
                    {

                        try
                        {
                            int searchprod = id;

                            if (lbl_prodcuct_list.Text == "")
                            {
                                lbl_prodcuct_list.Text = searchprod.ToString();
                            }
                            else
                            {
                                lbl_prodcuct_list.Text = icomon.AddIdIfNotExists(lbl_prodcuct_list.Text, searchprod);
                            }
                        }
                        catch
                        {

                        }

                    }

                    icomon.TransactionLoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch", cb.Text, lbl_prodcuct_list.Text, _combobox, 1);
                    //2026
                }
            }

            else if (flag == 4)
            {
                
                LoadCostCenterMaster();
                
            }

            else if (flag == 5)
            {
                
                LoadWareHouseMaster();


            }

            else if (flag == 7)
            {
                try
                {
                    icomon.LoadTaxmasterForDgvCmb(ftax, "flview_taxmaster");

                }
                catch { }
            }


            if ((flag >= 1) && (flag <= 7))
            {
                if ((id == 0) || (id != 0))
                {

                    try
                    {
                        try
                        {
                            String mid = "";
                            String acctp = "";
                            String vales = "";
                            if (nameget != "")
                            {
                                vales = icomon.GetSavedDeatilsMaster(nameget, view);
                                if (vales != "")
                                {
                                    mid = icomon.Settingvalue(vales, "fmid=");
                                    acctp = icomon.Settingvalue(vales, "fAccType=");
                                }
                            }

                            if (id == 0)
                            {
                                cb.SelectedValue = mid;
                            }
                            else
                            {
                                cb.SelectedValue = id.ToString();
                            }

                            dgv_salinv.Rows[index].Cells["" + s + ""].Value = int.Parse(cb.SelectedValue.ToString());


                        }
                        catch
                        {
                            
                        }
                    }
                    catch
                    {

                    }

                }
            }


        }

        private void dgv_salinv_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
           
        }

        private void tabControl_header_KeyDown(object sender, KeyEventArgs e)
        {
           
        }

       
        private void tabControl_Body_KeyDown(object sender, KeyEventArgs e)
        {
            
            if ((e.Control) && (e.KeyCode == Keys.H))
            {
                txt_Invoice_No.Focus();

            }
            if ((e.Control) && (e.KeyCode == Keys.F))
            {
                if (footnme == "input12")
                {
                    txt_tcspercentage.Focus();
                }
                else if (footnme == "input13")
                {
                    txt_overalldis.Focus();
                }
                else if (footnme == "input14")
                {
                    txt_overallfreight.Focus();
                }
                else
                {
                    if (footnme != "")
                    {
                        TextBox txtbox = (TextBox)pnl_footer.Controls[footnme];

                        txtbox.Focus();
                    }
                }

            }
        }

        private void cmb_Place_fo_supply_Leave(object sender, EventArgs e)
        {
            
            
        }

        private void cmb_Place_fo_supply_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            if (txt_Invoice_No.Text.Trim() == "")
            {
                return;
            }

            printsetflg = 0;

            if (printflg == 0)
            {
                MessageBox.Show("You dont have rights to print this " + lab_invoice_no.Text + ".", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            else
            {
                if (loadingflag == 1)
                {
                    if (lbl_pending.Text == "Suspended")
                    {
                        return;
                    }
                    if (Editflg == 1)
                    {
                        
                        printsetflg=1;
                    }

                    
                    if (uroweditflag == 1)
                    {
                        DialogResult dialogresult = MessageBox.Show("Please Save Changes", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        if (dialogresult == DialogResult.OK)
                        {
                            return;
                        }
                        

                        uroweditflag = 0;

                        
                    }

                  
                    
                }
                else if (loadingflag == 0)
                {
                    if (saveflg == 1)
                    {
                        printsetflg = 1;
                    }
                }
                else if (loadingflag == 2)
                {
                    printsetflg = 1;
                }

                if (printsetflg == 1)
                {
                   

                    printsetflg = 0;

                    int idchk =  icomon.GetheaderID(txt_Invoice_No.Text.Trim(), vouchertype, finyid);

                    if (idchk <= 0)
                    {
                        MessageBox.Show("Please save and print");

                        return;
                    }
                 
                   if (voucherfdflg == 15 || voucherfdflg == 16)
                    {
                        
                            //paysign = accsign;


                            paydecimalzerovalue = decimalzerovalue;

                            //payacc = cmb_customer.SelectedValue.ToString();

                           // paydebitamnt = Double.Parse(dgv_salinv.Rows[0].Cells["fgross"].Value.ToString());
                            payrid = icomon.GetFirstRowFlagData(txt_Invoice_No.Text, vouchertype, finyid);
                           // paydate = dt_invoice_date.Value.ToString("yyyy-MM-dd");
                        
                    }

                    int findcmb_customer = 0;
                    try
                    {
                        findcmb_customer = int.Parse(cmb_customer.SelectedValue.ToString());
                    }
                    catch
                    {
                        findcmb_customer = 0;
                    }
                    
                    

                    frm_printsettings_choose printchoose = new frm_printsettings_choose(vouchertype, finyid, txt_Invoice_No.Text.Trim(), customtable, extratables);


                    DataTable findcustmerdetails;
                    if (findcmb_customer > 0)
                    {
                        findcustmerdetails = icomon.GetCustomerWiseMobileEmail(findcmb_customer);

                        if (findcustmerdetails.Rows.Count > 0)
                        {
                            printchoose.getcc = findcustmerdetails.Rows[0]["fcountrycode"].ToString();
                            printchoose.getmobile = findcustmerdetails.Rows[0]["fmobile"].ToString();
                            printchoose.getemail = findcustmerdetails.Rows[0]["femail"].ToString();

                        }
                    }

                    printchoose.ShowDialog();

                    btn_next.PerformClick();

                   
                    
                }
                
            }

        }

        private void cmb_costcenter_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void cmb_costcenter_Leave(object sender, EventArgs e)
        {
            if (costcenterflag == 0 || costcenterflag == 2)
            {
                if (costcenterwiseflg > 0)
                {
                    if (loadingflag == 0)
                    {
                        if (grpchk > 0)
                        {
                            costids = 0;
                            try
                            {
                                costids = int.Parse(cmb_costcenter.SelectedValue.ToString());
                            }
                            catch
                            {
                                costids = 0;
                            }

                            costcenlflag = 1;

                            
                            String vnumber = icomon.LoadVnoCostCenterWise(2, costids, vouchertype, finyid, txt_Invoice_No.Text);//load vno
                            txt_Invoice_No.Text = vnumber;
                        }
                    }
                }
            }
        }

        private void dgv_salinv_Validating(object sender, CancelEventArgs e)
        {

            
        }

        private void dgv_salinv_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                {
                    e.Cancel = false;
                    return;
                }

                // Only Product column
                if ((dgv_salinv.Columns[e.ColumnIndex].Name != "fprodid") && (dgv_salinv.Columns[e.ColumnIndex].Name != "fqty"))
                {
                    e.Cancel = false;
                    return;
                }

                // Only validate for Tab / Enter
                if (!validateWithKeyboard)
                {
                    e.Cancel = false;
                    return;
                }

                // =====================================================
                // CHECK ONLY e.FormattedValue
                // =====================================================

                string productText = Convert.ToString(e.FormattedValue);

                if (string.IsNullOrWhiteSpace(productText))
                {
                    
                    e.Cancel = true;
                    validateWithKeyboard = false;
                    return;
                }

                /*string QtyText = Convert.ToString(e.FormattedValue);
                try
                {
                    QtyText = (Math.Abs(Double.Parse(QtyText))).ToString();
                }
                catch
                {
                    QtyText = "";
                }
                String decival = icomon.LoadDecimalDGV(QtyText, dcm);
                if (string.IsNullOrWhiteSpace(decival))
                {
                    e.Cancel = true;
                    validateWithKeyboard = false;
                    return;
                }*/


                    // Product text exists
                    e.Cancel = false;
                validateWithKeyboard = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                e.Cancel = false;
                validateWithKeyboard = false;
            }
        }

        private void dgv_salinv_CellValidated(object sender, DataGridViewCellEventArgs e)
        {
            
          
        }

        private void dgv_salinv_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (editflag == 1)
            {

                dgv_salinv.CurrentCell = dgv_salinv.Rows[editindex].Cells["fqty"];
                
                dgv_salinv.BeginEdit(true);

                editflag =0;
            }

            
        }

        private void lbl_nextcustom1_Click(object sender, EventArgs e)
        {
            
            ArrowKeyTabControl(2);
        }

        private void lbl_nextcustom2_Click(object sender, EventArgs e)
        {
            
            ArrowKeyTabControl(2);
        }

        private void lbl_prev_attach_Click(object sender, EventArgs e)
        {
            
            ArrowKeyTabControl(1);
        }

        private void lbl_prev_custom2_Click(object sender, EventArgs e)
        {
            ArrowKeyTabControl(1);
        }

        private void lbl_prev_custom1_Click(object sender, EventArgs e)
        {
            ArrowKeyTabControl(1);
        }


        
        private void ClearDGV()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgv_salinv.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Value = "";
                }

                row.Cells["SNo"].Value = i;
                i++;
            }
        }
        

        
        private void ClearFooterLabel()
        {
            for (int i = 0; i <= 14; i++)
            {
                foreach (Control c in pnl_footer.Controls)
                {
                    if (c.GetType() == typeof(Label))
                    {
                        
                        if (c.Name == "linput" + i + "i")
                        {
                            c.Text = "";
                        }
                    }
                }
            }

            lbl_tcsperval.Text = "";
            lbl_overalldisperval.Text = "";
            lbl_overallfreightperval.Text = "";
                
        }

        

        private void frm_salinv_KeyDown(object sender, KeyEventArgs e)
        {
           
        }

        ToolTip t1 = new ToolTip();
        private void btn_save_MouseHover(object sender, EventArgs e)
        {
            
            
            

            icomon.TooltipButton(btn_save, "Alt+s", t1);
        }

        private void btn_prev_MouseHover(object sender, EventArgs e)
        {
            
            icomon.TooltipButton(btn_prev, "Alt+p", t1);
        }

        private void btn_next_MouseHover(object sender, EventArgs e)
        {
          
            icomon.TooltipButton(btn_next, "Alt+n", t1);
        }

        private void btn_print_MouseHover(object sender, EventArgs e)
        {
           
            icomon.TooltipButton(btn_print, "Alt+r", t1);
        }

        private void btn_clear_MouseHover(object sender, EventArgs e)
        {
           
            icomon.TooltipButton(btn_clear, "Alt+e", t1);
        }

        private void btn_delete_MouseHover(object sender, EventArgs e)
        {
            
            icomon.TooltipButton(btn_delete, "Alt+d", t1);
        }

        private void btn_suspend_MouseHover(object sender, EventArgs e)
        {
            
            icomon.TooltipButton(btn_suspend, "Alt+u", t1);
        }

        private void btn_close_MouseHover(object sender, EventArgs e)
        {
           
            icomon.TooltipButton(btn_close, "Alt+c", t1);
        }

        private void dgv_salinv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowindexvalue = 0;
            try
            {
                rowindexvalue = dgv_salinv.CurrentRow.Index;
            }
            catch
            {
                rowindexvalue = -1;
            }
            string dgvcolname = "";

            try
            {
                dgvcolname = dgv_salinv.Columns[e.ColumnIndex].Name;
            }
            catch
            {

            }

            

            if (dgvcolname == "fdesc")
            {
                if (rowindexvalue >= 0)
                {
                    String descfrom = "";
                    try
                    {
                        descfrom = dgv_salinv.Rows[rowindexvalue].Cells["fdesc"].Value.ToString();
                    }
                    catch
                    {
                        descfrom = "";
                    }

                    frm_Description formdesc = new frm_Description(descfrom);

                    formdesc.ShowDialog();

                    if (formdesc.descflg == 1)
                    {
                        dgv_salinv.Rows[rowindexvalue].Cells["fdesc"].Value = formdesc.desctext;
                    }
                }
            }

            
            if (dgvcolname == "flinkstatus0")
            {
                linkstatflg = 1;
                index = rowindexvalue;
                btn_link.PerformClick();
                linkstatflg = 0;
            }
            
        }

        private void dgv_salinv_MouseClick(object sender, MouseEventArgs e)
        {
           
        }

        private void cmb_currency_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                String mid = "";

                int id = 0;
                try
                {
                    id = int.Parse(cmb_currency.SelectedValue.ToString());
                }
                catch
                {
                    id = 0;
                }

                mid = id.ToString();

                
                icomon.GetCurrencyImage(button10, int.Parse(mid));
                



            }
            catch
            {

            }
        }

        private void btn_barcode_Click(object sender, EventArgs e)
        {
            



            if (printflg == 0)
            {
                MessageBox.Show("You dont have rights to barcode this " + lab_invoice_no.Text + ".", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }


            string cdflg = finyid.ToString();
            
            string vtype = vouchertype.ToString();
            int c = dgv_salinv.Columns.Count;



           
            

            
            Form barform = new frm_BrQr(dgv_salinv, txt_Invoice_No.Text, vtype, btn_barcode, cdflg);
            barform.ShowDialog();
        }

        private void frm_salinv_FormClosing(object sender, FormClosingEventArgs e)
        {

            
            if (clsflg == false)
            {
                
                if (uroweditflag == 1)
                {
                    DialogResult dialogresult = MessageBox.Show("Discard Changes?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.No)
                    {
                        e.Cancel = true;
                        
                    }
                    else
                    {
                        e.Cancel = false;
                    }
                }
                
            }
            
        }

        private void btn_link_Click(object sender, EventArgs e)
        {
            int fromindex = 0;
            int toindex = 0;

            int fromindex1 = 0;
            int toindex1 = 0;

            String flnk = "";
            String flnk1 = "";
            String flnk2 = "";
            int slnkflg = 0;
            string linkname = "";

            int customeronly = 0;
            int costcenteronly = 0;
            int warehouseonly = 0;
            int productonly = 0;

            int linkexc = 0;

            int customeronly1 = 0;
            int costcenteronly1 = 0;
            int warehouseonly1 = 0;
            int productonly1 = 0;

            String customeroly = "";
            String costcenteroly = "";
            String warehouseoly = "";
            String productoly = "";

            String customeroly1 = "";
            String costcenteroly1 = "";
            String warehouseoly1 = "";
            String productoly1 = "";

            String linkvalname = "";
            String linkvalname1 = "";

            int linkexeflg = 0;

            Double ftolerance = 0;
            Double ftolerance1 = 0;

            String linkqry = "";

            if ((voucherfdflg == 11) || (voucherfdflg == 2) || (voucherfdflg == 10) || (voucherfdflg == 1))
            {
                if (voucherfdflg == 11)
                {
                    
                        int lenb = icomon.LoadLinkEnable("1", "fenable");
                        if (lenb == 0)
                        {
                            return;
                        }
                        fromindex = 3501;
                        toindex = vouchertype;

                        flnk = "";

                        slnkflg = 0;

                        customeronly = icomon.LoadLinkEnable("1", "fcustomeronly");

                        if (customeronly == 1)
                        {
                            try
                            {
                                customeronly = int.Parse(cmb_customer.SelectedValue.ToString());
                            }
                            catch
                            {
                                customeronly = 0;
                            }

                            customeroly = " and Max(cte.fdebitacc)=" + customeronly + "";

                        }
                        costcenteronly = icomon.LoadLinkEnable("1", "fcostcenteronly");
                        if (costcenteronly == 1)
                        {
                            try
                            {
                                costcenteronly = int.Parse(cmb_costcenter.SelectedValue.ToString());
                            }
                            catch
                            {
                                costcenteronly = 0;
                            }

                            costcenteroly = " and Max(cte.fcostcenter)=" + costcenteronly + "";
                        }

                        warehouseonly = icomon.LoadLinkEnable("1", "fwarehouseonly");
                        if (warehouseonly == 1)
                        {
                            try
                            {
                                warehouseonly = int.Parse(cmb_warehouse.SelectedValue.ToString());
                            }
                            catch
                            {
                                warehouseonly = 0;
                            }

                            warehouseoly = " and Max(cte.fwarehouse)=" + warehouseonly + "";
                        }

                        productonly = icomon.LoadLinkEnable("1", "fproductonly");
                        if (productonly == 1)
                        {
                            try
                            {
                                productonly = int.Parse(dgv_salinv.Rows[index].Cells["fprodid"].Value.ToString());
                            }
                            catch
                            {
                                productonly = 0;
                            }

                            productoly = " and Max(cte.Product)=" + productonly + "";
                        }


                        linkexc = icomon.LoadLinkEnable("1", "flinkex");

                        linkvalname = icomon.LoadLinkVal("1", "flinkval");

                        ftolerance = icomon.LoadToleranceLink("1", "ftolerance");
                    
                    if (linkstatflg == 1)
                    {
                        toindex = 0;

                        int link = 0;
                        try
                        {
                            link = Convert.ToInt32(dgv_salinv.Rows[index].Cells["flink" + flnk + ""].Value.ToString());
                        }
                        catch
                        {
                            link = 0;
                        }

                        linkqry = "and flink" + flnk + "=" + link + "";

                        if (link == 0)
                        {
                            return;
                        }
                    }

                    
                }

                if (voucherfdflg == 2)
                {
                    fromindex = 3301;
                    toindex = vouchertype;

                    fromindex1 = 3401;
                    toindex1 = vouchertype;
                    
                        String lid = "";

                        lid = "2";

                        int lenb = icomon.LoadLinkEnable(lid, "fenable");
                        if (lenb == 0)
                        {
                            flnk1 = "";
                        }
                        else
                        {
                            flnk1 = "1";
                        }

                        linkexc = icomon.LoadLinkEnable(lid, "flinkex");

                        linkvalname = icomon.LoadLinkVal(lid, "flinkval");

                        ftolerance = icomon.LoadToleranceLink(lid, "ftolerance");

                        customeronly = icomon.LoadLinkEnable(lid, "fcustomeronly");

                        if (customeronly == 1)
                        {
                            try
                            {
                                customeronly = int.Parse(cmb_customer.SelectedValue.ToString());
                            }
                            catch
                            {
                                customeronly = 0;
                            }

                            customeroly = " and Max(cte.fdebitacc)=" + customeronly + "";

                        }
                        costcenteronly = icomon.LoadLinkEnable(lid, "fcostcenteronly");
                        if (costcenteronly == 1)
                        {
                            try
                            {
                                costcenteronly = int.Parse(cmb_costcenter.SelectedValue.ToString());
                            }
                            catch
                            {
                                costcenteronly = 0;
                            }

                            costcenteroly = " and Max(cte.fcostcenter)=" + costcenteronly + "";
                        }

                        warehouseonly = icomon.LoadLinkEnable(lid, "fwarehouseonly");
                        if (warehouseonly == 1)
                        {
                            try
                            {
                                warehouseonly = int.Parse(cmb_warehouse.SelectedValue.ToString());
                            }
                            catch
                            {
                                warehouseonly = 0;
                            }

                            warehouseoly = " and Max(cte.fwarehouse)=" + warehouseonly + "";
                        }
                        productonly = icomon.LoadLinkEnable(lid, "fproductonly");
                        if (productonly == 1)
                        {
                            try
                            {
                                productonly = int.Parse(dgv_salinv.Rows[index].Cells["fprodid"].Value.ToString());
                            }
                            catch
                            {
                                productonly = 0;
                            }

                            productoly = " and Max(cte.Product)=" + productonly + "";
                        }

                       
                        
                        String lid1 = "";
                        lid1 = "3";
                        int lenb1 = icomon.LoadLinkEnable(lid1, "fenable");
                        if (lenb1 == 0)
                        {
                            flnk2 = "";
                        }
                        else
                        {
                            flnk2 = "2";
                        }


                        if (lenb1 == 0 && lenb == 0)
                        {
                            return;
                        }
                        int linkexc1 = icomon.LoadLinkEnable(lid1, "flinkex");

                        linkvalname1 = icomon.LoadLinkVal(lid1, "flinkval");

                        ftolerance1 = icomon.LoadToleranceLink(lid1, "ftolerance");

                        customeronly1 = icomon.LoadLinkEnable(lid1, "fcustomeronly");

                        if (customeronly1 == 1)
                        {
                            try
                            {
                                customeronly1 = int.Parse(cmb_customer.SelectedValue.ToString());
                            }
                            catch
                            {
                                customeronly1 = 0;
                            }

                            customeroly1 = " and Max(cte.fdebitacc)=" + customeronly1 + "";

                        }
                        costcenteronly1 = icomon.LoadLinkEnable(lid1, "fcostcenteronly");
                        if (costcenteronly1 == 1)
                        {
                            try
                            {
                                costcenteronly1 = int.Parse(cmb_costcenter.SelectedValue.ToString());
                            }
                            catch
                            {
                                costcenteronly1 = 0;
                            }

                            costcenteroly1 = " and Max(cte.fcostcenter)=" + costcenteronly1 + "";
                        }

                        warehouseonly1 = icomon.LoadLinkEnable(lid1, "fwarehouseonly");
                        if (warehouseonly1 == 1)
                        {
                            try
                            {
                                warehouseonly1 = int.Parse(cmb_warehouse.SelectedValue.ToString());
                            }
                            catch
                            {
                                warehouseonly1 = 0;
                            }

                            warehouseoly1 = " and Max(cte.fwarehouse)=" + warehouseonly1 + "";
                        }
                        productonly1 = icomon.LoadLinkEnable(lid1, "fproductonly");
                        if (productonly1 == 1)
                        {
                            try
                            {
                                productonly1 = int.Parse(dgv_salinv.Rows[index].Cells["fprodid"].Value.ToString());
                            }
                            catch
                            {
                                productonly1 = 0;
                            }

                            productoly1 = " and Max(cte.Product)=" + productonly1 + "";
                        }

                        

                        if (linkexc1 != 0)
                        {
                            linkexeflg = 1;
                        }



                        slnkflg = 1;
                   

                    if (linkstatflg == 1)
                    {
                        flnk1 = "1";

                        toindex = 0;

                        int link = 0;
                        try
                        {
                            link = Convert.ToInt32(dgv_salinv.Rows[index].Cells["flink" + flnk1 + ""].Value.ToString());
                        }
                        catch
                        {
                            link = 0;
                        }

                        linkqry = "and flink" + flnk1 + "=" + link + "";

                        slnkflg = 2;

                        if (link == 0)
                        {
                            fromindex = fromindex1;

                            flnk1 = "2";

                            try
                            {
                                link = Convert.ToInt32(dgv_salinv.Rows[index].Cells["flink" + flnk2 + ""].Value.ToString());
                            }
                            catch
                            {
                                link = 0;
                            }

                            if (link == 0)
                            {
                                return;
                            }

                            linkqry = "and flink" + flnk2 + "=" + link + "";
                        }
                    }
                }

                if (voucherfdflg == 10)
                {
                    fromindex = 501;
                    toindex = vouchertype;

                    
                        int lenb = icomon.LoadLinkEnable("5", "fenable");
                        if (lenb == 0)
                        {
                            return;
                        }

                        flnk1 = "3";

                        slnkflg = 2;

                        customeronly = icomon.LoadLinkEnable("5", "fcustomeronly");

                        if (customeronly == 1)
                        {
                            try
                            {
                                customeronly = int.Parse(cmb_customer.SelectedValue.ToString());
                            }
                            catch
                            {
                                customeronly = 0;
                            }

                            customeroly = " and Max(cte.fdebitacc)=" + customeronly + "";

                        }
                        costcenteronly = icomon.LoadLinkEnable("5", "fcostcenteronly");
                        if (costcenteronly == 1)
                        {
                            try
                            {
                                costcenteronly = int.Parse(cmb_costcenter.SelectedValue.ToString());
                            }
                            catch
                            {
                                costcenteronly = 0;
                            }

                            costcenteroly = " and Max(cte.fcostcenter)=" + costcenteronly + "";
                        }

                        warehouseonly = icomon.LoadLinkEnable("5", "fwarehouseonly");
                        if (warehouseonly == 1)
                        {
                            try
                            {
                                warehouseonly = int.Parse(cmb_warehouse.SelectedValue.ToString());
                            }
                            catch
                            {
                                warehouseonly = 0;
                            }

                            warehouseoly = " and Max(cte.fwarehouse)=" + warehouseonly + "";
                        }
                        productonly = icomon.LoadLinkEnable("5", "fproductonly");
                        if (productonly == 1)
                        {
                            try
                            {
                                productonly = int.Parse(dgv_salinv.Rows[index].Cells["fprodid"].Value.ToString());
                            }
                            catch
                            {
                                productonly = 0;
                            }

                            productoly = " and Max(cte.Product)=" + productonly + "";
                        }


                        linkexc = icomon.LoadLinkEnable("5", "flinkex");

                        linkvalname = icomon.LoadLinkVal("5", "flinkval");

                        ftolerance = icomon.LoadToleranceLink("5", "ftolerance");

                    
                    if (linkstatflg == 1)
                    {
                        toindex = 0;

                        int link = 0;
                        try
                        {
                            link = Convert.ToInt32(dgv_salinv.Rows[index].Cells["flink" + flnk1 + ""].Value.ToString());
                        }
                        catch
                        {
                            link = 0;
                        }

                        if (link == 0)
                        {
                            return;
                        }

                        linkqry = "and flink" + flnk1 + "=" + link + "";
                    }
                    
                }

                if (voucherfdflg == 1)
                {
                    fromindex = 501;
                    toindex = vouchertype;

                    fromindex1 = 601;
                    toindex1 = vouchertype;

                    
                        String lid = "";

                        lid = "4";
                        int lenb = icomon.LoadLinkEnable(lid, "fenable");
                        if (lenb == 0)
                        {
                            flnk1 = "";
                        }
                        else
                        {
                            flnk1 = "3";
                        }

                        ftolerance = icomon.LoadToleranceLink(lid, "ftolerance");

                        

                        int lenb1 = icomon.LoadLinkEnable("6", "fenable");
                        if (lenb1 != 0)
                        {


                            fromindex = fromindex1;
                            toindex = toindex1;

                            fromindex1 = 0;
                            toindex1 = 0;

                            if (lenb1 == 0)
                            {
                                flnk1 = "";
                            }
                            else
                            {
                                flnk1 = "4";
                            }

                            lid = "6";

                            ftolerance = icomon.LoadToleranceLink(lid, "ftolerance");

                            
                        }
                        if (lenb == 0 && lenb1 == 0)
                        {
                            return;
                        }


                        slnkflg = 2;


                        customeronly = icomon.LoadLinkEnable(lid, "fcustomeronly");

                        if (customeronly == 1)
                        {
                            try
                            {
                                customeronly = int.Parse(cmb_customer.SelectedValue.ToString());
                            }
                            catch
                            {
                                customeronly = 0;
                            }

                            customeroly = " and Max(cte.fdebitacc)=" + customeronly + "";

                        }
                        costcenteronly = icomon.LoadLinkEnable(lid, "fcostcenteronly");
                        if (costcenteronly == 1)
                        {
                            try
                            {
                                costcenteronly = int.Parse(cmb_costcenter.SelectedValue.ToString());
                            }
                            catch
                            {
                                costcenteronly = 0;
                            }

                            costcenteroly = " and Max(cte.fcostcenter)=" + costcenteronly + "";
                        }

                        warehouseonly = icomon.LoadLinkEnable(lid, "fwarehouseonly");
                        if (warehouseonly == 1)
                        {
                            try
                            {
                                warehouseonly = int.Parse(cmb_warehouse.SelectedValue.ToString());
                            }
                            catch
                            {
                                warehouseonly = 0;
                            }

                            warehouseoly = " and Max(cte.fwarehouse)=" + warehouseonly + "";
                        }

                        productonly = icomon.LoadLinkEnable(lid, "fproductonly");
                        if (productonly == 1)
                        {
                            try
                            {
                                productonly = int.Parse(dgv_salinv.Rows[index].Cells["fprodid"].Value.ToString());
                            }
                            catch
                            {
                                productonly = 0;
                            }

                            productoly = " and Max(cte.Product)=" + productonly + "";
                        }


                        linkexc = icomon.LoadLinkEnable(lid, "flinkex");

                        linkvalname = icomon.LoadLinkVal(lid, "flinkval");


                        if (linkstatflg == 1)
                        {
                            flnk1 = "3";

                            toindex = 0;

                            int link = 0;
                            try
                            {
                                link = Convert.ToInt32(dgv_salinv.Rows[index].Cells["flink" + flnk1 + ""].Value.ToString());
                            }
                            catch
                            {
                                link = 0;
                            }

                            linkqry = "and flink" + flnk1 + "=" + link + "";

                            if (link == 0)
                            {
                                flnk1 = "4";

                                fromindex = fromindex1;

                                link = 0;
                                try
                                {
                                    link = Convert.ToInt32(dgv_salinv.Rows[index].Cells["flink" + flnk1 + ""].Value.ToString());
                                }
                                catch
                                {
                                    link = 0;
                                }

                                if (link == 0)
                                {
                                    return;
                                }

                                linkqry = "and flink" + flnk1 + "=" + link + "";
                            }

                        }
                    
                    
                }
                
                try
                {
                    
                        int prid = 0;
                        try
                        {
                            prid = Convert.ToInt32(dgv_salinv.Rows[index].Cells["fprodid"].Value.ToString());
                        }
                        catch
                        {
                            prid = 0;
                        }

                        Double qty = 0;
                        try
                        {
                            qty = Convert.ToDouble(dgv_salinv.Rows[index].Cells["" + linkvalname + ""].Value.ToString());

                        }
                        catch
                        {
                            qty = 0;
                        }



                        if ((linkqty != qty) || (qty == 0))
                        {

                            String gbid = icomon.GetVoucherBid(txt_Invoice_No.Text.Trim(), vouchertype, finyid);

                            if (gbid == "")
                            {
                                gbid = "0";
                            }

                            frm_pending frmp = new frm_pending(slnkflg, dgv_salinv, index, fromindex, toindex, flnk, flnk1, flnk2, fromindex1, toindex1, costcenteroly, customeroly, costcenteroly1, customeroly1, warehouseoly, warehouseoly1, productoly, productoly1, linkvalname, linkvalname1, linkstatflg, linkqry, gbid);
                            frmp.ShowDialog();


                            if (linkstatflg == 0)
                            {

                                if (frmp.sflag == 1)
                                {



                                    if (qty == 0 && prid == 0)
                                    {
                                        int rowind = 0;

                                        rowind = frmp.lrow;

                                        if (slnkflg == 0)
                                        {
                                            linkname = "flink";
                                        }
                                        else
                                        {
                                            for (int p = 0; p < frmp.dgv_linksearch.Columns.Count; p++)
                                            {
                                                String fieldtype = icomon.SettingValueForFieldType("flink", frmp.dgv_linksearch.Columns[p].Name);
                                                if (fieldtype != "")
                                                {
                                                    linkname = "flink" + fieldtype + "";

                                                    break;
                                                }
                                            }
                                        }



                                        for (int p = 0; p < frmp.dgv_linksearch.Rows.Count; p++)
                                        {

                                            if (frmp.dgv_linksearch.Rows[p].Selected == true)
                                            {
                                                if (frmp.lrow >= 0)
                                                {


                                                    dgv_salinv.Rows[rowind].Cells["fprodid"].Value = frmp.dgv_linksearch.Rows[p].Cells["fprodid"].Value;

                                                    prid = Convert.ToInt32(frmp.dgv_linksearch.Rows[p].Cells["fprodid"].Value);

                                                    dgv_salinv.Rows[rowind].Cells["fqty"].Value = frmp.dgv_linksearch.Rows[p].Cells["Quantity"].Value;

                                                    dgv_salinv.Rows[rowind].Cells["frate"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["frate"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["fgross"].Value = icomon.LoadDecimalDGV((Convert.ToDouble(frmp.dgv_linksearch.Rows[p].Cells["Quantity"].Value) * Convert.ToDouble(frmp.dgv_linksearch.Rows[p].Cells["frate"].Value)).ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["fdisper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fdisper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["fpackingper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fpackingper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["ffreightper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["ffreightper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["fcgstper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fcgstper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["fsgstper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fsgstper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["figstper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["figstper"].Value.ToString(), decimalzerovalue);

                                                    int taxx = Convert.ToInt32(frmp.dgv_linksearch.Rows[p].Cells["ftax"].Value);

                                                    dgv_salinv.Rows[rowind].Cells["ftax"].Value = taxx;

                                                    int unitt = 0;

                                                    unitt = int.Parse(frmp.dgv_linksearch.Rows[p].Cells["funit"].Value.ToString());

                                                    icomon.LoadUnitmasterForDgvCmb(prid, dgv_salinv, rowind, unitt);

                                                    int baseunit = icomon.GetUnitForProduct(prid, "funit1");

                                                    if (baseunit != 0)
                                                    {
                                                        dgv_salinv.Rows[rowind].Cells["fbaseunit"].Value = baseunit;
                                                    }


                                                    int unitsp = 0;

                                                    if ((voucherfdflg == 1) || (voucherfdflg == 7))
                                                    {
                                                        unitsp = icomon.GetUnitForProduct(prid, "funit2");
                                                    }

                                                    else if ((voucherfdflg == 2) || (voucherfdflg == 3) || (voucherfdflg == 8))
                                                    {

                                                        unitsp = icomon.GetUnitForProduct(prid, "funit3");
                                                    }
                                                    else 
                                                    {
                                                        unitsp = baseunit;
                                                    }
                                                    try
                                                    {

                                                        String unitid = icomon.LoadSalesUnitInUnitDgv(prid, unitt);

                                                        icomon.SettingvalueForUnit(prid, unitid, "=", dgv_salinv, rowind, decimalzerovalue);
                                                    }
                                                    catch
                                                    {

                                                    }



                                                    try
                                                    {
                                                        dgv_salinv.Rows[rowind].Cells["" + linkname + ""].Value = frmp.dgv_linksearch.Rows[p].Cells["" + linkname + ""].Value;
                                                    }
                                                    catch
                                                    {

                                                    }
                                                    try
                                                    {
                                                        dgv_salinv.Rows[rowind].Cells["flinkstatus0"].Value = frmp.dgv_linksearch.Rows[p].Cells["flinkstatus"].Value;
                                                    }
                                                    catch
                                                    {

                                                    }


                                                    try
                                                    {
                                                        String desctext = "";
                                                        try
                                                        {
                                                            desctext = dgv_salinv.Rows[rowind].Cells["fdesc"].Value.ToString();
                                                        }
                                                        catch
                                                        {
                                                            desctext = "";
                                                        }

                                                        if (desctext == "")
                                                        {

                                                            String description = icomon.GetDescriptionString("fl_productmaster", prid, "fprintname");

                                                            dgv_salinv.Rows[rowind].Cells["fdesc"].Value = description;
                                                        }
                                                    }
                                                    catch
                                                    {
                                                        dgv_salinv.Rows[rowind].Cells["fdesc"].Value = "";
                                                    }


                                                    rowind = rowind + 1;

                                                }

                                            }
                                        }
                                    }
                                }
                                else if (frmp.sflag == 2)
                                {
                                    if (qty == 0 && prid == 0)
                                    {
                                        int rowind = 0;

                                        rowind = frmp.lrow;

                                        if (slnkflg == 0)
                                        {
                                            linkname = "flink";
                                        }
                                        else
                                        {
                                            for (int p = 0; p < frmp.dgv_linksearch.Columns.Count; p++)
                                            {
                                                String fieldtype = icomon.SettingValueForFieldType("flink", frmp.dgv_linksearch.Columns[p].Name);
                                                if (fieldtype != "")
                                                {
                                                    linkname = "flink" + fieldtype + "";

                                                    break;
                                                }
                                            }
                                        }

                                        for (int p = 0; p < frmp.dgv_linksearch.Rows.Count; p++)
                                        {
                                            if (frmp.dgv_linksearch.Rows[p].Selected == true)
                                            {

                                                if (frmp.lrow >= 0)
                                                {

                                                    dgv_salinv.Rows[rowind].Cells["fprodid"].Value = frmp.dgv_linksearch.Rows[p].Cells["fprodid"].Value;

                                                    prid = Convert.ToInt32(frmp.dgv_linksearch.Rows[p].Cells["fprodid"].Value);

                                                    dgv_salinv.Rows[rowind].Cells["fqty"].Value = frmp.dgv_linksearch.Rows[p].Cells["Quantity"].Value;

                                                    dgv_salinv.Rows[rowind].Cells["frate"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["frate"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["fgross"].Value = icomon.LoadDecimalDGV((Convert.ToDouble(frmp.dgv_linksearch.Rows[p].Cells["Quantity"].Value) * Convert.ToDouble(frmp.dgv_linksearch.Rows[p].Cells["frate"].Value)).ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["fdisper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fdisper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["fpackingper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fpackingper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["ffreightper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["ffreightper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["fcgstper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fcgstper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["fsgstper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fsgstper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[rowind].Cells["figstper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["figstper"].Value.ToString(), decimalzerovalue);

                                                    int taxx = Convert.ToInt32(frmp.dgv_linksearch.Rows[p].Cells["ftax"].Value);

                                                    dgv_salinv.Rows[rowind].Cells["ftax"].Value = taxx;

                                                    int unitt = 0;

                                                    unitt = int.Parse(frmp.dgv_linksearch.Rows[p].Cells["funit"].Value.ToString());

                                                    icomon.LoadUnitmasterForDgvCmb(prid, dgv_salinv, rowind, unitt);

                                                    int baseunit = icomon.GetUnitForProduct(prid, "funit1");

                                                    if (baseunit != 0)
                                                    {
                                                        dgv_salinv.Rows[rowind].Cells["fbaseunit"].Value = baseunit;
                                                    }


                                                    int unitsp = 0;

                                                    if ((voucherfdflg == 1) || (voucherfdflg == 7))
                                                    {
                                                        unitsp = icomon.GetUnitForProduct(prid, "funit2");
                                                    }

                                                    else if ((voucherfdflg == 2) || (voucherfdflg == 3) || (voucherfdflg == 8))
                                                    {

                                                        unitsp = icomon.GetUnitForProduct(prid, "funit3");
                                                    }
                                                    else 
                                                    {
                                                        unitsp = baseunit;
                                                    }
                                                    try
                                                    {

                                                        String unitid = icomon.LoadSalesUnitInUnitDgv(prid, unitt);

                                                        icomon.SettingvalueForUnit(prid, unitid, "=", dgv_salinv, rowind, decimalzerovalue);
                                                    }
                                                    catch
                                                    {

                                                    }



                                                    try
                                                    {
                                                        dgv_salinv.Rows[rowind].Cells["" + linkname + ""].Value = frmp.dgv_linksearch.Rows[p].Cells["" + linkname + ""].Value;
                                                    }
                                                    catch
                                                    {

                                                    }
                                                    try
                                                    {
                                                        dgv_salinv.Rows[rowind].Cells["flinkstatus0"].Value = frmp.dgv_linksearch.Rows[p].Cells["flinkstatus"].Value;
                                                    }
                                                    catch
                                                    {

                                                    }


                                                    try
                                                    {
                                                        String desctext = "";
                                                        try
                                                        {
                                                            desctext = dgv_salinv.Rows[rowind].Cells["fdesc"].Value.ToString();
                                                        }
                                                        catch
                                                        {
                                                            desctext = "";
                                                        }

                                                        if (desctext == "")
                                                        {

                                                            String description = icomon.GetDescriptionString("fl_productmaster", prid, "fprintname");

                                                            dgv_salinv.Rows[rowind].Cells["fdesc"].Value = description;
                                                        }
                                                    }
                                                    catch
                                                    {
                                                        dgv_salinv.Rows[rowind].Cells["fdesc"].Value = "";
                                                    }



                                                    rowind = rowind + 1;

                                                }


                                            }

                                        }
                                    }
                                }
                                else
                                {
                                    if (qty == 0)
                                    {
                                        if (frmp.searchvoucherno != "")
                                        {
                                            int lflg = 0;

                                            if (slnkflg == 0)
                                            {
                                                linkname = "flink";
                                            }
                                            else
                                            {
                                                for (int p = 0; p < frmp.dgv_linksearch.Columns.Count; p++)
                                                {
                                                    String fieldtype = icomon.SettingValueForFieldType("flink", frmp.dgv_linksearch.Columns[p].Name);
                                                    if (fieldtype != "")
                                                    {
                                                        linkname = "flink" + fieldtype + "";

                                                        break;
                                                    }
                                                }
                                            }

                                            for (int p = 0; p < frmp.dgv_linksearch.Rows.Count; p++)
                                            {
                                                if (frmp.dgv_linksearch.Rows[p].Selected == true)
                                                {
                                                    lflg = 1;


                                                    dgv_salinv.Rows[index].Cells["fprodid"].Value = frmp.dgv_linksearch.Rows[p].Cells["fprodid"].Value;

                                                    prid = Convert.ToInt32(frmp.dgv_linksearch.Rows[p].Cells["fprodid"].Value);

                                                    dgv_salinv.Rows[index].Cells["fqty"].Value = frmp.dgv_linksearch.Rows[p].Cells["Quantity"].Value;

                                                    dgv_salinv.Rows[index].Cells["frate"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["frate"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[index].Cells["fgross"].Value = icomon.LoadDecimalDGV((Convert.ToDouble(frmp.dgv_linksearch.Rows[p].Cells["Quantity"].Value) * Convert.ToDouble(frmp.dgv_linksearch.Rows[p].Cells["frate"].Value)).ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[index].Cells["fdisper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fdisper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[index].Cells["fpackingper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fpackingper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[index].Cells["ffreightper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["ffreightper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[index].Cells["fcgstper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fcgstper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[index].Cells["fsgstper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["fsgstper"].Value.ToString(), decimalzerovalue);

                                                    dgv_salinv.Rows[index].Cells["figstper"].Value = icomon.LoadDecimalDGV(frmp.dgv_linksearch.Rows[p].Cells["figstper"].Value.ToString(), decimalzerovalue);

                                                    int taxx = Convert.ToInt32(frmp.dgv_linksearch.Rows[p].Cells["ftax"].Value);

                                                    dgv_salinv.Rows[index].Cells["ftax"].Value = taxx;

                                                    int unitt = 0;

                                                    unitt = int.Parse(frmp.dgv_linksearch.Rows[p].Cells["funit"].Value.ToString());

                                                    icomon.LoadUnitmasterForDgvCmb(prid, dgv_salinv, index, unitt);

                                                    int baseunit = icomon.GetUnitForProduct(prid, "funit1");

                                                    if (baseunit != 0)
                                                    {
                                                        dgv_salinv.Rows[index].Cells["fbaseunit"].Value = baseunit;
                                                    }


                                                    int unitsp = 0;

                                                    if ((voucherfdflg == 1) || (voucherfdflg == 7))
                                                    {
                                                        unitsp = icomon.GetUnitForProduct(prid, "funit2");
                                                    }

                                                    else if ((voucherfdflg == 2) || (voucherfdflg == 3) || (voucherfdflg == 8))
                                                    {

                                                        unitsp = icomon.GetUnitForProduct(prid, "funit3");
                                                    }
                                                    else 
                                                    {
                                                        unitsp = baseunit;
                                                    }
                                                    try
                                                    {

                                                        String unitid = icomon.LoadSalesUnitInUnitDgv(prid, unitt);

                                                        icomon.SettingvalueForUnit(prid, unitid, "=", dgv_salinv, index, decimalzerovalue);
                                                    }
                                                    catch
                                                    {

                                                    }



                                                    try
                                                    {
                                                        dgv_salinv.Rows[index].Cells["" + linkname + ""].Value = frmp.dgv_linksearch.Rows[p].Cells["" + linkname + ""].Value;
                                                    }
                                                    catch
                                                    {

                                                    }
                                                    try
                                                    {
                                                        dgv_salinv.Rows[index].Cells["flinkstatus0"].Value = frmp.dgv_linksearch.Rows[p].Cells["flinkstatus"].Value;
                                                    }
                                                    catch
                                                    {

                                                    }


                                                    try
                                                    {
                                                        String desctext = "";
                                                        try
                                                        {
                                                            desctext = dgv_salinv.Rows[index].Cells["fdesc"].Value.ToString();
                                                        }
                                                        catch
                                                        {
                                                            desctext = "";
                                                        }

                                                        if (desctext == "")
                                                        {

                                                            String description = icomon.GetDescriptionString("fl_productmaster", prid, "fprintname");

                                                            dgv_salinv.Rows[index].Cells["fdesc"].Value = description;
                                                        }
                                                    }
                                                    catch
                                                    {
                                                        dgv_salinv.Rows[index].Cells["fdesc"].Value = "";
                                                    }

                                                }

                                                if (lflg == 1)
                                                {
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (frmp.searchvoucherno != "")
                                        {
                                            if (slnkflg == 0)
                                            {
                                                linkname = "flink";
                                            }
                                            else
                                            {
                                                for (int p = 0; p < frmp.dgv_linksearch.Columns.Count; p++)
                                                {
                                                    String fieldtype = icomon.SettingValueForFieldType("flink", frmp.dgv_linksearch.Columns[p].Name);
                                                    if (fieldtype != "")
                                                    {
                                                        linkname = "flink" + fieldtype + "";

                                                        break;
                                                    }
                                                }
                                            }

                                            for (int p = 0; p < frmp.dgv_linksearch.Rows.Count; p++)
                                            {
                                                if (frmp.dgv_linksearch.Rows[p].Selected == true)
                                                {

                                                    if ((linkexc == 1) || (linkexeflg == 1))
                                                    {
                                                        if ((linkname == "flink2") && (voucherfdflg == 2))
                                                        {
                                                            ftolerance = ftolerance1;
                                                        }
                                                        if (((qty > Convert.ToDouble(frmp.dgv_linksearch.Rows[p].Cells["Quantity"].Value)) && (qty > (Convert.ToDouble(frmp.dgv_linksearch.Rows[p].Cells["Quantity"].Value) + ftolerance))) || (Convert.ToDouble(frmp.dgv_linksearch.Rows[p].Cells["Quantity"].Value) == 0))
                                                        {
                                                            dgv_salinv.Rows[index].Cells["" + linkname + ""].Value = 0;

                                                            MessageBox.Show("Exceed the Quantity Value", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                                            return;
                                                        }
                                                    }

                                                    if (voucherfdflg == 2)
                                                    {
                                                        dgv_salinv.Rows[index].Cells["flink1"].Value = 0;

                                                        dgv_salinv.Rows[index].Cells["flink2"].Value = 0;

                                                        dgv_salinv.Rows[index].Cells["flinkstatus0"].Value = "";
                                                    }

                                                }
                                            }

                                            dgv_salinv.Rows[index].Cells["" + linkname + ""].Value = frmp.searchvoucherno;


                                            try
                                            {
                                                dgv_salinv.Rows[index].Cells["flinkstatus0"].Value = frmp.LinkStatus;


                                            }
                                            catch
                                            {

                                            }
                                        }
                                    }
                                }
                            }
                        }
                    
                }
                catch
                {

                }
            }
        }

        private void dgv_salinv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;

            if ((voucherfdflg == 15) || (voucherfdflg == 16) || (voucherfdflg == 17))
            {
                if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
                {

                    date = "";
                    try
                    {
                        date = dt_invoice_date.Value.ToString("yyyy-MM-dd");
                    }
                    catch
                    {

                        MessageBox.Show("Date Error");

                        return;
                    }


                    duedate = "";
                    try
                    {
                        duedate = dt_duedate.Value.ToString("yyyy-MM-dd");
                    }
                    catch
                    {

                        MessageBox.Show("Duedate Error");

                        return;
                    }

                    int billwiseflag = 0;
                    String refstr = "";
                    String DueDatestr = "";
                    
                    
                    
                    int newrefflg = 0;
                    int onaccrefflg = 0;
                    int dgvamtrefflg = 0;
                    int reftype = 0;
                    String refvvalue = "";
                    String refformula = "";
                    String tdspayrec_str = "";
                    String debamtpayrec_str = "";
                    String tdsvalue = "";
                    String debitvalue = "";
                    String Adjamtvalue = "";
                    String chkstring = "";

                    if (custmerflag == 0)
                    {
                        int custmeracc = 0;
                        try
                        {
                            custmeracc = int.Parse(cmb_customer.SelectedValue.ToString());

                          
                        }
                        catch
                        {
                            custmeracc = 0;
                        }

                        int costid = 0;
                        try
                        {
                            costid = int.Parse(cmb_costcenter.SelectedValue.ToString());
                        }
                        catch
                        {
                            costid = 0;
                        }

                        debitamount = 0;
                        try
                        {
                            debitamount = Double.Parse(dgv_salinv.Rows[e.RowIndex].Cells["fgross"].Value.ToString());

                            
                        }
                        catch
                        {
                            debitamount = 0;
                        }

                        if (grosspayrecflg == 1)
                        {
                            debitamount = 0;
                        }

                        Double tds = 0;
                        try
                        {
                            tds = Double.Parse(dgv_salinv.Rows[e.RowIndex].Cells["fdisper"].Value.ToString());
                        }
                        catch
                        {
                            tds = 0;
                        }

                        Double Debitamt = 0;
                        try
                        {
                            Debitamt = Double.Parse(dgv_salinv.Rows[e.RowIndex].Cells["fdisvalueper"].Value.ToString());
                        }
                        catch
                        {
                            Debitamt = 0;
                        }

                        

                        int rid = 0;
                        if (loadingflag == 1)
                        {
                            try
                            {
                                rid = icomon.GetFirstRowFlagData(txt_Invoice_No.Text, vouchertype, finyid);

                              
                            }
                            catch
                            {
                                rid = 0;
                            }
                        }
                        else
                        {
                            rid = 0;
                        }


                        int acctye = icomon.GetSavedDeatilsMasterActype(custmeracc, "flview_accountmaster");

                        if ((acctye == 7) || (acctye == 8) || (acctye == 9))
                        {
                            if (chk_update_finance.Checked == true)
                            {

                                Frm_billadjustment billajust = new Frm_billadjustment(rid, accsign, debitamount, custmeracc, date, duedate, costid);


                                billajust.txt_amnt.Text = icomon.LoadDecimalDGV(debitamount.ToString(), decimalzerovalue);
                                billajust.txt_decimalpoint.Text = decimalzerovalue;

                                billajust.flgchk = 1;

                                billajust.indexx = e.RowIndex;



                                String get_string = "";
                                try
                                {
                                    get_string = Convert.ToString(dgv_salinv.Rows[e.RowIndex].Cells["faddition1"].Value);
                                }
                                catch
                                {
                                    get_string = "";
                                }

                                String chkaccid = icomon.PrintRemoveTextboxSettings(get_string, "accid=", ";");

                                chkaccid = chkaccid.Replace(@";", string.Empty);

                                chkaccid = chkaccid.Replace(@"accid=", string.Empty);

                                if (chkaccid != custmeracc.ToString())
                                {

                                    dgv_salinv.Rows[e.RowIndex].Cells["faddition1"].Value = "";

                                    get_string = "";

                                    dgv_salinv.Rows[e.RowIndex].Cells["faddition2"].Value = "";
                                }


                                billajust.Get_string = get_string;

                                billajust.tds = tds;
                                billajust.debitamt = Debitamt;


                                String get_string_no = "0";
                                try
                                {
                                    get_string_no = Convert.ToString(dgv_salinv.Rows[e.RowIndex].Cells["faddition2"].Value);
                                }
                                catch
                                {
                                    get_string_no = "0";
                                }

                                billajust.Get_string_id = get_string_no;

                                billajust.tdsdbtamtflg = grosspayrecflg;

                                billajust.ShowDialog();

                                if (billajust.cancelflag == 1)
                                {

                                    refvvalue = billajust.totstr;
                                    newrefflg = billajust.newrefflag;
                                    onaccrefflg = billajust.onaccflag;
                                    dgvamtrefflg = billajust.dgvamtflag;
                                    refformula = billajust.drcr;
                                    refstr = billajust.refstr;
                                    DueDatestr = billajust.Datestr;

                                    tdspayrec_str = billajust.tdspayrecstr;
                                    debamtpayrec_str = billajust.debamtpayrecstr;

                                    tdsvalue = billajust.tdsvalue;
                                    debitvalue = billajust.debitvalue;
                                    Adjamtvalue = billajust.Adjamtvalue;
                                    chkstring = billajust.chkstring;

                                    dgv_salinv.Rows[e.RowIndex].Cells["faddition1"].Value = "refvvalue=" + refvvalue + ";" + "newrefflg=" + newrefflg + ";" + "onaccrefflg=" + onaccrefflg + ";" + "dgvamtrefflg=" + dgvamtrefflg + ";" + "refformula=" + refformula + ";" + "refstr=" + refstr + ";" + "DueDatestr=" + DueDatestr + ";" + "tds=" + tdspayrec_str + ";" + "debitamt=" + debamtpayrec_str + ";" + "tdsvalue=" + tdsvalue + ";" + "debitvalue=" + debitvalue + ";" + "Adjamtvalue=" + Adjamtvalue + ";" + "chkstring=" + chkstring + ";" + "tdsper=" + tds + ";" + "debitper=" + Debitamt + ";" + "accid=" + custmeracc + ";";

                                    dgv_salinv.Rows[e.RowIndex].Cells["faddition2"].Value = 1;

                                   
                                    chkstring = chkstring.Replace(@",", string.Empty);

                                    if (chkstring == "1")
                                    {
                                        Adjamtvalue = Adjamtvalue.Replace(@",", string.Empty);

                                        dgv_salinv.Rows[e.RowIndex].Cells["fgross"].Value = Adjamtvalue;
                                    }

                                    
                                    
                                }

                               
                            }

                        }



                    }
                }
            }

        }

        private void dgv_salinv_CellEnter_1(object sender, DataGridViewCellEventArgs e)
        {

            //2026//
            /*try
            {

                if (dgv_salinv.CurrentRow.Cells[e.ColumnIndex].ReadOnly)
                {
                    SendKeys.Send("{tab}");
                }
            }
            catch
            {

            }*/
            //2026//

            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                if (dgv_salinv.Rows[e.RowIndex]
                               .Cells[e.ColumnIndex]
                               .ReadOnly)
                {
                    BeginInvoke(new Action(() =>
                    {
                        if (dgv_salinv.CurrentCell != null &&
                            dgv_salinv.CurrentCell.ReadOnly)
                        {
                            SendKeys.Send("{TAB}");
                        }
                    }));
                }
            }
            catch
            {
            }


        }


        public void productnameclear()
                    {
            int barcodeenable = iproductitm.productbarcodeenable();
            int barcode1enable = iproductitm.productbarcode1enable();

            if (barcodeenable == 1)
            {
                grp_productnamebox.Visible = true;
                
             }
            else  if (barcode1enable == 1)
              {
                  grp_productnamebox.Visible = true;
              }
            else
            {
                grp_productnamebox.Visible = false;

            }

             

              
             


            string provalue1 = icomon.Settingvalue(accset, "fcustom1DBname=");

            try
            {
                add4value = Convert.ToInt32(provalue1);
            }
            catch
            {
                add4value = 0;
            }


            if (add4value == 1)
            {
                rbtn_barcodenme.Checked = true;
                iproductitm.LoadmasterForDgvCmbproduct(fprodid, "flview_productmaster", "ProductSearch", add4value.ToString());

            }

            else if (add4value == 2)
            {
                rbtn_pbarcode1.Checked = true;
                iproductitm.LoadmasterForDgvCmbproduct(fprodid, "flview_productmaster", "ProductSearch", add4value.ToString());

            }
            else if (add4value == 0)
            {
                rbtn_pitem.Checked = true;
                 /*icomon.LoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch");*/ //2026

               

            }


        }

        private void rbtn_barcodenme_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_barcodenme.Checked == true)
            {
                add4value = 1;

                iproductitm.LoadmasterForDgvCmbproduct(fprodid, "flview_productmaster", "ProductSearch", add4value.ToString());
            }

        }

        private void rbtn_pbarcode1_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_pbarcode1.Checked == true)
            {
                add4value = 2;

                iproductitm.LoadmasterForDgvCmbproduct(fprodid, "flview_productmaster", "ProductSearch", add4value.ToString());
            }
        }

        private void rbtn_pitem_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_pitem.Checked == true)
            {
                add4value = 0;
                //2026
                // icomon.LoadmasterForDgvCmb(fprodid, "flview_productmaster", "ProductSearch");
                //2026
            }
        }

        private void cmb_customer_TextUpdate(object sender, EventArgs e)
        {
            string searchText = cmb_customer.Text;
            int selectionStart = cmb_customer.SelectionStart;

            try
            {

                cmb_customer.BeginUpdate();
                bool chkload = LoadCustomerMaster(searchText);
                cmb_customer.EndUpdate();


                // Restore cursor placement
                cmb_customer.Text = searchText;
                cmb_customer.SelectionStart = selectionStart;
                cmb_customer.SelectionLength = 0;

                if (!cmb_customer.DroppedDown && chkload == true)
                {
                    cmb_customer.DroppedDown = true;
                    System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                }

            }

            catch
            {

            }
        }

        private void cmb_sales_ac_TextUpdate(object sender, EventArgs e)
        {
            string searchText = cmb_sales_ac.Text;
            int selectionStart = cmb_sales_ac.SelectionStart;

            try
            {

                cmb_sales_ac.BeginUpdate();
                bool chkload = LoadAccountMaster(searchText);
                cmb_sales_ac.EndUpdate();


                // Restore cursor placement
                cmb_sales_ac.Text = searchText;
                cmb_sales_ac.SelectionStart = selectionStart;
                cmb_sales_ac.SelectionLength = 0;

                if (!cmb_sales_ac.DroppedDown && chkload == true)
                {
                    cmb_sales_ac.DroppedDown = true;
                    System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                }

            }

            catch
            {

            }
        }

        private void cmb_sales_ac_Leave(object sender, EventArgs e)
        {
            int salaccid = 0;
            
            
                try
                {
                    salaccid = int.Parse(cmb_sales_ac.SelectedValue.ToString());
                }
                catch
                {
                    salaccid = 0;
                }
            


            if (salaccid > 0)
            {
                try
                {
                    int searchprod = salaccid;

                    if (lbl_account_list.Text == "")
                    {
                        lbl_account_list.Text = searchprod.ToString();
                    }
                    else
                    {
                        lbl_account_list.Text = icomon.AddIdIfNotExists(lbl_account_list.Text, searchprod);
                    }
                }
                catch
                {

                }
            }
        }


        





    }
}
