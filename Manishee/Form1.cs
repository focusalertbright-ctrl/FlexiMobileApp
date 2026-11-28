using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;

namespace Manishee
{
    public partial class frm_main : Form
    {
        ICompanyTableCreation icompcreation = new CompanyTableCreation();
        GetFirstCompany getfirst = new GetFirstCompany();
        WaitFormFunc waitForm = new WaitFormFunc();
        public static frm_main instance;
        public String parentcompay = "";
        public String parentdb = "";
        public string usrid = "";
        public String finyearid = "";
        GetRegistryValues getreg = new GetRegistryValues();

        public string mainmenu = "";
        public string menuitem = "";

        
        public string rolid = "";

        ICommonFunctions icomon = new CommonFunctionClass();


        IChartSettings ichartsett = new ChartSettingClass();
        

        

        ILicensedetails ilcen = new LicensedetailsClass();

        String transaction_salesinvoicesettings = "fl_salesinvoicetransactionsettings";


        int chartLoadflg = 0;

        // Dashboard: the queries run on a worker task, the controls are only touched on the UI thread,
        // and the panels paint from the cached tables (painting never queries the database).
        System.Windows.Forms.Timer dashboardTimer;

        bool dashboardEnabled = false;

        bool dashboardLoading = false;

        DataTable dashboardChart1;

        DataTable dashboardChart2;

        const int DashboardRefreshSeconds = 30;


        List<String> List = new List<String>();

        int vchrindex = 0;

        public int modulesw = 0;

        public frm_main(String cmpanyname,String finname,int finid,String db,int userid)
        {
           

            InitializeComponent();

            instance = this;

            parentcompay = "" + cmpanyname + "-" + db + " ";

            parentdb = db;

           lbl_company.Text = cmpanyname;

           lbl_finyear.Text = finname;

           lbl_finid.Text = finid.ToString() ;

           finyearid = "";
           try
           {
               finyearid = lbl_finid.Text;
           }
           catch
           {
               finyearid = "";
           }

           lbl_db.Text = db;

           lbl_userid.Text = userid.ToString();

           usrid = lbl_userid.Text;

            lbl_company.TextAlign = ContentAlignment.MiddleRight;

            menuStrip1.BackColor = Color.FromArgb(0, 95, 216);
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.ForeColor = Color.FromArgb(239, 239, 239); 
               
                foreach (ToolStripMenuItem children in item.DropDownItems)
                {
                    children.ForeColor = Color.FromArgb(239, 239, 239);
                 
                }
            }


            foreach (Control control in this.Controls)
            {
                // #2
                MdiClient client = control as MdiClient;
                if (!(client == null))
                {
                    // #3
                    client.BackColor = Color.FromArgb(239, 239, 239);
                    // 4#
                    break;
                }
            }

            menuStrip1.Renderer = new MyRenderer();

            
            lbl_logindetails.Text = "";


            /*2026*/
            /*pnl_chart_top_left.Paint -= panelchart_Paint;
            pnl_chart_top_left.Paint += panelchart_Paint;
            pnl_chart_top_left.Invalidate();

            pnl_chart_bottom.Paint -= panelchart_Paint2;
            pnl_chart_bottom.Paint += panelchart_Paint2;
            pnl_chart_bottom.Invalidate();*/
            /*2026*/

        }

        /*2026*/
        private void panelchart_Paint(object sender, PaintEventArgs e)
        {

            // Draws the cached rows only; RefreshDashboard fills them off the UI thread.
            ichartsett.LoadDashboardChart2026(dashboardChart1, cmb_charttype, pnl_chart_top_left);
        }

        private void panelchart_Paint2(object sender, PaintEventArgs e)
        {
            ichartsett.LoadDashboardChart2026(dashboardChart2, cmb_salpur_chttype, pnl_chart_bottom);
        }
        /*2026*/


        private class DashboardData
        {
            public string ChartType1 = "";
            public string ChartType2 = "";
            public DataTable Chart1;
            public DataTable Chart2;
            public DataTable VoucherStatics;
            public DataTable Remainders;
        }

        // Worker thread: database only, no controls. Its own ChartSettingClass, so it never shares
        // a connection with what the UI thread is doing.
        private static DashboardData FetchDashboardData(int finid, string finidText, string versioncontrol, int modules, bool withChartTypes)
        {
            IChartSettings sett = new ChartSettingClass();

            DashboardData data = new DashboardData();

            if (withChartTypes)
            {
                data.ChartType1 = sett.GetVoucherStockValue(1);
                data.ChartType2 = sett.GetVoucherStockValue(2);
            }

            data.Chart1 = sett.ChartLoad2026(finid, 3000);
            data.Chart2 = sett.ChartLoad2026(finid, 1);
            data.VoucherStatics = sett.GetVoucherStaticsData(finidText, versioncontrol, modules);
            data.Remainders = sett.GetRemenderData();

            return data;
        }

        private async void RefreshDashboard(bool firstLoad)
        {
            if (!dashboardEnabled || dashboardLoading || IsDisposed || Disposing)
            {
                return;
            }

            dashboardLoading = true;

            try
            {
                // Read everything the queries need here, on the UI thread.
                int finid = 0;
                int.TryParse(lbl_finid.Text, out finid);
                string finidText = lbl_finid.Text;
                string versioncontrol = lbl_versioncontrol.Text;
                int modules = modulesw;

                DashboardData data = await Task.Run(() => FetchDashboardData(finid, finidText, versioncontrol, modules, firstLoad));

                // Back on the UI thread.
                if (IsDisposed || Disposing)
                {
                    return;
                }

                dashboardChart1 = data.Chart1;
                dashboardChart2 = data.Chart2;

                if (firstLoad)
                {
                    ichartsett.UpdateComboboxText(cmb_charttype, data.ChartType1);
                    ichartsett.UpdateComboboxText(cmb_salpur_chttype, data.ChartType2);
                }

                LoadPnl1Chart();
                LoadPnl2Chart();

                if (data.VoucherStatics != null)
                {
                    ichartsett.UpdateDataGridView(dgv_voucher_statics, data.VoucherStatics);
                }

                if (data.Remainders != null)
                {
                    ichartsett.UpdateDataGridView1(dgv_remender, data.Remainders);
                }

                chartLoadflg = 1;
            }
            catch
            {

            }
            finally
            {
                dashboardLoading = false;
            }
        }

        private void frm_main_Shown(object sender, EventArgs e)
        {
            if (!dashboardEnabled)
            {
                return;
            }

            // The form is on screen before the first dashboard query starts.
            RefreshDashboard(true);

            dashboardTimer = new System.Windows.Forms.Timer();
            dashboardTimer.Interval = DashboardRefreshSeconds * 1000;
            dashboardTimer.Tick += (s, args) => RefreshDashboard(false);
            dashboardTimer.Start();
        }

        private void StopDashboardTimer()
        {
            if (dashboardTimer != null)
            {
                dashboardTimer.Stop();
                dashboardTimer.Dispose();
                dashboardTimer = null;
            }
        }





        private class MyRenderer : ToolStripProfessionalRenderer
        {

            
            public MyRenderer() : base(new MyColors()) { }
        }

        private class MyColors : ProfessionalColorTable
        {

            public override Color ToolStripBorder
            {
                get { return Color.FromArgb(61, 140, 240); }
            }
            public override Color MenuItemSelected
            {
                get { return Color.FromArgb(61, 140, 240); }
            }

            public override Color MenuItemBorder
            {
                get { return Color.White ; }
            }

            public override Color ToolStripDropDownBackground
            {
                get { return Color.FromArgb(61, 140, 240); }
            }
            public override Color MenuItemSelectedGradientBegin
            {
                get { return Color.FromArgb(61, 140, 240); }
            }
            public override Color MenuItemSelectedGradientEnd
            {
                get { return Color.FromArgb(61, 140, 240); }
            }

            public override Color MenuItemPressedGradientBegin
            {
                get { return Color.YellowGreen ; }
            }
            public override Color MenuItemPressedGradientEnd
            {
                get { return Color.YellowGreen; }
            }   


            
        }

        private void RemoveMenuItemsVersion(ToolStripMenuItem[] menu)
        {
            new ToolStripMenuItem[]
            {
        
        purchaseOrderToolStripMenuItem,
        goodReceivedNoteToolStripMenuItem,
        debitNoteToolStripMenuItem,
        salesOrderToolStripMenuItem,
        creditNoteToolStripMenuItem,
        salesQuotationToolStripMenuItem,
        //journalToolStripMenuItem,
        //contraToolStripMenuItem,
        toolStripMenuItem1,
        toolStripMenuItem3,
        toolStripMenuItem4,
        toolStripMenuItem5,
        toolStripMenuItem6,
        toolStripMenuItem7,
        toolStripMenuItem11,
        toolStripMenuItem12,
        toolStripMenuItem13,
        AreaMasterImportToolStripMenuItem,
        SaleMasterImportToolStripMenuItem,
        EmailSettingsToolStripMenuItem,
        EmailHistoryToolStripMenuItem,
        SupplychainsettingsToolStripMenuItem,
        toolStripMenuItem14,
        //gstToolStripMenuItem,
        currencyMasterToolStripMenuItem,
        emailTemplateToolStripMenuItem,
            }
            .Concat(menu)
            .ToList()
            .ForEach(x => x.GetCurrentParent()?.Items.Remove(x));
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            lbl_versioncontrol.Text = "";
            lbl_versiondate.Text = "";
            

            this.KeyDown += frm_main_KeyDown1;
            this.KeyPreview = true;
            

            DataTable ldt = new DataTable();

            ldt = ilcen.FindLicenseDetails();

            String keyText = ilcen.EncDecKeys();

            String subscriptiondt = "";

            String cautiondt = "";

            String modules = "";
            
            try
            {
                

                try
                {
                    subscriptiondt = ldt.Rows[0]["fsubscriptiondt"].ToString();
                }
                catch
                {
                    subscriptiondt = "";
                }


                try
                {
                    cautiondt = ldt.Rows[0]["fcautiondt"].ToString();
                }
                catch
                {
                    cautiondt = "";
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

                    if (subdate.Date >= currdt.Date)
                    {
                        

                        if ((subdate - currdt).TotalDays <= 15)
                        {
                            Form caut = new frm_subscription(subdatedt);

                            caut.ShowDialog();
                        }
                    }
                    
                }


                if (cautiondt != "")
                {
                    cautiondt = ilcen.Decryption(keyText, cautiondt);

                    try
                    {
                        cautiondt = Convert.ToDateTime(cautiondt).ToString("dd-MM-yyyy");

                        cautiondt = cautiondt.Substring(0, 10);

                        String day = cautiondt.Substring(0, 2);
                        String mon = cautiondt.Substring(3, 2);
                        String yr = cautiondt.Substring(6, 4);

                        cautiondt = "" + day + "/" + mon + "/" + yr + "";

                       
                    }
                    catch
                    {
                        cautiondt = "";
                    }
                }


                if (cautiondt != "")
                {
                    DateTime currdt = DateTime.Now;

                    String currentdt = currdt.Date.ToString("dd-MM-yyyy");
                   
                    currentdt = Regex.Replace(currentdt, @"-", @"/");

                    currdt = icomon.ConvertManisheeDateFormat(currentdt);


                    DateTime caudate = new DateTime();

                    caudate = Convert.ToDateTime(cautiondt);

                    String caudatedt = caudate.Date.ToString("dd-MM-yyyy");

                    caudatedt = Regex.Replace(caudatedt, @"-", @"/");

                    caudate = icomon.ConvertManisheeDateFormat(caudatedt);

                    if (currdt.Date >= caudate.Date)
                    {
                       
                        Form caut = new frm_caution();

                        caut.ShowDialog();
                    }
                   
                }


            }
            catch
            {

            }
            
            
            try
            {
                try
                {
                    modules = ldt.Rows[0]["fmodules"].ToString();
                }
                catch
                {
                    modules = "";
                }

                

                if (modules != "")
                {
                    modules = ilcen.Decryption(keyText, modules);
                }

                if (subscriptiondt == "")
                {
                    modules = "2";
                }
                

                try
                {
                    modulesw = int.Parse(modules);
                }
                catch
                {
                    modulesw = 0;
                }
                //testing
                modulesw = 3;
                //testing

            }
            catch
            {

            }



            try
            {
                String pathdetails = getreg.GetRegistryName("InstallDirectory");

                if (pathdetails != "")
                {
                    string releasePath = @"" + pathdetails + "Releases.xml";

                    XDocument doc = XDocument.Load(releasePath);

                    lbl_versioncontrol.Text = doc
                        .Descendants("Release")
                        .Last()
                        .Element("Versionid")
                        .Value;

                    lbl_versiondate.Text = doc
                        .Descendants("Release")
                        .Last()
                        .Element("ReleaseDate")
                        .Value;


                }
            }
            catch
            {

            }

            try
            {
                if (lbl_versioncontrol.Text == "1.1")
                {
                    
                    if (modulesw == 1)
                    {
                        ToolStripMenuItem[] menu = new ToolStripMenuItem[]
                        {
                        productPriceBookToolStripMenuItem,
                        priceBookRateToolStripMenuItem,
                        salesPriceBookToolStripMenuItem,
                        areaMasterToolStripMenuItem,
                        salesManToolStripMenuItem,
                        BarcodeSettingsToolStripMenuItem,

                        purchaseToolStripMenuItem,
                        cashAndBankToolStripMenuItem,
                        stockToolStripMenuItem,
                        salesReturnToolStripMenuItem,
                        deliveryNoteToolStripMenuItem,


                        purchaseBillToolStripMenuItem1,
                        purchaseReturnReportToolStripMenuItem,
                        openingStockReportToolStripMenuItem,
                        stockExcessReportToolStripMenuItem,
                        stockShortageReportToolStripMenuItem,
                        stockLedgerReportToolStripMenuItem,
                        stockSummaryReportToolStripMenuItem,
                        stockReconcilationReportToolStripMenuItem,
                        toolStripMenuItem2,
                        toolStripMenuItem8,
                        toolStripMenuItem9,
                        toolStripMenuItem10,
                        ReceivablesToolStripMenuItem,
                        PayablesToolStripMenuItem,
                        toolStripMenuItem13,
                        salesOrderReportToolStripMenuItem,
                        journalToolStripMenuItem,
                        contraToolStripMenuItem
                        };

                        RemoveMenuItemsVersion(menu);
                    }
                    if (modulesw == 2)
                    {
                        

                        ToolStripMenuItem[] menu = new ToolStripMenuItem[]
                        {
                            productPriceBookToolStripMenuItem,
                            priceBookRateToolStripMenuItem,
                            salesPriceBookToolStripMenuItem,
                            areaMasterToolStripMenuItem,
                            salesManToolStripMenuItem,
                            BarcodeSettingsToolStripMenuItem,

                            journalToolStripMenuItem,
                            contraToolStripMenuItem
                        };

                        RemoveMenuItemsVersion(menu);
                    }



                    foreach (ToolStripMenuItem item in menuStrip1.Items)
                    {
                        String itemname = item.Text.ToString();

                        funcToolStripMenuItem(item);
                    }


                  }
                else
                {
                    MessageBox.Show("Version problem", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }


            }
            catch
            {

            }




            try
            {
                /*
                //2026//
                funcRemoveMenuItem(modulesw);
                //2026//
                */
            }
            catch
            {

            }



            try
            {
                if (lbl_uname.Text != "Administrator")
                {

                    string child = "";
                    foreach (ToolStripMenuItem item in menuStrip1.Items)
                    {
                        int c = 0;

                        if (item.ToString() == "Master" || item.ToString() == "Sales" || item.ToString() == "Purchase" || item.ToString() == "Admin" || item.ToString() == "Company" || item.ToString() == "Cash And Bank" || item.ToString() == "Stock" || item.ToString() == "Report" || item.ToString() == "Resave" || item.ToString() == "GST")
                        {
                            foreach (ToolStripMenuItem children in item.DropDownItems)
                            {

                                string bn = "";


                                bn = lbl_rights.Text;
                                string[] separators = { ";" };
                                String[] strlist = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                int a = strlist.Count();
                                if (a == 0)
                                {
                                    if (item.ToString() != "Logout")
                                    {
                                        children.Visible = false;
                                        item.Visible = false;
                                    }

                                }
                                else
                                {
                                    for (int i = 0; i < a; i++)
                                    {
                                        string stringAfterChar = strlist[i].Substring(strlist[i].IndexOf(",") + 1);
                                        string stringBeforeChar = strlist[i].Substring(0, strlist[i].IndexOf(","));


                                        if (stringAfterChar == "view")
                                        {



                                            if (stringBeforeChar == children.ToString())
                                            {

                                                children.Visible = true;

                                                c = 1;

                                                List.Add(children.ToString());

                                                break;

                                            }
                                            else
                                            {

                                                children.Visible = false;




                                            }

                                        }





                                    }
                                }


                            }
                            if (c == 0)
                            {
                                if (item.ToString() != "Logout")
                                {
                                    item.Visible = false;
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
                FindMenuItem(menuStrip1, "", 1);
            }
            catch
            {

            }
            


            

            icompcreation.GetCompanyLogo(pic_logo);


            //chart combobox load

            int uid = 0;
            try
            {
                uid = int.Parse(lbl_userid.Text);
            }
            catch
            {
                uid = 0;
            }

            int dashboardview = ichartsett.GetUserDashBoardDetailsLogin(uid);

            if (dashboardview == 1)
            {
                


                foreach (int charttype in Enum.GetValues(typeof(SeriesChartType)))
                {
                    String value = Enum.GetName(typeof(SeriesChartType), charttype);

                    if ((value == "Bar") || (value == "Pie") || (value == "Line"))
                    {
                        cmb_charttype.Items.Add(value);

                        cmb_salpur_chttype.Items.Add(value);
                    }
                    /*2026*/
                    if ((value == "Funnel"))
                    {
                        cmb_charttype.Items.Add(value);

                        cmb_salpur_chttype.Items.Add(value);
                    }
                    /*2026*/
                }

                /*2026*/

                //cht_chart.Legends[0].Enabled = false;

                //cht_sales_purchase.Legends[0].Enabled = false;

                /*2026*/

                /*
                //2026//
                MaxAndMinPanel();
                //2026//
                */


                cmb_charttype.Visible = false;

                cmb_salpur_chttype.Visible = false;


                if (lbl_uname.Text != "Administrator")
                {
                    btn_chart_settings.Visible = false;

                    btn_settsalpur.Visible = false;
                }

                

                // The data loads in frm_main_Shown, after the form is on screen, and refreshes every 30 seconds.
                dashboardEnabled = true;

                this.Shown -= frm_main_Shown;
                this.Shown += frm_main_Shown;

                

            }
            else
            {

                pnl_chart_top_left.Hide();

                pnl_chart_top_left2.Hide();

                pnl_chart_bottom.Hide();

                pnl_chart_bottom_left2.Hide();

                chartLoadflg = 0;
            }
                
            //chart combobox load




            

        }

        private void MaxAndMinPanel()
        {
            ichartsett.FormPanelResize(pnl_chart_top_left, 560, 301);

            ichartsett.FormPanelResize(pnl_chart_top_left2, 560, 301);

            ichartsett.FormPanelResize(pnl_chart_bottom, 560, 301);

            ichartsett.FormPanelResize(pnl_chart_bottom_left2, 560, 301);


           



            

            ichartsett.UpdateDatagridviewSize(dgv_remender, 560, 301);

            ichartsett.UpdateDatagridviewSize(dgv_voucher_statics, 560, 301);

            ichartsett.UpdateChartSize(cht_chart, 560, 301);

            ichartsett.UpdateChartSize(cht_sales_purchase, 560, 301);


           


            ichartsett.UpdatePanelLocationSettings(pnl_chart_top_left, pnl_chart_top_left2, pnl_chart_bottom, pnl_chart_bottom_left2);
        }





        

        public void funcRemoveMenuItem(int modules)
        {
            try
            {
                foreach (ToolStripMenuItem item in menuStrip1.Items)
                {
                    String itemname = item.Text.ToString();

                    if (modules > 1)
                    {
                        if (itemname == "Purchase")
                        {
                            funcRemoveMenuitemChild(item, modules);

                            funcToolStripMenuItem(item);
                        }
                        else if (itemname == "Stock")
                        {
                            funcRemoveMenuitemChild(item, modules);

                            funcToolStripMenuItem(item);
                        }

                        
                    }
                    else
                    {
                        if (itemname == "Purchase")
                        {

                            menuStrip1.Items.Remove(item);

                            funcRemoveMenuItem(modules);
                        }
                        else if (itemname == "Stock")
                        {
                            menuStrip1.Items.Remove(item);

                            funcRemoveMenuItem(modules);
                        }
                    }

                    if (modules < 3)
                    {
                        if (itemname == "Cash And Bank")
                        {
                            menuStrip1.Items.Remove(item);

                            funcRemoveMenuItem(modules);
                        }
                    }

                    if (modules > 0)
                    {
                        if (itemname == "Sales")
                        {
                            funcRemoveMenuitemChild(item, modules);

                            funcToolStripMenuItem(item);
                        }
                        if (itemname == "Report")
                        {
                            funcRemoveMenuitemChild(item, modules);

                            funcToolStripMenuItem(item);
                        }
                    }
                    else
                    {
                        if (itemname == "Sales")
                        {
                            menuStrip1.Items.Remove(item);

                            funcRemoveMenuItem(modules);
                        }
                        if (itemname == "Report")
                        {
                            menuStrip1.Items.Remove(item);

                            funcRemoveMenuItem(modules);
                        }
                        if (itemname == "Resave")
                        {
                            menuStrip1.Items.Remove(item);

                            funcRemoveMenuItem(modules);
                        }
                        if (itemname == "Admin")
                        {
                            menuStrip1.Items.Remove(item);

                            funcRemoveMenuItem(modules);
                        }
                    }

                    if (itemname == "Admin")
                    {
                        funcRemoveMenuitemChild(item, modules);
                    }

                    if (modules == 3)
                    {
                        if (itemname == "Cash And Bank")
                        {
                            funcToolStripMenuItem(item);
                        }
                    }
                    
                }
            }
            catch
            {

            }
            
        }


        public void funcRemoveMenuitemChild(ToolStripMenuItem item, int module)
        {
            try
            {
                
                    String itemname = item.Text.ToString();

                    
                        foreach (ToolStripMenuItem children in item.DropDownItems)
                        {
                            

                            if (module == 1)
                            {
                                if ((children.Text.ToString() == "Sales Order") || (children.Text.ToString() == "Delivery Note") || (children.Text.ToString() == "Credit Note") || (children.Text.ToString() == "Sales Quotation") || (children.Text.ToString() == "Sales Return"))
                                {
                                    item.DropDownItems.Remove(children);

                                    funcRemoveMenuitemChild(item, module);
                                }

                                if (itemname == "Report")
                                {
                                    if ((children.Text.ToString() != "Sales Report") && (children.Text.ToString() != "Estimation Report"))
                                    {
                                       
                                        item.DropDownItems.Remove(children);

                                        funcRemoveMenuitemChild(item, module);
                                    }
                                }

                                if (itemname == "Admin")
                                {
                                    if (children.Text.ToString() == "Supply Chain Settings")
                                    {

                                        item.DropDownItems.Remove(children);

                                        funcRemoveMenuitemChild(item, module);
                                    }
                                }
                                
                            }

                            if (module == 2)
                            {
                                if (itemname == "Report")
                                {
                                    if ((children.Text.ToString() == "Purchase Order Report") || (children.Text.ToString() == "Sales Order Report") || (children.Text.ToString() == "Sales Quotation Report") || (children.Text.ToString() == "Receipt Report") || (children.Text.ToString() == "Payment Report") || (children.Text.ToString() == "Petty Cash Report") || (children.Text.ToString() == "Journal Report") || (children.Text.ToString() == "Contra Report") || (children.Text.ToString() == "Debit Note Report") || (children.Text.ToString() == "Credit Note Report") || (children.Text.ToString() == "Receivables") || (children.Text.ToString() == "Payables") || (children.Text.ToString() == "Ledger Report"))
                                    {
                                        
                                        item.DropDownItems.Remove(children);

                                        funcRemoveMenuitemChild(item, module);
                                    }
                                }
                            }
                            
                        }
                        
                   
                
            }
            catch
            {

            }
        }




        public void funcToolStripMenuItem(ToolStripMenuItem item)
        {
            try
            {

                String itemname = item.Text.ToString();


                foreach (ToolStripMenuItem children in item.DropDownItems)
                {
                   
                    if (itemname == "Report")
                    {


                        if ((children.Text.ToString() == "Sales Report"))
                        {
                            String vn = icomon.GetVoucherName(3000, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }
                        else if ((children.Text.ToString() == "Sales Return Report"))
                        {
                            String vn = icomon.GetVoucherName(101, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }
                        else if ((children.Text.ToString() == "Purchase Bill Report"))
                        {
                            String vn = icomon.GetVoucherName(1, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }
                        else if ((children.Text.ToString() == "Purchase Return Report"))
                        {
                            String vn = icomon.GetVoucherName(3101, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }
                        else if ((children.Text.ToString() == "Opening Stock Report"))
                        {
                            String vn = icomon.GetVoucherName(201, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }
                        else if ((children.Text.ToString() == "Stock Excess Report"))
                        {
                            String vn = icomon.GetVoucherName(301, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }
                        else if ((children.Text.ToString() == "Stock Shortage Report"))
                        {
                            String vn = icomon.GetVoucherName(1001, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }
                        else if ((children.Text.ToString() == "Estimation Report"))
                        {
                            String vn = icomon.GetVoucherName(3201, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Sales Order Report"))
                        {
                            String vn = icomon.GetVoucherName(3301, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Delivery Note Report"))
                        {
                            String vn = icomon.GetVoucherName(3401, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Sales Quotation Report"))
                        {
                            String vn = icomon.GetVoucherName(3501, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Purchase Order Report"))
                        {
                            String vn = icomon.GetVoucherName(501, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Good Received Note Report"))
                        {
                            String vn = icomon.GetVoucherName(601, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Receipt Report"))
                        {
                            String vn = icomon.GetVoucherName(701, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Payment Report"))
                        {
                            String vn = icomon.GetVoucherName(3701, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Petty Cash Report"))
                        {
                            String vn = icomon.GetVoucherName(3801, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Journal Report"))
                        {
                            String vn = icomon.GetVoucherName(3901, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Contra Report"))
                        {
                            String vn = icomon.GetVoucherName(801, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }
                        else if ((children.Text.ToString() == "Debit Note Report"))
                        {
                            String vn = icomon.GetVoucherName(4001, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }

                        else if ((children.Text.ToString() == "Credit Note Report"))
                        {
                            String vn = icomon.GetVoucherName(901, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn + " Report";
                            }
                        }
                    }

                    else
                    {
                        if ((children.Text.ToString() == "Sales Invoice"))
                        {
                            String vn = icomon.GetVoucherName(3000, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }
                        else if ((children.Text.ToString() == "Sales Return"))
                        {
                            String vn = icomon.GetVoucherName(101, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }
                        else if ((children.Text.ToString() == "Purchase Bill"))
                        {
                            String vn = icomon.GetVoucherName(1, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }
                        else if ((children.Text.ToString() == "Purchase Return"))
                        {
                            String vn = icomon.GetVoucherName(3101, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }
                        else if ((children.Text.ToString() == "Opening Stock"))
                        {
                            String vn = icomon.GetVoucherName(201, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }
                        else if ((children.Text.ToString() == "Stock Excess"))
                        {
                            String vn = icomon.GetVoucherName(301, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }
                        else if ((children.Text.ToString() == "Stock Shortage"))
                        {
                            String vn = icomon.GetVoucherName(1001, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }
                        else if ((children.Text.ToString() == "Estimation"))
                        {
                            String vn = icomon.GetVoucherName(3201, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Sales Order"))
                        {
                            String vn = icomon.GetVoucherName(3301, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Delivery Note"))
                        {
                            String vn = icomon.GetVoucherName(3401, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Sales Quotation"))
                        {
                            String vn = icomon.GetVoucherName(3501, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Purchase Order"))
                        {
                            String vn = icomon.GetVoucherName(501, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Good Received Note"))
                        {
                            String vn = icomon.GetVoucherName(601, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Receipt"))
                        {
                            String vn = icomon.GetVoucherName(701, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Payment"))
                        {
                            String vn = icomon.GetVoucherName(3701, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Petty Cash"))
                        {
                            String vn = icomon.GetVoucherName(3801, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Journal"))
                        {
                            String vn = icomon.GetVoucherName(3901, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Contra"))
                        {
                            String vn = icomon.GetVoucherName(801, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }
                        else if ((children.Text.ToString() == "Debit Note"))
                        {
                            String vn = icomon.GetVoucherName(4001, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }

                        else if ((children.Text.ToString() == "Credit Note"))
                        {
                            String vn = icomon.GetVoucherName(901, transaction_salesinvoicesettings);

                            if (vn != "")
                            {
                                children.Text = vn;
                            }
                        }
                    }
                }



            }
            catch
            {

            }
        }

        



        


        private void salesInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {

            

            int vouchertype = 3000;

            

           
                Form newMDIChild = new frm_salinv(vouchertype);


                newMDIChild.StartPosition = FormStartPosition.Manual;
                newMDIChild.Left = 115;
                newMDIChild.Top = 30;
                this.Size = Screen.PrimaryScreen.WorkingArea.Size;

                newMDIChild.Show();

                
           


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void salesOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {



            int vouchertype = 3301;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
            
        }

        private void salesReturnToolStripMenuItem_Click(object sender, EventArgs e)
        {
           

            int vouchertype = 101;
            
            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
           
        }

        private void purchaseOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int vouchertype = 501;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void purchaseBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            int vouchertype = 1;

           

            
                Form newMDIChild = new frm_salinv(vouchertype);


                newMDIChild.StartPosition = FormStartPosition.Manual;
                newMDIChild.Left = 115;
                newMDIChild.Top = 30;
                this.Size = Screen.PrimaryScreen.WorkingArea.Size;

                newMDIChild.Show();

                
            
        }

        private void purchaseReturnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            int vouchertype = 3101;
            
            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
            
        }

        private void deliveryNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int vouchertype = 3401;



            
            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();

        }

        private void receiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            


            int vouchertype = 701;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();


           
        }

        private void paymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            int vouchertype = 3701;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();

        }

        private void pettyCashToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            int vouchertype = 3801;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void creditNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int vouchertype = 901;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void purchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void debitNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int vouchertype = 4001;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void stockAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            int vouchertype = 301;

            


            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void openingStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            int vouchertype = 201;

            

            
            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void journalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int vouchertype = 3901;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void contraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int vouchertype = 801;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void productMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
           

            frm_product_master addfrm = new frm_product_master();
            Form newMDIChild = new frm_accountsearch("3", addfrm);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 155;
            newMDIChild.Top = 95;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            frm_accountsearch.instance.master_table = "fl_productmaster";
            frm_accountsearch.instance.master_tableheader = "fl_productheader";
            frm_accountsearch.instance.master_tablecustom = "fl_productmastercustom";
            frm_accountsearch.instance.master_tableattach = "fl_productmasterAttach";
            frm_accountsearch.instance.master_view = "flview_productmaster";
            frm_accountsearch.instance.master_viewchain = "flview_productchaingroup";

            frm_accountsearch.instance.master_storeprocexistname = "ProductmasterExists";
            frm_accountsearch.instance.master_storeprocexistcode = "ProductmasterExistsCode";
            frm_accountsearch.instance.master_mastersettings = "fl_productmastersettings";
            frm_accountsearch.instance.master_masterproperty = "fl_customerpropertyy";
            frm_accountsearch.instance.master_search = "ProductSearch";
            frm_accountsearch.instance.master_groupview = "flview_productgroupsearch";

            String mastername = icomon.GetMasterName("fl_productmastersettings");


            frm_accountsearch.instance.lbl_mastername.Text = mastername;



           

            
            string rights = "";
            string bn = "";
            
            bn = frm_main.instance.lbl_rights.Text;
            string[] separators = { ";" };
            String[] strlist = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            int a = strlist.Count();
            string check = "";
            for (int i = 0; i < a; i++)
            {

                if (strlist[i] == "Product Master,delete")
                {
                    string dte = "delete";
                    check = check + "," + dte;
                }
                else if (strlist[i] == "Product Master,addgrp")
                {
                    string adgroup = "addgrp";
                    check = check + "," + adgroup;
                }
                else if (strlist[i] == "Product Master,delgrp")
                {
                    string dgroup = "delgrp";
                    check = check + "," + dgroup;
                }
                else if (strlist[i] == "Product Master,move")
                {
                    string mve = "move";
                    check = check + "," + mve;
                }
                
                else if (strlist[i] == "Product Master,customize")
                {
                    string cus = "customize";
                    check = check + "," + cus;
                }

            }
           
            frm_accountsearch.instance.lbl_chk = check;
            

            newMDIChild.ShowDialog();

        }

        private void accountMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
           

            frm_account_master addfrm = new frm_account_master();
            Form newMDIChild = new frm_accountsearch("1", addfrm);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 155;
            newMDIChild.Top = 95;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            frm_accountsearch.instance.master_table = "fl_customermaster";
            frm_accountsearch.instance.master_tableheader = "fl_customerheader";
            frm_accountsearch.instance.master_tablecustom = "fl_customermastercustom";
            frm_accountsearch.instance.master_tableattach = "fl_customermasterAttach";
            frm_accountsearch.instance.master_view = "flview_accountmaster";
            frm_accountsearch.instance.master_viewchain = "flview_accountchaingroup";

            frm_accountsearch.instance.master_storeprocexistname = "CustomermasterExists";
            frm_accountsearch.instance.master_storeprocexistcode = "CustomermasterExistsCode";
            frm_accountsearch.instance.master_mastersettings = "fl_customermastersettings";
            frm_accountsearch.instance.master_masterproperty = "fl_customerpropertyy";
            frm_accountsearch.instance.master_search = "CustomerSearch";
            frm_accountsearch.instance.master_groupview = "flview_accountgroupsearch";


            String mastername = icomon.GetMasterName("fl_customermastersettings");


            frm_accountsearch.instance.lbl_mastername.Text = mastername;



            


            string rights = "";
            string bn = "";
            

            bn = frm_main.instance.lbl_rights.Text;
            string[] separators = { ";" };
            String[] strlist = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            int a = strlist.Count();
            string check = "";
            for (int i = 0; i < a; i++)
            {

                if (strlist[i] == "Account Master,delete")
                {
                    string dte = "delete";
                    check = check + "," + dte;
                }
                else if (strlist[i] == "Account Master,addgrp")
                {
                    string adgroup = "addgrp";
                    check = check + "," + adgroup;
                }
                else if (strlist[i] == "Account Master,delgrp")
                {
                    string dgroup = "delgrp";
                    check = check + "," + dgroup;
                }
                else if (strlist[i] == "Account Master,move")
                {
                    string mve = "move";
                    check = check + "," + mve;
                }
                else if (strlist[i] == "Account Master,dsearch")
                {
                    string srch = "dsearch";
                    check = check + "," + srch;
                }
                else if (strlist[i] == "Account Master,customize")
                {
                    string cus = "customize";
                    check = check + "," + cus;
                }

            }
            
            frm_accountsearch.instance.lbl_chk = check;
            newMDIChild.ShowDialog();
        }

        private void pnl_menustrip_Paint(object sender, PaintEventArgs e)
        {

        }

        private void editCompanyToolStripMenuItem_Click(object sender, EventArgs e)
        {
           

            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {

                MessageBox.Show("This action can't be perform at Node", "Manishee - New Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            Form newMDIChild = new frm_companydetails("");


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 155;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

           

            newMDIChild.ShowDialog();
        }

        private void pnl_lefthead_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnl_btm_Paint(object sender, PaintEventArgs e)
        {

        }

        private void newCompanyToolStripMenuItem_Click(object sender, EventArgs e)
        {

           

            frm_companydetails mainForm = new frm_companydetails("1");
            this.Hide();

            mainForm.ShowDialog();
            this.Close();

            
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {


            

            Logout();
            
        }

        private void Logout()
        {

            if (this.Name == "frm_main")
            {

                try
                {

                    frm_backup bak = new frm_backup("1");

                    bak.ShowDialog();

                    
                    icomon.DeleteLoginDetails("delete from fl_logindetails where fuserid=" + lbl_userid.Text + "");

                    AllFormClosedCode();

                    frm_login mainForm = new frm_login();
                    this.Hide();

                    mainForm.ShowDialog();
                    this.Close();



                }
                catch { }
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void deleteCompanyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {

                MessageBox.Show("This action can't be perform at Node", "Manishee - Delete Company", MessageBoxButtons.OK, MessageBoxIcon.Question);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Delete the Company ?", "Manishee - Delete Company", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

               if(dialogResult == DialogResult.Yes)
           {

            bool chkdel = icompcreation.DeleteDatabase(lbl_db.Text.ToString());


            if (chkdel == true )

            {

            frm_login mainForm = new frm_login();
            this.Hide();

            mainForm.ShowDialog();
            this.Close();
            }

               }
        }

        private void backupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_backup("");

           
            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 155;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            

            newMDIChild.ShowDialog();
        }

        private void rstoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_restore();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 155;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;



            newMDIChild.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {


            Form newMDIChild = new frm_financesearch();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 155;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;



            newMDIChild.ShowDialog();
        }

        private void masterSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            String servertype = getreg.GetRegistryName("ServerType");
            if (servertype == "Server")
            {
                int chkuserdt = 0;

                chkuserdt = ilcen.UserLoginRestrictionChk();

                if (chkuserdt != 0)
                {
                    MessageBox.Show("Some node are working,Please close the node", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }
            }
            

            Form newMDIChild = new frm_mastersettings();
           
            

            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 155;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;



            newMDIChild.ShowDialog();
        }

        private void lbl_finid_Click(object sender, EventArgs e)
        {

        }

        private void costCenterMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String mid = "";
            String seqid = "";

            frm_costcenter_master addfrms = new frm_costcenter_master();
            
            Form newMDIChild = new frm_accountsearch("4", addfrms);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;



            frm_accountsearch.instance.master_table = "fl_costcentermaster";
            frm_accountsearch.instance.master_tableheader = "fl_costcenterheader";
            frm_accountsearch.instance.master_tablecustom = "fl_costcentermastercustom";
            frm_accountsearch.instance.master_tableattach = "fl_costcentermasterAttach";
            frm_accountsearch.instance.master_view = "flview_costcentermaster";
            frm_accountsearch.instance.master_viewchain = "flview_costcenterchaingroup";

            frm_accountsearch.instance.master_storeprocexistname = "CostcentermasterExists";
            frm_accountsearch.instance.master_storeprocexistcode = "CostcentermasterExistsCode";
            frm_accountsearch.instance.master_mastersettings = "fl_costcentermastersettings";
            frm_accountsearch.instance.master_masterproperty = "fl_customerpropertyy";
            frm_accountsearch.instance.master_search = "CostcenterSearch";
            frm_accountsearch.instance.master_groupview = "flview_costcentergroupsearch";

            String mastername = icomon.GetMasterName("fl_costcentermastersettings");


            frm_accountsearch.instance.lbl_mastername.Text = mastername;

            
            string rights = "";
            string bn = "";
           

            bn = frm_main.instance.lbl_rights.Text;
            string[] separators = { ";" };
            String[] strlist = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            int a = strlist.Count();
            string check = "";
            for (int i = 0; i < a; i++)
            {

                if (strlist[i] == "Costcenter Master,delete")
                {
                    
                    string dte = "delete";
                    check = check + "," + dte;
                }
                else if (strlist[i] == "Costcenter Master,addgrp")
                {
                    string adgroup = "addgrp";
                    check = check + "," + adgroup;
                }
                else if (strlist[i] == "Costcenter Master,delgrp")
                {
                    string dgroup = "delgrp";
                    check = check + "," + dgroup;
                }
                else if (strlist[i] == "Costcenter Master,move")
                {
                    string mve = "move";
                    check = check + "," + mve;
                }
                else if (strlist[i] == "Costcenter Master,dsearch")
                {
                    string srch = "dsearch";
                    check = check + "," + srch;
                }
                else if (strlist[i] == "Costcenter Master,customize")
                {
                    string cus = "customize";
                    check = check + "," + cus;
                }

            }
            
            frm_accountsearch.instance.lbl_chk = check;
            

            newMDIChild.ShowDialog();
           
        }

        private void frm_main_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopDashboardTimer();


            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype == "Server")
            {
                if (lbl_logindetails.Text != "1")
                {
                    icomon.DeleteLoginDetails("delete from fl_logindetails where fuserid=" + lbl_userid.Text + "");
                }
            }
            else
            {
                icomon.DeleteLoginDetails("delete from fl_logindetails where fuserid=" + lbl_userid.Text + "");
            }
        }

        private void paymentTermsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String mid = "";
            String seqid = "";
            int flag = 0;
            Form newMDIChild = new frm_paymentterms(flag);

            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.ShowDialog();
        }

        private void cityMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String mid = "";
            String seqid = "";

            int cityflg = 0;
            Form newMDIChild = new frm_city(cityflg);
            


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.ShowDialog();
        }

        private void taxMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String mid = "";
            String seqid = "";
            int flag = 0;
            Form newMDIChild = new frm_taxmaster(flag);
            


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.ShowDialog();
        }

        private void unitMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String mid = "";
            String seqid = "";
            int unitflg = 0;
            Form newMDIChild = new frm_unitsmaster(unitflg);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String mid = "";
            String seqid = "";
            Form newMDIChild = new  frm_user();
            


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.ShowDialog();
        }

        private void warehouseMasterToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
        }

        private void costcenterMasterToolStripMenuItem1_Click(object sender, EventArgs e)
        {
           
        }

        private void productPriceBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

          
            Form newMDIChild = new frm_productpricebook();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.ShowDialog();
        }

        private void priceBookRateToolStripMenuItem_Click(object sender, EventArgs e)
        {
           

         
            Form newMDIChild = new frm_pricebookrate();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.ShowDialog();
        }

        private void salesPriceBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
          



            Form newMDIChild = new frm_salespricebook();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.ShowDialog();
        }

        private void rateMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            
        }

        private void masterSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_ap_mastersettings();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.ShowDialog();
        }

        private void salesInvoiceTransactionSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void transactionSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_salesinvoice_transactionsettings(0,0);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.ShowDialog();
        }

        private void financialYearSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_fsetting();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void currencyMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_currencymaster();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void btn_finyear_Click(object sender, EventArgs e)
        {
            /*
            //2026//
            List<Form> forms = new List<Form>();
            foreach (Form f in Application.OpenForms)
                if (f.Name != "frm_main" && f.Name != "frm_login")
                    forms.Add(f);
            foreach (Form f in forms)
                f.Close();
            //2026//
            */

            AllFormClosedCode();

            Form frm = new frm_Financialyearmaster(lbl_finid, lbl_finyear);//frm_Financialyearmaster means frm_yearidchanged.cs
            frm.ShowDialog();

            //chart work

            RefreshDashboard(false);
            //chart work
        }

        public void AllFormClosedCode()
        {
            List<Form> forms = new List<Form>();
            foreach (Form f in Application.OpenForms)
                if (f.Name != "frm_main" && f.Name != "frm_login")
                    forms.Add(f);
            foreach (Form f in forms)
                f.Close();
        }

        private void inventorySettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_inventorysettings();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void roleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string mnu = "";
            string right = "";
            string ristrict = "";
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                mainmenu = item.ToString();

                
                if ((mainmenu != "Logout") && (mainmenu != "License"))
                {

                    foreach (ToolStripMenuItem children in item.DropDownItems)
                    {
                        string child = children.ToString();
                        menuitem += children.ToString() + ",";



                    }

                    mnu += mainmenu + "," + menuitem + ";";
                    menuitem = "";
                }

            }


            Form newMDIChild = new frm_role(mnu, lbl_rights, lbl_ristrict);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void areaMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_area();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void salesManToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_salesman();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void emailTemplateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new Email_Templates();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void salesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            



            String vtype = "3000";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void warehouseMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String mid = "";
            String seqid = "";

            frm_warehouse_master addfrm = new frm_warehouse_master();
            Form newMDIChild = new frm_accountsearch("5", addfrm);



            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;



            frm_accountsearch.instance.master_table = "fl_warehouse";
            frm_accountsearch.instance.master_tableheader = "fl_warehouseheader";
            frm_accountsearch.instance.master_tablecustom = "fl_warehousemastercustom";
            frm_accountsearch.instance.master_tableattach = "fl_warehousemasterAttach";
            frm_accountsearch.instance.master_view = "flview_warehousemaster";
            frm_accountsearch.instance.master_viewchain = "flview_warehousechaingroup";

            frm_accountsearch.instance.master_storeprocexistname = "WarehousemasterExists";
            frm_accountsearch.instance.master_storeprocexistcode = "WarehousemasterExistsCode";
            frm_accountsearch.instance.master_mastersettings = "fl_warehousemastersettings";
            frm_accountsearch.instance.master_masterproperty = "fl_customerpropertyy";
            frm_accountsearch.instance.master_search = "WarehouseSearch";
            frm_accountsearch.instance.master_groupview = "flview_warehousegroupsearch";


            String mastername = icomon.GetMasterName("fl_warehousemastersettings");


            frm_accountsearch.instance.lbl_mastername.Text = mastername;

            

            string rights = "";
            string bn = "";

            bn = frm_main.instance.lbl_rights.Text;
            string[] separators = { ";" };
            String[] strlist = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            int a = strlist.Count();
            string check = "";
            for (int i = 0; i < a; i++)
            {

                if (strlist[i] == "Warehouse Master,delete")
                {
                    string dte = "delete";
                    check = check + "," + dte;
                }
                else if (strlist[i] == "Warehouse Master,addgrp")
                {
                    string adgroup = "addgrp";
                    check = check + "," + adgroup;
                }
                else if (strlist[i] == "Warehouse Master,delgrp")
                {
                    string dgroup = "delgrp";
                    check = check + "," + dgroup;
                }
                else if (strlist[i] == "Warehouse Master,move")
                {
                    string mve = "move";
                    check = check + "," + mve;
                }
                
                else if (strlist[i] == "Warehouse Master,customize")
                {
                    string cus = "customize";
                    check = check + "," + cus;
                }

            }
            
            frm_accountsearch.instance.lbl_chk = check;


            



            newMDIChild.ShowDialog();
        }

        private void shiptoMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_shipto_master addfrm = new frm_shipto_master();
            Form newMDIChild = new frm_accountsearch("2", addfrm);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 155;
            newMDIChild.Top = 95;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            frm_accountsearch.instance.master_table = "fl_shiptomaster";
            frm_accountsearch.instance.master_tableheader = "fl_shiptoheader";
            frm_accountsearch.instance.master_tablecustom = "fl_shiptomastercustom";
            frm_accountsearch.instance.master_tableattach = "fl_shiptomasterAttach";
            frm_accountsearch.instance.master_view = "flview_shiptomaster";
            frm_accountsearch.instance.master_viewchain = "flview_shiptochaingroup";

            frm_accountsearch.instance.master_storeprocexistname = "ShipToExists";
            frm_accountsearch.instance.master_storeprocexistcode = "ShipToExistsCode";
            frm_accountsearch.instance.master_mastersettings = "fl_shipTomastersettings";
            frm_accountsearch.instance.master_masterproperty = "fl_customerpropertyy";
            frm_accountsearch.instance.master_search = "ShiptoSearch";
            frm_accountsearch.instance.master_groupview = "flview_shiptogroupsearch";

            String mastername = icomon.GetMasterName("fl_shipTomastersettings");


            frm_accountsearch.instance.lbl_mastername.Text = mastername;


            
            string rights = "";
            string bn = "";

            bn = frm_main.instance.lbl_rights.Text;
            string[] separators = { ";" };
            String[] strlist = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            int a = strlist.Count();
            string check = "";
            for (int i = 0; i < a; i++)
            {

                if (strlist[i] == "Shipto Master,delete")
                {
                    string dte = "delete";
                    check = check + "," + dte;
                }
                else if (strlist[i] == "Shipto Master,addgrp")
                {
                    string adgroup = "addgrp";
                    check = check + "," + adgroup;
                }
                else if (strlist[i] == "Shipto Master,delgrp")
                {
                    string dgroup = "delgrp";
                    check = check + "," + dgroup;
                }
                else if (strlist[i] == "Shipto Master,move")
                {
                    string mve = "move";
                    check = check + "," + mve;
                }
                
                else if (strlist[i] == "Shipto Master,customize")
                {
                    string cus = "customize";
                    check = check + "," + cus;
                }

            }

            frm_accountsearch.instance.lbl_chk = check;
            


            newMDIChild.ShowDialog();
        }

        private void printSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_reportsettings();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void Productmasterimportsettings_Click(object sender, EventArgs e)
        {
            
        }

        private void Costcentermasterimportsettings_Click(object sender, EventArgs e)
        {
            
        }

        private void ProductMasterImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_product_m();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();

            
        }

        private void CostcenterMasterImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_costcenter_m();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void WarehouseMasterImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_warehousemaster();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void AccountMasterImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_masterimp();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void ShiptoMasterImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_shipto_m();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void TaxMasterImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_tax();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void UnitMasterImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_unitm();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void PaymenttermsMasterImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_payterms();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void AreaMasterImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_area_m();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void SaleMasterImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_sales_m();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void bankMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_bankmaster();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void CurrentlyLogedUserImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_logindetails();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void licenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new AboutBox1();


            

            newMDIChild.Show();
        }


        

        private void shortageInStcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int vouchertype = 1001;

            


            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void reloadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void reloadVoucherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            


            Form newMDIChild = new frm_choose_voucher();


            newMDIChild.StartPosition = FormStartPosition.CenterScreen;
            

            newMDIChild.Show();
        }

        private void PrintSettingsManualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_Mprintsetting();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void OpeningStockImportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_transaction_import();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 90;
            newMDIChild.Top = 50;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void purchaseBillToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            String vtype = "1";
            string qury="";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, qury);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void salesOrderReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String vtype = "101";
            string qury="";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, qury);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void purchaseReturnReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String vtype = "3101";

            string qury="";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, qury);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void openingStockReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String vtype = "201";

            string qury="";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, qury);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void stockExcessReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String vtype = "301";

             string qury="";
             Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, qury);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void stockShortageReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String vtype = "1001";

             string qury="";
             Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, qury);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void stockLedgerReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_stockledger_report(lbl_finyear, 1, "Stock Ledger Report");


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void stockSummaryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_stockledger_report(lbl_finyear, 2, "Stock Summary Report");


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void stockReconcilationReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_stock_reconcilation();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void cmb_charttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Chart Work
            
            LoadPnl1Chart();
            
            //Chart Work

        }


        private void LoadPnl1Chart()
        {
            //Chart Work

            try
            {


                /* 2026 before code  
                 
                cht_chart.Annotations.Clear();
                
                ichartsett.ChartLoad(cht_chart, cmb_charttype, int.Parse(lbl_finid.Text));

                2026 before code*/


                /* 2026 before code 
                 
                int i = 0;

                int j = 0;

                foreach (Series series in cht_chart.Series)
                {
                    i = 0;

                    try
                    {
                        cht_chart.Series[j].CustomProperties += "PieDrawingStyle=Concave,PieLabelStyle=Outside";//ori
                    }
                    catch
                    {

                    }

                    try
                    {
                        cht_chart.Series[j].CustomProperties += "DrawSideBySide=False";//ori
                    }
                    catch
                    {

                    }

                    if (cmb_charttype.Text != "Point")
                    {

                        cht_chart.Series[j].MarkerStyle = MarkerStyle.Circle;

                        cht_chart.Series[j].MarkerColor = Color.White;

                        cht_chart.Series[j].MarkerSize = 2;
                    }
                    else
                    {
                        cht_chart.Series[j].MarkerStyle = MarkerStyle.Circle;
                    }

                    if (cmb_charttype.Text == "Pie")
                    {
                        cht_chart.Series[0].IsValueShownAsLabel = true;
                    }
                    else
                    {
                        cht_chart.Series[0].IsValueShownAsLabel = false;
                    }
                    

                    j = j + 1;
                } 2026 before code*/


                /*2026*/
                pnl_chart_top_left.Paint -= panelchart_Paint;
                pnl_chart_top_left.Paint += panelchart_Paint;
                pnl_chart_top_left.Invalidate();
                /*2026*/

            }
            catch
            {

            }

            //Chart Work
        }

        private void btn_copytoclipboard_Click(object sender, EventArgs e)
        {
            /* 2026 before code 
            ichartsett.copytoclipboard(cht_chart);
            2026 before code */

            /*2026*/
            ichartsett.CopyPanelToClipboard(pnl_chart_top_left);
            /*2026*/
        }

        private void btn_chart_settings_Click(object sender, EventArgs e)
        {
            String chttypetxt = ichartsett.GetVoucherStockValue(1);

            frm_chart_settings frm = new frm_chart_settings(1, chttypetxt);//1 means invoice

            frm.ShowDialog();

            int chrtnflg = frm.chartrtnflg;

            if (chrtnflg == 1)
            {
                chttypetxt = ichartsett.GetVoucherStockValue(1);

                cmb_charttype.Text = chttypetxt;
            }
        }

        private void cmb_salpur_chttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Chart Work

            LoadPnl2Chart();
            
            //Chart Work
        }

        private void LoadPnl2Chart()
        {
            //Chart Work

            try
            {

                /* 2026 before code

                cht_sales_purchase.Annotations.Clear();

                

                ichartsett.SalPurChartLoad(cht_sales_purchase, cmb_salpur_chttype, int.Parse(lbl_finid.Text));

                int i = 0;

                int j = 0;

                foreach (Series series in cht_sales_purchase.Series)
                {
                    i = 0;

                    try
                    {
                        cht_sales_purchase.Series[j].CustomProperties += "PieDrawingStyle=Concave,PieLabelStyle=Outside";//ori
                    }
                    catch
                    {

                    }

                    try
                    {
                        cht_sales_purchase.Series[j].CustomProperties += "DrawSideBySide=False";//ori
                    }
                    catch
                    {

                    }

                    if (cmb_salpur_chttype.Text != "Point")
                    {

                        cht_sales_purchase.Series[j].MarkerStyle = MarkerStyle.Circle;

                        cht_sales_purchase.Series[j].MarkerColor = Color.White;

                        cht_sales_purchase.Series[j].MarkerSize = 2;
                    }
                    else
                    {
                        cht_sales_purchase.Series[j].MarkerStyle = MarkerStyle.Circle;
                    }
                    

                    j = j + 1;
                } 2026 before code */

                /*2026*/
                pnl_chart_bottom.Paint -= panelchart_Paint2;
                pnl_chart_bottom.Paint += panelchart_Paint2;
                pnl_chart_bottom.Invalidate();
                /*2026*/
            }
            catch
            {

            }

            //Chart Work
        }
        
        private void cht_sales_purchase_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void cht_sales_purchase_MouseMove(object sender, MouseEventArgs e)
        {
            
        }

        private void cht_sales_purchase_MouseClick(object sender, MouseEventArgs e)
        {
            /*
            //2026//
            ChartMouseClick(e, cht_sales_purchase);
            //2026//
            */
        }



        private void ChartMouseClick(MouseEventArgs e, Chart cht)
        {
            /*
            //2026//
            cht.Annotations.Clear();

            int chtmflg = 0;

            var r = cht.HitTest(e.X, e.Y);
            if (r.ChartElementType == ChartElementType.DataPoint)
            {
                int index = r.PointIndex;

                String ser = r.Series.Name;



                String valuey = cht.Series[ser].Points[index].YValues.GetValue(0).ToString();

                if (valuey != "0")
                {

                    if (cht.Name == "cht_chart")
                    {
                        chtmflg = 1;
                    }
                    else
                    {
                        if ((cmb_salpur_chttype.Text != "Pie") && (cmb_salpur_chttype.Text != "Pyramid"))
                        {
                            chtmflg = 1;
                        }
                        else
                        {
                            chtmflg = 0;
                        }
                    }
                    if (chtmflg == 1)
                    {


                        valuey = ser + "-" + valuey;

                        CalloutAnnotation a = new CalloutAnnotation();
                        a.Text = valuey;
                        a.ToolTip = "Annotation tool tip";
                        a.ForeColor = Color.Green;

                        a.AnchorDataPoint = cht.Series[ser].Points[index];
                        a.Visible = true;

                        cht.Annotations.Add(a);


                        a.LineWidth = 2;
                    }
                }

                
            }

            //2026//
            */
        }

        private void cht_chart_MouseClick(object sender, MouseEventArgs e)
        {
            /*
            //2026//
            ChartMouseClick(e, cht_chart);
            //2026//
            */
        }

        private void btn_copysalpur_Click(object sender, EventArgs e)
        {
            /* 2026 before code
            ichartsett.copytoclipboard(cht_sales_purchase);
            2026 before code */

            /*2026*/
            ichartsett.CopyPanelToClipboard(pnl_chart_bottom);
            /*2026*/
        }

        private void btn_settsalpur_Click(object sender, EventArgs e)
        {
            String chttypetxt = ichartsett.GetVoucherStockValue(2);

            frm_chart_settings frm = new frm_chart_settings(2, chttypetxt); //2 means invoice and purchase

            frm.ShowDialog();

            int chrtnflg = frm.chartrtnflg;

            if (chrtnflg == 1)
            {
                chttypetxt = ichartsett.GetVoucherStockValue(2);

                cmb_salpur_chttype.Text = chttypetxt;

            }
        }

        private void estimationToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int vouchertype = 3201;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();

            
        }

        private void BarcodeSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            Form newMDIChild = new frm_barcodesetting();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void dgv_remender_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            try
            {
                String dgvremcol = dgv_remender.Columns[e.ColumnIndex].Name;

                if ((dgvremcol == "Button_column") && dgv_remender.Rows.Count > 0)
                {
                    


                    DateTime Mreminderdte = DateTime.Now;

                    string formattedDateString = Mreminderdte.ToString("yyyy-MM-dd");
                    CultureInfo provider = CultureInfo.InvariantCulture;
                    DateTime.Parse(formattedDateString, provider, DateTimeStyles.NoCurrentDateDefault);

                    try
                    {
                        
                        int fmasterid = Convert.ToInt32(dgv_remender.Rows[e.RowIndex].Cells["id"].Value);
                        string fname = dgv_remender.Rows[e.RowIndex].Cells["fname"].Value.ToString();
                        string fdescription = dgv_remender.Rows[e.RowIndex].Cells["fdescription"].Value.ToString();

                        int fperiodicdays = Convert.ToInt32(dgv_remender.Rows[e.RowIndex].Cells["fperiodicdays"].Value);
                        int fperiodicbefore = Convert.ToInt32(dgv_remender.Rows[e.RowIndex].Cells["fperiodicbefore"].Value);
                        int lastdate = Convert.ToInt32(dgv_remender.Rows[e.RowIndex].Cells["flastdate"].Value);

                            DateTime fremainderdate;

                            DateTime currentDate = DateTime.Now;

                            string dateStr = dgv_remender.Rows[e.RowIndex].Cells["fremainderdate"].Value.ToString();

                            if (DateTime.TryParseExact(dateStr, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fremainderdate))
                            {
                                string formattedDate = fremainderdate.ToString("dd/MM/yyyy");

                                if (fremainderdate.Month < currentDate.Month || fremainderdate.Year < currentDate.Year || fremainderdate.Month == currentDate.Month || fremainderdate.Year == currentDate.Year)
                                {
                                    
                                    int day = fremainderdate.Day;
                                    int months = fremainderdate.Month;
                                    int years = fremainderdate.Year;
                                    int datecount = DateTime.DaysInMonth(years, months);
                                    int month = fremainderdate.Month;
                                    
                                    int year = Mreminderdte.Year;
                                    int mon = Mreminderdte.Month;
                                    int numberOfDays = DateTime.DaysInMonth(year, mon);

                                    if (fperiodicdays == 1)
                                    {
                                        if (fremainderdate.Date < currentDate.Date)
                                        {
                                            while (fremainderdate < currentDate.Date)
                                            {
                                                Mreminderdte = fremainderdate.AddDays(6);
                                                fremainderdate = Mreminderdte;
                                            }
                                        }
                                        else if (fperiodicdays == 1)
                                        {
                                            Mreminderdte = fremainderdate.AddDays(6);

                                        }
                                    }
                                    else if (fperiodicdays == 2)
                                    {
                                        if (fremainderdate.Date < currentDate.Date)
                                        {
                                            while (fremainderdate < currentDate.Date)
                                            {
                                                Mreminderdte = fremainderdate.AddMonths(1);
                                                fremainderdate = Mreminderdte;
                                            }
                                        }
                                        else
                                        {
                                            Mreminderdte = fremainderdate.AddMonths(1);
                                        }

                                        int lastDayOfMonth = DateTime.DaysInMonth(Mreminderdte.Year, Mreminderdte.Month);
                                        if (day > lastDayOfMonth)
                                        {
                                            Mreminderdte = new DateTime(Mreminderdte.Year, Mreminderdte.Month, lastDayOfMonth);
                                        }
                                        else
                                        {
                                            Mreminderdte = new DateTime(Mreminderdte.Year, Mreminderdte.Month, day);
                                        }
                                    }

                                    else if (fperiodicdays == 3)
                                    {
                                        if (fremainderdate.Date < currentDate.Date)
                                        {
                                            while (fremainderdate < currentDate.Date)
                                            {
                                                Mreminderdte = fremainderdate.AddMonths(3);
                                                fremainderdate = Mreminderdte;
                                            }
                                        }
                                        else
                                        {
                                            Mreminderdte = fremainderdate.AddMonths(3);
                                        }

                                        

                                        int lastDayOfMonth = DateTime.DaysInMonth(Mreminderdte.Year, Mreminderdte.Month);
                                        if (day > lastDayOfMonth)
                                        {
                                            Mreminderdte = new DateTime(Mreminderdte.Year, Mreminderdte.Month, lastDayOfMonth);
                                        }
                                        else
                                        {
                                            Mreminderdte = new DateTime(Mreminderdte.Year, Mreminderdte.Month, day);
                                        }

                                    }
                                    else if (fperiodicdays == 4)
                                    {
                                        if (fremainderdate.Date < currentDate.Date)
                                        {
                                            while (fremainderdate < currentDate.Date)
                                            {
                                                Mreminderdte = fremainderdate.AddYears(1);
                                                fremainderdate = Mreminderdte;
                                            }
                                        }
                                        else
                                        {
                                            Mreminderdte = fremainderdate.AddYears(1);
                                        }

                                        int lastDayOfMonth = DateTime.DaysInMonth(Mreminderdte.Year, Mreminderdte.Month);

                                        if (Mreminderdte.Day > lastDayOfMonth)
                                        {
                                            Mreminderdte = new DateTime(Mreminderdte.Year, Mreminderdte.Month, lastDayOfMonth);
                                        }

                                    }
                                    else if (fperiodicdays == 5)
                                    {
                                        if (fremainderdate.Date < currentDate.Date)
                                        {
                                            while (fremainderdate < currentDate.Date)
                                            {
                                                Mreminderdte = fremainderdate.AddMonths(6);
                                                fremainderdate = Mreminderdte;
                                            }
                                        }
                                        else
                                        {
                                            Mreminderdte = fremainderdate.AddMonths(6);
                                        }

                                        int lastDayOfMonth = DateTime.DaysInMonth(Mreminderdte.Year, Mreminderdte.Month);
                                        if (day > lastDayOfMonth)
                                        {
                                            Mreminderdte = new DateTime(Mreminderdte.Year, Mreminderdte.Month, lastDayOfMonth);
                                        }
                                        else
                                        {
                                            Mreminderdte = new DateTime(Mreminderdte.Year, Mreminderdte.Month, day);
                                        }
                                    }
                                }


                                ichartsett.ClearColumns(fmasterid, fname, fdescription, Mreminderdte);

                                ichartsett.LoadRemender(dgv_remender);

                                

                            }
                            else
                            {
                                MessageBox.Show("Error parsing date. Please check the date format (MM/dd/yyyy).");
                            }
                        
                    }
                    catch (Exception ex)
                    {
                        
                    }


                }
                
                
            }
            catch
            {

            }
        }

        private void dgv_remender_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void RemainderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_remainders();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void EmailSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_emailsettings();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void EmailHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new Email();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void salesQuotationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int vouchertype = 3501;
           
            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void goodReceivedNoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int vouchertype = 601;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void SupplychainsettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_Supplychainsetting();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }

        private void gstconfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_gstconfiguration(parentcompay, lbl_finyear.Text);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void gSTOfflineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_gstofflinefilling(lbl_finyear.Text);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void EstimationReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String vtype = "3201";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void cToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String vtype = "3000";
            Form newMDIChild = new frm_CustomerBillwiseAgeing(lbl_finyear, vtype, "<", "1", "Customer Billwise Ageing");


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void cToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            String vtype = "3000";
            //Form newMDIChild = new frm_CustomerAgeingsummary(lbl_finyear, vtype);
            Form newMDIChild = new frm_CustomerBillwiseAgeing(lbl_finyear, vtype, "<", "2", "Customer Ageing Summary");

            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void pToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String vtype = "3000";
            Form newMDIChild = new frm_CustomerBillwiseAgeing(lbl_finyear, vtype,">","1", "Vendor Billwise Ageing");//vendor


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void vendorAgeingSummaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String vtype = "3000";
            Form newMDIChild = new frm_CustomerBillwiseAgeing(lbl_finyear, vtype, ">", "2", "Vendor Ageing Summary");//vendor


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            String vtype = "3301";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            String vtype = "3401";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            String vtype = "901";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            String vtype = "3501";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            String vtype = "501";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            String vtype = "601";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            String vtype = "4001";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            String vtype = "701";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            String vtype = "3701";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            String vtype = "3801";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            String vtype = "3901";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            String vtype = "801";
            String query = "";
            Form newMDIChild = new frm_reportsetting_report(lbl_finyear, vtype, query);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }

        private void toolStripMenuItem13_Click(object sender, EventArgs e)
        {
            String vtype = "3000";
            Form newMDIChild = new frm_customerLedger(lbl_finyear, vtype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 55;
            newMDIChild.Top = 25;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.Show();
        }


        
        private void frm_main_KeyDown(object sender, KeyEventArgs e)
        {
           
        }

        void frm_main_KeyDown1(object sender, KeyEventArgs e)
        {


            if (e.KeyData == Keys.F1)
            {
                cmb_search.Visible = true;

                cmb_search.Focus();
            }
            else if (e.KeyData == Keys.Escape)
            {
                cmb_search.Text = "";
                cmb_search.Visible = false;
            }

            if (e.KeyData == Keys.F2)
            {
                btn_finyear.PerformClick();
            }
        }



        


        private ToolStripMenuItem FindMenuItem(MenuStrip menuStrip, string searchText, int flg)
        {
            foreach (ToolStripMenuItem menuItem in menuStrip.Items)
            {
                if (flg == 0)
                {
                    var foundItem = FindInDropDownItems(menuItem, searchText);
                    if (foundItem != null)
                    {
                        return foundItem;
                    }
                }
                else
                {
                    var foundItem = FindInDropDownItems1(menuItem, flg);
                    
                }  
            }
            return null;
        }

        private ToolStripMenuItem FindInDropDownItems(ToolStripMenuItem menuItem, string searchText)
        {

            if (menuItem.Text.ToUpper() == searchText.ToUpper())
                return menuItem;

            foreach (ToolStripMenuItem subItem in menuItem.DropDownItems)
            {
                var foundSubItem = FindInDropDownItems(subItem, searchText);
                if (foundSubItem != null)
                    return foundSubItem;
            }
            return null;
        }


        private ToolStripMenuItem FindInDropDownItems1(ToolStripMenuItem menuItem, int flg)
        {
            
            foreach (ToolStripMenuItem subItem in menuItem.DropDownItems)
            {
                var foundSubItem = FindInDropDownItems1(subItem, flg);

                if ((subItem.Text != "") || (foundSubItem != null))
                {
                    if (flg == 1)
                    {
                        if ((foundSubItem == null))
                        {
                            if (lbl_uname.Text != "Administrator")
                            {
                                if (List.Contains(subItem.Text) == true)
                                {
                                    cmb_search.Items.Add(subItem.Text);
                                }
                            }
                            else
                            {
                                cmb_search.Items.Add(subItem.Text);
                            }
                            
                        }
                        else if ((foundSubItem != null))
                        {
                            if (lbl_uname.Text != "Administrator")
                            {
                                if (List.Contains(foundSubItem.Text) == true)
                                {
                                    cmb_search.Items.Add(foundSubItem.Text);
                                }
                            }
                            else
                            {
                                cmb_search.Items.Add(foundSubItem.Text);
                            }
                        }
                    }
                   
                }

                
                    
            }
            return null;
        }

        private void cmb_search_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void cmb_search_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmb_search_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                ToolStripMenuItem foundItem = FindMenuItem(menuStrip1, cmb_search.Text, 0);

                if (foundItem != null)
                {
                    cmb_search.Text = "";

                    cmb_search.Visible = false;

                    foundItem.PerformClick();
                }
            }
            catch
            {

            }
        }

        private void toolStripMenuItem14_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_patch(parentcompay, parentdb);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.ShowDialog();
        }

        private void WhatsAppToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_whatsapp();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.ShowDialog();
        }

        private void EmailPrintSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form newMDIChild = new frm_emailprintsettings();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.ShowDialog();
        }

        private void posToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            Form newMDIChild = new frm_pos();


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 100;
            newMDIChild.Top = 70;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;


            newMDIChild.ShowDialog();
        }

        private void openingBalanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int vouchertype = 4201;

            Form newMDIChild = new frm_salinv(vouchertype);


            newMDIChild.StartPosition = FormStartPosition.Manual;
            newMDIChild.Left = 115;
            newMDIChild.Top = 30;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            newMDIChild.Show();
        }
    }
}
