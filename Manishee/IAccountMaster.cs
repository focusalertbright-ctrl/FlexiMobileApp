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
    interface IAccountMaster
    {
        int SaveAccMaster(int fmasid, int seqid, String fname, String fcode, int fgrpid, String fprintname, String fmobile, String altermobile, String femail, String fdob, String fanniversary, String faddress, int farea, String fpincode, int fcity, int fstate, int fcountry, String fgstin, String fpan, int ftypeoftaxpayer, int fbusinesstype, int froyalyscheme, String freffername, String frefermobileno, int fcustomersource, Double fcreditdays, Double fcreditlimit, String fdontapplyscheme, int faccountype, int fgtype, int fisgrp, int fpayterms,int fuser,int fstatus,String fcreationdate,String fcreationtime,String flasteditdate,String flastedittime,String fcustom1,String fcustom2,String fcustom3,String fcustom4,String fcustom5,String fcustom6,String fcustom7,String fcustom8,String fcustom9,int fcustom10,int fcustom11,int fcustom12);
        
        void  LoadTreeNil(TreeView tree);

        void PopulateTreeViewNil(int parentId, TreeNode parentNode, TreeView tree_accounts);

       

        

        String GetSettings();
        int GetAccountDescriptionSearchNildontuse(String Storeproc);
        String CheckDuplicateNil(String name, int mid,String Storeproc);

        String CheckDuplicateCodeNil(String code, int mid,String Storeproc);

        int DontrefreshprintnameNil(String table);

        void HideColumnForGroup(ComboBox taxpayer, ComboBox businesstype, TextBox address, TextBox gstin, TextBox pan, ComboBox city, ComboBox state, ComboBox country, TextBox pin, TextBox extn, TextBox phone, TextBox cc, TextBox mobile, TextBox email, TextBox limit, ComboBox payterms, TextBox creddays,String addtype);
           
               
        int GetAccountType1(String mid);

        int InsertAccount(int seqid, String name, String code, String grpid, String printdesc, String cc, String mobile, String extn, String phone, String email, DateTime dob, DateTime anniv, String address, String area, String pin, String city, String state, String country, String gstin, String pan, String Taxpayer, String btype, String shipto, String refname, String refmobile, String custsource, int creddays, Double limit, String tamilname, String acctype, String gtype, int isgrp, String payterms, String costcenter, int defacc, String fcust1, String fcust2, String fcust3, String fcust4, String fcust5, String fcust6, String fcust7, String fcust8, String fcust9, String fcust10, int user, int status, byte[] img1, byte[] img2, byte[] img3, byte[] img4, byte[] img5);

                     
           
        //bool DeleteAccount(int mid);

        //bool DeleteAccountGroup(String mid);

        bool DeleteAccount(int mid, String table, String customtable, String headertable, String attachtable);

        bool DeleteAccountGroup(String mid, String table, String customtable, String headertable, String attachtable);

        

        

       // bool UpdateAccountsSequenceForMove(int seqno, String fmid, int lastseq);

      //  bool UpdateAccountsSequenceForMoveUpdate(int seqno, String fmid);

        
        


        

        

        bool GetAccountFields(int fmid, TextBox masid, TextBox seqid, TextBox name, TextBox code, ComboBox grpid, TextBox printname, TextBox countrycode, TextBox mob, TextBox extnn, TextBox phone, TextBox email, DateTimePicker dob, DateTimePicker anniv, TextBox address, TextBox area, TextBox pin, ComboBox city, ComboBox state, ComboBox country, TextBox gstin, TextBox pan, ComboBox taxpayer, ComboBox businesstype, ComboBox shipto, TextBox refername, TextBox referphone, TextBox custsource, TextBox credays, TextBox limit, TextBox tamilname, ComboBox acctype, ComboBox payterms, ComboBox costcenter, TextBox defacc, CheckBox active, Label createdon, Label editedon, Label userinfo);

        

        int LoadMasterTestt(DataGridView dgv);

        

        bool SaveZero();

        

        


        bool UpdateCustomerMaster(int masid, int seqid, String name, String code, int grpid, String printdesc, String cc, String mobile, String extn, String phone, String email, DateTime dob, DateTime anniv, String address, int area, String pin, int city, int state, int country, String gstin, String pan, int taxpayer, int businesstype, int shipto, String refername, String refphone, int custsource, int creditdays, Double limit, String tamilname, int accounttype, int grpacctype, int isgrp, int payterms, int costcenter, int defacc, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, String fcustom10, byte[] imag1, byte[] imag2, byte[] imag3, byte[] imag4, byte[] imag5, int user, int status);
        
        
       
    }

    class AccountMasterClass:IAccountMaster
    {
        
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable(); 
        public SqlCommand cmd;

        String chkconnstr = "";

      //  ICommonFunctions icomon = new CommonFunctionClass();

        public int SaveAccMaster(int fmasid, int seqid, String fname, String fcode, int fgrpid, String fprintname, String fmobile, String altermobile, String femail, String fdob, String fanniversary, String faddress, int farea, String fpincode, int fcity, int fstate, int fcountry, String fgstin, String fpan, int ftypeoftaxpayer, int fbusinesstype, int froyalyscheme, String freffername, String frefermobileno, int fcustomersource, Double fcreditdays, Double fcreditlimit, String fdontapplyscheme, int faccountype, int fgtype, int fisgrp, int fpayterms, int fuser, int fstatus, String fcreationdate, String fcreationtime, String flasteditdate, String flastedittime, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, int fcustom10, int fcustom11, int fcustom12)
        {
            
            return fmasid;
        }

        public void HideColumnForGroup(ComboBox taxpayer, ComboBox businesstype, TextBox address, TextBox gstin, TextBox pan, ComboBox city, ComboBox state, ComboBox country, TextBox pin, TextBox extn, TextBox phone, TextBox cc, TextBox mobile, TextBox email, TextBox limit, ComboBox payterms, TextBox creddays,String addtype)
        {

            try
            {

                if ((addtype == "1"))
                {

                    taxpayer.Enabled = true;
                    businesstype.Enabled = true;
                    address.Enabled = true;
                    gstin.Enabled = true;
                    pan.Enabled = true;
                    city.Enabled = true;
                    state.Enabled = true;
                    country.Enabled = true;
                    pin.Enabled = true;
                    extn.Enabled = true;
                    phone.Enabled = true;
                    cc.Enabled = true;
                    mobile.Enabled = true;
                    email.Enabled = true;
                    limit.Enabled = true;
                    payterms.Enabled = true;
                    creddays.Enabled = true;
                }

                else
                {
                    taxpayer.Enabled = false;
                    businesstype.Enabled = false;
                    address.Enabled = false;
                    gstin.Enabled = false;
                    pan.Enabled = false;
                    city.Enabled = false;
                    state.Enabled = false;
                    country.Enabled = false;
                    pin.Enabled = false;
                    extn.Enabled = false;
                    phone.Enabled = false;
                    cc.Enabled = false;
                    mobile.Enabled = false;
                    email.Enabled = false;
                    limit.Enabled = false;
                    payterms.Enabled = false;
                    creddays.Enabled = false;

                    
                }


            }
            catch { }





        }


        
        public void LoadTreeNil(TreeView tree)
        {
            
          
                String result = "";
                try
                {

                    try
                    {

                        tree.Nodes.Clear();
                    }
                    catch { }

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                    SqlDataAdapter da = new SqlDataAdapter("select * from fl_customermaster where fIsGrp=1 order by fseqid asc", con);

                    da.Fill(_acountsTb);

                  
                    con.Close();
                    
                    
                   
                   
                }

                catch (Exception E)
                {
                    con.Close();

                    

                }


                PopulateTreeViewNil(-1, null,tree);

                tree.ExpandAll();

                _acountsTb.Rows.Clear();

            

                

        }

        public String GetSettings()
        {
            try
        {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetAccountSettings]";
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

       

        

        public bool UpdateCustomerMaster(int masid, int seqid, String name, String code, int grpid, String printdesc, String cc, String mobile, String extn, String phone, String email, DateTime dob, DateTime anniv, String address, int area, String pin, int city, int state, int country, String gstin, String pan, int taxpayer, int businesstype, int shipto, String refername, String refphone, int custsource, int creditdays, Double limit, String tamilname, int accounttype, int grpacctype, int isgrp, int payterms, int costcenter, int defacc, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, String fcustom10, byte[] imag1, byte[] imag2, byte[] imag3, byte[] imag4, byte[] imag5,int user, int status)
        {



            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdateCustomerMasterdetails]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fprintname", printdesc);
                cmd.Parameters.AddWithValue("@fcountrycode", cc);
                cmd.Parameters.AddWithValue("@fmobile", mobile);
                cmd.Parameters.AddWithValue("@fextn", extn);
                cmd.Parameters.AddWithValue("@falterphone", phone);
                cmd.Parameters.AddWithValue("@femail", email);
                cmd.Parameters.AddWithValue("@fdob", dob);
                cmd.Parameters.AddWithValue("@fannivarsary", anniv);
                cmd.Parameters.AddWithValue("@faddress", address);
                cmd.Parameters.AddWithValue("@farea", area);
                cmd.Parameters.AddWithValue("@fpincode", pin);
                cmd.Parameters.AddWithValue("@fcity", city);
             
                cmd.Parameters.AddWithValue("@fstate", state);

                cmd.Parameters.AddWithValue("@fcountry", country);

                cmd.Parameters.AddWithValue("@fgstin", gstin);
                                
                cmd.Parameters.AddWithValue("@fpan", pan);

                cmd.Parameters.AddWithValue("@ftaxpayertype", taxpayer);

                cmd.Parameters.AddWithValue("@fbusinesstype", businesstype);

                cmd.Parameters.AddWithValue("@fshipto", shipto);

                cmd.Parameters.AddWithValue("@freffername", refername);

                cmd.Parameters.AddWithValue("@freffermobileno", refphone);

                cmd.Parameters.AddWithValue("@fcustsource", custsource);

                cmd.Parameters.AddWithValue("@fcreditdays", creditdays);

                cmd.Parameters.AddWithValue("@fcreditlimit", limit);

                cmd.Parameters.AddWithValue("@ftamilname", tamilname);

                cmd.Parameters.AddWithValue("@fAccounType", accounttype);

                cmd.Parameters.AddWithValue("@fGtype", grpacctype);

                cmd.Parameters.AddWithValue("@fIsGrp", isgrp);

                cmd.Parameters.AddWithValue("@fPayTerms", payterms);

                cmd.Parameters.AddWithValue("@fcostcenter", costcenter);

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

      

        

              
        public int DontrefreshprintnameNil(String table)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select DontrefreshDescAccMaster from " + table + " where fmasterid=0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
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

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }


        public int GetAccountType1(String  mid)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fAccounType from fl_customermaster where fmasterid="+ mid +"", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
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

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }

        



        public int GetAccountDescriptionSearchNildontuse(String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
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

        public String CheckDuplicateNil(String name, int mid,String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", name);
                cmd.Parameters.AddWithValue("@fmid", mid);

                cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (string)cmd.Parameters["@Status"].Value;



                con.Close();

                return result;

            }

            catch (Exception E)
            {
                con.Close();

                return "Y";

            }


        }

        public String CheckDuplicateCodeNil(String code, int mid,String Storeproc)
        {

            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[CustomermasterExistsCode]";
                cmd.Parameters.AddWithValue("@master", code);
                cmd.Parameters.AddWithValue("@fmid", mid);

                cmd.Parameters.Add("@Status", SqlDbType.Char, 1);
                cmd.Parameters["@Status"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                String result = (string)cmd.Parameters["@Status"].Value;



                con.Close();

                return result;
            }
            catch (Exception E)
            {
                con.Close();

                return "Y";

            }
        }


        public void PopulateTreeViewNil(int parentId, TreeNode parentNode,TreeView tree_accounts)
        {

            try
            {


                TreeNode childNode;
                String isgrp = "";

                foreach (DataRow dr in _acountsTb.Select("fgrpid=" + parentId))
                {
                    TreeNode t = new TreeNode();
                    t.Text = dr["fname"].ToString();
                    t.Name = dr["fmasterid"].ToString();
                    t.Tag = _acountsTb.Rows.IndexOf(dr);
                    isgrp = dr["fIsGrp"].ToString();
                    if (parentNode == null)
                    {
                        tree_accounts.Nodes.Add(t);
                        childNode = t;

                        if (isgrp == "1")
                        {
                            t.ImageIndex = 0;
                            t.SelectedImageIndex = 0;
                        }

                    }
                    else
                    {
                        parentNode.Nodes.Add(t);
                        childNode = t;
                        if (isgrp == "1")
                        {
                            t.ImageIndex = 0;
                            t.SelectedImageIndex = 0;
                        }

                    }
                    PopulateTreeViewNil(Convert.ToInt32(dr["fmasterid"].ToString()), childNode, tree_accounts);
                }

            }
            catch { }
        }

        


        

       
        


        //public bool UpdateAccountsSequenceForMove(int seqno, String fmid,int lastseq)
        //{

        //    String sqlqry = "";

        //    try
        //    {
        //        con = connget.Getcompanyconnection();

        //        //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

        //        sqlqry = ";WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM fl_customermaster where fseqid >" + seqno + " and " + fmid + ") UPDATE seq SET fseqid = " + lastseq + "+row_num;";

        //        // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

        //        SqlCommand cmd = new SqlCommand(sqlqry, con);


        //        cmd.ExecuteNonQuery();


        //        con.Close();

        //        return true;


        //    }

        //    catch (Exception E)
        //    {
        //        con.Close();

        //        MessageBox.Show("" + E);

        //        return false;

        //    }
        //}

        




       


        
        

        //public bool DeleteAccount(int mid)
        //{

        //    String sqlqry = "";

           
        //    try
        //    {
        //        con = connget.Getcompanyconnection();

        //        //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

        //        sqlqry = "delete from fl_customermaster where fmasterid=" + mid + " delete from fl_customermastercustom where fcustomid=" + mid + " delete from fl_customerheader where fheaderid=" + mid + " delete from fl_customermasterAttach where fattid=" + mid + "";

        //        // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

        //        SqlCommand cmd = new SqlCommand(sqlqry, con);


        //        cmd.ExecuteNonQuery();


        //        con.Close();

        //        return true;


        //    }

        //    catch (Exception E)
        //    {
        //        con.Close();

        //      //  MessageBox.Show("" + E);

        //        return false;

        //    }
        //}

        public bool DeleteAccount(int mid, String table, String customtable, String headertable, String attachtable)
        {

            String sqlqry = "";


            try
            {
                con = connget.Getcompanyconnection();

                //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

                sqlqry = "delete from " + table + " where fmasterid=" + mid + " delete from " + customtable + " where fcustomid=" + mid + " delete from " + headertable + " where fheaderid=" + mid + " delete from " + attachtable + " where fattid=" + mid + "";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                //  MessageBox.Show("" + E);

                return false;

            }
        }

        //public bool DeleteAccountGroup(String mid)
        //{

        //    String sqlqry = "";


        //    try
        //    {
        //        con = connget.Getcompanyconnection();

        //        //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

        //        sqlqry = "delete from fl_customermaster where fmasterid in (" + mid + ") delete from fl_customermastercustom where fcustomid in (" + mid + ") delete from fl_customerheader where fheaderid in (" + mid + ") delete from fl_customermasterAttach where fattid in (" + mid + ")";

        //        // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

        //        SqlCommand cmd = new SqlCommand(sqlqry, con);


        //        cmd.ExecuteNonQuery();


        //        con.Close();

        //        return true;


        //    }

        //    catch (Exception E)
        //    {
        //        con.Close();

        //        //  MessageBox.Show("" + E);

        //        return false;

        //    }
        //}

        public bool DeleteAccountGroup(String mid, String table, String customtable, String headertable, String attachtable)
        {

            String sqlqry = "";


            try
            {
                con = connget.Getcompanyconnection();

                //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

                sqlqry = "delete from " + table + " where fmasterid in (" + mid + ") delete from " + customtable + " where fcustomid in (" + mid + ") delete from " + headertable + " where fheaderid in (" + mid + ") delete from " + attachtable + " where fattid in (" + mid + ")";

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                //  MessageBox.Show("" + E);

                return false;

            }
        }

        //public bool UpdateAccountsSequenceForMoveUpdate(int seqno, String fmid)
        //{

        //    String sqlqry = "";

        //    try
        //    {
        //        con = connget.Getcompanyconnection();

        //        //  sqlqry = "ALTER TABLE fl_customermastercustom ALTER COLUMN " + colname + " " + dtype + ";";

        //        sqlqry = ";WITH seq AS (SELECT *, ROW_NUMBER() OVER(ORDER BY fseqid) row_num FROM fl_customermaster where " + fmid + ") UPDATE seq SET fseqid = " + seqno + "+row_num;";

        //        // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

        //        SqlCommand cmd = new SqlCommand(sqlqry, con);


        //        cmd.ExecuteNonQuery();


        //        con.Close();

        //        return true;


        //    }

        //    catch (Exception E)
        //    {
        //        con.Close();

        //        MessageBox.Show("" + E);

        //        return false;

        //    }
        //}

       
       

        public int InsertAccount(int seqid, String name, String code, String grpid, String printdesc,String cc, String mobile,String extn, String phone, String email, DateTime dob, DateTime anniv, String address, String  area, String pin, String city, String state, String country, String gstin, String pan, String Taxpayer, String btype, String shipto, String refname, String refmobile, String custsource, int creddays, Double limit, String tamilname, String acctype, String gtype, int isgrp, String payterms, String costcenter, int defacc, String fcust1, String fcust2, String fcust3, String fcust4, String fcust5, String fcust6, String fcust7, String fcust8, String fcust9, String fcust10,int user,int status,byte[] img1,byte[] img2,byte[] img3,byte[] img4,byte[] img5)
        {

            int id = 0;

            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertCustomermaster]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fseqid", seqid);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fcode", code);
                cmd.Parameters.AddWithValue("@fgrpid", grpid);
                cmd.Parameters.AddWithValue("@fprintname", printdesc);
                cmd.Parameters.AddWithValue("@fcountrycode", cc);
                cmd.Parameters.AddWithValue("@fmobile", mobile);
                cmd.Parameters.AddWithValue("@fextn", extn);
                cmd.Parameters.AddWithValue("@falterphone", phone );
                cmd.Parameters.AddWithValue("@femail", email);
                cmd.Parameters.AddWithValue("@fdob", dob);

                cmd.Parameters.AddWithValue("@fannivarsary",anniv );
                cmd.Parameters.AddWithValue("@faddress", address );
                cmd.Parameters.AddWithValue("@farea", area);
                cmd.Parameters.AddWithValue("@fpincode", pin);
                cmd.Parameters.AddWithValue("@fcity", city);
                cmd.Parameters.AddWithValue("@fstate", state);
                cmd.Parameters.AddWithValue("@fcountry", country);
                cmd.Parameters.AddWithValue("@fGSTIN", gstin);
                cmd.Parameters.AddWithValue("@fpan", pan);
                cmd.Parameters.AddWithValue("@ftypeoftexpayer", Taxpayer);
                cmd.Parameters.AddWithValue("@fbusinesstype", btype);
                cmd.Parameters.AddWithValue("@fshipto", shipto);
                cmd.Parameters.AddWithValue("@freffername", refname);
                cmd.Parameters.AddWithValue("@freffernamemobileno", refmobile);
                cmd.Parameters.AddWithValue("@fcustomersource", custsource);
                cmd.Parameters.AddWithValue("@fcreditdays", creddays);
                cmd.Parameters.AddWithValue("@fcreditlimit", limit);
                cmd.Parameters.AddWithValue("@ftamilname", tamilname);
                cmd.Parameters.AddWithValue("@fAccounType", acctype);
                cmd.Parameters.AddWithValue("@fGtype", gtype);
                cmd.Parameters.AddWithValue("@fIsGrp", isgrp);
                cmd.Parameters.AddWithValue("@fPayTerms", payterms);
                cmd.Parameters.AddWithValue("@fcostcenter", costcenter);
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
                else {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    
                
                }
                    ;

                return 0;

            }

            

        }

        public bool GetAccountFields(int fmid, TextBox masid, TextBox seqid, TextBox name, TextBox code, ComboBox grpid, TextBox printname, TextBox countrycode, TextBox mob, TextBox extnn, TextBox phone, TextBox email, DateTimePicker dob, DateTimePicker anniv, TextBox address, TextBox area, TextBox pin, ComboBox city, ComboBox state, ComboBox country, TextBox gstin, TextBox pan, ComboBox taxpayer, ComboBox businesstype, ComboBox shipto, TextBox refername, TextBox referphone, TextBox custsource, TextBox credays, TextBox limit, TextBox tamilname, ComboBox acctype, ComboBox payterms, ComboBox costcenter, TextBox defacc, CheckBox active,Label createdon,Label editedon,Label userinfo)
        {

            ICommonFunctions icomon = new CommonFunctionClass();

            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetCustomerMasterFields]";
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

                cmd.Parameters.Add("@fcountrycode", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcountrycode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmobile", SqlDbType.VarChar, 100);
                cmd.Parameters["@fmobile"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextn", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextn"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@falterphone", SqlDbType.VarChar, 100);
                cmd.Parameters["@falterphone"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@femail", SqlDbType.VarChar, 500);
                cmd.Parameters["@femail"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fdob", SqlDbType.Date);
                cmd.Parameters["@fdob"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fannivarsary", SqlDbType.Date);
                cmd.Parameters["@fannivarsary"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddress", SqlDbType.VarChar, 2000);
                cmd.Parameters["@faddress"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@farea", SqlDbType.Int);
                cmd.Parameters["@farea"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpincode", SqlDbType.VarChar, 50);
                cmd.Parameters["@fpincode"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcity", SqlDbType.Int);
                cmd.Parameters["@fcity"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fstate", SqlDbType.Int);
                cmd.Parameters["@fstate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcountry", SqlDbType.Int);
                cmd.Parameters["@fcountry"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fgstin", SqlDbType.VarChar, 50);
                cmd.Parameters["@fgstin"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fpan", SqlDbType.VarChar, 50);
                cmd.Parameters["@fpan"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftypeoftexpayer", SqlDbType.Int);
                cmd.Parameters["@ftypeoftexpayer"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fbusinesstype", SqlDbType.Int);
                cmd.Parameters["@fbusinesstype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fshipto", SqlDbType.Int);
                cmd.Parameters["@fshipto"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@freffername", SqlDbType.VarChar, 50);
                cmd.Parameters["@freffername"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@freffernamemobileno", SqlDbType.VarChar, 50);
                cmd.Parameters["@freffernamemobileno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustomersource", SqlDbType.Int);
                cmd.Parameters["@fcustomersource"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditdays", SqlDbType.Float);
                cmd.Parameters["@fcreditdays"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditlimit", SqlDbType.Float);
                cmd.Parameters["@fcreditlimit"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftamilname", SqlDbType.VarChar, 100);
                cmd.Parameters["@ftamilname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fAccounType", SqlDbType.Int);
                cmd.Parameters["@fAccounType"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fGtype", SqlDbType.Int);
                cmd.Parameters["@fGtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fIsGrp", SqlDbType.Int);
                cmd.Parameters["@fIsGrp"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fPayTerms", SqlDbType.Int);
                cmd.Parameters["@fPayTerms"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenter", SqlDbType.Int);
                cmd.Parameters["@fcostcenter"].Direction = ParameterDirection.Output;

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
                String fcountrycode = (string)cmd.Parameters["@fcountrycode"].Value;
                countrycode.Text = fcountrycode;
                String fmobile = (string)cmd.Parameters["@fmobile"].Value;
                mob.Text = fmobile;
                String fextn = (string)cmd.Parameters["@fextn"].Value;
                extnn.Text = fextn;
                String falterphone = (string)cmd.Parameters["@falterphone"].Value;
                phone.Text = falterphone;
                String femail = (string)cmd.Parameters["@femail"].Value;
                email.Text = femail;
                DateTime fdob = (DateTime)cmd.Parameters["@fdob"].Value;
                dob.Value = fdob;
                DateTime fannivarsary = (DateTime)cmd.Parameters["@fannivarsary"].Value;
                anniv.Value = fannivarsary;
                String faddress = (string)cmd.Parameters["@faddress"].Value;
                address.Text = faddress;
                int farea = (int)cmd.Parameters["@farea"].Value;
                area.Text = farea.ToString();
                String fpincode = (string)cmd.Parameters["@fpincode"].Value;
                pin.Text = fpincode;
                int fcity = (int)cmd.Parameters["@fcity"].Value;
                city.SelectedValue = fcity.ToString();
                int fstate = (int)cmd.Parameters["@fstate"].Value;
                state.SelectedValue = fstate.ToString();
                int fcountry = (int)cmd.Parameters["@fcountry"].Value;
                country.SelectedValue = fcountry.ToString();
                String fgstin = (string)cmd.Parameters["@fgstin"].Value;
                gstin.Text = fgstin;
                String fpan = (string)cmd.Parameters["@fpan"].Value;
                pan.Text = fpan;
                int ftypeoftexpayer = (int)cmd.Parameters["@ftypeoftexpayer"].Value;
                taxpayer.SelectedValue = ftypeoftexpayer.ToString();
                int fbusinesstype = (int)cmd.Parameters["@fbusinesstype"].Value;
                businesstype.SelectedValue = fbusinesstype.ToString();
                int fshipto = (int)cmd.Parameters["@fshipto"].Value;
                shipto.SelectedValue = fshipto.ToString();
                String freffername = (string)cmd.Parameters["@freffername"].Value;
                refername.Text = freffername;
                String freffernamemobileno = (string)cmd.Parameters["@freffernamemobileno"].Value;
                referphone.Text = freffernamemobileno;
                int fcustomersource = (int)cmd.Parameters["@fcustomersource"].Value;
                custsource.Text = fcustomersource.ToString();
                Double fcreditdays = (Double)cmd.Parameters["@fcreditdays"].Value;

                if (fcreditdays != 0)
                {
                    credays.Text = fcreditdays.ToString();
                }
                Double fcreditlimit = (Double)cmd.Parameters["@fcreditlimit"].Value;
                icomon.GetDecimal(fcreditlimit.ToString(), limit, 1);

                
                //  limit.Leave += delegate { cls.GetDecimal(fcreditlimit.ToString(), limit, 1); };
                 

                String ftamilname = (string)cmd.Parameters["@ftamilname"].Value;
                tamilname.Text = ftamilname;
                int fAccounType = (int)cmd.Parameters["@fAccounType"].Value;
                acctype.SelectedValue = fAccounType.ToString();
                int fGtype = (int)cmd.Parameters["@fGtype"].Value;
                int fIsGrp = (int)cmd.Parameters["@fIsGrp"].Value;
                int fPayTerms = (int)cmd.Parameters["@fPayTerms"].Value;
                payterms.SelectedValue = fPayTerms.ToString();
                int fcostcenter = (int)cmd.Parameters["@fcostcenter"].Value;
                costcenter.SelectedValue = fcostcenter.ToString();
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

                createdon.Text = "Created On : " + fcreationtime +"";
                String flasteditdt = (String)cmd.Parameters["@flasteditdt"].Value;
                String flastedittime = (String)cmd.Parameters["@flastedittime"].Value;
                editedon.Text = "Modified On : "+flastedittime.ToString()+"";

                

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

        

        public int LoadMasterTestt(DataGridView dgv)
        {

            {
                String result = "";
                try
                {
                    List<flview_accountmaster> master;

                  //  con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                 //   String sql = "select Name,Code,Type,(select fname from fl_customermaster where fmasterid=Grpid) as Group,Status,CreatedOn,Seqid,mid,grpid,GrpChk,AccType from flview_accountmaster where mid<>0 and grpid=-1 order by seqid";

                 //   SqlDataAdapter da = new SqlDataAdapter("select Name,Code,Type,(select fname from fl_customermaster where fmasterid=Grpid) as AccountGroup,Status,CreatedOn,Seqid,mid,grpid,GrpChk,AccType,DefAcc from flview_accountmaster where mid<>0 and grpid=-1 order by seqid", con);

                //    DataTable dt = new DataTable();

                 //   da.Fill(dt);


               //     dgv.DataSource = dt;

                    chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
                    ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);

                    var cm = from cu in manisheedb.GetTable<flview_accountmaster>()
                             where cu.mid!=0 && cu.Grpid ==-1 orderby cu.seqid
                             
                             select new
                             {
                               cu.Name,
                               cu.Code,
                               cu.Type,
                               cu.AccountGroup,
                               cu.Status ,
                               cu.CreatedOn ,
                               cu.seqid ,
                               cu.mid ,
                               cu.Grpid ,
                               cu.GrpChk ,
                               cu.AccType ,
                               cu.DefAcc 



                             };

                    dgv.DataSource = cm;

                    int cnt = dgv.Rows.Count;

                  //  con.Close();

                    DataGridViewCheckBoxColumn dgvCmb = new DataGridViewCheckBoxColumn();
                    dgvCmb.ValueType = typeof(bool);
                    dgvCmb.Name = "Sel";
                    dgvCmb.HeaderText = "Select";
                    dgv.Columns.Add(dgvCmb);


                    try
                    {
                        dgv.Columns["Sel"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    }
                    catch { }



                    return cnt;
                }

                catch (Exception E)
                {
                   // con.Close();

                    return 0;

                }

            }
        }
        

        public int LoadMasterGroupoldd(DataGridView dgv, String grpid)
        {

            {
                String result = "";
                try
                {

                    List<flview_accountmaster> master;

               //     con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                 //   SqlDataAdapter da = new SqlDataAdapter("select Name,Code,Type,(select fname from fl_customermaster where fmasterid=Grpid) as AccountGroup,Status,CreatedOn,Seqid,mid,grpid,GrpChk,AccType,DefAcc from flview_accountmaster where mid<>0 and grpid=" + grpid + " order by seqid", con);

                 //   DataTable dt = new DataTable();

                //    da.Fill(dt);

                //    dgv.DataSource = dt;

                    chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
                    ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);

                    var cm = from cu in manisheedb.GetTable<flview_accountmaster>()
                             where cu.mid != 0 && cu.Grpid == Int32.Parse (grpid) orderby cu.seqid

                             select new
                             {
                                 cu.Name,
                                 cu.Code,
                                 cu.Type,
                                 cu.AccountGroup,
                                 cu.Status,
                                 cu.CreatedOn,
                                 cu.seqid,
                                 cu.mid,
                                 cu.Grpid,
                                 cu.GrpChk,
                                 cu.AccType,
                                 cu.DefAcc



                             };

                    dgv.DataSource = cm;


                    int cnt = dgv.Rows.Count;

                //    con.Close();


                    return cnt;
                }

                catch (Exception E)
                {
                    con.Close();

                    return 0;

                }

            }
        }
        
        public bool SaveZero()
        {

            {
                String result = "";
                try
                {

                    con = connget.Getcompanyconnection();

                    // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                    SqlCommand cmd = new SqlCommand("insert fl_customermaster(fmasterid,fseqid,fname,fcode,fgrpid,fprintname,fcountrycode,fmobile,fextn,falterphone,femail,fdob,fannivarsary,faddress,farea,fpincode,fcity,fstate, fcountry,fGSTIN,fpan,ftypeoftexpayer,fbusinesstype,fshipto,freffername,freffernamemobileno,fcustomersource,fcreditdays,fcreditlimit,ftamilname,fAccountype,fGtype,fIsGrp,fPayTerms,fcostcenter,fheaderid,fcustomid,fdefaultacc,fattid) values (0,0,'','',-1,'','','','','','','','','','','','',0,0,0,'','',0,0,'','',0,0,0,'',-1,-1,0,0,0,0,-1,1,-1)", con);
                    cmd.ExecuteNonQuery();


                    con.Close();

                    return true;
                }

                catch (Exception E)
                {
                    con.Close();

                    return false;

                }

            }
        }

       


    }
}
