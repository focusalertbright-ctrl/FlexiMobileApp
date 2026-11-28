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
    public partial class  frm_tax : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        IAccountMaster iaccmas = new AccountMasterClass();
        IProductMaster iprtmas = new ProductMasterClass();
        IRateMaster iratemas = new RateMasterClass();
        ICostcenterMaster iccm = new CostcenterMasterClass();
        IWarehouseMaster iwhm = new WarehouseMasterClass();
        IUser iuser = new UserClass();
        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;
        Excel.Range range;
        String master_table = " fl_warehouse ";
        String master_tableheader = "fl_warehouseheader";
        String master_tablecustom = "fl_warehousemastercustom";
        String master_tableattach = "fl_warehousemasterAttach";
        string filePath = string.Empty;
        String chkconnstr = "";
        
        int masid = 0;
       // frm_accountsearch tabledetail = new frm_accountsearch();


        public  frm_tax()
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
                            dgv_tax.Rows.Clear();
                        }
                        catch { }

                        for (int i = 0; i <= rw - 2; i++)
                        {

                            var row = new DataGridViewRow();

                            dgv_tax.Rows.Add(row);
                        }

                        for (rCnt = 2; rCnt <= rw; rCnt++)
                        {
                            for (cCnt = 1; cCnt <= cl; cCnt++)
                            {
                                try
                                {
                                    str = "";
                                    str = (string)(range.Cells[rCnt, cCnt] as Excel.Range).Value2.ToString();
                                    dgv_tax.Rows[rCnt - 2].Cells[cCnt - 1].Value = str.Trim();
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
            cnt = dgv_tax.Rows.Count-2;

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
                int taxtype = 0;
                double CGST = 0;
                double SGST = 0;
                double IGST = 0;
                double CESS = 0;
                double tax1 = 0;
                double tax2 = 0;
                double tax3 = 0;
                double tax4 = 0;
                double tax5 = 0;
                double tax6 = 0;
                double tax7 = 0;
                double tax8 = 0;
                double tax9 = 0;
                double tax10 = 0;
                int taxvoucher = 0;
                int user = 0;
                String username = "";
                int status = 0;
                String creationdt = "";
                String creationtime = "";
                String lasteditdt = "";
                String lastedittime = "";
                int groupacctype = 0;
              



            
              try
                {
                   
                   
  

                    try
                    {
                        name = dgv_tax.Rows[i].Cells[0].Value.ToString().Trim();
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
                        mid = icomon.GetMasterIdUsingName(name, "fl_taxmaster");
                    }
                    catch { mid = 0; }
                   
  

                    try
                    {
                        code = dgv_tax.Rows[i].Cells[1].Value.ToString().Trim();
                    }
                    catch { }
                    if (code != "")
                    {

                        String chkdupcode = iuser.CheckDuplicateCode(code, masid, "TaxmasterExistsCode");

                        if (chkdupcode == "Y")
                        {
                            MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Tax Master");

                            return;
                        }

                    }
                   

                    try
                    {
                        grpid = int .Parse (dgv_tax.Rows[i].Cells[2].Value.ToString());

                       
                    }
                    catch { }
                    //try
                    //{
                    //    grpid = icomon.GetMasterIdUsingName(group, "fl_taxmaster  ");
                    //}
                    //catch { grpid = 0; }

                    //if (grpid == 0)
                    //{
                    //    MessageBox.Show("Group Invalid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //    return;
                    //}

                    groupacctype = icomon.GetAccountTypeUsingID(grpid.ToString(), "fl_taxmaster");

                     


                    try
                    {
                        printname = dgv_tax.Rows[i].Cells[3].Value.ToString().Trim();
                    }
                    catch { }
                    if (printname == "")
                    {
                        MessageBox.Show("Print Name Cannot be Empty", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    try
                    {
                        tamilname = dgv_tax.Rows[i].Cells[4].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        taxtype = int.Parse(dgv_tax.Rows[i].Cells[5].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        CGST = double.Parse(dgv_tax.Rows[i].Cells[6].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        SGST = double.Parse(dgv_tax.Rows[i].Cells[7].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        IGST = double.Parse(dgv_tax.Rows[i].Cells[8].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        CESS = double.Parse(dgv_tax.Rows[i].Cells[9].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tax1 = double.Parse(dgv_tax.Rows[i].Cells[10].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tax2 = double.Parse(dgv_tax.Rows[i].Cells[11].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tax3 = double.Parse(dgv_tax.Rows[i].Cells[12].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tax4 = double.Parse(dgv_tax.Rows[i].Cells[13].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tax5 = double.Parse(dgv_tax.Rows[i].Cells[14].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tax6 = double.Parse(dgv_tax.Rows[i].Cells[15].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tax7 = double.Parse(dgv_tax.Rows[i].Cells[16].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tax8 = double.Parse(dgv_tax.Rows[i].Cells[17].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tax9 = double.Parse(dgv_tax.Rows[i].Cells[18].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tax10= double.Parse(dgv_tax.Rows[i].Cells[19].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        taxvoucher = int.Parse(dgv_tax.Rows[i].Cells[20].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                       username = dgv_tax.Rows[i].Cells[21].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        user = icomon.GetMasterIdUsingName(username, "fl_user");
                    }
                    catch { user = 0; }
                    try
                    {
                        status = int.Parse(dgv_tax.Rows[i].Cells[22].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        creationdt = dgv_tax.Rows[i].Cells[23].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        creationtime = dgv_tax.Rows[i].Cells[24].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        lasteditdt = dgv_tax.Rows[i].Cells[25].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        lastedittime = dgv_tax.Rows[i].Cells[26].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        double myOAcreationdt = double.Parse(creationdt);
                        DateTime mycreationdt = DateTime.FromOADate(myOAcreationdt);
                        creationdt = mycreationdt.ToString("yyyy-MM-dd");
                   }
                    catch { }
                    try
                    {
                        double myOAcreationtime = double.Parse(creationtime);
                        DateTime mycreationtime  = DateTime.FromOADate(myOAcreationtime );
                        creationdt = mycreationtime .ToString("yyyy-MM-dd");
                    }
                    catch { }
                    try
                    {
                        double myOAlasteditdt = double.Parse(lasteditdt);
                        DateTime mylasteditdt = DateTime.FromOADate(myOAlasteditdt);
                        lasteditdt = mylasteditdt.ToString("yyyy-MM-dd");
                    }
                    catch { }
                    try
                    {
                        double myOAlastedittime = double.Parse(lastedittime);
                        DateTime mylastedittime = DateTime.FromOADate(myOAlastedittime);
                        lasteditdt = mylastedittime.ToString("yyyy-MM-dd");
                    }
                    catch { }

                  
                     if (mid == 0)
                    {

                        //seqid = icomon.GetSeqid(grpid.ToString(), master_table);
                      
                        //seqid = seqid + 1;

                        //if (seqid == 0)
                        //{
                        //    MessageBox.Show("Invalid Seqid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //    return;
                        //}

                        int savchk = iuser.InsertTaxMaster(seqid, name.Trim(),code.Trim(), grpid, printname.Trim(), tamilname.Trim(), taxtype, CGST, SGST, IGST, CESS, tax1, tax2, tax3, tax4, tax5, tax6, tax7, tax8, tax9, tax10, taxvoucher, user, status);
                       
                        if (savchk > 0)
                        {
                            bool updchk = icomon.UpdateAccountsSequence(seqid, savchk, master_table);


                           // int productchk = iprtmas.GetProductChk(savchk);
                           // if (productchk == 0)
                           // {

                                //  iccm.InsertUnitConversion(savchk, baseunits, purchaseunits, salesunits,0, 0, 0, 0, 0, 0);
                          //  }
                          //  else
                           // {
                                 // iccm.UpdateUnitConversion(savchk, baseunits, purchaseunits, salesunits, 0, 0, 0, 0, 0, 0);
                           // }


                          //   iccm.InsertRateMaster(savchk, pricebookid, accountid, 1, costcenterid, Date, sellingrate, srate1, srate2, srate3, srate4, srate5, srate6, srate7, srate8, salestax, purchasetax);//sellingrate

                           //  iccm.InsertRateMaster(savchk, pricebookid, accountid, 2, costcenterid, Date, buyingrate, brate1, brate2, brate3, brate4, brate5, brate6, brate7, brate8, salestax, purchasetax);//buyingrate
                        }
                        
                    }

                    else if ((mid >0)  && (chk_update.Checked ==true))
                    {
                        int sequ = 0;
                        int defaccu = 0;

                        //sequ = icomon.GetSeqid(mid.ToString(), master_table);
                        //defaccu = icomon.GetDefAccUsingMasterid(mid.ToString(), master_table);

                     
                        //if (sequ ==0) 

                        //{
                        //    MessageBox.Show("Invalid Seqid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //    return;
                        //}

                        chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
                        ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);

                       
                     

                        try
                        {

                            iuser.UpdateTaxMaster(mid, sequ, name.Trim(), code.Trim(), grpid, printname.Trim(),tamilname .Trim (), taxtype, CGST, SGST, IGST, CESS, tax1, tax2, tax3, tax4, tax5, tax6, tax7, tax8, tax9, tax10, taxvoucher, user, status);
                        }
                        catch { }

                       // int productchk = iprtmas.GetProductChk(mid);

                       // if (productchk == 0)
                       // {

                       //   //  iccm.InsertUnitConversion(mid, baseunits, purchaseunits, salesunits, 0, 0, 0, 0, 0, 0);
                       // }
                       // else
                       // {

                       //    //  iccm.UpdateUnitConversion(mid, baseunits, purchaseunits, salesunits, 0, 0, 0, 0, 0, 0);

                            
                       // }
                       // int srid = 0;
                       // int brid = 0;
                 



                       //// srid = iratemas.updateratemaster(mid, 1, Date);
                       // //brid = iratemas.updateratemaster(mid, 2, Date);

                       // if (srid==0)
                       // {
                       //      //iccm.InsertRateMaster(mid , pricebookid, accountid, 1, costcenterid, Date, sellingrate, srate1, srate2, srate3, srate4, srate5, srate6, srate7, srate8, salestax, purchasetax);
                       // }
                       // else
                       // {
                       //    // iccm.UpdateRateMaster(account, costcenter, sellingrate, srate1, srate2, srate3, srate4, srate5, srate6, srate7, srate8, salestax, purchasetax, srid);
                       // }

                       // if (brid == 0)
                       // {
                       //   //  iccm.InsertRateMaster(mid , pricebookid, accountid, 2, costcenterid, Date, buyingrate, brate1, brate2, brate3, brate4, brate5, brate6, brate7, brate8, salestax, purchasetax);
                       // }
                       // else
                       // {
                       //     // iccm.UpdateRateMaster(account, costcenter, buyingrate, brate1, brate2, brate3, brate4, brate5, brate6, brate7, brate8, salestax, purchasetax, brid);
                       // }


                       // try
                       // {

                       //    // icomon.UpdateCustomColumnUsingId(mid, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, frm_accountsearch.instance.master_tablecustom);

                       // }
                       // catch { }

                       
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

            icomon.fileoption(cmb_fileoption, btn_cancelfile, pnl_select_file, btn_ok, "taxmstr");
            //try
            //{


            //    string sor = @"C:\Users\User\Documents\";

            //    string des = @"C:\Tera import\";

            //    string[] textFiles = Directory.GetFiles(sor, "*.xlsx");

            //    foreach (string textFile in textFiles)
            //    {
            //        string fileName = textFile.Substring(sor.Length);

            //        if (fileName == "taxmstr.xlsx")

            //            try
            //            {
            //                File.Copy(Path.Combine(sor, "taxmstr.xlsx"),
            //                 Path.Combine(des, "taxmstr.xlsx"), true);


            //            }
            //            catch { }


            //    }


            //    MessageBox.Show("Localdisk(C:)Folder Teraimport Save Sucessfully");

            //}
            //catch { }
        }
  

    }
}
