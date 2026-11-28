using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


using System.Text.RegularExpressions;
using System.Threading;

namespace Manishee
{
    public partial class frm_salesinvoice_transactionsettings : Form
    {


        public static frm_salesinvoice_transactionsettings instance;

        ICommonFunctions icomon = new CommonFunctionClass();

        ISalesInvoiceTransactionSettings isalinvts = new SalesInvoiceTransactionSettingsClass();

        frm_salinv dgvforsalesinvoice = new frm_salinv(0);


        ILicensedetails ilcen = new LicensedetailsClass();
        

        GetFirstCompany getcompany = new GetFirstCompany();
        GetRegistryValues getreg = new GetRegistryValues();
        String transaction_salesinvoicesettings = "fl_salesinvoicetransactionsettings";

        String transaction_customtable = "";

        String transaction_footer = "fl_salesinvoicefootersettings";


        String extratable = "";

        int flagchk = 0;

        int geti = 0;

        List<string> dgvname = new List<string>();

        int voucherindex = 0;

        int vnumtypes = 0;
        int vnoflgs = 0;

        public int r_value = 0;

        public frm_salesinvoice_transactionsettings(int vtypes,int vnumflg)//add int vtypes25092023
        {
            InitializeComponent();

            vnumtypes = vtypes;

            vnoflgs = vnumflg;
        }

        private void frm_transactionmastersettings_Load(object sender, EventArgs e)
        {

            String servertype = getreg.GetRegistryName("ServerType");
            if (servertype == "Server")
            {
                int chkuserdt = 0;
                
                chkuserdt = ilcen.UserLoginRestrictionChk();

                //2026 ori
                /*if (chkuserdt != 0)
                {
                    MessageBox.Show("Some node are working,Please close the node", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    r_value = 0;

                    this.Close();

                    return;
                }*/
                //2026
            }

            dgv_sinvoicename.Columns["fdbname"].Frozen = true;
            dgv_footer.Columns["ffdbname"].Frozen = true;
            pnl_formula.Visible = false;
            try
            {
                icomon.LoadVoucherType(cmb_vouchertype);


                icomon.LoadAccountMasterSITS(cmb_debitdef);

                icomon.LoadAccountMasterSITS(cmb_creditdef);

                icomon.LoadcostcenterSITS(cmb_costcenterdef);

                icomon.LoadWarehouseSITS(cmb_warehousedef);

                icomon.Loadpaymentterms(cmb_paymentterms_def);

                icomon.LoadCurrency(cmb_currency_def);

                icomon.LoadState(cmb_palceofsupply_def);

                icomon.Loadaccountmaster(cmb_roundoff);

                try
                {
                    foreach (DataGridViewColumn col in dgv_sinvoicename.Columns)
                    {
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
                    }

                    foreach (DataGridViewColumn col in dgv_footer.Columns)
                    {
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
                    }

                    foreach (DataGridViewColumn col in dgv_custom.Columns)
                    {
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
                    }

                    foreach (DataGridViewColumn col in dgv_attachments.Columns)
                    {
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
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
                if (vnoflgs == 1)
                {
                    cmb_vouchertype.SelectedValue = vnumtypes;

                    funcreadonly(tab_headercustomsettings);

                    funcreadonly(tab_vouchersettings);

                    cmb_vouchertype.Enabled = false;

                    tab_salesinvoicetranssettings.SelectedTab = tab_salesinvoicetranssettings.TabPages["tab_vouchersettings"];

                    tab_salesinvoicetranssettings.TabPages["tab_vouchersettings"].Focus();

                    btn_up.Enabled = false;

                    btn_down.Enabled = false;
                }
                else
                {
                    funcControl(tab_vouchersettings);
                }
            }
            catch
            {

            }

            
            dgv_sinvoicename.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgv_sinvoicename.MultiSelect = true;
            
           
        }


        public void funcreadonly(TabPage tab)
        {
            foreach (Control c in tab.Controls)
            {
                if (c is TextBox)
                {
                    (c as TextBox).Enabled = false;
                }
                else if (c is ComboBox)
                {
                    (c as ComboBox).Enabled = false;
                }
                else if (c is CheckBox)
                {
                    (c as CheckBox).Enabled = false;
                }
                else if (c is DataGridView)
                {
                    (c as DataGridView).Enabled = false;
                }
            }
        }



        public void funcControl(TabPage tab)
        {
            foreach (Control c in tab.Controls)
            {
                if ((c.GetType() != typeof(DataGridView)) && (c.GetType() != typeof(Button)))
                {
                    c.Click -= c_Click;
                    c.Click += c_Click;
                }
               
                
            }
        }

        public void c_Click(object sender, EventArgs e)
        {
            try
            {
                dgv_sinvoicename.ClearSelection();
                dgv_sinvoicename.CurrentCell = null;
                
            }
            catch
            {

            }
        }


        private void LoadTransactionSettingsVoucherT(int vouchertype)
        {

                dgv_custom.Rows.Clear();
                dgv_attachments.Rows.Clear();

                
                try
                {
                    for (int i = 0; i <= 29; i++)
                    {

                        var row = new DataGridViewRow();

                        dgv_custom.Rows.Add(row);

                       /* if (i <= 9)
                        {

                            dgv_custom.Rows[i].Cells[2].ReadOnly = true;
                            dgv_custom.Rows[i].Cells[3].ReadOnly = true;

                        }*/

                        dgv_custom.Rows[i].Cells[0].Value = (i + 1).ToString();
                        dgv_custom.Rows[i].Cells[1].Value = "fcustom" + (i + 1) + "";
                        String colname = icomon.GetTransactionCustomField("fcustom" + (i + 1) + "Text", transaction_salesinvoicesettings, vouchertype);
                        dgv_custom.Rows[i].Cells[2].Value = colname;

                        String dtype = icomon.GetTransactionCustomField("fcustom" + (i + 1) + "dtype", transaction_salesinvoicesettings, vouchertype);
                        dgv_custom.Rows[i].Cells[3].Value = dtype;
                        String filedview = icomon.GetTransactionCustomField("fcustom" + (i + 1) + "View", transaction_salesinvoicesettings, vouchertype);
                        dgv_custom.Rows[i].Cells[4].Value = filedview;



                    }
                }
                catch
                {

                }

                try
                {

                    for (int i = 0; i <= 4; i++)
                    {

                        var row = new DataGridViewRow();

                        dgv_attachments.Rows.Add(row);

                        dgv_attachments.Rows[i].Cells[0].Value = (i + 1).ToString();
                        dgv_attachments.Rows[i].Cells[1].Value = "fimage" + (i + 1) + "";
                        String colname = icomon.GetTransactionCustomField("fimage" + (i + 1) + "Text", transaction_salesinvoicesettings, vouchertype);
                        dgv_attachments.Rows[i].Cells[2].Value = colname;
                        String filedview = icomon.GetTransactionCustomField("fimage" + (i + 1) + "View", transaction_salesinvoicesettings, vouchertype);
                        dgv_attachments.Rows[i].Cells[4].Value = filedview;

                    }
                }

                catch
                {

                }

                try
                {
                    String title = "";

                    title = icomon.GetTransactionCustomField("fTitle", transaction_salesinvoicesettings, vouchertype);

                    if (title != "")
                    {
                        chk_ebable.Checked = true;
                        txt_title.Text = title;



                    }

                    else
                    {

                        txt_title.Text = "";

                        chk_ebable.Checked = false;

                    }
                }
                catch
                {

                }

            

        }


        private void GetsalesInvoice(int vouchertype, String dgvcount, int fvoucherfdflg)
        {
            

            int getj = 0;
            int geti = 0;
            dgv_sinvoicename.Rows.Clear();

            

                icomon.LoadDGVAccountMaster(fpostaccount);
                if (dgvcount != "")
                {
                    int cnt = int.Parse(dgvcount);
                    String accst = icomon.GetString(transaction_salesinvoicesettings, vouchertype, "fdgvsettings");

                   
                    try
                    {
                        for (int i = 0; i <= cnt; i++)
                        {
                            var row = new DataGridViewRow();

                            dgv_sinvoicename.Rows.Add(row);

                            String ffieldname = "";
                            String fdbname = "";
                            String fview = "";
                            String findex = "";
                            String fpreload = "";
                            String formula = "";
                            String formulatype = "";
                            String addtonet = "";
                            String roff = "";
                            String postaccount = "";
                            string columnindex = "";
                            String fieldtypes = "";
                            String width = "";

                            ffieldname = icomon.Settingvalue(accst, "Fieldname" + (i + 1) + "=");

                            fdbname = icomon.Settingvalue(accst, "DBname" + (i + 1) + "=");
                            fview = icomon.Settingvalue(accst, "view" + (i + 1) + "=");
                            findex = icomon.Settingvalue(accst, "index" + (i + 1) + "=");
                            fpreload = icomon.Settingvalue(accst, "preload" + (i + 1) + "=");
                            formula = icomon.Settingvalue(accst, "formula" + (i + 1) + "=");
                            formulatype = icomon.Settingvalue(accst, "formulatype" + (i + 1) + "=");
                            addtonet = icomon.Settingvalue(accst, "addtonet" + (i + 1) + "=");
                            roff = icomon.Settingvalue(accst, "Roff" + (i + 1) + "=");
                            postaccount = icomon.Settingvalue(accst, "postaccount" + (i + 1) + "=");
                            int postacc = int.Parse(postaccount);

                            columnindex = icomon.Settingvalue(accst, "columnindex" + (i + 1) + "=");
                            int colindex = int.Parse(columnindex);

                            fieldtypes = icomon.Settingvalue(accst, "fieldtypes" + (i + 1) + "=");
                            width = icomon.Settingvalue(accst, "width" + (i + 1) + "=");


                            dgv_sinvoicename.Rows[i].Cells[0].Value = i;
                            dgv_sinvoicename.Rows[i].Cells[2].Value = ffieldname;
                            dgv_sinvoicename.Rows[i].Cells[3].Value = fdbname;

                            dgvname.Add(fdbname);

                            dgv_sinvoicename.Rows[i].Cells[5].Value = fview;
                            dgv_sinvoicename.Rows[i].Cells[6].Value = findex;
                            dgv_sinvoicename.Rows[i].Cells[4].Value = fpreload;

                            dgv_sinvoicename.Rows[i].Cells[7].Value = formula;
                            dgv_sinvoicename.Rows[i].Cells[8].Value = formulatype;
                            dgv_sinvoicename.Rows[i].Cells[9].Value = addtonet;
                            dgv_sinvoicename.Rows[i].Cells[10].Value = roff;
                            dgv_sinvoicename.Rows[i].Cells[11].Value = postacc;
                            dgv_sinvoicename.Rows[i].Cells[12].Value = colindex;
                            dgv_sinvoicename.Rows[i].Cells[14].Value = width;

                            String fieldtype = icomon.SettingValueForFieldType("fextra", fdbname);

                            if (fieldtype != "")
                            {
                                
                                dgv_sinvoicename.Rows[i].Cells[13].Value = fieldtypes;

                            }
                            else
                            {
                                
                                dgv_sinvoicename.Rows[i].Cells[13].Value = fieldtypes;
                            }


                            
                            Readonlydgvcolumn(fdbname, i);

                            
                            geti = i;
                        }

                    }

                    catch
                    {

                    }

                    try
                    {
                        for (int i = 0; i < dgvforsalesinvoice.dgv_salinv.Columns.Count; i++)
                        {

                            String headertext = dgvforsalesinvoice.dgv_salinv.Columns[i].HeaderText.ToString();

                            String name = dgvforsalesinvoice.dgv_salinv.Columns[i].Name.ToString();

                            String visible = dgvforsalesinvoice.dgv_salinv.Columns[i].Visible.ToString();

                            

                            if (visible != "False")
                            {

                                String value = "";
                                for (int q = 0; q < dgvname.Count; q++)
                                {

                                    String namechk = dgvname[q].ToString();

                                    if (namechk == name)
                                    {
                                        value = "yes";

                                        break;
                                    }
                                    else
                                    {
                                        value = "No";

                                        continue;
                                    }
                                }

                                if (value == "No")
                                {
                                    ++geti;

                                    var row = new DataGridViewRow();

                                    dgv_sinvoicename.Rows.Add(row);

                                    String view = "Hidden";

                                    String formulatype = "Percentage";

                                    String addtonet = "No";

                                    String fieldtypeName = "Text";

                                    String width = "1";

                                    

                                    dgv_sinvoicename.Rows[geti].Cells[0].Value = geti;

                                    dgv_sinvoicename.Rows[geti].Cells[2].Value = headertext;

                                    dgv_sinvoicename.Rows[geti].Cells[3].Value = name;

                                    dgv_sinvoicename.Rows[geti].Cells[5].Value = view;


                                    

                                    dgv_sinvoicename.Rows[geti].Cells[8].Value = formulatype;

                                    dgv_sinvoicename.Rows[geti].Cells[9].Value = addtonet;

                                  
                                    dgv_sinvoicename.Rows[geti].Cells[13].ReadOnly = true;

                                  

                                    dgv_sinvoicename.Rows[geti].Cells["fcolumnindex"].Value = geti;

                                    

                                    dgv_sinvoicename.Rows[geti].Cells[14].Value = width;


                                    
                                    String fieldtype = icomon.SettingValueForFieldType("fextra", name);

                                    if (fieldtype != "")
                                    {
                                        
                                        dgv_sinvoicename.Rows[i].Cells[13].Value = "Text";

                                    }
                                    else
                                    {
                                        dgv_sinvoicename.Rows[i].Cells[13].Value = "";
                                    }
                                    

                                    Readonlydgvcolumn(name, geti);

                                    

                                }
                            }



                        }
                    }
                    catch
                    {

                    }
         
                }
                else
                {

                    try
                    {
                        

                        int j = 0;



                        for (int i = 0; i < dgvforsalesinvoice.dgv_salinv.Columns.Count; i++)
                        {


                            String headertext = dgvforsalesinvoice.dgv_salinv.Columns[i].HeaderText.ToString();

                            String name = dgvforsalesinvoice.dgv_salinv.Columns[i].Name.ToString();

                            String visible = dgvforsalesinvoice.dgv_salinv.Columns[i].Visible.ToString();

                            String view = "Hidden";

                            String formulatype = "Percentage";

                            String addtonet = "No";

                            String fieldtypeName = "Text";

                            String width = "1";

                            if (visible == "True")
                            {

                                var row = new DataGridViewRow();

                                dgv_sinvoicename.Rows.Add(row);

                                dgv_sinvoicename.Rows[j].Cells[0].Value = j;


                                dgv_sinvoicename.Rows[j].Cells[3].Value = name;


                                if ((fvoucherfdflg == 2) || (fvoucherfdflg == 10) || (fvoucherfdflg == 11) || (fvoucherfdflg == 19) || (fvoucherfdflg == 20)) //2-purchase bill,10-purchase order,11-Material Receipt Note,19-Journal,20-Contra
                                {
                                    if (name == "fdebitacc")
                                    {
                                        headertext = "Account";

                                        if ((fvoucherfdflg == 19) || (fvoucherfdflg == 20))
                                        {
                                            view = "Normal";

                                            width = "4";
                                        }
                                    }
                                    else if (name == "fcreditacc")
                                    {
                                        headertext = "Account1";
                                    }
                                }

                                
                                
                                if ((name == "SNo") || (name == "fprodid") || (name == "fdesc") || (name == "ftax") || (name == "funit") || (name == "fqty") || (name == "fgross") || (name == "frate"))
                                {

                                    if ((fvoucherfdflg != 16) && (fvoucherfdflg != 17) && (fvoucherfdflg != 18) && (fvoucherfdflg != 19) && (fvoucherfdflg != 20))//16-Receipts,17-Payments,18-Petty Cash
                                    {
                                        view = "Normal";
                                    }

                                    
                                    if (name == "SNo")
                                    {
                                        view = "Readonly";
                                    }

                                   

                                    if ((fvoucherfdflg != 19) && (fvoucherfdflg != 20))
                                    {

                                        if (name == "fprodid")
                                        {
                                            headertext = "Product";

                                            width = "4";
                                        }
                                        else if (name == "fdesc")
                                        {
                                            headertext = "Description";

                                            width = "3";
                                        }
                                        else if (name == "ftax")
                                        {
                                            headertext = "Tax";

                                            if ((fvoucherfdflg == 4) || (fvoucherfdflg == 5) || (fvoucherfdflg == 6) || (fvoucherfdflg == 8) || (fvoucherfdflg == 13))//4-opening stock,5-stock excess,6-stock shortage,8-Estimation  //((fvoucherfdflg == 1) || (fvoucherfdflg == 2))
                                            {
                                                view = "Hidden";
                                            }
                                        }
                                        else if (name == "funit")
                                        {
                                            headertext = "Unit";
                                        }
                                        else if (name == "fqty")
                                        {
                                            headertext = "Quantity";
                                        }
                                        else if (name == "fgross")
                                        {
                                            headertext = "Gross";
                                            if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                            {
                                                view = "Normal";

                                                headertext = "Amount";

                                                dgv_sinvoicename.Rows[j].Cells[6].Value = 5;
                                            }
                                        }
                                        else if (name == "frate")
                                        {
                                            headertext = "Rate";
                                        }
                                    }
                                }

                                if (name == "fdisper")
                                {

                                    if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                    {
                                        dgv_sinvoicename.Rows[j].Cells[7].Value = "";

                                        headertext = "Tds";

                                        view = "Hidden";

                                        formulatype = "Value";

                                        dgv_sinvoicename.Rows[j].Cells[6].Value = 3;
                                    }
                                    else
                                    {
                                        if ((fvoucherfdflg != 19) && (fvoucherfdflg != 20))
                                        {
                                            dgv_sinvoicename.Rows[j].Cells[7].Value = "-fgross";

                                            if ((fvoucherfdflg != 4) && (fvoucherfdflg != 5) && (fvoucherfdflg != 6) && (fvoucherfdflg != 13))
                                            {
                                                view = "Normal";
                                            }

                                            headertext = "Discount";
                                        }
                                    }
                                }

                                if (name == "fdisvalueper")
                                {
                                    if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                    {
                                        dgv_sinvoicename.Rows[j].Cells[7].Value = "";

                                        headertext = "DebitAmt";

                                        view = "Hidden";

                                        formulatype = "Value";

                                        dgv_sinvoicename.Rows[j].Cells[6].Value = 4;
                                    }
                                }

                                if (name == "fpackingper")
                                {

                                    if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                    {
                                        dgv_sinvoicename.Rows[j].Cells[7].Value = "";

                                        headertext = "Packing";
                                    }
                                    else
                                    {
                                        if ((fvoucherfdflg != 19) && (fvoucherfdflg != 20))
                                        {
                                            dgv_sinvoicename.Rows[j].Cells[7].Value = "fgross+fdisval";

                                            if ((fvoucherfdflg != 4) && (fvoucherfdflg != 5) && (fvoucherfdflg != 6) && (fvoucherfdflg != 8) && (fvoucherfdflg != 13)) //((fvoucherfdflg != 1) && (fvoucherfdflg != 2))
                                            {
                                                view = "Normal";
                                            }

                                            headertext = "Packing";
                                        }
                                    }
                                    
                                }
                                if (name == "ffreightper")
                                {
                                    if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                    {
                                        headertext = "Freight";
                                    }
                                    else
                                    {
                                        if ((fvoucherfdflg != 19) && (fvoucherfdflg != 20))
                                        {
                                            formulatype = "Value";

                                            if ((fvoucherfdflg != 1) && (fvoucherfdflg != 4) && (fvoucherfdflg != 5) && (fvoucherfdflg != 6) && (fvoucherfdflg != 8) && (fvoucherfdflg != 13))//((fvoucherfdflg != 1) && (fvoucherfdflg != 2))
                                            {
                                                view = "Normal";
                                            }

                                            headertext = "Freight";
                                        }
                                    }
                                }
                                if (name == "ftaxableval")
                                {

                                    if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                    {
                                        dgv_sinvoicename.Rows[j].Cells[7].Value = "";

                                        formulatype = "Value";

                                        
                                        headertext = "Taxable Value";
                                    }
                                    else
                                    {
                                        if ((fvoucherfdflg != 19) && (fvoucherfdflg != 20))
                                        {

                                            dgv_sinvoicename.Rows[j].Cells[7].Value = "fgross+fdisval+fpackingval+ffrieightval";

                                            formulatype = "Value";

                                            if ((fvoucherfdflg != 4) && (fvoucherfdflg != 5) && (fvoucherfdflg != 6) && (fvoucherfdflg != 8) && (fvoucherfdflg != 13)) //((fvoucherfdflg != 1) && (fvoucherfdflg != 2))
                                            {
                                                view = "Normal";
                                            }

                                            headertext = "Taxable Value";
                                        }
                                    }
                                }
                                if (name == "fcgstper")
                                {
                                    if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                    {
                                        dgv_sinvoicename.Rows[j].Cells[7].Value = "";

                                        headertext = "CGST";
                                    }
                                    else
                                    {
                                        if ((fvoucherfdflg != 19) && (fvoucherfdflg != 20))
                                        {


                                            dgv_sinvoicename.Rows[j].Cells[7].Value = "ftaxableval";

                                            if ((fvoucherfdflg != 4) && (fvoucherfdflg != 5) && (fvoucherfdflg != 6) && (fvoucherfdflg != 8) && (fvoucherfdflg != 13)) //((fvoucherfdflg != 1) && (fvoucherfdflg != 2))
                                            {
                                                view = "Normal";
                                            }


                                            headertext = "CGST";
                                        }
                                    }

                                }
                                if (name == "fsgstper")
                                {
                                    if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                    {
                                        dgv_sinvoicename.Rows[j].Cells[7].Value = "";

                                        
                                        headertext = "SGST";
                                    }
                                    else
                                    {
                                        if ((fvoucherfdflg != 19) && (fvoucherfdflg != 20))
                                        {


                                            dgv_sinvoicename.Rows[j].Cells[7].Value = "ftaxableval";

                                            if ((fvoucherfdflg != 4) && (fvoucherfdflg != 5) && (fvoucherfdflg != 6) && (fvoucherfdflg != 8) && (fvoucherfdflg != 13)) //((fvoucherfdflg != 1) && (fvoucherfdflg != 2))
                                            {
                                                view = "Normal";
                                            }

                                            headertext = "SGST";
                                        }
                                    }

                                }
                                if (name == "figstper")
                                {
                                    if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                    {
                                        dgv_sinvoicename.Rows[j].Cells[7].Value = "";

                                       
                                        headertext = "IGST";
                                    }
                                    else
                                    {
                                        if ((fvoucherfdflg != 19) && (fvoucherfdflg != 20))
                                        {


                                            dgv_sinvoicename.Rows[j].Cells[7].Value = "ftaxableval";

                                            if ((fvoucherfdflg != 4) && (fvoucherfdflg != 5) && (fvoucherfdflg != 6) && (fvoucherfdflg != 8) && (fvoucherfdflg != 13)) //((fvoucherfdflg != 1) && (fvoucherfdflg != 2))
                                            {
                                                view = "Normal";
                                            }


                                            headertext = "IGST";
                                        }
                                    }

                                }
                                
                                

                                
                                if ((name == "fgross") || (name == "fdisval") || (name == "fpackingval") || (name == "ffrieightval") || (name == "fcgstval") || (name == "fsgstval") || (name == "figstval"))
                                {
                                    if ((fvoucherfdflg != 19) && (fvoucherfdflg != 20))
                                    {

                                        if ((fvoucherfdflg == 4) || (fvoucherfdflg == 5) || (fvoucherfdflg == 6) || (fvoucherfdflg == 13)) //(fvoucherfdflg == 1)
                                        {
                                            if (name == "fgross")
                                            {
                                                addtonet = "Yes";
                                            }
                                        }
                                        else if (fvoucherfdflg == 8)  //(fvoucherfdflg == 2)
                                        {
                                            if ((name == "fgross") || (name == "fdisval"))
                                            {
                                                addtonet = "Yes";
                                            }

                                        }
                                        else if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                        {
                                            if ((name == "fgross") || (name == "fdisval"))
                                            {
                                                addtonet = "Yes";
                                            }

                                        }
                                        else if (fvoucherfdflg == 1)
                                        {
                                            if (name == "ffrieightval")
                                            {
                                                addtonet = "No";
                                            }
                                            else
                                            {
                                                addtonet = "Yes";
                                            }

                                        }
                                        else
                                        {
                                            addtonet = "Yes";
                                        }

                                        if (name == "fdisval")
                                        {


                                            if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                            {
                                                headertext = "Tds";
                                            }
                                            else
                                            {
                                                headertext = "Discount";
                                            }
                                        }
                                        else if (name == "fpackingval")
                                        {
                                            headertext = "Packing";
                                        }
                                        else if (name == "ffrieightval")
                                        {
                                            headertext = "Freight";
                                        }
                                        else if (name == "fcgstval")
                                        {
                                            headertext = "CGST";
                                        }
                                        else if (name == "fsgstval")
                                        {
                                            headertext = "SGST";
                                        }
                                        else if (name == "figstval")
                                        {
                                            headertext = "IGST";
                                        }
                                    }
                                }

                                if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                {
                                    if ((name == "fdisvalueval"))
                                    {
                                        addtonet = "Yes";

                                        headertext = "DebitAmt";
                                    }
                                    else if ((name == "fextra1"))
                                    {
                                        view = "Normal";

                                        headertext = "Cheque No";

                                        dgv_sinvoicename.Rows[j].Cells[6].Value = 1;
                                    }
                                    else if ((name == "fextra2"))
                                    {
                                        view = "Normal";

                                        headertext = "Cheque Date";

                                        dgv_sinvoicename.Rows[j].Cells[6].Value = 2;
                                    }

                                    if ((name == "flinkstatus0"))
                                    {
                                        view = "Normal";

                                        headertext = "Bill Adjustment";

                                        dgv_sinvoicename.Rows[j].Cells[6].Value = 6;
                                    }

                                    if (name == "fextra3")
                                    {
                                        view = "Normal";

                                        headertext = "Narration";

                                        dgv_sinvoicename.Rows[j].Cells[6].Value = 7;

                                        width = "3";
                                    }
                                }

                                if ((fvoucherfdflg == 19) || (fvoucherfdflg == 20))
                                {
                                    if ((name == "fextra1"))
                                    {
                                        view = "Normal";

                                        headertext = "Remarks";

                                        width = "4";

                                        fieldtypeName = "Multiline Text";
                                    }
                                    else if ((name == "fdebitamount"))
                                    {
                                        view = "Normal";

                                        headertext = "Debit Amount";

                                        
                                    }
                                    else if ((name == "fcreditamount"))
                                    {
                                        view = "Normal";

                                        headertext = "Credit Amount";


                                    }
                                }


                                dgv_sinvoicename.Rows[j].Cells[2].Value = headertext;

                                dgv_sinvoicename.Rows[j].Cells[5].Value = view;

                                dgv_sinvoicename.Rows[j].Cells[8].Value = formulatype;

                                dgv_sinvoicename.Rows[j].Cells[9].Value = addtonet;

                                dgv_sinvoicename.Rows[j].Cells["fcolumnindex"].Value = i;

                                dgv_sinvoicename.Rows[j].Cells[14].Value = width;


                                String fieldtype = icomon.SettingValueForFieldType("fextra", name);

                                if (fieldtype != "")
                                {
                                    if ((fvoucherfdflg == 16) || (fvoucherfdflg == 17) || (fvoucherfdflg == 18))
                                    {
                                        
                                        if (name == "fextra2")
                                        {
                                            fieldtypeName = "Masked Date";
                                        }
                                        else if (name == "fextra3")
                                        {
                                            fieldtypeName = "Multiline Text";
                                        }
                                    }

                                    dgv_sinvoicename.Rows[j].Cells[13].Value = fieldtypeName;


                                }
                                else
                                {
                                    

                                    dgv_sinvoicename.Rows[j].Cells[13].Value = "";
                                }


                                Readonlydgvcolumn(name, j);


                                j++;



                            }


                        }


                    }
                    catch
                    {

                    }
                }

        }


        
        public void Readonlydgvcolumn(String name, int j)
        {
            dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = true;

            dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = true;

            dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = true;

            dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = true;

            dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = true;

            dgv_sinvoicename.Rows[j].Cells[13].ReadOnly = true;

            if ((name == "fqty") || (name == "fgross") || (name == "frate") || (name == "fmrp"))
            {
                dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;
                if (name == "fgross")
                {
                    dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;
                }
            }
            else if (name == "fdisper")
            {
                dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
            }
            else if (name == "fdisval")
            {
                dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
            }
            else if (name == "fpackingper")
            {
                dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
            }
            else if (name == "fpackingval")
            {
                dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
            }
            else if (name == "ffreightper")
            {
                dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
            }
            else if (name == "ffrieightval")
            {
                dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
            }
            else if (name == "fdisvalueper")
            {
                dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
            }
            else if (name == "fdisvalueval")
            {
                dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
            }
            else if (name == "fcgstper")
            {
                dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
            }
            else if (name == "fcgstval")
            {
                dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
            }
            else if (name == "fsgstper")
            {
                dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
            }
            else if (name == "fsgstval")
            {
                dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
            }
            else if (name == "figstper")
            {
                dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
            }
            else if (name == "figstval")
            {
                dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
            }
            else if (name == "fcessper")
            {
                dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
            }
            else if (name == "fcessval")
            {
                dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
            }
            else if (name == "fnettotalper")
            {
                dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
            }
            else if (name == "ftaxableval")
            {
               

                dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
            }
           
            else
            {
                String beforetaxper = icomon.SettingValueForFieldType("fbeforetaxper", name);
                if (beforetaxper != "")
                {
                    dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                    dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                    dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
                }

                String beforetaxval = icomon.SettingValueForFieldType("fbeforetaxval", name);
                if (beforetaxval != "")
                {
                    dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                    dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
                }

                String taxper = icomon.SettingValueForFieldType("ftaxper", name);
                if (taxper != "")
                {
                    dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                    dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                    dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
                }

                String taxval = icomon.SettingValueForFieldType("ftaxval", name);
                if (taxval != "")
                {
                    dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                    dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
                }

                String aftertaxper = icomon.SettingValueForFieldType("faftertaxper", name);
                if (aftertaxper != "")
                {
                    dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                    dgv_sinvoicename.Rows[j].Cells[7].ReadOnly = false;

                    dgv_sinvoicename.Rows[j].Cells[8].ReadOnly = false;
                }

                String aftertaxval = icomon.SettingValueForFieldType("faftertaxval", name);
                if (aftertaxval != "")
                {
                    dgv_sinvoicename.Rows[j].Cells[9].ReadOnly = false;

                    dgv_sinvoicename.Rows[j].Cells[11].ReadOnly = false;
                }


                String extra = icomon.SettingValueForFieldType("fextra", name);

                if (extra != "")
                {

                    dgv_sinvoicename.Rows[j].Cells[4].ReadOnly = false;

                    dgv_sinvoicename.Rows[j].Cells[13].ReadOnly = false;
                    
                }
                
            }
        }


        private void GetfooterSettings(int vouchertype , String dgvcount)
        {
            
            dgv_footer.Rows.Clear();

           
                icomon.LoadDGVAccountMaster(ffaccountposting);
                if (dgvcount == "")
                {
                    
                    
                    try
                    {
                        for (int i = 0; i <= 14; i++)
                        {

                            var row = new DataGridViewRow();

                            dgv_footer.Rows.Add(row);


                            String colname = "";
                            dgv_footer.Rows[i].Cells[1].Value = colname;

                            String dbname = "input" + (i);
                            dgv_footer.Rows[i].Cells[2].Value = dbname;

                            String dtype = "Decimal";
                            dgv_footer.Rows[i].Cells[3].Value = dtype;

                            String filedview = "Hidden";

                            dgv_footer.Rows[i].Cells[4].Value = filedview;

                            String postingaccount = "0";
                            dgv_footer.Rows[i].Cells[5].Value = int.Parse(postingaccount);

                            String Addtonet = "No";
                            dgv_footer.Rows[i].Cells[6].Value = Addtonet;

                            String Roff = "";
                            dgv_footer.Rows[i].Cells[7].Value = Roff;

                            String preload = "";
                            dgv_footer.Rows[i].Cells[8].Value = preload;

                            String formula = "";
                            dgv_footer.Rows[i].Cells[9].Value = formula;

                            String formulatype = "Percentage";
                            dgv_footer.Rows[i].Cells[10].Value = formulatype;



                        }
                    }
                    catch
                    {

                    }
                }
                else
                {
                    
                    try
                    {
                        for (int i = 0; i <= 14; i++)
                        {

                            var row = new DataGridViewRow();

                            dgv_footer.Rows.Add(row);

                            
                            String colname = icomon.GetTransactionCustomField("finput" + (i + 1) + "Text", transaction_footer, vouchertype);
                            dgv_footer.Rows[i].Cells[1].Value = colname;

                            String dbname = icomon.GetTransactionCustomField("finput" + (i + 1) + "dbname", transaction_footer, vouchertype);
                            dgv_footer.Rows[i].Cells[2].Value = dbname;

                            String dtype = icomon.GetTransactionCustomField("finput" + (i + 1) + "dtype", transaction_footer, vouchertype);
                            dgv_footer.Rows[i].Cells[3].Value = dtype;
                            String filedview = icomon.GetTransactionCustomField("finput" + (i + 1) + "View", transaction_footer, vouchertype);
                            dgv_footer.Rows[i].Cells[4].Value = filedview;

                            String postingaccount = icomon.GetTransactionCustomField("faccountposting" + (i + 1), transaction_footer, vouchertype);
                            dgv_footer.Rows[i].Cells[5].Value = int.Parse(postingaccount);

                            String Addtonet = icomon.GetTransactionCustomField("faddtonet" + (i + 1), transaction_footer, vouchertype);
                            dgv_footer.Rows[i].Cells[6].Value = Addtonet;

                            String Roff = icomon.GetTransactionCustomField("froff" + (i + 1), transaction_footer, vouchertype);
                            dgv_footer.Rows[i].Cells[7].Value = Roff;

                            String preload = icomon.GetTransactionCustomField("fpreload" + (i + 1), transaction_footer, vouchertype);
                            dgv_footer.Rows[i].Cells[8].Value = preload;

                            String formula = icomon.GetTransactionCustomField("fformula" + (i + 1), transaction_footer, vouchertype);
                            dgv_footer.Rows[i].Cells[9].Value = formula;

                            String formulatype = icomon.GetTransactionCustomField("fformulatype" + (i + 1), transaction_footer, vouchertype);
                            dgv_footer.Rows[i].Cells[10].Value = formulatype;

                            


                        }
                    }
                    catch
                    {

                    }
                }
            
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chk_ebable_CheckedChanged(object sender, EventArgs e)
        {

            if (chk_ebable.Checked == true)
            {

                String title = "";

                title = icomon.GetTransactionCustomField("fTitle", transaction_salesinvoicesettings, voucherindex);

                txt_title.Enabled = true;
                txt_title.Text = title;

            }


            else
            {

                txt_title.Enabled = false;
                txt_title.Text = "";
            }
        }

        private void SaveTransactionMasterSettings(int vouchertype)
        {
            String update = "";

            

            
            String titlename = "fTitle=''";
            

            if (chk_ebable.Checked == true)
            {
                try
                {

                    for (int i = 0; i <= 29; i++)
                    {
                        String name = "";
                        String dtype = "";

                        try
                        {
                            name = dgv_custom.Rows[i].Cells[2].Value.ToString();
                        }

                        catch (Exception E)
                        {
                            name = "";
                        }
                        if (name.Contains("'"))
                        {
                            name = name.Replace("'", "''");
                        }


                        update = update + "fcustom" + (i + 1) + "dtype='" + dgv_custom.Rows[i].Cells[3].Value.ToString() + "',";
                        update = update + "fcustom" + (i + 1) + "View='" + dgv_custom.Rows[i].Cells[4].Value.ToString() + "',";
                        update = update + "fcustom" + (i + 1) + "Text='" + name + "',";
                      
                    
                        dtype = dgv_custom.Rows[i].Cells[3].Value.ToString();

                        if ((name != "") && (dtype != ""))
                        {
                            String dname = "";
                            dname = "fcustom" + (i + 1) + "";
                            bool chnflg = icomon.SetCustomTableDtype(dname, dtype, transaction_customtable);



                            if (chnflg == false)
                            {
                                MessageBox.Show("" + name + " column datatype cannot be changed", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                return;

                            }

                        }



                    }

                }
                catch (Exception E)
                { }

                try
                {
                    for (int i = 0; i <= 4; i++)
                    {
                        String name = "";
                        String dtype = "";

                        try
                        {
                            name = dgv_attachments.Rows[i].Cells[2].Value.ToString();
                        }

                        catch (Exception E)
                        {
                            name = "";
                        }

                        update = update + "fimage" + (i + 1) + "View='" + dgv_attachments.Rows[i].Cells[4].Value.ToString() + "',";
                        update = update + "fimage" + (i + 1) + "Text='" + name + "',";


                    }

                }
                catch (Exception E) 
                { }
            }

            if (txt_title.Text.Trim() != "")
            {
                titlename = "fTitle='" + txt_title.Text.Trim() + "'";

            }



            update = "Update " + transaction_salesinvoicesettings + " set " + update + "" + titlename + " where fvoucherindex=" + vouchertype + "";



            
            

            bool updtflg = icomon.UpdateSettings(update);


            if (txt_declaration.Text != "")      //fcustom2DBnameinsert
            {
                string dec = txt_declaration.Text.Replace("\r\n", "\r\n");



                update = "Update " + transaction_salesinvoicesettings + " set  fcustom2DBname='" + dec + "' where fvoucherindex=" + vouchertype + "";

            }

             updtflg = icomon.UpdateSettings(update);


            if (updtflg == true)
            {
                MessageBox.Show("Updated", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {

                MessageBox.Show("This action can't be perform at Node", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if ((chk_ebable.Checked == false) || (txt_title.Text.Trim() == ""))
            {
                MessageBox.Show("Enter Title", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int vtype = 0;
            try
            {
                vtype = int.Parse(cmb_vouchertype.SelectedValue.ToString());
            }
            catch
            {
                vtype = 0;
            }

            if (vtype != 0)
            {
                if (chk_ebable.Checked == true)
                {
                    try
                    {
                        SaveTransactionMasterSettings(vtype);
                    }
                    catch { }
                }
            }

           
        }


        

        private void dgv_custom_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                String voucherindex = cmb_vouchertype.SelectedValue.ToString();

                int ind = dgv_custom.CurrentRow.Index;

                String indval = (ind + 1).ToString();

                String val = dgv_custom.Rows[ind].Cells[3].Value.ToString();

                String fieldval = "";

                try
                {

                    fieldval = dgv_custom.Rows[ind].Cells[2].Value.ToString();

                }

                catch (Exception E)
                {
                    fieldval = "";
                }

                String table_name = "fl_customcomboboxvoucher";

                if ((val == "Combobox") && (fieldval != ""))
                {

                    frm_custommastervoucher frm = new frm_custommastervoucher(indval, voucherindex, fieldval, table_name);//change

                    frm.ShowDialog();

                }


            }
        }

        private void cmb_vouchertype_SelectedIndexChanged(object sender, EventArgs e)
        {
            int vtype = 0;
            try
            {
                 vtype = int.Parse(cmb_vouchertype.SelectedValue.ToString());
            }
            catch
            {
                vtype = 0;
            }

            if (vtype != 0)
            {
                try
                {
                    int flgg = 0;
                    

                    int voucherfdflg = 0;

                    grp_productnamebox.Visible = true;

                    if ((vtype > 2999) && (vtype < 3101))//>=2999 //sales invoice
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";

                        

                        lbl_invoicdate.Text = "Invoice Date";
                        lbl_invoicno.Text = "Invoice No";
                        lbl_customerordno.Text = "Customer Order No";
                        lbl_orddate.Text = "Order Date";

                        

                        voucherfdflg = 1;

                    }
                    else if ((vtype >= 1) && (vtype < 101))//purchase bill
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "CreditAcc";
                        lbl_credit.Text = "DebitAcc";

                        

                        lbl_invoicdate.Text = "Date";
                        lbl_invoicno.Text = "Document No";
                        lbl_customerordno.Text = "Bill No";
                        lbl_orddate.Text = "Bill Date";

                        

                        voucherfdflg = 2;
                    }
                    else if ((vtype >= 101) && (vtype < 201))//sales return
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "CreditAcc";
                        lbl_credit.Text = "DebitAcc";

                        

                        lbl_invoicdate.Text = "Return Date";
                        lbl_invoicno.Text = "Return No";
                        lbl_customerordno.Text = "Invoice No";
                        lbl_orddate.Text = "Invoice Date";

                        

                        voucherfdflg = 3;
                    }
                    else if ((vtype >= 201) && (vtype < 301))//opening stock
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "CreditAcc";
                        lbl_credit.Text = "DebitAcc";

                       

                        lbl_invoicdate.Text = "Date";
                        lbl_invoicno.Text = "Document No";
                        lbl_customerordno.Text = "Invoice No";
                        lbl_orddate.Text = "Invoice Date";

                       

                        voucherfdflg = 4;

                    }
                    else if ((vtype >= 301) && (vtype < 401))//stock excess
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "CreditAcc";
                        lbl_credit.Text = "DebitAcc";

                       

                        lbl_invoicdate.Text = "Date";
                        lbl_invoicno.Text = "Document No";
                        lbl_customerordno.Text = "Invoice No";
                        lbl_orddate.Text = "Invoice Date";

                        

                        voucherfdflg = 5;
                    }

                    else if ((vtype >= 1001) && (vtype < 1101))//stock shortage
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";

                       

                        lbl_invoicdate.Text = "Date";
                        lbl_invoicno.Text = "Document No";
                        lbl_customerordno.Text = "Invoice No";
                        lbl_orddate.Text = "Invoice Date";

                        

                        voucherfdflg = 6;

                    }

                    else if ((vtype >= 3101) && (vtype < 3201))//Purchase return
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";

                        

                        lbl_invoicdate.Text = "Return Date";
                        lbl_invoicno.Text = "Return No";
                        lbl_customerordno.Text = "Invoice No";
                        lbl_orddate.Text = "Invoice Date";

                       

                        voucherfdflg = 7;

                    }
                    else if ((vtype >= 3201) && (vtype < 3301)) //Estimation
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";

                        

                        lbl_invoicdate.Text = "Invoice Date";
                        lbl_invoicno.Text = "Invoice No";
                        lbl_customerordno.Text = "Customer Order No";
                        lbl_orddate.Text = "Order Date";

                        

                        voucherfdflg = 8;

                    }
                    else if ((vtype >= 401) && (vtype < 501))//Stock Transfer
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";

                        

                        lbl_invoicdate.Text = "Date";
                        lbl_invoicno.Text = "Document No";
                        lbl_customerordno.Text = "Invoice No";
                        lbl_orddate.Text = "Invoice Date";

                        

                        voucherfdflg = 9;

                    }
                    else if ((vtype >= 501) && (vtype < 601))//purchase order
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "CreditAcc";
                        lbl_credit.Text = "DebitAcc";

                       

                        lbl_invoicdate.Text = "Date";
                        lbl_invoicno.Text = "Document No";
                        lbl_customerordno.Text = "Bill No";
                        lbl_orddate.Text = "Bill Date";

                        

                        voucherfdflg = 10;
                    }
                    else if ((vtype >= 601) && (vtype < 701))//Material Receipt Note
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "CreditAcc";
                        lbl_credit.Text = "DebitAcc";

                        

                        lbl_invoicdate.Text = "Date";
                        lbl_invoicno.Text = "Document No";
                        lbl_customerordno.Text = "Bill No";
                        lbl_orddate.Text = "Bill Date";

                        

                        voucherfdflg = 11;
                    }
                    else if ((vtype >= 3301) && (vtype < 3401))//Sales Order
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";

                        

                        lbl_invoicdate.Text = "Invoice Date";
                        lbl_invoicno.Text = "Invoice No";
                        lbl_customerordno.Text = "Customer Order No";
                        lbl_orddate.Text = "Order Date";

                        

                        voucherfdflg = 12;
                    }
                    else if ((vtype >= 3401) && (vtype < 3501))//Delivery Note
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";

                        

                        lbl_invoicdate.Text = "Invoice Date";
                        lbl_invoicno.Text = "Invoice No";
                        lbl_customerordno.Text = "Customer Order No";
                        lbl_orddate.Text = "Order Date";

                        

                        voucherfdflg = 13;

                    }
                    else if ((vtype >= 3501) && (vtype < 3601))//Sales Quotation
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";

                       

                        lbl_invoicdate.Text = "Invoice Date";
                        lbl_invoicno.Text = "Invoice No";
                        lbl_customerordno.Text = "Customer Order No";
                        lbl_orddate.Text = "Order Date";

                        

                        voucherfdflg = 14;
                    }
                    else if ((vtype >= 3601) && (vtype < 3701))//Link Closed Entry
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";

                        

                        lbl_invoicdate.Text = "Invoice Date";
                        lbl_invoicno.Text = "Invoice No";
                        lbl_customerordno.Text = "Customer Order No";
                        lbl_orddate.Text = "Order Date";

                        

                        voucherfdflg = 15;

                    }

                    if ((vtype >= 701) && (vtype < 801))//Receipts
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "CreditAcc";
                        lbl_credit.Text = "DebitAcc";


                        lbl_invoicdate.Text = "Receipt Date";
                        lbl_invoicno.Text = "Receipt No";
                        lbl_customerordno.Text = "Customer Bank";
                        lbl_orddate.Text = "Date";

                        
                        voucherfdflg = 16;

                        grp_productnamebox.Visible = false;
                    }
                    if ((vtype >= 3701) && (vtype < 3801))//Payments
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";



                        lbl_invoicdate.Text = "Payment Date";
                        lbl_invoicno.Text = "Payment No";
                        lbl_customerordno.Text = "Customer Bank";
                        lbl_orddate.Text = "Date";

                        
                        voucherfdflg = 17;

                        grp_productnamebox.Visible = false;
                    }

                    if ((vtype >= 3801) && (vtype < 3901))//Petty Cash
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";



                        lbl_invoicdate.Text = "Petty Cash Date";
                        lbl_invoicno.Text = "Petty Cash No";
                        lbl_customerordno.Text = "Customer Bank";
                        lbl_orddate.Text = "Date";

                        
                        voucherfdflg = 18;

                        grp_productnamebox.Visible = false;
                    }

                    if ((vtype >= 3901) && (vtype < 4001))//Journal
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";


                        lbl_invoicdate.Text = "Journal Date";
                        lbl_invoicno.Text = "Journal No";
                        lbl_customerordno.Text = "Narration";
                        lbl_orddate.Text = "Date";

                        voucherfdflg = 19;

                        grp_productnamebox.Visible = false;
                    }

                    if ((vtype >= 801) && (vtype < 901))//Contra
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";

                        lbl_invoicdate.Text = "Contra Date";
                        lbl_invoicno.Text = "Contra No";
                        lbl_customerordno.Text = "Narration";
                        lbl_orddate.Text = "Date";

                       
                        voucherfdflg = 20;

                        grp_productnamebox.Visible = false;
                    }

                    if ((vtype >= 901) && (vtype < 1001))//Credit Note
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "CreditAcc";
                        lbl_credit.Text = "DebitAcc";



                        lbl_invoicdate.Text = "Credit Date";
                        lbl_invoicno.Text = "Credit No";
                        lbl_customerordno.Text = "Invoice No";
                        lbl_orddate.Text = "Invoice Date";



                        voucherfdflg = 3;
                    }

                    if ((vtype >= 4001) && (vtype < 4101))//Debit Note
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";



                        lbl_invoicdate.Text = "Debit Date";
                        lbl_invoicno.Text = "Debit No";
                        lbl_customerordno.Text = "Invoice No";
                        lbl_orddate.Text = "Invoice Date";



                        voucherfdflg = 7;

                    }
                    if ((vtype >= 4101) && (vtype < 4201))//Pos
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";



                        lbl_invoicdate.Text = "Pos Date";
                        lbl_invoicno.Text = "Pos No";
                        lbl_customerordno.Text = "Customer Order No";
                        lbl_orddate.Text = "Order Date";



                        voucherfdflg = 1;
                    }


                    if ((vtype >= 4201) && (vtype < 4301))//Opening Balance
                    {
                        flgg = 1;
                        transaction_customtable = "fl_customheader" + vtype + "";
                        extratable = "fl_extrabody" + vtype + "";

                        lbl_debitacc.Text = "DebitAcc";
                        lbl_credit.Text = "CreditAcc";


                        lbl_invoicdate.Text = "Opening Balance Date";
                        lbl_invoicno.Text = "Opening Balance No";
                        lbl_customerordno.Text = "Narration";
                        lbl_orddate.Text = "Date";

                        voucherfdflg = 19;

                        grp_productnamebox.Visible = false;
                    }




                    String dgvcnt = icomon.GetString(transaction_salesinvoicesettings, vtype, "fdgvcount");


                    if (flgg == 1)
                    {
                        LoadTransactionSettingsVoucherT(vtype);

                        isalinvts.GetDefaultandView(vtype, cmb_debitdef, cmb_debit_view, cmb_creditdef, cmb_credit_view, cmb_costcenterdef, cmb_costcenter_view, cmb_warehousedef, cmb_warehouse_view, cmb_paymentterms_def, cmb_paymentterms_view, cmb_currency_def, cmb_currency_view, cmb_palceofsupply_def, cmb_placeofsupply_view, chk_shipto, cmb_shipto_view, chk_active, cmb_updatestock_view, chk_receipt, cmb_make_receipt, cmb_customerorderno_view, cmb_orderdate_view, cmb_invoicedate_view, cmb_invoiceno_view, chk_updatefinance, chk_round_off, cmb_roundoff, txt_stockvalue);



                        isalinvts.loadDefaultandViewproductitem(vtype, rbtn_pitem, rbtn_barcodenme, rbtn_pbarcode1,txt_declaration);


                        
                        
                        GetsalesInvoice(vtype, dgvcnt, voucherfdflg);

                        GetfooterSettings(vtype, dgvcnt);

                        voucherindex = vtype;
                    }

                   
                }
                catch { }
            }


            
        }

        private void btn_update1_Click(object sender, EventArgs e)
        {

            string productname = "0";

            if (rbtn_pitem.Checked == true)
            {
                productname = "0";
            }
            else if (rbtn_barcodenme.Checked == true)
            {
                productname = "1";
            }
            else if (rbtn_pbarcode1.Checked == true)
            {
                productname = "2";
            }



            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {

                MessageBox.Show("This action can't be perform at Node", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (pnl_formula.Visible == true)
                {
                    btn_pnl_close.PerformClick();
                    
                }
            }
            catch
            {

            }


            try
            {


                int vtype = 0;
                try
                {
                    vtype = int.Parse(cmb_vouchertype.SelectedValue.ToString());
                }
                catch
                {
                    vtype = 0;
                }

                int debitd = 0;
                try
                {
                    debitd = int.Parse(cmb_debitdef.SelectedValue.ToString());
                }
                catch
                {
                    debitd = 0;
                }

                int creditd = 0;
                try
                {
                    creditd = int.Parse(cmb_creditdef.SelectedValue.ToString());
                }
                catch
                {
                    creditd = 0;
                }

                int costcenterdef = 0;
                try
                {
                    costcenterdef = int.Parse(cmb_costcenterdef.SelectedValue.ToString());
                }
                catch
                {
                    costcenterdef = 0;
                }


                int warehousedef = 0;
                try
                {
                    warehousedef = int.Parse(cmb_warehousedef.SelectedValue.ToString());
                }
                catch
                {
                    warehousedef = 0;
                }

                int paymenttermsdef = 0;
                try
                {
                    paymenttermsdef = int.Parse(cmb_paymentterms_def.SelectedValue.ToString());
                }
                catch
                {
                    paymenttermsdef = 0;
                }

                int currencydef = 0;
                try
                {
                    currencydef = int.Parse(cmb_currency_def.SelectedValue.ToString());
                }
                catch
                {
                    currencydef = 0;
                }


                int placeofsupply = 0;
                try
                {
                    placeofsupply = int.Parse(cmb_palceofsupply_def.SelectedValue.ToString());
                }
                catch
                {
                    placeofsupply = 0;
                }

                int shipto = 0;
                if (chk_shipto.Checked == true)
                {
                    shipto = 1;
                }
                else
                {
                    shipto = 0;
                }

                int updatestockdef = 0;

                if (chk_active.Checked == true)
                {
                    updatestockdef = 1;
                }
                else
                {
                    updatestockdef = 0;
                }

                int makereceiptdef = 0;
                if (chk_receipt.Checked == true)
                {
                    makereceiptdef = 1;
                }
                else
                {
                    makereceiptdef = 0;
                }

                int updatefinance = 0;
                if (chk_updatefinance.Checked == true)
                {
                    updatefinance = 1;
                }
                else
                {
                    updatefinance = 0;
                }



                int roundoffauto = 0;
                if (chk_round_off.Checked == true)
                {
                    roundoffauto = 1;
                }
                else
                {
                    roundoffauto = 0;
                }

                int roundoffautoaccpost = 0;
                try
                {
                    roundoffautoaccpost = int.Parse(cmb_roundoff.SelectedValue.ToString());
                }
                catch
                {
                    roundoffautoaccpost = 0;
                }

                

                if (txt_stockvalue.Text == "")
                {
                    MessageBox.Show("Enter Formula for StockValue", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txt_stockvalue.Focus();

                    return;
                }

                int costcenterbodychk = 0;
                try
                {
                    costcenterbodychk = int.Parse(cmb_costcenter_view.SelectedIndex.ToString());
                }
                catch
                {
                    costcenterbodychk = 0;
                }


                int warehousebodychk = 0;
                try
                {
                    warehousebodychk = int.Parse(cmb_warehouse_view.SelectedIndex.ToString());
                }
                catch
                {
                    warehousebodychk = 0;
                }


                int creditbodychk = 0;
                try
                {
                    creditbodychk = int.Parse(cmb_credit_view.SelectedIndex.ToString());
                }
                catch
                {
                    creditbodychk = 0;
                }

                int debitbodychk = 0;
                try
                {
                    debitbodychk = int.Parse(cmb_debit_view.SelectedIndex.ToString());
                }
                catch
                {
                    creditbodychk = 0;
                }

                //validation


                if (cmb_debit_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select DebitAcc View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_debit_view.Focus();

                    return;
                }

                if (cmb_credit_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select CreditAcc View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_credit_view.Focus();

                    return;
                }

                if (cmb_costcenter_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Costcenter View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_costcenter_view.Focus();

                    return;
                }

                if (cmb_warehouse_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Warehouse View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_warehouse_view.Focus();

                    return;
                }

                if (cmb_paymentterms_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Paymentterms View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_paymentterms_view.Focus();

                    return;
                }

                if (cmb_currency_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Currency View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_currency_view.Focus();

                    return;
                }

                if (cmb_placeofsupply_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Placeofsupply View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_placeofsupply_view.Focus();

                    return;
                }

                

                if (cmb_updatestock_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Updatestock View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_updatestock_view.Focus();

                    return;
                }

                if (cmb_customerorderno_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Customerorderno View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_customerorderno_view.Focus();

                    return;
                }

                if (cmb_orderdate_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Orderdate View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_orderdate_view.Focus();

                    return;
                }

                if (cmb_invoicedate_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Invoicedate View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_invoicedate_view.Focus();

                    return;
                }

                if (cmb_invoiceno_view.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Invoiceno View", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cmb_invoiceno_view.Focus();

                    return;
                }

                int ind1 = 0;
                int ind2 = 0;
                ////index validation
                for (int i = 0; i < dgv_sinvoicename.Rows.Count; i++)
                {
                    ind1 = 0;
                    try
                    {
                        ind1 = Convert.ToInt32(dgv_sinvoicename.Rows[i].Cells[6].Value.ToString());
                    }
                    catch
                    {
                        ind1 = 0;
                    }
                    String fieldname = dgv_sinvoicename.Rows[i].Cells[2].Value.ToString();
                    for (int j = i + 1; j < dgv_sinvoicename.Rows.Count; j++)
                    {


                        ind2 = 0;
                        try
                        {
                            ind2 = Convert.ToInt32(dgv_sinvoicename.Rows[j].Cells[6].Value.ToString());
                        }
                        catch
                        {
                            ind2 = 0;
                        }


                        if ((ind1 == 0) && (ind2 == 0))
                        {
                            continue;
                        }

                        if (ind1 == ind2)
                        {
                            int index = Convert.ToInt32(dgv_sinvoicename.Rows[j].Cells[6].Value.ToString());

                            MessageBox.Show("Please change the SNo " + j + " and Selected index value " + index + " for SNo " + i + "", "Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgv_sinvoicename.Rows[j].Cells[6].Value = "";
                            dgv_sinvoicename.BeginEdit(true);

                            return;
                        }
                    }

                }

                bool updatechk = false;
                if (vtype != 0)
                {

                    for (int i = 0; i < dgv_sinvoicename.Rows.Count; i++)
                    {
                        String dbname = "";
                        String view = "";

                        dbname = dgv_sinvoicename.Rows[i].Cells[3].Value.ToString();

                        view = dgv_sinvoicename.Rows[i].Cells[5].Value.ToString();

                        if (dbname == "fcostcenter")
                        {
                            if ((costcenterbodychk == 0) || (costcenterbodychk == 1) || (costcenterbodychk == 2))
                            {
                                if ((view == "Normal") || (view == "Readonly") || (view == "Mandatory"))
                                {
                                    MessageBox.Show("Please change the view in " + dbname + " or change the view in costcenter view combobox", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    cmb_costcenter_view.Focus();

                                    return;
                                }

                            }

                        }

                        else if (dbname == "fwarehouse")
                        {
                            if ((warehousebodychk == 0) || (warehousebodychk == 1) || (warehousebodychk == 2))
                            {
                                if ((view == "Normal") || (view == "Readonly") || (view == "Mandatory"))
                                {
                                    MessageBox.Show("Please change the view in " + dbname + " or change the view in warehouse view combobox", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    cmb_warehouse_view.Focus();

                                    return;
                                }

                            }
                        }


                        else if (dbname == "fcreditacc")
                        {
                            if ((creditbodychk == 0) || (creditbodychk == 1))
                            {
                                if ((view == "Normal") || (view == "Readonly") || (view == "Mandatory"))
                                {
                                    MessageBox.Show("Please change the view in " + dbname + " or change the view in CreditAcc view combobox", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    cmb_credit_view.Focus();

                                    return;
                                }

                            }
                        }

                        else if (dbname == "fdebitacc")
                        {
                            if ((debitbodychk == 0) || (debitbodychk == 1))
                            {
                                if ((view == "Normal") || (view == "Readonly") || (view == "Mandatory"))
                                {
                                    MessageBox.Show("Please change the view in " + dbname + " or change the view in Debit view combobox", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    cmb_debit_view.Focus();

                                    return;
                                }

                            }
                        }

                    }


                    try
                    {
                        updatechk = isalinvts.UpdateDefaultandView(vtype, debitd, int.Parse(cmb_debit_view.SelectedIndex.ToString()), creditd, int.Parse(cmb_credit_view.SelectedIndex.ToString()), costcenterdef, int.Parse(cmb_costcenter_view.SelectedIndex.ToString()), warehousedef, int.Parse(cmb_warehouse_view.SelectedIndex.ToString()), paymenttermsdef, int.Parse(cmb_paymentterms_view.SelectedIndex.ToString()), currencydef, int.Parse(cmb_currency_view.SelectedIndex.ToString()), placeofsupply, int.Parse(cmb_placeofsupply_view.SelectedIndex.ToString()), shipto, int.Parse(cmb_shipto_view.SelectedIndex.ToString()), int.Parse(cmb_customerorderno_view.SelectedIndex.ToString()), int.Parse(cmb_orderdate_view.SelectedIndex.ToString()), updatestockdef, int.Parse(cmb_updatestock_view.SelectedIndex.ToString()), makereceiptdef, int.Parse(cmb_make_receipt.SelectedIndex.ToString()), int.Parse(cmb_invoicedate_view.SelectedIndex.ToString()), int.Parse(cmb_invoiceno_view.SelectedIndex.ToString()), updatefinance, roundoffauto, roundoffautoaccpost, txt_stockvalue.Text);
                    }
                    catch
                    {

                    }


                    try
                    {
                        updatechk = isalinvts.UpdateDefaultandViewproductitem(vtype, productname);
                    }
                    catch
                    {

                    }
                    


                    String update = "";
                    
                    
                    String count = (dgv_sinvoicename.Rows.Count - 1).ToString();
                    
                    bool updtflg = false;
                    try
                    {



                        for (int i = 0; i < dgv_sinvoicename.Rows.Count; i++)
                        {
                            update = update + "DBname" + (i + 1) + "=" + dgv_sinvoicename.Rows[i].Cells[3].Value.ToString() + ",";

                            String fieldname = "";
                            try
                            {
                                fieldname = dgv_sinvoicename.Rows[i].Cells[2].Value.ToString();
                            }
                            catch
                            {
                                fieldname = "";
                            }
                            String appost=@"'";
                            
                            fieldname = String.Concat(fieldname.Split(','));
                            fieldname = Regex.Replace(fieldname, @"'", "");
                            

                            update = update + "Fieldname" + (i + 1) + "=" + fieldname + ",";
                            
                            String pload = "";
                            try
                            {
                                pload = dgv_sinvoicename.Rows[i].Cells[4].Value.ToString();
                            }
                            catch
                            {
                                pload = "";
                            }

                            
                            pload = String.Concat(pload.Split(','));
                            pload = Regex.Replace(pload, @"'", "");
                            

                            update = update + "preload" + (i + 1) + "=" + pload + ",";
                            update = update + "view" + (i + 1) + "=" + dgv_sinvoicename.Rows[i].Cells[5].Value.ToString() + ",";

                            String  index = "";
                            try
                            {
                                index = dgv_sinvoicename.Rows[i].Cells[6].Value.ToString();
                            }
                            catch
                            {
                                index = "";
                            }
                            update = update + "index" + (i + 1) + "=" + index + ",";

                            String formula = "";
                            try
                            {
                                formula = dgv_sinvoicename.Rows[i].Cells[7].Value.ToString();
                            }
                            catch
                            {
                                formula = "";
                            }

                            
                            formula = String.Concat(formula.Split(','));
                            formula = Regex.Replace(formula, @"'", "");
                            

                            update = update + "formula" + (i + 1) + "=" + formula + ",";

                            update = update + "formulatype" + (i + 1) + "=" + dgv_sinvoicename.Rows[i].Cells[8].Value.ToString() + ",";

                            update = update + "addtonet" + (i + 1) + "=" + dgv_sinvoicename.Rows[i].Cells[9].Value.ToString() + ",";

                            String Roff = "";
                            try
                            {
                                Roff = dgv_sinvoicename.Rows[i].Cells[10].Value.ToString();
                            }
                            catch
                            {
                                Roff = "";
                            }

                            
                            Roff = String.Concat(Roff.Split(','));
                            Roff = Regex.Replace(Roff, @"'", "");
                            

                            update = update + "Roff" + (i + 1) + "=" + Roff + ",";


                            int postaccount = 0;
                            try
                            {
                                postaccount = Convert.ToInt32(dgv_sinvoicename.Rows[i].Cells[11].Value.ToString());
                            }
                            catch
                            {
                                postaccount = 0;
                            }

                            update = update + "postaccount" + (i + 1) + "=" + postaccount + ",";

                            update = update + "columnindex" + (i + 1) + "=" + dgv_sinvoicename.Rows[i].Cells["fcolumnindex"].Value.ToString() + ",";

                            String fieldtypes = "";
                            try
                            {
                                fieldtypes = dgv_sinvoicename.Rows[i].Cells[13].Value.ToString();
                            }
                            catch
                            {
                                fieldtypes = "";
                            }

                            update = update + "fieldtypes" + (i + 1) + "=" + fieldtypes + ",";

                            if (fieldtypes != "")
                            {
                                String dname = "";
                                dname = dgv_sinvoicename.Rows[i].Cells[3].Value.ToString();
                                String name = "";
                                name = fieldname;

                                bool chnflg = icomon.SetCustomTableDtype(dname, fieldtypes, extratable);

                                if (chnflg == false)
                                {
                                    MessageBox.Show("" + name + " column datatype cannot be changed", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                    return;

                                }
                            }

                            String width = "";

                            try
                            {
                                width = dgv_sinvoicename.Rows[i].Cells[14].Value.ToString();
                            }
                            catch
                            {
                                width = "1";
                            }

                            update = update + "width" + (i + 1) + "=" + width + ",";

                        }



                        updtflg = isalinvts.Updatedgv(update, count, vtype);
                    }
                    catch
                    {

                    }


                    
                   
                    
                    
                    String ftupdate = "";
                    bool footerupdtflg = false;
                   
                    int cnnt = 0;
                    try
                    {
                        for (int i = 0; i <=14; i++)
                        {
                            cnnt = cnnt + 1;

                            String ftfieldname = "";
                            try
                            {
                                ftfieldname = dgv_footer.Rows[i].Cells[1].Value.ToString();
                            }
                            catch
                            {
                                ftfieldname = "";
                            }

                            
                            ftfieldname = String.Concat(ftfieldname.Split(','));
                            ftfieldname = Regex.Replace(ftfieldname, @"'", "");
                            

                            ftupdate = ftupdate + "finput" + (i + 1) + "Text='" + ftfieldname + "',";
                            ftupdate = ftupdate + "finput" + (i + 1) + "dbname='" + dgv_footer.Rows[i].Cells[2].Value.ToString() + "',";

                            ftupdate = ftupdate + "finput" + (i + 1) + "dtype='" + dgv_footer.Rows[i].Cells[3].Value.ToString() + "',";
                            ftupdate = ftupdate + "finput" + (i + 1) + "View='" + dgv_footer.Rows[i].Cells[4].Value.ToString() + "',";

                            String ftaccountposting = "";
                            try
                            {
                                ftaccountposting = dgv_footer.Rows[i].Cells[5].Value.ToString();


                            }
                            catch
                            {
                                ftaccountposting = "0";
                            }

                            ftupdate = ftupdate + "faccountposting" + (i + 1) + "='" + ftaccountposting + "',";

                            String ftaddtonet = "";
                            try
                            {
                                ftaddtonet = dgv_footer.Rows[i].Cells[6].Value.ToString();
                            }
                            catch
                            {
                                ftaddtonet = "";
                            }

                            ftupdate = ftupdate + "faddtonet" + (i + 1) + "='" + ftaddtonet + "',";

                            String ftRoff = "";
                            try
                            {
                                ftRoff = dgv_footer.Rows[i].Cells[7].Value.ToString();
                            }
                            catch
                            {
                                ftRoff = "";
                            }

                            
                            ftRoff = String.Concat(ftRoff.Split(','));
                            ftRoff = Regex.Replace(ftRoff, @"'", "");
                            

                            ftupdate = ftupdate + "froff" + (i + 1) + "='" + ftRoff + "',";


                            String ftpreload = "";
                            try
                            {
                                ftpreload = dgv_footer.Rows[i].Cells[8].Value.ToString();
                            }
                            catch
                            {
                                ftpreload = "";
                            }

                            
                            ftpreload = String.Concat(ftpreload.Split(','));
                            ftpreload = Regex.Replace(ftpreload, @"'", "");
                            

                            ftupdate = ftupdate + "fpreload" + (i + 1) + "='" + ftpreload + "',";

                            String ftformula = "";
                            try
                            {
                                ftformula = dgv_footer.Rows[i].Cells[9].Value.ToString();
                            }
                            catch
                            {
                                ftformula = "";
                            }

                            
                            ftformula = String.Concat(ftformula.Split(','));
                            ftformula = Regex.Replace(ftformula, @"'", "");
                            

                            ftupdate = ftupdate + "fformula" + (i + 1) + "='" + ftformula + "',";

                            if (cnnt == 15)
                            {
                                ftupdate = ftupdate + "fformulatype" + (i + 1) + "='" + dgv_footer.Rows[i].Cells[10].Value.ToString() + "'";
                            }
                            else
                            {
                                ftupdate = ftupdate + "fformulatype" + (i + 1) + "='" + dgv_footer.Rows[i].Cells[10].Value.ToString() + "',";
                            }
                             
                        }

                        ftupdate = "Update " + transaction_footer + " set " + ftupdate + " where fvoucherindex=" + vtype + "";


                        footerupdtflg = icomon.UpdateSettings(ftupdate);
                    }
                    catch
                    {

                    }

                    
                    

                    if ((updatechk == true) && (updtflg == true) && (footerupdtflg==true))
                    {
                        MessageBox.Show("Updated", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        r_value = 1;

                        return;
                    }
                    else
                    {
                        MessageBox.Show("Update Failed", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        r_value = 0;

                        return;
                    }

                    

                    

                }

            }

            catch
            {

            }
            

        }

        private void dgv_sinvoicename_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgv_sinvoicename_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgv_sinvoicename_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            int index = 0;
            try
            {
                index = dgv_sinvoicename.CurrentRow.Index;
            }
            catch
            {

            }
            try
            {
                String value = dgv_sinvoicename.Rows[index].Cells["findex"].Value.ToString();
                icomon.FormatIntegerDgv("findex", value, dgv_sinvoicename, index);
            }
            catch
            {

            }
        }

        private void dgv_sinvoicename_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 7)
            {

                int index = dgv_sinvoicename.CurrentRow.Index;

                flagchk = 0;

                String chkminus = "";
                String formula = "";
                try
                {
                    formula = dgv_sinvoicename.Rows[index].Cells[7].Value.ToString();
                }
                catch
                {
                    formula = "";
                }

                String fieldname = "";
                try
                {
                    fieldname = dgv_sinvoicename.Rows[index].Cells[2].Value.ToString();
                }
                catch
                {
                    fieldname = "";
                }

                ClearCheckbox();

                LoadFormulaPanel(formula, fieldname, index, chkminus);

            }

            if (e.ColumnIndex == 13)
            {
                String voucherindex = cmb_vouchertype.SelectedValue.ToString();
                int ind = dgv_sinvoicename.CurrentRow.Index;

                String indval = (ind + 1).ToString();

                String val = dgv_sinvoicename.Rows[ind].Cells[13].Value.ToString();

                String fieldval = "";

                try
                {

                    fieldval = dgv_sinvoicename.Rows[ind].Cells[2].Value.ToString();

                }

                catch (Exception E)
                {
                    fieldval = "";
                }

                String table_name = "fl_customdgvcomboboxvoucher";

                if ((val == "Combobox") && (fieldval != ""))
                {

                    frm_custommastervoucher frm = new frm_custommastervoucher(indval, voucherindex, fieldval, table_name);

                    frm.ShowDialog();

                }

               
            }
        }

        private void btn_pnl_close_Click(object sender, EventArgs e)
        {
            

            String name ="";

            String plus = "";
            int index = int.Parse(lbl_index.Text.ToString());

            String minus = "";
            if (chk_minus.Checked == true)
            {
                minus = "-";
            }

            String gross = "";
            

                int count = 0;
                
                foreach (Control c in pnl_formula.Controls)
                {
                    plus = "+";
                    CheckBox cb = c as CheckBox;
                    if (cb != null && cb.Checked) 
                    {
                        
                        switch (cb.Name)
                        {

                            case "chk_discount":
                                String d1 = "fdisval";

                                if (count == 0)
                                {
                                    name = d1;
                                }
                                else
                                {
                                    name =name+ plus + d1;
                                }
                                count++;

                                break;
                            case "chk_disvalue":
                                String d2 = "fdisvalueval";

                                if (count == 0)
                                {
                                    name = d2;
                                }
                                else
                                {
                                    name =name+ plus + d2;
                                }
                                count++;

                                break;

                            case "chk_packingval":
                                String d3 = "fpackingval";

                                if (count == 0)
                                {
                                    name = d3;
                                }
                                else
                                {
                                    name =name+ plus + d3;
                                }
                                count++;

                                break;

                            case "chk_freightval":
                                String d4 = "ffrieightval";

                                if (count == 0)
                                {
                                    name = d4;
                                }
                                else
                                {
                                    name = name + plus + d4;
                                }
                                count++;

                                break;

                            case "chk_beftaxval0":
                                String d5 = "fbeforetaxval0";

                                if (count == 0)
                                {
                                    name = d5;
                                }
                                else
                                {
                                    name = name + plus + d5;
                                }
                                count++;

                                break;

                            case "chk_beftaxval1":
                                String d6 = "fbeforetaxval1";

                                if (count == 0)
                                {
                                    name = d6;
                                }
                                else
                                {
                                    name = name + plus + d6;
                                }
                                count++;

                                break;

                            case "chk_beftaxval2":
                                String d7 = "fbeforetaxval2";

                                if (count == 0)
                                {
                                    name = d7;
                                }
                                else
                                {
                                    name = name + plus + d7;
                                }
                                count++;

                                break;

                            case "chk_beftaxval3":
                                String d8 = "fbeforetaxval3";

                                if (count == 0)
                                {
                                    name = d8;
                                }
                                else
                                {
                                    name = name + plus + d8;
                                }
                                count++;

                                break;

                            case "chk_beftaxval4":
                                String d9 = "fbeforetaxval4";

                                if (count == 0)
                                {
                                    name = d9;
                                }
                                else
                                {
                                    name = name + plus + d9;
                                }
                                count++;

                                break;

                            case "chk_beftaxval5":
                                String d10 = "fbeforetaxval5";

                                if (count == 0)
                                {
                                    name = d10;
                                }
                                else
                                {
                                    name = name + plus + d10;
                                }
                                count++;

                                break;

                            case "chk_beftaxval6":
                                String d11 = "fbeforetaxval6";

                                if (count == 0)
                                {
                                    name = d11;
                                }
                                else
                                {
                                    name = name + plus + d11;
                                }
                                count++;

                                break;

                            case "chk_beftaxval7":
                                String d12 = "fbeforetaxval7";

                                if (count == 0)
                                {
                                    name = d12;
                                }
                                else
                                {
                                    name = name + plus + d12;
                                }
                                count++;

                                break;

                            case "chk_beftaxval8":
                                String d13 = "fbeforetaxval8";

                                if (count == 0)
                                {
                                    name = d13;
                                }
                                else
                                {
                                    name = name + plus + d13;
                                }
                                count++;

                                break;

                            case "chk_beftaxval9":
                                String d14 = "fbeforetaxval9";

                                if (count == 0)
                                {
                                    name = d14;
                                }
                                else
                                {
                                    name = name + plus + d14;
                                }
                                count++;

                                break;

                            case "chk_beftaxval10":
                                String d15 = "fbeforetaxval10";

                                if (count == 0)
                                {
                                    name = d15;
                                }
                                else
                                {
                                    name = name + plus + d15;
                                }
                                count++;

                                break;

                            case "chk_beftaxval11":
                                String d16 = "fbeforetaxval11";

                                if (count == 0)
                                {
                                    name = d16;
                                }
                                else
                                {
                                    name = name + plus + d16;
                                }
                                count++;

                                break;

                            case "chk_beftaxval12":
                                String d17 = "fbeforetaxval12";

                                if (count == 0)
                                {
                                    name = d17;
                                }
                                else
                                {
                                    name = name + plus + d17;
                                }
                                count++;

                                break;

                            case "chk_beftaxval13":
                                String d18 = "fbeforetaxval13";

                                if (count == 0)
                                {
                                    name = d18;
                                }
                                else
                                {
                                    name = name + plus + d18;
                                }
                                count++;

                                break;

                            case "chk_beftaxval14":
                                String d19 = "fbeforetaxval14";

                                if (count == 0)
                                {
                                    name = d19;
                                }
                                else
                                {
                                    name = name + plus + d19;
                                }
                                count++;

                                break;

                            case "chk_beftaxval15":
                                String d20 = "fbeforetaxval15";

                                if (count == 0)
                                {
                                    name = d20;
                                }
                                else
                                {
                                    name = name + plus + d20;
                                }
                                count++;

                                break;

                            case "chk_beftaxval16":
                                String d21 = "fbeforetaxval16";

                                if (count == 0)
                                {
                                    name = d21;
                                }
                                else
                                {
                                    name = name + plus + d21;
                                }
                                count++;

                                break;

                            case "chk_beftaxval17":
                                String d22 = "fbeforetaxval17";

                                if (count == 0)
                                {
                                    name = d22;
                                }
                                else
                                {
                                    name = name + plus + d22;
                                }
                                count++;

                                break;

                            case "chk_beftaxval18":
                                String d23 = "fbeforetaxval18";

                                if (count == 0)
                                {
                                    name = d23;
                                }
                                else
                                {
                                    name = name + plus + d23;
                                }
                                count++;

                                break;

                            case "chk_beftaxval19":
                                String d24 = "fbeforetaxval19";

                                if (count == 0)
                                {
                                    name = d24;
                                }
                                else
                                {
                                    name = name + plus + d24;
                                }
                                count++;

                                break;

                            case "chk_beftaxval20":
                                String d25 = "fbeforetaxval20";

                                if (count == 0)
                                {
                                    name = d25;
                                }
                                else
                                {
                                    name = name + plus + d25;
                                }
                                count++;

                                break;

                            case "chk_gross":
                                gross = "fgross";

                                if (count == 0)
                                {
                                    name = gross;
                                }
                                else
                                {
                                    name = name + plus + gross;
                                }
                                count++;

                                break;


                            case "chk_taxableval":
                                String d26 = "ftaxableval";

                                if (count == 0)
                                {
                                    name = d26;
                                }
                                else
                                {
                                    name = name + plus + d26;
                                }
                                count++;

                                break;


                            case "chk_cgst":
                                String d27 = "fcgstval";

                                if (count == 0)
                                {
                                    name = d27;
                                }
                                else
                                {
                                    name = name + plus + d27;
                                }
                                count++;

                                break;

                            case "chk_sgst":
                                String d28 = "fsgstval";

                                if (count == 0)
                                {
                                    name = d28;
                                }
                                else
                                {
                                    name = name + plus + d28;
                                }
                                count++;

                                break;

                            case "chk_igst":
                                String d29 = "figstval";

                                if (count == 0)
                                {
                                    name = d29;
                                }
                                else
                                {
                                    name = name + plus + d29;
                                }
                                count++;

                                break;

                            case "chk_taxval1":
                                String d30 = "ftaxval1";

                                if (count == 0)
                                {
                                    name = d30;
                                }
                                else
                                {
                                    name = name + plus + d30;
                                }
                                count++;

                                break;

                            case "chk_taxval2":
                                String d31 = "ftaxval2";

                                if (count == 0)
                                {
                                    name = d31;
                                }
                                else
                                {
                                    name = name + plus + d31;
                                }
                                count++;

                                break;

                            case "chk_taxval3":
                                String d32 = "ftaxval3";

                                if (count == 0)
                                {
                                    name = d32;
                                }
                                else
                                {
                                    name = name + plus + d32;
                                }
                                count++;

                                break;

                            case "chk_taxval4":
                                String d33 = "ftaxval4";

                                if (count == 0)
                                {
                                    name = d33;
                                }
                                else
                                {
                                    name = name + plus + d33;
                                }
                                count++;

                                break;

                            case "chk_taxval5":
                                String d34 = "ftaxval5";

                                if (count == 0)
                                {
                                    name = d34;
                                }
                                else
                                {
                                    name = name + plus + d34;
                                }
                                count++;

                                break;

                            case "chk_taxval6":
                                String d35 = "ftaxval6";

                                if (count == 0)
                                {
                                    name = d35;
                                }
                                else
                                {
                                    name = name + plus + d35;
                                }
                                count++;

                                break;

                            case "chk_taxval7":
                                String d36 = "ftaxval7";

                                if (count == 0)
                                {
                                    name = d36;
                                }
                                else
                                {
                                    name = name + plus + d36;
                                }
                                count++;

                                break;

                            case "chk_taxval8":
                                String d37 = "ftaxval8";

                                if (count == 0)
                                {
                                    name = d37;
                                }
                                else
                                {
                                    name = name + plus + d37;
                                }
                                count++;

                                break;

                            case "chk_taxval9":
                                String d38 = "ftaxval9";

                                if (count == 0)
                                {
                                    name = d38;
                                }
                                else
                                {
                                    name = name + plus + d38;
                                }
                                count++;

                                break;

                            case "chk_taxval10":
                                String d39 = "ftaxval10";

                                if (count == 0)
                                {
                                    name = d39;
                                }
                                else
                                {
                                    name = name + plus + d39;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval1":
                                String d40 = "faftertaxval1";

                                if (count == 0)
                                {
                                    name = d40;
                                }
                                else
                                {
                                    name = name + plus + d40;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval2":
                                String d41 = "faftertaxval2";

                                if (count == 0)
                                {
                                    name = d41;
                                }
                                else
                                {
                                    name = name + plus + d41;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval3":
                                String d42 = "faftertaxval3";

                                if (count == 0)
                                {
                                    name = d42;
                                }
                                else
                                {
                                    name = name + plus + d42;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval4":
                                String d43 = "faftertaxval4";

                                if (count == 0)
                                {
                                    name = d43;
                                }
                                else
                                {
                                    name = name + plus + d43;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval5":
                                String d44 = "faftertaxval5";

                                if (count == 0)
                                {
                                    name = d44;
                                }
                                else
                                {
                                    name = name + plus + d44;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval6":
                                String d45 = "faftertaxval6";

                                if (count == 0)
                                {
                                    name = d45;
                                }
                                else
                                {
                                    name = name + plus + d45;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval7":
                                String d46 = "faftertaxval7";

                                if (count == 0)
                                {
                                    name = d46;
                                }
                                else
                                {
                                    name = name + plus + d46;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval8":
                                String d47 = "faftertaxval8";

                                if (count == 0)
                                {
                                    name = d47;
                                }
                                else
                                {
                                    name = name + plus + d47;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval9":
                                String d48 = "faftertaxval9";

                                if (count == 0)
                                {
                                    name = d48;
                                }
                                else
                                {
                                    name = name + plus + d48;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval10":
                                String d49 = "faftertaxval10";

                                if (count == 0)
                                {
                                    name = d49;
                                }
                                else
                                {
                                    name = name + plus + d49;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval11":
                                String d50 = "faftertaxval11";

                                if (count == 0)
                                {
                                    name = d50;
                                }
                                else
                                {
                                    name = name + plus + d50;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval12":
                                String d51 = "faftertaxval12";

                                if (count == 0)
                                {
                                    name = d51;
                                }
                                else
                                {
                                    name = name + plus + d51;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval13":
                                String d52 = "faftertaxval13";

                                if (count == 0)
                                {
                                    name = d52;
                                }
                                else
                                {
                                    name = name + plus + d52;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval14":
                                String d53 = "faftertaxval14";

                                if (count == 0)
                                {
                                    name = d53;
                                }
                                else
                                {
                                    name = name + plus + d53;
                                }
                                count++;

                                break;

                            case "chk_aftertaxval15":
                                String d54 = "faftertaxval15";

                                if (count == 0)
                                {
                                    name = d54;
                                }
                                else
                                {
                                    name = name + plus + d54;
                                }
                                count++;

                                break;

                            case "chk_cess":
                                String d55 = "fcessval";

                                if (count == 0)
                                {
                                    name = d55;
                                }
                                else
                                {
                                    name = name + plus + d55;
                                }
                                count++;

                                break;

                               
                        }
                        
                        
                        

                    }
                    
                    
                }


                if (flagchk == 0)
                {
                    dgv_sinvoicename.Rows[index].Cells[7].Value = minus + name;
                }
                else if (flagchk == 1)
                {
                    dgv_footer.Rows[index].Cells[9].Value = minus + name;
                }
                else if (flagchk == 2)
                {
                    txt_stockvalue.Text = minus + name;
                    ClearCheckbox();
                }
               pnl_formula.Visible = false;
                   


              btn_update1.Enabled = true;

        }



        private void ClearCheckbox()
        {
            foreach (Control c in pnl_formula.Controls)
            {
                if (c is CheckBox)
                {
                    ((CheckBox)c).Checked = false;
                }
                    
            }

        }

        private void dgv_sinvoicename_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgv_footer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }


        private void LoadFormulaPanel(String formula,String fieldname,int index,String chkminus)
        {
           


            if (formula == "")
            {
                pnl_formula.Visible = true;


                chk_gross.Checked = true;

                lbl_index_name.Text = fieldname;

                lbl_index.Text = index.ToString();

            }
            else
            {
                try
                {



                    pnl_formula.Visible = true;

                    lbl_index_name.Text = fieldname;

                    lbl_index.Text = index.ToString();
                    try
                    {
                        chkminus = formula.Substring(0, 1);
                    }
                    catch
                    {

                    }
                    if (chkminus == "-")
                    {
                        

                        chk_minus.Checked = true;

                        try
                        {
                            formula = formula.Substring(1);
                        }
                        catch
                        {
                            formula = "";
                        }

                        if (formula == "")
                        {
                            return;
                        }
                    }

                    String gross = icomon.SettingValueForChkbox("fgross+", formula);

                    if (gross == "fgross")
                    {
                        chk_gross.Checked = true;
                    }

                    String disval = icomon.SettingValueForChkbox("fdisval+", formula);
                    if (disval == "fdisval")
                    {
                        chk_discount.Checked = true;
                    }

                    String disvalueval = icomon.SettingValueForChkbox("fdisvalueval+", formula);

                    if (disvalueval == "fdisvalueval")
                    {
                        chk_disvalue.Checked = true;
                    }

                    String packing = icomon.SettingValueForChkbox("fpackingval+", formula);
                    if (packing == "fpackingval")
                    {
                        chk_packingval.Checked = true;
                    }

                    String freight = icomon.SettingValueForChkbox("ffrieightval+", formula);
                    if (freight == "ffrieightval")
                    {
                        chk_freightval.Checked = true;
                    }



                    String beftax20 = icomon.SettingValueForChkbox("fbeforetaxval20+", formula);

                    if (beftax20 == "fbeforetaxval20")
                    {
                        chk_beftaxval20.Checked = true;
                    }


                    String beftax19 = icomon.SettingValueForChkbox("fbeforetaxval19+", formula);

                    if (beftax19 == "fbeforetaxval19")
                    {
                        chk_beftaxval19.Checked = true;
                    }

                    String beftax18 = icomon.SettingValueForChkbox("fbeforetaxval18+", formula);

                    if (beftax18 == "fbeforetaxval18")
                    {
                        chk_beftaxval18.Checked = true;
                    }

                    String beftax17 = icomon.SettingValueForChkbox("fbeforetaxval17+", formula);

                    if (beftax17 == "fbeforetaxval17")
                    {
                        chk_beftaxval17.Checked = true;
                    }

                    String beftax16 = icomon.SettingValueForChkbox("fbeforetaxval16+", formula);

                    if (beftax16 == "fbeforetaxval16")
                    {
                        chk_beftaxval16.Checked = true;
                    }

                    String beftax15 = icomon.SettingValueForChkbox("fbeforetaxval15+", formula);

                    if (beftax15 == "fbeforetaxval15")
                    {
                        chk_beftaxval15.Checked = true;
                    }

                    String beftax14 = icomon.SettingValueForChkbox("fbeforetaxval14+", formula);

                    if (beftax14 == "fbeforetaxval14")
                    {
                        chk_beftaxval14.Checked = true;
                    }

                    String beftax13 = icomon.SettingValueForChkbox("fbeforetaxval13+", formula);

                    if (beftax13 == "fbeforetaxval13")
                    {
                        chk_beftaxval13.Checked = true;
                    }

                    String beftax12 = icomon.SettingValueForChkbox("fbeforetaxval12+", formula);

                    if (beftax12 == "fbeforetaxval12")
                    {
                        chk_beftaxval12.Checked = true;
                    }

                    String beftax11 = icomon.SettingValueForChkbox("fbeforetaxval11+", formula);

                    if (beftax11 == "fbeforetaxval11")
                    {
                        chk_beftaxval11.Checked = true;
                    }

                    String beftax10 = icomon.SettingValueForChkbox("fbeforetaxval10+", formula);

                    if (beftax10 == "fbeforetaxval10")
                    {
                        chk_beftaxval10.Checked = true;
                    }

                    String beftax9 = icomon.SettingValueForChkbox("fbeforetaxval9+", formula);

                    if (beftax9 == "fbeforetaxval9")
                    {
                        chk_beftaxval9.Checked = true;
                    }

                    String beftax8 = icomon.SettingValueForChkbox("fbeforetaxval8+", formula);

                    if (beftax8 == "fbeforetaxval8")
                    {
                        chk_beftaxval8.Checked = true;
                    }

                    String beftax7 = icomon.SettingValueForChkbox("fbeforetaxval7+", formula);

                    if (beftax7 == "fbeforetaxval7")
                    {
                        chk_beftaxval7.Checked = true;
                    }

                    String beftax6 = icomon.SettingValueForChkbox("fbeforetaxval6+", formula);

                    if (beftax6 == "fbeforetaxval6")
                    {
                        chk_beftaxval6.Checked = true;
                    }

                    String beftax5 = icomon.SettingValueForChkbox("fbeforetaxval5+", formula);

                    if (beftax5 == "fbeforetaxval5")
                    {
                        chk_beftaxval5.Checked = true;
                    }

                    String beftax4 = icomon.SettingValueForChkbox("fbeforetaxval4+", formula);

                    if (beftax4 == "fbeforetaxval4")
                    {
                        chk_beftaxval4.Checked = true;
                    }

                    String beftax3 = icomon.SettingValueForChkbox("fbeforetaxval3+", formula);

                    if (beftax3 == "fbeforetaxval3")
                    {
                        chk_beftaxval3.Checked = true;
                    }

                    String beftax2 = icomon.SettingValueForChkbox("fbeforetaxval2+", formula);

                    if (beftax2 == "fbeforetaxval2")
                    {
                        chk_beftaxval2.Checked = true;
                    }

                    String beftax1 = icomon.SettingValueForChkbox("fbeforetaxval1+", formula);

                    if (beftax1 == "fbeforetaxval1")
                    {
                        chk_beftaxval1.Checked = true;
                    }

                    String beftax0 = icomon.SettingValueForChkbox("fbeforetaxval0+", formula);

                    if (beftax0 == "fbeforetaxval0")
                    {
                        chk_beftaxval0.Checked = true;
                    }


                    String taxable = icomon.SettingValueForChkbox("ftaxableval+", formula);
                    if (taxable == "ftaxableval")
                    {
                        chk_taxableval.Checked = true;
                    }

                    String cgst = icomon.SettingValueForChkbox("fcgstval+", formula);
                    if (cgst == "fcgstval")
                    {
                        chk_cgst.Checked = true;

                    }

                    String sgst = icomon.SettingValueForChkbox("fsgstval+", formula);
                    if (sgst == "fsgstval")
                    {
                        chk_sgst.Checked = true;

                    }

                    String igst = icomon.SettingValueForChkbox("figstval+", formula);
                    if (igst == "figstval")
                    {
                        chk_igst.Checked = true;
                    }

                    String taxval1 = icomon.SettingValueForChkbox("ftaxval1+", formula);
                    if (taxval1 == "ftaxval1")
                    {
                        chk_taxval1.Checked = true;
                    }

                    String taxval2 = icomon.SettingValueForChkbox("ftaxval2+", formula);
                    if (taxval2 == "ftaxval2")
                    {
                        chk_taxval2.Checked = true;
                    }

                    String taxval3 = icomon.SettingValueForChkbox("ftaxval3+", formula);
                    if (taxval3 == "ftaxval3")
                    {
                        chk_taxval3.Checked = true;
                    }

                    String taxval4 = icomon.SettingValueForChkbox("ftaxval4+", formula);
                    if (taxval4 == "ftaxval4")
                    {
                        chk_taxval4.Checked = true;
                    }

                    String taxval5 = icomon.SettingValueForChkbox("ftaxval5+", formula);
                    if (taxval5 == "ftaxval5")
                    {
                        chk_taxval5.Checked = true;
                    }

                    String taxval6 = icomon.SettingValueForChkbox("ftaxval6+", formula);
                    if (taxval6 == "ftaxval6")
                    {
                        chk_taxval6.Checked = true;
                    }

                    String taxval7 = icomon.SettingValueForChkbox("ftaxval7+", formula);
                    if (taxval7 == "ftaxval7")
                    {
                        chk_taxval7.Checked = true;
                    }

                    String taxval8 = icomon.SettingValueForChkbox("ftaxval8+", formula);
                    if (taxval8 == "ftaxval8")
                    {
                        chk_taxval8.Checked = true;
                    }

                    String taxval9 = icomon.SettingValueForChkbox("ftaxval9+", formula);
                    if (taxval9 == "ftaxval9")
                    {
                        chk_taxval9.Checked = true;
                    }

                    String taxval10 = icomon.SettingValueForChkbox("ftaxval10+", formula);
                    if (taxval10 == "ftaxval10")
                    {
                        chk_taxval10.Checked = true;
                    }

                    String afttaxval1 = icomon.SettingValueForChkbox("faftertaxval1+", formula);
                    if (afttaxval1 == "faftertaxval1")
                    {
                        chk_aftertaxval1.Checked = true;
                    }

                    String afttaxval2 = icomon.SettingValueForChkbox("faftertaxval2+", formula);
                    if (afttaxval2 == "faftertaxval2")
                    {
                        chk_aftertaxval2.Checked = true;
                    }

                    String afttaxval3 = icomon.SettingValueForChkbox("faftertaxval3+", formula);
                    if (afttaxval3 == "faftertaxval3")
                    {
                        chk_aftertaxval3.Checked = true;
                    }

                    String afttaxval4 = icomon.SettingValueForChkbox("faftertaxval4+", formula);
                    if (afttaxval4 == "faftertaxval4")
                    {
                        chk_aftertaxval4.Checked = true;
                    }

                    String afttaxval5 = icomon.SettingValueForChkbox("faftertaxval5+", formula);
                    if (afttaxval5 == "faftertaxval5")
                    {
                        chk_aftertaxval5.Checked = true;
                    }

                    String afttaxval6 = icomon.SettingValueForChkbox("faftertaxval6+", formula);
                    if (afttaxval6 == "faftertaxval6")
                    {
                        chk_aftertaxval6.Checked = true;
                    }

                    String afttaxval7 = icomon.SettingValueForChkbox("faftertaxval7+", formula);
                    if (afttaxval7 == "faftertaxval7")
                    {
                        chk_aftertaxval7.Checked = true;
                    }

                    String afttaxval8 = icomon.SettingValueForChkbox("faftertaxval8+", formula);
                    if (afttaxval8 == "faftertaxval8")
                    {
                        chk_aftertaxval8.Checked = true;
                    }

                    String afttaxval9 = icomon.SettingValueForChkbox("faftertaxval9+", formula);
                    if (afttaxval9 == "faftertaxval9")
                    {
                        chk_aftertaxval9.Checked = true;
                    }

                    String afttaxval10 = icomon.SettingValueForChkbox("faftertaxval10+", formula);
                    if (afttaxval10 == "faftertaxval10")
                    {
                        chk_aftertaxval10.Checked = true;
                    }

                    String afttaxval11 = icomon.SettingValueForChkbox("faftertaxval11+", formula);
                    if (afttaxval11 == "faftertaxval11")
                    {
                        chk_aftertaxval11.Checked = true;
                    }

                    String afttaxval12 = icomon.SettingValueForChkbox("faftertaxval12+", formula);
                    if (afttaxval12 == "faftertaxval12")
                    {
                        chk_aftertaxval12.Checked = true;
                    }

                    String afttaxval13 = icomon.SettingValueForChkbox("faftertaxval13+", formula);
                    if (afttaxval13 == "faftertaxval13")
                    {
                        chk_aftertaxval13.Checked = true;
                    }

                    String afttaxval14 = icomon.SettingValueForChkbox("faftertaxval14+", formula);
                    if (afttaxval14 == "faftertaxval14")
                    {
                        chk_aftertaxval14.Checked = true;
                    }

                    String afttaxval15 = icomon.SettingValueForChkbox("faftertaxval15+", formula);
                    if (afttaxval15 == "faftertaxval15")
                    {
                        chk_aftertaxval15.Checked = true;
                    }

                    String cess = icomon.SettingValueForChkbox("fcessval+", formula);
                    if (cess == "fcessval")
                    {
                        chk_cess.Checked = true;
                    }


                }
                catch
                {

                }
            }
        }

        private void dgv_footer_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgv_footer_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 9)
            {

                int index = dgv_footer.CurrentRow.Index;

                flagchk = 1;

                String chkminus = "";
                String formula = "";
                try
                {
                    formula = dgv_footer.Rows[index].Cells[9].Value.ToString();
                }
                catch
                {
                    formula = "";
                }

                String fieldname = "";
                try
                {
                    fieldname = dgv_footer.Rows[index].Cells[1].Value.ToString();
                }
                catch
                {
                    fieldname = "";
                }
                ClearCheckbox();

                LoadFormulaPanel(formula, fieldname, index, chkminus);
            }
        }

        private void dgv_sinvoicename_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void txt_stockvalue_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txt_stockvalue_Click(object sender, EventArgs e)
        {

            String formula = "";
            try
            {
                formula = txt_stockvalue.Text;
            }
            catch
            {
                formula = "";
            }
            String fieldname = "";
            try
            {
                fieldname = lbl_stockvalue.Text;
            }
            catch
            {
                fieldname = "";
            }

            
            flagchk = 2;
            
            String chkminus = "";
            ClearCheckbox();
            LoadFormulaPanel(formula, fieldname, -1, chkminus);
            

            
        }

        private void btn_up_Click(object sender, EventArgs e)
        {
            
            if (pnl_formula.Visible == true)
            {
                
                return;
            }
            

            try
            {
                try
                {
                    if (dgv_sinvoicename.CurrentCell.ColumnIndex == 7)
                    {
                        MessageBox.Show("Formula Column Not Allowed To Move Up And Down Rows.", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                catch
                {

                }

                if (dgv_sinvoicename.SelectedRows.Count > 0)
                {
                    int index = dgv_sinvoicename.SelectedRows[0].Index;

                    if (index > 0 && index < dgv_sinvoicename.Rows.Count)
                    {
                        

                        DataGridViewRow rowToMove = dgv_sinvoicename.Rows[index];
                        DataGridViewRow rowAbove = dgv_sinvoicename.Rows[index - 1];

                        
                        for (int i = 0; i < rowToMove.Cells.Count; i++)
                        {
                            if (i != 0)
                            {
                                object tempValue = rowToMove.Cells[i].Value;
                                rowToMove.Cells[i].Value = rowAbove.Cells[i].Value;
                                rowAbove.Cells[i].Value = tempValue;
                            }
                        }

                        
                        int ints = index - 1;
                        String rowMovename = dgv_sinvoicename.Rows[ints].Cells[3].Value.ToString();
                        Readonlydgvcolumn(rowMovename, ints);
                        String rowAbovename = dgv_sinvoicename.Rows[index].Cells[3].Value.ToString();
                        Readonlydgvcolumn(rowAbovename, index);

                        
                        dgv_sinvoicename.ClearSelection();
                        dgv_sinvoicename.Rows[index - 1].Selected = true;
                        dgv_sinvoicename.FirstDisplayedScrollingRowIndex = index - 1;
                    }
                    else
                    {
                        
                        return;
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_down_Click(object sender, EventArgs e)
        {

            
            if (pnl_formula.Visible == true)
            {

                return;
            }
            

            try
            {
                try
                {
                    if (dgv_sinvoicename.CurrentCell.ColumnIndex == 7)
                    {
                        MessageBox.Show("Formula Column Not Allowed To Move Up And Down Rows.", "Manishee - Transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                catch
                {

                }
                
                if (dgv_sinvoicename.SelectedRows.Count > 0)
                {
                    int index = dgv_sinvoicename.SelectedRows[0].Index;

                    if (index < dgv_sinvoicename.Rows.Count - 1) 
                    {
                        DataGridViewRow rowToMove = dgv_sinvoicename.Rows[index];
                        DataGridViewRow rowBelow = dgv_sinvoicename.Rows[index + 1];

                       
                        for (int i = 0; i < rowToMove.Cells.Count; i++)
                        {
                            if (i != 0)
                            {
                                object tempValue = rowToMove.Cells[i].Value;
                                rowToMove.Cells[i].Value = rowBelow.Cells[i].Value;
                                rowBelow.Cells[i].Value = tempValue;
                            }
                        }

                        
                        int ints = index + 1;
                        String rowMovename = dgv_sinvoicename.Rows[ints].Cells[3].Value.ToString();
                        Readonlydgvcolumn(rowMovename, ints);
                        String rowBelowname = dgv_sinvoicename.Rows[index].Cells[3].Value.ToString();
                        Readonlydgvcolumn(rowBelowname, index);

                       

                        dgv_sinvoicename.ClearSelection();
                        dgv_sinvoicename.Rows[index + 1].Selected = true;
                        dgv_sinvoicename.FirstDisplayedScrollingRowIndex = index + 1;


                    }
                    else
                    {
                        
                        return;

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }




    }
}
