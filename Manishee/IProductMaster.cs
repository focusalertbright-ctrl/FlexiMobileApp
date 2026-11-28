using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Data.Linq;

namespace Manishee
{
    interface IProductMaster
    {
        int InsertProductMaster(int seqid, String name, String code, String grpid, String printdesc, String tamilname, String producttype, String gtype, int isgrp, String productcategory, String HSNCode, String tax, String brand, String counter, String productloc, String costcenter, int isalesitem, int allownegativestk, int isreturnallow, String valuationmethod, Double reorder, int ignoreexpiry, String barcode, String barcode1, String barcode2, String manufacturer, String pharmcology, String medicalcategory, String formulation, String schedule, String indication, int bom, int setid, int defacc, String fcust1, String fcust2, String fcust3, String fcust4, String fcust5, String fcust6, String fcust7, String fcust8, String fcust9, String fcust10, int user, int status, byte[] img1, byte[] img2, byte[] img3, byte[] img4, byte[] img5, String warehouse, int ratetype);

        bool UpdateProductMaster(int masid, int seqid, String name, String code, int grpid, String printdesc, String tamilname, int producttype, int grpacctype, int isgrp, int productcategory, String HSNCode, int tax, String brand, String counter, String productloc, String costcenter, int isalesitem, int allownegativestk, int isreturnallow, int valuationmethod, Double reorder, int ignoreexpiry, String barcode, String barcode1, String barcode2, String manufacturer, String pharmcology, String medicalcategory, String formulation, String schedule, String indication, int bom, int setid, int defacc, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, String fcustom10, byte[] imag1, byte[] imag2, byte[] imag3, byte[] imag4, byte[] imag5, int user, int status,String warehouse,int ratetype);

        bool GetProductFields(int fmid, TextBox masid, TextBox seqid, TextBox name, TextBox code, ComboBox grpid, TextBox printname, TextBox tamilname, ComboBox producttype, ComboBox productcategory, TextBox HSNCode, ComboBox tax, ComboBox brand, ComboBox counter, ComboBox productloc, ComboBox costcenter, ComboBox valuationmethod, TextBox reorder, TextBox barcode,TextBox barcode1, ComboBox manufacturer, ComboBox pharmcology, ComboBox medicalcategory, ComboBox formulation, ComboBox schedule, TextBox indication, TextBox defacc, CheckBox active, Label createdon, Label editedon, Label userinfo, ComboBox warehouse, RadioButton overall,RadioButton accountwise,RadioButton costcent);

        bool GetUnitConversionFields(int mid, ComboBox baseunit, ComboBox purchaseunit, ComboBox salesunit, ComboBox conunit1, TextBox conunitvalue1, ComboBox conunit2, TextBox conunitvalue2, ComboBox conunit3, TextBox conunitvalue3);
        String GetSettings();

        int GetProductChk(int productid);


        bool InsertUnitConversion(int productid, int baseunit, int purchaseunit, int salesunit, int conversionunit1, Double conversionunitvalue1, int conversionunit2, Double conversionunitvalue2, int conversionunit3, Double conversionunitvalue3);


        bool UpdateUnitConversion(int productid, int baseunit, int purchaseunit, int salesunit, int conversionunit1, Double conversionunitvalue1, int conversionunit2, Double conversionunitvalue2, int conversionunit3, Double conversionunitvalue3);
     

        

        bool Loadaccountgroup(ComboBox cmb, String view, String storeprocsearch);
        int AccountSearch(String StoreProc);

        bool LoadUnits(ComboBox cmb);
        
      
    }


    class ProductMasterClass : IProductMaster
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();



        public int InsertProductMaster(int seqid, String name, String code, String grpid, String printdesc, String tamilname, String producttype, String gtype, int isgrp, String productcategory, String HSNCode, String tax, String brand, String counter, String productloc, String costcenter, int isalesitem, int allownegativestk, int isreturnallow, String valuationmethod, Double reorder, int ignoreexpiry, String barcode, String barcode1, String barcode2, String manufacturer, String pharmcology, String medicalcategory, String formulation, String schedule, String indication, int bom, int setid, int defacc, String fcust1, String fcust2, String fcust3, String fcust4, String fcust5, String fcust6, String fcust7, String fcust8, String fcust9, String fcust10, int user, int status, byte[] img1, byte[] img2, byte[] img3, byte[] img4, byte[] img5,String warehouse,int ratetype)
        {
            int id = 0;

            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertProductmaster]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fprintname", printdesc);
                cmd.Parameters.AddWithValue("@ftamilname", tamilname);
                cmd.Parameters.AddWithValue("@fAccounType", producttype);
                cmd.Parameters.AddWithValue("@fGtype", gtype);
                cmd.Parameters.AddWithValue("@fIsGrp", isgrp);
                cmd.Parameters.AddWithValue("@fproductcategory", productcategory);
                cmd.Parameters.AddWithValue("@fHSNCode", HSNCode);
                cmd.Parameters.AddWithValue("@ftax", tax);
                cmd.Parameters.AddWithValue("@fbrand", brand);
                cmd.Parameters.AddWithValue("@fcounter", counter);
                cmd.Parameters.AddWithValue("@fproductloc", productloc);
                cmd.Parameters.AddWithValue("@fcostcenter", costcenter);
                cmd.Parameters.AddWithValue("@fwarehouse", warehouse);
                cmd.Parameters.AddWithValue("@fpricebookid", 0);
                cmd.Parameters.AddWithValue("@fratetype", ratetype);
                cmd.Parameters.AddWithValue("@ftaxpurchase", 0);
                cmd.Parameters.AddWithValue("@fsafe1", 0);
                cmd.Parameters.AddWithValue("@fsafe2", 0);
                cmd.Parameters.AddWithValue("@fsafe3", 0);

                cmd.Parameters.AddWithValue("@fIsalesitem", isalesitem);
                cmd.Parameters.AddWithValue("@fAllowNegativeStk", allownegativestk);
                cmd.Parameters.AddWithValue("@fIsReturnAllow", isreturnallow);
                cmd.Parameters.AddWithValue("@fValuationMethod", valuationmethod);
                cmd.Parameters.AddWithValue("@fRoorder", reorder);
                cmd.Parameters.AddWithValue("@fIgnoreExpiry", ignoreexpiry);
                cmd.Parameters.AddWithValue("@fbarcode", barcode);
                cmd.Parameters.AddWithValue("@fbarcode1", barcode1);
                cmd.Parameters.AddWithValue("@fbarcode2", barcode2);
                cmd.Parameters.AddWithValue("@fmanufacturer", manufacturer);
                cmd.Parameters.AddWithValue("@fpharmcology", pharmcology);
                cmd.Parameters.AddWithValue("@fmedicalorrestcategory", medicalcategory);
                cmd.Parameters.AddWithValue("@fformulation", formulation);
                cmd.Parameters.AddWithValue("@fSchedule", schedule);
                cmd.Parameters.AddWithValue("@fIndication", indication);
                cmd.Parameters.AddWithValue("@fbom", bom);
                cmd.Parameters.AddWithValue("@fsetid", setid);
                cmd.Parameters.AddWithValue("@fdefaultacc", defacc);

                cmd.Parameters.AddWithValue("@fcustom1", fcust1);
                cmd.Parameters.AddWithValue("@fcustom2", fcust2);
                cmd.Parameters.AddWithValue("@fcustom3", fcust3);
                cmd.Parameters.AddWithValue("@fcustom4", fcust4);
                cmd.Parameters.AddWithValue("@fcustom5", fcust5);
                cmd.Parameters.AddWithValue("@fcustom6", fcust6);
                cmd.Parameters.AddWithValue("@fcustom7", fcust7);
                cmd.Parameters.AddWithValue("@fcustom8", fcust8);
                cmd.Parameters.AddWithValue("@fcustom9", fcust9);
                cmd.Parameters.AddWithValue("@fcustom10", fcust10);

                cmd.Parameters.AddWithValue("@fuser", user);
                cmd.Parameters.AddWithValue("@fstatus", status);


                cmd.Parameters.AddWithValue("@fcreationdt", currdt);
                cmd.Parameters.AddWithValue("@fcreationtime", currdt);
                cmd.Parameters.AddWithValue("@flasteditdt", currdt);
                cmd.Parameters.AddWithValue("@flastedittime", currdt);
                cmd.Parameters.AddWithValue("@fuserc", user);
                cmd.Parameters.AddWithValue("@custflg", 0);
                cmd.Parameters.AddWithValue("@headflg", 0);
                cmd.Parameters.AddWithValue("@attflag", 0);

                cmd.Parameters.AddWithValue("@fimage1", img1);
                cmd.Parameters.AddWithValue("@fimage2", img2);
                cmd.Parameters.AddWithValue("@fimage3", img3);
                cmd.Parameters.AddWithValue("@fimage4", img4);
                cmd.Parameters.AddWithValue("@fimage5", img5);


                cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
                cmd.Parameters["@fmasterid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@fmasterid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                cmd.ExecuteNonQuery();

                id = (int)returnParameter.Value;



                con.Close();

                return id;
            }

            catch (SqlException E)
            {



                con.Close();

                if (E.Number == 2627)
                {
                    //Violation of primary key. Handle Exception

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
               
                return 0;

            }
        }




        public bool GetProductFields(int fmid, TextBox masid, TextBox seqid, TextBox name, TextBox code, ComboBox grpid, TextBox printname, TextBox tamilname, ComboBox producttype, ComboBox productcategory, TextBox HSNCode, ComboBox tax, ComboBox brand, ComboBox counter, ComboBox productloc, ComboBox costcenter, ComboBox valuationmethod, TextBox reorder, TextBox barcode,TextBox barcode1, ComboBox manufacturer, ComboBox pharmcology, ComboBox medicalcategory, ComboBox formulation, ComboBox schedule, TextBox indication, TextBox defacc, CheckBox active, Label createdon, Label editedon, Label userinfo, ComboBox warehouse, RadioButton overall, RadioButton accountwise, RadioButton costcent)
        {

            ICommonFunctions icomon = new CommonFunctionClass();

            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetProductMasterFields]";
                cmd.Parameters.AddWithValue("@fmasid", fmid);

                cmd.Parameters.Add("@fseqid", SqlDbType.Int);
                cmd.Parameters["@fseqid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fname"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fcode", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fgrpid", SqlDbType.Int);
                cmd.Parameters["@fgrpid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fprintname", SqlDbType.VarChar, 2000);
                cmd.Parameters["@fprintname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftamilname", SqlDbType.VarChar, 100);
                cmd.Parameters["@ftamilname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fAccounType", SqlDbType.Int);
                cmd.Parameters["@fAccounType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fGtype", SqlDbType.Int);
                cmd.Parameters["@fGtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fIsGrp", SqlDbType.Int);
                cmd.Parameters["@fIsGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fproductcategory", SqlDbType.Int);
                cmd.Parameters["@fproductcategory"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fHSNCode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fHSNCode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax", SqlDbType.Int);
                cmd.Parameters["@ftax"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbrand", SqlDbType.Int);
                cmd.Parameters["@fbrand"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcounter", SqlDbType.Int);
                cmd.Parameters["@fcounter"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fproductloc", SqlDbType.Int);
                cmd.Parameters["@fproductloc"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenter", SqlDbType.Int);
                cmd.Parameters["@fcostcenter"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehouse", SqlDbType.Int);
                cmd.Parameters["@fwarehouse"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fratetype", SqlDbType.Int);
                cmd.Parameters["@fratetype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fIsalesitem", SqlDbType.Int);
                cmd.Parameters["@fIsalesitem"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fAllowNegativeStk", SqlDbType.Int);
                cmd.Parameters["@fAllowNegativeStk"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fIsReturnAllow", SqlDbType.Int);
                cmd.Parameters["@fIsReturnAllow"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fValuationMethod", SqlDbType.Int);
                cmd.Parameters["@fValuationMethod"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fRoorder", SqlDbType.Float);
                cmd.Parameters["@fRoorder"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fIgnoreExpiry", SqlDbType.Int);
                cmd.Parameters["@fIgnoreExpiry"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbarcode", SqlDbType.VarChar, 70);
                cmd.Parameters["@fbarcode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbarcode1", SqlDbType.VarChar, 70);
                cmd.Parameters["@fbarcode1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbarcode2", SqlDbType.VarChar, 70);
                cmd.Parameters["@fbarcode2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmanufacturer", SqlDbType.Int);
                cmd.Parameters["@fmanufacturer"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpharmcology", SqlDbType.Int);
                cmd.Parameters["@fpharmcology"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmedicalorrestcategory", SqlDbType.Int);
                cmd.Parameters["@fmedicalorrestcategory"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fformulation", SqlDbType.Int);
                cmd.Parameters["@fformulation"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fSchedule", SqlDbType.Int);
                cmd.Parameters["@fSchedule"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fIndication", SqlDbType.VarChar, 2000);
                cmd.Parameters["@fIndication"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbom", SqlDbType.Int);
                cmd.Parameters["@fbom"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsetid", SqlDbType.Int);
                cmd.Parameters["@fsetid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fdefaultacc", SqlDbType.Int);
                cmd.Parameters["@fdefaultacc"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fuser", SqlDbType.Int);
                cmd.Parameters["@fuser"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstatus", SqlDbType.Int);
                cmd.Parameters["@fstatus"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreationdt", SqlDbType.VarChar, 50);
                cmd.Parameters["@fcreationdt"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreationtime", SqlDbType.VarChar, 50);
                cmd.Parameters["@fcreationtime"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flasteditdt", SqlDbType.VarChar, 50);
                cmd.Parameters["@flasteditdt"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flastedittime", SqlDbType.VarChar, 50);
                cmd.Parameters["@flastedittime"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fuserc", SqlDbType.Int);
                cmd.Parameters["@fuserc"].Direction = ParameterDirection.Output;


                cmd.ExecuteNonQuery();


                int fseqid = (int)cmd.Parameters["@fseqid"].Value;
                String fname = (string)cmd.Parameters["@fname"].Value;
                name.Text = fname;
                String fcode = (string)cmd.Parameters["@fcode"].Value;
                code.Text = fcode;
                int fgrpid = (int)cmd.Parameters["@fgrpid"].Value;
                grpid.SelectedValue = fgrpid.ToString();
                grpid.Enabled = false;
                String fprintname = (string)cmd.Parameters["@fprintname"].Value;
                printname.Text = fprintname;
                String ftamilname = (string)cmd.Parameters["@ftamilname"].Value;
                tamilname.Text = ftamilname;
                int fAccounType = (int)cmd.Parameters["@fAccounType"].Value;
                producttype.SelectedValue = fAccounType.ToString();
                int fGtype = (int)cmd.Parameters["@fGtype"].Value;
                int fIsGrp = (int)cmd.Parameters["@fIsGrp"].Value;
                int fproductcategory = (int)cmd.Parameters["@fproductcategory"].Value;
                productcategory.SelectedValue = fproductcategory.ToString();
                String fHSNCode = (string)cmd.Parameters["@fHSNCode"].Value;
                HSNCode.Text = fHSNCode;
             //   int ftax = (int)cmd.Parameters["@ftax"].Value;
              //  tax.SelectedValue = ftax.ToString();
                int fbrand = (int)cmd.Parameters["@fbrand"].Value;
                brand.SelectedValue = fbrand.ToString();
                int fcounter = (int)cmd.Parameters["@fcounter"].Value;
                counter.SelectedValue = fcounter.ToString();
                int fproductloc = (int)cmd.Parameters["@fproductloc"].Value;
                productloc.SelectedValue = fproductloc.ToString();
                int fcostcenter = (int)cmd.Parameters["@fcostcenter"].Value;
                costcenter.SelectedValue = fcostcenter.ToString();
                int fwarehouse = (int)cmd.Parameters["@fwarehouse"].Value;
                warehouse.SelectedValue = fwarehouse.ToString();

                int fratetype = (int)cmd.Parameters["@fratetype"].Value;

              





                int fIsalesitem = (int)cmd.Parameters["@fIsalesitem"].Value;
                int fAllowNegativeStk = (int)cmd.Parameters["@fAllowNegativeStk"].Value;
                int fIsReturnallow = (int)cmd.Parameters["@fIsReturnAllow"].Value;
                int fValuationMethod = (int)cmd.Parameters["@fValuationMethod"].Value;
                valuationmethod.SelectedValue = fValuationMethod.ToString();

                Double fRoorder = (Double)cmd.Parameters["@fRoorder"].Value;
                reorder.Text = fRoorder.ToString();
                icommon.GetDecimal(reorder.Text, reorder, 1);

                int fIgnoreExpiry = (int)cmd.Parameters["@fIgnoreExpiry"].Value;
                String fbarcode = (string)cmd.Parameters["@fbarcode"].Value;
                barcode.Text = fbarcode;
                String fbarcode1 = (string)cmd.Parameters["@fbarcode1"].Value;
                String fbarcode2 = (string)cmd.Parameters["@fbarcode2"].Value;

                barcode1.Text = fbarcode2;

                int fmanufacturer = (int)cmd.Parameters["@fmanufacturer"].Value;
                manufacturer.SelectedValue = fmanufacturer.ToString();
                int fpharmcology = (int)cmd.Parameters["@fpharmcology"].Value;
                pharmcology.SelectedValue = fpharmcology.ToString();
                int fmedicalcategory = (int)cmd.Parameters["@fmedicalorrestcategory"].Value;
                medicalcategory.SelectedValue = fmedicalcategory.ToString();
                int fformulation = (int)cmd.Parameters["@fformulation"].Value;
                formulation.SelectedValue = fformulation.ToString();
                int fschedule = (int)cmd.Parameters["@fSchedule"].Value;
                schedule.SelectedValue = fschedule.ToString();
                String fIndication = (string)cmd.Parameters["@fIndication"].Value;
                indication.Text = fIndication;
                int fbom = (int)cmd.Parameters["@fbom"].Value;
                int fsetid = (int)cmd.Parameters["@fsetid"].Value;
                int fdefaultacc = (int)cmd.Parameters["@fdefaultacc"].Value;
                int fuser = (int)cmd.Parameters["@fuser"].Value;
                userinfo.Text = "Last Edited By : Admin";

                //Getusername 

                int fstatus = (int)cmd.Parameters["@fstatus"].Value;

                if (fstatus == 0)
                {
                    active.Checked = false;

                }
                else
                {
                    active.Checked = true;
                }


                String fcreationdt = (String)cmd.Parameters["@fcreationdt"].Value;
                String fcreationtime = (String)cmd.Parameters["@fcreationtime"].Value;

                createdon.Text = "Created On : " + fcreationtime + "";
                String flasteditdt = (String)cmd.Parameters["@flasteditdt"].Value;
                String flastedittime = (String)cmd.Parameters["@flastedittime"].Value;
                editedon.Text = "Modified On : " + flastedittime.ToString() + "";



                con.Close();

                return true;
            }

            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return false;

            }

        }











        public bool UpdateProductMaster(int masid, int seqid, String name, String code, int grpid, String printdesc, String tamilname, int producttype, int grpacctype, int isgrp, int productcategory, String HSNCode, int tax, String brand, String counter, String productloc, String costcenter, int isalesitem, int allownegativestk, int isreturnallow, int valuationmethod, Double reorder, int ignoreexpiry, String barcode, String barcode1, String barcode2, String manufacturer, String pharmcology, String medicalcategory, String formulation, String schedule, String indication, int bom, int setid, int defacc, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, String fcustom10, byte[] imag1, byte[] imag2, byte[] imag3, byte[] imag4, byte[] imag5, int user, int status, String warehouse, int ratetype)
        {



            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateProductMasterdetails]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fprintname", printdesc);
                cmd.Parameters.AddWithValue("@ftamilname", tamilname);
                cmd.Parameters.AddWithValue("@fAccounType", producttype);
                cmd.Parameters.AddWithValue("@fGtype", grpacctype);
                cmd.Parameters.AddWithValue("@fIsGrp", isgrp);
                cmd.Parameters.AddWithValue("@fproductcategory", productcategory);
                cmd.Parameters.AddWithValue("@fHSNCode", HSNCode);
                cmd.Parameters.AddWithValue("@ftax", tax);
                cmd.Parameters.AddWithValue("@fbrand", brand);
                cmd.Parameters.AddWithValue("@fcounter", counter);
                cmd.Parameters.AddWithValue("@fproductloc", productloc);
                cmd.Parameters.AddWithValue("@fcostcenter", costcenter);
                cmd.Parameters.AddWithValue("@fwarehouse", warehouse);
                cmd.Parameters.AddWithValue("@fpricebookid", 0);
                cmd.Parameters.AddWithValue("@fratetype", ratetype);
                cmd.Parameters.AddWithValue("@ftaxpurchase", 0);
                cmd.Parameters.AddWithValue("@fsafe1", 0);
                cmd.Parameters.AddWithValue("@fsafe2", 0);
                cmd.Parameters.AddWithValue("@fsafe3", 0);

                cmd.Parameters.AddWithValue("@fIsalesitem", isalesitem);
                cmd.Parameters.AddWithValue("@fAllowNegativeStk", allownegativestk);
                cmd.Parameters.AddWithValue("@fIsReturnAllow", isreturnallow);
                cmd.Parameters.AddWithValue("@fValuationMethod", valuationmethod);
                cmd.Parameters.AddWithValue("@fRoorder", reorder);
                cmd.Parameters.AddWithValue("@fIgnoreExpiry", ignoreexpiry);
                cmd.Parameters.AddWithValue("@fbarcode", barcode);
                cmd.Parameters.AddWithValue("@fbarcode1", barcode1);
                cmd.Parameters.AddWithValue("@fbarcode2", barcode2);
                cmd.Parameters.AddWithValue("@fmanufacturer", manufacturer);
                cmd.Parameters.AddWithValue("@fpharmcology", pharmcology);
                cmd.Parameters.AddWithValue("@fmedicalorrestcategory", medicalcategory);
                cmd.Parameters.AddWithValue("@fformulation", formulation);
                cmd.Parameters.AddWithValue("@fSchedule", schedule);
                cmd.Parameters.AddWithValue("@fIndication", indication);
                cmd.Parameters.AddWithValue("@fbom", bom);
                cmd.Parameters.AddWithValue("@fsetid", setid);
                cmd.Parameters.AddWithValue("@fdefaultacc", defacc);

                cmd.Parameters.AddWithValue("@fcustom1", fcustom1);
                cmd.Parameters.AddWithValue("@fcustom2", fcustom2);
                cmd.Parameters.AddWithValue("@fcustom3", fcustom3);
                cmd.Parameters.AddWithValue("@fcustom4", fcustom4);
                cmd.Parameters.AddWithValue("@fcustom5", fcustom5);
                cmd.Parameters.AddWithValue("@fcustom6", fcustom6);
                cmd.Parameters.AddWithValue("@fcustom7", fcustom7);
                cmd.Parameters.AddWithValue("@fcustom8", fcustom8);
                cmd.Parameters.AddWithValue("@fcustom9", fcustom9);
                cmd.Parameters.AddWithValue("@fcustom10", fcustom10);

                cmd.Parameters.AddWithValue("@fimage1", imag1);
                cmd.Parameters.AddWithValue("@fimage2", imag2);
                cmd.Parameters.AddWithValue("@fimage3", imag3);
                cmd.Parameters.AddWithValue("@fimage4", imag4);
                cmd.Parameters.AddWithValue("@fimage5", imag5);


                cmd.Parameters.AddWithValue("@fuser", user);

                cmd.Parameters.AddWithValue("@fstatus", status);

                cmd.Parameters.AddWithValue("@flasteditdt", currdt);

                cmd.Parameters.AddWithValue("@flastedittime", currdt);



                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;



                cmd.ExecuteNonQuery();




                int stat = (int)cmd.Parameters["@status"].Value;

                con.Close();

                return true;
            }

            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return false;

            }

        }



        public String GetSettings()
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetProductSettings]";
                cmd.Parameters.Add("@fTitle", SqlDbType.VarChar, 100);
                cmd.Parameters["@fTitle"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fCodeView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fCodeView"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fgrpidView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fgrpidView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fprintnameView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fprintnameView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fmobileView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fmobileView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@falterphoneView", SqlDbType.VarChar, 100);
                cmd.Parameters["@falterphoneView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@femailView", SqlDbType.VarChar, 100);
                cmd.Parameters["@femailView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddressView", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddressView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fareaView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fareaView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpincodeView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpincodeView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcityView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcityView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fstateView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fstateView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcountryView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcountryView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fGSTINView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fGSTINView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpanView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpanView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@ftypeoftexpayerView", SqlDbType.VarChar, 100);
                cmd.Parameters["@ftypeoftexpayerView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fbusinesstypeView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fbusinesstypeView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcreditdaysView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcreditdaysView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcreditlimitView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcreditlimitView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fAccounTypeView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fAccounTypeView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fPaymentTermsView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fPaymentTermsView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fCostcenterView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fCostcenterView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@ftamilnameView", SqlDbType.VarChar, 100);
                cmd.Parameters["@ftamilnameView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fstatusView", SqlDbType.VarChar, 100);
                cmd.Parameters["@fstatusView"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustomer", SqlDbType.Int);
                cmd.Parameters["@fcustomer"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustomerCodeAuto", SqlDbType.Int);
                cmd.Parameters["@fcustomerCodeAuto"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustomerCodePrefix", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustomerCodePrefix"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustomerCodeAutoNo", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustomerCodeAutoNo"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@listviewhght", SqlDbType.Int);
                cmd.Parameters["@listviewhght"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom1dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom2dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom3dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom4dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom5dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom6dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom7dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom8dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom9dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom10dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10dtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom2View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom3View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom4View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom5View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom6View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom7View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom8View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom9View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom10View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom2Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom3Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom4Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom5Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom6Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom7Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom8Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom9Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom10Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1Selection", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1Selection"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom2Selection", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2Selection"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom3Selection", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3Selection"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom4Selection", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4Selection"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom5Selection", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5Selection"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom6Selection", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6Selection"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom7Selection", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7Selection"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom8Selection", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8Selection"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom9Selection", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9Selection"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom10Selection", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10Selection"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@DontrefreshDescAccMaster", SqlDbType.Int);
                cmd.Parameters["@DontrefreshDescAccMaster"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset1", SqlDbType.Int);
                cmd.Parameters["@fset1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset2", SqlDbType.Int);
                cmd.Parameters["@fset2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset3", SqlDbType.Int);
                cmd.Parameters["@fset3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset4", SqlDbType.Int);
                cmd.Parameters["@fset4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset5", SqlDbType.Int);
                cmd.Parameters["@fset5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset6", SqlDbType.Int);
                cmd.Parameters["@fset6"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset7", SqlDbType.Int);
                cmd.Parameters["@fset7"].Direction = ParameterDirection.Output;



                cmd.Parameters.Add("@fset8", SqlDbType.Int);
                cmd.Parameters["@fset8"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset9", SqlDbType.Int);
                cmd.Parameters["@fset9"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset10", SqlDbType.Int);
                cmd.Parameters["@fset10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset11", SqlDbType.Int);
                cmd.Parameters["@fset11"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset12", SqlDbType.Int);
                cmd.Parameters["@fset12"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset13", SqlDbType.Int);
                cmd.Parameters["@fset13"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset14", SqlDbType.Int);
                cmd.Parameters["@fset14"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fset15", SqlDbType.Int);
                cmd.Parameters["@fset15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1AccType", SqlDbType.Int);
                cmd.Parameters["@fcustom1AccType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom2AccType", SqlDbType.Int);
                cmd.Parameters["@fcustom2AccType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom3AccType", SqlDbType.Int);
                cmd.Parameters["@fcustom3AccType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom4AccType", SqlDbType.Int);
                cmd.Parameters["@fcustom4AccType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom5AccType", SqlDbType.Int);
                cmd.Parameters["@fcustom5AccType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom6AccType", SqlDbType.Int);
                cmd.Parameters["@fcustom6AccType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom7AccType", SqlDbType.Int);
                cmd.Parameters["@fcustom7AccType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom8AccType", SqlDbType.Int);
                cmd.Parameters["@fcustom8AccType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom9AccType", SqlDbType.Int);
                cmd.Parameters["@fcustom9AccType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom10AccType", SqlDbType.Int);
                cmd.Parameters["@fcustom10AccType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1AccGrp", SqlDbType.Int);
                cmd.Parameters["@fcustom1AccGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom2AccGrp", SqlDbType.Int);
                cmd.Parameters["@fcustom2AccGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom3AccGrp", SqlDbType.Int);
                cmd.Parameters["@fcustom3AccGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom4AccGrp", SqlDbType.Int);
                cmd.Parameters["@fcustom4AccGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom5AccGrp", SqlDbType.Int);
                cmd.Parameters["@fcustom5AccGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom6AccGrp", SqlDbType.Int);
                cmd.Parameters["@fcustom6AccGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom7AccGrp", SqlDbType.Int);
                cmd.Parameters["@fcustom7AccGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom8AccGrp", SqlDbType.Int);
                cmd.Parameters["@fcustom8AccGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom9AccGrp", SqlDbType.Int);
                cmd.Parameters["@fcustom9AccGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom10AccGrp", SqlDbType.Int);
                cmd.Parameters["@fcustom10AccGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage1View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage1View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage2View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage2View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage3View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage3View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage4View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage4View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage5View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage5View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage1Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage1Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage2Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage2Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage3Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage3Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage4Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage4Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fimage5Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fimage5Text"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();




                String fTitle = (string)cmd.Parameters["@fTitle"].Value;
                String fCodeView = (string)cmd.Parameters["@fCodeView"].Value;

                String fgrpidView = (string)cmd.Parameters["@fgrpidView"].Value;
                String fprintnameView = (string)cmd.Parameters["@fprintnameView"].Value;
                String fmobileView = (string)cmd.Parameters["@fmobileView"].Value;
                String falterphoneView = (string)cmd.Parameters["@falterphoneView"].Value;
                String femailView = (string)cmd.Parameters["@femailView"].Value;
                String faddressView = (string)cmd.Parameters["@faddressView"].Value;
                String fareaView = (string)cmd.Parameters["@fareaView"].Value;
                String fpincodeView = (string)cmd.Parameters["@fpincodeView"].Value;
                String fcityView = (string)cmd.Parameters["@fcityView"].Value;
                String fstateView = (string)cmd.Parameters["@fstateView"].Value;
                String fcountryView = (string)cmd.Parameters["@fcountryView"].Value;
                String fGSTINView = (string)cmd.Parameters["@fGSTINView"].Value;
                String fpanView = (string)cmd.Parameters["@fpanView"].Value;
                String ftypeoftexpayerView = (string)cmd.Parameters["@ftypeoftexpayerView"].Value;
                String fbusinesstypeView = (string)cmd.Parameters["@fbusinesstypeView"].Value;
                String fcreditdaysView = (string)cmd.Parameters["@fcreditdaysView"].Value;
                String fcreditlimitView = (string)cmd.Parameters["@fcreditlimitView"].Value;
                String fAccounTypeView = (string)cmd.Parameters["@fAccounTypeView"].Value;
                String fPaymentTermsView = (string)cmd.Parameters["@fPaymentTermsView"].Value;
                String fCostcenterView = (string)cmd.Parameters["@fCostcenterView"].Value;
                String ftamilnameView = (string)cmd.Parameters["@ftamilnameView"].Value;
                String fstatusView = (string)cmd.Parameters["@fstatusView"].Value;
                int fcustomer = (int)cmd.Parameters["@fcustomer"].Value;
                int fcustomerCodeAuto = (int)cmd.Parameters["@fcustomerCodeAuto"].Value;
                String fcustomerCodePrefix = (string)cmd.Parameters["@fcustomerCodePrefix"].Value;
                String fcustomerCodeAutoNo = (string)cmd.Parameters["@fcustomerCodeAutoNo"].Value;
                int listviewhght = (int)cmd.Parameters["@listviewhght"].Value;
                String fcustom1dtype = (string)cmd.Parameters["@fcustom1dtype"].Value;
                String fcustom2dtype = (string)cmd.Parameters["@fcustom2dtype"].Value;
                String fcustom3dtype = (string)cmd.Parameters["@fcustom3dtype"].Value;
                String fcustom4dtype = (string)cmd.Parameters["@fcustom4dtype"].Value;
                String fcustom5dtype = (string)cmd.Parameters["@fcustom5dtype"].Value;
                String fcustom6dtype = (string)cmd.Parameters["@fcustom6dtype"].Value;
                String fcustom7dtype = (string)cmd.Parameters["@fcustom7dtype"].Value;
                String fcustom8dtype = (string)cmd.Parameters["@fcustom8dtype"].Value;
                String fcustom9dtype = (string)cmd.Parameters["@fcustom9dtype"].Value;
                String fcustom10dtype = (string)cmd.Parameters["@fcustom10dtype"].Value;

                String fcustom1View = (string)cmd.Parameters["@fcustom1View"].Value;
                String fcustom2View = (string)cmd.Parameters["@fcustom2View"].Value;
                String fcustom3View = (string)cmd.Parameters["@fcustom3View"].Value;
                String fcustom4View = (string)cmd.Parameters["@fcustom4View"].Value;
                String fcustom5View = (string)cmd.Parameters["@fcustom5View"].Value;
                String fcustom6View = (string)cmd.Parameters["@fcustom6View"].Value;
                String fcustom7View = (string)cmd.Parameters["@fcustom7View"].Value;
                String fcustom8View = (string)cmd.Parameters["@fcustom8View"].Value;
                String fcustom9View = (string)cmd.Parameters["@fcustom9View"].Value;
                String fcustom10View = (string)cmd.Parameters["@fcustom10View"].Value;

                String fcustom1Text = (string)cmd.Parameters["@fcustom1Text"].Value;
                String fcustom2Text = (string)cmd.Parameters["@fcustom2Text"].Value;
                String fcustom3Text = (string)cmd.Parameters["@fcustom3Text"].Value;
                String fcustom4Text = (string)cmd.Parameters["@fcustom4Text"].Value;
                String fcustom5Text = (string)cmd.Parameters["@fcustom5Text"].Value;
                String fcustom6Text = (string)cmd.Parameters["@fcustom6Text"].Value;
                String fcustom7Text = (string)cmd.Parameters["@fcustom7Text"].Value;
                String fcustom8Text = (string)cmd.Parameters["@fcustom8Text"].Value;
                String fcustom9Text = (string)cmd.Parameters["@fcustom9Text"].Value;
                String fcustom10Text = (string)cmd.Parameters["@fcustom10Text"].Value;

                String fcustom1Selection = (string)cmd.Parameters["@fcustom1Selection"].Value;
                String fcustom2Selection = (string)cmd.Parameters["@fcustom2Selection"].Value;
                String fcustom3Selection = (string)cmd.Parameters["@fcustom3Selection"].Value;
                String fcustom4Selection = (string)cmd.Parameters["@fcustom4Selection"].Value;
                String fcustom5Selection = (string)cmd.Parameters["@fcustom5Selection"].Value;
                String fcustom6Selection = (string)cmd.Parameters["@fcustom6Selection"].Value;
                String fcustom7Selection = (string)cmd.Parameters["@fcustom7Selection"].Value;
                String fcustom8Selection = (string)cmd.Parameters["@fcustom8Selection"].Value;
                String fcustom9Selection = (string)cmd.Parameters["@fcustom9Selection"].Value;
                String fcustom10Selection = (string)cmd.Parameters["@fcustom10Selection"].Value;

                int DontrefreshDescAccMaster = (int)cmd.Parameters["@DontrefreshDescAccMaster"].Value;

                int fset1 = (int)cmd.Parameters["@fset1"].Value;
                int fset2 = (int)cmd.Parameters["@fset2"].Value;
                int fset3 = (int)cmd.Parameters["@fset3"].Value;
                int fset4 = (int)cmd.Parameters["@fset4"].Value;
                int fset5 = (int)cmd.Parameters["@fset5"].Value;
                int fset6 = (int)cmd.Parameters["@fset6"].Value;
                int fset7 = (int)cmd.Parameters["@fset7"].Value;
                int fset8 = (int)cmd.Parameters["@fset8"].Value;
                int fset9 = (int)cmd.Parameters["@fset9"].Value;
                int fset10 = (int)cmd.Parameters["@fset10"].Value;
                int fset11 = (int)cmd.Parameters["@fset11"].Value;
                int fset12 = (int)cmd.Parameters["@fset12"].Value;
                int fset13 = (int)cmd.Parameters["@fset13"].Value;
                int fset14 = (int)cmd.Parameters["@fset14"].Value;
                int fset15 = (int)cmd.Parameters["@fset15"].Value;

                int fcustom1AccType = (int)cmd.Parameters["@fcustom1AccType"].Value;
                int fcustom2AccType = (int)cmd.Parameters["@fcustom2AccType"].Value;
                int fcustom3AccType = (int)cmd.Parameters["@fcustom3AccType"].Value;
                int fcustom4AccType = (int)cmd.Parameters["@fcustom4AccType"].Value;
                int fcustom5AccType = (int)cmd.Parameters["@fcustom5AccType"].Value;
                int fcustom6AccType = (int)cmd.Parameters["@fcustom6AccType"].Value;
                int fcustom7AccType = (int)cmd.Parameters["@fcustom7AccType"].Value;
                int fcustom8AccType = (int)cmd.Parameters["@fcustom8AccType"].Value;
                int fcustom9AccType = (int)cmd.Parameters["@fcustom9AccType"].Value;
                int fcustom10AccType = (int)cmd.Parameters["@fcustom10AccType"].Value;

                int fcustom1AccGrp = (int)cmd.Parameters["@fcustom1AccGrp"].Value;
                int fcustom2AccGrp = (int)cmd.Parameters["@fcustom2AccGrp"].Value;
                int fcustom3AccGrp = (int)cmd.Parameters["@fcustom3AccGrp"].Value;
                int fcustom4AccGrp = (int)cmd.Parameters["@fcustom4AccGrp"].Value;
                int fcustom5AccGrp = (int)cmd.Parameters["@fcustom5AccGrp"].Value;
                int fcustom6AccGrp = (int)cmd.Parameters["@fcustom6AccGrp"].Value;
                int fcustom7AccGrp = (int)cmd.Parameters["@fcustom7AccGrp"].Value;
                int fcustom8AccGrp = (int)cmd.Parameters["@fcustom8AccGrp"].Value;
                int fcustom9AccGrp = (int)cmd.Parameters["@fcustom9AccGrp"].Value;
                int fcustom10AccGrp = (int)cmd.Parameters["@fcustom10AccGrp"].Value;

                String fimage1View = (string)cmd.Parameters["@fimage1View"].Value;
                String fimage2View = (string)cmd.Parameters["@fimage2View"].Value;
                String fimage3View = (string)cmd.Parameters["@fimage3View"].Value;
                String fimage4View = (string)cmd.Parameters["@fimage4View"].Value;
                String fimage5View = (string)cmd.Parameters["@fimage5View"].Value;
                String fimage1Text = (string)cmd.Parameters["@fimage1Text"].Value;
                String fimage2Text = (string)cmd.Parameters["@fimage2Text"].Value;
                String fimage3Text = (string)cmd.Parameters["@fimage3Text"].Value;
                String fimage4Text = (string)cmd.Parameters["@fimage4Text"].Value;
                String fimage5Text = (string)cmd.Parameters["@fimage5Text"].Value;

                String accstring = "";

                accstring = "fTitle=" + fTitle + ",";
                accstring = accstring + "fCodeView=" + fCodeView + ",";
                accstring = accstring + "fgrpidView=" + fgrpidView + ",";
                accstring = accstring + "fprintnameView=" + fprintnameView + ",";
                accstring = accstring + "fmobileView=" + fmobileView + ",";
                accstring = accstring + "falterphoneView=" + falterphoneView + ",";
                accstring = accstring + "femailView=" + femailView + ",";
                accstring = accstring + "faddressView=" + faddressView + ",";
                accstring = accstring + "fareaView=" + fareaView + ",";
                accstring = accstring + "fpincodeView=" + fpincodeView + ",";
                accstring = accstring + "fcityView=" + fcityView + ",";
                accstring = accstring + "fstateView=" + fstateView + ",";
                accstring = accstring + "fcountryView=" + fcountryView + ",";
                accstring = accstring + "fGSTINView=" + fGSTINView + ",";
                accstring = accstring + "fpanView=" + fpanView + ",";
                accstring = accstring + "ftypeoftexpayerView=" + ftypeoftexpayerView + ",";
                accstring = accstring + "fbusinesstypeView=" + fbusinesstypeView + ",";
                accstring = accstring + "fcreditdaysView=" + fcreditdaysView + ",";
                accstring = accstring + "fcreditlimitView=" + fcreditlimitView + ",";
                accstring = accstring + "fAccounTypeView=" + fAccounTypeView + ",";
                accstring = accstring + "fPaymentTermsView=" + fPaymentTermsView + ",";
                accstring = accstring + "fCostcenterView=" + fCostcenterView + ",";
                accstring = accstring + "ftamilnameView=" + ftamilnameView + ",";
                accstring = accstring + "fstatusView=" + fstatusView + ",";
                accstring = accstring + "fcustomer=" + fcustomer + ",";
                accstring = accstring + "fcustomerCodeAuto=" + fcustomerCodeAuto + ",";
                accstring = accstring + "fcustomerCodePrefix=" + fcustomerCodePrefix + ",";
                accstring = accstring + "fcustomerCodeAutoNo=" + fcustomerCodeAutoNo + ",";
                accstring = accstring + "listviewhght=" + listviewhght + ",";
                accstring = accstring + "fcustom1dtype=" + fcustom1dtype + ",";
                accstring = accstring + "fcustom2dtype=" + fcustom2dtype + ",";
                accstring = accstring + "fcustom3dtype=" + fcustom3dtype + ",";
                accstring = accstring + "fcustom4dtype=" + fcustom4dtype + ",";
                accstring = accstring + "fcustom5dtype=" + fcustom5dtype + ",";
                accstring = accstring + "fcustom6dtype=" + fcustom6dtype + ",";
                accstring = accstring + "fcustom7dtype=" + fcustom7dtype + ",";
                accstring = accstring + "fcustom8dtype=" + fcustom8dtype + ",";
                accstring = accstring + "fcustom9dtype=" + fcustom9dtype + ",";
                accstring = accstring + "fcustom10dtype=" + fcustom10dtype + ",";

                accstring = accstring + "fcustom1View=" + fcustom1View + ",";
                accstring = accstring + "fcustom2View=" + fcustom2View + ",";
                accstring = accstring + "fcustom3View=" + fcustom3View + ",";
                accstring = accstring + "fcustom4View=" + fcustom4View + ",";
                accstring = accstring + "fcustom5View=" + fcustom5View + ",";
                accstring = accstring + "fcustom6View=" + fcustom6View + ",";
                accstring = accstring + "fcustom7View=" + fcustom7View + ",";
                accstring = accstring + "fcustom8View=" + fcustom8View + ",";
                accstring = accstring + "fcustom9View=" + fcustom9View + ",";
                accstring = accstring + "fcustom10View=" + fcustom10View + ",";

                accstring = accstring + "fcustom1Text=" + fcustom1Text + ",";
                accstring = accstring + "fcustom2Text=" + fcustom2Text + ",";
                accstring = accstring + "fcustom3Text=" + fcustom3Text + ",";
                accstring = accstring + "fcustom4Text=" + fcustom4Text + ",";
                accstring = accstring + "fcustom5Text=" + fcustom5Text + ",";
                accstring = accstring + "fcustom6Text=" + fcustom6Text + ",";
                accstring = accstring + "fcustom7Text=" + fcustom7Text + ",";
                accstring = accstring + "fcustom8Text=" + fcustom8Text + ",";
                accstring = accstring + "fcustom9Text=" + fcustom9Text + ",";
                accstring = accstring + "fcustom10Text=" + fcustom10Text + ",";

                accstring = accstring + "fcustom1Selection=" + fcustom1Selection + ",";
                accstring = accstring + "fcustom2Selection=" + fcustom2Selection + ",";
                accstring = accstring + "fcustom3Selection=" + fcustom3Selection + ",";
                accstring = accstring + "fcustom4Selection=" + fcustom4Selection + ",";
                accstring = accstring + "fcustom5Selection=" + fcustom5Selection + ",";
                accstring = accstring + "fcustom6Selection=" + fcustom6Selection + ",";
                accstring = accstring + "fcustom7Selection=" + fcustom7Selection + ",";
                accstring = accstring + "fcustom8Selection=" + fcustom8Selection + ",";
                accstring = accstring + "fcustom9Selection=" + fcustom9Selection + ",";
                accstring = accstring + "fcustom10Selection=" + fcustom10Selection + ",";

                accstring = accstring + "DontrefreshDescAccMaster=" + DontrefreshDescAccMaster + ",";

                accstring = accstring + "fset1=" + fset1 + ",";
                accstring = accstring + "fset2=" + fset2 + ",";
                accstring = accstring + "fset3=" + fset3 + ",";
                accstring = accstring + "fset4=" + fset4 + ",";
                accstring = accstring + "fset5=" + fset5 + ",";
                accstring = accstring + "fset6=" + fset6 + ",";
                accstring = accstring + "fset7=" + fset7 + ",";
                accstring = accstring + "fset8=" + fset8 + ",";
                accstring = accstring + "fset9=" + fset9 + ",";
                accstring = accstring + "fset10=" + fset10 + ",";
                accstring = accstring + "fset11=" + fset11 + ",";
                accstring = accstring + "fset12=" + fset12 + ",";
                accstring = accstring + "fset13=" + fset13 + ",";
                accstring = accstring + "fset14=" + fset14 + ",";
                accstring = accstring + "fset15=" + fset15 + ",";

                accstring = accstring + "fcustom1AccType=" + fcustom1AccType + ",";
                accstring = accstring + "fcustom2AccType=" + fcustom2AccType + ",";
                accstring = accstring + "fcustom3AccType=" + fcustom3AccType + ",";
                accstring = accstring + "fcustom4AccType=" + fcustom4AccType + ",";
                accstring = accstring + "fcustom5AccType=" + fcustom5AccType + ",";
                accstring = accstring + "fcustom6AccType=" + fcustom6AccType + ",";
                accstring = accstring + "fcustom7AccType=" + fcustom7AccType + ",";
                accstring = accstring + "fcustom8AccType=" + fcustom8AccType + ",";
                accstring = accstring + "fcustom9AccType=" + fcustom9AccType + ",";
                accstring = accstring + "fcustom10AccType=" + fcustom10AccType + ",";

                accstring = accstring + "fcustom1AccGrp=" + fcustom1AccGrp + ",";
                accstring = accstring + "fcustom2AccGrp=" + fcustom2AccGrp + ",";
                accstring = accstring + "fcustom3AccGrp=" + fcustom3AccGrp + ",";
                accstring = accstring + "fcustom4AccGrp=" + fcustom4AccGrp + ",";
                accstring = accstring + "fcustom5AccGrp=" + fcustom5AccGrp + ",";
                accstring = accstring + "fcustom6AccGrp=" + fcustom6AccGrp + ",";
                accstring = accstring + "fcustom7AccGrp=" + fcustom7AccGrp + ",";
                accstring = accstring + "fcustom8AccGrp=" + fcustom8AccGrp + ",";
                accstring = accstring + "fcustom9AccGrp=" + fcustom9AccGrp + ",";
                accstring = accstring + "fcustom10AccGrp=" + fcustom10AccGrp + ",";

                accstring = accstring + "fimage1View=" + fimage1View + ",";
                accstring = accstring + "fimage2View=" + fimage2View + ",";
                accstring = accstring + "fimage3View=" + fimage3View + ",";
                accstring = accstring + "fimage4View=" + fimage4View + ",";
                accstring = accstring + "fimage5View=" + fimage5View + ",";

                accstring = accstring + "fimage1Text=" + fimage1Text + ",";
                accstring = accstring + "fimage2Text=" + fimage2Text + ",";
                accstring = accstring + "fimage3Text=" + fimage3Text + ",";
                accstring = accstring + "fimage4Text=" + fimage4Text + ",";
                accstring = accstring + "fimage5Text=" + fimage5Text + ",";




                return accstring;
            }


            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return "";


            }


        }



       



            



        

        


        



        


        public bool Loadaccountgroup(ComboBox cmb, String view, String storeprocsearch)
        {


            try
            {

                con = connget.Getcompanyconnection();

                int srch = AccountSearch("" + storeprocsearch + "");

                String srrchfld = "";

                if (srch == 0)
                {
                    srrchfld = "name";

                }

                else
                {
                    srrchfld = "code";

                }


                //   String sql = "select " + srrchfld + ",id from flview_accountgroupsearch order by " + srrchfld + "";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select " + srrchfld + ",id from flview_productgroupsearch order by " + srrchfld + "", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "" + srrchfld + "";
                cmb.ValueMember = "id";
                cmb.SelectedValue = 0;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        //public bool GetUnitConversionFields(int mid, ComboBox baseunit, ComboBox purchaseunit, ComboBox salesunit, ComboBox conunit1, TextBox conunitvalue1, ComboBox conunit2, TextBox conunitvalue2, ComboBox conunit3, TextBox conunitvalue3)
        //{
        //    int bunit = 0;
        //    int punit = 0;
        //    int sunit = 0;

        //    int conversionunit1 = 0;
        //    int conversionunit2 = 0;
        //    int conversionunit3 = 0;

        //    Double conversionunitvalue1 = 0;
        //    Double conversionunitvalue2 = 0;
        //    Double conversionunitvalue3 = 0;

        //    try
        //    {
        //        con = connget.Getcompanyconnection();


        //        SqlCommand command = new SqlCommand("select fbaseunit,fpurchaseunit,fsalesunit,fconvunit1,fconvunit1rate,fconvunit2,fconvunit2rate,fconvunit3,fconvunit3rate from fl_unitconversion where fproductid=" + mid + "", con);

        //        using (SqlDataReader reader = command.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                bunit = reader.GetInt32(0);

        //                punit = reader.GetInt32(1);

        //                sunit = reader.GetInt32(2);

        //                conversionunit1 = reader.GetInt32(3);

        //                conversionunitvalue1 = reader.GetDouble(4);

        //                conversionunit2 = reader.GetInt32(5);

        //                conversionunitvalue2 = reader.GetDouble(6);

        //                conversionunit3 = reader.GetInt32(7);

        //                conversionunitvalue3 = reader.GetDouble(8);



        //                baseunit.SelectedValue = bunit.ToString();

        //                purchaseunit.SelectedValue = punit.ToString();

        //                salesunit.SelectedValue = sunit.ToString();

        //                conunit1.SelectedValue = conversionunit1.ToString();

        //                //conunitvalue1.Text = conversionunitvalue1.ToString();

        //                icommon.GetDecimalForUnitConversion(conversionunitvalue1.ToString(), conunitvalue1);

        //                conunit2.SelectedValue = conversionunit2.ToString();

        //                //conunitvalue2.Text = conversionunitvalue2.ToString();

        //                icommon.GetDecimalForUnitConversion(conversionunitvalue2.ToString(), conunitvalue2);

        //                conunit3.SelectedValue = conversionunit3.ToString();

        //                //conunitvalue3.Text = conversionunitvalue3.ToString();

        //                icommon.GetDecimalForUnitConversion(conversionunitvalue3.ToString(), conunitvalue3);

        //                con.Close();
        //                return true;

        //            }

        //            else
        //            {
        //                con.Close();

        //                return false;
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        con.Close();

        //        return false;
        //    }
        //}

        public bool GetUnitConversionFields(int mid, ComboBox baseunit, ComboBox purchaseunit, ComboBox salesunit, ComboBox conunit1, TextBox conunitvalue1, ComboBox conunit2, TextBox conunitvalue2, ComboBox conunit3, TextBox conunitvalue3)
        {
            int bunit = 0;
            int punit = 0;
            int sunit = 0;

            int conversionunit1 = 0;
            int conversionunit2 = 0;
            int conversionunit3 = 0;

            Double conversionunitvalue1 = 0;
            Double conversionunitvalue2 = 0;
            Double conversionunitvalue3 = 0;

            try
            {
                con = connget.Getcompanyconnection();


                SqlCommand command = new SqlCommand("select funit1,funit2,funit3,funit4,funit4rate,funit5,funit5rate,funit6,funit6rate from fl_unitconversion where fproductid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        bunit = reader.GetInt32(0);

                        punit = reader.GetInt32(1);

                        sunit = reader.GetInt32(2);

                        conversionunit1 = reader.GetInt32(3);

                        conversionunitvalue1 = reader.GetDouble(4);

                        conversionunit2 = reader.GetInt32(5);

                        conversionunitvalue2 = reader.GetDouble(6);

                        conversionunit3 = reader.GetInt32(7);

                        conversionunitvalue3 = reader.GetDouble(8);



                        baseunit.SelectedValue = bunit.ToString();

                        purchaseunit.SelectedValue = punit.ToString();

                        salesunit.SelectedValue = sunit.ToString();

                        conunit1.SelectedValue = conversionunit1.ToString();

                        //conunitvalue1.Text = conversionunitvalue1.ToString();

                        icommon.GetDecimalForUnitConversion(conversionunitvalue1.ToString(), conunitvalue1);

                        conunit2.SelectedValue = conversionunit2.ToString();

                        //conunitvalue2.Text = conversionunitvalue2.ToString();

                        icommon.GetDecimalForUnitConversion(conversionunitvalue2.ToString(), conunitvalue2);

                        conunit3.SelectedValue = conversionunit3.ToString();

                        //conunitvalue3.Text = conversionunitvalue3.ToString();

                        icommon.GetDecimalForUnitConversion(conversionunitvalue3.ToString(), conunitvalue3);

                        con.Close();
                        return true;

                    }

                    else
                    {
                        con.Close();

                        return false;
                    }
                }
            }
            catch
            {
                con.Close();

                return false;
            }
        }

        public int GetProductChk(int productid)
        {
            int result = 0;
            try
            {
                con = connget.Getcompanyconnection();


                SqlCommand command = new SqlCommand("select count(*) from fl_unitconversion where fproductid=" + productid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }
            }
            catch
            {
                con.Close();

                return 0;
            }
        }

        public bool InsertUnitConversion(int productid, int baseunit, int purchaseunit, int salesunit, int conversionunit1, Double conversionunitvalue1, int conversionunit2, Double conversionunitvalue2, int conversionunit3, Double conversionunitvalue3)
        {

            try
            {
                con = connget.Getcompanyconnection();


                //SqlCommand cmd = new SqlCommand("insert into fl_unitconversion(fproductid,fbaseunit,fpurchaseunit,fsalesunit,fconvunit1,fconvunit1rate,fconvunit1decimal,fconvunit2,fconvunit2rate,fconvunit2decimal,fconvunit3,fconvunit3rate,fconvunit3decimal)values(" + productid + "," + baseunit + "," + purchaseunit + "," + salesunit + "," + conversionunit1 + "," + conversionunitvalue1 + ",2," + conversionunit2 + "," + conversionunitvalue2 + ",2," + conversionunit3 + "," + conversionunitvalue3 + ",2)", con);//ori

                SqlCommand cmd = new SqlCommand("insert into fl_unitconversion(fproductid,funit1,funit2,funit3,funit4,funit4rate,funit4decimal,funit5,funit5rate,funit5decimal,funit6,funit6rate,funit6decimal)values(" + productid + "," + baseunit + "," + purchaseunit + "," + salesunit + "," + conversionunit1 + "," + conversionunitvalue1 + ",2," + conversionunit2 + "," + conversionunitvalue2 + ",2," + conversionunit3 + "," + conversionunitvalue3 + ",2)", con);

                cmd.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch
            {
                con.Close();

                return false;
            }

        }

        public bool UpdateUnitConversion(int productid, int baseunit, int purchaseunit, int salesunit, int conversionunit1, Double conversionunitvalue1, int conversionunit2, Double conversionunitvalue2, int conversionunit3, Double conversionunitvalue3)
        {

            try
            {
                con = connget.Getcompanyconnection();


                //SqlCommand cmd = new SqlCommand("update fl_unitconversion set fbaseunit=" + baseunit + ",fpurchaseunit=" + purchaseunit + ",fsalesunit=" + salesunit + ",fconvunit1=" + conversionunit1 + ",fconvunit1rate=" + conversionunitvalue1 + ",fconvunit2=" + conversionunit2 + ",fconvunit2rate=" + conversionunitvalue2 + ",fconvunit3=" + conversionunit3 + ",fconvunit3rate=" + conversionunitvalue3 + " where fproductid=" + productid + "", con);//ori

                SqlCommand cmd = new SqlCommand("update fl_unitconversion set funit1=" + baseunit + ",funit2=" + purchaseunit + ",funit3=" + salesunit + ",funit4=" + conversionunit1 + ",funit4rate=" + conversionunitvalue1 + ",funit5=" + conversionunit2 + ",funit5rate=" + conversionunitvalue2 + ",funit6=" + conversionunit3 + ",funit6rate=" + conversionunitvalue3 + " where fproductid=" + productid + "", con);

                cmd.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch
            {
                con.Close();

                return false;
            }

        }

        public bool LoadUnits(ComboBox cmb)
        {

            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select fname,fmasterid from fl_unitsmaster order by fname", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;
                cmb.DisplayMember = "fname";
                cmb.ValueMember = "fmasterid";
                cmb.SelectedValue = 0;

                con.Close();
                return true;


            }

            catch (Exception E)
            {
                con.Close();
                return false;


            }

        }


        public int AccountSearch(String StoreProc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + StoreProc + "]";
                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                int result = (int)cmd.Parameters["@status"].Value;


                con.Close();

                return result;
            }


            catch (Exception E)
            {
                con.Close();

                return 0;

            }

        }
       

     

    }
}
