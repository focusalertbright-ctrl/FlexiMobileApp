using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using System.Globalization;
using System.Configuration;
using System.IO;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;

namespace Manishee
{
    public partial class frm_product_m : Form
    {
        GetRegistryValues getreg = new GetRegistryValues();
        ICommonFunctions icomon = new CommonFunctionClass();
        IAccountMaster iaccmas = new AccountMasterClass();
        IProductMaster iprtmas = new ProductMasterClass();
        IRateMaster iratemas = new RateMasterClass();
        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;
        Excel.Range range;
        String master_table = "fl_productmaster";
        String master_tableheader = "fl_productheader";
        String master_tablecustom= "fl_productmastercustom";
        String master_tableattach = "fl_productmasterAttach";
        string filePath = string.Empty;
        String chkconnstr = "";
        String master_storeprocexistcode = "ProductmasterExistsCode";
        int masid = 0;
       // frm_accountsearch tabledetail = new frm_accountsearch();

        
        public frm_product_m()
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
                       // MessageBox.Show(range.Columns[cl]);
                       

        


                        if ((rw==1) || (rw==0))
                        {
                            MessageBox.Show("No Data Found", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }


                        progressBar1.Minimum = 0;
                        progressBar1.Maximum = rw;
                        progressBar1.Value = 0;

                        try
                        {
                            dgv_product.Rows.Clear();
                        }
                        catch { }

                        for (int i = 0; i <= rw - 2; i++)
                        {

                            var row = new DataGridViewRow();

                            dgv_product.Rows.Add(row);
                        }

                        for (rCnt = 2; rCnt <= rw; rCnt++)
                        {
                            for (cCnt = 1; cCnt <= cl; cCnt++)
                            {
                                try
                                {
                                    str = "";
                                    str = (string)(range.Cells[rCnt, cCnt] as Excel.Range).Value2.ToString();
                                    dgv_product.Rows[rCnt - 2].Cells[cCnt - 1].Value = str.Trim();
                                    progressBar1.Value = rCnt;

                                }
                                catch { }
                            }


                        }
                       

                      
                        xlWorkBook.Close(true, null, null);
                        xlApp.Quit();

                        Marshal.ReleaseComObject(xlWorkSheet);
                        Marshal.ReleaseComObject(xlWorkBook);
                        Marshal.ReleaseComObject(xlApp);

                        MessageBox.Show("Data Loaded", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;

                    }
                    catch
                    {
                        //xlWorkBook.Close(true, null, null);
                   //     xlApp.Quit();

                      //  Marshal.ReleaseComObject(xlWorkSheet);
                       // Marshal.ReleaseComObject(xlWorkBook);
                      //  Marshal.ReleaseComObject(xlApp);
                        MessageBox.Show("Data Cannot be Loaded", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                
        

                
            
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            if (cmb_product.SelectedIndex ==-1)
            {
                MessageBox.Show("Select Master", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                  //  backgroundWorker1.RunWorkerAsync();

                    LoadData();


                    
                }

                else
                    MessageBox.Show("Invalid Excel File", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }

            



           


           


            //string filePath = string.Empty;
            //string fileExt = string.Empty;
            //OpenFileDialog file = new OpenFileDialog(); //open dialog to choose file  
            //if (file.ShowDialog() == System.Windows.Forms.DialogResult.OK) //if there is a file choosen by the user  
            //{
            //    filePath = file.FileName; //get the path of the file  
            //    fileExt = Path.GetExtension(filePath); //get the file extension  

                

            //    if (fileExt.CompareTo(".xls") == 0 || fileExt.CompareTo(".xlsx") == 0)
            //    {
            //        try
            //        {
            //            //DataTable dtExcel = new DataTable();
            //            //dtExcel = ReadExcel(filePath, fileExt); //read excel file  
            //            //dgv_import.Visible = true;
            //            //dgv_import.DataSource = dtExcel;
            //        }
            //        catch (Exception ex)
            //        {
            //            MessageBox.Show(ex.Message.ToString());
            //        }
            //    }
            //    else
            //    {
            //        MessageBox.Show("Please choose .xls or .xlsx file only.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error); //custom messageBox to show error  
            //    }
            //}  


        }

        public DataTable ReadExcel(string fileName, string fileExt)
        {
            string conn = string.Empty;
            DataTable dtexcel = new DataTable();
            if (fileExt.CompareTo(".xls") == 0)
                conn = @"provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileName + ";Extended Properties='Excel 8.0;HRD=Yes;IMEX=1';"; //for below excel 2007  
            else
             conn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileName + ";Extended Properties='Excel 12.0;HDR=NO';"; //for above excel 2007  


         //   conn = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0}; Extended Properties=\"Excel 12.0 Xml;HDR=No;IMEX=1\"");
           // OleDbConnection excelConnection = new OleDbConnection(connectionString);

            using (OleDbConnection con = new OleDbConnection(conn))
            {
                try
                {
                    OleDbDataAdapter oleAdpt = new OleDbDataAdapter("select * from [Sheet1$]", con); //here we read data from sheet1  
                    oleAdpt.Fill(dtexcel); //fill excel data into dataTable  
                }
                catch { }
            }
            return dtexcel;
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
            cnt = dgv_product.Rows.Count-2;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = cnt;
            progressBar1.Value = 0;

            for (i = 0; i <= cnt; i++)

            {
                int seqid = 0;
                String name = "";
                String printname = "";
                int mid = 0;
                String code = "";
                int grpid = 0;
                String group = "";
                String tamilname = "";
                int  AccounType = 0;
                int  Gtype = 0;
                int  IsGrp = 0;
                int  productcategory = 0;
                String productcategory1 = "";
                String HSNCode = "";
                int  tax = 0;
                String taxname = "";
                int  brand = 0;
                int  counter = 0;
                int  productloc = 0;
                int  costcenter = 0;
                String costcentername = "";
                int  warehouse = 0;
                String warehousename = "";
                int  pricebookid = 0;
                String pricebookidename = "";
                int baseunits = 0;
                String baseunitsname = "";
                int purchaseunits = 0;
                String purchaseunitsname = "";
                int salesunits = 0;
                String salesunitsname = "";
                String salestaxname = "";
                String purchasetaxname = "";
                String ValuationMethodid = "";
                int  ratetype = 0;
                int  taxpurchase = 0;
                int accountid = 0;
                int accounttype = 0;
                int costcenterid = 0;
                double sellingrate = 0;
                double srate1 = 0;
                double srate2 = 0;
                double srate3 = 0;
                double srate4 = 0;
                double srate5 = 0;
                double srate6 = 0;
                double srate7 = 0;
                double srate8 = 0;
                double buyingrate = 0;
                double brate1 = 0;
                double brate2 = 0;
                double brate3 = 0;
                double brate4 = 0;
                double brate5 = 0;
                double brate6 = 0;
                double brate7 = 0;
                double brate8 = 0;
                String Date = "";
                int salestax=0;
                int purchasetax = 0;
                string date = "2022-12-01";
                int account = 0;
                int  safe1 = 0;
                int  safe2 = 0;
                int  safe3 = 0;
                int  Isalesitem = 0;
                int AllowNegativeStk = 0;
                int IsReturnAllow = 0;
                int ValuationMethod = 0;
                double Roorder = 0;
                int IgnoreExpiry = 0;
                String barcode = "";
                String barcode1 = "";
                String barcode2 = "";
                int manufacturer = 0;
                int pharmcology = 0;
                int medicalorrestcategory = 0;
                int formulation = 0;
                int Schedule = 0;
                String Indication = "";
                int  productid=0;
                int bom = 0;
                int setid = 0;
                int headerid = 0;
                int customid = 0;
                int defaultacc = 0;
                int attid = 0;
                int  user = 0;
                int  status = 0;
                int groupacctype = 0;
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
         
              try
                {
                   
  

                    try
                    {
                        name = dgv_product.Rows[i].Cells[0].Value.ToString().Trim();
                    }
                    catch { }
                   

                   // MessageBox.Show(name);

                    if (name=="")
                    {
                        MessageBox.Show("Name Cannot be Empty", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    try
                    {
                        mid = icomon.GetMasterIdUsingName(name, "fl_productmaster");
                    }
                    catch { mid = 0; }

                    try
                    {
                        code = dgv_product.Rows[i].Cells[1].Value.ToString().Trim();
                    }
                    catch { }

                    if (code != "")
                    {

                        String chkdupcode = icomon.CheckDuplicateCode(code, mid, master_storeprocexistcode);

                        if (chkdupcode == "Y")
                        {
                            MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - ProductmasterExistsCode");

                            return;
                        }
                    }
                   

                    try
                    {
                        group = dgv_product.Rows[i].Cells[2].Value.ToString().Trim();

                       
                    }
                    catch { }
                    try
                    {
                        grpid = icomon.GetMasterIdUsingName(group, "fl_productmaster");
                    }
                    catch { grpid = 0; }

                    if (grpid == 0)
                    {
                        MessageBox.Show("Group Invalid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    //groupacctype = icomon.GetAccountTypeUsingID(grpid.ToString(), "fl_productmaster");

                     


                    try
                    {
                        printname = dgv_product.Rows[i].Cells[3].Value.ToString().Trim();
                    }
                    catch { }
                    /*if (printname == "")
                    {
                        MessageBox.Show("Print Name Cannot be Empty", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }*/
                    try
                    {
                        tamilname = dgv_product.Rows[i].Cells[4].Value.ToString().Trim();
                    }
                    catch { }
                    String AccounType1 = "";
                    try
                    {

                        AccounType1 = dgv_product.Rows[i].Cells[5].Value.ToString().Trim();


                    }
                    catch { AccounType1 = ""; }


                    

                    try
                    {
                        AccounType = icomon.GetMasterIdUsingName(AccounType1, "fl_productype");
                    }
                    catch
                    {
                        AccounType = 0;
                    }

                    if (AccounType == 0)
                    {
                        MessageBox.Show("Account type missing", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }


                    try
                    {
                        Gtype = int.Parse(dgv_product.Rows[i].Cells[6].Value.ToString().Trim());


                    }
                    catch { Gtype = 0; }


                    try
                    {
                        groupacctype = icomon.GetAccountTypeUsingID(grpid.ToString(), "fl_productmaster");

                        Gtype = groupacctype;
                    }

                    catch { }




                    try
                    {
                        IsGrp = int.Parse(dgv_product.Rows[i].Cells[7].Value.ToString().Trim());


                    }
                    catch { }
                    
                    try
                    {
                        productcategory1 = dgv_product.Rows[i].Cells[8].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        productcategory = icomon.GetMasterIdUsingName(productcategory1, "fl_productcategory");
                    }
                    catch
                    {
                        productcategory = 0;
                    }


                    try
                    {
                        HSNCode = dgv_product.Rows[i].Cells[9].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        taxname = dgv_product.Rows[i].Cells[10].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        tax = icomon.GetMasterIdUsingName(taxname, "fl_taxmaster");
                    }
                    catch { tax = 0; }
                    
                    try
                    {
                        costcentername = dgv_product.Rows[i].Cells[11].Value.ToString().Trim();


                    }
                    catch { }

                    try
                    {
                        costcenter = icomon.GetMasterIdUsingName(costcentername, "fl_costcentermaster");
                    }
                    catch { costcenter = 0; }

                    try
                    {
                        warehousename = dgv_product.Rows[i].Cells[12].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        warehouse = icomon.GetMasterIdUsingName(warehousename,"fl_warehouse");
                    }
                    catch { warehouse = 0; }

                    try

                    {
                        pricebookidename = dgv_product.Rows[i].Cells[13].Value.ToString().Trim();


                    }
                    catch { }
                   
                    try
                    {
                        pricebookid = icomon.GetMasterIdUsingName(pricebookidename, "fl_productpricebook");
                    }
                    catch { pricebookid = 0; }




                   
                   
                    try
                    {
                      ratetype  = int.Parse(dgv_product.Rows[i].Cells[14].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        taxpurchase  = int.Parse(dgv_product.Rows[i].Cells[15].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                       safe1 = int.Parse(dgv_product.Rows[i].Cells[16].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                      safe2  = int.Parse(dgv_product.Rows[i].Cells[17].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        safe3= int.Parse(dgv_product.Rows[i].Cells[18].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                      Isalesitem = int.Parse(dgv_product.Rows[i].Cells[19].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        AllowNegativeStk = int.Parse(dgv_product.Rows[i].Cells[20].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        IsReturnAllow = int.Parse(dgv_product.Rows[i].Cells[21].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        ValuationMethodid= dgv_product.Rows[i].Cells[22].Value.ToString().Trim();

                       
                    }
                    catch { }
                    
                    try
                    {
                        ValuationMethod = icomon.GetMasterIdUsingName(ValuationMethodid, "fl_productvaluationmethod");
                    }
                    catch
                    {
                        ValuationMethod = 0;
                    }

                    if (ValuationMethod == 0)
                    {
                        MessageBox.Show("Valuation method missing", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    try
                    {
                        Roorder = double.Parse(dgv_product.Rows[i].Cells[23].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        IgnoreExpiry = int.Parse(dgv_product.Rows[i].Cells[24].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        barcode  = dgv_product.Rows[i].Cells[25].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        barcode1 = dgv_product.Rows[i].Cells[26].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        barcode2 = dgv_product.Rows[i].Cells[27].Value.ToString().Trim();


                    }
                    catch { }


                    try
                    {
                        fcustom1 = dgv_product.Rows[i].Cells[28].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom2 = dgv_product.Rows[i].Cells[29].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom3 = dgv_product.Rows[i].Cells[30].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom4 = dgv_product.Rows[i].Cells[31].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom5 = dgv_product.Rows[i].Cells[32].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom6 = dgv_product.Rows[i].Cells[33].Value.ToString().Trim();
                    }
                    catch { }


                    try
                    {
                        fcustom7 = dgv_product.Rows[i].Cells[34].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom8 = dgv_product.Rows[i].Cells[35].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom9 = dgv_product.Rows[i].Cells[36].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom10 = dgv_product.Rows[i].Cells[37].Value.ToString().Trim();
                    }
                    catch { }


                    try
                    {
                        baseunitsname = dgv_product.Rows[i].Cells[38].Value.ToString().Trim();


                    }
                    catch { }

                    try
                    {
                        baseunits = icomon.GetMasterIdUsingName(baseunitsname, "fl_unitsmaster");
                    }
                    catch { baseunits = 0; }

                    try
                    {
                        purchaseunitsname = dgv_product.Rows[i].Cells[39].Value.ToString().Trim();


                    }
                    catch { }

                    try
                    {
                        purchaseunits = icomon.GetMasterIdUsingName(purchaseunitsname, "fl_unitsmaster");
                    }
                    catch { purchaseunits = 0; }

                    try
                    {
                        salesunitsname = dgv_product.Rows[i].Cells[40].Value.ToString().Trim();


                    }
                    catch { }

                    try
                    {
                        salesunits = icomon.GetMasterIdUsingName(salesunitsname, "fl_unitsmaster");
                    }
                    catch { salesunits = 0; }

                    try
                    {
                        sellingrate = double.Parse(dgv_product.Rows[i].Cells[41].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        srate1 = double.Parse(dgv_product.Rows[i].Cells[42].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        srate2 = double.Parse(dgv_product.Rows[i].Cells[43].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        srate3 = double.Parse(dgv_product.Rows[i].Cells[44].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        srate4 = double.Parse(dgv_product.Rows[i].Cells[45].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        srate5 = double.Parse(dgv_product.Rows[i].Cells[46].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        srate6 = double.Parse(dgv_product.Rows[i].Cells[47].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        srate7 = double.Parse(dgv_product.Rows[i].Cells[48].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        srate8 = double.Parse(dgv_product.Rows[i].Cells[49].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        buyingrate = double.Parse(dgv_product.Rows[i].Cells[50].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        brate1 = double.Parse(dgv_product.Rows[i].Cells[51].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        brate2 = double.Parse(dgv_product.Rows[i].Cells[52].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        brate3 = double.Parse(dgv_product.Rows[i].Cells[53].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        brate4 = double.Parse(dgv_product.Rows[i].Cells[54].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        brate5 = double.Parse(dgv_product.Rows[i].Cells[55].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        brate6 = double.Parse(dgv_product.Rows[i].Cells[56].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        brate7 = double.Parse(dgv_product.Rows[i].Cells[57].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        brate8 = double.Parse(dgv_product.Rows[i].Cells[58].Value.ToString().Trim());
                    }
                    catch { }

                    try
                    {
                        salestaxname = dgv_product.Rows[i].Cells[59].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        salestax = icomon.GetMasterIdUsingName(salestaxname, "fl_taxmaster");
                    }
                    catch { salestax = 0; }


                    try
                    {
                        purchasetaxname = dgv_product.Rows[i].Cells[60].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        purchasetax = icomon.GetMasterIdUsingName(purchasetaxname, "fl_taxmaster");
                    }
                    catch { purchasetax = 0; }


                    try
                    {
                        Date = dgv_product.Rows[i].Cells[61].Value.ToString().Trim();
                    }
                    catch { }




                    try
                    {
                        double myOADate = double.Parse(Date);
                        DateTime myDate = DateTime.FromOADate(myOADate);

                        // var newDate = DateTime.ParseExact("myDate", "yyyyMMdd", CultureInfo.InvariantCulture);

                        //DateTime dt = DateTime.ParseExact(myDate.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture);

                        Date = myDate.ToString("yyyy-MM-dd");
                        // MessageBox.Show(Date);

                    }
                    catch { }

                    


                    try
                    {
                        brand = int.Parse(dgv_product.Rows[i].Cells[62].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        counter = int.Parse(dgv_product.Rows[i].Cells[63].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        productloc = int.Parse(dgv_product.Rows[i].Cells[64].Value.ToString().Trim());

                        
                    }
                    catch { }


                    try
                    {
                        manufacturer = int.Parse(dgv_product.Rows[i].Cells[65].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        pharmcology = int.Parse(dgv_product.Rows[i].Cells[66].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        medicalorrestcategory = int.Parse(dgv_product.Rows[i].Cells[67].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        formulation = int.Parse(dgv_product.Rows[i].Cells[68].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        Schedule = int.Parse(dgv_product.Rows[i].Cells[69].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        Indication = dgv_product.Rows[i].Cells[70].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        bom = int.Parse(dgv_product.Rows[i].Cells[71].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {

                        setid = int.Parse(dgv_product.Rows[i].Cells[72].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {

                        headerid = int.Parse(dgv_product.Rows[i].Cells[73].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        customid = int.Parse(dgv_product.Rows[i].Cells[74].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        defaultacc = int.Parse(dgv_product.Rows[i].Cells[75].Value.ToString().Trim());


                    }
                    catch { }





                    try
                    {
                        attid = int.Parse(dgv_product.Rows[i].Cells[76].Value.ToString().Trim());


                    }
                    catch { }

                  
                     if (mid == 0)
                    {

                        seqid = icomon.GetSeqid(grpid.ToString(), master_table);
                      
                        seqid = seqid + 1;

                        if (seqid == 0)
                        {
                            MessageBox.Show("Invalid Seqid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int savchk = iprtmas.InsertProductMaster(seqid, name.Trim(), code.Trim(), grpid.ToString(), printname.Trim(), tamilname.Trim(), AccounType.ToString(), Gtype.ToString(), IsGrp, productcategory.ToString(), HSNCode.Trim(), tax.ToString(), brand.ToString(), counter.ToString(), productloc.ToString(), costcenter.ToString(), Isalesitem, AllowNegativeStk, IsReturnAllow, ValuationMethod.ToString(), Roorder, IgnoreExpiry, barcode.Trim(), barcode1.Trim(), barcode2.Trim(), manufacturer.ToString(), pharmcology.ToString(), medicalorrestcategory.ToString(), formulation.ToString(), Schedule.ToString(), Indication.Trim(), bom, setid, defaultacc, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, 1, 1, fimag1, fimag1, fimag1, fimag1, fimag1, warehouse.ToString(), ratetype);
                     
                        if (savchk > 0)
                        {
                            bool updchk = icomon.UpdateAccountsSequence(seqid, savchk, master_table);


                            int productchk = iprtmas.GetProductChk(savchk);
                            if (productchk == 0)
                            {

                                iprtmas.InsertUnitConversion(savchk, baseunits, purchaseunits, salesunits,0, 0, 0, 0, 0, 0);
                            }
                            else
                            {
                                iprtmas.UpdateUnitConversion(savchk, baseunits, purchaseunits, salesunits, 0, 0, 0, 0, 0, 0);
                            }


                            iratemas.InsertRateMaster(savchk, pricebookid, accountid, 1, costcenterid, Date, sellingrate, srate1, srate2, srate3, srate4, srate5, srate6, srate7, srate8, salestax, purchasetax);//sellingrate

                            iratemas.InsertRateMaster(savchk, pricebookid, accountid, 2, costcenterid, Date, buyingrate, brate1, brate2, brate3, brate4, brate5, brate6, brate7, brate8, salestax, purchasetax);//buyingrate
                        }
                        
                    }

                    else if ((mid >0)  && (chk_update.Checked ==true))
                    {
                        int sequ = 0;
                        int defaccu = 0;

                        sequ = icomon.GetSeqid(mid.ToString(), master_table);
                        defaccu = icomon.GetDefAccUsingMasterid(mid.ToString(), master_table);

                     
                        if (sequ ==0) 

                        {
                            MessageBox.Show("Invalid Seqid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
                        ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);

                       
                     

                        try
                        {

                            iprtmas.UpdateProductMaster(mid, sequ, name.Trim(), code.Trim(), grpid, printname.Trim(), tamilname.Trim(), AccounType, Gtype, IsGrp, productcategory, HSNCode.Trim(), tax, brand.ToString(), counter.ToString(), productloc.ToString(), costcenter.ToString(), Isalesitem, AllowNegativeStk, IsReturnAllow, ValuationMethod, Roorder, IgnoreExpiry, barcode.Trim(), barcode1.Trim(), barcode2.Trim(), manufacturer.ToString(), pharmcology.ToString(), medicalorrestcategory.ToString(), formulation.ToString(), Schedule.ToString(), Indication.Trim(), bom, setid, defaultacc,fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10,fimag1, fimag1, fimag1, fimag1, fimag1, 1, 1,warehouse.ToString(),ratetype);
                        }
                        catch { }

                        int productchk = iprtmas.GetProductChk(mid);

                        if (productchk == 0)
                        {

                            iprtmas.InsertUnitConversion(mid, baseunits, purchaseunits, salesunits, 0, 0, 0, 0, 0, 0);
                        }
                        else
                        {
                          
                            iprtmas.UpdateUnitConversion(mid, baseunits, purchaseunits, salesunits, 0, 0, 0, 0, 0, 0);

                            
                        }
                        int srid = 0;
                        int brid = 0;
                 



                        srid = iratemas.updateratemaster(mid, 1, Date);
                        brid = iratemas.updateratemaster(mid, 2, Date);

                        if (srid==0)
                        {
                            iratemas.InsertRateMaster(mid , pricebookid, accountid, 1, costcenterid, Date, sellingrate, srate1, srate2, srate3, srate4, srate5, srate6, srate7, srate8, salestax, purchasetax);
                        }
                        else
                        {
                            iratemas.UpdateRateMaster(account, costcenter, sellingrate, srate1, srate2, srate3, srate4, srate5, srate6, srate7, srate8, salestax, purchasetax, srid);
                        }

                        if (brid == 0)
                        {
                            iratemas.InsertRateMaster(mid , pricebookid, accountid, 2, costcenterid, Date, buyingrate, brate1, brate2, brate3, brate4, brate5, brate6, brate7, brate8, salestax, purchasetax);
                        }
                        else
                        {
                            iratemas.UpdateRateMaster(account, costcenter, buyingrate, brate1, brate2, brate3, brate4, brate5, brate6, brate7, brate8, salestax, purchasetax, brid);
                        }
                     
                        
                        //try
                        //{

                        //   icomon.UpdateCustomColumnUsingId(mid, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10,frm_accountsearch.instance.master_tablecustom);

                        //}
                        //catch { }

                       
                    }
                    progressBar1.Value = i;
                }

                catch { }

            }

            MessageBox.Show("Imported Sucessfully", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void frm_masterimp_Shown(object sender, EventArgs e)
        {
            cmb_product.SelectedIndex = 0;
            cmb_product.Enabled = false;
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

        private void cmb_product_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //fileoption(ComboBox cmb_fileoption, Button btn_cancelfile,Panel pnl)

            icomon.fileoption(cmb_fileoption, btn_cancelfile, pnl_select_file, btn_ok, "Productmaster");

            //MessageBox.Show("File Downloaded successfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

            try
            {
                
                //ori
                /*string sor = @"C:\Users\User\Documents\";

                string des = @"C:\Tera import\";

                string[] textFiles = Directory.GetFiles(sor, "*.xlsx");

                foreach (string textFile in textFiles)
                {
                    string fileName = textFile.Substring(sor.Length);

                    if (fileName == "Productmaster.xlsx")

                        try
                        {
                            File.Copy(Path.Combine(sor, "Productmaster.xlsx"),
                             Path.Combine(des, "Productmaster.xlsx"), true);


                        }
                        catch { }


                }


                MessageBox.Show("Localdisk(C:)Folder Teraimport Save Sucessfully");*/ 
                //ori

            }
            catch { }

        }

        


    }
}
