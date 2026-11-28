// Initial version Created By : Moosa
// Initial version Creattion Date :
// Last version Created By : Moosa
// Last version Creattion Date :
//************************Bug detail**********************
//Bug No                    Bug Detail
//0                         //4-11-2023



using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Linq;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Services.Description;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace Manishee
{
    public partial class frm_transaction_import : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        IAccountMaster iaccmas = new AccountMasterClass();
        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;
        Excel.Range range;
        string filePath = string.Empty;
        String chkconnstr = "";
       

        List<VnumFinidVindex> withVno = new List<VnumFinidVindex>();

        List<VnumFinidVindexExists> withVnoExists = new List<VnumFinidVindexExists>();

        String customtable = "";
        String transaction_salesinvoicesettings = "fl_salesinvoicetransactionsettings";
        String screenfootertable = "fl_screenfooter";
        String headerposttable = "fl_headerpost";
        String attachheadertable = "fl_attachheader";
        String form_name = "Transction Import:";

        String extratables = "";
        public frm_transaction_import()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            string str;
            int rCnt;
            int cCnt;
            int rw = 0;
            int cl = 0;



            

                    try
                    {

                        xlApp = new Excel.Application();
                        xlWorkBook = xlApp.Workbooks.Open(filePath, 0, true, 5, "", "", true, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                        xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

                        range = xlWorkSheet.UsedRange;
                        rw = range.Rows.Count;
                        cl = range.Columns.Count;

                        if ((rw==1) || (rw==0))
                        {
                            MessageBox.Show("No Data Found", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }


                        progressBar1.Minimum = 0;
                        progressBar1.Maximum = rw;
                        progressBar1.Value = 0;

                        try
                        {
                            dgv_import.Rows.Clear();
                        }
                        catch { }

                        for (int i = 0; i <= rw - 2; i++)
                        {

                            var row = new DataGridViewRow();

                            dgv_import.Rows.Add(row);
                        }

                        for (rCnt = 2; rCnt <= rw; rCnt++)
                        {
                            
                            for (cCnt = 1; cCnt <= cl; cCnt++)
                            {
                               
                                String columnname = "";
                                columnname = (string)(range.Cells[1, cCnt] as Excel.Range).Value2.ToString();

                                if (columnname == "voucher type")
                                {
                                    columnname = "fvouchertype";
                                }
                                else if (columnname == "voucher no")
                                {
                                    columnname = "fvoucherno";
                                }
                                else if (columnname == "financial year")
                                {
                                    columnname = "ffinid";
                                }
                                else if (columnname == "Product")
                                {
                                    columnname = "fproduct";
                                }
                                else if (columnname == "Date")
                                {
                                    columnname = "fdate";
                                }
                                else if (columnname == "Due Date")
                                {
                                    columnname = "fduedate";
                                }
                                else if (columnname == "Narration")
                                {
                                    columnname = "fcustomerorderno";
                                }
                                else if (columnname == "Costcenter")
                                {
                                    columnname = "fcostcenter";
                                }
                                else if (columnname == "Warehouse")
                                {
                                    columnname = "fwarehouse";
                                }
                                else if (columnname == "DebitAcc")
                                {
                                    columnname = "fdebitacc";
                                }
                                else if (columnname == "CreditAcc")
                                {
                                    columnname = "fcreditacc";
                                }
                                else if (columnname == "Tax")
                                {
                                    columnname = "ftax";
                                }
                                else if (columnname == "Currency")
                                {
                                    columnname = "fcurrency";
                                }
                                else if (columnname == "Update Stock")
                                {
                                    columnname = "finvupdate";
                                }
                                else if (columnname == "customer order date")
                                {
                                    columnname = "fcustomerorderdate";
                                }
                                else
                                {
                                    if (columnname == "Unit")
                                    {
                                        columnname = "funit";
                                    }
                                    else if (columnname == "Qty")
                                    {
                                        columnname = "fqty";
                                    }
                                    else if (columnname == "Rate")
                                    {
                                        columnname = "frate";
                                    }
                                    else if (columnname == "Gross")
                                    {
                                        columnname = "fgross";
                                    }
                                    else if (columnname == "Discount")
                                    {
                                        columnname = "fdisper";
                                    }
                                    else if (columnname == "Packing")
                                    {
                                        columnname = "fpackingper";
                                    }
                                    else if (columnname == "Frieight")
                                    {
                                        columnname = "ffreightper";
                                    }
                                    else if (columnname == "cgst")
                                    {
                                        columnname = "fcgstper";
                                    }
                                    else if (columnname == "sgst")
                                    {
                                        columnname = "fsgstper";
                                    }
                                    else if (columnname == "igst")
                                    {
                                        columnname = "figstper";
                                    }
                                    else
                                    {
                                        if (columnname == "fscreenper0")
                                        {
                                            columnname = "fscreenper0";
                                        }
                                        else if (columnname == "fscreenper1")
                                        {
                                            columnname = "fscreenper1";
                                        }
                                        else if (columnname == "fscreenper2")
                                        {
                                            columnname = "fscreenper2";
                                        }
                                        else if (columnname == "fscreenper3")
                                        {
                                            columnname = "fscreenper3";
                                        }
                                        else if (columnname == "Roff")
                                        {
                                            columnname = "fscreenvalue15";
                                        }
                                    }
                                }
                                try
                                {
                                    str = "";
                                    str = (string)(range.Cells[rCnt, cCnt] as Excel.Range).Value2.ToString();

                                    if ((columnname == "fdate") || (columnname == "fduedate") || (columnname == "fcustomerorderdate"))
                                    {
                                        //double myOADate = double.Parse(str);
                                        //DateTime myDate = DateTime.FromOADate(myOADate);

                                        str = Convert.ToDateTime(str).ToString("dd-MM-yyyy");

                                        

                                    }

                                    
                                    
                                    dgv_import.Rows[rCnt - 2].Cells["" + columnname + ""].Value = str.Trim();
                                    progressBar1.Value = rCnt;

                                }
                                catch { 
                                
                                }
                            }



                        }

                        xlWorkBook.Close(true, null, null);
                        xlApp.Quit();

                        Marshal.ReleaseComObject(xlWorkSheet);
                        Marshal.ReleaseComObject(xlWorkBook);
                        Marshal.ReleaseComObject(xlApp);

                        MessageBox.Show("Data Loaded", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;

                    }
                    catch
                    {
                       
                        MessageBox.Show("Data Cannot be Loaded", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                
        

                
            
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            if (cmb_master.SelectedIndex ==-1)
            {
                MessageBox.Show("Select Transaction", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            
            string fileExt = string.Empty;

            OpenFileDialog file = new OpenFileDialog(); //open dialog to choose file  
            if (file.ShowDialog() == System.Windows.Forms.DialogResult.OK) //if there is a file choosen by the user  
            {
                filePath = file.FileName; //get the path of the file  
                fileExt = Path.GetExtension(filePath); //get the file extension  



                if (fileExt.CompareTo(".xls") == 0 || fileExt.CompareTo(".xlsx") == 0)
                {
                  

                    LoadData();


                    
                }

                else
                    MessageBox.Show("Invalid Excel File", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }


             


        }

        

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btn_save_Click_1(object sender, EventArgs e)
        {
            byte[] fimag1 = icomon.ImageToStream(pic_logo);
            int cnt = 0;
            int i = 0;
            cnt = dgv_import.Rows.Count-2;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = cnt;
            progressBar1.Value = 0;

            withVno.Clear();

            withVnoExists.Clear();

            int cmbvouchertype = 0;
            try
            {
                cmbvouchertype = int.Parse(cmb_master.SelectedValue.ToString());
            }
            catch
            {
                cmbvouchertype = 0;
            }

            if (cmbvouchertype <= 0)
            {
                MessageBox.Show("Please select voucher", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cmb_master.Focus();

                return;
            }

            customtable = "fl_customheader" + cmbvouchertype + "";
            extratables = "fl_extrabody" + cmbvouchertype + "";

            String inventorysign = "";
            String accsign = "";


            int maintain_warehousewise_stock = 0;

            maintain_warehousewise_stock = icomon.Getinventorysetting("fenablewarehousestock");

            for (i = 0; i <= cnt; i++) //Validation and Already Transaction Inserted Validation
            {

                String vouchertype = "";
                int vouchertypeint = 0;
                String voucherno = "";
                String finyear = "";
                int finyearint = 0;

                String prodid = "";
                int prodidint = 0;

                String Date = "";
                String DueDate = "";
                String debitacc = "";
                int debitaccint = 0;
                String creditacc = "";
                int creditaccint = 0;

                String Qty = "";
                Double QtyDouble = 0;
                String warehouse = "";
                int warehouseint = 0;

                try
                {
                    vouchertype = dgv_import.Rows[i].Cells["fvouchertype"].Value.ToString().Trim();
                }
                catch { }

                if (vouchertype == "")
                {
                    MessageBox.Show("voucher type Cannot be Empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                try
                {
                    vouchertypeint = icomon.GetVoucherTypeUsingName(vouchertype, "fl_vouchertypes");
                }
                catch
                {
                    vouchertypeint = 0;
                }

                if (vouchertypeint == 0)
                {
                    MessageBox.Show("voucher type Cannot be Found", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                if (vouchertypeint != cmbvouchertype)
                {
                    MessageBox.Show("Selected voucher type and Save voucher type not equal", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }


                int voucherindexflg = 0;
                int opstockchk = 0;
                int billnoflg = 0;
                if ((vouchertypeint >= 201) && (vouchertypeint < 301))
                {
                    voucherindexflg = 1;
                    opstockchk = 1;
                }
                else if ((vouchertypeint >= 301) && (vouchertypeint < 401))
                {
                    voucherindexflg = 1;
                }
                else if ((vouchertypeint >= 1001) && (vouchertypeint < 1101))
                {
                    voucherindexflg = 1;
                }
                else if ((vouchertypeint >= 1) && (vouchertypeint < 101))
                {
                    billnoflg = 1;
                }
                try
                {
                    voucherno = dgv_import.Rows[i].Cells["fvoucherno"].Value.ToString().Trim();
                }
                catch { }

                if (voucherno == "")
                {
                    MessageBox.Show("voucher no Cannot be Empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                try
                {

                    finyear = dgv_import.Rows[i].Cells["ffinid"].Value.ToString().Trim();
                }
                catch { }

                if (finyear == "")
                {
                    MessageBox.Show("Financial year cannot be empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                try
                {
                    finyearint = icomon.GetMasterIdUsingName(finyear, "fl_finacialyear");
                }
                catch { finyearint = 0; }

                if (finyearint == 0)
                {
                    MessageBox.Show("Financial Year Cannot be Found", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                try
                {
                    prodid = dgv_import.Rows[i].Cells["fproduct"].Value.ToString().Trim();
                }
                catch { }

                if (prodid == "")
                {
                    MessageBox.Show("Product Cannot be Empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                try
                {
                    prodidint = icomon.GetMasterIdUsingName(prodid, "fl_productmaster");
                }
                catch { prodidint = 0; }

                if (prodidint == 0)
                {
                    MessageBox.Show("Product Not Found", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                try
                {
                    Date = dgv_import.Rows[i].Cells["fdate"].Value.ToString().Trim();
                }
                catch { }

                try
                {


                    Date = Date.Substring(0, 10);

                    String day = Date.Substring(0, 2);
                    String mon = Date.Substring(3, 2);
                    String yr = Date.Substring(6, 4);

                    Date = "" + yr + "-" + mon + "-" + day + "";


                    try
                    {
                        DateTime invoiceDate = DateTime.ParseExact(Date,"yyyy-MM-dd",CultureInfo.InvariantCulture);
                        DateTime currentDate = DateTime.Today;



                        // =====================================================
                        // CHECK INVOICE DATE WITH CURRENT DATE
                        // =====================================================

                        if (invoiceDate > currentDate)
                        {
                            MessageBox.Show(
                                "" + dgv_import.Columns["fdate"].ToString() + " cannot be a future date.",
                                "Invalid Date",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            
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
                }
                catch
                {
                    Date = "";
                }

                if (Date == "")
                {
                    MessageBox.Show("Date Cannot be Empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                int finyid = int.Parse(frm_main.instance.lbl_finid.Text);

                if(finyid!= finyearint)
                {
                    MessageBox.Show("Financial year not matched", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (opstockchk == 1)
                {
                    int fromyear = icomon.GetFinFromYear(finyid.ToString(), "fl_finacialyear");

                    if (Date != ""+ fromyear + "-03-31")
                    {
                        MessageBox.Show("Last financial year date only "+ fromyear + "-03-31 in date column", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                try
                {
                    DueDate = dgv_import.Rows[i].Cells["fduedate"].Value.ToString().Trim();
                }
                catch { }

                try
                {


                    DueDate = DueDate.Substring(0, 10);

                    String day = DueDate.Substring(0, 2);
                    String mon = DueDate.Substring(3, 2);
                    String yr = DueDate.Substring(6, 4);

                    DueDate = "" + yr + "-" + mon + "-" + day + "";
                }
                catch
                {
                    DueDate = "";
                }

                if (voucherindexflg != 1)
                {
                    if (DueDate != "")
                    {
                        try
                        {
                            DateTime invdueDate = DateTime.ParseExact(DueDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);


                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "DueDate Error\r\n\r\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            return;
                        }
                    }

                    if (DueDate == "")
                    {
                        MessageBox.Show("DueDate Cannot be Empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    String datechk = icomon.DateDueDate(Date, DueDate);
                    if (datechk != "")
                    {
                        MessageBox.Show("Date cannot be greater than DueDate", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    String currcy = "";
                    try
                    {
                        currcy = dgv_import.Rows[i].Cells["fcurrency"].Value.ToString().Trim();
                    }
                    catch 
                    {
                        currcy = "";
                    }

                    if (currcy == "")
                    {
                        MessageBox.Show("Currency Cannot be Empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }


                    
                }


                String unit = "";
                try
                {
                    unit = dgv_import.Rows[i].Cells["funit"].Value.ToString().Trim();
                }
                catch
                {
                    unit = "";
                }

                int unitint = 0;
                try
                {
                    unitint = icomon.GetMasterIdUsingName(unit, "fl_unitsmaster");
                }
                catch
                {
                    unitint = 0;
                }

                if (unit != "")
                {
                    if (unitint == 0)
                    {
                        MessageBox.Show("Please Check Product Unit For " + prodid + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                    else
                    {
                        DataTable dts = icomon.GetUnitProduct("flview_unitlist", "Count(*) as Count", prodidint, unitint, "");
                        try
                        {
                            String unitcnt = "";
                            try
                            {
                                unitcnt = dts.Rows[0]["Count"].ToString();
                            }
                            catch
                            {
                                unitcnt = "";
                            }

                            if ((unitcnt == "") || (unitcnt == "0"))
                            {
                                MessageBox.Show("Please Check Product Unit For " + prodid + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                return;
                            }
                        }
                        catch
                        {
                            MessageBox.Show("Please Check Product Unit For " + prodid + "", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                    }

                }

                try
                {
                    debitacc = dgv_import.Rows[i].Cells["fdebitacc"].Value.ToString().Trim();
                }
                catch { }

                if (voucherindexflg != 1)
                {
                    if (debitacc == "")
                    {
                        MessageBox.Show("Debitacc Cannot be Empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }

                    try
                    {
                        debitaccint = icomon.GetMasterIdUsingName(debitacc, "fl_customermaster");
                    }
                    catch { debitaccint = 0; }

                }

                

                if (voucherindexflg != 1)
                {

                    if (debitaccint == 0)
                    {
                        MessageBox.Show("Debitacc Not Found", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    DataTable trasset = icomon.Gettransactionsettings("fdebitAccdef", "fl_salesinvoicetransactionsettings", int.Parse(cmb_master.SelectedValue.ToString()));

                    if (trasset.Rows.Count > 0)
                    {
                        String groupchk = trasset.Rows[0]["fdebitAccdef"].ToString();

                        if (groupchk != "0")
                        {
                          int finddefacc= icomon.LoadChainGroupForTransactionImport(groupchk, "flview_accountmaster", "fl_customermaster", "CustomerSearch", debitaccint);

                            if((finddefacc==0) || (finddefacc == -1))
                            {
                                MessageBox.Show("Debitacc not found in group", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                        }
                    }

                }

                try
                {
                    creditacc = dgv_import.Rows[i].Cells["fcreditacc"].Value.ToString().Trim();
                }
                catch { }

                if (voucherindexflg != 1)
                {
                    if (creditacc == "")
                    {
                        MessageBox.Show("Creditacc Cannot be Empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }


                    try
                    {
                        creditaccint = icomon.GetMasterIdUsingName(creditacc, "fl_customermaster");
                    }
                    catch { creditaccint = 0; }

                    
                        if (creditaccint == 0)
                        {
                            MessageBox.Show("Creditacc Not Found", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }


                        if (debitaccint == creditaccint)
                        {
                            MessageBox.Show("DebitAcc and Creditacc are Same,Please Change", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }

                    DataTable trasset = icomon.Gettransactionsettings("fcreditAccdef", "fl_salesinvoicetransactionsettings", int.Parse(cmb_master.SelectedValue.ToString()));

                    if (trasset.Rows.Count > 0)
                    {
                        String groupchk = trasset.Rows[0]["fcreditAccdef"].ToString();

                        if (groupchk != "0")
                        {
                            int credefacc = icomon.LoadChainGroupForTransactionImport(groupchk, "flview_accountmaster", "fl_customermaster", "CustomerSearch", creditaccint);

                            if ((credefacc == 0) || (credefacc == -1))
                            {
                                MessageBox.Show("Creditacc not found in group", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                        }
                    }

                }

                if (billnoflg == 1)
                {
                    String billno = "";
                    try
                    {
                        billno = dgv_import.Rows[i].Cells["fcustomerorderno"].Value.ToString().Trim();
                    }
                    catch { }

                    if (billno == "")
                    {
                        MessageBox.Show("Narration or Bill no cannot be empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    String billdate = "";
                    try
                    {
                        billdate = dgv_import.Rows[i].Cells["fcustomerorderdate"].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {


                        billdate = billdate.Substring(0, 10);

                        String day = billdate.Substring(0, 2);
                        String mon = billdate.Substring(3, 2);
                        String yr = billdate.Substring(6, 4);

                        billdate = "" + yr + "-" + mon + "-" + day + "";
                    }
                    catch
                    {
                        billdate = "";
                    }

                    if (billdate == "")
                    {
                        MessageBox.Show("Customer Order Date or Bill Date cannot be empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    else
                    {
                        try
                        {
                            DateTime invdueDate = DateTime.ParseExact(billdate, "yyyy-MM-dd", CultureInfo.InvariantCulture);


                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "Customer Order Date or Bill Date Error\r\n\r\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            return;
                        }
                    }
                }

                


                try
                {
                    warehouse = dgv_import.Rows[i].Cells["fwarehouse"].Value.ToString().Trim();
                }
                catch { }

                try
                {
                    warehouseint = icomon.GetMasterIdUsingName(warehouse, "fl_warehouse");
                }
                catch { warehouseint = 0; }




                String updstock = "";
                try
                {
                    updstock = dgv_import.Rows[i].Cells["finvupdate"].Value.ToString().Trim();
                }
                catch
                {
                    updstock = "";
                }

                updstock = icomon.ToUpperCharacter(updstock);

                if ((updstock != "YES") && (updstock != "NO"))
                {
                    MessageBox.Show("" + dgv_import.Columns["finvupdate"].HeaderText + " is not yes or no", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }


                if (updstock == "YES")
                {
                    if (maintain_warehousewise_stock == 1)
                    {
                        if (warehouseint == 0)
                        {
                            MessageBox.Show("Please Enter Warehouse", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                    }
                    else
                    {
                        if (warehouseint != 0)
                        {
                            MessageBox.Show("Please Remove Warehouse", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return;
                        }
                    }
                }

                try
                {
                    Qty = dgv_import.Rows[i].Cells["fqty"].Value.ToString().Trim();
                }
                catch { }

                try
                {
                    QtyDouble = Convert.ToDouble(Qty);
                }
                catch { QtyDouble = 0; }


                if (QtyDouble == 0)
                {
                    MessageBox.Show("Qty Cannot be Empty", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                
                

                int hid = icomon.GetheaderID(voucherno, vouchertypeint, finyearint);

                if (hid <= 0)//Already Transaction Not Inserted
                {
                    VnumFinidVindex element = withVno.FirstOrDefault(s => (s.vno == voucherno) && (s.ffinid == finyearint) && (s.vindex == vouchertypeint));

                    if (element != null)
                    {
                        continue;

                    }

                    withVno.Add(new VnumFinidVindex { vno = voucherno, ffinid = finyearint, vindex = vouchertypeint, finyearname = finyear });
                }
                else if (hid > 0)//Already Transaction Inserted
                {
                    withVnoExists.Add(new VnumFinidVindexExists { vno = voucherno, ffinid = finyearint, vindex = vouchertypeint, finyearname = finyear });
                }
            }

            int insflg = 0;
            
            // 
            for (i = 0; i <= cnt; i++) //Insert Transaction Table
            {
                String vouchertype = "";
                int vouchertypeint = 0;
                String voucherno = "";
                String finyear = "";
                int finyearint = 0;
                String prodid = "";
                int prodidint = 0;
                String  Date = "";
                
                String debitacc = "";
                String creditacc = "";
                String customerorderno = "";
                String customerorderdate = "";
                String unit = "";
                int unitint = 0;
                String tax = "";
                String Qty = "";
                Double QtyDouble = 0;
                String Rate = "";
                String Gross = "";
                String costcenter = "";
                String warehouse = "";
                int costcenterint = 0;
                int warehouseint = 0;


                String version = "Manishee " + frm_main.instance.lbl_versioncontrol.Text;
                int Nofitems = 0;
                String currency = "";
                int fcurrencyint = 0;
                int userid = 0; 
                int roleid = 0; 
                int authorflag1 = 0; 
                int authorflag2 = 0; 
                int authorflag3 = 0;

                int appr0 = 0; 
                int appr1 = 0; 
                int appr2 = 0; 
                int appr3 = 0; 
                int appr4 = 0; 
                int appr5 = 0;

                Double fffgross = 0; 
                Double taxable = 0; 
                Double finvoicetot = 0;

                int fscreeno = 0; 
                int isprint = 0; 
                int printlayoutno = 0;

                String computername = "";

                String customcolname = "";
                String customcolvalue = "";
                String upcuscolnwval = "";
                String comma = ",";

                String insertper = "";
                String insertvalue = "";
                String upfootperval = "";

                String accpostcolname = "";
                String accpostvalue = "";
                String accpostupdate = "";



                int seqid = 0;
                int compid = 0;
                String duedate = "";
                //int customer = 0;
                //int account = 0;
                int debitaccint = 0;
                int creditaccint = 0;

                Double debitamount = 0;
                Double creditamount = 0;

                int shiptoid = 0;
                int acctype = 0;
                int taxpayer = 0;
                int businesstype = 0;
                int state = 0;

                Double limit = 0;
                int creddays = 0;


                int producttype = 0;
                int productcategory = 0;
                int valuationmethd = 0;
                int pricebooid = 0;

                int paymtterms = 0;
                int counter = 0;
                int brand = 0;
                int agent = 0;
                int productloc = 0;
                int salesman = 0;
                int medicalcategory = 0;
                int schedule = 0;
                int pharmacology = 0;
                int formulation = 0;
                int manufacturer = 0;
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
                int billoff = 0;
                int finanupdate = 0;
                int finanvupdate = 0;
                int suspendflag = 3;
                int schemeid = 0;
                int serialnoid = 0;
                int reservid = 0;
                int reservflag = 0;

                Double exchanggerate = 0;

                int makereceipt = 0;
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
                int taxint = 0;

                int firstrowflags = 1;

                Double conv = 0;
                int baseunit = 0;

                Double qty = 0;
                Double qty2 = 0;
                Double postqty = 0;
                Double freeqty = 0;
                Double mrp = 0;

                int isinclusivetax = 0;

                Double ffrate = 0;
                Double ffgross = 0;

                int customid = 0;
                int screenid = 0;
                int custombid = 0;
                int batchid = 0;

                Double stockvalue = 0;
                Double avgrate = 0;
                int bid = 0;
                int maxbid = 0;
                int rid = 0;

                String perscreendata = "";
                String valscreendata = "";

                String extracolname = "";
                String extracolvalue = "";

                DateTime currendt = DateTime.Now;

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

                try
                {
                    computername = System.Windows.Forms.SystemInformation.ComputerName.ToString();
                }
                catch
                {
                    computername = "";
                }
                
                try
                {

                    try
                    {
                        vouchertype = dgv_import.Rows[i].Cells["fvouchertype"].Value.ToString().Trim();
                    }
                    catch { }

                   

                    try
                    {
                        vouchertypeint = icomon.GetVoucherTypeUsingName(vouchertype, "fl_vouchertypes");
                    }
                    catch
                    {
                        vouchertypeint = 0;
                    }

                   
                    int voucherindexflg = 0;

                    if ((vouchertypeint >= 201) && (vouchertypeint < 301))
                    {
                        voucherindexflg = 1;
                    }
                    else if ((vouchertypeint >= 301) && (vouchertypeint < 401))
                    {
                        voucherindexflg = 1;
                    }
                    else if ((vouchertypeint >= 1001) && (vouchertypeint < 1101))
                    {
                        voucherindexflg = 1;
                    }

                    try
                    {
                        voucherno = dgv_import.Rows[i].Cells["fvoucherno"].Value.ToString().Trim();
                    }
                    catch { }

                    
                    try
                    {

                        finyear = dgv_import.Rows[i].Cells["ffinid"].Value.ToString().Trim();
                    }
                    catch { }

                   

                    try
                    {
                        finyearint = icomon.GetMasterIdUsingName(finyear, "fl_finacialyear");
                    }
                    catch { finyearint = 0; }

                   

                    try
                    {
                        prodid = dgv_import.Rows[i].Cells["fproduct"].Value.ToString().Trim();
                    }
                    catch { }

                   

                    try
                    {
                        prodidint = icomon.GetMasterIdUsingName(prodid, "fl_productmaster");
                    }
                    catch { prodidint = 0; }

                    


                    try
                    {
                        Date = dgv_import.Rows[i].Cells["fdate"].Value.ToString().Trim();
                    }
                    catch { }


                    try
                    {


                        Date = Date.Substring(0, 10);

                        String day = Date.Substring(0, 2);
                        String mon = Date.Substring(3, 2);
                        String yr = Date.Substring(6, 4);

                        Date = "" + yr + "-" + mon + "-" + day + "";
                    }
                    catch
                    {
                        Date = "";
                    }
                    

                    
                    try
                    {
                        duedate = dgv_import.Rows[i].Cells["fduedate"].Value.ToString().Trim();
                    }
                    catch { }

                    



                    try
                    {
                        customerorderdate = dgv_import.Rows[i].Cells["fcustomerorderdate"].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {


                        customerorderdate = customerorderdate.Substring(0, 10);

                        String day = customerorderdate.Substring(0, 2);
                        String mon = customerorderdate.Substring(3, 2);
                        String yr = customerorderdate.Substring(6, 4);

                        customerorderdate = "" + yr + "-" + mon + "-" + day + "";
                    }
                    catch
                    {
                        customerorderdate = "";
                    }


                    
                        
                        try
                        {

                            if (duedate == "")
                            {
                                
                                duedate = currendt.Date.ToString("dd-MM-yyyy");

                                duedate = duedate.Substring(0, 10);

                                String day = duedate.Substring(0, 2);
                                String mon = duedate.Substring(3, 2);
                                String yr = duedate.Substring(6, 4);

                                duedate = "" + yr + "-" + mon + "-" + day + "";
                            }
                            else
                            {
                                duedate = duedate.Substring(0, 10);

                                String day = duedate.Substring(0, 2);
                                String mon = duedate.Substring(3, 2);
                                String yr = duedate.Substring(6, 4);

                                duedate = "" + yr + "-" + mon + "-" + day + "";
                            }
                            
                        }
                        catch
                        {
                            duedate = "";
                        }

                        try
                        {

                            if (customerorderdate == "")
                            {
                                
                                customerorderdate = currendt.Date.ToString("dd-MM-yyyy");

                                customerorderdate = customerorderdate.Substring(0, 10);

                                String day = customerorderdate.Substring(0, 2);
                                String mon = customerorderdate.Substring(3, 2);
                                String yr = customerorderdate.Substring(6, 4);

                                customerorderdate = "" + yr + "-" + mon + "-" + day + "";
                            }
                            else
                            {
                                customerorderdate = customerorderdate.Substring(0, 10);

                                String day = customerorderdate.Substring(0, 2);
                                String mon = customerorderdate.Substring(3, 2);
                                String yr = customerorderdate.Substring(6, 4);

                                customerorderdate = "" + yr + "-" + mon + "-" + day + "";
                            }
                            
                        }
                        catch
                        {
                            customerorderdate = "";
                        }

                    

                    try
                    {
                        debitacc = dgv_import.Rows[i].Cells["fdebitacc"].Value.ToString().Trim();
                    }
                    catch { }

                   

                    try
                    {
                        debitaccint = icomon.GetMasterIdUsingName(debitacc, "fl_customermaster");
                    }
                    catch { debitaccint = 0; }

                    if (debitaccint != 0)
                    {
                        int acctye = icomon.GetSavedDeatilsMasterActype(debitaccint, "flview_accountmaster");

                        if ((acctye == 7) || (acctye == 8) || (acctye == 9))
                        {
                            DataTable trasset = icomon.Gettransactionsettings("fupdatefinance", "fl_salesinvoicetransactionsettings", int.Parse(cmb_master.SelectedValue.ToString()));

                            if (trasset.Rows.Count > 0)
                            {
                                String chkupfinflg = trasset.Rows[0]["fupdatefinance"].ToString();

                                if (chkupfinflg == "1")
                                {
                                    finanupdate = 1;
                                }
                            }

                                
                        }
                    }

                    try
                    {
                        creditacc = dgv_import.Rows[i].Cells["fcreditacc"].Value.ToString().Trim();
                    }
                    catch { }

                    

                    try
                    {
                        creditaccint = icomon.GetMasterIdUsingName(creditacc, "fl_customermaster");
                    }
                    catch { creditaccint = 0; }

                    try
                    {
                        customerorderno = dgv_import.Rows[i].Cells["fcustomerorderno"].Value.ToString().Trim();
                    }
                    catch {  }


                    

                    String updstock = "";
                    try
                    {
                        updstock = dgv_import.Rows[i].Cells["finvupdate"].Value.ToString().Trim();
                    }
                    catch
                    {
                        updstock = "";
                    }

                    updstock = icomon.ToUpperCharacter(updstock);

                    if (updstock == "YES")
                    {
                        finanvupdate = 1;
                    }
                    else
                    {
                        finanvupdate = 0;
                    }

                    try
                    {
                        costcenter = dgv_import.Rows[i].Cells["fcostcenter"].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        costcenterint = icomon.GetMasterIdUsingName(costcenter, "fl_costcentermaster");
                    }
                    catch { costcenterint = 0; }


                    try
                    {
                        warehouse = dgv_import.Rows[i].Cells["fwarehouse"].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        warehouseint = icomon.GetMasterIdUsingName(warehouse, "fl_warehouse");
                    }
                    catch { warehouseint = 0; }


                    try
                    {
                        unit = dgv_import.Rows[i].Cells["funit"].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        unitint = icomon.GetMasterIdUsingName(unit, "fl_unitsmaster");
                    }
                    catch { unitint = 0; }

                    baseunit = icomon.GetUnitForProduct(prodidint, "funit1");//baseunit

                    if (unit != "")
                    {
                        
                        if (unitint != 0)
                        {
                            DataTable dts = icomon.GetUnitProduct("flview_unitlist", "Max(Name) as Name,Unit", prodidint, unitint, "group by Unit");
                            try
                            {
                                String unitcnt = "";
                                try
                                {
                                    unitcnt = dts.Rows[0]["Count"].ToString();
                                }
                                catch
                                {
                                    unitcnt = "";
                                }

                                if ((unitcnt != ""))
                                {
                                    if ((unitcnt == "funit1") || (unitcnt == "funit2") || (unitcnt == "funit3"))
                                    {
                                        conv = 1;
                                    }
                                    else
                                    {
                                        conv = icomon.GetUnitConvRateTI("fl_unitconversion", unitcnt + "rate", prodidint, "");

                                        if (conv <= 0)
                                        {
                                            conv = 1;
                                        }
                                    }
                                    
                                }
                            }
                            catch
                            {
                                
                            }
                        }

                    }


                    try
                    {
                        tax = dgv_import.Rows[i].Cells["ftax"].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        taxint = icomon.GetMasterIdUsingName(tax, "fl_taxmaster");
                    }
                    catch { taxint = 0; }
                    
                    try
                    {
                        Qty = dgv_import.Rows[i].Cells["fqty"].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        QtyDouble = Convert.ToDouble(Qty);
                    }
                    catch { QtyDouble = 0; }


                    String chksigns = icomon.GetVoucherTypeDetails(vouchertypeint);

                    if (chksigns != "")
                    {
                        accsign = icomon.Settingvalue(chksigns, "AccountSign=");
                        inventorysign = icomon.Settingvalue(chksigns, "InventorySign=");
                    }



                    try
                    {
                        currency = dgv_import.Rows[i].Cells["fcurrency"].Value.ToString().Trim();
                    }
                    catch
                    {
                        currency = "";
                    }



                    if (voucherindexflg == 1)
                    {
                        if (currency == "")
                        {
                            try
                            {
                                fcurrencyint = icomon.GetCurrencyId("fl_currency");
                            }
                            catch
                            {
                                fcurrencyint = 0;
                            }

                        }
                        else
                        {
                            try
                            {
                                fcurrencyint = icomon.GetCurrencyIdMaster(currency, "fl_currency");
                            }
                            catch
                            {
                                fcurrencyint = 0;
                            }
                        }

                        
                    }
                    else
                    {
                        try
                        {
                            fcurrencyint = icomon.GetCurrencyIdMaster(currency, "fl_currency");
                        }
                        catch
                        {
                            fcurrencyint = 0;
                        }

                        state = icomon.LoadPlaceOfSupply(debitaccint.ToString());

                       

                    }

                    
                    if (inventorysign == "-")
                    {
                        qty2 = ((-1) * (QtyDouble));
                    }
                    else if (inventorysign == "+")
                    {
                        qty2 = ((1) * (QtyDouble));
                    }



                    postqty = 0;

                    postqty = conv * qty2;

                    freeqty = 0;
                    

                    try
                    {
                        Rate = dgv_import.Rows[i].Cells["frate"].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        ffrate = Double.Parse(Rate);
                    }
                    catch
                    {
                        ffrate = 0;
                    }
                    

                    try
                    {
                        
                        Gross = dgv_import.Rows[i].Cells["fgross"].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        ffgross = Double.Parse(Gross);
                    }
                    catch
                    {
                        ffgross = 0;
                    }

                    

                    icomon.LoadConversionForCurrency(txt_conv, fcurrencyint.ToString());


                    int vnflg = 0;

                    VnumFinidVindex element = withVno.FirstOrDefault(s => (s.vno == voucherno) && (s.ffinid == finyearint) && (s.vindex == vouchertypeint));

                    if (element == null)
                    {
                       
                        continue;
                    }
                    else
                    {
                        
                        if (element.savechk == "Save Failed")
                        {
                            if (element.savheaderchk != 0)
                            {

                                //icomon.DeleteUnsavedVoucher(element.savheaderchk, voucherno, vouchertypeint, finyearint, customtable, extratables);

                                element.savheaderchk = 0;
                            }
                            continue;
                        }

                        vnflg = 1;
                    }

                   
                    firstrowflags = 1;
                    
                    
                    int savechk = 0;

                    if (vnflg == 1)
                    {
                        if (element.savheaderchk <= 0)
                        {
                            savechk = icomon.insertheader(version, Nofitems, fcurrencyint, userid, roleid, authorflag1, authorflag2, authorflag3, vouchertypeint, voucherno, appr0, appr1, appr2, appr3, appr4, appr5, fffgross, taxable, finvoicetot, fscreeno, isprint, printlayoutno, computername, finyearint, customerorderno, customerorderdate);

                            element.savheaderchk = savechk;

                            savechk = element.savheaderchk;

                            firstrowflags = 0;

                            element.updatestock = finanvupdate;
                            Double conrate = 0;
                            try
                            {
                                conrate = Double.Parse(txt_conv.Text);
                            }
                            catch
                            {
                                conrate = 0;
                            }

                            element.Convrate = conrate;

                            exchanggerate = element.Convrate;
                        }
                        else
                        {
                            savechk = element.savheaderchk;

                            finanvupdate = element.updatestock;

                            exchanggerate = element.Convrate;
                        }
                       
                    }
                    

                    if (savechk > 0)
                    {
                        int customheaderid = icomon.GetTransactionsAllTable("fcustomid", customtable , savechk);

                        if (customheaderid <= 0)
                        {
                            for (int j = 0; j <= 29; j++)
                            {
                                String custom = "fcustom" + (j + 1) + "";
                                if (j == 29)
                                {
                                    comma = "";
                                }
                                String customvalues = "";
                                try
                                {
                                    customvalues = dgv_import.Rows[i].Cells["" + custom + ""].Value.ToString().Trim();
                                }
                                catch
                                {
                                    customvalues = "";
                                }

                                customcolname = customcolname + custom + comma;
                                customcolvalue = customcolvalue + "'" + customvalues + "'" + comma;
                                upcuscolnwval = upcuscolnwval + custom + "=" + "'" + customvalues + "'" + comma;
                            }


                            bool chkcustominsert = icomon.insertcustomheader(savechk, customtable, customcolname, customcolvalue, upcuscolnwval);

                            if (chkcustominsert == false)
                            {
                                element = withVno.FirstOrDefault(s => (s.vno == voucherno) && (s.ffinid == finyearint) && (s.vindex == vouchertypeint));

                                if (element != null)
                                {
                                    element.savechk = "Save Failed";

                                    element.savheaderchk = savechk;

                                    icomon.DeleteUnsavedVoucher(element.savheaderchk, voucherno, vouchertypeint, finyearint, customtable, extratables);

                                    continue;
                                }
                                
                            }
                        }


                        int attachheaderid = icomon.GetTransactionsAllTable("fattid", attachheadertable, savechk);

                        if (attachheaderid <= 0)
                        {
                            int chkattachinsert = icomon.insertattachheader(savechk, fimag1, fimag1, fimag1, fimag1, fimag1);

                            if (chkattachinsert <= 0)
                            {
                                element = withVno.FirstOrDefault(s => (s.vno == voucherno) && (s.ffinid == finyearint) && (s.vindex == vouchertypeint));

                                if (element != null)
                                {
                                    element.savechk = "Save Failed";

                                    element.savheaderchk = savechk;

                                    icomon.DeleteUnsavedVoucher(element.savheaderchk, voucherno, vouchertypeint, finyearint, customtable, extratables);

                                    continue;
                                }
                            }
                        }


                        int scrnfooterid = icomon.GetTransactionsAllTable("fscreenid", screenfootertable, savechk);

                        if (scrnfooterid <= 0)
                        {
                            for (int j = 0; j <= 16; j++)
                            {
                                String lastcomma = ",";
                                comma = ",";
                                String footerP = "fscreenper" + (j) + "";
                                String footerV = "fscreenvalue" + (j) + "";
                                String footerAccpost = "fscreenAccpost" + (j) + "";

                                if (j == 16)
                                {
                                    comma = "";
                                }

                                String footerper = "";
                                try
                                {
                                    footerper = dgv_import.Rows[i].Cells["" + footerP + ""].Value.ToString().Trim();
                                }
                                catch
                                {
                                    footerper = "0";
                                }

                                String footervalue = "";
                                try
                                {
                                    footervalue = dgv_import.Rows[i].Cells["" + footerV + ""].Value.ToString().Trim();
                                }
                                catch
                                {
                                    footervalue = "0";
                                }

                                String footeraccpost = "";
                                try
                                {
                                    footeraccpost = dgv_import.Rows[i].Cells["" + footerAccpost + ""].Value.ToString().Trim();
                                }
                                catch
                                {
                                    footeraccpost = "0";
                                }

                                insertper = insertper + footerP + lastcomma + footerV + lastcomma + footerAccpost + comma;
                                insertvalue = insertvalue + "'" + footerper + "'" + lastcomma + "'" + footervalue + "'" + lastcomma + "'" + footeraccpost + "'" + comma;
                                upfootperval = upfootperval + footerP + "=" + "'" + footerper + "'" + lastcomma + footerV + "=" + "'" + footervalue + "'" + lastcomma + footerAccpost + "=" + "'" + footeraccpost + "'" + comma;
                            }


                            bool chkscreenfoot = icomon.InsertScreenFooter(savechk, screenfootertable, insertper, insertvalue, upfootperval);

                            if (chkscreenfoot == false)
                            {
                                element = withVno.FirstOrDefault(s => (s.vno == voucherno) && (s.ffinid == finyearint) && (s.vindex == vouchertypeint));

                                if (element != null)
                                {
                                    element.savechk = "Save Failed";

                                    element.savheaderchk = savechk;

                                    icomon.DeleteUnsavedVoucher(element.savheaderchk, voucherno, vouchertypeint, finyearint, customtable, extratables);

                                    continue;
                                }
                            }
                        }


                        int headerpostid = icomon.GetTransactionsAllTable("fhid", headerposttable, savechk);

                        if (headerpostid <= 0)
                        {
                            for (int j = 0; j <= 54; j++)
                            {
                                comma = ",";

                                if (j == 54)
                                {
                                    comma = "";
                                }

                                String headerAccpost = "fval" + (j) + "accts";

                                String footeraccpost = "";
                                try
                                {
                                    footeraccpost = dgv_import.Rows[i].Cells["" + headerAccpost + ""].Value.ToString().Trim();
                                }
                                catch
                                {
                                    footeraccpost = "0";
                                }

                                accpostcolname = accpostcolname + headerAccpost + comma;
                                accpostvalue = accpostvalue + "'" + footeraccpost + "'" + comma;
                                accpostupdate = accpostupdate + headerAccpost + "=" + "'" + footeraccpost + "'" + comma;
                            }

                            bool chkheaderpost = icomon.InsertAccountPost(savechk, headerposttable, accpostcolname, accpostvalue, accpostupdate);

                            if (chkheaderpost == false)
                            {
                                element = withVno.FirstOrDefault(s => (s.vno == voucherno) && (s.ffinid == finyearint) && (s.vindex == vouchertypeint));

                                if (element != null)
                                {
                                    element.savechk = "Save Failed";

                                    element.savheaderchk = savechk;

                                    icomon.DeleteUnsavedVoucher(element.savheaderchk, voucherno, vouchertypeint, finyearint, customtable, extratables);

                                    continue;
                                }
                            }
                        }


                        int savdata = icomon.Insertfl_data(seqid, compid, finyearint, vouchertypeint, voucherno, Date, duedate, debitaccint, creditaccint, debitamount, creditamount, shiptoid, acctype, taxpayer, businesstype, state, limit, creddays, prodidint, firstrowflags, producttype, productcategory, valuationmethd, pricebooid, costcenterint, warehouseint, paymtterms, counter, brand, agent, productloc, salesman, medicalcategory, schedule, pharmacology, formulation, manufacturer, tag0, tag1, tag2, tag3, tag4, tag5, tag6, tag7, tag8, tag9, tag10, link, link1, link2, link3, link4, link5, link6, link7, link8, link9, billoff, finanupdate, finanvupdate, suspendflag, schemeid, serialnoid, reservid, reservflag, exchanggerate, makereceipt, addition1, addition2, addition3, addition4, addition5, addition6, addition7, addition8, addition9, addition10, addition11, addition12, addition13, addition14, addition15, taxint, unitint, conv, baseunit, QtyDouble, qty2, postqty, freeqty, mrp, isinclusivetax, ffrate, ffgross, customid, screenid, custombid, batchid, savechk, stockvalue, avgrate, bid, maxbid, rid);

                        if (savdata > 0)
                        {
                            

                            for (int j = 0; j < dgv_import.Columns.Count; j++)
                            {
                                String colname = "";
                                Double val = 0;
                                colname = dgv_import.Columns[j].Name.ToString();

                                val = 0;
                                try
                                {
                                    val = Convert.ToDouble(dgv_import.Rows[i].Cells["" + colname + ""].Value.ToString());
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

                            bool iscreendata = icomon.InsertScreenData(savdata, "fl_screendata", "fscreenid", perscreendata, valscreendata);//insert screendata
                            if (iscreendata == false)
                            {
                                element = withVno.FirstOrDefault(s => (s.vno == voucherno) && (s.ffinid == finyearint) && (s.vindex == vouchertypeint));

                                if (element != null)
                                {
                                    element.savechk = "Save Failed";

                                    element.savheaderchk = savechk;

                                    icomon.DeleteUnsavedVoucher(element.savheaderchk, voucherno, vouchertypeint, finyearint, customtable, extratables);

                                    continue;
                                }
                            }

                            for (int j = 0; j <= 14; j++)
                            {
                                String custom = "fextra" + (j + 1) + "";
                                comma = ",";
                                if (j == 14)
                                {
                                    comma = "";
                                }
                                String customvalues = "";
                                try
                                {
                                    customvalues = dgv_import.Rows[i].Cells["" + custom + ""].Value.ToString().Trim();
                                }
                                catch
                                {
                                    customvalues = "";
                                }

                                extracolname = extracolname + custom + comma;
                                extracolvalue = extracolvalue + "'" + customvalues + "'" + comma;

                            }

                            bool iextra = icomon.insertextra(savdata, extratables, extracolname, extracolvalue);
                            if (iextra == false)
                            {
                                element = withVno.FirstOrDefault(s => (s.vno == voucherno) && (s.ffinid == finyearint) && (s.vindex == vouchertypeint));

                                if (element != null)
                                {
                                    element.savechk = "Save Failed";

                                    element.savheaderchk = savechk;

                                    icomon.DeleteUnsavedVoucher(element.savheaderchk, voucherno, vouchertypeint, finyearint, customtable, extratables);

                                    continue;
                                }
                            }


                            //icomon.InsertUpdateStock(prodidint, Date, warehouseint);


                            insflg = 1;

                        }
                        else
                        {
                            element = withVno.FirstOrDefault(s => (s.vno == voucherno) && (s.ffinid == finyearint) && (s.vindex == vouchertypeint));

                            if (element != null)
                            {
                                element.savechk = "Save Failed";

                                element.savheaderchk = savechk;

                                icomon.DeleteUnsavedVoucher(element.savheaderchk, voucherno, vouchertypeint, finyearint, customtable, extratables);

                                continue;
                            }
                        }


                    }
                    else
                    {
                        element = withVno.FirstOrDefault(s => (s.vno == voucherno) && (s.ffinid == finyearint) && (s.vindex == vouchertypeint));

                        if (element != null)
                        {
                            element.savechk = "Save Failed";

                            element.savheaderchk = 0;

                            continue;
                        }
                    }
                    

                    

                    
                    progressBar1.Value = i;
                }

                catch { }

            }

           

            String vno = "";

            int flg = 0;

            var vnoexits = from s in withVnoExists
                           group s by new
                           {
                              s.vno,
                              s.ffinid,
                              s.finyearname
                           } into s 
                           orderby s.Key.vno,s.Key.ffinid
                           select s;

            

            foreach (var item in vnoexits)
            {
                
                    vno = vno + "(voucher no " + item.Key.vno + " financial year" + item.Key.finyearname + ") ";

                    flg = 1;
                
                
            }

            String Mess = "";

            if (flg == 1)
            {
                Mess = "Already Inserted Voucher are " + vno + "";
            }
            
            


            var vnofailed = from s in withVno
                            where s.savechk == "Save Failed"
                            where s.savechk!=null
                            where s.savechk!=""
                            group s by new
                            {
                                s.vno,
                                s.ffinid,
                                s.finyearname
                            }into s
                            orderby s.Key.vno, s.Key.ffinid
                            select s;

            foreach (var item in vnofailed)
            {
                vno = vno + "(voucher no " + item.Key.vno + " financial year" + item.Key.finyearname + ") ";

                flg = 2;
            }

            if (flg == 2)
            {
                Mess = Mess + Environment.NewLine + "Failed Voucher are " + vno + "";
            }

            if (flg == 1 || flg == 2)
            {
                MessageBox.Show(Mess, "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (insflg == 1)
            {
                MessageBox.Show("Imported Sucessfully", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }

        private void frm_masterimp_Shown(object sender, EventArgs e)
        {
            try
            {
                this.dgv_import.Columns["fdebitacc"].DisplayIndex = 3;
            }
            catch { }

            try
            {
                this.dgv_import.Columns["fcreditacc"].DisplayIndex = 4;
            }
            catch { }

            try
            {
                this.dgv_import.Columns["ftax"].DisplayIndex = 5;
            }
            catch { }

            try
            {
                this.dgv_import.Columns["fcurrency"].DisplayIndex = 6;
            }
            catch { }

            try
            {
                this.dgv_import.Columns["fduedate"].DisplayIndex = 9;
            }
            catch { }

            try
            {
                this.dgv_import.Columns["finvupdate"].DisplayIndex = 12;
            }
            catch { }

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
           
        }

        private void chk_update_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_update .Checked == true )
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Check this Option?, Existing Name data will be replaced with current excel values", "Manishee - Financial Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                }
                else chk_update.Checked = false;
            }
        }

        private void pnl_head_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int vtype=0;
            try
            {
                vtype = int.Parse(cmb_master.SelectedValue.ToString());
            }
            catch
            {
                vtype = 0;
            }

            if (vtype > 0)
            {

                String filename = "";

                if ((vtype > 2999) && (vtype < 3101))//sales invoice
                {
                    filename = "sales invoice";
                }
                else if ((vtype >= 1) && (vtype < 101))//purchase bill
                {
                    filename = "purchase bill";
                }
                else if ((vtype >= 101) && (vtype < 201))//sales return
                {
                    filename = "sales return";
                }
                else if ((vtype >= 201) && (vtype < 301))//opening stock
                {
                    filename = "opening stock";
                }
                else if ((vtype >= 301) && (vtype < 401))//stock excess
                {
                    filename = "stock excess";
                }
                else if ((vtype >= 1001) && (vtype < 1101))//stock shortage
                {
                    filename = "stock shortage";
                }
                else if ((vtype >= 3101) && (vtype < 3201))//purchase return
                {
                    filename = "purchase return";
                }


                icomon.fileoption(cmb_fileoption, btn_cancelfile, pnl_select_file, btn_ok, filename);
            }
            
        }

        private void frm_transaction_import_Load(object sender, EventArgs e)
        {
            //cmb_master.Enabled = true;
            icomon.LoadVoucherType(cmb_master);
        }

        

    }
}
