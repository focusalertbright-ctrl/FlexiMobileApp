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
    interface IData
    {

        //int Insertfl_data(int seqid, int compid, int inid, int vchindex, string voucherno, string date, string duedate, int debitacc, int creditacc, double debitamount, double creditamount, int shipto, int acctype, int taxpayer, int businesstype, int state, double limit, int creddays, int prodid, int firstrowflag, int prodtype, int prodcategory, int valuationmethod, int pricebookid, int costcenter, int warehouse, int paymentterms, int counter, int brand, int agent, int prodloc, int salesman, int medicalcategory, int schedule, int pharmacology, int formulation, int manufacturer, int tag0, int tag1, int tag2, int tag3, int tag4, int tag5, int tag6, int tag7, int tag8, int tag9, int tag10, int link, int link1, int link2, int link3, int link4, int link5, int link6, int link7, int link8, int link9, int billoff, int finupdate, int invupdate, int suspendflg, int schemeid, int fserialnoid, int freservid, int reservflag, double exchangrate, int makerecipt, int addition1, int addition2, int addition3, int addition4, int addition5, int addition6, int addition7, int addition8, int addition9, int addition10, int addition11, int addition12, int addition13, int addition14, int addition15, int tax, int unit, double conv, int baseunit, double qty, double qty2, double postqty, double freeQty, double mrp, int isinclusivetax, double rate, double gross, int customid, int screenid, int custombid, int batchid, int hid, double fstockvalue, double favgrate, int bid, int maxbid);


        bool Getfl_data(string fvoucherno, DataGridView dgv_data);


        bool Updatefl_data(int bid, int seqid, int compid, int inid, int vchindex, string voucherno, DateTime date, DateTime duedate, int debitacc, int creditacc, double debitamount, double creditamount, int shipto, int acctype, int taxpayer, int businesstype, int state, double limit, int creddays, int prodid, int firstrowflag, int prodtype, int prodcategory, int valuationmethod, int pricebookid, int costcenter, int warehouse, int paymentterms, int counter, int brand, int agent, int prodloc, int salesman, int medicalcategory, int schedule, int pharmacology, int formulation, int manufacturer, int tag0, int tag1, int tag2, int tag3, int tag4, int tag5, int tag6, int tag7, int tag8, int tag9, int tag10, int link, int link1, int link2, int link3, int link4, int link5, int link6, int link7, int link8, int link9, int billoff, int finupdate, int invupdate, int suspendflg, int schemeid, int serialnoid, int reservid, int reservflag, double exchangrate, int makerecipt, int addition1, int addition2, int addition3, int addition4, int addition5, int addition6, int addition7, int addition8, int addition9, int addition10, int addition11, int addition12, int addition13, int addition14, int addition15, int tax, int unit, double conv, int baseunit, double qty, double qty2, double postqty, double freeQty, double mrp, int isinclusivetax, double rate, double gross, int customid, int screenid, int custombid, int batchid, int hid, int eid, DateTime createdate);


        bool Deletefl_data(String fvoucherno, DataGridView dgv_data);
    }


    class fl_dataClass : IData
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();




        public int Insertfl_data(int seqid, int compid, int inid, int vchindex, string voucherno, string date, string duedate, int debitacc, int creditacc, double debitamount, double creditamount, int shipto, int acctype, int taxpayer, int businesstype, int state, double limit, int creddays, int prodid, int firstrowflag, int prodtype, int prodcategory, int valuationmethod, int pricebookid, int costcenter, int warehouse, int paymentterms, int counter, int brand, int agent, int prodloc, int salesman, int medicalcategory, int schedule, int pharmacology, int formulation, int manufacturer, int tag0, int tag1, int tag2, int tag3, int tag4, int tag5, int tag6, int tag7, int tag8, int tag9, int tag10, int link, int link1, int link2, int link3, int link4, int link5, int link6, int link7, int link8, int link9, int billoff, int finupdate, int invupdate, int suspendflg, int schemeid, int fserialnoid, int freservid, int reservflag, double exchangrate, int makerecipt, int addition1, int addition2, int addition3, int addition4, int addition5, int addition6, int addition7, int addition8, int addition9, int addition10, int addition11, int addition12, int addition13, int addition14, int addition15, int tax, int unit, double conv, int baseunit, double qty, double qty2, double postqty, double freeQty, double mrp, int isinclusivetax, double rate, double gross, int customid, int screenid, int custombid, int batchid, int hid, double fstockvalue, double favgrate,int bid, int maxbid)
        {

            int id = 0;

            try
            {
                DateTime currdt = DateTime.Now;
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertfl_data]";
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fcompid", compid);
                cmd.Parameters.AddWithValue("@ffinid", inid);
                cmd.Parameters.AddWithValue("@fvchindex", vchindex);
                cmd.Parameters.AddWithValue("@fvoucherno", voucherno);
                cmd.Parameters.AddWithValue("@fdate", date);
                cmd.Parameters.AddWithValue("@fduedate", duedate);
                cmd.Parameters.AddWithValue("@fdebitacc", debitacc);
                cmd.Parameters.AddWithValue("@fcreditacc", creditacc);
                cmd.Parameters.AddWithValue("@fdebitamount", debitamount);
                cmd.Parameters.AddWithValue("@fcreditamount", creditamount);
                cmd.Parameters.AddWithValue("@fshipto", shipto);
                cmd.Parameters.AddWithValue("@facctype", acctype);
                cmd.Parameters.AddWithValue("@ftaxpayer", taxpayer);
                cmd.Parameters.AddWithValue("@fbusinesstype", businesstype);
                cmd.Parameters.AddWithValue("@fstate", state);
                cmd.Parameters.AddWithValue("@flimit", limit);
                cmd.Parameters.AddWithValue("@fcreddays", creddays);
                cmd.Parameters.AddWithValue("@fprodid", prodid);
                cmd.Parameters.AddWithValue("@ffirstrowflag", firstrowflag);
                cmd.Parameters.AddWithValue("@fprodtype", prodtype);
                cmd.Parameters.AddWithValue("@fprodcategory", prodcategory);
                cmd.Parameters.AddWithValue("@fvaluationmethod", valuationmethod);
                cmd.Parameters.AddWithValue("@fpricebookid", pricebookid);
                cmd.Parameters.AddWithValue("@fcostcenter", costcenter);
                cmd.Parameters.AddWithValue("@fwarehouse", warehouse);
                cmd.Parameters.AddWithValue("@fpaymentterms", paymentterms);
                cmd.Parameters.AddWithValue("@fcounter", counter);
                cmd.Parameters.AddWithValue("@fbrand", brand);
                cmd.Parameters.AddWithValue("@fagent", agent);
                cmd.Parameters.AddWithValue("@fprodloc", prodloc);
                cmd.Parameters.AddWithValue("@fsalesman", salesman);
                cmd.Parameters.AddWithValue("@fmedicalcategory", medicalcategory);
                cmd.Parameters.AddWithValue("@fschedule", schedule);
                cmd.Parameters.AddWithValue("@fpharmacology", pharmacology);
                cmd.Parameters.AddWithValue("@fformulation", formulation);
                cmd.Parameters.AddWithValue("@fmanufacturer", manufacturer);
                cmd.Parameters.AddWithValue("@ftag0", tag0);
                cmd.Parameters.AddWithValue("@ftag1", tag1);
                cmd.Parameters.AddWithValue("@ftag2", tag2);
                cmd.Parameters.AddWithValue("@ftag3", tag3);
                cmd.Parameters.AddWithValue("@ftag4", tag4);
                cmd.Parameters.AddWithValue("@ftag5", tag5);
                cmd.Parameters.AddWithValue("@ftag6", tag6);
                cmd.Parameters.AddWithValue("@ftag7", tag7);
                cmd.Parameters.AddWithValue("@ftag8", tag8);
                cmd.Parameters.AddWithValue("@ftag9", tag9);
                cmd.Parameters.AddWithValue("@ftag10", tag10);
                cmd.Parameters.AddWithValue("@flink", link);
                cmd.Parameters.AddWithValue("@flink1", link2);
                cmd.Parameters.AddWithValue("@flink2", link3);
                cmd.Parameters.AddWithValue("@flink3", link3);
                cmd.Parameters.AddWithValue("@flink4", link4);
                cmd.Parameters.AddWithValue("@flink5", link5);
                cmd.Parameters.AddWithValue("@flink6", link6);
                cmd.Parameters.AddWithValue("@flink7", link7);
                cmd.Parameters.AddWithValue("@flink8", link8);
                cmd.Parameters.AddWithValue("@flink9", link9);
                cmd.Parameters.AddWithValue("@fbilloff", billoff);
                cmd.Parameters.AddWithValue("@ffinupdate", finupdate);
                cmd.Parameters.AddWithValue("@finvupdate", invupdate);
                cmd.Parameters.AddWithValue("@fsuspendflg", suspendflg);
                cmd.Parameters.AddWithValue("@fschemeid", schemeid);
                cmd.Parameters.AddWithValue("@fserialnoid", System.DBNull.Value);
                cmd.Parameters.AddWithValue("@freservid", System.DBNull.Value);
                //cmd.Parameters.AddWithValue("@fserialnoid",DBNull.Value).Value=DBNull.Value;
                //cmd.Parameters.AddWithValue("@freservid",   DBNull.Value).Value=DBNull.Value;
                cmd.Parameters.AddWithValue("@freservflag", reservflag);
                cmd.Parameters.AddWithValue("@fexchangrate", exchangrate);
                cmd.Parameters.AddWithValue("@fmakerecipt", makerecipt);
                cmd.Parameters.AddWithValue("@faddition1", addition1);
                cmd.Parameters.AddWithValue("@faddition2", addition2);
                cmd.Parameters.AddWithValue("@faddition3", addition3);
                cmd.Parameters.AddWithValue("@faddition4", addition4);
                cmd.Parameters.AddWithValue("@faddition5", addition5);
                cmd.Parameters.AddWithValue("@faddition6", addition6);
                cmd.Parameters.AddWithValue("@faddition7", addition7);
                cmd.Parameters.AddWithValue("@faddition8", addition8);
                cmd.Parameters.AddWithValue("@faddition9", addition9);
                cmd.Parameters.AddWithValue("@faddition10", addition10);
                cmd.Parameters.AddWithValue("@faddition11", addition11);
                cmd.Parameters.AddWithValue("@faddition12", addition12);
                cmd.Parameters.AddWithValue("@faddition13", addition13);
                cmd.Parameters.AddWithValue("@faddition14", addition14);
                cmd.Parameters.AddWithValue("@faddition15", addition15);
                cmd.Parameters.AddWithValue("@ftax", tax);
                cmd.Parameters.AddWithValue("@funit", unit);
                cmd.Parameters.AddWithValue("@fconv", conv);
                cmd.Parameters.AddWithValue("@fbaseunit", baseunit);
                cmd.Parameters.AddWithValue("@fqty", qty);
                cmd.Parameters.AddWithValue("@fqty2", qty2);
                cmd.Parameters.AddWithValue("@fpostqty", postqty);
                cmd.Parameters.AddWithValue("@ffreeQty", freeQty);
                cmd.Parameters.AddWithValue("@fmrp", mrp);
                cmd.Parameters.AddWithValue("@fisinclusivetax", isinclusivetax);
                cmd.Parameters.AddWithValue("@frate", rate);
                cmd.Parameters.AddWithValue("@fgross", gross);
                cmd.Parameters.AddWithValue("@fcustomid", customid);
                cmd.Parameters.AddWithValue("@fscreenid", screenid);
                cmd.Parameters.AddWithValue("@fcustombid", custombid);
                cmd.Parameters.AddWithValue("@fbatchid", batchid);

                cmd.Parameters.AddWithValue("@fhid", hid);
                cmd.Parameters.AddWithValue("@fstockvalue", fstockvalue);
                cmd.Parameters.AddWithValue("@favgrate", favgrate);
                cmd.Parameters.AddWithValue("@fbid", bid);
                cmd.Parameters.AddWithValue("@fmaxbid", maxbid);

                cmd.Parameters.AddWithValue("@fcreatedate", currdt);
                cmd.Parameters.Add("@fbodyid", SqlDbType.Int);
                cmd.Parameters["@fbodyid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@fbodyid", SqlDbType.Int);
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

        



        public bool Getfl_data(string fvoucherno, DataGridView dgv_data)
        {
            int colIndex = 0;
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getfl_data]";

                cmd.Parameters.AddWithValue("@fvoucherno", fvoucherno);

                cmd.Parameters.Add("@fbid", SqlDbType.Int);
                cmd.Parameters["@fbid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fseqid", SqlDbType.Int);
                cmd.Parameters["@fseqid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcompid", SqlDbType.Int);
                cmd.Parameters["@fcompid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ffinid", SqlDbType.Int);
                cmd.Parameters["@ffinid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fvchindex", SqlDbType.Int);
                cmd.Parameters["@fvchindex"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fdate", SqlDbType.VarChar, 50);
                cmd.Parameters["@fdate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fduedate", SqlDbType.VarChar, 50);
                cmd.Parameters["@fduedate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fdebitacc", SqlDbType.Int);
                cmd.Parameters["@fdebitacc"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditacc", SqlDbType.Int);
                cmd.Parameters["@fcreditacc"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fdebitamount", SqlDbType.Float);
                cmd.Parameters["@fdebitamount"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditamount", SqlDbType.Float);
                cmd.Parameters["@fcreditamount"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fshipto", SqlDbType.Int);
                cmd.Parameters["@fshipto"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@facctype", SqlDbType.Int);
                cmd.Parameters["@facctype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftaxpayer", SqlDbType.Int);
                cmd.Parameters["@ftaxpayer"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbusinesstype", SqlDbType.Int);
                cmd.Parameters["@fbusinesstype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstate", SqlDbType.Int);
                cmd.Parameters["@fstate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flimit", SqlDbType.Float);
                cmd.Parameters["@flimit"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreddays", SqlDbType.Int);
                cmd.Parameters["@fcreddays"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fprodid", SqlDbType.Int);
                cmd.Parameters["@fprodid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ffirstrowflag", SqlDbType.Int);
                cmd.Parameters["@ffirstrowflag"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fprodtype", SqlDbType.Int);
                cmd.Parameters["@fprodtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fprodcategory", SqlDbType.Int);
                cmd.Parameters["@fprodcategory"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fvaluationmethod", SqlDbType.Int);
                cmd.Parameters["@fvaluationmethod"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpricebookid", SqlDbType.Int);
                cmd.Parameters["@fpricebookid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenter", SqlDbType.Int);
                cmd.Parameters["@fcostcenter"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehouse", SqlDbType.Int);
                cmd.Parameters["@fwarehouse"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpaymentterms", SqlDbType.Int);
                cmd.Parameters["@fpaymentterms"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcounter", SqlDbType.Int);
                cmd.Parameters["@fcounter"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbrand", SqlDbType.Int);
                cmd.Parameters["@fbrand"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fagent", SqlDbType.Int);
                cmd.Parameters["@fagent"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fprodloc", SqlDbType.Int);
                cmd.Parameters["@fprodloc"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsalesman", SqlDbType.Int);
                cmd.Parameters["@fsalesman"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmedicalcategory", SqlDbType.Int);
                cmd.Parameters["@fmedicalcategory"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fschedule", SqlDbType.Int);
                cmd.Parameters["@fschedule"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpharmacology", SqlDbType.Int);
                cmd.Parameters["@fpharmacology"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fformulation", SqlDbType.Int);
                cmd.Parameters["@fformulation"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmanufacturer", SqlDbType.Int);
                cmd.Parameters["@fmanufacturer"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftag0", SqlDbType.Int);
                cmd.Parameters["@ftag0"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@ftag1", SqlDbType.Int);
                cmd.Parameters["@ftag1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftag2", SqlDbType.Int);
                cmd.Parameters["@ftag2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftag3", SqlDbType.Int);
                cmd.Parameters["@ftag3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftag4", SqlDbType.Int);
                cmd.Parameters["@ftag4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftag5", SqlDbType.Int);
                cmd.Parameters["@ftag5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftag6", SqlDbType.Int);
                cmd.Parameters["@ftag6"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftag7", SqlDbType.Int);
                cmd.Parameters["@ftag7"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftag8", SqlDbType.Int);
                cmd.Parameters["@ftag8"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftag9", SqlDbType.Int);
                cmd.Parameters["@ftag9"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftag10", SqlDbType.Int);
                cmd.Parameters["@ftag10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flink", SqlDbType.Int);
                cmd.Parameters["@flink"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flink1", SqlDbType.Int);
                cmd.Parameters["@flink1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flink2", SqlDbType.Int);
                cmd.Parameters["@flink2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flink3", SqlDbType.Int);
                cmd.Parameters["@flink3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flink4", SqlDbType.Int);
                cmd.Parameters["@flink4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flink5", SqlDbType.Int);
                cmd.Parameters["@flink5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flink6", SqlDbType.Int);
                cmd.Parameters["@flink6"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flink7", SqlDbType.Int);
                cmd.Parameters["@flink7"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flink8", SqlDbType.Int);
                cmd.Parameters["@flink8"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flink9", SqlDbType.Int);
                cmd.Parameters["@flink9"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbilloff", SqlDbType.Int);
                cmd.Parameters["@fbilloff"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ffinupdate", SqlDbType.Int);
                cmd.Parameters["@ffinupdate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finvupdate", SqlDbType.Int);
                cmd.Parameters["@finvupdate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsuspendflg", SqlDbType.Int);
                cmd.Parameters["@fsuspendflg"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fschemeid", SqlDbType.Int);
                cmd.Parameters["@fschemeid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fserialnoid", SqlDbType.Int);
                cmd.Parameters["@fserialnoid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@freservid", SqlDbType.Int);
                cmd.Parameters["@freservid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@freservflag", SqlDbType.Int);
                cmd.Parameters["@freservflag"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fexchangrate", SqlDbType.Float);
                cmd.Parameters["@fexchangrate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmakerecipt", SqlDbType.Int);
                cmd.Parameters["@fmakerecipt"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition1", SqlDbType.Int);
                cmd.Parameters["@faddition1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition2", SqlDbType.Int);
                cmd.Parameters["@faddition2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition3", SqlDbType.Int);
                cmd.Parameters["@faddition3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition4", SqlDbType.Int);
                cmd.Parameters["@faddition4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition5", SqlDbType.Int);
                cmd.Parameters["@faddition5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition6", SqlDbType.Int);
                cmd.Parameters["@faddition6"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition7", SqlDbType.Int);
                cmd.Parameters["@faddition7"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition8", SqlDbType.Int);
                cmd.Parameters["@faddition8"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition9", SqlDbType.Int);
                cmd.Parameters["@faddition9"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition10", SqlDbType.Int);
                cmd.Parameters["@faddition10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition11", SqlDbType.Int);
                cmd.Parameters["@faddition11"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition12", SqlDbType.Int);
                cmd.Parameters["@faddition12"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition13", SqlDbType.Int);
                cmd.Parameters["@faddition13"].Direction = ParameterDirection.Output;

                

                cmd.Parameters.Add("@faddition14", SqlDbType.Int);
                cmd.Parameters["@faddition14"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddition15", SqlDbType.Int);
                cmd.Parameters["@faddition15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftax", SqlDbType.Int);
                cmd.Parameters["@ftax"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@funit", SqlDbType.Int);
                cmd.Parameters["@funit"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fconv", SqlDbType.Float);
                cmd.Parameters["@fconv"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbaseunit", SqlDbType.Int);
                cmd.Parameters["@fbaseunit"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fqty", SqlDbType.Float);
                cmd.Parameters["@fqty"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fqty2", SqlDbType.Float);
                cmd.Parameters["@fqty2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpostqty", SqlDbType.Float);
                cmd.Parameters["@fpostqty"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ffreeQty", SqlDbType.Float);
                cmd.Parameters["@ffreeQty"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmrp", SqlDbType.Float);
                cmd.Parameters["@fmrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fisinclusivetax", SqlDbType.Int);
                cmd.Parameters["@fisinclusivetax"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@frate", SqlDbType.Float);
                cmd.Parameters["@frate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fgross", SqlDbType.Float);
                cmd.Parameters["@fgross"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustomid", SqlDbType.Int);
                cmd.Parameters["@fcustomid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenid", SqlDbType.Int);
                cmd.Parameters["@fscreenid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustombid", SqlDbType.Int);
                cmd.Parameters["@fcustombid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbatchid", SqlDbType.Int);
                cmd.Parameters["@fbatchid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fhid", SqlDbType.Int);
                cmd.Parameters["@fhid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@feid", SqlDbType.Int);
                cmd.Parameters["@feid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreatedate", SqlDbType.DateTime);
                cmd.Parameters["@fcreatedate"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();

                dgv_data.Rows[colIndex].Cells["fvoucherno"].Value = fvoucherno;


                int fbid = (int)cmd.Parameters["@fbid"].Value;
                dgv_data.Rows[colIndex].Cells["fbid"].Value = fbid;

                int fseqid = (int)cmd.Parameters["@fseqid"].Value;
                dgv_data.Rows[colIndex].Cells["fseqid"].Value = fseqid;

                int fcompid = (int)cmd.Parameters["@fcompid"].Value;
                dgv_data.Rows[colIndex].Cells["fcompid"].Value = fseqid;

                int ffinid = (int)cmd.Parameters["@ffinid"].Value;
                dgv_data.Rows[colIndex].Cells["ffinid"].Value = ffinid;

                int fvchindex = (int)cmd.Parameters["@fvchindex"].Value;
                dgv_data.Rows[colIndex].Cells["fvchindex"].Value = fvchindex;

                string fdate = (string)cmd.Parameters["@fdate"].Value;
                dgv_data.Rows[colIndex].Cells["fdate"].Value = fdate;

                string fduedate = (string)cmd.Parameters["@fduedate"].Value;
                dgv_data.Rows[colIndex].Cells["fduedate"].Value = fduedate;

                int fdebitacc = (int)cmd.Parameters["@fdebitacc"].Value;
                dgv_data.Rows[colIndex].Cells["fdebitacc"].Value = fdebitacc;

                int fcreditacc = (int)cmd.Parameters["@fcreditacc"].Value;
                dgv_data.Rows[colIndex].Cells["fcreditacc"].Value = fcreditacc;

                double fdebitamount = (double)cmd.Parameters["@fdebitamount"].Value;
                dgv_data.Rows[colIndex].Cells["fdebitamount"].Value = fdebitamount;

                double fcreditamount = (double)cmd.Parameters["@fcreditamount"].Value;
                dgv_data.Rows[colIndex].Cells["fcreditamount"].Value = fcreditamount;

                int fshipto = (int)cmd.Parameters["@fshipto"].Value;
                dgv_data.Rows[colIndex].Cells["fshipto"].Value = fshipto;

                int facctype = (int)cmd.Parameters["@facctype"].Value;
                dgv_data.Rows[colIndex].Cells["facctype"].Value = facctype;

                int ftaxpayer = (int)cmd.Parameters["@ftaxpayer"].Value;
                dgv_data.Rows[colIndex].Cells["ftaxpayer"].Value = ftaxpayer;

                int fbusinesstype = (int)cmd.Parameters["@fbusinesstype"].Value;
                dgv_data.Rows[colIndex].Cells["fbusinesstype"].Value = fbusinesstype;

                int fstate = (int)cmd.Parameters["@fstate"].Value;
                dgv_data.Rows[colIndex].Cells["fstate"].Value = fstate;

                double flimit = (double)cmd.Parameters["@flimit"].Value;
                dgv_data.Rows[colIndex].Cells["flimit"].Value = flimit;

                int fcreddays = (int)cmd.Parameters["@fcreddays"].Value;
                dgv_data.Rows[colIndex].Cells["fcreddays"].Value = fcreddays;

                int fprodid = (int)cmd.Parameters["@fprodid"].Value;
                dgv_data.Rows[colIndex].Cells["fprodid"].Value = fprodid;

                int ffirstrowflag = (int)cmd.Parameters["@ffirstrowflag"].Value;
                dgv_data.Rows[colIndex].Cells["ffirstrowflag"].Value = ffirstrowflag;

                int fprodtype = (int)cmd.Parameters["@fprodtype"].Value;
                dgv_data.Rows[colIndex].Cells["fprodtype"].Value = fprodtype;

                int fprodcategory = (int)cmd.Parameters["@fprodcategory"].Value;
                dgv_data.Rows[colIndex].Cells["fprodcategory"].Value = fprodcategory;

                int fvaluationmethod = (int)cmd.Parameters["@fvaluationmethod"].Value;
                dgv_data.Rows[colIndex].Cells["fvaluationmethod"].Value = fvaluationmethod;

                int fpricebookid = (int)cmd.Parameters["@fpricebookid"].Value;
                dgv_data.Rows[colIndex].Cells["fpricebookid"].Value = fpricebookid;

                int fcostcenter = (int)cmd.Parameters["@fcostcenter"].Value;
                dgv_data.Rows[colIndex].Cells["fcostcenter"].Value = fcostcenter;

                int fwarehouse = (int)cmd.Parameters["@fwarehouse"].Value;
                dgv_data.Rows[colIndex].Cells["fwarehouse"].Value = fwarehouse;

                int fpaymentterms = (int)cmd.Parameters["@fpaymentterms"].Value;
                dgv_data.Rows[colIndex].Cells["fpaymentterms"].Value = fpaymentterms;

                int fcounter = (int)cmd.Parameters["@fcounter"].Value;
                dgv_data.Rows[colIndex].Cells["fcounter"].Value = fcounter;

                int fbrand = (int)cmd.Parameters["@fbrand"].Value;
                dgv_data.Rows[colIndex].Cells["fbrand"].Value = fbrand;

                int fagent = (int)cmd.Parameters["@fagent"].Value;
                dgv_data.Rows[colIndex].Cells["fagent"].Value = fagent;

                int fprodloc = (int)cmd.Parameters["@fprodloc"].Value;
                dgv_data.Rows[colIndex].Cells["fprodloc"].Value = fprodloc;

                int fsalesman = (int)cmd.Parameters["@fsalesman"].Value;
                dgv_data.Rows[colIndex].Cells["fsalesman"].Value = fsalesman;

                int fmedicalcategory = (int)cmd.Parameters["@fmedicalcategory"].Value;
                dgv_data.Rows[colIndex].Cells["fmedicalcategory"].Value = fmedicalcategory;

                int fschedule = (int)cmd.Parameters["@fschedule"].Value;
                dgv_data.Rows[colIndex].Cells["fschedule"].Value = fschedule;

                int fpharmacology = (int)cmd.Parameters["@fpharmacology"].Value;
                dgv_data.Rows[colIndex].Cells["fpharmacology"].Value = fpharmacology;

                int fformulation = (int)cmd.Parameters["@fformulation"].Value;
                dgv_data.Rows[colIndex].Cells["fformulation"].Value = fformulation;

                int fmanufacturer = (int)cmd.Parameters["@fmanufacturer"].Value;
                dgv_data.Rows[colIndex].Cells["fmanufacturer"].Value = fmanufacturer;


                int ftag0 = (int)cmd.Parameters["@ftag0"].Value;
                dgv_data.Rows[colIndex].Cells["ftag0"].Value = ftag0;

                int ftag1 = (int)cmd.Parameters["@ftag1"].Value;
                dgv_data.Rows[colIndex].Cells["ftag1"].Value = ftag1;

                int ftag2 = (int)cmd.Parameters["@ftag2"].Value;
                dgv_data.Rows[colIndex].Cells["ftag2"].Value = ftag2;

                int ftag3 = (int)cmd.Parameters["@ftag3"].Value;
                dgv_data.Rows[colIndex].Cells["ftag3"].Value = ftag3;

                int ftag4 = (int)cmd.Parameters["@ftag4"].Value;
                dgv_data.Rows[colIndex].Cells["ftag4"].Value = ftag4;

                int ftag5 = (int)cmd.Parameters["@ftag5"].Value;
                dgv_data.Rows[colIndex].Cells["ftag5"].Value = ftag5;

                int ftag6 = (int)cmd.Parameters["@ftag6"].Value;
                dgv_data.Rows[colIndex].Cells["ftag6"].Value = ftag6;


                int ftag7 = (int)cmd.Parameters["@ftag7"].Value;
                dgv_data.Rows[colIndex].Cells["ftag7"].Value = ftag7;

                int ftag8 = (int)cmd.Parameters["@ftag8"].Value;
                dgv_data.Rows[colIndex].Cells["ftag8"].Value = ftag8;

                int ftag9 = (int)cmd.Parameters["@ftag9"].Value;
                dgv_data.Rows[colIndex].Cells["ftag9"].Value = ftag9;

                int ftag10 = (int)cmd.Parameters["@ftag10"].Value;
                dgv_data.Rows[colIndex].Cells["ftag10"].Value = ftag10;

                int flink = (int)cmd.Parameters["@flink"].Value;
                dgv_data.Rows[colIndex].Cells["flink"].Value = flink;

                int flink1 = (int)cmd.Parameters["@flink1"].Value;
                dgv_data.Rows[colIndex].Cells["flink1"].Value = flink1;

                int flink2 = (int)cmd.Parameters["@flink2"].Value;
                dgv_data.Rows[colIndex].Cells["flink2"].Value = flink2;

                int flink3 = (int)cmd.Parameters["@flink3"].Value;
                dgv_data.Rows[colIndex].Cells["flink3"].Value = flink3;

                int flink4 = (int)cmd.Parameters["@flink4"].Value;
                dgv_data.Rows[colIndex].Cells["flink4"].Value = flink4;

                int flink5 = (int)cmd.Parameters["@flink5"].Value;
                dgv_data.Rows[colIndex].Cells["flink5"].Value = flink5;

                int flink6 = (int)cmd.Parameters["@flink6"].Value;
                dgv_data.Rows[colIndex].Cells["flink6"].Value = flink6;

                int flink7 = (int)cmd.Parameters["@flink7"].Value;
                dgv_data.Rows[colIndex].Cells["flink7"].Value = flink7;

                int flink8 = (int)cmd.Parameters["@flink8"].Value;
                dgv_data.Rows[colIndex].Cells["flink8"].Value = flink8;

                int flink9 = (int)cmd.Parameters["@flink9"].Value;
                dgv_data.Rows[colIndex].Cells["flink9"].Value = flink9;

                int fbilloff = (int)cmd.Parameters["@fbilloff"].Value;
                dgv_data.Rows[colIndex].Cells["fbilloff"].Value = fbilloff;

                int ffinupdate = (int)cmd.Parameters["@ffinupdate"].Value;
                dgv_data.Rows[colIndex].Cells["ffinupdate"].Value = ffinupdate;

                int finvupdate = (int)cmd.Parameters["@finvupdate"].Value;
                dgv_data.Rows[colIndex].Cells["finvupdate"].Value = finvupdate;

                int fsuspendflg = (int)cmd.Parameters["@fsuspendflg"].Value;
                dgv_data.Rows[colIndex].Cells["fsuspendflg"].Value = fsuspendflg;

                int fschemeid = (int)cmd.Parameters["@fschemeid"].Value;
                dgv_data.Rows[colIndex].Cells["fschemeid"].Value = fschemeid;

                int fserialnoid = (int)cmd.Parameters["@fserialnoid"].Value;
                dgv_data.Rows[colIndex].Cells["fserialnoid"].Value = fserialnoid;

                int freservid = (int)cmd.Parameters["@freservid"].Value;
                dgv_data.Rows[colIndex].Cells["freservid"].Value = freservid;

                int freservflag = (int)cmd.Parameters["@freservflag"].Value;
                dgv_data.Rows[colIndex].Cells["freservflag"].Value = freservflag;

                double fexchangrate = (double)cmd.Parameters["@fexchangrate"].Value;
                dgv_data.Rows[colIndex].Cells["fexchangrate"].Value = fexchangrate;

                int fmakerecipt = (int)cmd.Parameters["@fmakerecipt"].Value;
                dgv_data.Rows[colIndex].Cells["fmakerecipt"].Value = fmakerecipt;

                int faddition1 = (int)cmd.Parameters["@faddition1"].Value;
                dgv_data.Rows[colIndex].Cells["faddition1"].Value = faddition1;

                int faddition2 = (int)cmd.Parameters["@faddition2"].Value;
                dgv_data.Rows[colIndex].Cells["faddition2"].Value = faddition2;

                int faddition3 = (int)cmd.Parameters["@faddition3"].Value;
                dgv_data.Rows[colIndex].Cells["faddition3"].Value = faddition3;

                int faddition4 = (int)cmd.Parameters["@faddition4"].Value;
                dgv_data.Rows[colIndex].Cells["faddition4"].Value = faddition4;

                int faddition5 = (int)cmd.Parameters["@faddition5"].Value;
                dgv_data.Rows[colIndex].Cells["faddition5"].Value = faddition5;

                int faddition6 = (int)cmd.Parameters["@faddition6"].Value;
                dgv_data.Rows[colIndex].Cells["faddition6"].Value = faddition6;

                int faddition7 = (int)cmd.Parameters["@faddition7"].Value;
                dgv_data.Rows[colIndex].Cells["faddition7"].Value = faddition7;

                int faddition8 = (int)cmd.Parameters["@faddition8"].Value;
                dgv_data.Rows[colIndex].Cells["faddition8"].Value = faddition8;

                int faddition9 = (int)cmd.Parameters["@faddition9"].Value;
                dgv_data.Rows[colIndex].Cells["faddition9"].Value = faddition9;

                int faddition10 = (int)cmd.Parameters["@faddition10"].Value;
                dgv_data.Rows[colIndex].Cells["faddition10"].Value = faddition10;

                int faddition11 = (int)cmd.Parameters["@faddition11"].Value;
                dgv_data.Rows[colIndex].Cells["faddition11"].Value = faddition11;

                int faddition12 = (int)cmd.Parameters["@faddition12"].Value;
                dgv_data.Rows[colIndex].Cells["faddition12"].Value = faddition12;

                int faddition13 = (int)cmd.Parameters["@faddition13"].Value;
                dgv_data.Rows[colIndex].Cells["faddition13"].Value = faddition13;

                int faddition14 = (int)cmd.Parameters["@faddition14"].Value;
                dgv_data.Rows[colIndex].Cells["faddition14"].Value = faddition14;

                int faddition15 = (int)cmd.Parameters["@faddition15"].Value;
                dgv_data.Rows[colIndex].Cells["faddition15"].Value = faddition15;

                int ftax = (int)cmd.Parameters["@ftax"].Value;
                dgv_data.Rows[colIndex].Cells["ftax"].Value = ftax;

                int funit = (int)cmd.Parameters["@funit"].Value;
                dgv_data.Rows[colIndex].Cells["funit"].Value = funit;

                double fconv = (double)cmd.Parameters["@fconv"].Value;
                dgv_data.Rows[colIndex].Cells["fconv"].Value = fconv;

                int fbaseunit = (int)cmd.Parameters["@fbaseunit"].Value;
                dgv_data.Rows[colIndex].Cells["fbaseunit"].Value = fbaseunit;

                double fqty = (double)cmd.Parameters["@fqty"].Value;
                dgv_data.Rows[colIndex].Cells["fqty"].Value = fqty;

                double fqty2 = (double)cmd.Parameters["@fqty2"].Value;
                dgv_data.Rows[colIndex].Cells["fqty2"].Value = fqty2;

                double fpostqty = (double)cmd.Parameters["@fpostqty"].Value;
                dgv_data.Rows[colIndex].Cells["fpostqty"].Value = fpostqty;

                double ffreeQty = (double)cmd.Parameters["@ffreeQty"].Value;
                dgv_data.Rows[colIndex].Cells["ffreeQty"].Value = ffreeQty;

                double fmrp = (double)cmd.Parameters["@fmrp"].Value;
                dgv_data.Rows[colIndex].Cells["fmrp"].Value = fmrp;

                int fisinclusivetax = (int)cmd.Parameters["@fisinclusivetax"].Value;
                dgv_data.Rows[colIndex].Cells["fisinclusivetax"].Value = fisinclusivetax;

                double frate = (double)cmd.Parameters["@frate"].Value;
                dgv_data.Rows[colIndex].Cells["frate"].Value = frate;

                double fgross = (double)cmd.Parameters["@fgross"].Value;
                dgv_data.Rows[colIndex].Cells["fgross"].Value = fgross;

                int fcustomid = (int)cmd.Parameters["@fcustomid"].Value;
                dgv_data.Rows[colIndex].Cells["fcustomid"].Value = fcustomid;

                int fscreenid = (int)cmd.Parameters["@fscreenid"].Value;
                dgv_data.Rows[colIndex].Cells["fscreenid"].Value = fscreenid;

                int fcustombid = (int)cmd.Parameters["@fcustombid"].Value;
                dgv_data.Rows[colIndex].Cells["fcustombid"].Value = fcustombid;

                int fbatchid = (int)cmd.Parameters["@fbatchid"].Value;
                dgv_data.Rows[colIndex].Cells["fbatchid"].Value = fbatchid;

                int fhid = (int)cmd.Parameters["@fhid"].Value;
                dgv_data.Rows[colIndex].Cells["fhid"].Value = fhid;

                int feid = (int)cmd.Parameters["@feid"].Value;
                dgv_data.Rows[colIndex].Cells["feid"].Value = feid;

                DateTime fcreatedate = (DateTime)cmd.Parameters["@fcreatedate"].Value;
                dgv_data.Rows[colIndex].Cells["fcreatedate"].Value = fcreatedate;




                






                con.Close();

                return true;

            }
            catch (SqlException E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return false;

            }

        }

        public bool Updatefl_data(int bid, int seqid, int compid, int inid, int vchindex, string voucherno, DateTime date, DateTime duedate, int debitacc, int creditacc, double debitamount, double creditamount, int shipto, int acctype, int taxpayer, int businesstype, int state, double limit, int creddays, int prodid, int firstrowflag, int prodtype, int prodcategory, int valuationmethod, int pricebookid, int costcenter, int warehouse, int paymentterms, int counter, int brand, int agent, int prodloc, int salesman, int medicalcategory, int schedule, int pharmacology, int formulation, int manufacturer, int tag0, int tag1, int tag2, int tag3, int tag4, int tag5, int tag6, int tag7, int tag8, int tag9, int tag10, int link, int link1, int link2, int link3, int link4, int link5, int link6, int link7, int link8, int link9, int billoff, int finupdate, int invupdate, int suspendflg, int schemeid, int serialnoid, int reservid, int reservflag, double exchangrate, int makerecipt, int addition1, int addition2, int addition3, int addition4, int addition5, int addition6, int addition7, int addition8, int addition9, int addition10, int addition11, int addition12, int addition13, int addition14, int addition15, int tax, int unit, double conv, int baseunit, double qty, double qty2, double postqty, double freeQty, double mrp, int isinclusivetax, double rate, double gross, int customid, int screenid, int custombid, int batchid, int hid, int eid, DateTime createdate)
        {
          try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updatefl_data]";

               cmd.Parameters.AddWithValue("@fbid", bid);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fcompid", compid);
                cmd.Parameters.AddWithValue("@ffinid", inid);
                cmd.Parameters.AddWithValue("@fvchindex", vchindex);
                cmd.Parameters.AddWithValue("@fvoucherno", voucherno);
                cmd.Parameters.AddWithValue("@fdate", date);
                cmd.Parameters.AddWithValue("@fduedate", duedate);
                cmd.Parameters.AddWithValue("@fdebitacc", debitacc);
                cmd.Parameters.AddWithValue("@fcreditacc", creditacc);
                cmd.Parameters.AddWithValue("@fdebitamount", debitamount);
                cmd.Parameters.AddWithValue("@fcreditamount", creditamount);
                cmd.Parameters.AddWithValue("@fshipto", shipto);
                cmd.Parameters.AddWithValue("@facctype", acctype);
                cmd.Parameters.AddWithValue("@ftaxpayer", taxpayer);
                cmd.Parameters.AddWithValue("@fbusinesstype", businesstype);
                cmd.Parameters.AddWithValue("@fstate", state);
                cmd.Parameters.AddWithValue("@flimit", limit);
                cmd.Parameters.AddWithValue("@fcreddays", creddays);
                cmd.Parameters.AddWithValue("@fprodid", prodid);
                cmd.Parameters.AddWithValue("@ffirstrowflag", firstrowflag);
                cmd.Parameters.AddWithValue("@fprodtype", prodtype);
                cmd.Parameters.AddWithValue("@fprodcategory", prodcategory);
                cmd.Parameters.AddWithValue("@fvaluationmethod", valuationmethod);
                cmd.Parameters.AddWithValue("@fpricebookid", pricebookid);
                cmd.Parameters.AddWithValue("@fcostcenter", costcenter);
                cmd.Parameters.AddWithValue("@fwarehouse", warehouse);
                cmd.Parameters.AddWithValue("@fpaymentterms", paymentterms);
                cmd.Parameters.AddWithValue("@fcounter", counter);
                cmd.Parameters.AddWithValue("@fbrand", brand);
                cmd.Parameters.AddWithValue("@fagent", agent);
                cmd.Parameters.AddWithValue("@fprodloc", prodloc);
                cmd.Parameters.AddWithValue("@fsalesman", salesman);
                cmd.Parameters.AddWithValue("@fmedicalcategory", medicalcategory);
                cmd.Parameters.AddWithValue("@fschedule", schedule);
                cmd.Parameters.AddWithValue("@fpharmacology", pharmacology);
                cmd.Parameters.AddWithValue("@fformulation", formulation);
                cmd.Parameters.AddWithValue("@fmanufacturer", manufacturer);
                cmd.Parameters.AddWithValue("@ftag0", tag0);
                cmd.Parameters.AddWithValue("@ftag1", tag1);
                cmd.Parameters.AddWithValue("@ftag2", tag2);
                cmd.Parameters.AddWithValue("@ftag3", tag3);
                cmd.Parameters.AddWithValue("@ftag4", tag4);
                cmd.Parameters.AddWithValue("@ftag5", tag5);
                cmd.Parameters.AddWithValue("@ftag6", tag6);
                cmd.Parameters.AddWithValue("@ftag7", tag7);
                cmd.Parameters.AddWithValue("@ftag8", tag8);
                cmd.Parameters.AddWithValue("@ftag9", tag9);
                cmd.Parameters.AddWithValue("@ftag10", tag10);
                cmd.Parameters.AddWithValue("@flink", link);
                cmd.Parameters.AddWithValue("@flink1", link2);
                cmd.Parameters.AddWithValue("@flink2", link3);
                cmd.Parameters.AddWithValue("@flink3", link3);
                cmd.Parameters.AddWithValue("@flink4", link4);
                cmd.Parameters.AddWithValue("@flink5", link5);
                cmd.Parameters.AddWithValue("@flink6", link6);
                cmd.Parameters.AddWithValue("@flink7", link7);
                cmd.Parameters.AddWithValue("@flink8", link8);
                cmd.Parameters.AddWithValue("@flink9", link9);
                cmd.Parameters.AddWithValue("@fbilloff", billoff);
                cmd.Parameters.AddWithValue("@ffinupdate", finupdate);
                cmd.Parameters.AddWithValue("@finvupdate", invupdate);
                cmd.Parameters.AddWithValue("@fsuspendflg", suspendflg);
                cmd.Parameters.AddWithValue("@fschemeid", schemeid);
                cmd.Parameters.AddWithValue("@fserialnoid", serialnoid);
                cmd.Parameters.AddWithValue("@freservid", reservid);
                cmd.Parameters.AddWithValue("@freservflag", reservflag);
                cmd.Parameters.AddWithValue("@fexchangrate", exchangrate);
                cmd.Parameters.AddWithValue("@fmakerecipt", makerecipt);
                cmd.Parameters.AddWithValue("@faddition1", addition1);
                cmd.Parameters.AddWithValue("@faddition2", addition2);
                cmd.Parameters.AddWithValue("@faddition3", addition3);
                cmd.Parameters.AddWithValue("@faddition4", addition4);
                cmd.Parameters.AddWithValue("@faddition5", addition5);
                cmd.Parameters.AddWithValue("@faddition6", addition6);
                cmd.Parameters.AddWithValue("@faddition7", addition7);
                cmd.Parameters.AddWithValue("@faddition8", addition8);
                cmd.Parameters.AddWithValue("@faddition9", addition9);
                cmd.Parameters.AddWithValue("@faddition10", addition10);
                cmd.Parameters.AddWithValue("@faddition11", addition11);
                cmd.Parameters.AddWithValue("@faddition12", addition12);
                cmd.Parameters.AddWithValue("@faddition13", addition13);
                cmd.Parameters.AddWithValue("@faddition14", addition14);
                cmd.Parameters.AddWithValue("@faddition15", addition15);
                cmd.Parameters.AddWithValue("@ftax", tax);
                cmd.Parameters.AddWithValue("@funit", unit);
                cmd.Parameters.AddWithValue("@fconv", conv);
                cmd.Parameters.AddWithValue("@fbaseunit", baseunit);
                cmd.Parameters.AddWithValue("@fqty", qty);
                cmd.Parameters.AddWithValue("@fqty2", qty2);
                cmd.Parameters.AddWithValue("@fpostqty", postqty);
                cmd.Parameters.AddWithValue("@ffreeQty", freeQty);
                cmd.Parameters.AddWithValue("@fmrp", mrp);
                cmd.Parameters.AddWithValue("@fisinclusivetax", isinclusivetax);
                cmd.Parameters.AddWithValue("@frate", rate);
                cmd.Parameters.AddWithValue("@fgross", gross);
                cmd.Parameters.AddWithValue("@fcustomid", customid);
                cmd.Parameters.AddWithValue("@fscreenid", screenid);
                cmd.Parameters.AddWithValue("@fcustombid", custombid);
                cmd.Parameters.AddWithValue("@fbatchid", batchid);
                cmd.Parameters.AddWithValue("@fhid", hid);
                cmd.Parameters.AddWithValue("@feid", eid);
                cmd.Parameters.AddWithValue("@fcreatedate", createdate);
                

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


      public bool Deletefl_data(String fvoucherno, DataGridView dgv_data)
      {

          try
          {
              con = connget.Getcompanyconnection();
              SqlCommand cmd = new SqlCommand("delete from fl_data where fvoucherno=@fvoucherno", con);
              cmd.Connection = con;
              cmd.CommandType = CommandType.StoredProcedure;
              cmd.CommandText = "[dbo].[Deletefl_data]";

              cmd.Parameters.AddWithValue("fvoucherno", fvoucherno);

              cmd.Parameters.Add("@masterid", SqlDbType.VarChar, 50);
              cmd.Parameters["@masterid"].Direction = ParameterDirection.Output;
              cmd.ExecuteNonQuery();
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

    }
}
