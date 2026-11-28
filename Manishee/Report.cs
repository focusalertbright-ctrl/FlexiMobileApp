

using Microsoft.Reporting.WinForms;
using Microsoft.ReportingServices.Interfaces;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using WinFormAnimation;



namespace Manishee
{
    public partial class Report : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        GetRegistryValues getreg = new GetRegistryValues();

        DataSet ds = new DataSet();

        String transaction_salesinvoicesettings = "fl_salesinvoicetransactionsettings";

        
        public static Report instance;
        public int cntchk = 0;


        int vtype = 0;
        int finyid = 0;
        String vno = "";
        String filename = "";
        String ovrfile = "";

        String customtable = "";
        String extratables = "";

        String Pathwtsapp = "";

        int whatsappflg = 0;

        

        public string token = "";
        public string phoneid = "";

        public string cc = "";

        public string mobile = "";


        String invoiceNo ="";
        String amount ="";
        String compdet ="";

        frm_message mfrmu1 = new frm_message("Whatsapp Send Sucessfully");

        frm_message mfrmu2 = new frm_message("Email Send Sucessfully");

        DataTable InvoiceNodt ;
        DataTable companynamedt;

        public int whatsapporemailbutton = 0;

        public string toemail = "";

        public string FromemailorUsername = "";

        public string password = "";

        public Report(String filenames, String ovrfiles, int vindex, int finids, String vouchernumber, String custable, String exttable)
        {
            InitializeComponent();
            instance = this;

            filename = filenames;

            ovrfile = ovrfiles;

            vtype = vindex;

            finyid = finids;

            vno = vouchernumber;

            customtable = custable;
            extratables = exttable;


            if (((vtype == 3000) && (filename == "Default1")) || ((vtype == 3401) && (filename == "Default")))
            {
                btn_typeofprint.Visible = true;
            }
        }

        private void Report_Load(object sender, EventArgs e)
        {

            try
            {

                

                FieldInfo info;



            foreach (RenderingExtension extension in reportViewer1.LocalReport.ListRenderingExtensions())
            {

                if (extension.Name != "PDF") // only PDF and Excel - remove the other options
                {

                    info = extension.GetType().GetField("m_isVisible", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

                    info.SetValue(extension, false);

                }



               

            }

            

            this.reportViewer1.RefreshReport();

            

            
            reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            reportViewer1.ZoomMode = ZoomMode.Percent;
            reportViewer1.ZoomPercent = 100;



                pictureBox1.Visible = false;


            String dgvcnt = icomon.GetString(transaction_salesinvoicesettings, vtype, "fdgvcount");
            String accst = icomon.GetString(transaction_salesinvoicesettings, vtype, "fdgvsettings");

            int cnt = int.Parse(dgvcnt);
            int extraflag = 0;

            int extracount = 0;

            String extraquery = "";

            for (int i = 0; i <= cnt; i++)
            {
                String ffieldname = "";

                String fdbname = "";

                String fieldtypes = "";

                String view = "";

                ffieldname = icomon.Settingvalue(accst, "Fieldname" + (i + 1) + "=");

                fdbname = icomon.Settingvalue(accst, "DBname" + (i + 1) + "=");

                fieldtypes = icomon.Settingvalue(accst, "fieldtypes" + (i + 1) + "=");

                view = icomon.Settingvalue(accst, "view" + (i + 1) + "=");

                String fextra = icomon.SettingValueForFieldType("fextra", fdbname);
                if (fextra != "")
                {
                    extraflag = 1;

                    String comma = ",";
                    

                        if (fieldtypes == "" || fieldtypes == "Text" || fieldtypes == "Multiline Text")
                        {
                            if (extracount == 0)
                            {
                                extraquery = extraquery + "fextra" + fextra + " as fextra" + fextra + "";
                            }
                            else
                            {
                                extraquery = extraquery + "" + comma + "fextra" + fextra + " as fextra" + fextra + "";
                            }

                            extracount = extracount + 1;
                        }
                        else if (fieldtypes == "Date" || fieldtypes == "Masked Date")
                        {
                            if (extracount == 0)
                            {
                                extraquery = extraquery + "(case when (Convert(Varchar(10),CONVERT(DATETIME,fextra" + fextra + ", 120),103)='01/01/1950' or Convert(Varchar(10),CONVERT(DATETIME,fextra" + fextra + ", 120),103)='01/01/1900') then '' else Convert(Varchar(10),CONVERT(DATETIME,fextra" + fextra + ", 120),103) end) as fextra" + fextra + "";
                            }
                            else
                            {
                                extraquery = extraquery + "" + comma + "(case when (Convert(Varchar(10),CONVERT(DATETIME,fextra" + fextra + ", 120),103)='01/01/1950' or Convert(Varchar(10),CONVERT(DATETIME,fextra" + fextra + ", 120),103)='01/01/1900') then '' else Convert(Varchar(10),CONVERT(DATETIME,fextra" + fextra + ", 120),103) end) as fextra" + fextra + "";
                            }
                            extracount = extracount + 1;
                        }
                        else if (fieldtypes == "Combobox")
                        {
                            if (extracount == 0)
                            {
                                extraquery = extraquery + "(select fname from fl_customdgvcomboboxvoucher where fmasterid=fextra" + fextra + ") as fextra" + fextra + "";
                            }
                            else
                            {
                                extraquery = extraquery + "" + comma + "(select fname from fl_customdgvcomboboxvoucher where fmasterid=fextra" + fextra + ") as fextra" + fextra + "";
                            }

                            extracount = extracount + 1;
                        }
                        else if (fieldtypes == "Decimal")
                        {
                            if (extracount == 0)
                            {
                                extraquery = extraquery + "fextra" + fextra + " as fextra" + fextra + "";
                            }
                            else
                            {
                                extraquery = extraquery + "" + comma + "fextra" + fextra + " as fextra" + fextra + "";
                            }

                            extracount = extracount + 1;
                        }
                        else if (fieldtypes == "Number")
                        {
                            if (extracount == 0)
                            {
                                extraquery = extraquery + "fextra" + fextra + " as fextra" + fextra + "";
                            }
                            else
                            {
                                extraquery = extraquery + "" + comma + "fextra" + fextra + " as fextra" + fextra + "";
                            }

                            extracount = extracount + 1;
                            
                        }
                    
                }
            }

            
                if (extraquery == "")
                {
                    extraquery = "select feid from " + extratables + "";
                }
                else
                {
                    extraquery = "select feid," + extraquery + " from " + extratables + "";
                }
                
            

                String cusqry = "";
                String customquery = "";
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

                for (int i = 0; i <= 29; i++)
                {
                    String fcusdtype = "";
                    try
                    {
                        fcusdtype = dtcustom.Rows[0]["fcustom" + (i + 1) + "dtype"].ToString();
                    }
                    catch
                    {
                        fcusdtype = "";
                    }

                    if (fcusdtype == "")
                    {
                        customquery = "";

                        break;
                    }
                    else
                    {
                        String comma = ",";
                        

                        if (fcusdtype == "Text" || fcusdtype == "Multiline Text")
                        {
                            if (i == 0)
                            {
                                customquery = customquery + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                            }
                            else
                            {
                                customquery = customquery + "" + comma + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                            }

                            
                        }
                        else if (fcusdtype == "Date" || fcusdtype == "Masked Date")
                        {
                            if (i == 0)
                            {
                                customquery = customquery + "(case when (Convert(Varchar(10),CONVERT(DATETIME, fcustom" + (i + 1) + ", 120),103)='01/01/1950' or Convert(Varchar(10),CONVERT(DATETIME, fcustom" + (i + 1) + ", 120),103)='01/01/1900') then '' else Convert(Varchar(10),CONVERT(DATETIME, fcustom" + (i + 1) + ", 120),103) end) as fcustom" + (i + 1) + "";
                            }
                            else
                            {
                                customquery = customquery + "" + comma + "(case when (Convert(Varchar(10),CONVERT(DATETIME, fcustom" + (i + 1) + ", 120),103)='01/01/1950' or Convert(Varchar(10),CONVERT(DATETIME, fcustom" + (i + 1) + ", 120),103)='01/01/1900') then '' else Convert(Varchar(10),CONVERT(DATETIME, fcustom" + (i + 1) + ", 120),103) end) as fcustom" + (i + 1) + "";
                            }
                           
                        }
                        else if (fcusdtype == "Combobox")
                        {
                            if (i == 0)
                            {
                                customquery = customquery + "(select fname from fl_customcomboboxvoucher where fmasterid=fcustom" + (i + 1) + ") as fcustom" + (i + 1) + "";
                            }
                            else
                            {
                                customquery = customquery + "" + comma + "(select fname from fl_customcomboboxvoucher where fmasterid=fcustom" + (i + 1) + ") as fcustom" + (i + 1) + "";
                            }

                           
                        }
                        else if (fcusdtype == "Decimal")
                        {
                            if (i == 0)
                            {
                                customquery = customquery + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                            }
                            else
                            {
                                customquery = customquery + "" + comma + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                            }

                            
                        }
                        else if (fcusdtype == "Number")
                        {
                            if (i == 0)
                            {
                                customquery = customquery + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                            }
                            else
                            {
                                customquery = customquery + "" + comma + "fcustom" + (i + 1) + " as fcustom" + (i + 1) + "";
                            }

                            

                        }
                    }
                }

                
            
            
            DataTable dt = new DataTable();

           
            dt = icomon.Reports(extraquery, finyid, vtype, vno);


           InvoiceNodt = dt.Copy();


                cntchk = 1;

            int cnts = 0;
            try
            {
                cnts = dt.Rows.Count;
            }
            catch
            {
                cnts = 0;
            }


            if (cnts == 0)
            {
                MessageBox.Show("No Data Found");

                cntchk = 0;

                this.Close();

                return;
            }

            DataTable dt2 = new DataTable();
            

            dt2 = icomon.CompanyReports();

           companynamedt = dt2.Copy();

            DataTable dt3 = new DataTable();

            dt3 = icomon.CustomReports(customquery, finyid, vtype, vno, customtable);


            DataTable dt4 = new DataTable();

            dt4 = icomon.BankReports(1);


            DataTable dt5 = new DataTable();                          //salestransactiontable
            dt5 = icomon.salestransactioncolumn(vtype);


           

            ds.Tables.Add(dt);
            ds.Tables.Add(dt2);
            
            ds.Tables.Add(dt3);

            ds.Tables.Add(dt4);


            ds.Tables.Add(dt5);
            DataTable dt6 = new DataTable();

            if (vtype == 3701 || vtype==701 )
            {
                String sign = "";
                string pacc = frm_salinv.payacc;
                int paymentacc = icomon.paymentaccno(vtype, vno, finyid);
                double debit = icomon.paymentdebitamnt(vtype, vno, finyid);

                int rid = icomon.paymentbid(vtype, vno, finyid);
                string psign = icomon.paymentaccsign(vtype, vno, finyid);
                
                string paydeci = frm_salinv.paydecimalzerovalue;
                string pdate = icomon.paymentdate(vtype, vno, finyid);
                string drcr = "";
                string newref = "";
                string onacc = "";
                String Get_string = "";
                String Get_string_id = "";

                if (psign != "")
                {
                    if (psign == "dr")
                    {
                        sign = ">";
                    }
                    else
                    {
                        sign = "<";
                    }

                    drcr = psign;
                }
                if (rid != 0)
                {

                    String refamount = "";
                    refamount = icomon.BillWiseAmountReference(paymentacc, Convert.ToInt32(rid), 1);

                    if (refamount != "")
                    {
                        String amt = refamount;

                        try
                        {

                            String val = (Math.Abs(Double.Parse(amt))).ToString();
                            newref = icomon.LoadDecimalDGV(val, paydeci);

                        }
                        catch
                        {

                            newref = "";

                        }



                    }
                    String onacct = "";
                    onacct = icomon.BillWiseAmountReference(paymentacc, Convert.ToInt32(rid), 2);

                    if (onacct != "")
                    {
                        String amt = onacct;

                        try
                        {

                            String val = (Math.Abs(Double.Parse(amt))).ToString();
                            onacc = icomon.LoadDecimalDGV(val, paydeci);

                        }
                        catch
                        {

                            onacc = "";

                        }
                    }




                }



                dt6 = icomon.paymentBillWiseAdjustmentBodyrdlc(paymentacc, Convert.ToInt32(rid), sign, paydeci, Get_string, Get_string_id, 1, drcr, "", vtype);



                int pr = dt6.Rows.Count;


            }




      
            
            ds.AcceptChanges();

            DataSet dset = new DataSet();

            
            String pathdetails = getreg.GetRegistryName("ReportsDirectory");

            if (pathdetails == "")
            {
                MessageBox.Show("Path not found");

                cntchk = 0;

                return;
            }

            String directory = "";

            directory = pathdetails;

            

            String dbs = "";

            dbs = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;

            dbs = icomon.SettingValueforsemi(dbs, "Initial Catalog=");

            directory = directory + dbs + @"\" + vtype + "";

            //
            Pathwtsapp = pathdetails + dbs + @"\Layout";
            //

            pathdetails = pathdetails + dbs + @"\" + vtype + "" + @"\" + filename + ".rdlc";

            
            try
            {
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }
            catch
            {
                cntchk = 0;

                this.Close();

                return;
            }
            

            if (Directory.Exists(directory))
            {
                if (File.Exists(pathdetails))
                {
                    
                    //if (filename != "Default")
                    //{
                        File.Delete(pathdetails);

                        int savechk = savefile(pathdetails, ovrfile);

                        if (savechk == 0)
                        {
                            MessageBox.Show("File not found");

                            cntchk = 0;

                            return;
                        }
                    //}
                    
                    
                }
                else
                {
                    int savechk = savefile(pathdetails, ovrfile);

                    if (savechk == 0)
                    {
                        MessageBox.Show("File not found");

                        cntchk = 0;

                        return;
                    }
                }
            }
            else
            {
                MessageBox.Show("File not found");

                cntchk = 0;

                return;
            }

            
            
            

            String path = pathdetails;

            this.reportViewer1.LocalReport.ReportPath = path;


            

            DataTable dtss = new DataTable();

            try
            {

                dtss = dt.AsEnumerable()
               .GroupBy(r => new { fHSNCode = r["fHSNCode"] })
               .Select(g =>
               {
                   var row = dt.NewRow();

                   row["fHSNCode"] = g.Key.fHSNCode;
                   row["ftaxableval"] = g.Sum(r => r.Field<double>("ftaxableval"));
                   
                   row["fcgstper"] = g.Max(r => r.Field<double>("fcgstper"));
                   
                   row["fcgstval"] = g.Sum(r => r.Field<double>("fcgstval"));
                   row["fsgstper"] = g.Max(r => r.Field<double>("fsgstper"));
                   row["fsgstval"] = g.Sum(r => r.Field<double>("fsgstval"));
                   row["figstper"] = g.Max(r => r.Field<double>("figstper"));
                   row["figstval"] = g.Sum(r => r.Field<double>("figstval"));

                   return row;
               }).CopyToDataTable();
            }
            catch
            {

            }


                



                ReportDataSource rds = new ReportDataSource("Dt_Invoice", dt);

            ReportDataSource cd = new ReportDataSource("Dt_companydetails", dt2);

            ReportDataSource custom = new ReportDataSource("Dt_custom", dt3);

            ReportDataSource bank = new ReportDataSource("Dt_BankInfo", dt4);


            ReportDataSource hsn = new ReportDataSource("Dt_Invoice2", dtss);

            ReportDataSource salestnsset = new ReportDataSource("Dt_Salestransactionsetting", dt5);

           

                ReportDataSource paymentrep = new ReportDataSource("Dt_Paymentreport", dt6);
            
            


            reportViewer1.LocalReport.DataSources.Clear();

            this.reportViewer1.LocalReport.DataSources.Add(cd);
            this.reportViewer1.LocalReport.DataSources.Add(rds);
            this.reportViewer1.LocalReport.DataSources.Add(custom);
            this.reportViewer1.LocalReport.DataSources.Add(bank);
            this.reportViewer1.LocalReport.DataSources.Add(hsn);
            this.reportViewer1.LocalReport.DataSources.Add(salestnsset);

           
                this.reportViewer1.LocalReport.DataSources.Add(paymentrep);

                //Best Computers testing
                if (((vtype == 3000) && (filename == "Default1")) || ((vtype == 3401) && (filename == "Default")))
                {

                    reportViewer1.LocalReport.SetParameters(
                        new ReportParameter("CopyType", "1"));
                    reportViewer1.LocalReport.Refresh();
                }
                //Best Computers testing



                this.reportViewer1.RefreshReport();



            //21112023-A5 page setup code --M.B.Traders

           /*PageSettings instance = new PageSettings();
           
           Margins value = new Margins(120, 10, 10, 278);
          
           instance.Margins = value;

           instance.PaperSize = (from PaperSize p in instance.PrinterSettings.PaperSizes where p.PaperName == "A5" select p).First();

           reportViewer1.SetPageSettings(instance);*/

            //21112023-A5 page setup code



            
           String qry = "Update fl_header set isprint=1 where vind=" + vtype + " and vno='" + vno + "' and ffinid=" + finyid + "";//Update isprint

           icomon.UpdateSettings(qry);


               


            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        public int savefile(String path, String ovrfilecon)
        {
            int flag = 0;
            try
            {
                using (FileStream fs = File.Create(path))
                {
                    Byte[] title = new UTF8Encoding(true).GetBytes(ovrfilecon);
                    fs.Write(title, 0, title.Length);

                    flag = 1;
                }

                return flag;
            }
            catch
            {
                flag = 0;

                return flag;
            }
            
        }

        private async void btn_send_Click(object sender, EventArgs e)
        {

            pictureBox1.Visible = true;
            pictureBox1.Visible = true;
            pictureBox1.BringToFront();
            pictureBox1.Refresh();

            this.Cursor = Cursors.WaitCursor;

            try
            {


                invoiceNo = InvoiceNodt.Rows[0]["InvoiceNo"].ToString();
                amount = InvoiceNodt.Rows[0]["fscreenvalue16"].ToString();
                compdet = companynamedt.Rows[0]["companyname"].ToString();
            }
            catch (Exception ex)
            {


            }

            whatsappflg = 1;

            String paths = Pathwtsapp;

            if (!Directory.Exists(paths))
            {
                Directory.CreateDirectory(paths);
            }

            String filname = @"\" + invoiceNo + "_" + DateTime.Now.ToString("ddMMyy_HHmm") + ".pdf";

            paths = paths + filname;

            ExportPdf(whatsappflg, paths);


            if (whatsapporemailbutton == 1)
            {
                    try
                    {

                        WhatsAppService whatsappService =
        new WhatsAppService(
            token,
            phoneid);


                        String phone = cc + mobile;




                        string result = await whatsappService.SendPdf(
        phone,
        paths,
        invoiceNo,
        amount,
        compdet
    );



                    /*MessageBox.Show(
                            result,
                            "WhatsApp Result",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);*/

                    if (result == "1")
                    {

                        String qry = "Update fl_data SET faddition4 = ISNULL(faddition4, 0) + 1 where fl_data.fvchindex=" + vtype + " and fl_data.fvoucherno='" + vno + "' and fl_data.ffinid=" + finyid + "";

                        icomon.UpdateSettings(qry);



                        mfrmu1.StartPosition =
                   FormStartPosition.CenterScreen;

                        mfrmu1.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Send Failed","Manishee");
                    }

                    }
                    catch
                    {

                    }

                    finally
                    {
                        pictureBox1.Visible = false;
                        this.Cursor = Cursors.Default;
                    }


                

            }
            else if (whatsapporemailbutton == 2)
            {
                try
                {
                    EmailService emailService =
    new EmailService(
        "smtp.gmail.com",
        587,
        FromemailorUsername,
        password,
        FromemailorUsername);

                    


        string result =
    await emailService.SendPdf(
        toemail,
        paths,
       invoiceNo,
        amount,
        compdet);

                    if (result == "1")
                    {



                        String qry = "Update fl_data SET faddition5 = ISNULL(faddition5, 0) + 1 where fl_data.fvchindex=" + vtype + " and fl_data.fvoucherno='" + vno + "' and fl_data.ffinid=" + finyid + "";

                        icomon.UpdateSettings(qry);



                        mfrmu2.StartPosition =
                   FormStartPosition.CenterScreen;

                        mfrmu2.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Send Failed", "Manishee");

                    }

                }
                catch
                {

                }
                finally
                {
                    pictureBox1.Visible = false;
                    this.Cursor = Cursors.Default;
                }
            }
            
        }

        private void ExportPdf(int wtsflg, String paths)
        {
            try
            {
                Warning[] warnings;
                string[] streamids;
                string mimeType;
                string encoding;
                string filenameExtension;

                string deviceInfo = DeviceInfor();
                String path = paths;


                byte[] bytes = reportViewer1.LocalReport.Render(
                    "PDF", deviceInfo, out mimeType, out encoding, out filenameExtension,
                    out streamids, out warnings);//null to deviceInfo

                if (wtsflg == 1)
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);


                    }
                }
                

                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    fs.Write(bytes, 0, bytes.Length);
                }

                

            }
            catch(Exception ex)
            {
                MessageBox.Show("" + ex);

              
            }
        }


        private void Whatsapp(String Paths)
        {

        }

        private void reportViewer1_ReportExport(object sender, ReportExportEventArgs e)
        {
            try
            {
                whatsappflg = 0;
                e.Cancel = true;
                if (e.Extension.Name == "PDF")
                {
                    String deviceInfo = DeviceInfor();

                    reportViewer1.ExportDialog(e.Extension, deviceInfo);
                }

            }
            catch
            {

            }

        }


        private String DeviceInfor()
        {
            try
            {
                decimal width = 0;
                decimal height = 0;
                decimal tmp = 0;
                if (reportViewer1.GetPageSettings().Landscape == true)
                {
                    width = (decimal)(reportViewer1.GetPageSettings().PaperSize.Width) / 100;
                    height = (decimal)(reportViewer1.GetPageSettings().PaperSize.Height) / 100;

                    tmp = width;
                    width = height;
                    height = tmp;
                }
                else
                {
                    width = (decimal)(reportViewer1.GetPageSettings().PaperSize.Width) / 100;
                    height = (decimal)(reportViewer1.GetPageSettings().PaperSize.Height) / 100;
                }

                string deviceInfo =
                "<DeviceInfo>" +
                "  <OutputFormat>PDF</OutputFormat>" +
                string.Format("  <PageWidth>{0}in</PageWidth>", (width).ToString(System.Globalization.CultureInfo.CreateSpecificCulture("en-US"))) +
                string.Format("  <PageHeight>{0}in</PageHeight>", (height).ToString(System.Globalization.CultureInfo.CreateSpecificCulture("en-US"))) +
                string.Format("  <MarginTop>{0}in</MarginTop>", ((decimal)(reportViewer1.GetPageSettings().Margins.Top) / 100).ToString(System.Globalization.CultureInfo.CreateSpecificCulture("en-US"))) +
                string.Format("  <MarginLeft>{0}in</MarginLeft>", ((decimal)(reportViewer1.GetPageSettings().Margins.Left) / 100).ToString(System.Globalization.CultureInfo.CreateSpecificCulture("en-US"))) +
                string.Format("  <MarginRight>{0}in</MarginRight>", ((decimal)(reportViewer1.GetPageSettings().Margins.Right) / 100).ToString(System.Globalization.CultureInfo.CreateSpecificCulture("en-US"))) +
                string.Format("  <MarginBottom>{0}in</MarginBottom>", ((decimal)(reportViewer1.GetPageSettings().Margins.Bottom) / 100).ToString(System.Globalization.CultureInfo.CreateSpecificCulture("en-US"))) +
                "</DeviceInfo>";

                return deviceInfo;
            }
            catch
            {
                return "";
            }
        }

        private void btn_typeofprint_Click(object sender, EventArgs e)
        {
            using (PrintDialog printDialog = new PrintDialog())
            {
                // Allow the user to select copies and printer names
                printDialog.AllowSomePages = true;
                printDialog.ShowHelp = true;
                printDialog.UseEXDialog = true; // Modern dialog style on newer Windows versions

                // Optional: Set an initial default copy count if desired
                printDialog.PrinterSettings.Copies = 1;

                // 2. Show the dialog to the user
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    // Capture what the user selected
                    string selectedPrinterName = printDialog.PrinterSettings.PrinterName;
                    short selectedCopies = printDialog.PrinterSettings.Copies;
                    
                    try
                    {
                        // 3. Send the report viewer content to your custom print method 
                        // using the printer name and copy count chosen by the user
                        //PrintToPrinter(reportViewer1.LocalReport, selectedPrinterName, selectedCopies);

                        SaveOrPrintAllCopiesFast(reportViewer1.LocalReport, selectedCopies, selectedPrinterName);
                        // Pass the selected printer name, and it will compile all copies into one file, save it temporarily, send it to the printer, and keep your folder clean!

                        //MessageBox.Show($"Successfully sent {selectedCopies} copy/copies to '{selectedPrinterName}'.");
                    }
            
            catch (Exception ex)
                    {
                        MessageBox.Show("Printing error: " + ex.Message);
                    }
                }
            }
        }






        private List<Stream> _pageStreams;
        private int _printIndex;

        // =====================================================
        // ENTRY POINT
        //   printerName = null / "" / "PDF" / any "...PDF..." -> user chooses location, merged PDF saved
        //   printerName = real printer -> prints merged copies directly + silent backup PDF
        // =====================================================
        public void SaveOrPrintAllCopiesFast(LocalReport report, short copies,
                                             string printerName = null, bool keepRecord = true)
        {
            Cursor prevCursor = Cursor.Current;
            try
            {
                if (copies < 1) copies = 1;

                bool toPdf = string.IsNullOrWhiteSpace(printerName) ||
                             printerName.IndexOf("PDF", StringComparison.OrdinalIgnoreCase) >= 0;

                if (toPdf)
                {
                    // ---------- PDF: user chooses the location ----------
                    string chosenPath;
                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Filter = "PDF file (*.pdf)|*.pdf";
                        sfd.FileName = GetFileName();
                        sfd.InitialDirectory = GetBackupFolder();
                        if (sfd.ShowDialog() != DialogResult.OK) return;   // user cancelled
                        chosenPath = sfd.FileName;
                    }

                    Cursor.Current = Cursors.WaitCursor;
                    BuildMergedPdf(report, copies, chosenPath);
                    MessageBox.Show("PDF saved:\n" + chosenPath);
                }
                else
                {
                    // ---------- Printer: print first (fast) ----------
                    Cursor.Current = Cursors.WaitCursor;
                    PrintAllCopies(report, copies, printerName);

                    // ---------- Silent backup record ----------
                    if (keepRecord)
                    {
                        try
                        {
                            string paths = GetBackupFolder();

                            string safeInvoice = string.IsNullOrWhiteSpace(invoiceNo)
                                ? "Invoice"
                                : string.Concat(invoiceNo.Split(System.IO.Path.GetInvalidFileNameChars()));

                            string targetFilePath = System.IO.Path.Combine(paths,
                                safeInvoice + "_Manishee_" + DateTime.Now.ToString("ddMMyy_HHmmss") + "_AllCopies.pdf");

                            BuildMergedPdf(report, copies, targetFilePath);
                        }
                        catch (Exception ex)
                        {
                            // silent for the user; visible in the VS Output window while testing
                            Debug.WriteLine("Backup failed: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Report Processing Error:\n" + ex.Message);
            }
            finally
            {
                // show ORIGINAL again in the viewer
                try { report.SetParameters(new ReportParameter("CopyType", "1")); } catch { }
                Cursor.Current = prevCursor;
            }
        }

        // =====================================================
        // HELPERS
        // =====================================================
        private string GetFileName()
        {
            string safeInvoice = string.IsNullOrWhiteSpace(invoiceNo)
                ? "Invoice"
                : string.Concat(invoiceNo.Split(System.IO.Path.GetInvalidFileNameChars()));

            return safeInvoice + "_Manishee_" + DateTime.Now.ToString("ddMMyy_HHmmss") + "_AllCopies.pdf";
        }

        // Pathwtsapp if writable, otherwise Documents\Invoices
        private string GetBackupFolder()
        {
            string paths = Pathwtsapp;
            try
            {
                if (string.IsNullOrWhiteSpace(paths)) throw new Exception("empty path");
                Directory.CreateDirectory(paths);

                string testFile = System.IO.Path.Combine(paths, Guid.NewGuid().ToString("N") + ".tmp");
                File.WriteAllText(testFile, "x");
                File.Delete(testFile);
                return paths;
            }
            catch
            {
                paths = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Invoices");
                Directory.CreateDirectory(paths);
                return paths;
            }
        }

        // Same width, height and margins for PDF and printer output
        private string BuildDeviceInfo(string format)
        {
            PageSettings page = reportViewer1.GetPageSettings();
            CultureInfo us = CultureInfo.CreateSpecificCulture("en-US");

            decimal width = (decimal)page.PaperSize.Width / 100;
            decimal height = (decimal)page.PaperSize.Height / 100;
            if (page.Landscape) { decimal t = width; width = height; height = t; }

            return
                "<DeviceInfo><OutputFormat>" + format + "</OutputFormat>" +
                "<PageWidth>" + width.ToString(us) + "in</PageWidth>" +
                "<PageHeight>" + height.ToString(us) + "in</PageHeight>" +
                "<MarginTop>" + ((decimal)page.Margins.Top / 100).ToString(us) + "in</MarginTop>" +
                "<MarginLeft>" + ((decimal)page.Margins.Left / 100).ToString(us) + "in</MarginLeft>" +
                "<MarginRight>" + ((decimal)page.Margins.Right / 100).ToString(us) + "in</MarginRight>" +
                "<MarginBottom>" + ((decimal)page.Margins.Bottom / 100).ToString(us) + "in</MarginBottom>" +
                "</DeviceInfo>";
        }

        // =====================================================
        // PDF: render every copy, merge page by page, save to path
        // =====================================================
        private void BuildMergedPdf(LocalReport report, short copies, string targetFilePath)
        {
            string deviceInfo = BuildDeviceInfo("PDF");

            List<byte[]> pdfList = new List<byte[]>();
            for (int i = 1; i <= copies; i++)
            {
                report.SetParameters(new ReportParameter("CopyType", i.ToString()));
                pdfList.Add(report.Render("PDF", deviceInfo));
            }

            List<MemoryStream> streams = new List<MemoryStream>();
            try
            {
                using (PdfDocument output = new PdfDocument())
                {
                    foreach (byte[] bytes in pdfList)
                    {
                        MemoryStream ms = new MemoryStream(bytes);
                        streams.Add(ms);
                        PdfDocument input = PdfReader.Open(ms, PdfDocumentOpenMode.Import);
                        for (int p = 0; p < input.PageCount; p++)
                            output.AddPage(input.Pages[p]);
                    }
                    output.Save(targetFilePath);
                }
            }
            finally
            {
                foreach (MemoryStream s in streams) s.Dispose();
            }
        }

        // =====================================================
        // PRINT: EMF pages in memory -> printer (one merged job)
        // =====================================================
        private Stream CreateStream(string name, string fileNameExtension,
                                    Encoding encoding, string mimeType, bool willSeek)
        {
            Stream s = new MemoryStream();
            _pageStreams.Add(s);
            return s;
        }

        private void PrintAllCopies(LocalReport report, short copies, string printerName)
        {
            _pageStreams = new List<Stream>();
            try
            {
                string deviceInfo = BuildDeviceInfo("EMF");
                Warning[] warnings;

                for (int i = 1; i <= copies; i++)
                {
                    report.SetParameters(new ReportParameter("CopyType", i.ToString()));
                    report.Render("IMAGE", deviceInfo, CreateStream, out warnings);
                }

                foreach (Stream s in _pageStreams) s.Position = 0;
                _printIndex = 0;

                PageSettings vp = reportViewer1.GetPageSettings();

                using (PrintDocument pd = new PrintDocument())
                {
                    pd.PrinterSettings.PrinterName = printerName;
                    if (!pd.PrinterSettings.IsValid)
                        throw new Exception("Printer not found: " + printerName);

                    pd.PrinterSettings.PrintToFile = false;
                    pd.PrinterSettings.Copies = 1;   // all copies are already inside the job

                    pd.DefaultPageSettings.PaperSize = vp.PaperSize;
                    pd.DefaultPageSettings.Landscape = vp.Landscape;
                    // report margins are already inside each rendered page
                    pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                    pd.PrintController = new StandardPrintController();

                    pd.PrintPage += (sender, ev) =>
                    {
                        using (Metafile pageImage = new Metafile(_pageStreams[_printIndex]))
                        {
                            Rectangle rect = new Rectangle(
                                ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                                ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                                ev.PageBounds.Width,
                                ev.PageBounds.Height);

                            ev.Graphics.FillRectangle(Brushes.White, rect);
                            ev.Graphics.DrawImage(pageImage, rect);
                        }
                        _printIndex++;
                        ev.HasMorePages = _printIndex < _pageStreams.Count;
                    };

                    pd.Print();
                }
            }
            finally
            {
                foreach (Stream s in _pageStreams) s.Dispose();
                _pageStreams = null;
            }
        }













    }
}
