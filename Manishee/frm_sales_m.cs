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
    public partial class  frm_sales_m : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        IProductMaster iprtmas = new ProductMasterClass();
        Iarea Aream = new AreaClass();
        Isalesman salesm = new salesClass();
        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;
        Excel.Range range;
        public String master_storeprocexistcode = "";
        String master_table = "fl_sales";
        
        string filePath = string.Empty;
        String chkconnstr = "";
        
        int masid = 0;


        public frm_sales_m()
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
                            dgv_sales.Rows.Clear();
                        }
                        catch { }

                        for (int i = 0; i <= rw - 2; i++)
                        {

                            var row = new DataGridViewRow();

                            dgv_sales.Rows.Add(row);
                        }

                        for (rCnt = 2; rCnt <= rw; rCnt++)
                        {
                            for (cCnt = 1; cCnt <= cl; cCnt++)
                            {
                                try
                                {
                                    str = "";
                                    str = (string)(range.Cells[rCnt, cCnt] as Excel.Range).Value2.ToString();
                                    dgv_sales.Rows[rCnt - 2].Cells[cCnt - 1].Value = str.Trim();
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
            cnt = dgv_sales.Rows.Count-2;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = cnt;
            progressBar1.Value = 0;

            for (i = 0; i <= cnt; i++)

            {
                int seqid = 0;
                String name = "";
                int mid = 0;
                String code = "";
                String printname = "";
                String address = "";
                int grpid = 0;
                String pin = "";
                int user = 0;
                int status = 0;
                String group = "";
                int groupacctype = 0;
                String countercode = "";
                String mobile = "";
                String extn = "";
                String alterphone = "";
                String mail = "";
                String dob = "";
                String annivarsary = "";
                int area = 0;
                String areaname = "";
                String pincode = "";
                int city = 0;
                String cityname = "";
                int state = 0;
                String statename = "";
                int country = 0;
                String countryname = "";
               
                      
              try
                {
                   
                   
  

                    try
                    {
                        name  = dgv_sales.Rows[i].Cells[0].Value.ToString().Trim();
                    }
                    catch { }
                   

                   // MessageBox.Show(name);

                    if (name  =="")
                    {
                        MessageBox.Show("Name Cannot be Empty", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    try
                    {
                        mid = icomon.GetMasterIdUsingName(name, "fl_sales"); 
                    }
                    catch { mid = 0; }
                   



                    try
                    {
                        code = dgv_sales.Rows[i].Cells[1].Value.ToString().Trim();
                    }
                    catch { }
                    if (code != "")
                    {

                        String chkdupcode = Aream.CheckDuplicateCode(code, mid, "salesdupcode");

                        if (chkdupcode == "Y")
                        {
                            MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - Sales");

                            return;
                        }

                    }
                   

                    try
                    {
                        group = dgv_sales.Rows[i].Cells[2].Value.ToString().Trim();


                    }
                    catch { }
                    //try
                    //{
                    //    grpid = icomon.GetMasterIdUsingName(group, "fl_sales  ");
                    //}
                    //catch { grpid = 0; }

                    //if (grpid == 0)
                    //{
                    //    MessageBox.Show("Group Invalid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //    return;
                    //}

                    groupacctype = icomon.GetAccountTypeUsingID(grpid.ToString(), "fl_sales");

                    try
                    {
                        printname = dgv_sales.Rows[i].Cells[3].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        countercode = dgv_sales.Rows[i].Cells[4].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        mobile = dgv_sales.Rows[i].Cells[5].Value.ToString().Trim();

                    }
                    catch { }

                    try
                    {
                        extn = dgv_sales.Rows[i].Cells[6].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        alterphone = dgv_sales.Rows[i].Cells[7].Value.ToString().Trim();

                    }
                    catch { }

                    try
                    {
                        mail = dgv_sales.Rows[i].Cells[8].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        dob = dgv_sales.Rows[i].Cells[9].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        annivarsary = dgv_sales.Rows[i].Cells[10].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        address = dgv_sales.Rows[i].Cells[11].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        areaname = dgv_sales.Rows[i].Cells[12].Value.ToString().Trim();

                    }
                    catch { }


                    try
                    {
                        area = icomon.GetMasterIdUsingName(areaname, "fl_area");
                    }
                    catch { area = 0; }
                    try
                    {
                        pincode = dgv_sales.Rows[i].Cells[13].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        cityname = dgv_sales.Rows[i].Cells[14].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        city = icomon.GetMasterIdUsingName(cityname, "fl_city");
                    }
                    catch { city = 0; }
                    try
                    {
                        statename = dgv_sales.Rows[i].Cells[15].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        state = icomon.GetMasterIdUsingName(statename, "fl_state");
                    }
                    catch { state = 0; }
                    try
                    {
                        countryname = dgv_sales.Rows[i].Cells[16].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        country = icomon.GetMasterIdUsingName(countryname, "fl_country");
                    }
                    catch { country = 0; }

                    try
                    {
                        double myOAdob = double.Parse(dob);
                        DateTime mydob = DateTime.FromOADate(myOAdob);
                        dob = mydob.ToString("yyyy-MM-dd");


                    }
                    catch { }
                    try
                    {
                        double myOAannivarsary = double.Parse(annivarsary);
                        DateTime myannivarsary = DateTime.FromOADate(myOAannivarsary);
                        annivarsary = myannivarsary.ToString("yyyy-MM-dd");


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

                        int savchk = salesm.insertsales(seqid, name.Trim(), code.Trim(), grpid, printname.Trim(), countercode.Trim(), mobile.Trim(), extn.Trim(), alterphone.Trim(), mail.Trim(), address.Trim(), area, pincode.Trim(), city, state, country);
                       
                        if (savchk > 0)
                        {
                            bool updchk = icomon.UpdateAccountsSequence(seqid, savchk, master_table);


                            //int productchk = iprtmas.GetProductChk(savchk);//ori
                            //if (productchk == 0)//ori
                            //{

                                //  iccm.InsertUnitConversion(savchk, baseunits, purchaseunits, salesunits,0, 0, 0, 0, 0, 0);
                            //}
                            //else//ori
                            //{
                                //  iccm.UpdateUnitConversion(savchk, baseunits, purchaseunits, salesunits, 0, 0, 0, 0, 0, 0);
                            //}


                        }
                        
                    }

                    else if ((mid >0)  && (chk_update.Checked ==true))
                    {
                        int sequ = 0;
                        int defaccu = 0;

                        //sequ = icomon.GetSeqid(mid.ToString(), master_table);
                        //defaccu = icomon.GetDefAccUsingMasterid(mid.ToString(), master_table);


                        //if (sequ == 0)
                        //{
                        //    MessageBox.Show("Invalid Seqid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //    return;
                        //}

                        chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
                        ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);

                       
                     

                        try
                        {

                            salesm.updatesales(mid, sequ, name.Trim(), code.Trim(), grpid, printname.Trim(), countercode.Trim(), mobile.Trim(), extn.Trim(), alterphone.Trim(), mail.Trim(), address.Trim(), area, pincode.Trim(), city, state, country);
                        }
                        catch { }

                        //int productchk = iprtmas.GetProductChk(mid);//ori

                        //if (productchk == 0)//ori
                        //{

                            //iccm.InsertUnitConversion(mid, baseunits, purchaseunits, salesunits, 0, 0, 0, 0, 0, 0);
                        //}
                        //else//ori
                        //{

                            // iccm.UpdateUnitConversion(mid, baseunits, purchaseunits, salesunits, 0, 0, 0, 0, 0, 0);

                            
                        //}

                        //int srid = 0;//ori
                        //int brid = 0;//ori
                 



                       // srid = iratemas.updateratemaster(mid, 1, Date);
                      //  brid = iratemas.updateratemaster(mid, 2, Date);

                        //if (srid == 0)//ori
                        //{
                            // iccm.InsertRateMaster(mid , pricebookid, accountid, 1, costcenterid, Date, sellingrate, srate1, srate2, srate3, srate4, srate5, srate6, srate7, srate8, salestax, purchasetax);
                       //}
                       //else//ori
                        //{
                            //iccm.UpdateRateMaster(account, costcenter, sellingrate, srate1, srate2, srate3, srate4, srate5, srate6, srate7, srate8, salestax, purchasetax, srid);
                        //}

                        //if (brid == 0)//ori
                        //{
                            //iccm.InsertRateMaster(mid , pricebookid, accountid, 2, costcenterid, Date, buyingrate, brate1, brate2, brate3, brate4, brate5, brate6, brate7, brate8, salestax, purchasetax);
                        //}
                       //else//ori
                        //{
                            // iccm.UpdateRateMaster(account, costcenter, buyingrate, brate1, brate2, brate3, brate4, brate5, brate6, brate7, brate8, salestax, purchasetax, brid);
                        //}


                      

                       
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
            icomon.fileoption(cmb_fileoption, btn_cancelfile, pnl_select_file, btn_ok, "salesmstr");
            //try
            //{


            //    string sor = @"C:\Users\User\Documents\";

            //    string des = @"C:\Tera import\";

            //    string[] textFiles = Directory.GetFiles(sor, "*.xlsx");

            //    foreach (string textFile in textFiles)
            //    {
            //        string fileName = textFile.Substring(sor.Length);

            //        if (fileName == "salesmstr.xlsx")

            //            try
            //            {
            //                File.Copy(Path.Combine(sor, "salesmstr.xlsx"),
            //                 Path.Combine(des, "salesmstr.xlsx"), true);


            //            }
            //            catch { }


            //    }


            //    MessageBox.Show("Localdisk(C:)Folder Teraimport Save Sucessfully");

            //}
            //catch { }
        }  


    }
}
