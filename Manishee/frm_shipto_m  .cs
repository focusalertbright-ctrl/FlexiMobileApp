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
using System.Net;
using System.Data.SqlClient;



 


namespace Manishee
{
    public partial class frm_shipto_m : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        IAccountMaster iaccmas = new AccountMasterClass();
        IProductMaster iprtmas = new ProductMasterClass();
        IRateMaster iratemas = new RateMasterClass();
        ICostcenterMaster iccm = new CostcenterMasterClass();
        IWarehouseMaster iwhm = new WarehouseMasterClass();
        IShiptoMaster ishipto = new ShiptoMasterClass();
        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Workbook xlWorkBook2;
        Excel.Worksheet xlWorkSheet;
        Excel.Range range;
        String master_storeprocexistcode = "ShipToExistsCode";
        String master_table = "fl_shiptomaster";
        String master_tableheader = "fl_shiptoheader";
        String master_tablecustom = "fl_shiptomastercustom";
        String master_tableattach = "fl_shiptomasterAttach";
        string filePath = string.Empty;
        String chkconnstr = "";

        int masid = 0;
        // frm_accountsearch tabledetail = new frm_accountsearch();


        public frm_shipto_m()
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





                if ((rw == 1) || (rw == 0))
                {
                    MessageBox.Show("No Data Found", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                progressBar1.Minimum = 0;
                progressBar1.Maximum = rw;
                progressBar1.Value = 0;

                try
                {
                    dgv_shipto.Rows.Clear();
                }
                catch { }

                for (int i = 0; i <= rw - 2; i++)
                {

                    var row = new DataGridViewRow();

                    dgv_shipto.Rows.Add(row);
                }

                for (rCnt = 2; rCnt <= rw; rCnt++)
                {
                    for (cCnt = 1; cCnt <= cl; cCnt++)
                    {
                        try
                        {
                            str = "";
                            str = (string)(range.Cells[rCnt, cCnt] as Excel.Range).Value2.ToString();
                            dgv_shipto.Rows[rCnt - 2].Cells[cCnt - 1].Value = str.Trim();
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
            if (cmb_product.SelectedIndex == -1)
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

                String fnp = Path.GetFileName(filePath);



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
            cnt = dgv_shipto.Rows.Count - 2;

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
                String countrycode = "";
                String mobile = "";
                String extn = "";
                String alterphone = "";
                String email = "";
                DateTime dob = DateTime.Now;
                DateTime annivarsary = DateTime.Now;
                String datedefvl = "2022-12-01";
                String address = "";

                int area = 0;
                String areaname = "";
                String pincode = "";
                int city = 0;
                String cityname = "";
                int state = 0;
                String statename = "";
                int country = 0;
                String countryname = "";
                String GSTIN = "";
                String pan = "";
                int typeoftexpayer = 0;
                int businesstype = 0;
                int shipto = 0;
                String reffername = "";
                String reffernamemobileno = "";
                int customersource = 0;
                int creditdays = 0;
                double creditlimit = 0;
                String tamilname = "";
                int AccounType = 0;
                int Gtype = 0;
                int IsGrp = 0;
                int PayTerms = 0;
                String PayTermsname = "";
                int costcenter = 0;
                String costcentername = "";
                int headerid = 0;
                int customid = 0;
                int defaultacc = 0;
                int attid = 0;
                int custid = 0;
                int groupacctype = 0;
                int user = 0;
                int status = 0;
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
                int masid = 0;
                String Date = "";

                try
                {




                    try
                    {
                        name = dgv_shipto.Rows[i].Cells[0].Value.ToString().Trim();
                    }
                    catch { }



                    if (name == "")
                    {
                        MessageBox.Show("Name Cannot be Empty", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    try
                    {
                        mid = icomon.GetMasterIdUsingName(name, "fl_shiptomaster");
                    }
                    catch { mid = 0; }
                    


                    try
                    {
                        code = dgv_shipto.Rows[i].Cells[1].Value.ToString().Trim();
                    }
                    catch { }
                    if (code != "")
                    {

                        String chkdupcode = icomon.CheckDuplicateCode(code, mid, master_storeprocexistcode);

                        if (chkdupcode == "Y")
                        {
                            MessageBox.Show("Duplicate Code Found !!!!!", "Manishee - ShipToExistsCode");

                            return;
                        }
                    }

                   

                    try
                    {
                        group = dgv_shipto.Rows[i].Cells[2].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        grpid = icomon.GetMasterIdUsingName(group, "fl_shiptomaster");
                    }
                    catch { grpid = 0; }

                    if (grpid == 0)
                    {
                        MessageBox.Show("Group Invalid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    groupacctype = icomon.GetAccountTypeUsingID(grpid.ToString(), "fl_shiptomaster");




                    try
                    {
                        printname = dgv_shipto.Rows[i].Cells[3].Value.ToString().Trim();
                    }
                    catch { }
                    if (printname == "")
                    {
                        MessageBox.Show("Print Name Cannot be Empty", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }


                    try
                    {
                        countrycode = dgv_shipto.Rows[i].Cells[4].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        mobile = dgv_shipto.Rows[i].Cells[5].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        extn = dgv_shipto.Rows[i].Cells[6].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        alterphone = dgv_shipto.Rows[i].Cells[7].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        email = dgv_shipto.Rows[i].Cells[8].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {

                        dob = DateTime.Parse(datedefvl);
                        dob = DateTime.Parse(dgv_shipto.Rows[i].Cells[9].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        annivarsary = DateTime.Parse(datedefvl);
                        annivarsary = DateTime.Parse(dgv_shipto.Rows[i].Cells[10].Value.ToString().Trim());
                    }
                    catch { }

                    try
                    {
                        address = dgv_shipto.Rows[i].Cells[11].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        areaname = dgv_shipto.Rows[i].Cells[12].Value.ToString().Trim();

                    }
                    catch { }

                    try
                    {
                        area = icomon.GetMasterIdUsingName(areaname, "fl_area");
                    }
                    catch { area = 0; }
                    try
                    {
                        pincode = dgv_shipto.Rows[i].Cells[13].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        cityname = dgv_shipto.Rows[i].Cells[14].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        city = icomon.GetMasterIdUsingName(cityname, "fl_city");
                    }
                    catch { city = 0; }
                    try
                    {
                        statename = dgv_shipto.Rows[i].Cells[15].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        state = icomon.GetMasterIdUsingName(statename, "fl_state");
                    }
                    catch { state = 0; }
                    try
                    {
                        countryname = dgv_shipto.Rows[i].Cells[16].Value.ToString().Trim();

                    }
                    catch { }
                    try
                    {
                        country = icomon.GetMasterIdUsingName(countryname, "fl_country");
                    }
                    catch { country = 0; }
                    try
                    {
                        GSTIN = dgv_shipto.Rows[i].Cells[17].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        pan = dgv_shipto.Rows[i].Cells[18].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        typeoftexpayer = int.Parse(dgv_shipto.Rows[i].Cells[19].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        businesstype = int.Parse(dgv_shipto.Rows[i].Cells[20].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        shipto = int.Parse(dgv_shipto.Rows[i].Cells[21].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        reffername = dgv_shipto.Rows[i].Cells[22].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        reffernamemobileno = dgv_shipto.Rows[i].Cells[23].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        customersource = int.Parse(dgv_shipto.Rows[i].Cells[24].Value.ToString().Trim());
                    }
                    catch { }
                    try
                    {
                        creditdays = int.Parse(dgv_shipto.Rows[i].Cells[25].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        creditlimit = double.Parse(dgv_shipto.Rows[i].Cells[26].Value.ToString().Trim());

                    }
                    catch { }
                    try
                    {
                        tamilname = dgv_shipto.Rows[i].Cells[27].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {

                        AccounType = int.Parse(dgv_shipto.Rows[i].Cells[28].Value.ToString().Trim());


                    }
                    catch { AccounType = 1; }
                    try
                    {
                        Gtype = int.Parse(dgv_shipto.Rows[i].Cells[29].Value.ToString().Trim());


                    }
                    catch { Gtype = 0; }
                    try
                    {
                        IsGrp = int.Parse(dgv_shipto.Rows[i].Cells[30].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        PayTermsname = dgv_shipto.Rows[i].Cells[31].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        PayTerms = icomon.GetMasterIdUsingName(PayTermsname, "fl_paymentterms");
                    }
                    catch { PayTerms = 0; }
                    try
                    {
                        costcentername = dgv_shipto.Rows[i].Cells[32].Value.ToString().Trim();


                    }
                    catch { }
                    try
                    {
                        costcenter = icomon.GetMasterIdUsingName(costcentername, "fl_costcentermaster");
                    }
                    catch { costcenter = 0; }
                    try
                    {

                        headerid = int.Parse(dgv_shipto.Rows[i].Cells[33].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        customid = int.Parse(dgv_shipto.Rows[i].Cells[34].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        defaultacc = int.Parse(dgv_shipto.Rows[i].Cells[35].Value.ToString().Trim());


                    }
                    catch { }

                    try
                    {
                        attid = int.Parse(dgv_shipto.Rows[i].Cells[36].Value.ToString().Trim());


                    }
                    catch { }
                    try
                    {
                        custid = int.Parse(dgv_shipto.Rows[i].Cells[37].Value.ToString().Trim());


                    }
                    catch { }

                    //custom

                    try
                    {
                        fcustom1 = dgv_shipto.Rows[i].Cells[38].Value.ToString().Trim();
                    }
                    catch { }
                    

                    try
                    {
                        fcustom2 = dgv_shipto.Rows[i].Cells[39].Value.ToString().Trim();
                    }
                    catch { }
                    

                    try
                    {
                        fcustom3 = dgv_shipto.Rows[i].Cells[40].Value.ToString().Trim();
                    }
                    catch { }
                    

                    try
                    {
                        fcustom4 = dgv_shipto.Rows[i].Cells[41].Value.ToString().Trim();
                    }
                    catch { }
                    

                    try
                    {
                        fcustom5 = dgv_shipto.Rows[i].Cells[42].Value.ToString().Trim();
                    }
                    catch { }
                    

                    try
                    {
                        fcustom6 = dgv_shipto.Rows[i].Cells[43].Value.ToString().Trim();
                    }
                    catch { }
                    

                    try
                    {
                        fcustom7 = dgv_shipto.Rows[i].Cells[44].Value.ToString().Trim();
                    }
                    catch { }
                    

                    try
                    {
                        fcustom8 = dgv_shipto.Rows[i].Cells[45].Value.ToString().Trim();
                    }
                    catch { }
                    

                    try
                    {
                        fcustom9 = dgv_shipto.Rows[i].Cells[46].Value.ToString().Trim();
                    }
                    catch { }
                    


                    try
                    {
                        fcustom10 = dgv_shipto.Rows[i].Cells[47].Value.ToString().Trim();
                    }
                    catch { }
                    

                    //


                    if (mid == 0)
                    {

                        seqid = icomon.GetSeqid(grpid.ToString(), master_table);

                        seqid = seqid + 1;

                        if (seqid == 0)
                        {
                            MessageBox.Show("Invalid Seqid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int savchk = ishipto.InsertAccount(seqid, name.Trim(), code.Trim(), grpid.ToString(), printname.Trim(), countrycode.Trim(), mobile.Trim(), extn.Trim(), alterphone.Trim(), email.Trim(), dob, annivarsary, address.Trim(), area.ToString(), pincode.Trim(), city.ToString(), state.ToString(), country.ToString(), GSTIN.Trim(), pan.Trim(), typeoftexpayer.ToString(), businesstype.ToString(), shipto.ToString(), reffername.Trim(), reffernamemobileno.Trim(), customersource.ToString(), creditdays, creditlimit, tamilname.Trim(), AccounType.ToString(), Gtype.ToString(), IsGrp, PayTerms.ToString(), costcenter.ToString(), defaultacc, custid, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, 1, 1, fimag1, fimag1, fimag1, fimag1, fimag1);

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


                            // iccm.InsertRateMaster(savchk, pricebookid, accountid, 1, costcenterid, Date, sellingrate, srate1, srate2, srate3, srate4, srate5, srate6, srate7, srate8, salestax, purchasetax);//sellingrate

                            // iccm.InsertRateMaster(savchk, pricebookid, accountid, 2, costcenterid, Date, buyingrate, brate1, brate2, brate3, brate4, brate5, brate6, brate7, brate8, salestax, purchasetax);//buyingrate
                        }

                    }

                    else if ((mid > 0) && (chk_update.Checked == true))
                    {
                        int sequ = 0;
                        int defaccu = 0;

                        sequ = icomon.GetSeqid(mid.ToString(), master_table);
                        defaccu = icomon.GetDefAccUsingMasterid(mid.ToString(), master_table);


                        if (sequ == 0)
                        {
                            MessageBox.Show("Invalid Seqid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
                        ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);




                        try
                        {

                            ishipto.UpdateCustomerMaster(mid, sequ, name.Trim(), code.Trim(), grpid, printname.Trim(), countrycode.Trim(), mobile.Trim(), extn.Trim(), alterphone.Trim(), email.Trim(), dob, annivarsary, address.Trim(), area, pincode.Trim(), city, state, country, GSTIN.Trim(), pan.Trim(), typeoftexpayer, businesstype, shipto, reffername.Trim(), reffernamemobileno.Trim(), customersource, creditdays, creditlimit, tamilname.Trim(), AccounType, Gtype, IsGrp, PayTerms, costcenter, defaultacc, custid, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, fimag1, fimag1, fimag1, fimag1, fimag1, 1, 1);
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


                        //try
                        //{

                        //    icomon.UpdateCustomColumnUsingId(mid, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, frm_accountsearch.instance.master_tablecustom);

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
            if (chk_update.Checked == true)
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

        private void btn_download_Click(object sender, EventArgs e)
         {
             icomon.fileoption(cmb_fileoption, btn_cancelfile, pnl_select_file, btn_ok, "shiptomaster");
             //try
             //{
             //    //  SaveFileDialog saveFileDialog1 = new SaveFileDialog();.

             //    //  OpenFileDialog file = new OpenFileDialog(); //open dialog to choose file  
             //    //   if (saveFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK) //if there is a file choosen by the user  
             //    //  {
             //    //  string fileExt = string.Empty;
             //    //  filePath = saveFileDialog1.FileName; //get the path of the file  
             //    //  fileExt = Path.GetExtension(filePath); //get the file extension  /


             //    //   String fnp = Path.GetFileName(filePath);

             //    // MessageBox.Show(fnp);


             //    //string sor = @"Documents\shiptomaster.xlsx";

             //    // string des = @"c\Tera import";
             //    //  File.Copy(sor,des);

             //    //  String newPath = Path.GetFullPath(des);


             //    // MessageBox.Show(newPath);


             //    //   if (fileExt.CompareTo(".xls") == 0 || fileExt.CompareTo(".xlsx") == 0)
             //    //  {
             //    // backgroundWorker1.RunWorkerAsync();

             //    //  LoadData();

             //    // System.IO.FileStream fs = (System.IO.FileStream)System.IO.OpenFile();
             //    //System.IO.FileStream _FileStream = new System.IO.FileStream(fnp, System.IO.FileMode.Open, System.IO.FileAccess.Read);


             //    // String sor = Path.Combine(@"c\Users\User\Documents\shiptomaster.xlsx");
             //    // String des = Path.Combine(@"c\Tera import");


             //    string sor = @"C:\Users\User\Documents\";

             //    string des = @"C:\Tera import\";

             //    string[] textFiles = Directory.GetFiles(sor, "*.xlsx");

             //    foreach (string textFile in textFiles)
             //    {
             //        string fileName = textFile.Substring(sor.Length);

             //        if (fileName == "shiptomaster.xlsx")

             //        try
             //        {
             //            File.Copy(Path.Combine(sor, "shiptomaster.xlsx"),
             //             Path.Combine(des, "shiptomaster.xlsx"), true);


             //        }
             //        catch { }


             //    }


             //    //  File.Copy(sor, des,true);


             //    //  String newPath = Path.GetFullPath(des);


             //    //   MessageBox.Show(newPath);

             //    //xlWorkBook = xlApp.Workbooks.Open(@"C:\Users\User\Documents\shiptomaster.xlsx");
             //    //xlWorkBook2 = xlApp.Workbooks.Open(@"C:\Tera import");
             //    //xlWorkBook2.Worksheets[0].Copy(xlWorkBook2.Worksheets[0]);
             //    //xlApp.Save("copy-worksheets.xlsx");



             //    MessageBox.Show("Localdisk(C:)Folder Teraimport Save Sucessfully");

             //    // }
             //    //  else
             //    //  MessageBox.Show("Invalid Excel File", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);

             //    //  }
             //}
             //catch { }//ori

        }



    }
}




