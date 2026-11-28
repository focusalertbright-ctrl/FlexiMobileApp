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
    public partial class frm_masterimp : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        IAccountMaster iaccmas = new AccountMasterClass();
        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;
        Excel.Range range;
        string filePath = string.Empty;
        String chkconnstr = "";
       // frm_accountsearch tabledetail = new frm_accountsearch();

        
        public frm_masterimp()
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
                            MessageBox.Show("No Data Found", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                                try
                                {
                                    str = "";
                                    str = (string)(range.Cells[rCnt, cCnt] as Excel.Range).Value2.ToString();
                                    dgv_import.Rows[rCnt - 2].Cells[cCnt - 1].Value = str.Trim();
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
            if (cmb_master.SelectedIndex ==-1)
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
            cnt = dgv_import.Rows.Count-2;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = cnt;
            progressBar1.Value = 0;

            for (i = 0; i <= cnt; i++)
            {
                String name = "";
                String printname = "";
                int mid = 0;
                String code = "";
                String group = "";
                int grpid = 0;
                String cc = "";
                String mobile = "";
                String extn = "";
                String phone = "";
                String email = "";
                String datedefvl = "1950-01-01";
                DateTime dob=DateTime .Now ;
                DateTime anniv=DateTime .Now ;
                String add="";
                String area="";
                int areaint=0;
                String pincode = "";
                String city = "";
                int cityint = 0;
                String state = "";
                int stateint = 0;
                String country = "";
                int countryint = 0;
                int defacc = 0;
                String gstin = "";
                String pan = "";
                String taxpayer = "";
                int taxpayerint = 0;
                String businesstype = "";
                int businesstypeint = 0;
                String shipto = "";
                int shiptoint = 0;
                String refename = "";
                String refermobile = "";
                String customersource = "";
                int customersourceint = 0;
                int creditdays = 0;
                double limit = 0;
                String tamilname = "";
                String accountype = "";
                int accountypeint = 0;
                int groupacctype = 0;
                int isgrp = 0;
                int seqid = 0;
                String paymenterms = "";
                int paymenttermsint = 0;
                String costcenter = "";
                int costcenterint = 0;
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
                        name = dgv_import.Rows[i].Cells[0].Value.ToString().Trim();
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
                        code = dgv_import.Rows[i].Cells[1].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {

                        group = dgv_import.Rows[i].Cells[2].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        printname = dgv_import.Rows[i].Cells[3].Value.ToString().Trim();
                    }
                    catch { }
                    /*if (printname == "")
                    {
                        MessageBox.Show("Print Name Cannot be Empty", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }*/


                    try
                    {
                        mid = icomon.GetMasterIdUsingName(name,"fl_customermaster");
                    }
                    catch { mid = 0; }

                     

                    if (code != "")
                    {

                        String chkdupcode = icomon.CheckDuplicateCode(code, mid, "CustomermasterExistsCode");

                        if (chkdupcode == "Y")
                        {
                            int mk = 0;
                            mk = i + 1;
                            MessageBox.Show("Duplicate Code Found !!!!! Row No : " + mk + " : " + code, "Manishee - Finiancial Year");

                            return;
                        }

                    }



                    try
                    {
                        grpid = icomon.GetMasterIdUsingName(group, "fl_customermaster");
                    }
                    catch { grpid = 0; }

                    if (grpid == 0)
                    {
                        MessageBox.Show("Group Invalid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    groupacctype = icomon.GetAccountTypeUsingID(grpid.ToString(), "fl_customermaster");

                     

                    try
                    {
                        cc = dgv_import.Rows[i].Cells[4].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        mobile = dgv_import.Rows[i].Cells[5].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        extn = dgv_import.Rows[i].Cells[6].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        phone = dgv_import.Rows[i].Cells[7].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        email = dgv_import.Rows[i].Cells[8].Value.ToString().Trim();
                    }
                    catch { }

                   

                    try
                    {

                        dob = DateTime.Parse(datedefvl);
                        dob = DateTime.Parse(dgv_import.Rows[i].Cells[9].Value.ToString().Trim());

                    }
                    catch { }

                    try
                    {
                        anniv = DateTime.Parse(datedefvl);
                        anniv = DateTime.Parse(dgv_import.Rows[i].Cells[10].Value.ToString().Trim());
                    }
                    catch { }

                    try
                    {
                        add = dgv_import.Rows[i].Cells[11].Value.ToString().Trim();

                    }
                    catch { }

                    try
                    {
                        area = dgv_import.Rows[i].Cells[12].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        areaint = icomon.GetMasterIdUsingName(area, "fl_area");
                    }
                    catch { areaint = 0; }


                    try
                    {
                        pincode = dgv_import.Rows[i].Cells[13].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {

                        city = dgv_import.Rows[i].Cells[14].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        cityint = icomon.GetMasterIdUsingName(city, "fl_city");
                    }
                    catch { cityint = 0; }

                    try
                    {

                        state = dgv_import.Rows[i].Cells[15].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        stateint = icomon.GetMasterIdUsingName(state, "fl_state");
                    }
                    catch { stateint = 0; }


                    try
                    {
                        country = dgv_import.Rows[i].Cells[16].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        countryint = icomon.GetMasterIdUsingName(country, "fl_country");
                    }
                    catch { countryint = 0; }


                    try
                    {
                        gstin = dgv_import.Rows[i].Cells[17].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        pan = dgv_import.Rows[i].Cells[18].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        taxpayer = dgv_import.Rows[i].Cells[19].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        taxpayerint = icomon.GetMasterIdUsingName(taxpayer, "fl_taxpayer");
                    }
                    catch { taxpayerint = 0; }

                    /*if (taxpayerint == 0)
                    {
                        MessageBox.Show("Taxpayer Cannot be Empty", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }*/


                    try
                    {
                        businesstype = dgv_import.Rows[i].Cells[20].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        businesstypeint = icomon.GetMasterIdUsingName(businesstype, "fl_businesstype");
                    }
                    catch { businesstypeint = 0; }

                    /*if (businesstypeint == 0)
                    {
                        MessageBox.Show("BusinessType Cannot be Empty", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }*/

                    try
                    {

                        shipto = dgv_import.Rows[i].Cells[21].Value.ToString().Trim();
                    }
                    catch { }
                    try
                    {
                        shiptoint = icomon.GetMasterIdUsingName(shipto, "fl_shiptomaster");
                    }
                    catch { shiptoint = 0; }

                    try
                    {
                        refename = dgv_import.Rows[i].Cells[22].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        refermobile = dgv_import.Rows[i].Cells[23].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        customersource = dgv_import.Rows[i].Cells[24].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        customersourceint = 0;
                    }
                    catch { customersourceint = 0; }

                    try
                    {

                        creditdays = int.Parse(dgv_import.Rows[i].Cells[25].Value.ToString().Trim());
                    }
                    catch { }

                    try
                    {

                        limit = Double.Parse(dgv_import.Rows[i].Cells[26].Value.ToString().Trim());
                    }
                    catch { }

                    try
                    {
                        tamilname = dgv_import.Rows[i].Cells[27].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {

                        accountype = dgv_import.Rows[i].Cells[28].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        accountypeint = icomon.GetMasterIdUsingName(accountype, "fl_accountype");
                    }
                    catch { accountypeint = 0; }

                    if (accountypeint == 0)
                    {
                        MessageBox.Show("AccountType Cannot be Empty", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }


                    try
                    {
                        isgrp = int.Parse(dgv_import.Rows[i].Cells[29].Value.ToString().Trim());
                    }
                    catch { isgrp = 0; }

                    try
                    {
                        paymenterms = dgv_import.Rows[i].Cells[30].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        paymenttermsint = icomon.GetMasterIdUsingName(paymenterms, "fl_paymentterms");
                    }
                    catch { paymenttermsint = 0; }


                    try
                    {
                        costcenter = dgv_import.Rows[i].Cells[31].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        costcenterint = icomon.GetMasterIdUsingName(costcenter, "fl_costcentermaster");
                    }
                    catch { costcenterint = 0; }
                    try
                    {
                        fcustom1 = dgv_import.Rows[i].Cells[32].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom2 = dgv_import.Rows[i].Cells[33].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom3 = dgv_import.Rows[i].Cells[34].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom4 = dgv_import.Rows[i].Cells[35].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom5 = dgv_import.Rows[i].Cells[36].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom6 = dgv_import.Rows[i].Cells[37].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom7 = dgv_import.Rows[i].Cells[38].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom8 = dgv_import.Rows[i].Cells[39].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom9 = dgv_import.Rows[i].Cells[40].Value.ToString().Trim();
                    }
                    catch { }

                    try
                    {
                        fcustom10 = dgv_import.Rows[i].Cells[41].Value.ToString().Trim();
                    }
                    catch { }

                     

                    if (mid == 0)
                    {

                        seqid = icomon.GetSeqid(grpid.ToString(), "fl_customermaster");
                        seqid = seqid + 1;

                        if (seqid == 0)
                        {
                            MessageBox.Show("Invalid Seqid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int savchk = iaccmas.InsertAccount(seqid, name.Trim(), code.Trim(), grpid.ToString(), printname.Trim(), cc.Trim(), mobile.Trim(), extn.Trim(), phone.Trim(), email.Trim(), dob, anniv, add, areaint.ToString(), pincode.Trim(), cityint.ToString(), stateint.ToString(), countryint.ToString(), gstin.Trim(), pan.Trim(), taxpayerint.ToString(), businesstypeint.ToString(), shiptoint.ToString(), refename.Trim(), refermobile.Trim(), customersourceint.ToString(), creditdays, limit, tamilname.Trim(), accountypeint.ToString(), groupacctype.ToString(), isgrp, paymenttermsint.ToString(), costcenterint.ToString(), defacc, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10,1, 1, fimag1, fimag1, fimag1, fimag1, fimag1);
                        if (savchk > 0)
                        {
                            bool updchk = icomon.UpdateAccountsSequence(seqid, savchk, "fl_customermaster");
                            
                        }
                        
                    }

                    else if ((mid >0)  && (chk_update.Checked ==true))
                    {
                        int sequ = 0;
                        int defaccu = 0;

                        sequ = icomon.GetSeqid(mid.ToString(), "fl_customermaster");
                        defaccu = icomon.GetDefAccUsingMasterid(mid.ToString(), "fl_customermaster");
                        

                        if (sequ ==0)
                        {
                            MessageBox.Show("Invalid Seqid", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
                        ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);

                        fl_customermaster obju = manisheedb.fl_customermasters.SingleOrDefault(E => E.fmasterid == mid);

                    //    fl_customermastercustom obju1 = manisheedb.fl_customermastercustoms.SingleOrDefault(E => E.fcustomid == mid);

                        obju.fseqid = sequ;
                        obju.fcode = code.Trim();
                        obju.fgrpid = grpid;
                        obju.fprintname = printname.Trim();
                        obju.fcountrycode = cc.Trim();
                        obju.fmobile = mobile.Trim();
                        obju.fextn = extn.Trim();
                        obju.falterphone = phone.Trim();
                        obju.femail = email.Trim();
                        obju.fdob = dob;
                        obju.fannivarsary = anniv;
                        obju.faddress = add.Trim();
                        obju.farea = areaint;
                        obju.fpincode = pincode.Trim();
                        obju.fcity = cityint;
                        obju.fstate = stateint;
                        obju.fcountry = countryint;
                        obju.fGSTIN = gstin.Trim();
                        obju.fpan = pan.Trim();
                        obju.ftypeoftexpayer = taxpayerint;
                        obju.fbusinesstype = businesstypeint;
                        obju.fshipto = shiptoint;
                        obju.freffername = refename.Trim();
                        obju.freffernamemobileno = refermobile.Trim();
                        obju.fcustomersource = customersourceint;
                        obju.fcreditdays = creditdays;
                        obju.fcreditlimit = limit;
                        obju.ftamilname = tamilname.Trim();
                        obju.fAccounType = accountypeint;
                        obju.fGtype = groupacctype;
                        obju.fIsGrp = isgrp;
                        obju.fPayTerms = paymenttermsint;
                        obju.fcostcenter = costcenterint;
                        obju.fdefaultacc = defaccu;

                        

                        manisheedb.SubmitChanges();

                        try
                        {

                            icomon.UpdateCustomColumnUsingId(mid, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10,frm_accountsearch.instance.master_tablecustom);

                        }
                        catch { }

                        //obju1.fcustom1 = fcustom1;
                        //obju1.fcustom2 = fcustom2;
                        //obju1.fcustom3 = fcustom3;
                        //obju1.fcustom4 = fcustom4;
                        //obju1.fcustom5 = fcustom5;
                        //obju1.fcustom6 = fcustom6;
                        //obju1.fcustom7 = fcustom7;
                        //obju1.fcustom8 = fcustom8;
                        //obju1.fcustom9 = fcustom9;
                        //obju1.fcustom10 = fcustom10;


                        //bool updtflg = false;

                        //try
                        //{
                        //   // int savchk = iaccmas.InsertAccount(seqid, name.Trim(), code.Trim(), grpid.ToString(), printname.Trim(), cc.Trim(), mobile.Trim(), extn.Trim(), phone.Trim(), email.Trim(), dob, anniv, add, areaint.ToString(), pincode.Trim(), cityint.ToString(), stateint.ToString(), countryint.ToString(), gstin.Trim(), pan.Trim(), taxpayerint.ToString(), businesstypeint.ToString(), shiptoint.ToString(), refename.Trim(), refermobile.Trim(), customersourceint.ToString(), creditdays, limit, tamilname.Trim(), accountypeint.ToString(), groupacctype.ToString(), isgrp, paymenttermsint.ToString(), costcenterint.ToString(), defacc, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, 1, 1, fimag1, fimag1, fimag1, fimag1, fimag1);
                        //    //updtflg = iaccmas.UpdateCustomerMaster(mid, sequ, name.Trim(), code.Trim(), grpid, printname.Trim(), cc.Trim(), mobile.Trim(), extn.Trim(), phone.Trim(), email.Trim(), dob, anniv, add, areaint.ToString(), pincode.Trim(), cityint.ToString(), stateint.ToString(), countryint.ToString(), gstin.Trim(), pan.Trim(), taxpayerint.ToString(), businesstypeint.ToString(), shiptoint.ToString(), refename.Trim(), refermobile.Trim(), customersourceint.ToString(), creditdays, limit, tamilname.Trim(), accountypeint.ToString(), groupacctype.ToString(), isgrp, paymenttermsint.ToString(), costcenterint.ToString(), defacc, fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10, fimag1, fimag1, fimag1, fimag1, fimag1, 1, 1);

                        //}

                        //catch (Exception E)
                        //{
                        //    MessageBox.Show("Update Failed", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //    return;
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
            cmb_master.SelectedIndex = 0;
            cmb_master.Enabled = false;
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
            icomon.fileoption(cmb_fileoption, btn_cancelfile, pnl_select_file, btn_ok, "AccountMaster");
        }  
    }
}
