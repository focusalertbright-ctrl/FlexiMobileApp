using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

using System.IO;

namespace Manishee
{
    public partial class frm_reportsettings : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();

        IPrintSettings ipsett = new PrintsettingsClass();

        

        GetRegistryValues getreg = new GetRegistryValues();

        String transaction_salesinvoicesettings = "fl_salesinvoicetransactionsettings";

        String transaction_footersettings = "fl_salesinvoicefootersettings";

        String vtypetable = "fl_vouchertypes";

        List<DGVPrintsettings> printsett = new List<DGVPrintsettings>();

        List<Withoutdecimal> withoutdecimal = new List<Withoutdecimal>();

        List<Withdecimal> withdecimal = new List<Withdecimal>();

        List<withextra> withextra = new List<withextra>();

        List<WithScreenFoot> withscreenfoot = new List<WithScreenFoot>();

        List<DGVReportSettings> Reportset = new List<DGVReportSettings>();

        List<DGVPrintRowSettings> prowsett = new List<DGVPrintRowSettings>();

        List<DGVPrintCustom> printcust = new List<DGVPrintCustom>();

        List<DGVPrintCustom1> Printcustom = new List<DGVPrintCustom1>();


        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");

        Imprintsetting pntsetting = new fl_mprintsetting();


        int dgvclickflg = 1;

        public frm_reportsettings()
        {
            InitializeComponent();
        }

        private void frm_reportsettings_Load(object sender, EventArgs e)
        {
            try
            {

                
                String servertype = getreg.GetRegistryName("ServerType");

                if (servertype != "Server")
                {
                    MessageBox.Show("Contacts server", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();

                    return;
                }
                

                rbtn_header.Checked = true;
                rbtn_yes.Checked = true;
                rbtn_imgyes.Checked = true;
                rbtn_phdno.Checked = true;
                rbtn_hsnyes.Checked = true;

                dgv_rbody.Columns[13].DisplayIndex = 3;

                dgv_rbody.Columns[2].Frozen = true;

                dgv_pntfooter.Columns[10].DisplayIndex = 3;

                dgv_pntfooter.Columns[2].Frozen = true;


                icomon.LoadVoucherType(cmb_vouchertype);

                

                

                try
                {
                   
                    if (btn_newold.Value == true)
                    {
                        dgv_rbody.Enabled = true;
                        dgv_pntfooter.Enabled = true;
                    }
                    else if (btn_newold.Value == false)
                    {
                        dgv_rbody.Enabled = false;
                        dgv_pntfooter.Enabled = false;
                    }
                    
                }
                catch
                {

                }

                

                
                funcControl(pnl_body);

                dgv_rbody.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                dgv_rbody.MultiSelect = true;


                dgv_pntfooter.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                dgv_pntfooter.MultiSelect = true;


                dgv_custom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                dgv_custom.MultiSelect = true;

                
                



            }
            catch
            {

            }
        }

        public void loadfilenamecmb(int voucherindex)
        {
            ipsett.LoadFileName(cmb_filename, voucherindex);
        }


        public String ValidateFormula(int flg, String eformula, String formula)
        {
            eformula = "";
            try
            {
                

                int r = 0;
                int m = 0;
                int q = 0;

                String qu = @"""";

                formula = (formula + "+").Trim();
                while (r == m)
                {
                    int vl = formula.IndexOf("+");
                    int pos = formula.IndexOf("+") + "+".Length;
                    String text = formula.Substring(q, vl);

                    if (text == "")
                    {
                       
                        MessageBox.Show("please enter valid formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        eformula = "-value";



                    }
                    else
                    {
                        
                        if (flg == 1)
                        {
                            
                            Withdecimal element = withdecimal.FirstOrDefault(s => s.name == text);


                            if (element == null)
                            {


                                WithScreenFoot scn = withscreenfoot.FirstOrDefault(s => s.name == text);
                                if (scn == null)
                                {
                                    MessageBox.Show("please enter valid formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    eformula = "-value";

                                    break;

                                    
                                   
                                }
                                else
                                {
                                    if (eformula == "")
                                    {
                                        eformula = eformula + "First(Fields!" + text + ".Value," + qu + "Dt_Invoice" + qu + ")";
                                    }
                                    else
                                    {
                                        eformula = eformula + "+" + "First(Fields!" + text + ".Value," + qu + "Dt_Invoice" + qu + ")";
                                    }

                                   

                                }

                               

                            }
                            else
                            {
                                if (eformula == "")
                                {
                                    eformula = eformula + "Fields!" + text + ".Value";
                                }
                                else
                                {
                                    eformula = eformula + "+" + "Fields!" + text + ".Value";
                                }

                            }
                        }
                        else if (flg == 0)
                        {
                            Withoutdecimal element = withoutdecimal.FirstOrDefault(s => s.name == text);
                            if (element == null)
                            {
                                MessageBox.Show("please enter valid formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                eformula = "-value";

                                break;
                            }
                            else
                            {
                                if (eformula == "")
                                {
                                    eformula = eformula + "Fields!" + text + ".Value";
                                }
                                else
                                {
                                    

                                    MessageBox.Show("please enter valid formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    eformula = "-value";

                                    break;
                                }

                            }
                        }

                        else if (flg == 2)
                        {
                            

                            withextra element = withextra.FirstOrDefault(s => s.name == text);
                            if (element == null)
                            {

                                MessageBox.Show("please enter valid formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                eformula = "-value";

                                break;
                                
                                

                                

                            }
                            else
                            {
                                if (eformula == "")
                                {
                                    eformula = eformula + "Fields!" + text + ".Value";
                                }
                                else
                                {
                                    

                                    MessageBox.Show("please enter valid formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    eformula = "-value";

                                    break;
                                }

                               


                            }
                        }

                        else if (flg == 3)
                        {
                            WithScreenFoot scn = withscreenfoot.FirstOrDefault(s => s.name == text);
                            if (scn == null)
                            {
                                MessageBox.Show("please enter valid formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                eformula = "-value";

                                break;
                            }
                            else
                            {
                                if (eformula == "")
                                {
                                    eformula = eformula + "First(Fields!" + text + ".Value," + qu + "Dt_Invoice" + qu + ")";
                                }
                                else
                                {
                                    eformula = eformula + "+" + "First(Fields!" + text + ".Value," + qu + "Dt_Invoice" + qu + ")";
                                }

                            }
                        }

                        else if (flg == 4)
                        {
                            

                            Withdecimal element = withdecimal.FirstOrDefault(s => s.name == text);


                            if (element == null)
                            {


                                WithScreenFoot scn = withscreenfoot.FirstOrDefault(s => s.name == text);
                                if (scn == null)
                                {
                                    MessageBox.Show("please enter valid formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    eformula = "-value";

                                    break;

                                    

                                }
                                else
                                {
                                    if (eformula == "")
                                    {
                                        eformula = eformula + "First(Fields!" + text + ".Value," + qu + "Dt_Invoice" + qu + ")";
                                    }
                                    else
                                    {
                                        eformula = eformula + "+" + "First(Fields!" + text + ".Value," + qu + "Dt_Invoice" + qu + ")";
                                    }

                                }

                            }
                            else
                            {
                                if (eformula == "")
                                {
                                    eformula = eformula + "Sum(Fields!" + text + ".Value," + qu + "Dt_Invoice" + qu + ")";
                                }
                                else
                                {
                                    eformula = eformula + "+" + "Sum(Fields!" + text + ".Value," + qu + "Dt_Invoice" + qu + ")";
                                }

                            }
                        }
                    }

                    formula = formula.Remove(q, pos);

                    if (formula == "")
                    {
                        break;
                    }
                    else
                    {
                        r++;
                        m++;
                    }
                }

                return eformula;
            }
            catch
            {
                eformula = "-value";

                return eformula;
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            int flg = 0;

            Reportset.Clear();

            prowsett.Clear();

            withoutdecimal.Clear();
            withdecimal.Clear();
            withextra.Clear();
            withscreenfoot.Clear();

            
            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {
                MessageBox.Show("Contacts server", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            

            int fheaderv = 0;
            int fshiptov = 0;
            int fcomplogov = 0;
            int fnamev = 0;
            String fhnamev = "";
            int fhsnv = 0;
            String fbodyv = "";
            String fpagev = "";
            String foverallv = "";
            int foovnodate = 0;
            int setdef = 0;

            
            string fileselectedname = "";

            int masid = 0;
            try
            {
                masid = int.Parse(txt_mid.Text);
            }
            catch
            {
                masid = 0;
            }

            int active = 0;
            if (chk_active.Checked == true)
            {
                active = 1;
            }
            else
            {
                active = 0;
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

            if (vtype <= 0)
            {
               
                MessageBox.Show("Please select vouchertype", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cmb_vouchertype.Focus();

                return;
            }


            String filename = "";

            filename = cmb_filename.Text.Trim();

            filename = String.Concat(filename.Split('.'));

            if (filename.Trim() == "")
            {
                
                MessageBox.Show("Please enter filename", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cmb_filename.Focus();

                return;
            }
           

            if ("DEFAULT" == filename.ToUpper().Trim())
            {

                MessageBox.Show("Please change the name", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cmb_filename.Focus();

                return;
            }

            String chkdefault = icomon.CheckDuplicateDefaultFile("Default", vtype, "PrintSettingsDefaultExists");


            String chkdup = pntsetting.CheckDuplicate(filename.Trim(), vtype, masid, "PrintSettingsExists");

            if (chkdup == "Y")
            {
                MessageBox.Show("Duplicate Name Found !!!!!", "Manishee");

                return;
            }

            int btnnoflg = 0;
            if (btn_newold.Value == true)
            {
                btnnoflg = 1;
            }
            else
            {
                btnnoflg = 0;
            }

            if (chk_defaultset.Checked == true)
            {
                setdef = 1;
            }
            else
            {
                setdef = 0;
            }


            DataTable dts=icomon.GetPrintDetails();

            int cofcolumn = -1;
            try
            {
                cofcolumn = dts.Columns.Count - 1;
            }
            catch
            {
                cofcolumn = -1;
            }

            if (cofcolumn >= 0)
            {
                for (int i = 0; i <= 14; i++)
                {
                    String extra = "";

                    extra = "fextra" + (i + 1);

                    dts.Columns.Add(extra);
                }
            }

            foreach (DataColumn coln in dts.Columns)
            {
                int fooflag = 0;
                String colns = "";
                try
                {
                    colns = coln.ColumnName;
                }
                catch
                {
                    colns = "";
                }

                fooflag = LoadedFormula(colns);

                if (fooflag == 1)
                {
                    withdecimal.Add(new Withdecimal { name = colns });
                }

                else if (fooflag == 2)
                {
                    withextra.Add(new withextra { name = colns });
                }

                else if (fooflag == 3)
                {
                    withscreenfoot.Add(new WithScreenFoot { name = colns });
                }

                else
                {
                    if ((colns != "fbid") && (colns != "ffinid") && (colns != "fvchindex"))
                    {
                        withoutdecimal.Add(new Withoutdecimal { name = colns });
                    }
                    
                }
            }

            
            String cntdgv = icomon.GetString(transaction_salesinvoicesettings, vtype, "fdgvcount");
            String accstr = icomon.GetString(transaction_salesinvoicesettings, vtype, "fdgvsettings");

            int cnt = 0;
            try
            {
                cnt = int.Parse(cntdgv);

            }
            catch
            {
                cnt = -1;
            }

            

            printcust.Clear();

            Printcustom.Clear();
           
            String dbs = "";

            dbs = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;

            dbs = icomon.SettingValueforsemi(dbs, "Initial Catalog=");

                if (chkdefault != "Y")
                {
                    

                    MessageBox.Show("Default file not found", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                else
                {

                    int id = ipsett.GetmasteridPS("Default", vtype);

                    if (id > 0)
                    {
                        foverallv = ipsett.GetOverallPS(id);

                        if (foverallv == "")
                        {
                            MessageBox.Show("save filed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("save filed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }

                

                    String s1 = foverallv;

                    String header = icomon.PrintRemoveTextboxSettings(s1, "<PageHeader>", "</PageHeader>");

                    String bodyvalue = icomon.PrintRemoveTextboxSettings(s1, "<Body>", "</Body>");

                    //header

                    int rectv1 = 0;
                    int rectv2 = 0;
                    String value = "";
                    String qu = @"""";

                    

                    String headerheading = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "heading" + qu + ">", "</Textbox>");

                    if (rbtn_phdyes.Checked==true)
                    {
                        String headingval = txt_heading.Text.Trim();

                        
                        fnamev = 1;

                        if (headingval == "")
                        {
                            MessageBox.Show("Please Enter Heading", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                        else
                        {
                            

                            headingval = String.Concat(headingval.Split('='));

                            headingval = String.Concat(headingval.Split(','));

                            fhnamev = headingval;

                            headingval = icomon.SettingsForLessGreater(headingval, "<", "&lt;");

                            headingval = icomon.SettingsForLessGreater(headingval, ">", "&gt;");

                            

                            headingval = @"<Value EvaluationMode=" + qu + "Constant" + qu + ">" + headingval + "</Value>";

                            headerheading = icomon.printsettings(headerheading, headingval, "</Value>", "</Value>", "<Value");//<Value EvaluationMode=" + qu + "Constant" + qu + ">
                        }


                        

                        headerheading = icomon.PrintSettVisibility(headerheading, 1, "</Textbox>");
                    }
                    else
                    {
                        fnamev = 0;

                        fhnamev = "";

                       

                        headerheading = icomon.PrintSettVisibility(headerheading, 0, "</Textbox>");
                    }

            

                    String companyname = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "txt_companyname" + qu + ">", "</Textbox>");


                    String companyAddress = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "txt_companyaddress" + qu + ">", "</Textbox>");


                    String companycity = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "txt_companycity" + qu + ">", "</Textbox>");


                    String lblcompanygstin = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "lbl_companygstin" + qu + ">", "</Textbox>");



                    String lblcompanystatename = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "lbl_companystate" + qu + ">", "</Textbox>");



                    String lblcompanystatecode = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "lbl_companystatecode" + qu + ">", "</Textbox>");



                    String companyline = icomon.PrintRemoveTextboxSettings(header, "<Line Name=" + qu + "l_company" + qu + ">", "</Line>");


                    



                    String drcr = icomon.GetPrintSettingsDRCR(vtypetable, vtype);
                    String buyervalues = "";

                    String drcrName = "";

                    String drcrAddress = "";

                    String drcrcity = "";

                    String drcrpincode = "";

                    String drcrmobilenumber = "";

                    String drcrgstin = "";

                    String drcrstatename = "";

                    
                        drcrName = @"<Value>=First(Fields!fdebitacc.Value, " + qu + "Dt_Invoice" + qu + ")</Value>";

                        drcrAddress = @"<Value>=First(Fields!fdebitaccaddress.Value, " + qu + "Dt_Invoice" + qu + ")</Value>";

                        drcrcity = @"<Value>=First(Fields!fdebitacccity.Value, " + qu + "Dt_Invoice" + qu + ") &amp;" + qu + " " + qu + " &amp; First(Fields!fdebitaccpincode.Value, " + qu + "Dt_Invoice" + qu + ")</Value>";


                        drcrmobilenumber = @"<Value>=" + qu + "Mobile No:" + qu + " &amp; First(Fields!fdebitaccmobile.Value, " + qu + "Dt_Invoice" + qu + ")</Value>";

                        drcrgstin = @"<Value>=" + qu + "GSTIN:" + qu + " &amp; First(Fields!fdebitaccgstin.Value, " + qu + "Dt_Invoice" + qu + ")</Value>";

                        drcrstatename = @"<Value>=" + qu + "State Name:" + qu + " &amp; First(Fields!fdebitaccstate.Value, " + qu + "Dt_Invoice" + qu + ")</Value>";

                        
                    

                    String lblBuyer = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "txt_buyerinfo" + qu + ">", "</Textbox>");


                    String BuyerName = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "txt_buyername" + qu + ">", "</Textbox>");


                    //BuyerName = icomon.printsettings(BuyerName, drcrName, "</Value>", "</Value>", "<Value>");


                    String BuyerAddress = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "txt_buyeraddress" + qu + ">", "</Textbox>");


                    //BuyerAddress = icomon.printsettings(BuyerAddress, drcrAddress, "</Value>", "</Value>", "<Value>");


                    String Buyercity = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "txt_buyercity" + qu + ">", "</Textbox>");


                    //Buyercity = icomon.printsettings(Buyercity, drcrcity, "</Value>", "</Value>", "<Value>");



                    //String lblBuyerMobileNo = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "lbl_buyermobileno" + qu + ">", "</Textbox>");



                    //lblBuyerMobileNo = icomon.printsettings(lblBuyerMobileNo, drcrmobilenumber, "</Value>", "</Value>", "<Value>");


                    String lblBuyerGSTIN = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "lbl_buyergstin" + qu + ">", "</Textbox>");



                    //lblBuyerGSTIN = icomon.printsettings(lblBuyerGSTIN, drcrgstin, "</Value>", "</Value>", "<Value>");


                    String BuyerStateName = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "lbl_buyerstatename" + qu + ">", "</Textbox>");



                    //BuyerStateName = icomon.printsettings(BuyerStateName, drcrstatename, "</Value>", "</Value>", "<Value>");



                    String Buyerline = icomon.PrintRemoveTextboxSettings(header, "<Line Name=" + qu + "l_buyerline" + qu + ">", "</Line>");


                    String companyimage = icomon.PrintRemoveTextboxSettings(header, "<Image Name=" + qu + "img_companylogo" + qu + ">", "</Image>");

                    if (rbtn_imgyes.Checked==true)
                    {
                        

                        companyimage = icomon.PrintSettVisibility(companyimage, 1, "</Image>");


                        fcomplogov = 1;
                    }
                    else
                    {
                        

                        companyimage = icomon.PrintSettVisibility(companyimage, 0, "</Image>");


                        fcomplogov = 0;
                    }

                    String companyhline = icomon.PrintRemoveTextboxSettings(header, "<Line Name=" + qu + "hhline1" + qu + ">", "</Line>");



                    String shiptorect = icomon.PrintRemoveTextboxSettings(header, "<Rectangle Name=" + qu + "fshiptorect" + qu + ">", "</Rectangle>");


                    header = icomon.PrintRemoveSettings(header, "<Rectangle Name=" + qu + "fshiptorect" + qu + ">", "</Rectangle>");


                    String txt_shipto = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "txt_shipto" + qu + ">", "</Textbox>");

                    String txt_fshiptoname = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "txt_fshiptoname" + qu + ">", "</Textbox>");

                    String txt_fshiptoaddress = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "txt_fshiptoaddress" + qu + ">", "</Textbox>");

                    String Textbox51 = icomon.PrintRemoveTextboxSettings(header, "<Textbox Name=" + qu + "Textbox51" + qu + ">", "</Textbox>");
                    

                    String shipto = icomon.PrintRemoveTextboxSettings(shiptorect, "<Rectangle Name=" + qu + "fshiptorect" + qu + ">", "</ReportItems>");

                    String shipto1 = icomon.PrintSettingsLastValuesGet(shiptorect, "</ReportItems>");

                    if (rbtn_yes.Checked == true)
                    {
                        
                        fshiptov = 1;

                        

                        shipto1 = icomon.PrintSettVisibility(shipto1, 1, "</Rectangle>");
                    }
                    else
                    {
                        

                        shipto1 = icomon.PrintSettVisibility(shipto1, 0, "</Rectangle>");

                        txt_shipto = icomon.PrintSettVisibility(txt_shipto, 0, "</Textbox>");

                        txt_fshiptoname = icomon.PrintSettVisibility(txt_fshiptoname, 0, "</Textbox>");

                        txt_fshiptoaddress = icomon.PrintSettVisibility(txt_fshiptoaddress, 0, "</Textbox>");


                        fshiptov = 0;
                    }

                    shiptorect = shipto + shipto1;



                    //customrect

                    String customrectangle = icomon.PrintRemoveTextboxSettings(header, "<Rectangle Name=" + qu + "fcustomrect" + qu + ">", "</Rectangle>");


                    header = icomon.PrintRemoveSettings(header, "<Rectangle Name=" + qu + "fcustomrect" + qu + ">", "</Rectangle>");


                    header = icomon.PrintHSettings(header, "<ReportItems>", "</ReportItems>");

                    


                    String hcustomline1 = icomon.PrintRemoveTextboxSettings(customrectangle, "<Line Name=" + qu + "hcustomline1" + qu + ">", "</Line>");


                    String lbldocno = "";

                    lbldocno = txt_docno.Text;

                    String lbldocname = "";

                    if (lbldocno != "")
                    {
                        lbldocno = String.Concat(lbldocno.Split('='));

                        lbldocno = String.Concat(lbldocno.Split(','));

                        lbldocname = lbldocno;

                        lbldocno = icomon.SettingsForLessGreater(lbldocno, "<", "&lt;");

                        lbldocno = icomon.SettingsForLessGreater(lbldocno, ">", "&gt;");

                        lbldocno = "<Value>" + lbldocno + "</Value>";
                    }
                    else
                    {
                        lbldocno = "<Value></Value>";
                    }

                    

                    String cusqry = "";
                    for (int i = 0; i <= 29; i++)
                    {
                        String comma = ",";
                        if (i == 29)
                        {
                            comma = "";
                        }
                        cusqry = cusqry + "fcustom" + (i + 1) + "dtype" + comma + "";
                    }

                    DataTable dtcustom = new DataTable();

                    dtcustom = icomon.GetPrintSettingCustom(cusqry, vtype, transaction_salesinvoicesettings);

                    String dgvcustom = "";

                    for (int i = 0; i <= 29; i++)
                    {

                        String fcusfield = "";
                        try
                        {
                            fcusfield = dgv_custom.Rows[i].Cells[1].Value.ToString();
                        }
                        catch
                        {
                            fcusfield = "";
                        }

                        dgvcustom = dgvcustom + "field" + (i + 1) + "=" + fcusfield + ",";

                        String fcuschkdecimal = "";
                        try
                        {
                            fcuschkdecimal = dtcustom.Rows[0]["fcustom" + (i + 1) + "dtype"].ToString();
                        }
                        catch
                        {
                            fcuschkdecimal = "";
                        }

                        String fcusfieldname = "";
                        try
                        {
                            fcusfieldname = dgv_custom.Rows[i].Cells[2].Value.ToString();
                        }
                        catch
                        {
                            fcusfieldname = "";
                        }

                        dgvcustom = dgvcustom + "fieldname" + (i + 1) + "=" + fcusfieldname + ",";

                        String fcuscapcha = "";
                        try
                        {
                            fcuscapcha = dgv_custom.Rows[i].Cells[3].Value.ToString();
                        }
                        catch
                        {
                            fcuscapcha = "";
                        }

                        

                        if (fcuscapcha != "")
                        {
                            
                            fcuscapcha = String.Concat(fcuscapcha.Split('='));

                            fcuscapcha = String.Concat(fcuscapcha.Split(','));

                            fcuscapcha = icomon.SettingsForLessGreater(fcuscapcha, "<", "&lt;");

                            fcuscapcha = icomon.SettingsForLessGreater(fcuscapcha, ">", "&gt;");

                        }

                        int fcusindex = 0;
                        try
                        {
                            fcusindex = Convert.ToInt32(dgv_custom.Rows[i].Cells[4].Value.ToString());
                        }
                        catch
                        {
                            fcusindex = 0;
                        }

                        if (fcusindex <= 0)
                        {
                            dgvcustom = dgvcustom + "capcha" + (i + 1) + "=,";

                            dgvcustom = dgvcustom + "index" + (i + 1) + "=,";
                        }
                        else
                        {
                            dgvcustom = dgvcustom + "capcha" + (i + 1) + "=" + fcuscapcha + ",";

                            dgvcustom = dgvcustom + "index" + (i + 1) + "=" + fcusindex + ",";
                        }

                        
                        Printcustom.Add(new DGVPrintCustom1 { cusfield = fcusfield, cusfieldname = fcusfieldname, cuscapcha = fcuscapcha, cusindex = fcusindex, cusdtype = fcuschkdecimal });
                        
                        

                        if (fcusindex < 0)
                        {

                            MessageBox.Show("Please change index", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            dgv_custom.CurrentCell = dgv_custom.Rows[i].Cells[4];

                            dgv_custom.BeginEdit(true);

                            return;    
                            
                        }

                        if (fcusindex > 11)
                        {
                            
                            MessageBox.Show("only 11 index allowed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                        if (fcusindex > 0)
                        {
                            if (fcuscapcha == "" && fcusfieldname == "")
                            {
                                MessageBox.Show("Please enter capcha", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                return;
                            }

                            

                            if (fcuscapcha != "")
                            {
                                DGVPrintCustom element = printcust.FirstOrDefault(l => l.cusindex == fcusindex);

                                if (element != null)
                                {
                                    MessageBox.Show("Please change repeated index", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    return;
                                }
                                else
                                {
                                    printcust.Add(new DGVPrintCustom { cusfield = fcusfield, cusfieldname = "", cuscapcha = fcuscapcha, cusindex = fcusindex, cusdtype = fcuschkdecimal });
                                }
                            }

                            else 
                            {
                                
                                DGVPrintCustom element = printcust.FirstOrDefault(l => l.cusindex == fcusindex);

                                if (element != null)
                                {
                                    MessageBox.Show("Please change repeated index", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    return;
                                }
                                else
                                {
                                    printcust.Add(new DGVPrintCustom { cusfield = fcusfield, cusfieldname = fcusfieldname, cuscapcha = "", cusindex = fcusindex, cusdtype = fcuschkdecimal });
                                }
                                
                            }
                        }
                        else
                        {
                            printcust.Add(new DGVPrintCustom { cusfield = fcusfield, cusfieldname = fcusfieldname, cuscapcha = "", cusindex = 0, cusdtype = fcuschkdecimal });
                        }

                    }

                    var customprint = from s in printcust
                                       where s.cusindex > 0 
                                       orderby s.cusindex
                                       select s;

                    
                    
                    foreach (var item in customprint)
                    {
                        String fcusfield = item.cusfield.ToString();

                        String fcusfieldname = item.cusfieldname.ToString();

                        String fcuscapcha = item.cuscapcha.ToString();

                        String fcusindex = item.cusindex.ToString();

                        int fcusindexx = 0;
                        try
                        {
                            fcusindexx = int.Parse(fcusindex);
                        }
                        catch
                        {
                            fcusindexx = 0;
                        }

                        if (fcusindexx <= 0)
                        {
                            continue;
                        }



                        String fcuschkdecimal = item.cusdtype.ToString();

                        String customTvalue = "";
                        String customLvalue = "";
                        if (fcuscapcha != "")
                        {
                            

                            if (fcuschkdecimal == "Decimal")
                            {
                                
                                
                                customTvalue = "IIf(IsNumeric(First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + ")),Code.CheckValeFunc1(CStr(First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + "))),0)";
                                

                                customTvalue = "<Value>=Code.changeToCurrency3(CStr(" + customTvalue + "),First(Fields!fcurrencyAccdecimal.Value, " + qu + "Dt_Invoice" + qu + "))</Value>";

                            }
                            
                            else if ((fcuschkdecimal == "Number"))
                            {
                                customTvalue = "<Value>=If(IsNothing(First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + ")) OrElse First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + ") = 0," + qu + "" + qu + ",CStr(First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + ")))</Value>";
                            }
                            else
                            {
                                customTvalue = "<Value>=First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + ")</Value>";
                            }

                            customLvalue = "<Value>" + fcuscapcha + "</Value>";
                        }
                        else
                        {

                            if (fcuschkdecimal == "Decimal")
                            {


                                customTvalue = "IIf(IsNumeric(First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + ")),Code.CheckValeFunc1(CStr(First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + "))),0)";

                                customTvalue = "<Value>=Code.changeToCurrency3(CStr(" + customTvalue + "),First(Fields!fcurrencyAccdecimal.Value, " + qu + "Dt_Invoice" + qu + "))</Value>";
                            }
                            
                            else if ((fcuschkdecimal == "Number"))
                            {
                                customTvalue = "<Value>=If(IsNothing(First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + ")) OrElse First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + ") = 0," + qu + "" + qu + ",CStr(First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + ")))</Value>";
                            }
                            else
                            {
                                customTvalue = "<Value>=First(Fields!" + fcusfield + ".Value, " + qu + "Dt_custom" + qu + ")</Value>";
                            }

                           customLvalue = "<Value>" + fcusfieldname + "</Value>";
                           
                        }

                        String fcustom1T = icomon.PrintRemoveTextboxSettings(customrectangle, "<Textbox Name=" + qu + "fcustom" + fcusindex + "T" + qu + ">", "</Textbox>");

                        if (fcustom1T != "")
                        {
                            fcustom1T = icomon.printsettings(fcustom1T, customTvalue, "</Value>", "</Value>", "<Value>");

                            customrectangle = icomon.PrintRemoveSettings(customrectangle, "<Textbox Name=" + qu + "fcustom" + fcusindex + "T" + qu + ">", "</Textbox>");

                            customrectangle = icomon.printInsertsettings(customrectangle, fcustom1T, "<ReportItems>");
                        }

                        String lblcustomL = icomon.PrintRemoveTextboxSettings(customrectangle, "<Textbox Name=" + qu + "lbl_custom" + fcusindex + "L" + qu + ">", "</Textbox>");

                        if (lblcustomL != "")
                        {
                            lblcustomL = icomon.printsettings(lblcustomL, customLvalue, "</Value>", "</Value>", "<Value");

                            customrectangle = icomon.PrintRemoveSettings(customrectangle, "<Textbox Name=" + qu + "lbl_custom" + fcusindex + "L" + qu + ">", "</Textbox>");

                            customrectangle = icomon.printInsertsettings(customrectangle, lblcustomL, "<ReportItems>");
                        }
                              
                        
                    }

                    String docnoformula = "";

                    String docformula = "";
                    docnoformula = txt_docnoformula.Text;

                    String docformulatxt = "";

                    if (docnoformula == "")
                    {
                        docformulatxt = "";

                        docformula = "<Value></Value>";
                    }
                    else
                    {
                        docnoformula = String.Concat(docnoformula.Split('='));

                        DGVPrintCustom1 element = Printcustom.FirstOrDefault(l => l.cusfield == docnoformula);

                        if (element == null)
                        {
                            if (docnoformula == "InvoiceNo")
                            {
                                docformulatxt = docnoformula;

                                docnoformula = "=First(Fields!" + docnoformula + ".Value, " + qu + "Dt_Invoice" + qu + ")";

                                docformula = "<Value>" + docnoformula + "</Value>";
                            }
                            else if (docnoformula == "fcustomerorderno")
                            {
                                docformulatxt = docnoformula;

                                docnoformula = "=First(Fields!" + docnoformula + ".Value, " + qu + "Dt_Invoice" + qu + ")";

                                docformula = "<Value>" + docnoformula + "</Value>";
                            }
                            else
                            {
                                MessageBox.Show("Please change the Voucher Formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                txt_docnoformula.Focus();

                                return;
                            }
                        }
                        else
                        {
                            String fcuschkdecimal = element.cusdtype;

                            docformulatxt = docnoformula;

                            if (fcuschkdecimal == "Decimal")
                            {

                                docnoformula = "IIf(IsNumeric(First(Fields!" + docnoformula + ".Value, " + qu + "Dt_custom" + qu + ")),Code.CheckValeFunc1(CStr(First(Fields!" + docnoformula + ".Value, " + qu + "Dt_custom" + qu + "))),0)";

                                docnoformula = "=Code.changeToCurrency3(CStr(" + docnoformula + "),First(Fields!fcurrencyAccdecimal.Value, " + qu + "Dt_Invoice" + qu + "))";
                            }
                            else
                            {
                                docnoformula = "=First(Fields!" + docnoformula + ".Value, " + qu + "Dt_custom" + qu + ")";
                            }

                            docformula = "<Value>" + docnoformula + "</Value>";
                        }

                    }


                    String Invtxt = icomon.PrintRemoveTextboxSettings(customrectangle, "<Textbox Name=" + qu + "txt_invoice" + qu + ">", "</Textbox>");

                    Invtxt = icomon.printsettings(Invtxt, docformula, "</Value>", "</Value>", "<Value>");


                    customrectangle = icomon.PrintRemoveSettings(customrectangle, "<Textbox Name=" + qu + "txt_invoice" + qu + ">", "</Textbox>");

                    customrectangle = icomon.printInsertsettings(customrectangle, Invtxt, "<ReportItems>");


                    String Invlbl = icomon.PrintRemoveTextboxSettings(customrectangle, "<Textbox Name=" + qu + "lbl_invoiceno" + qu + ">", "</Textbox>");

                    Invlbl = icomon.printsettings(Invlbl, lbldocno, "</Value>", "</Value>", "<Value");


                    customrectangle = icomon.PrintRemoveSettings(customrectangle, "<Textbox Name=" + qu + "lbl_invoiceno" + qu + ">", "</Textbox>");

                    customrectangle = icomon.printInsertsettings(customrectangle, Invlbl, "<ReportItems>");





                    String headerheight = "";

                    if (rbtn_header.Checked == true)
                    {
                        

                        String headerh = icomon.PrintRemoveTextboxSettings(header, "<Height>", "</Height>");

                        headerheight = icomon.PrintFindMMent(headerh, "<Height>", "cm");

                        String headerdetails = headerheading + companyname + companyAddress + companycity + lblcompanygstin + lblcompanystatename + lblcompanystatecode + companyline + lblBuyer + BuyerName + BuyerAddress + Buyercity + lblBuyerGSTIN + BuyerStateName + Buyerline + companyimage + companyhline + shiptorect + customrectangle + txt_shipto + txt_fshiptoname + txt_fshiptoaddress + Textbox51;

                        header = icomon.printInsertsettings(header, headerdetails, "<ReportItems>");

                        s1 = icomon.PrintRemoveSettings(s1, "<PageHeader>", "</PageHeader>");

                        s1 = icomon.printInsertsettings(s1, header, "<Page>");


                        header = "";
                    }
                    else if (rbtn_body.Checked == true)
                    {
                        header = icomon.PrintRemoveTextboxSettings(header, "<Height>", "</Height>");

                        headerheight = icomon.PrintFindMMent(header, "<Height>", "cm");

                        s1 = icomon.PrintRemoveSettings(s1, "<PageHeader>", "</PageHeader>");

                        header = "";

                        header = headerheading + companyname + companyAddress + companycity + lblcompanygstin + lblcompanystatename + lblcompanystatecode + companyline + lblBuyer + BuyerName + BuyerAddress + Buyercity + lblBuyerGSTIN + BuyerStateName + Buyerline + companyimage + companyhline + shiptorect + customrectangle + txt_shipto + txt_fshiptoname + txt_fshiptoaddress + Textbox51;

                    }

                   
                    


                    //header comple
                    
            
                   

                   //footer work

                    String footerpageheight = "";

                    String footerpage = icomon.PrintRemoveTextboxSettings(s1, "<PageFooter>", "</PageFooter>");

                    String txtfootdocno = icomon.PrintRemoveTextboxSettings(footerpage, "<Textbox Name=" + qu + "txt_fdoc_no" + qu + ">", "</Textbox>");

                    String txtfootdocdate = icomon.PrintRemoveTextboxSettings(footerpage, "<Textbox Name=" + qu + "txt_fdoc_date" + qu + ">", "</Textbox>");

                    String txtfpagenumber = icomon.PrintRemoveTextboxSettings(footerpage, "<Textbox Name=" + qu + "txt_fpagenumber" + qu + ">", "</Textbox>");


                    String txtfpagecontinue = icomon.PrintRemoveTextboxSettings(footerpage, "<Textbox Name=" + qu + "txt_fpagecontinue" + qu + ">", "</Textbox>");

                    String Textbox29 = icomon.PrintRemoveTextboxSettings(footerpage, "<Textbox Name=" + qu + "Textbox29" + qu + ">", "</Textbox>");

                    String Textbox17 = icomon.PrintRemoveTextboxSettings(footerpage, "<Textbox Name=" + qu + "Textbox17" + qu + ">", "</Textbox>");

                    String Textbox27 = icomon.PrintRemoveTextboxSettings(footerpage, "<Textbox Name=" + qu + "Textbox27" + qu + ">", "</Textbox>");

                    footerpage = icomon.PrintHSettings(footerpage, "<ReportItems>", "</ReportItems>");

                    footerpageheight = icomon.PrintRemoveTextboxSettings(footerpage, "<Height>", "</Height>");

                    footerpageheight = icomon.PrintFindMMent(footerpageheight, "<Height>", "cm");

                    if (rbtn_footvdyes.Checked == true)
                    {
                        foovnodate = 1;

                        

                        txtfootdocno = icomon.PrintSettVisibility(txtfootdocno, 1, "</Textbox>");

                        txtfootdocdate = icomon.PrintSettVisibility(txtfootdocdate, 1, "</Textbox>");
                        
                    }
                    else
                    {
                        foovnodate = 0;

                        txtfootdocno = icomon.PrintSettVisibility(txtfootdocno, 0, "</Textbox>");

                        txtfootdocdate = icomon.PrintSettVisibility(txtfootdocdate, 0, "</Textbox>");

                        
                    }

                    String footerdetails = txtfootdocno + txtfootdocdate + txtfpagenumber + txtfpagecontinue + Textbox29 + Textbox17 + Textbox27;

                    footerpage = icomon.printInsertsettings(footerpage, footerdetails, "<ReportItems>");

                    s1 = icomon.PrintRemoveSettings(s1, "<PageFooter>", "</PageFooter>");

                    s1 = icomon.printInsertsettings(s1, footerpage, "<Page>");

                  //footer work comple


                    String ttablix = icomon.PrintRemoveTextboxSettings(bodyvalue, "<Tablix Name=" + qu + "Tablix2" + qu + ">", "</Tablix>");

                    bodyvalue = icomon.PrintRemoveSettings(bodyvalue, "<Tablix Name=" + qu + "Tablix2" + qu + ">", "</Tablix>");


                    //tablix

                    String tablix = icomon.PrintRemoveTextboxSettings(ttablix, "<Tablix Name=" + qu + "Tablix2" + qu + ">", "</DataSetName>");

                    String tablix1 = icomon.PrintSettingsLastValuesGet(ttablix, "</DataSetName>");

                    String Table1 = icomon.PrintRemoveTextboxSettings(tablix, "<Textbox Name=" + qu + "lbl_product_tablix" + qu + ">", "</Textbox>");

                    String col1 = icomon.PrintRemoveTextboxSettings(Table1, "<Textbox Name=" + qu + "lbl_product_tablix" + qu + ">", "</TextRun>");

                    String col2 = icomon.PrintSettingsForFindValues(Table1, "</TextRun>", "</Paragraph>");

                    String col3 = icomon.PrintSettingsLastValues(Table1, "</Paragraphs>");

                   
                   
                    int totflg = 0;

                    String dgvbodyv = "";

                    int dgvbodyvcnt = dgv_rbody.Rows.Count;

                    String grosstotalformula = "";

                    for (int i = 0; i < dgv_rbody.Rows.Count; i++)
                    {
                        flg = 0;

                        totflg = 0;

                        String ffieldname = "";
                        try
                        {
                            ffieldname = dgv_rbody.Rows[i].Cells[1].Value.ToString();
                        }
                        catch
                        {
                            ffieldname = "";
                        }

                        

                        String ffdbname = dgv_rbody.Rows[i].Cells[2].Value.ToString();

                        dgvbodyv = dgvbodyv + "ffdbname" + (i + 1) + "=" + ffdbname + ",";


                        String roff = "";
                        try
                        {
                            roff = dgv_rbody.Rows[i].Cells[3].Value.ToString();
                        }
                        catch
                        {
                            roff = "";
                        }

                        int decimalv=0;
                        try
                        {
                            decimalv = int.Parse(roff);
                        }
                        catch
                        {
                            decimalv = 0;
                        }

                        if (decimalv == 0)
                        {
                            dgvbodyv = dgvbodyv + "froff" + (i + 1) + "=,";
                        }
                        else
                        {
                            dgvbodyv = dgvbodyv + "froff" + (i + 1) + "=" + decimalv + ",";
                        }


                        String formula = "";
                        try
                        {
                            formula = dgv_rbody.Rows[i].Cells[4].Value.ToString();
                        }
                        catch
                        {
                            formula = "";
                        }


                        String eformula = "";

                        String totalformula = "";

                        String capcha = "";
                        try
                        {
                            capcha = dgv_rbody.Rows[i].Cells[13].Value.ToString();
                        }
                        catch
                        {
                            capcha = "";
                        }

                        String totfmula = "";
                        try
                        {
                            totfmula = dgv_rbody.Rows[i].Cells[14].Value.ToString();
                        }
                        catch
                        {
                            totfmula = "";
                        }

                        String signposneg = "";
                        try
                        {
                            signposneg = dgv_rbody.Rows[i].Cells[15].Value.ToString();
                        }
                        catch
                        {
                            signposneg = "";
                        }

                        dgvbodyv = dgvbodyv + "fsignposneg" + (i + 1) + "=" + signposneg + ",";


                        int ffindex = 0;
                        try
                        {
                            ffindex = Convert.ToInt32(dgv_rbody.Rows[i].Cells[5].Value.ToString());
                        }
                        catch
                        {
                            ffindex = -1;
                        }

                        if (ffindex < 0)
                        {
                            dgvbodyv = dgvbodyv + "ffindex" + (i + 1) + "=,";
                        }
                        else
                        {
                            dgvbodyv = dgvbodyv + "ffindex" + (i + 1) + "=" + ffindex + ",";
                        }

                        Double ffwidth = 0;
                        try
                        {
                            ffwidth = Convert.ToDouble(dgv_rbody.Rows[i].Cells[6].Value.ToString());
                        }
                        catch
                        {
                            ffwidth = -1;
                        }

                        if (ffwidth < 0)
                        {
                            dgvbodyv = dgvbodyv + "ffwidth" + (i + 1) + "=,";
                        }
                        else
                        {
                            dgvbodyv = dgvbodyv + "ffwidth" + (i + 1) + "=" + ffwidth + ",";
                        }

                        String total = "";
                        try
                        {
                            total = dgv_rbody.Rows[i].Cells[7].Value.ToString();
                        }
                        catch
                        {
                            total = "";
                        }

                        dgvbodyv = dgvbodyv + "ftotal" + (i + 1) + "=" + total + ",";

                        String columnbold = "";
                        try
                        {
                            columnbold = dgv_rbody.Rows[i].Cells[8].Value.ToString();
                        }
                        catch
                        {
                            columnbold = "";
                        }

                        dgvbodyv = dgvbodyv + "fcolumnbold" + (i + 1) + "=" + columnbold + ",";

                        String rowbold = "";
                        try
                        {
                            rowbold = dgv_rbody.Rows[i].Cells[9].Value.ToString();
                        }
                        catch
                        {
                            rowbold = "";
                        }

                        dgvbodyv = dgvbodyv + "frowbold" + (i + 1) + "=" + rowbold + ",";

                        String columnalign = "";
                        try
                        {
                            columnalign = dgv_rbody.Rows[i].Cells[10].Value.ToString();
                        }
                        catch
                        {
                            columnalign = "";
                        }

                        dgvbodyv = dgvbodyv + "fcolumnalign" + (i + 1) + "=" + columnalign + ",";

                        String rowalign = "";
                        try
                        {
                            rowalign = dgv_rbody.Rows[i].Cells[11].Value.ToString();
                        }
                        catch
                        {
                            rowalign = "";
                        }

                        dgvbodyv = dgvbodyv + "frowalign" + (i + 1) + "=" + rowalign + ",";

                        String check = "";
                        try
                        {
                            check = dgv_rbody.Rows[i].Cells[12].Value.ToString();
                        }
                        catch
                        {
                            check = "";
                        }

                        dgvbodyv = dgvbodyv + "fcheck" + (i + 1) + "=" + check + ",";



                        if (ffieldname != "")
                        {
                            ffieldname = String.Concat(ffieldname.Split(','));

                            ffieldname = String.Concat(ffieldname.Split('='));

                            ffieldname = icomon.SettingsForLessGreater(ffieldname, "<", "&lt;");

                            ffieldname = icomon.SettingsForLessGreater(ffieldname, ">", "&gt;");

                            dgvbodyv = dgvbodyv + "ffieldname" + (i + 1) + "=" + ffieldname + ",";
                        }
                        else
                        {
                            dgvbodyv = dgvbodyv + "ffieldname" + (i + 1) + "=,";
                        }

                        if (capcha != "")
                        {
                            capcha = String.Concat(capcha.Split(','));

                            capcha = String.Concat(capcha.Split('='));

                            capcha = icomon.SettingsForLessGreater(capcha, "<", "&lt;");

                            capcha = icomon.SettingsForLessGreater(capcha, ">", "&gt;");

                            ffieldname = capcha;

                            dgvbodyv = dgvbodyv + "fcapcha" + (i + 1) + "=" + ffieldname + ",";
                        }
                        else
                        {
                            dgvbodyv = dgvbodyv + "fcapcha" + (i + 1) + "=,";
                        }

                        

                        formula = String.Concat(formula.Split(','));

                        formula = String.Concat(formula.Split('='));

                        totfmula = String.Concat(totfmula.Split(','));

                        totfmula = String.Concat(totfmula.Split('='));


                        dgvbodyv = dgvbodyv + "fformula" + (i + 1) + "=" + formula + ",";

                        dgvbodyv = dgvbodyv + "ftotfmula" + (i + 1) + "=" + totfmula + ",";


                        if (btn_newold.Value == true)
                        {
                            if (ffindex >= 0)
                            {

                                if (ffieldname == "" && capcha == "")
                                {
                                    MessageBox.Show("Please enter capcha", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    return;
                                }

                                if ((formula != ""))
                                {
                                    if (ffdbname == "SNo")
                                    {

                                        if (formula.Trim() == "RowNumber(Nothing)")
                                        {
                                            flg = 5;

                                            formula = formula;
                                        }
                                        else
                                        {
                                            
                                            MessageBox.Show("Please enter valid formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                            return;
                                        }
                                    }
                                    else
                                    {
                                        flg = LoadedFormula(ffdbname);
                                    }


                                    if (flg == 1)
                                    {
                                        eformula = ValidateFormula(flg, eformula, formula);
                                        if (eformula == "-value")
                                        {
                                            return;
                                        }
                                    }

                                    else if (flg == 2)
                                    {
                                       
                                        if (ffdbname != formula)
                                        {
                                            MessageBox.Show("please enter valid formula", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                            return;
                                        }
                                        
                                        eformula = ValidateFormula(flg, eformula, formula);
                                        if (eformula == "-value")
                                        {
                                            return;
                                        }
                                    }

                                    else if (flg == 3)
                                    {
                                        eformula = ValidateFormula(flg, eformula, formula);
                                        if (eformula == "-value")
                                        {
                                            return;
                                        }
                                    }

                                    else if (flg == 0)
                                    {
                                        

                                        eformula = ValidateFormula(flg, eformula, formula);
                                        if (eformula == "-value")
                                        {
                                            return;
                                        }
                                    }


                                }
                                else
                                {
                                    eformula = formula;

                                    if (ffdbname == "SNo")
                                    {
                                        eformula = "RowNumber(Nothing)";
                                    }
                                    else
                                    {
                                        flg = LoadedFormula(ffdbname);

                                        if (flg == 1)
                                        {
                                            eformula = ValidateFormula(flg, eformula, ffdbname);
                                            if (eformula == "-value")
                                            {
                                                return;
                                            }
                                        }

                                        else if (flg == 2)
                                        {
                                            eformula = ValidateFormula(flg, eformula, ffdbname);
                                            if (eformula == "-value")
                                            {
                                                return;
                                            }
                                        }

                                        else if (flg == 3)
                                        {
                                            eformula = ValidateFormula(flg, eformula, ffdbname);
                                            if (eformula == "-value")
                                            {
                                                return;
                                            }
                                        }

                                        else if (flg == 0)
                                        {
                                            eformula = ValidateFormula(flg, eformula, ffdbname);
                                            if (eformula == "-value")
                                            {
                                                return;
                                            }
                                        }
                                    }
                                }

                                

                                if (check == "Normal" || check == "")
                                {


                                    if (eformula == "")
                                    {
                                        if (roff == "")
                                        {
                                            

                                            if (signposneg == "+")
                                            {

                                                eformula = "IIf(IsNumeric(Fields!" + ffdbname + ".Value),Code.CheckValeFunc(CStr(Fields!" + ffdbname + ".Value)," + qu + "&gt;" + qu + "),0)";

                                                eformula = @"=Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + qu + ")";
                                            }
                                            else if (signposneg == "-")
                                            {

                                                eformula = "IIf(IsNumeric(Fields!" + ffdbname + ".Value),Code.CheckValeFunc(CStr(Fields!" + ffdbname + ".Value)," + qu + "&lt;" + qu + "),0)";

                                                eformula = @"=Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + qu + ")";
                                            }
                                            else
                                            {
                                                eformula = "=Fields!" + ffdbname + ".Value ";
                                            }
                                            
                                        }
                                        else
                                        {
                                            if (decimalv == 0)
                                            {
                                                roff = "";
                                            }
                                            else
                                            {
                                                roff = decimalv.ToString();
                                            }

                                            

                                            
                                            if (signposneg == "+")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(Fields!" + ffdbname + ".Value),Code.CheckValeFunc(CStr(Fields!" + ffdbname + ".Value)," + qu + "&gt;" + qu + "),0)";

                                                
                                            }
                                            else if (signposneg == "-")
                                            {

                                                eformula = "IIf(IsNumeric(Fields!" + ffdbname + ".Value),Code.CheckValeFunc(CStr(Fields!" + ffdbname + ".Value)," + qu + "&lt;" + qu + "),0)";
                                            }
                                            else
                                            {
                                                eformula = "IIf(IsNumeric(Fields!" + ffdbname + ".Value),Fields!" + ffdbname + ".Value,0)";
                                            }
                                            

                                            eformula = @"=Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + roff + "" + qu + ")";

                                        }
                                    }
                                    else
                                    {
                                        if (roff == "")
                                        {
                                            

                                            if (signposneg == "+")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(" + eformula + "),Code.CheckValeFunc(CStr(" + eformula + ")," + qu + "&gt;" + qu + "),0)";


                                                eformula = @"=Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + qu + ")";
                                            }
                                            else if (signposneg == "-")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(" + eformula + "),Code.CheckValeFunc(CStr(" + eformula + ")," + qu + "&lt;" + qu + "),0)";

                                                eformula = @"=Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + qu + ")";
                                            }
                                            else
                                            {
                                                eformula = "=" + eformula;
                                            }

                                            
                                        }
                                        else
                                        {
                                            if (decimalv == 0)
                                            {
                                                roff = "";
                                            }
                                            else
                                            {
                                                roff = decimalv.ToString();
                                            }

                                            
                                            if (signposneg == "+")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(" + eformula + "),Code.CheckValeFunc(CStr(" + eformula + ")," + qu + "&gt;" + qu + "),0)";

                                                
                                            }
                                            else if (signposneg == "-")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(" + eformula + "),Code.CheckValeFunc(CStr(" + eformula + ")," + qu + "&lt;" + qu + "),0)";
                                            }
                                            else
                                            {
                                                eformula = "IIf(IsNumeric(" + eformula + ")," + eformula + ",0)";
                                            }

                                            

                                            eformula = @"=Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + roff + "" + qu + ")";

                                            
                                        }
                                    }

                                    
                                    if (total == "Yes")
                                    {
                                        

                                        if (totfmula == "")
                                        {

                                            if (decimalv == 0)
                                            {
                                                roff = "";
                                            }
                                            else
                                            {
                                                roff = decimalv.ToString();
                                            }
                                            

                                            if (ffdbname == "fgross")
                                            {
                                                grosstotalformula = "";

                                                
                                            }
                                            else
                                            {
                                                if (formula == "")
                                                {
                                                    totalformula = ValidateFormula(4, totalformula, ffdbname);
                                                    if (totalformula == "-value")
                                                    {
                                                        return;
                                                    }
                                                }
                                                else
                                                {
                                                    totalformula = ValidateFormula(4, totalformula, formula);
                                                    if (totalformula == "-value")
                                                    {
                                                        return;
                                                    }
                                                }
                                                

                                                totalformula = "IIf(IsNumeric(" + totalformula + "),Code.CheckValeFunc1(CStr(" + totalformula + ")),0)";


                                                totalformula = @"=Code.changeToCurrency3(CStr(" + totalformula + ")," + qu + "" + roff + "" + qu + ")";
                                            }

                                            
                                        }
                                        else
                                        {


                                            if (decimalv == 0)
                                            {
                                                roff = "";
                                            }
                                            else
                                            {
                                                roff = decimalv.ToString();
                                            }

                                            totalformula = ValidateFormula(4, totalformula, totfmula);
                                            if (totalformula == "-value")
                                            {
                                                return;
                                            }
                                            

                                            if (ffdbname == "fgross")
                                            {
                                                totalformula = ValidateFormula(4, totalformula, totfmula);
                                                if (totalformula == "-value")
                                                {
                                                    return;
                                                }
                                                

                                                grosstotalformula = "IIf(IsNumeric(" + totalformula + "),Code.CheckValeFunc(CStr(" + totalformula + ")," + qu + "&gt;" + qu + "),0)";

                                                grosstotalformula = @"Code.changeToCurrency3(CStr(" + grosstotalformula + ")," + qu + "" + roff + "" + qu + ")";

                                                grosstotalformula = @"=Code.changeToWords(" + grosstotalformula + ",CStr(First(Fields!fcurrencychange.Value," + qu + "Dt_Invoice" + qu + ")),CStr(First(Fields!fcurrencyname.Value," + qu + "Dt_Invoice" + qu + ")))";
                                            }
                                            else
                                            {
                                                if (formula == "")
                                                {
                                                    totalformula = ValidateFormula(4, totalformula, ffdbname);
                                                    if (totalformula == "-value")
                                                    {
                                                        return;
                                                    }
                                                }
                                                else
                                                {
                                                    totalformula = ValidateFormula(4, totalformula, formula);
                                                    if (totalformula == "-value")
                                                    {
                                                        return;
                                                    }
                                                }
                                                
                                            }
                                            

                                            totalformula = "IIf(IsNumeric(" + totalformula + "),Code.CheckValeFunc1(CStr(" + totalformula + ")),0)";

                                            totalformula = @"=Code.changeToCurrency3(CStr(" + totalformula + ")," + qu + "" + roff + "" + qu + ")";
                                        }

                                        
                                    }
                                    else
                                    {
                                        totalformula = "";
                                    }
                                    
                                }
                                else
                                {
                                    if (eformula == "")
                                    {
                                        if (roff == "")
                                        {
                                            
                                            if (signposneg == "+")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(Fields!" + ffdbname + ".Value),Code.CheckValeFunc(CStr(Fields!" + ffdbname + ".Value)," + qu + "&gt;" + qu + "),0)";

                                                

                                                eformula = @" Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + qu + ")";

                                                

                                                eformula = @" &amp; IIf(" + eformula + "=" + qu + "" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; " + eformula + ").ToString().TrimEnd";


                                            }
                                            else if (signposneg == "-")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(Fields!" + ffdbname + ".Value),Code.CheckValeFunc(CStr(Fields!" + ffdbname + ".Value)," + qu + "&lt;" + qu + "),0)";

                                                eformula = @" Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + qu + ")";

                                                

                                                eformula = @" &amp; IIf(" + eformula + "=" + qu + "" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; " + eformula + ").ToString().TrimEnd";
                                            }
                                            else
                                            {
                                                
                                                if (flg == 0)
                                                {
                                                    eformula = @" &amp; IIf(CStr(Fields!" + ffdbname + ".Value) =" + qu + "" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; Fields!" + ffdbname + ".Value).ToString().TrimEnd";
                                                }
                                                else if (flg == 1)
                                                {
                                                    eformula = @" &amp; IIf(CStr(Fields!" + ffdbname + ".Value) =" + qu + "0" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; Fields!" + ffdbname + ".Value).ToString().TrimEnd";
                                                }
                                                else if (flg == 2)
                                                {
                                                    

                                                    eformula = @" &amp; IIf(CStr(Fields!" + ffdbname + ".Value) =" + qu + "" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; Fields!" + ffdbname + ".Value).ToString().TrimEnd";
                                                    
                                                }
                                                
                                            }
                                            
                                        }
                                        else
                                        {
                                            if (decimalv == 0)
                                            {
                                                roff = "";
                                            }
                                            else
                                            {
                                                roff = decimalv.ToString();
                                            }

                                            
                                            if (signposneg == "+")
                                            {
                                                
                                                eformula = "IIf(IsNumeric(Fields!" + ffdbname + ".Value),Code.CheckValeFunc(CStr(Fields!" + ffdbname + ".Value)," + qu + "&gt;" + qu + "),0)";

                                            }
                                            else if (signposneg == "-")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(Fields!" + ffdbname + ".Value),Code.CheckValeFunc(CStr(Fields!" + ffdbname + ".Value)," + qu + "&lt;" + qu + "),0)";
                                            }
                                            else
                                            {
                                                eformula = "IIf(IsNumeric(Fields!" + ffdbname + ".Value),Fields!" + ffdbname + ".Value,0)";
                                            }
                                            

                                            eformula = @"&amp; IIf(Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + roff + "" + qu + ")=" + qu + "" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + roff + "" + qu + ")).ToString().TrimEnd";

                                            
                                        }
                                    }
                                    else
                                    {
                                        if (roff == "")
                                        {
                                            

                                            if (signposneg == "+")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(" + eformula + "),Code.CheckValeFunc(CStr(" + eformula + ")," + qu + "&gt;" + qu + "),0)";

                                                

                                                eformula = @" Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + qu + ")";

                                                

                                                eformula = @" &amp; IIf(" + eformula + "=" + qu + "" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; " + eformula + ").ToString().TrimEnd";
                                            }
                                            else if (signposneg == "-")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(" + eformula + "),Code.CheckValeFunc(CStr(" + eformula + ")," + qu + "&lt;" + qu + "),0)";

                                                eformula = @" Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + qu + ")";


                                                eformula = @" &amp; IIf(" + eformula + "=" + qu + "" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; " + eformula + ").ToString().TrimEnd";
                                            }
                                            else
                                            {
                                                

                                                if (flg == 0)
                                                {
                                                    eformula = @" &amp; IIf(" + eformula + "=" + qu + "" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; " + eformula + ").ToString().TrimEnd";
                                                }
                                                else if (flg == 1)
                                                {
                                                    eformula = @" &amp; IIf(CStr(" + eformula + ") =" + qu + "0" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; " + eformula + ").ToString().TrimEnd";
                                                }
                                                else if (flg == 2)
                                                {
                                                    

                                                    eformula = @" &amp; IIf(CStr(" + eformula + ") =" + qu + "" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; " + eformula + ").ToString().TrimEnd";
                                                    
                                                }
                                            }
                                            
                                        }
                                        else
                                        {
                                            if (decimalv == 0)
                                            {
                                                roff = "";
                                            }
                                            else
                                            {
                                                roff = decimalv.ToString();
                                            }

                                            if (signposneg == "+")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(" + eformula + "),Code.CheckValeFunc(CStr(" + eformula + ")," + qu + "&gt;" + qu + "),0)";

                                                
                                            }
                                            else if (signposneg == "-")
                                            {
                                                

                                                eformula = "IIf(IsNumeric(" + eformula + "),Code.CheckValeFunc(CStr(" + eformula + ")," + qu + "&lt;" + qu + "),0)";
                                            }
                                            else
                                            {
                                                eformula = "IIf(IsNumeric(" + eformula + ")," + eformula + ",0)";
                                            }


                                            eformula = @" &amp; IIf(Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + roff + "" + qu + ")=" + qu + "" + qu + "," + qu + "" + qu + ",Environment.NewLine &amp; Code.changeToCurrency3(CStr(" + eformula + ")," + qu + "" + roff + "" + qu + ")).ToString().TrimEnd";
                                        }
                                    }

                                    totalformula = "";
                                }

                                

                                if (check == "Normal" || check == "")
                                {
                                    

                                    if ((ffwidth < 0) || (ffwidth == 0))
                                    {
                                        
                                        MessageBox.Show("Please fill width", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                        dgv_rbody.CurrentCell = dgv_rbody.Rows[i].Cells[5];

                                        dgv_rbody.BeginEdit(true);

                                        return;
                                    }

                                    DGVReportSettings element = Reportset.FirstOrDefault(l => l.findex == ffindex);

                                    if (element != null)
                                    {
                                        String chk = element.fdbname.ToString();

                                        if (chk != "")
                                        {
                                            
                                            MessageBox.Show("Please change repeated index", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                            dgv_rbody.CurrentCell = dgv_rbody.Rows[i].Cells[5];

                                            dgv_rbody.BeginEdit(true);

                                            return;


                                        }
                                        else
                                        {
                                            String fmula = element.fformula.ToString();

                                            eformula = eformula + fmula;

                                            element.fdbname = ffdbname;

                                            element.fieldname = ffieldname;

                                            element.fwidth = ffwidth;

                                            element.fformula = eformula;

                                            element.ftotal = totalformula;

                                            element.fcolumnhbold = columnbold;

                                            element.frowhbold = rowbold;

                                            element.fcolumntalign = columnalign;

                                            element.frowtalign = rowalign;
                                        }
                                    }
                                    else
                                    {
                                        Reportset.Add(new DGVReportSettings { fieldname = ffieldname, fdbname = ffdbname, findex = ffindex, fwidth = ffwidth, fRoff = roff, fformula = eformula, ftotal = totalformula, fcolumnhbold = columnbold, frowhbold = rowbold, fcolumntalign = columnalign, frowtalign = rowalign });
                                    }
                                }
                                else
                                {

                                    
                                    DGVReportSettings element = Reportset.FirstOrDefault(l => l.findex == ffindex);

                                    if (element != null)
                                    {
                                        String chk = element.fdbname.ToString();

                                        if (chk == "")
                                        {
                                            String fmula = element.fformula.ToString();

                                            eformula = fmula + eformula;

                                            element.fformula = eformula;
                                        }
                                        else
                                        {
                                            String fmula = element.fformula.ToString();

                                            eformula = fmula + eformula;

                                            element.fformula = eformula;
                                        }
                                    }
                                    else
                                    {
                                        Reportset.Add(new DGVReportSettings { fieldname = ffieldname, fdbname = "", findex = ffindex, fwidth = ffwidth, fRoff = roff, fformula = eformula, ftotal = totalformula, fcolumnhbold = columnbold, frowhbold = rowbold, fcolumntalign = columnalign, frowtalign = rowalign });
                                    }
                                }



                                flg = 1;
                                
                            }
                        }

                    }

                    

                    int chkindex = 0;
                    foreach (var item in Reportset)
                    {
                        

                        String dbn = item.fdbname.ToString();
                        int row = 0;

                        if (dbn == "")
                        {
                            
                            MessageBox.Show("Please remove the index from under previous column", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            dgv_rbody.CurrentCell = dgv_rbody.Rows[1].Cells[5];

                            dgv_rbody.BeginEdit(true);

                            return;
                        }
                        else
                        {
                            DGVReportSettings element = Reportset.FirstOrDefault(l => l.findex == chkindex);
                            if (element == null)
                            {
                                
                                MessageBox.Show("Please enter " + chkindex + " index", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                return;
                            }
                        }

                        chkindex = chkindex + 1;
                    }

                    if (btn_newold.Value == true)
                    {
                        int reportsetcnt = Reportset.Count;

                        if (reportsetcnt == 0)
                        {
                            MessageBox.Show("Please Enter Index", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                    }


                    var orderreport1 = from s in Reportset
                                       orderby s.findex
                                       select s;


                    String dgvfooterv = "";
                    int dgvfootervcnt = dgv_pntfooter.Rows.Count;

                    for (int i = 0; i < dgv_pntfooter.Rows.Count; i++)
                    {
                        String frfieldname = "";
                        try
                        {
                            frfieldname = dgv_pntfooter.Rows[i].Cells[1].Value.ToString();
                        }
                        catch
                        {
                            frfieldname = "";
                        }

                        String frfdbname = "";
                        try
                        {
                            frfdbname = dgv_pntfooter.Rows[i].Cells[2].Value.ToString();
                        }
                        catch
                        {
                            frfdbname = "";
                        }

                        dgvfooterv = dgvfooterv + "fdbname" + (i + 1) + "=" + frfdbname + ",";

                        String frroff = "";
                        try
                        {
                            frroff = dgv_pntfooter.Rows[i].Cells[3].Value.ToString();
                        }
                        catch
                        {
                            frroff = "";
                        }

                        int decimalv = 0;
                        try
                        {
                            decimalv = int.Parse(frroff);
                        }
                        catch
                        {
                            decimalv = 0;
                        }

                        if (decimalv == 0)
                        {
                            dgvfooterv = dgvfooterv + "froff" + (i + 1) + "=,";
                        }
                        else
                        {
                            dgvfooterv = dgvfooterv + "froff" + (i + 1) + "=" + decimalv + ",";
                        }

                        String frformula = "";
                        try
                        {
                            frformula = dgv_pntfooter.Rows[i].Cells[4].Value.ToString();
                        }
                        catch
                        {
                            frformula = "";
                        }

                        Double frfindex = 0;
                        try
                        {
                            frfindex = Convert.ToInt32(dgv_pntfooter.Rows[i].Cells[5].Value.ToString());
                        }
                        catch
                        {
                            frfindex = 0;
                        }


                        if (frfindex <= 0)
                        {
                            dgvfooterv = dgvfooterv + "findex" + (i + 1) + "=,";
                        }
                        else
                        {
                            dgvfooterv = dgvfooterv + "findex" + (i + 1) + "=" + frfindex + ",";
                        }
                       

                        String frcolumnbold = "";
                        try
                        {
                            frcolumnbold = dgv_pntfooter.Rows[i].Cells[6].Value.ToString();
                        }
                        catch
                        {
                            frcolumnbold = "";
                        }

                        dgvfooterv = dgvfooterv + "fcolumnbold" + (i + 1) + "=" + frcolumnbold + ",";

                        String frrowbold = "";
                        try
                        {
                            frrowbold = dgv_pntfooter.Rows[i].Cells[7].Value.ToString();
                        }
                        catch
                        {
                            frrowbold = "";
                        }

                        dgvfooterv = dgvfooterv + "frowbold" + (i + 1) + "=" + frrowbold + ",";

                        String frcolumnalign = "";
                        try
                        {
                            frcolumnalign = dgv_pntfooter.Rows[i].Cells[8].Value.ToString();
                        }
                        catch
                        {
                            frcolumnalign = "";
                        }

                        dgvfooterv = dgvfooterv + "fcolumnalign" + (i + 1) + "=" + frcolumnalign + ",";

                        String frrowalign = "";
                        try
                        {
                            frrowalign = dgv_pntfooter.Rows[i].Cells[9].Value.ToString();
                        }
                        catch
                        {
                            frrowalign = "";
                        }


                        dgvfooterv = dgvfooterv + "frowalign" + (i + 1) + "=" + frrowalign + ",";


                        String frrowcapcha = "";
                        try
                        {
                            frrowcapcha = dgv_pntfooter.Rows[i].Cells[10].Value.ToString();
                        }
                        catch
                        {
                            frrowcapcha = "";
                        }

                        

                        String frrowsignposneg = "";
                        try
                        {
                            frrowsignposneg = dgv_pntfooter.Rows[i].Cells[11].Value.ToString();
                        }
                        catch
                        {
                            frrowsignposneg = "";
                        }

                        dgvfooterv = dgvfooterv + "fsignposneg" + (i + 1) + "=" + frrowsignposneg + ",";



                        if (frfieldname != "")
                        {
                            frfieldname = String.Concat(frfieldname.Split(','));

                            frfieldname = String.Concat(frfieldname.Split('='));

                            frfieldname = icomon.SettingsForLessGreater(frfieldname, "<", "&lt;");

                            frfieldname = icomon.SettingsForLessGreater(frfieldname, ">", "&gt;");

                            dgvfooterv = dgvfooterv + "ffieldname" + (i + 1) + "=" + frfieldname + ",";
                        }
                        else
                        {
                            dgvfooterv = dgvfooterv + "ffieldname" + (i + 1) + "=,";
                        }

                        if (frrowcapcha != "")
                        {
                            frrowcapcha = String.Concat(frrowcapcha.Split(','));

                            frrowcapcha = String.Concat(frrowcapcha.Split(','));

                            frrowcapcha = icomon.SettingsForLessGreater(frrowcapcha, "<", "&lt;");

                            frrowcapcha = icomon.SettingsForLessGreater(frrowcapcha, ">", "&gt;");

                            frfieldname = frrowcapcha;

                            dgvfooterv = dgvfooterv + "fcapcha" + (i + 1) + "=" + frfieldname + ",";
                        }
                        else
                        {
                            dgvfooterv = dgvfooterv + "fcapcha" + (i + 1) + "=,";
                        }

                        frformula = String.Concat(frformula.Split(','));

                        frformula = String.Concat(frformula.Split('='));

                        dgvfooterv = dgvfooterv + "fformula" + (i + 1) + "=" + frformula + ",";

                        

                        if (btn_newold.Value == true)
                        {

                            if (frfindex > 0)
                            {

                                

                                if (frfieldname == "" && frrowcapcha == "")
                                {
                                    MessageBox.Show("Please enter capcha name", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    return;
                                }

                                
                                if (frformula == "")
                                {
                                    if (frroff == "")
                                    {
                                        

                                        frformula = ValidateFormula(4, frformula, frfdbname);
                                        if (frformula == "-value")
                                        {
                                            return;
                                        }

                                        if (frrowsignposneg == "+")
                                        {
                                            

                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc(CStr(" + frformula + ")," + qu + "&gt;" + qu + "),0)";

                                            


                                        }
                                        else if (frrowsignposneg == "-")
                                        {
                                            

                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc(CStr(" + frformula + ")," + qu + "&lt;" + qu + "),0)";


                                        }
                                        else
                                        {
                                            

                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc1(CStr(" + frformula + ")),0)";
                                        }
                                    }
                                    else
                                    {
                                        if (decimalv == 0)
                                        {
                                            frroff = "";
                                        }
                                        else
                                        {
                                            frroff = decimalv.ToString();
                                        }

                                        
                                        frformula = ValidateFormula(4, frformula, frfdbname);
                                        if (frformula == "-value")
                                        {
                                            return;
                                        }

                                        if (frrowsignposneg == "+")
                                        {
                                            


                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc(CStr(" + frformula + ")," + qu + "&gt;" + qu + "),0)";


                                        }
                                        else if (frrowsignposneg == "-")
                                        {
                                            


                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc(CStr(" + frformula + ")," + qu + "&lt;" + qu + "),0)";


                                        }
                                        else
                                        {
                                            

                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc1(CStr(" + frformula + ")),0)";
                                        }

                                        
                                    }

                                    frformula = @"Code.changeToCurrency3(CStr(" + frformula + ")," + qu + "" + frroff + "" + qu + ")";

                                    
                                }
                                else
                                {
                                    if (frroff == "")
                                    {
                                        

                                        frformula = ValidateFormula(4, frformula, frformula);
                                        if (frformula == "-value")
                                        {
                                            return;
                                        }

                                        if (frrowsignposneg == "+")
                                        {
                                            

                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc(CStr(" + frformula + ")," + qu + "&gt;" + qu + "),0)";
                                        }
                                        else if (frrowsignposneg == "-")
                                        {
                                            

                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc(CStr(" + frformula + ")," + qu + "&lt;" + qu + "),0)";
                                        }
                                        else
                                        {
                                            

                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc1(CStr(" + frformula + ")),0)";
                                        }
                                    }
                                    else
                                    {
                                        if (decimalv == 0)
                                        {
                                            frroff = "";
                                        }
                                        else
                                        {
                                            frroff = decimalv.ToString();
                                        }

                                        frformula = ValidateFormula(4, frformula, frformula);
                                        if (frformula == "-value")
                                        {
                                            return;
                                        }

                                        if (frrowsignposneg == "+")
                                        {
                                            

                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc(CStr(" + frformula + ")," + qu + "&gt;" + qu + "),0)";
                                        }
                                        else if (frrowsignposneg == "-")
                                        {
                                            

                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc(CStr(" + frformula + ")," + qu + "&lt;" + qu + "),0)";
                                        }
                                        else
                                        {
                                            

                                            frformula = "IIf(IsNumeric(" + frformula + "),Code.CheckValeFunc1(CStr(" + frformula + ")),0)";
                                        }

                                        
                                    }

                                    frformula = @"Code.changeToCurrency3(CStr(" + frformula + ")," + qu + "" + frroff + "" + qu + ")";

                                    
                                }

                                

                                DGVPrintRowSettings element = prowsett.FirstOrDefault(l => l.findex == frfindex);

                                if (element != null)
                                {
                                    MessageBox.Show("Please change repeated index", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    dgv_pntfooter.CurrentCell = dgv_pntfooter.Rows[i].Cells[5];

                                    dgv_pntfooter.BeginEdit(true);

                                    return;
                                }
                                else
                                {
                                    prowsett.Add(new DGVPrintRowSettings { fieldname = frfieldname, fdbname = frfdbname, findex = frfindex, fRoff = frroff, fformula = frformula, fcolumnhbold = frcolumnbold, frowhbold = frrowbold, fcolumntalign = frcolumnalign, frowtalign = frrowalign });

                                }

                                
                            }
                        }

                    }

                    chkindex = 0;
                    foreach (var item in prowsett)
                    {
                        chkindex = chkindex + 1;
                        DGVPrintRowSettings element = prowsett.FirstOrDefault(l => l.findex == chkindex);
                        if (element == null)
                        {
                            MessageBox.Show("Please change repeated index", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                        
                    }


                    var printrowset = from s in prowsett
                                       orderby s.findex
                                       select s;


                    int dgvrcount = 0;
                    int count = 0;
                    dgvrcount = Reportset.Count;

                    int k = 1;
                    String tablixrowstart = "";
                    String tablixrowend = "";

                    String tablixcol = "";
                    String tablixrow = "";
                    String tablixempty = "";
                    String tablixtotal = "";

                    
                    String tablixaddrow = "";
                    String tablixaddrowvalues = "";
                    String tablixrowmember = "";

                    String tablixbodycolumn = "";
                    String tablixcolumnheir = "";

                    Double totheight = 0;
                    Double totwidth = 0;

                    int fflaggross = 0;

                    int startindex = 0;
                    int endindex = 0;

            

                    foreach (var item in orderreport1)
                    {
                        count = count + 1;

                        Double height = 0.54483;

                        String width = item.fwidth.ToString();

                        String dbname = item.fdbname.ToString();

                        String fieldname = item.fieldname.ToString();

                        String formula = item.fformula.ToString();

                        String Roff = item.fRoff.ToString();

                        String total = item.ftotal.ToString();

                        String columnhbold = item.fcolumnhbold.ToString();

                        String rowhbold = item.frowhbold.ToString();

                        String columntalign = item.fcolumntalign.ToString();

                        String rowtalign = item.frowtalign.ToString();

                        String findex=item.findex.ToString();

                        String columnstyle = "";
                        if ((columnhbold == "Normal") || (columnhbold == ""))
                        {
                            columnstyle = "<Style />";
                        }
                        else
                        {
                            columnstyle = "<Style><FontWeight>" + columnhbold + "</FontWeight></Style>";
                        }

                        String rowstyle = "";
                        if ((rowhbold == "Normal") || (rowhbold == ""))
                        {
                            rowstyle = "<Style />";
                        }
                        else
                        {
                            rowstyle = "<Style><FontWeight>" + rowhbold + "</FontWeight></Style>";
                        }

                        String columnTextstyle = "";
                        if (columntalign == "")
                        {
                            columnTextstyle = "<Style />";
                        }
                        else
                        {
                            columnTextstyle = "<Style><TextAlign>" + columntalign + "</TextAlign></Style>";
                        }

                        String rowTextstyle = "";
                        if (rowtalign == "")
                        {
                            rowTextstyle = "<Style />";
                        }
                        else
                        {
                            rowTextstyle = "<Style><TextAlign>" + rowtalign + "</TextAlign></Style>";
                        }

                        if (dbname == "fgross")
                        {
                            fflaggross = count;
                        }
                        

                        String colvalue1 = col1;
                        String colvalue2 = col2;
                        String colvalue3 = col3;
                        String colvalue = "";

                        

                        String tabvalue = "";
                        
                        String bordervalue = "";

                        
                        if (fieldname == "")
                        {
                            tabvalue = "<Value />";
                        }
                        else
                        {
                            tabvalue = "<Value>" + fieldname + "</Value>";
                        }

                        bordervalue = @"<Border><Style>Solid</Style></Border>";

                        k = k + 1;

                        String colvalues = icomon.printsettingsTable(colvalue1, colvalue2, colvalue3, columnstyle, columnTextstyle, tabvalue, bordervalue, k);

                        if (colvalues != "")
                        {
                            String tablixcellstart1 = "";
                            String tablixcellend1 = "";
                            if (count == 1)
                            {
                                tablixrowstart = "<TablixRows>";

                                String tablixbodystart = "<TablixBody><TablixColumns>";

                                tablixbodycolumn = tablixbodystart + "<TablixColumn><Width>" + width + "cm</Width></TablixColumn>";

                                totwidth = totwidth + Double.Parse(width);


                                tablixcellstart1 = "<TablixRow><Height>" + height.ToString() + "cm</Height><TablixCells>";

                                totheight = totheight + height;
                            }

                            if ((count != 1))
                            {
                                

                                tablixbodycolumn = tablixbodycolumn + "<TablixColumn><Width>" + width + "cm</Width></TablixColumn>";

                                totwidth = totwidth + Double.Parse(width);
                            }

                            if (count == dgvrcount)
                            {

                                

                                tablixbodycolumn = tablixbodycolumn + "</TablixColumns>";

                                tablixrowend = "</TablixRows></TablixBody>";

                                tablixcellend1 = "</TablixCells></TablixRow>";
                            }


                            tablixcolumnheir = tablixcolumnheir + "<TablixMember />";

                            tablixcol = tablixcol + @"" + tablixcellstart1 + "<TablixCell><CellContents>" + colvalues + "</CellContents></TablixCell>" + tablixcellend1 + "";

                            
                        }
                        else
                        {
                            MessageBox.Show("Failed to Save", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                        

                        tabvalue = "";
                        if (formula == "")
                        {
                            tabvalue = "<Value />";
                        }
                        else
                        {
                            tabvalue = "<Value>" + formula + "</Value>";
                        }


                        bordervalue = @"<Border><Style>Solid</Style></Border><TopBorder><Style>None</Style></TopBorder><BottomBorder><Style>None</Style></BottomBorder>";

                        k = k + 1;

                        String rowvalues = icomon.printsettingsTable(colvalue1, colvalue2, colvalue3, rowstyle, rowTextstyle, tabvalue, bordervalue, k);

                        if (rowvalues != "")
                        {
                            String tablixcellstart2 = "";
                            String tablixcellend2 = "";
                            if (count == 1)
                            {
                                tablixcellstart2 = "<TablixRow><Height>" + height + "cm</Height><TablixCells>";

                                totheight = totheight + height;
                            }

                            if (count == dgvrcount)
                            {
                                tablixcellend2 = "</TablixCells></TablixRow>";
                            }

                            tablixrow =tablixrow+ @"" + tablixcellstart2 + "<TablixCell><CellContents>" + rowvalues + "</CellContents></TablixCell>" + tablixcellend2 + "";

                            
                        }
                        else
                        {
                            MessageBox.Show("Failed to Save", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }


                        bordervalue = @"<Border><Style>Solid</Style></Border><TopBorder><Style>None</Style></TopBorder><BottomBorder><Style>None</Style></BottomBorder>";

                        tabvalue = "";

                        tabvalue = "<Value />";

                        k = k + 1;

                        String emptyvalues = icomon.printsettingsTable(colvalue1, colvalue2, colvalue3, rowstyle, rowTextstyle, tabvalue, bordervalue, k);

                        
                        if (emptyvalues != "")
                        {
                            String tablixcellstart3 = "";
                            String tablixcellend3 = "";
                            if (count == 1)
                            {
                                tablixcellstart3 = "<TablixRow><Height>" + height + "cm</Height><TablixCells>";

                                totheight = totheight + height;
                            }

                            if (count == dgvrcount)
                            {
                                tablixcellend3 = "</TablixCells></TablixRow>";
                            }

                            tablixempty =tablixempty+ @"" + tablixcellstart3 + "<TablixCell><CellContents>" + emptyvalues + "</CellContents></TablixCell>" + tablixcellend3 + "";

                            
                        }
                        else
                        {
                            MessageBox.Show("Failed to Save", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                        bordervalue = @"<Border><Style>Solid</Style></Border>";

                        tabvalue = "";

                        

                        if (findex == "0")
                        {
                            tabvalue = "<Value />";
                        }
                        else if (findex == "1")
                        {
                            if (dgvrcount == 1)
                            {
                               
                                if (total == "")
                                {
                                    tabvalue = "<Value>Total</Value>";
                                }
                                else
                                {
                                    tabvalue = "<Value>Total &amp; " + qu + "   " + qu + " &amp; " + total + "</Value>";
                                }
                            }
                            else
                            {
                                
                                if (total == "")
                                {
                                    tabvalue = "<Value>Total</Value>";
                                }
                                else
                                {
                                    tabvalue = "<Value>Total &amp; " + qu + "   " + qu + " &amp; " + total + "</Value>";
                                }
                                
                            }

                            startindex = int.Parse(findex);

                            endindex = int.Parse(findex);
                        }
                        else
                        {
                            if (total == "")
                            {
                                tabvalue = "<Value />";
                            }
                            else
                            {
                                tabvalue = "<Value>" + total + "</Value>";
                            }

                           
                                endindex = int.Parse(findex);
                            
                        }



                        rowstyle = "<Style><FontWeight>Bold</FontWeight></Style>";

                        if (dgvrcount == 0)
                        {
                            rowTextstyle = "<Style><TextAlign>Center</TextAlign></Style>";
                        }

                        k = k + 1;



                        String totalvalues = icomon.printsettingsTable(colvalue1, colvalue2, colvalue3, rowstyle, rowTextstyle, tabvalue, bordervalue, k);

                        
                        if (totalvalues != "")
                        {
                            String tablixcellstart4 = "";
                            String tablixcellend4 = "";
                            if (count == 1)
                            {
                                tablixcellstart4 = "<TablixRow><Height>" + height + "cm</Height><TablixCells>";

                                totheight = totheight + height;
                            }

                            if (count == dgvrcount)
                            {
                                tablixcellend4 = "</TablixCells></TablixRow>";
                            }

                            tablixtotal =tablixtotal+ @"" + tablixcellstart4 + "<TablixCell><CellContents>" + totalvalues + "</CellContents></TablixCell>" + tablixcellend4 + "";

                            
                        }
                        else
                        {
                            MessageBox.Show("Failed to Save", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                        if (count == dgvrcount)
                        {
                            String qut = @"""";

                           
                                foreach (var rowitem in printrowset)
                                {
                                    String frfieldname = rowitem.fieldname.ToString();

                                    String frfdbname = rowitem.fdbname.ToString();

                                    String frroff = rowitem.fRoff.ToString();

                                    String frformula = rowitem.fformula.ToString();

                                    String frfindex = rowitem.findex.ToString();

                                    String frcolumnbold = rowitem.fcolumnhbold.ToString();


                                    String frrowbold = rowitem.frowhbold.ToString();


                                    String frcolumnalign = rowitem.fcolumntalign.ToString();


                                    String frrowalign = rowitem.frowtalign.ToString();

                                    String frcolumnstyle = "";

                                    if ((frcolumnbold == "Normal") || (frcolumnbold == ""))
                                    {
                                        frcolumnstyle = "<Style />";
                                    }
                                    else
                                    {
                                        frcolumnstyle = "<Style><FontWeight>" + frcolumnbold + "</FontWeight></Style>";
                                    }

                                    String frrowstyle = "";
                                    if ((frrowbold == "Normal") || (frrowbold == ""))
                                    {
                                        frrowstyle = "<Style />";
                                    }
                                    else
                                    {
                                        frrowstyle = "<Style><FontWeight>" + frrowbold + "</FontWeight></Style>";
                                    }

                                    String frcolumnTextstyle = "";
                                    if (frcolumnalign == "")
                                    {
                                        frcolumnTextstyle = "<Style />";
                                    }
                                    else
                                    {
                                        frcolumnTextstyle = "<Style><TextAlign>" + frcolumnalign + "</TextAlign></Style>";
                                    }

                                    String frrowTextstyle = "";
                                    if (frrowalign == "")
                                    {
                                        frrowTextstyle = "<Style />";
                                    }
                                    else
                                    {
                                        frrowTextstyle = "<Style><TextAlign>" + frrowalign + "</TextAlign></Style>";
                                    }

                                    bordervalue = @"<Border><Style>Solid</Style></Border><TopBorder><Style>None</Style></TopBorder><BottomBorder><Style>None</Style></BottomBorder>";

                                    tablixaddrow = "";
                                    int chki = 0;
                                    String tablixcellstart5 = "";
                                    String tablixcellend5 = "";
                                    if ((startindex == 0) && (endindex == 0))
                                    {
                                        break;
                                    }

                                    

                                    foreach (var item2 in orderreport1)
                                    {
                                        String fftindex = item2.findex.ToString();

                                        chki = chki + 1;
                                        if (chki == 1)
                                        {
                                            tablixcellstart5 = "<TablixRow><Height>" + height + "cm</Height><TablixCells>";

                                            totheight = totheight + height;
                                        }
                                        if (chki == dgvrcount)
                                        {
                                            tablixcellend5 = "</TablixCells></TablixRow>";
                                        }

                                        

                                        if (fftindex == "0")
                                        {
                                            tabvalue = "<Value />";
                                        }
                                        else if (fftindex == "1")
                                        {
                                            if (dgvrcount == 1)
                                            {

                                                tabvalue = "<Value>=" + qu + "" + frfieldname + "" + qu + " &amp; " + frformula + "</Value>";
                                            }
                                            else
                                            {
                                                tabvalue = "<Value>" + frfieldname + "</Value>";
                                            }

                                            
                                        }
                                        else
                                        {

                                            if (chki == dgvrcount)
                                            {
                                                

                                                tabvalue = "<Value>=" + frformula + "</Value>";
                                            }
                                            else
                                            {
                                                tabvalue = "<Value />";
                                            }
                                        }


                                        String addcolvalues = "";
                                        String addrowvalues = "";
                                        if (chki == 1)
                                        {
                                            k = k + 1;

                                            addcolvalues = icomon.printsettingsTable(colvalue1, colvalue2, colvalue3, frcolumnstyle, frcolumnTextstyle, tabvalue, bordervalue, k);

                                            

                                            tablixaddrow = tablixaddrow + @"<TablixCell><CellContents>" + addcolvalues + "</CellContents></TablixCell>";
                                        }

                                        else
                                        {
                                            k = k + 1;

                                            addrowvalues = icomon.printsettingsTable(colvalue1, colvalue2, colvalue3, frrowstyle, frrowTextstyle, tabvalue, bordervalue, k);

                                            tablixaddrow = tablixaddrow + @"<TablixCell><CellContents>" + addrowvalues + "</CellContents></TablixCell>";
                                        }
                                        if (chki == dgvrcount)
                                        {
                                            tablixaddrow = @"" + tablixcellstart5 + "" + tablixaddrow + "" + tablixcellend5 + "";

                                            tablixaddrowvalues = tablixaddrowvalues + tablixaddrow;


                                            tablixrowmember = tablixrowmember + "<TablixMember><Visibility><Hidden>=IIf(" + frformula + "=" + qu + "" + qu + ",true,false)</Hidden></Visibility><KeepWithGroup>Before</KeepWithGroup></TablixMember>";
                                        }
                                    }

                                }
                            
                            


                            String rowheir = "<TablixMember><KeepWithGroup>Before</KeepWithGroup></TablixMember>" + tablixrowmember + "<TablixMember><KeepWithGroup>Before</KeepWithGroup></TablixMember>";


                            colvalue = tablixbodycolumn + tablixrowstart + tablixcol + tablixrow + tablixempty + tablixaddrowvalues + tablixtotal + tablixrowend + "<TablixColumnHierarchy><TablixMembers>" + tablixcolumnheir + "</TablixMembers></TablixColumnHierarchy>" + "<TablixRowHierarchy><TablixMembers><TablixMember><KeepWithGroup>After</KeepWithGroup><RepeatOnNewPage>true</RepeatOnNewPage><KeepTogether>true</KeepTogether></TablixMember><TablixMember><Group Name=" + qut + "Details" + qut + " /><TablixMembers><TablixMember /></TablixMembers></TablixMember>" + rowheir + "</TablixMembers></TablixRowHierarchy>";


                            tablix = icomon.printsettings(tablix, colvalue, "</TablixRowHierarchy>", "</TablixRowHierarchy>", "<TablixBody>");

                            String tabheight = "<Height>" + totheight + "cm</Height>";

                            String tabwidth = "<Width>" + totwidth + "cm</Width>";

                            tablix1 = icomon.printsettings(tablix1, tabheight, "</Height>", "</Height>", "<Height>");

                            tablix1 = icomon.printsettings(tablix1, tabwidth, "</Width>", "</Width>", "<Width>");
                        }
                       

                        

                        
                        
                    }

                    

                    String getbodywidth = "";

                    getbodywidth = icomon.PrintRemoveTextboxSettings(s1, "<ReportSection>", "</ReportSection>");

                    getbodywidth = icomon.PrintRemoveSettings(getbodywidth, "<Page>", "</Page>");

                    getbodywidth = icomon.PrintRemoveSettings(getbodywidth, "<Body>", "</Body>");

                    getbodywidth = icomon.PrintRemoveTextboxSettings(getbodywidth, "<Width>", "</Width>");

                    getbodywidth = icomon.PrintFindMMent(getbodywidth, "<Width>", "cm");

                    Double chkbodywidth = 0;
                    try
                    {
                        chkbodywidth = Double.Parse(getbodywidth);
                    }
                    catch
                    {
                        chkbodywidth = 0;
                    }

                    

                    chkbodywidth = chkbodywidth - 0.01;


                    if (chkbodywidth <= 0)
                    {
                        MessageBox.Show("Failed to Save", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
            
                    if (chkbodywidth < totwidth)
                    {
                        MessageBox.Show("Maximum width size is" + chkbodywidth + ".your total width size is " + totwidth + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }

                    if (vtype == 3000)
                    {
                        if (totwidth > 18.98464)
                        {
                            MessageBox.Show("Maximum width size is" + chkbodywidth + ".your total width size is " + totwidth + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                    }
                    else
                    {
                        if (totwidth > 18.96462)
                        {
                            MessageBox.Show("Maximum width size is" + chkbodywidth + ".your total width size is " + totwidth + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                    }
                    

                    
                    Double tablixtop = 0;
                    Double rectAmttop = 0;

                    Double bodyheights = 0;

                    if (btn_newold.Value == true)
                    {
                        

                        String tablixoldtop = icomon.PrintRemoveTextboxSettings(tablix1, "<Top>", "</Top>");

                        tablixoldtop = icomon.PrintFindMMent(tablixoldtop, "<Top>", "cm");
                      
                        if (rbtn_header.Checked == true)
                        {
                            tablixtop = Double.Parse(tablixoldtop);

                            rectAmttop = totheight + 0.08055;

                            
                            fheaderv = 0;
                            
                        }
                        else if (rbtn_body.Checked == true)
                        {
                            tablixtop = Double.Parse(headerheight);

                            rectAmttop = tablixtop + totheight + 0.08055;

                            fheaderv = 1;

                            headerheight = "0";
                        }
                    }
                    else
                    {
                        String tablixoldheight = icomon.PrintRemoveTextboxSettings(tablix1, "<Height>", "</Height>");

                        tablixoldheight = icomon.PrintFindMMent(tablixoldheight, "<Height>", "cm");

                        String tablixoldtop = icomon.PrintRemoveTextboxSettings(tablix1, "<Top>", "</Top>");

                        tablixoldtop = icomon.PrintFindMMent(tablixoldtop, "<Top>", "cm");

                        if (rbtn_header.Checked==true)
                        {
                            tablixtop = Double.Parse(tablixoldtop);

                            rectAmttop = Double.Parse(tablixoldheight) + 0.08055;

                            fheaderv = 0;
                            
                        }
                        else if (rbtn_body.Checked == true)
                        {
                            tablixtop = Double.Parse(headerheight);

                            rectAmttop = tablixtop + Double.Parse(tablixoldheight) + 0.08055;

                            fheaderv = 1;

                            headerheight = "0";
                        }
                    }
                    


                    String toptablix = "<Top>" + tablixtop.ToString() + "cm</Top>";

                    tablix1 = icomon.printsettings(tablix1, toptablix, "</Top>", "</Top>", "<Top>");

                    ttablix = tablix + tablix1;


                    //AmtRect

                    String Amtrect = icomon.PrintRemoveTextboxSettings(bodyvalue, "<Rectangle Name=" + qu + "Amtrect" + qu + ">", "</Rectangle>");

                    bodyvalue = icomon.PrintRemoveSettings(bodyvalue, "<Rectangle Name=" + qu + "Amtrect" + qu + ">", "</Rectangle>");


                    String Amtrectangel = icomon.PrintRemoveTextboxSettings(Amtrect, "<Rectangle Name=" + qu + "Amtrect" + qu + ">", "</ReportItems>");

                    String Amtrectangel1 = icomon.PrintSettingsLastValuesGet(Amtrect, "</ReportItems>");

                    if (btn_newold.Value == true)
                    {
                        String txtamt = icomon.PrintRemoveTextboxSettings(Amtrectangel, "<Textbox Name=" + qu + "txt_amtbox" + qu + ">", "</Textbox>");

                        Amtrectangel = icomon.PrintRemoveSettings(Amtrectangel, "<Textbox Name=" + qu + "txt_amtbox" + qu + ">", "</Textbox>");

                        String txtamtvalue = "";
                        if (grosstotalformula == "")
                        {

                            txtamtvalue = "<Value />";
                        }
                        else
                        {

                            txtamtvalue = "<Value>" + grosstotalformula + "</Value>";
                        }

                        txtamt = icomon.printsettings(txtamt, txtamtvalue, "</Value>", "</Value>", "<Value>");

                        Amtrectangel = icomon.printInsertsettings(Amtrectangel, txtamt, "<ReportItems>");
                    }


                    String toprect = "<Top>" + rectAmttop.ToString() + "cm</Top>";

                    Amtrectangel1 = icomon.printsettings(Amtrectangel1, toprect, "</Top>", "</Top>", "<Top>");

                    Amtrect = Amtrectangel + Amtrectangel1;

                    //AmtRect comple

                    Double hsnrecttop = 0;

                    Double signrecttop = 0;

                    String hsnrectangle = "";
                   
                    if (rbtn_hsnyes.Checked == true)
                    {
                        String Amtrectang = icomon.PrintRemoveTextboxSettings(Amtrectangel1, "<Height>", "</Height>");

                        Amtrectang = icomon.PrintFindMMent(Amtrectang, "<Height>", "cm");

                        hsnrecttop = rectAmttop + Double.Parse(Amtrectang) + 0.04763;


                        //hsn

                        hsnrectangle = icomon.PrintRemoveTextboxSettings(bodyvalue, "<Rectangle Name=" + qu + "hsnrect" + qu + ">", "</Rectangle>");

                        bodyvalue = icomon.PrintRemoveSettings(bodyvalue, "<Rectangle Name=" + qu + "hsnrect" + qu + ">", "</Rectangle>");


                        String hsnrect = icomon.PrintRemoveTextboxSettings(hsnrectangle, "<Rectangle Name=" + qu + "hsnrect" + qu + ">", "</ReportItems>");

                        String hsnrect1 = icomon.PrintSettingsLastValuesGet(hsnrectangle, "</ReportItems>");

                        

                        hsnrect1 = icomon.PrintSettVisibility(hsnrect1, 1, "</Rectangle>");

                        String hsntop = "<Top>" + hsnrecttop.ToString() + "cm</Top>";

                        hsnrect1 = icomon.printsettings(hsnrect1, hsntop, "</Top>", "</Top>", "<Top>");

                        hsnrectangle = hsnrect + hsnrect1;

                        String hsnrectang = icomon.PrintRemoveTextboxSettings(hsnrect1, "<Height>", "</Height>");

                       hsnrectang = icomon.PrintFindMMent(hsnrectang, "<Height>", "cm");

                       if (vtype == 3000)
                       {
                           signrecttop = hsnrecttop + Double.Parse(hsnrectang) + 0.00003;
                       }
                       else
                       {
                           signrecttop = hsnrecttop + Double.Parse(hsnrectang) + 0.03527;
                       }

                       

                       fhsnv = 1;

                       //hsn comple
                    }
                    else if (rbtn_hsnno.Checked == true)
                    {
                        String Amtrectang = icomon.PrintRemoveTextboxSettings(Amtrectangel1, "<Height>", "</Height>");

                        Amtrectang = icomon.PrintFindMMent(Amtrectang, "<Height>", "cm");

                        signrecttop = rectAmttop + Double.Parse(Amtrectang) + 0.04763;

                        hsnrectangle = icomon.PrintRemoveTextboxSettings(bodyvalue, "<Rectangle Name=" + qu + "hsnrect" + qu + ">", "</Rectangle>");

                        bodyvalue = icomon.PrintRemoveSettings(bodyvalue, "<Rectangle Name=" + qu + "hsnrect" + qu + ">", "</Rectangle>");

                        String hsnrect = icomon.PrintRemoveTextboxSettings(hsnrectangle, "<Rectangle Name=" + qu + "hsnrect" + qu + ">", "</ReportItems>");

                        String hsnrect1 = icomon.PrintSettingsLastValuesGet(hsnrectangle, "</ReportItems>");


                        hsnrect1 = icomon.PrintSettVisibility(hsnrect1, 0, "</Rectangle>");

                        hsnrectangle = hsnrect + hsnrect1;

                        fhsnv = 0;
                    }



                    String signrectangle = icomon.PrintRemoveTextboxSettings(bodyvalue, "<Rectangle Name=" + qu + "signrect" + qu + ">", "</Rectangle>");

                    bodyvalue = icomon.PrintRemoveSettings(bodyvalue, "<Rectangle Name=" + qu + "signrect" + qu + ">", "</Rectangle>");


                    String signrect = icomon.PrintRemoveTextboxSettings(signrectangle, "<Rectangle Name=" + qu + "signrect" + qu + ">", "</ReportItems>");

            //28092023 //sign rectangle work


                    String bankdetails = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "lbl_bankdetails" + qu + ">", "</Textbox>");

                    String lblcompaccname = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "lbl_account_name" + qu + ">", "</Textbox>");

                    String txtcompaccname = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "txt_accountname" + qu + ">", "</Textbox>");

                    String lblaccno = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "lbl_acc_no" + qu + ">", "</Textbox>");

                    String txtaccno = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "txt_acc_no" + qu + ">", "</Textbox>");

                    String lblifsccode = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "lbl_ifsccode" + qu + ">", "</Textbox>");

                    String txtifsccode = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "txt_ifsccode" + qu + ">", "</Textbox>");

                    String lblbankname = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "lbl_bank_name" + qu + ">", "</Textbox>");

                    String txtbankname = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "txt_bank_name" + qu + ">", "</Textbox>");

                    String lblbankbranch = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "lbl_bank_branch" + qu + ">", "</Textbox>");

                    String txtbankbranch = icomon.PrintRemoveTextboxSettings(signrect, "<Textbox Name=" + qu + "txt_bank_branch" + qu + ">", "</Textbox>");

                    String lbankline = icomon.PrintRemoveTextboxSettings(signrect, "<Line Name=" + qu + "l_bank_line" + qu + ">", "</Line>");

                    


                    //remove textbox from sign rect
                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "lbl_bankdetails" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "lbl_account_name" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "txt_accountname" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "lbl_acc_no" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "txt_acc_no" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "lbl_ifsccode" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "txt_ifsccode" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "lbl_bank_name" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "txt_bank_name" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "lbl_bank_branch" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Textbox Name=" + qu + "txt_bank_branch" + qu + ">", "</Textbox>");

                    signrect = icomon.PrintRemoveSettings(signrect, "<Line Name=" + qu + "l_bank_line" + qu + ">", "</Line>");

                    

                    //remove textbox from sign rect

                    if (rbtn_bank_no.Checked == true)
                    {
                       
                        //visibility
                        bankdetails = icomon.PrintSettVisibility(bankdetails, 0, "</Textbox>");

                        lblcompaccname = icomon.PrintSettVisibility(lblcompaccname, 0, "</Textbox>");

                        txtcompaccname = icomon.PrintSettVisibility(txtcompaccname, 0, "</Textbox>");

                        lblaccno = icomon.PrintSettVisibility(lblaccno, 0, "</Textbox>");

                        txtaccno = icomon.PrintSettVisibility(txtaccno, 0, "</Textbox>");

                        lblifsccode = icomon.PrintSettVisibility(lblifsccode, 0, "</Textbox>");

                        txtifsccode = icomon.PrintSettVisibility(txtifsccode, 0, "</Textbox>");

                        lblbankname = icomon.PrintSettVisibility(lblbankname, 0, "</Textbox>");

                        txtbankname = icomon.PrintSettVisibility(txtbankname, 0, "</Textbox>");

                        lblbankbranch = icomon.PrintSettVisibility(lblbankbranch, 0, "</Textbox>");

                        txtbankbranch = icomon.PrintSettVisibility(txtbankbranch, 0, "</Textbox>");

                        lbankline = icomon.PrintSettVisibility(lbankline, 0, "</Line>");
                    }
                    else
                    {
                        //visibility
                        bankdetails = icomon.PrintSettVisibility(bankdetails, 1, "</Textbox>");

                        lblcompaccname = icomon.PrintSettVisibility(lblcompaccname, 1, "</Textbox>");

                        txtcompaccname = icomon.PrintSettVisibility(txtcompaccname, 1, "</Textbox>");

                        lblaccno = icomon.PrintSettVisibility(lblaccno, 1, "</Textbox>");

                        txtaccno = icomon.PrintSettVisibility(txtaccno, 1, "</Textbox>");

                        lblifsccode = icomon.PrintSettVisibility(lblifsccode, 1, "</Textbox>");

                        txtifsccode = icomon.PrintSettVisibility(txtifsccode, 1, "</Textbox>");

                        lblbankname = icomon.PrintSettVisibility(lblbankname, 1, "</Textbox>");

                        txtbankname = icomon.PrintSettVisibility(txtbankname, 1, "</Textbox>");

                        lblbankbranch = icomon.PrintSettVisibility(lblbankbranch, 1, "</Textbox>");

                        txtbankbranch = icomon.PrintSettVisibility(txtbankbranch, 1, "</Textbox>");

                        lbankline = icomon.PrintSettVisibility(lbankline, 1, "</Line>");
                    }

                    String srectangle = bankdetails + lblcompaccname + txtcompaccname + lblaccno + txtaccno + lblifsccode + txtifsccode + lblbankname + txtbankname + lblbankbranch + txtbankbranch + lbankline;

                    signrect = icomon.printInsertsettings(signrect, srectangle, "<ReportItems>");
            

                    String signrect1 = icomon.PrintSettingsLastValuesGet(signrectangle, "</ReportItems>");



                    String signtop = "<Top>" + signrecttop.ToString() + "cm</Top>";

                    signrect1 = icomon.printsettings(signrect1, signtop, "</Top>", "</Top>", "<Top>");


                    signrectangle = signrect + signrect1;

                    //sign comple

                    String signrectang = icomon.PrintRemoveTextboxSettings(signrect1, "<Height>", "</Height>");

                    signrectang = icomon.PrintFindMMent(signrectang, "<Height>", "cm");

                    bodyheights = Double.Parse(signrectang) + signrecttop;

                    
                    Double hheights = 0;
                    try
                    {
                        hheights = Double.Parse(headerheight);
                    }
                    catch
                    {
                        hheights = 0;
                    }

                    Double pagetoth = hheights + bodyheights;

                    if (pagetoth > 28.2)
                    {
                        

                        s1 = icomon.printsettings(s1, "<PageHeight>" + pagetoth + "cm</PageHeight>", "</PageHeight>", "</PageHeight>", "<PageHeight>");
                    }
            

                    String bodyheight = "<Height>" + bodyheights + "cm</Height>";

                    bodyvalue = icomon.printsettings(bodyvalue, bodyheight, "</Height>", "</Height>", "<Height>");


                    String headervalue = header + ttablix + Amtrect + signrectangle + hsnrectangle;

                    bodyvalue = icomon.printInsertsettings(bodyvalue, headervalue, "<ReportItems>");

                    

                    s1 = icomon.PrintRemoveSettings(s1, "<Body>", "</Body>");//remove body

                    s1 = icomon.printInsertsettings(s1, bodyvalue, "<ReportSection>");//insert body


                    if (masid == 0)
                    {
                        foverallv = s1;

                        int save = ipsett.InsertPrintSettings(vtype, filename, fheaderv, fshiptov, fcomplogov, fnamev, fhnamev, fhsnv, dgvcustom, dgvbodyv, dgvbodyvcnt, dgvfooterv, dgvfootervcnt, fbodyv, fpagev, foverallv, 2, btnnoflg, lbldocname, docformulatxt, setdef, foovnodate, active, filename+".xml");

                        if (save > 0)
                        {
                            mfrm.StartPosition = FormStartPosition.CenterScreen;
                            mfrm.ShowDialog();

                            return;
                        }
                        else
                        {
                            MessageBox.Show("Save Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                        
                    }
                    else
                    {
                        foverallv = s1;

                        bool save = ipsett.UpdatePrintSettings(masid, vtype, filename, fheaderv, fshiptov, fcomplogov, fnamev, fhnamev, fhsnv, dgvcustom, dgvbodyv, dgvbodyvcnt, dgvfooterv, dgvfootervcnt, fbodyv, fpagev, foverallv, 2, btnnoflg, lbldocname, docformulatxt, setdef, foovnodate, active, filename + ".xml");

                        if (save == true)
                        {
                            mfrmu.StartPosition = FormStartPosition.CenterScreen;
                            mfrmu.ShowDialog();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Update Failed", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                        
                    }

            
                
        }


        public int LoadedFormula(String ffdbname)
        {
            int flg = 0;
            try
            {

                if ((ffdbname == "fqty") || (ffdbname == "frate") || (ffdbname == "fgross") || (ffdbname == "fdisper") || (ffdbname == "fdisval") || (ffdbname == "fdisvalueper") || (ffdbname == "fdisvalueval") || (ffdbname == "fpackingper") || (ffdbname == "fpackingval") || (ffdbname == "ffreightper") || (ffdbname == "ffrieightval"))
                {

                    flg = 1;

                }

                if ((ffdbname == "ftaxableper") || (ffdbname == "ftaxableval") || (ffdbname == "fcgstper") || (ffdbname == "fcgstval") || (ffdbname == "fsgstper") || (ffdbname == "fsgstval") || (ffdbname == "figstper") || (ffdbname == "figstval") || (ffdbname == "fcessper") || (ffdbname == "fcessval") || (ffdbname == "fmrp"))
                {

                    flg = 1;

                }

                else
                {

                    String fbeforetaxper = icomon.SettingValueForFieldType("fbeforetaxper", ffdbname);
                    if (fbeforetaxper != "")
                    {

                        flg = 1;

                    }

                    String fbeforetaxval = icomon.SettingValueForFieldType("fbeforetaxval", ffdbname);
                    if (fbeforetaxval != "")
                    {

                        flg = 1;

                    }

                    String ftaxper = icomon.SettingValueForFieldType("ftaxper", ffdbname);
                    if (ftaxper != "")
                    {

                        flg = 1;

                    }

                    String ftaxval = icomon.SettingValueForFieldType("ftaxval", ffdbname);
                    if (ftaxval != "")
                    {

                        flg = 1;

                    }

                    String faftertaxper = icomon.SettingValueForFieldType("faftertaxper", ffdbname);
                    if (faftertaxper != "")
                    {

                        flg = 1;

                    }

                    String faftertaxval = icomon.SettingValueForFieldType("faftertaxval", ffdbname);
                    if (faftertaxval != "")
                    {

                        flg = 1;

                    }

                    String fextra = icomon.SettingValueForFieldType("fextra", ffdbname);
                    if (fextra != "")
                    {

                        flg = 2;


                    }


                    String fscreenper = icomon.SettingValueForFieldType("fscreenper", ffdbname);
                    if (fscreenper != "")
                    {

                        flg = 3;


                    }

                    String fscreenpervalue = icomon.SettingValueForFieldType("fscreenvalue", ffdbname);//fscreenpervalue
                    if (fscreenpervalue != "")
                    {

                        flg = 3;

                    }

                }

                return flg;
            }
            catch
            {
                return 0;
            }
        }


       
        
        private void btn_addrow_Click(object sender, EventArgs e)
        {
           
        }

       
        private void pnl_body_MouseDown(object sender, MouseEventArgs e)
        {
            
        }

        private void pnl_body_MouseUp(object sender, MouseEventArgs e)
        {
            

          
        }

        private void pnl_body_MouseMove(object sender, MouseEventArgs e)
        {
            
            
        }


        private void pnl_body_MouseClick(object sender, MouseEventArgs e)
        {
            
            

        }


        

        
        
        private void button1testing_Click(object sender, EventArgs e)
        {
            

        }

      
        

        private void button1save_Click(object sender, EventArgs e)
        {
            
        }
        
        
        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            

        }

        private void btn_newold_OnValueChange(object sender, EventArgs e)
        {
            if (btn_newold.Value == true)
            {
                dgv_rbody.Enabled = true;
                dgv_pntfooter.Enabled = true;
            }
            else if (btn_newold.Value == false)
            {
                dgv_rbody.Enabled = false;
                dgv_pntfooter.Enabled = false;
            }
        }

        private void dgv_rbody_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void cmb_vouchertype_Leave(object sender, EventArgs e)
        {

            
        }


        public void loaddgv(int vtype)
        {
            

            String filename = "";

            filename = cmb_filename.Text.Trim();

            DataTable gt = new DataTable();

            gt = ipsett.GetPrintSettingsValues(filename, vtype);

            int chk = gt.Rows.Count;

            
            int fmasid = 0;
            try
            {
                fmasid = int.Parse(gt.Rows[0]["fmasterid"].ToString());
            }
            catch
            {
                fmasid = 0;
            }

            if (fmasid <= 0)
            {
                txt_mid.Text = "";
            }
            else
            {
                txt_mid.Text = fmasid.ToString();
            }

            int fheader = 0;
            try
            {
                fheader = int.Parse(gt.Rows[0]["fheader"].ToString());
            }
            catch
            {
                fheader = 0;
            }

            if (fheader == 0)
            {
                rbtn_header.Checked = true;
            }
            else
            {
                rbtn_body.Checked = true;
            }

            int fshipto = 0;
            try
            {
                fshipto = int.Parse(gt.Rows[0]["fshipto"].ToString());
            }
            catch
            {
                fshipto = 0;
            }

            if (fshipto == 0)
            {
                rbtn_no.Checked = true;
            }
            else
            {
                rbtn_yes.Checked = true;
            }

            int fcomplogo = 0;
            try
            {
                fcomplogo = int.Parse(gt.Rows[0]["fcomplogo"].ToString());
            }
            catch
            {
                fcomplogo = 0;
            }

            if (fcomplogo == 0)
            {
                rbtn_imgno.Checked = true;
            }
            else
            {
                rbtn_imgyes.Checked = true;
            }

            int fname = 0;
            try
            {
                fname = int.Parse(gt.Rows[0]["fname"].ToString());
            }
            catch
            {
                fname = 0;
            }

            String fhname = "";
            try
            {
                fhname = gt.Rows[0]["fhname"].ToString();
            }
            catch
            {
                fhname = "";
            }

            if (fname == 0)
            {
                txt_heading.Text = "";

                rbtn_phdno.Checked = true;
            }
            else
            {
                txt_heading.Text = fhname;

                rbtn_phdyes.Checked = true;
            }


            int fhsn = 0;
            try
            {
                fhsn = int.Parse(gt.Rows[0]["fhsn"].ToString());
            }
            catch
            {
                fhsn = 0;
            }

            if (fhsn == 0)
            {
                rbtn_hsnno.Checked = true;
            }
            else
            {
                rbtn_hsnyes.Checked = true;
            }

            int btnnoflg = 0;
            try
            {
                btnnoflg = int.Parse(gt.Rows[0]["fflg1"].ToString());
            }
            catch
            {
                btnnoflg = 0;
            }

            if (btnnoflg == 0)
            {
                btn_newold.Value = false;
            }
            else
            {
                btn_newold.Value = true;
            }


            String docname = "";
            try
            {
                docname = gt.Rows[0]["fdocname"].ToString();
            }
            catch
            {
                docname = "";
            }

            txt_docno.Text = docname;

            String docformula = "";
            try
            {
                docformula = gt.Rows[0]["fdocformula"].ToString();
            }
            catch
            {
                docformula = "";
            }

            txt_docnoformula.Text = docformula;


            int sdef = 0;
            try
            {
                sdef = int.Parse(gt.Rows[0]["fsdef"].ToString());
            }
            catch
            {
                sdef = 0;
            }

            if (sdef == 0)
            {
                chk_defaultset.Checked = false;
            }
            else
            {
                chk_defaultset.Checked = true;
            }

            int footervd = 0;
            try
            {
                footervd = int.Parse(gt.Rows[0]["ffootervd"].ToString());
            }
            catch
            {
                footervd = 0;
            }

            if (footervd == 0)
            {
                rbtn_footvdno.Checked = true;
            }
            else
            {
                rbtn_footvdyes.Checked = true;
            }

            
            int active = 0;
            try
            {
                active = int.Parse(gt.Rows[0]["factive"].ToString());
            }
            catch
            {
                active = 0;
            }

            if (active == 0)
            {
                chk_active.Checked = false;
            }
            else
            {
                chk_active.Checked = true;
            }
            

            String fdgvcustom = "";
            try
            {
                fdgvcustom = gt.Rows[0]["fdgvcustom"].ToString();
            }
            catch
            {
                fdgvcustom = "";
            }

            if (fdgvcustom == "")
            {
                try
                {
                    dgv_custom.Rows.Clear();

                    for (int i = 0; i <= 29; i++)
                    {

                        var row = new DataGridViewRow();

                        dgv_custom.Rows.Add(row);


                        dgv_custom.Rows[i].Cells[0].Value = (i + 1).ToString();
                        dgv_custom.Rows[i].Cells[1].Value = "fcustom" + (i + 1) + "";
                        String colname = icomon.GetTransactionCustomField("fcustom" + (i + 1) + "Text", transaction_salesinvoicesettings, vtype);
                        dgv_custom.Rows[i].Cells[2].Value = colname;

                        dgv_custom.Rows[i].Cells[3].Value = "";

                        dgv_custom.Rows[i].Cells[4].Value = "";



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
                    dgv_custom.Rows.Clear();
                    for (int i = 0; i <= 29; i++)
                    {



                        String field = "";
                        String fieldname = "";
                        String capcha = "";
                        String index = "";

                        fieldname = icomon.Settingvalue(fdgvcustom, "fieldname" + (i + 1) + "=");

                        capcha = icomon.Settingvalue(fdgvcustom, "capcha" + (i + 1) + "=");

                        index = icomon.Settingvalue(fdgvcustom, "index" + (i + 1) + "=");

                        var row = new DataGridViewRow();

                        dgv_custom.Rows.Add(row);

                        dgv_custom.Rows[i].Cells[0].Value = (i + 1).ToString();

                        dgv_custom.Rows[i].Cells[1].Value = "fcustom" + (i + 1) + "";

                        if (fieldname == "")
                        {
                            String colname = icomon.GetTransactionCustomField("fcustom" + (i + 1) + "Text", transaction_salesinvoicesettings, vtype);
                            dgv_custom.Rows[i].Cells[2].Value = colname;
                        }
                        else
                        {
                            dgv_custom.Rows[i].Cells[2].Value = fieldname;
                        }
                        

                        dgv_custom.Rows[i].Cells[3].Value = capcha;

                        dgv_custom.Rows[i].Cells[4].Value = index;


                    }
                }
                catch
                {

                }
            }


            String fdgvbody = "";
            try
            {
                fdgvbody = gt.Rows[0]["fdgvbody"].ToString();
            }
            catch
            {
                fdgvbody = "";
            }

            int fdgvbodycnt = 0;
            try
            {
                fdgvbodycnt = int.Parse(gt.Rows[0]["fdgvbodycnt"].ToString());
            }
            catch
            {
                fdgvbodycnt = 0;
            }

            String fdgvfooter = "";
            try
            {
                fdgvfooter = gt.Rows[0]["fdgvfooter"].ToString();
            }
            catch
            {
                fdgvfooter = "";
            }

            int fdgvfootercnt = 0;
            try
            {
                fdgvfootercnt = int.Parse(gt.Rows[0]["fdgvfootercnt"].ToString());
            }
            catch
            {
                fdgvfootercnt = 0;
            }

            List<String> bodylist = new List<string>();

            List<String> screenflist = new List<string>();

            DataTable dts = icomon.GetPrintDetails();

            int cofcolumn = -1;
            try
            {
                cofcolumn = dts.Columns.Count - 1;
            }
            catch
            {
                cofcolumn = -1;
            }

            if (cofcolumn >= 0)
            {
                for (int i = 0; i <= 14; i++)
                {
                    string extra = "";

                    extra = "fextra" + (i + 1);

                    dts.Columns.Add(extra);

                }
            }

            if (fdgvbody == "")
            {
                fdgvfooter = "";

                dgv_rbody.Rows.Clear();

                dgv_pntfooter.Rows.Clear();

                String ffieldname = "";
                String ffdbname = "";

                String froff = "";

                String fformula = "";
                String ffindex = "";
                String ffwidth = "";
                String fftotal = "";
                String ffcolumnbold = "";
                String ffrowbold = "";
                String ffcolumnalign = "";
                String ffrowalign = "";
                String ffcheck = "";
                String ffcapcha = "";
                String fftotfmula = "";
                String ffsignposneg = "";

                int foorow = 0;

                String dgvcnt = icomon.GetString(transaction_salesinvoicesettings, vtype, "fdgvcount");
                String accst = icomon.GetString(transaction_salesinvoicesettings, vtype, "fdgvsettings");

                int cnt = 0;
                try
                {
                    cnt = int.Parse(dgvcnt);
                    
                }
                catch
                {
                    cnt = -1;
                }

                int cflag = 0;
                

                int colncnt = 0;
                int colfoocnt = 0;
                foreach (DataColumn coln in dts.Columns)
                {
                    int clmflag = 0;
                    String colns = "";
                    try
                    {
                        colns = coln.ColumnName;
                    }
                    catch
                    {
                        colns = "";
                    }

                    clmflag = LoadedFormula(colns);

                    //manual add sno
                    if (colncnt == 0)
                    {
                        var row = new DataGridViewRow();

                        dgv_rbody.Rows.Add(row);

                        dgv_rbody.Rows[colncnt].Cells[1].Value = "SNo";

                        dgv_rbody.Rows[colncnt].Cells[2].Value = "SNo";

                        dgv_rbody.Rows[colncnt].Cells[3].ReadOnly = true;//decimal

                        dgv_rbody.Rows[colncnt].Cells[4].ReadOnly = true;

                        dgv_rbody.Rows[colncnt].Cells[7].ReadOnly = true;

                        dgv_rbody.Rows[colncnt].Cells[7].Value = "No";

                        dgv_rbody.Rows[colncnt].Cells[8].Value = "Bold";

                        dgv_rbody.Rows[colncnt].Cells[9].Value = "Normal";

                        dgv_rbody.Rows[colncnt].Cells[10].Value = "Left";

                        dgv_rbody.Rows[colncnt].Cells[11].Value = "Left";

                        dgv_rbody.Rows[colncnt].Cells[12].Value = "Normal";

                        dgv_rbody.Rows[colncnt].Cells[14].ReadOnly = true;

                        dgv_rbody.Rows[colncnt].Cells[15].ReadOnly = true;

                        dgv_rbody.Rows[colncnt].Cells[15].Value = "No";

                        colncnt = colncnt + 1;
                    }
                    //manual add sno

                    if ((colns == "fbid") || (colns == "ffinid") || (colns == "fvchindex"))
                    {
                        continue;
                    }
                    
                    if (clmflag == 1)
                    {
                        var row = new DataGridViewRow();

                        dgv_rbody.Rows.Add(row);

                        
                    }
                    else if (clmflag == 0)
                    {
                        var row = new DataGridViewRow();

                        dgv_rbody.Rows.Add(row);
                    }
                    else if (clmflag == 2)
                    {
                        var row = new DataGridViewRow();

                        dgv_rbody.Rows.Add(row);
                    }

                    //body
                    if (clmflag == 0 || clmflag == 1 || clmflag == 2)
                    {
                       

                        dgv_rbody.Rows[colncnt].Cells[1].Value = colns;

                        dgv_rbody.Rows[colncnt].Cells[2].Value = colns;

                        dgv_rbody.Rows[colncnt].Cells[3].ReadOnly = true;//decimal

                        dgv_rbody.Rows[colncnt].Cells[4].ReadOnly = true;

                        dgv_rbody.Rows[colncnt].Cells[7].ReadOnly = true;

                        dgv_rbody.Rows[colncnt].Cells[7].Value = "No";

                        dgv_rbody.Rows[colncnt].Cells[8].Value = "Bold";

                        dgv_rbody.Rows[colncnt].Cells[9].Value = "Normal";

                        dgv_rbody.Rows[colncnt].Cells[10].Value = "Left";

                        dgv_rbody.Rows[colncnt].Cells[11].Value = "Left";

                        dgv_rbody.Rows[colncnt].Cells[12].Value = "Normal";

                        dgv_rbody.Rows[colncnt].Cells[14].ReadOnly = true;

                        dgv_rbody.Rows[colncnt].Cells[15].ReadOnly = true;

                        dgv_rbody.Rows[colncnt].Cells[15].Value = "No";

                        if (clmflag == 1)
                        {
                            dgv_rbody.Rows[colncnt].Cells[4].ReadOnly = false;

                            dgv_rbody.Rows[colncnt].Cells[7].ReadOnly = false;

                            dgv_rbody.Rows[colncnt].Cells[15].ReadOnly = false;

                            dgv_rbody.Rows[colncnt].Cells[10].Value = "Center";

                            

                            dgv_rbody.Rows[colncnt].Cells[3].ReadOnly = false;//decimal

                            if (colns == "fgross")
                            {
                                dgv_rbody.Rows[colncnt].Cells[11].Value = "Right";

                                dgv_rbody.Rows[colncnt].Cells[14].ReadOnly = false;
                            }
                            else
                            {
                                dgv_rbody.Rows[colncnt].Cells[11].Value = "Center";
                            }
                        }

                        colncnt = colncnt + 1;
                    }


                    //footer

                    
                        if (clmflag == 1 || clmflag == 3)
                        {
                            var row = new DataGridViewRow();

                            dgv_pntfooter.Rows.Add(row);

                            dgv_pntfooter.Rows[colfoocnt].Cells[1].Value = colns;  //footer

                            dgv_pntfooter.Rows[colfoocnt].Cells[2].Value = colns;

                            dgv_pntfooter.Rows[colfoocnt].Cells[3].Value = "";

                            dgv_pntfooter.Rows[colfoocnt].Cells[4].Value = "";

                            dgv_pntfooter.Rows[colfoocnt].Cells[5].Value = "";

                            dgv_pntfooter.Rows[colfoocnt].Cells[6].Value = "Bold";

                            dgv_pntfooter.Rows[colfoocnt].Cells[7].Value = "Bold";

                            dgv_pntfooter.Rows[colfoocnt].Cells[8].Value = "Center";

                            dgv_pntfooter.Rows[colfoocnt].Cells[9].Value = "Center";

                            dgv_pntfooter.Rows[colfoocnt].Cells[10].Value = "";

                            dgv_pntfooter.Rows[colfoocnt].Cells[11].Value = "No";

                            colfoocnt = colfoocnt + 1;
                        }
                    
                    
                }
                
                
            }
            else
            {
                int fooflag = 0;
                dgv_rbody.Rows.Clear();

                String ffieldname = "";
                String ffdbname = "";

                String froff = "";

                String fformula = "";
                String ffindex = "";
                String ffwidth = "";
                String fftotal = "";
                String ffcolumnbold = "";
                String ffrowbold = "";
                String ffcolumnalign = "";
                String ffrowalign = "";
                String ffcheck = "";
                String ffcapcha = "";
                String fftotfmula = "";
                String ffsignposneg = "";

                int foorow = 0;

                for (int i = 0; i < fdgvbodycnt; i++)
                {
                    try
                    {
                        var row = new DataGridViewRow();

                        dgv_rbody.Rows.Add(row);            //dgv body

                        ffieldname = "";
                        ffdbname = "";
                        froff = "";
                        fformula = "";
                        ffindex = "";
                        ffwidth = "";
                        fftotal = "";
                        ffcolumnbold = "";
                        ffrowbold = "";
                        ffcolumnalign = "";
                        ffrowalign = "";
                        ffcheck = "";
                        ffcapcha = "";
                        fftotfmula = "";
                        ffsignposneg = "";

                        ffieldname = icomon.Settingvalue(fdgvbody, "ffieldname" + (i + 1) + "=");

                        ffdbname = icomon.Settingvalue(fdgvbody, "ffdbname" + (i + 1) + "=");

                        bodylist.Add(ffdbname);

                        froff = icomon.Settingvalue(fdgvbody, "froff" + (i + 1) + "=");

                        fformula = icomon.Settingvalue(fdgvbody, "fformula" + (i + 1) + "=");

                        ffindex = icomon.Settingvalue(fdgvbody, "ffindex" + (i + 1) + "=");

                        ffwidth = icomon.Settingvalue(fdgvbody, "ffwidth" + (i + 1) + "=");

                        fftotal = icomon.Settingvalue(fdgvbody, "ftotal" + (i + 1) + "=");

                        ffcolumnbold = icomon.Settingvalue(fdgvbody, "fcolumnbold" + (i + 1) + "=");

                        ffrowbold = icomon.Settingvalue(fdgvbody, "frowbold" + (i + 1) + "=");

                        ffcolumnalign = icomon.Settingvalue(fdgvbody, "fcolumnalign" + (i + 1) + "=");

                        ffrowalign = icomon.Settingvalue(fdgvbody, "frowalign" + (i + 1) + "=");

                        ffcheck = icomon.Settingvalue(fdgvbody, "fcheck" + (i + 1) + "=");

                        ffcapcha = icomon.Settingvalue(fdgvbody, "fcapcha" + (i + 1) + "=");

                        fftotfmula = icomon.Settingvalue(fdgvbody, "ftotfmula" + (i + 1) + "=");

                        ffsignposneg = icomon.Settingvalue(fdgvbody, "fsignposneg" + (i + 1) + "=");

                        dgv_rbody.Rows[i].Cells[1].Value = ffieldname;

                        dgv_rbody.Rows[i].Cells[2].Value = ffdbname;

                        //

                        dgv_rbody.Rows[i].Cells[3].ReadOnly = true;//decimal

                        dgv_rbody.Rows[i].Cells[4].ReadOnly = true;

                        dgv_rbody.Rows[i].Cells[7].ReadOnly = true;

                        dgv_rbody.Rows[i].Cells[14].ReadOnly = true;

                        dgv_rbody.Rows[i].Cells[15].ReadOnly = true;

                        

                        

                        int chkflag = LoadedFormula(ffdbname);

                        if (chkflag == 1)
                        {
                            dgv_rbody.Rows[i].Cells[7].ReadOnly = false;

                            dgv_rbody.Rows[i].Cells[15].ReadOnly = false;

                            dgv_rbody.Rows[i].Cells[3].ReadOnly = false;//decimal

                            dgv_rbody.Rows[i].Cells[4].ReadOnly = false;

                            if (ffdbname == "fgross")
                            {
                                dgv_rbody.Rows[i].Cells[14].ReadOnly = false;
                            }
                            else
                            {
                                dgv_rbody.Rows[i].Cells[14].ReadOnly = true;
                            }
                        }
                        else
                        {
                            

                            if (chkflag == 2)//2 means extra
                            {
                                dgv_rbody.Rows[i].Cells[3].ReadOnly = false;//decimal
                            }
                            

                        }
                        

                        dgv_rbody.Rows[i].Cells[3].Value = froff;

                        dgv_rbody.Rows[i].Cells[4].Value = fformula;

                        dgv_rbody.Rows[i].Cells[5].Value = ffindex;

                        dgv_rbody.Rows[i].Cells[6].Value = ffwidth;

                        dgv_rbody.Rows[i].Cells[7].Value = fftotal;

                        dgv_rbody.Rows[i].Cells[8].Value = ffcolumnbold;

                        dgv_rbody.Rows[i].Cells[9].Value = ffrowbold;

                        dgv_rbody.Rows[i].Cells[10].Value = ffcolumnalign;

                        dgv_rbody.Rows[i].Cells[11].Value = ffrowalign;

                        dgv_rbody.Rows[i].Cells[12].Value = ffcheck;


                        dgv_rbody.Rows[i].Cells[13].Value = ffcapcha;

                        dgv_rbody.Rows[i].Cells[14].Value = fftotfmula;

                        dgv_rbody.Rows[i].Cells[15].Value = ffsignposneg;

                    }
                    catch
                    {

                    }

                    try
                    {
                        if (fdgvfooter == "")
                        {
                            

                            int chkflag = LoadedFormula(ffdbname);

                            if (chkflag == 1 || chkflag == 3)
                            {
                                var row = new DataGridViewRow();

                                dgv_pntfooter.Rows.Add(row);

                                dgv_pntfooter.Rows[foorow].Cells[1].Value = ffieldname;  //footer

                                dgv_pntfooter.Rows[foorow].Cells[2].Value = ffdbname;

                                dgv_pntfooter.Rows[foorow].Cells[3].Value = "";

                                dgv_pntfooter.Rows[foorow].Cells[4].Value = "";

                                dgv_pntfooter.Rows[foorow].Cells[5].Value = "";

                                dgv_pntfooter.Rows[foorow].Cells[6].Value = "Bold";

                                dgv_pntfooter.Rows[foorow].Cells[7].Value = "Bold";

                                dgv_pntfooter.Rows[foorow].Cells[8].Value = "Center";

                                dgv_pntfooter.Rows[foorow].Cells[9].Value = "Center";

                                dgv_pntfooter.Rows[foorow].Cells[10].Value = "";

                                dgv_pntfooter.Rows[foorow].Cells[11].Value = "No";

                                foorow = foorow + 1;
                            }

                        }
                    }
                    catch
                    {

                    }

                }




                if (fdgvfooter != "")
                {
                    dgv_pntfooter.Rows.Clear();
                    for (int i = 0; i < fdgvfootercnt; i++)
                    {
                        ffieldname = "";
                        ffdbname = "";
                        froff = "";
                        fformula = "";
                        ffindex = "";
                        ffwidth = "";
                        fftotal = "";
                        ffcolumnbold = "";
                        ffrowbold = "";
                        ffcolumnalign = "";
                        ffrowalign = "";
                        ffcheck = "";
                        ffcapcha = "";
                        fftotfmula = "";
                        ffsignposneg = "";

                        ffieldname = icomon.Settingvalue(fdgvfooter, "ffieldname" + (i + 1) + "=");

                        ffdbname = icomon.Settingvalue(fdgvfooter, "fdbname" + (i + 1) + "=");

                        screenflist.Add(ffdbname);

                        froff = icomon.Settingvalue(fdgvfooter, "froff" + (i + 1) + "=");

                        fformula = icomon.Settingvalue(fdgvfooter, "fformula" + (i + 1) + "=");

                        ffindex = icomon.Settingvalue(fdgvfooter, "findex" + (i + 1) + "=");

                        ffcolumnbold = icomon.Settingvalue(fdgvfooter, "fcolumnbold" + (i + 1) + "=");

                        ffrowbold = icomon.Settingvalue(fdgvfooter, "frowbold" + (i + 1) + "=");

                        ffcolumnalign = icomon.Settingvalue(fdgvfooter, "fcolumnalign" + (i + 1) + "=");

                        ffrowalign = icomon.Settingvalue(fdgvfooter, "frowalign" + (i + 1) + "=");

                        ffcapcha = icomon.Settingvalue(fdgvfooter, "fcapcha" + (i + 1) + "=");

                        ffsignposneg = icomon.Settingvalue(fdgvfooter, "fsignposneg" + (i + 1) + "=");


                        var row = new DataGridViewRow();

                        dgv_pntfooter.Rows.Add(row);

                        dgv_pntfooter.Rows[i].Cells[1].Value = ffieldname;

                        dgv_pntfooter.Rows[i].Cells[2].Value = ffdbname;

                        dgv_pntfooter.Rows[i].Cells[3].Value = froff;

                        dgv_pntfooter.Rows[i].Cells[4].Value = fformula;

                        dgv_pntfooter.Rows[i].Cells[5].Value = ffindex;

                        dgv_pntfooter.Rows[i].Cells[6].Value = ffcolumnbold;

                        dgv_pntfooter.Rows[i].Cells[7].Value = ffrowbold;

                        dgv_pntfooter.Rows[i].Cells[8].Value = ffcolumnalign;

                        dgv_pntfooter.Rows[i].Cells[9].Value = ffrowalign;

                        dgv_pntfooter.Rows[i].Cells[10].Value = ffcapcha;

                        dgv_pntfooter.Rows[i].Cells[11].Value = ffsignposneg;

                        
                    }
                }


               
                int colncnt = 0;
                try
                {
                    colncnt = dgv_rbody.Rows.Count;
                }
                catch
                {
                    colncnt = 0;
                }
                int colfoocnt = 0;
                try
                {
                    colfoocnt = dgv_pntfooter.Rows.Count;
                }
                catch
                {
                    colfoocnt = 0;
                }
                foreach (DataColumn coln in dts.Columns)
                {
                    int clmflag = 0;
                    String colns = "";
                    try
                    {
                        colns = coln.ColumnName;
                    }
                    catch
                    {
                        colns = "";
                    }

                    if ((colns == "fbid") || (colns == "ffinid") || (colns == "fvchindex"))
                    {
                        continue;
                    }

                    clmflag = LoadedFormula(colns);

                    if (clmflag == 0 || clmflag == 1 || clmflag == 2)
                    {
                        if (!bodylist.Contains(colns))
                        {
                            var row = new DataGridViewRow();

                            dgv_rbody.Rows.Add(row);

                            dgv_rbody.Rows[colncnt].Cells[1].Value = colns;

                            dgv_rbody.Rows[colncnt].Cells[2].Value = colns;

                            dgv_rbody.Rows[colncnt].Cells[3].ReadOnly = true;//decimal

                            dgv_rbody.Rows[colncnt].Cells[4].ReadOnly = true;

                            dgv_rbody.Rows[colncnt].Cells[7].ReadOnly = true;

                            dgv_rbody.Rows[colncnt].Cells[7].Value = "No";

                            dgv_rbody.Rows[colncnt].Cells[8].Value = "Bold";

                            dgv_rbody.Rows[colncnt].Cells[9].Value = "Normal";

                            dgv_rbody.Rows[colncnt].Cells[10].Value = "Left";

                            dgv_rbody.Rows[colncnt].Cells[11].Value = "Left";

                            dgv_rbody.Rows[colncnt].Cells[12].Value = "Normal";

                            dgv_rbody.Rows[colncnt].Cells[14].ReadOnly = true;

                            dgv_rbody.Rows[colncnt].Cells[15].ReadOnly = true;

                            dgv_rbody.Rows[colncnt].Cells[15].Value = "No";

                            if (clmflag == 1)
                            {
                                dgv_rbody.Rows[colncnt].Cells[4].ReadOnly = false;

                                dgv_rbody.Rows[colncnt].Cells[7].ReadOnly = false;

                                dgv_rbody.Rows[colncnt].Cells[15].ReadOnly = false;

                                dgv_rbody.Rows[colncnt].Cells[10].Value = "Center";

                                

                                dgv_rbody.Rows[colncnt].Cells[3].ReadOnly = false;//decimal

                                if (colns == "fgross")
                                {
                                    dgv_rbody.Rows[colncnt].Cells[11].Value = "Right";

                                    dgv_rbody.Rows[colncnt].Cells[14].ReadOnly = false;
                                }
                                else
                                {
                                    dgv_rbody.Rows[colncnt].Cells[11].Value = "Center";
                                }
                            }

                            colncnt = colncnt + 1;
                        }


                    }

                    if (fdgvfooter == "")
                    {
                        if (clmflag == 1 || clmflag == 3)
                        {
                            var row = new DataGridViewRow();

                            dgv_pntfooter.Rows.Add(row);

                            dgv_pntfooter.Rows[colfoocnt].Cells[1].Value = colns;  //footer

                            dgv_pntfooter.Rows[colfoocnt].Cells[2].Value = colns;

                            dgv_pntfooter.Rows[colfoocnt].Cells[3].Value = "";

                            dgv_pntfooter.Rows[colfoocnt].Cells[4].Value = "";

                            dgv_pntfooter.Rows[colfoocnt].Cells[5].Value = "";

                            dgv_pntfooter.Rows[colfoocnt].Cells[6].Value = "Bold";

                            dgv_pntfooter.Rows[colfoocnt].Cells[7].Value = "Bold";

                            dgv_pntfooter.Rows[colfoocnt].Cells[8].Value = "Center";

                            dgv_pntfooter.Rows[colfoocnt].Cells[9].Value = "Center";

                            dgv_pntfooter.Rows[colfoocnt].Cells[10].Value = "";

                            dgv_pntfooter.Rows[colfoocnt].Cells[11].Value = "No";

                            colfoocnt = colfoocnt + 1;
                        }
                    }
                    else
                    {
                        if (clmflag == 1 || clmflag == 3)
                        {
                            if (!screenflist.Contains(colns))
                            {
                                var row = new DataGridViewRow();

                                dgv_pntfooter.Rows.Add(row);

                                dgv_pntfooter.Rows[colfoocnt].Cells[1].Value = colns;  //footer

                                dgv_pntfooter.Rows[colfoocnt].Cells[2].Value = colns;

                                dgv_pntfooter.Rows[colfoocnt].Cells[3].Value = "";

                                dgv_pntfooter.Rows[colfoocnt].Cells[4].Value = "";

                                dgv_pntfooter.Rows[colfoocnt].Cells[5].Value = "";

                                dgv_pntfooter.Rows[colfoocnt].Cells[6].Value = "Bold";

                                dgv_pntfooter.Rows[colfoocnt].Cells[7].Value = "Bold";

                                dgv_pntfooter.Rows[colfoocnt].Cells[8].Value = "Center";

                                dgv_pntfooter.Rows[colfoocnt].Cells[9].Value = "Center";

                                dgv_pntfooter.Rows[colfoocnt].Cells[10].Value = "";

                                dgv_pntfooter.Rows[colfoocnt].Cells[11].Value = "No";

                                colfoocnt = colfoocnt + 1;
                            }
                            
                        }
                    }
                }


            }
            
        }



        public int cmnload(int geti, String ffieldname, String ffdbname, int flag, int foorow)
        {
            int fooflag = 0;
            try
            {

                if (flag == 0)
                {

                    dgv_rbody.Rows[geti].Cells[1].Value = ffieldname;

                    dgv_rbody.Rows[geti].Cells[2].Value = ffdbname;

                    dgv_rbody.Rows[geti].Cells[3].ReadOnly = true;//decimal

                    dgv_rbody.Rows[geti].Cells[7].ReadOnly = true;

                    dgv_rbody.Rows[geti].Cells[7].Value = "No";

                    dgv_rbody.Rows[geti].Cells[8].Value = "Bold";

                    dgv_rbody.Rows[geti].Cells[9].Value = "Normal";

                    dgv_rbody.Rows[geti].Cells[10].Value = "Left";

                    dgv_rbody.Rows[geti].Cells[11].Value = "Left";

                    dgv_rbody.Rows[geti].Cells[12].Value = "Normal";

                    dgv_rbody.Rows[geti].Cells[14].ReadOnly = true;

                    dgv_rbody.Rows[geti].Cells[15].ReadOnly = true;

                    dgv_rbody.Rows[geti].Cells[15].Value = "No";
                }

                


                if ((ffdbname == "SNo"))
                {
                    if (flag == 0)
                    {
                        dgv_rbody.Rows[geti].Cells[4].ReadOnly = true;
                    }
                }

                if ((ffdbname == "fqty") || (ffdbname == "frate") || (ffdbname == "fgross") || (ffdbname == "fdisper") || (ffdbname == "fdisval") || (ffdbname == "fdisvalueper") || (ffdbname == "fdisvalueval") || (ffdbname == "fpackingper") || (ffdbname == "fpackingval") || (ffdbname == "ffreightper") || (ffdbname == "ffrieightval"))
                {
                    fooflag = 1;

                    if (flag == 0)
                    {
                        fooflag = 0;

                        dgv_rbody.Rows[geti].Cells[7].ReadOnly = false;

                        dgv_rbody.Rows[geti].Cells[15].ReadOnly = false;

                        dgv_rbody.Rows[geti].Cells[10].Value = "Center";

                        dgv_rbody.Rows[geti].Cells[3].ReadOnly = false;//decimal

                        if (ffdbname == "fgross")
                        {
                            dgv_rbody.Rows[geti].Cells[11].Value = "Right";

                            dgv_rbody.Rows[geti].Cells[14].ReadOnly = false;
                        }
                        else
                        {
                            dgv_rbody.Rows[geti].Cells[11].Value = "Center";
                        }
                    }


                }

                if ((ffdbname == "ftaxableper") || (ffdbname == "ftaxableval") || (ffdbname == "fcgstper") || (ffdbname == "fcgstval") || (ffdbname == "fsgstper") || (ffdbname == "fsgstval") || (ffdbname == "figstper") || (ffdbname == "figstval") || (ffdbname == "fcessper") || (ffdbname == "fcessval"))
                {
                    fooflag = 1;

                    if (flag == 0)
                    {
                        fooflag = 0;

                        dgv_rbody.Rows[geti].Cells[7].ReadOnly = false;

                        dgv_rbody.Rows[geti].Cells[15].ReadOnly = false;

                        dgv_rbody.Rows[geti].Cells[10].Value = "Center";

                        dgv_rbody.Rows[geti].Cells[11].Value = "Center";

                        dgv_rbody.Rows[geti].Cells[3].ReadOnly = false;//decimal
                    }

                }
                else
                {

                    String fbeforetaxper = icomon.SettingValueForFieldType("fbeforetaxper", ffdbname);
                    if (fbeforetaxper != "")
                    {
                        fooflag = 1;

                        if (flag == 0)
                        {
                            fooflag = 0;

                            dgv_rbody.Rows[geti].Cells[7].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[15].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[10].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[11].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[3].ReadOnly = false;//decimal
                        }


                    }

                    String fbeforetaxval = icomon.SettingValueForFieldType("fbeforetaxval", ffdbname);
                    if (fbeforetaxval != "")
                    {
                        fooflag = 1;

                        if (flag == 0)
                        {
                            fooflag = 0;

                            dgv_rbody.Rows[geti].Cells[7].ReadOnly = false;


                            dgv_rbody.Rows[geti].Cells[15].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[10].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[11].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[3].ReadOnly = false;//decimal
                        }
                    }

                    String ftaxper = icomon.SettingValueForFieldType("ftaxper", ffdbname);
                    if (ftaxper != "")
                    {
                        fooflag = 1;

                        if (flag == 0)
                        {
                            fooflag = 0;

                            dgv_rbody.Rows[geti].Cells[7].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[15].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[10].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[11].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[3].ReadOnly = false;//decimal
                        }
                    }

                    String ftaxval = icomon.SettingValueForFieldType("ftaxval", ffdbname);
                    if (ftaxval != "")
                    {
                        fooflag = 1;


                        if (flag == 0)
                        {
                            fooflag = 0;

                            dgv_rbody.Rows[geti].Cells[7].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[15].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[10].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[11].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[3].ReadOnly = false;//decimal
                        }
                    }

                    String faftertaxper = icomon.SettingValueForFieldType("faftertaxper", ffdbname);
                    if (faftertaxper != "")
                    {
                        fooflag = 1;

                        if (flag == 0)
                        {
                            fooflag = 0;

                            dgv_rbody.Rows[geti].Cells[7].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[15].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[10].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[11].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[3].ReadOnly = false;//decimal
                        }

                    }

                    String faftertaxval = icomon.SettingValueForFieldType("faftertaxval", ffdbname);
                    if (faftertaxval != "")
                    {
                        fooflag = 1;

                        if (flag == 0)
                        {
                            fooflag = 0;

                            dgv_rbody.Rows[geti].Cells[7].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[15].ReadOnly = false;

                            dgv_rbody.Rows[geti].Cells[10].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[11].Value = "Center";

                            dgv_rbody.Rows[geti].Cells[3].ReadOnly = false;//decimal
                        }
                    }


                    String extra = icomon.SettingValueForFieldType("fextra", ffdbname);
                    if (extra != "")
                    {
                        fooflag = 0;

                        if (flag == 0)
                        {
                            fooflag = 0;

                            dgv_rbody.Rows[geti].Cells[3].ReadOnly = true;//decimal

                        }
                    }
                    


                }


                if (flag != 2)
                {

                    if (fooflag == 1)
                    {
                        var row = new DataGridViewRow();

                        dgv_pntfooter.Rows.Add(row);

                        dgv_pntfooter.Rows[foorow].Cells[1].Value = ffieldname;  //footer

                        dgv_pntfooter.Rows[foorow].Cells[2].Value = ffdbname;

                        dgv_pntfooter.Rows[foorow].Cells[3].Value = "";

                        dgv_pntfooter.Rows[foorow].Cells[4].Value = "";

                        dgv_pntfooter.Rows[foorow].Cells[5].Value = "";

                        dgv_pntfooter.Rows[foorow].Cells[6].Value = "Bold";

                        dgv_pntfooter.Rows[foorow].Cells[7].Value = "Bold";

                        dgv_pntfooter.Rows[foorow].Cells[8].Value = "Center";

                        dgv_pntfooter.Rows[foorow].Cells[9].Value = "Center";

                        dgv_pntfooter.Rows[foorow].Cells[10].Value = "";

                        dgv_pntfooter.Rows[foorow].Cells[11].Value = "No";

                        
                    }
                }

                return fooflag;
            }
            catch
            {
                return fooflag;
            }
            
        }


        public void screenload(String fdgvfooter, List<string> screenflist, int vtype)
        {
            int foorow=dgv_pntfooter.Rows.Count;

            for (int i = 0; i <= 15; i++)
            {

                String foofieldname = "";
                String foodbname = "";
                if (i == 15)
                {
                    foofieldname = "RoundedOff";
                }
                else
                {

                    foofieldname = icomon.GetTransactionCustomField("finput" + (i + 1) + "Text", transaction_footersettings, vtype);
                }

                foodbname = "fscreenper" + i + "";

                if (fdgvfooter == "")
                {
                    var row = new DataGridViewRow();

                    dgv_pntfooter.Rows.Add(row);
                }
                else
                {
                    if (screenflist.Contains(foodbname))
                    {
                        continue;
                    }

                    var row = new DataGridViewRow();

                    dgv_pntfooter.Rows.Add(row);
                }

                
                dgv_pntfooter.Rows[foorow].Cells[1].Value = foofieldname;

                dgv_pntfooter.Rows[foorow].Cells[2].Value = foodbname;

                dgv_pntfooter.Rows[foorow].Cells[3].Value = "";

                dgv_pntfooter.Rows[foorow].Cells[4].Value = "";

                dgv_pntfooter.Rows[foorow].Cells[5].Value = "";

                dgv_pntfooter.Rows[foorow].Cells[6].Value = "Bold";

                dgv_pntfooter.Rows[foorow].Cells[7].Value = "Bold";

                dgv_pntfooter.Rows[foorow].Cells[8].Value = "Center";

                dgv_pntfooter.Rows[foorow].Cells[9].Value = "Center";

                dgv_pntfooter.Rows[foorow].Cells[10].Value = "";

                dgv_pntfooter.Rows[foorow].Cells[11].Value = "No";

                

                foorow = foorow + 1;


                foodbname = "fscreenvalue" + i + "";

                if (fdgvfooter == "")
                {
                    var row = new DataGridViewRow();

                    dgv_pntfooter.Rows.Add(row);
                }
                else
                {
                    if (screenflist.Contains(foodbname))
                    {
                        continue;
                    }

                    var row = new DataGridViewRow();

                    dgv_pntfooter.Rows.Add(row);
                }

                dgv_pntfooter.Rows[foorow].Cells[1].Value = foofieldname;

                dgv_pntfooter.Rows[foorow].Cells[2].Value = foodbname;

                dgv_pntfooter.Rows[foorow].Cells[3].Value = "";

                dgv_pntfooter.Rows[foorow].Cells[4].Value = "";

                dgv_pntfooter.Rows[foorow].Cells[5].Value = "";

                dgv_pntfooter.Rows[foorow].Cells[6].Value = "Bold";

                dgv_pntfooter.Rows[foorow].Cells[7].Value = "Bold";

                dgv_pntfooter.Rows[foorow].Cells[8].Value = "Center";

                dgv_pntfooter.Rows[foorow].Cells[9].Value = "Center";

                dgv_pntfooter.Rows[foorow].Cells[10].Value = "";

                dgv_pntfooter.Rows[foorow].Cells[11].Value = "No";



                foorow = foorow + 1;
            }
        }

        private void txt_filename_Leave(object sender, EventArgs e)
        {
            
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmb_filename_Leave(object sender, EventArgs e)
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

            rbtn_bank_yes.Checked = true;

            loaddgv(vtype);

            if (vtype == 3000)
            {
                rbtn_footvdyes.Checked = true;
            }
        }

        public void clearall()
        {
            rbtn_header.Checked = true;
            rbtn_yes.Checked = true;
            rbtn_imgyes.Checked = true;
            rbtn_phdno.Checked = true;
            rbtn_hsnyes.Checked = true;
            rbtn_footvdyes.Checked = true;

            txt_heading.Text = "";
            txt_docno.Text = "";
            txt_docnoformula.Text = "";

            btn_newold.Value = false;

            dgv_custom.Rows.Clear();
            dgv_rbody.Rows.Clear();
            dgv_pntfooter.Rows.Clear();

            chk_defaultset.Checked = false;
        }

        private void cmb_filename_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void cmb_vouchertype_SelectedValueChanged(object sender, EventArgs e)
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
            
            if (vtype == 3000)
            {
                grp_date.Visible = false;
            }
            else
            {
                grp_date.Visible = true;
            }

            try
            {
                cmb_filename.SelectedValue = 0;
            }
            catch
            {

            }


            loadfilenamecmb(vtype);

            try
            {
                cmb_filename.SelectedValue = 0;
            }
            catch
            {

            }

            clearall();
        }

        private void btn_up_Click(object sender, EventArgs e)
        {
            if (btn_newold.Value == true)
            {
                try
                {
                    if (dgvclickflg == 1)
                    {


                        if (dgv_rbody.SelectedRows.Count > 0)
                        {
                            int index = dgv_rbody.SelectedRows[0].Index;

                            if (index > 0 && index < dgv_rbody.Rows.Count)
                            {

                                DataGridViewRow rowToMove = dgv_rbody.Rows[index];
                                DataGridViewRow rowAbove = dgv_rbody.Rows[index - 1];

                               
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
                                String rowMovename = dgv_rbody.Rows[ints].Cells[2].Value.ToString();
                                int clmflag = LoadedFormula(rowMovename);

                                if (clmflag == 0 || clmflag == 1 || clmflag == 2)
                                {

                                    dgv_rbody.Rows[ints].Cells[3].ReadOnly = true;

                                    dgv_rbody.Rows[ints].Cells[4].ReadOnly = true;

                                    dgv_rbody.Rows[ints].Cells[7].ReadOnly = true;

                                    dgv_rbody.Rows[ints].Cells[14].ReadOnly = true;

                                    dgv_rbody.Rows[ints].Cells[15].ReadOnly = true;


                                    if (clmflag == 1)
                                    {
                                        dgv_rbody.Rows[ints].Cells[4].ReadOnly = false;

                                        dgv_rbody.Rows[ints].Cells[7].ReadOnly = false;

                                        dgv_rbody.Rows[ints].Cells[15].ReadOnly = false;

                                        dgv_rbody.Rows[ints].Cells[3].ReadOnly = false;

                                        if (rowMovename == "fgross")
                                        {

                                            dgv_rbody.Rows[ints].Cells[14].ReadOnly = false;
                                        }
                                        else
                                        {
                                            dgv_rbody.Rows[ints].Cells[14].ReadOnly = true;
                                        }
                                    }


                                }

                                String rowAbovename = dgv_rbody.Rows[index].Cells[2].Value.ToString();

                                clmflag = LoadedFormula(rowAbovename);

                                if (clmflag == 0 || clmflag == 1 || clmflag == 2)
                                {

                                    dgv_rbody.Rows[index].Cells[3].ReadOnly = true;

                                    dgv_rbody.Rows[index].Cells[4].ReadOnly = true;

                                    dgv_rbody.Rows[index].Cells[7].ReadOnly = true;

                                    dgv_rbody.Rows[index].Cells[14].ReadOnly = true;

                                    dgv_rbody.Rows[index].Cells[15].ReadOnly = true;


                                    if (clmflag == 1)
                                    {
                                        dgv_rbody.Rows[index].Cells[4].ReadOnly = false;

                                        dgv_rbody.Rows[index].Cells[7].ReadOnly = false;

                                        dgv_rbody.Rows[index].Cells[15].ReadOnly = false;

                                        dgv_rbody.Rows[index].Cells[3].ReadOnly = false;

                                        if (rowAbovename == "fgross")
                                        {

                                            dgv_rbody.Rows[index].Cells[14].ReadOnly = false;
                                        }
                                        else
                                        {
                                            dgv_rbody.Rows[index].Cells[14].ReadOnly = true;
                                        }
                                    }


                                }

                                dgv_rbody.ClearSelection();
                                dgv_rbody.Rows[index - 1].Selected = true;
                                dgv_rbody.FirstDisplayedScrollingRowIndex = index - 1;
                            }
                            else
                            {

                                return;
                            }
                        }
                    }

                    if (dgvclickflg == 2)
                    {
                        if (dgv_pntfooter.SelectedRows.Count > 0)
                        {
                            int index = dgv_pntfooter.SelectedRows[0].Index;

                            if (index > 0 && index < dgv_pntfooter.Rows.Count)
                            {

                                DataGridViewRow rowToMove = dgv_pntfooter.Rows[index];
                                DataGridViewRow rowAbove = dgv_pntfooter.Rows[index - 1];

                                
                                for (int i = 0; i < rowToMove.Cells.Count; i++)
                                {
                                    if (i != 0)
                                    {
                                        object tempValue = rowToMove.Cells[i].Value;
                                        rowToMove.Cells[i].Value = rowAbove.Cells[i].Value;
                                        rowAbove.Cells[i].Value = tempValue;


                                    }
                                }



                                dgv_pntfooter.ClearSelection();
                                dgv_pntfooter.Rows[index - 1].Selected = true;
                                dgv_pntfooter.FirstDisplayedScrollingRowIndex = index - 1;
                            }
                            else
                            {

                                return;
                            }
                        }
                    }
                }
                catch
                {

                }
            }

            if (dgvclickflg == 3)
            {
                if (dgv_custom.SelectedRows.Count > 0)
                {
                    int index = dgv_custom.SelectedRows[0].Index;

                    if (index > 0 && index < dgv_custom.Rows.Count)
                    {

                        DataGridViewRow rowToMove = dgv_custom.Rows[index];
                        DataGridViewRow rowAbove = dgv_custom.Rows[index - 1];

                        
                        for (int i = 0; i < rowToMove.Cells.Count; i++)
                        {
                            if (i != 0)
                            {
                                object tempValue = rowToMove.Cells[i].Value;
                                rowToMove.Cells[i].Value = rowAbove.Cells[i].Value;
                                rowAbove.Cells[i].Value = tempValue;


                            }
                        }



                        dgv_custom.ClearSelection();
                        dgv_custom.Rows[index - 1].Selected = true;
                        dgv_custom.FirstDisplayedScrollingRowIndex = index - 1;
                    }
                    else
                    {

                        return;
                    }
                }
            }

            
        }

        private void btn_down_Click(object sender, EventArgs e)
        {
            if (btn_newold.Value == true)
            {
                
                try
                {
                    if (dgvclickflg == 1)
                    {


                        if (dgv_rbody.SelectedRows.Count > 0)
                        {
                            int index = dgv_rbody.SelectedRows[0].Index;

                            if (index < dgv_rbody.Rows.Count - 1)
                            {
                                DataGridViewRow rowToMove = dgv_rbody.Rows[index];
                                DataGridViewRow rowBelow = dgv_rbody.Rows[index + 1];

                                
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
                                String rowMovename = dgv_rbody.Rows[ints].Cells[2].Value.ToString();
                                int clmflag = LoadedFormula(rowMovename);

                                if (clmflag == 0 || clmflag == 1 || clmflag == 2)
                                {

                                    dgv_rbody.Rows[ints].Cells[3].ReadOnly = true;

                                    dgv_rbody.Rows[ints].Cells[4].ReadOnly = true;

                                    dgv_rbody.Rows[ints].Cells[7].ReadOnly = true;

                                    dgv_rbody.Rows[ints].Cells[14].ReadOnly = true;

                                    dgv_rbody.Rows[ints].Cells[15].ReadOnly = true;


                                    if (clmflag == 1)
                                    {
                                        dgv_rbody.Rows[ints].Cells[4].ReadOnly = false;

                                        dgv_rbody.Rows[ints].Cells[7].ReadOnly = false;

                                        dgv_rbody.Rows[ints].Cells[15].ReadOnly = false;

                                        dgv_rbody.Rows[ints].Cells[3].ReadOnly = false;

                                        if (rowMovename == "fgross")
                                        {

                                            dgv_rbody.Rows[ints].Cells[14].ReadOnly = false;
                                        }
                                        else
                                        {
                                            dgv_rbody.Rows[ints].Cells[14].ReadOnly = true;
                                        }
                                    }


                                }


                                String rowBelowname = dgv_rbody.Rows[index].Cells[2].Value.ToString();
                                clmflag = LoadedFormula(rowBelowname);

                                if (clmflag == 0 || clmflag == 1 || clmflag == 2)
                                {

                                    dgv_rbody.Rows[index].Cells[3].ReadOnly = true;

                                    dgv_rbody.Rows[index].Cells[4].ReadOnly = true;

                                    dgv_rbody.Rows[index].Cells[7].ReadOnly = true;

                                    dgv_rbody.Rows[index].Cells[14].ReadOnly = true;

                                    dgv_rbody.Rows[index].Cells[15].ReadOnly = true;


                                    if (clmflag == 1)
                                    {
                                        dgv_rbody.Rows[index].Cells[4].ReadOnly = false;

                                        dgv_rbody.Rows[index].Cells[7].ReadOnly = false;

                                        dgv_rbody.Rows[index].Cells[15].ReadOnly = false;

                                        dgv_rbody.Rows[index].Cells[3].ReadOnly = false;

                                        if (rowBelowname == "fgross")
                                        {

                                            dgv_rbody.Rows[index].Cells[14].ReadOnly = false;
                                        }
                                        else
                                        {
                                            dgv_rbody.Rows[index].Cells[14].ReadOnly = true;
                                        }
                                    }


                                }



                                dgv_rbody.ClearSelection();
                                dgv_rbody.Rows[index + 1].Selected = true;
                                dgv_rbody.FirstDisplayedScrollingRowIndex = index + 1;


                            }
                            else
                            {

                                return;

                            }

                        }
                    }


                    if (dgvclickflg == 2)
                    {
                        if (dgv_pntfooter.SelectedRows.Count > 0)
                        {
                            int index = dgv_pntfooter.SelectedRows[0].Index;

                            if (index < dgv_pntfooter.Rows.Count - 1)
                            {
                                DataGridViewRow rowToMove = dgv_pntfooter.Rows[index];
                                DataGridViewRow rowBelow = dgv_pntfooter.Rows[index + 1];

                                
                                for (int i = 0; i < rowToMove.Cells.Count; i++)
                                {
                                    if (i != 0)
                                    {
                                        object tempValue = rowToMove.Cells[i].Value;
                                        rowToMove.Cells[i].Value = rowBelow.Cells[i].Value;
                                        rowBelow.Cells[i].Value = tempValue;
                                    }
                                }

                                



                                dgv_pntfooter.ClearSelection();
                                dgv_pntfooter.Rows[index + 1].Selected = true;
                                dgv_pntfooter.FirstDisplayedScrollingRowIndex = index + 1;


                            }
                            else
                            {

                                return;

                            }

                        }
                    }
                }
                catch
                {

                }
            }


            if (dgvclickflg == 3)
            {
                if (dgv_custom.SelectedRows.Count > 0)
                {
                    int index = dgv_custom.SelectedRows[0].Index;

                    if (index < dgv_custom.Rows.Count - 1)
                    {
                        DataGridViewRow rowToMove = dgv_custom.Rows[index];
                        DataGridViewRow rowBelow = dgv_custom.Rows[index + 1];

                       
                        for (int i = 0; i < rowToMove.Cells.Count; i++)
                        {
                            if (i != 0)
                            {
                                object tempValue = rowToMove.Cells[i].Value;
                                rowToMove.Cells[i].Value = rowBelow.Cells[i].Value;
                                rowBelow.Cells[i].Value = tempValue;
                            }
                        }





                        dgv_custom.ClearSelection();
                        dgv_custom.Rows[index + 1].Selected = true;
                        dgv_custom.FirstDisplayedScrollingRowIndex = index + 1;


                    }
                    else
                    {

                        return;

                    }

                }
            }
            
        }

        private void dgv_rbody_Click(object sender, EventArgs e)
        {
            
        }

        private void dgv_pntfooter_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvclickflg = 2;
        }

        private void dgv_rbody_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvclickflg = 1;
        }

        private void dgv_custom_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvclickflg = 3;
        }

        public void funcControl(Panel tab)
        {
            foreach (Control c in tab.Controls)
            {
                if ((c.GetType() != typeof(DataGridView)) && (c.GetType() != typeof(Button)))
                {
                    
                    if ((c.GetType() == typeof(GroupBox)))
                    {
                        foreach (Control cg in c.Controls)
                        {
                            cg.Click -= c_Click;
                            cg.Click += c_Click;
                        }
                    }
                    
                    c.Click -= c_Click;
                    c.Click += c_Click;
                }


            }
        }

        

        public void c_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvclickflg == 1)
                {
                    dgv_rbody.ClearSelection();
                    dgv_rbody.CurrentCell = null;
                }
                else if (dgvclickflg == 2)
                {
                    dgv_pntfooter.ClearSelection();
                    dgv_pntfooter.CurrentCell = null;
                }
                else if (dgvclickflg == 3)
                {
                    dgv_custom.ClearSelection();
                    dgv_custom.CurrentCell = null;
                }
                
            }
            catch
            {

            }
        }


    }
}
