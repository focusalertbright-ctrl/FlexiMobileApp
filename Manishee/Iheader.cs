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
    interface Iheader
    {

        //header table 
        //int insertheader(String Version, int Nofitems, int fcurrency, int fuserid, int frole, int authorflag1, int authorflag2, int authorflag3, int vind, String vno, int appr0, int appr1, int appr2, int appr3, int appr4, int appr5, double fgross, double ftaxable, double finvoicetot, int fscreeno, int isprint, int printlayoutno, String Computername, int ffinid, String fcustomerorderno, String fcustomerorderdate);

        //bool updateheader(int masid, String Version, int Nofitems, int fcurrency, int fuserid, int frole, int authorflag1, int authorflag2, int authorflag3, int vind, String vno, int appr0, int appr1, int appr2, int appr3, int appr4, int appr5, double fgross, double ftaxable, double finvoicetot, int fscreeno, int isprint, int printlayoutno, String Computername, int ffinid, String fcustomerorderno, DateTime fcustomerorderdate);

        //bool Getheader(int mid, TextBox masid, TextBox Version, TextBox Nofitems, TextBox fcurrency, TextBox fuserid, TextBox frole, TextBox authorflag1, TextBox authorflag2, TextBox authorflag3, TextBox vind, TextBox vno, TextBox appr0, TextBox appr1, TextBox appr2, TextBox appr3, TextBox appr4, TextBox appr5, TextBox fgross, TextBox ftaxable, TextBox finvoicetot, TextBox fscreeno, TextBox isprint, TextBox printlayoutno, TextBox Computername, TextBox ffinid);

       // bool Deletehead(int mid);


        //headerpost table

        //int insertheaderpost(int fval0accts, int fval1accts, int fval2accts, int fval3accts, int fval4accts, int fval5accts, int fval6accts, int fval7accts, int fval8accts, int fval9accts, int fval10accts, int fval11accts, int fval12accts, int fval13accts, int fval14accts, int fval15accts, int fval16accts, int fval17accts, int fval18accts, int fval19accts, int fval20accts, int fval21accts, int fval22accts, int fval23accts, int fval24accts, int fval25accts, int fval26accts, int fval27accts, int fval28accts, int fval29accts, int fval30accts, int fval31accts, int fval32accts, int fval33accts, int fval34accts, int fval35accts, int fval36accts, int fval37accts, int fval38accts, int fval39accts, int fval40accts, int fval41accts, int fval42accts, int fval43accts, int fval44accts, int fval45accts, int fval46accts, int fval47accts, int fval48accts, int fval49accts, int fval50accts, int fval51accts, int fval52accts, int fval53accts, int fval54accts);

        //bool updateheaderpost(int masid, int fval0accts, int fval1accts, int fval2accts, int fval3accts, int fval4accts, int fval5accts, int fval6accts, int fval7accts, int fval8accts, int fval9accts, int fval10accts, int fval11accts, int fval12accts, int fval13accts, int fval14accts, int fval15accts, int fval16accts, int fval17accts, int fval18accts, int fval19accts, int fval20accts, int fval21accts, int fval22accts, int fval23accts, int fval24accts, int fval25accts, int fval26accts, int fval27accts, int fval28accts, int fval29accts, int fval30accts, int fval31accts, int fval32accts, int fval33accts, int fval34accts, int fval35accts, int fval36accts, int fval37accts, int fval38accts, int fval39accts, int fval40accts, int fval41accts, int fval42accts, int fval43accts, int fval44accts, int fval45accts, int fval46accts, int fval47accts, int fval48accts, int fval49accts, int fval50accts, int fval51accts, int fval52accts, int fval53accts, int fval54accts);

       // bool Getheaderpost(int fmid, TextBox masid,TextBox  fval0accts,TextBox  fval1accts,TextBox  fval2accts,TextBox  fval3accts,TextBox  fval4accts,TextBox  fval5accts,TextBox  fval6accts,TextBox  fval7accts,TextBox  fval8accts,TextBox  fval9accts,TextBox  fval10accts,TextBox  fval11accts,TextBox  fval12accts,TextBox  fval13accts,TextBox  fval14accts,TextBox  fval15accts,TextBox  fval16accts,TextBox  fval17accts,TextBox  fval18accts,TextBox  fval19accts,TextBox  fval20accts,TextBox  fval21accts,TextBox  fval22accts,TextBox  fval23accts,TextBox  fval24accts,TextBox  fval25accts,TextBox  fval26accts,TextBox  fval27accts,TextBox  fval28accts,TextBox  fval29accts,TextBox  fval30accts,TextBox  fval31accts,TextBox  fval32accts,TextBox  fval33accts,TextBox  fval34accts,TextBox  fval35accts,TextBox  fval36accts,TextBox  fval37accts,TextBox  fval38accts,TextBox  fval39accts,TextBox  fval40accts,TextBox  fval41accts,TextBox  fval42accts,TextBox  fval43accts,TextBox  fval44accts,TextBox  fval45accts,TextBox  fval46accts,TextBox  fval47accts,TextBox  fval48accts, TextBox  fval49accts,TextBox  fval50accts,TextBox  fval51accts,TextBox  fval52accts,TextBox  fval53accts,TextBox  fval54accts);

        //bool Deleteheadpost(int mid);

        //extrabody table

        int insertextrabody(int feid, string fextra1, String fextra2, String fextra3, String fextra4, String fextra5, String fextra6, String fextra7, String fextra8, String fextra9, String fextra10, String fextra11, String fextra12, String fextra13, String fextra14, String fextra15);

        bool updateextrabody(int masid, string fextra1, String fextra2, String fextra3, String fextra4, String fextra5, String fextra6, String fextra7, String fextra8, String fextra9, String fextra10, String fextra11, String fextra12, String fextra13, String fextra14, String fextra15);

        bool Getextrabody(int fmid, TextBox masid, TextBox fextra1, TextBox fextra2, TextBox fextra3, TextBox fextra4, TextBox fextra5, TextBox fextra6, TextBox fextra7, TextBox fextra8, TextBox fextra9, TextBox fextra10, TextBox fextra11, TextBox fextra12, TextBox fextra13, TextBox fextra14, TextBox fextra15);

        bool Deleteextrabody(int mid);

        //screenfooter table

        //bool InsertCommonInsert(int id, String table, String colidname, String colname, String values);

        bool InsertScreenData(int id, String table, String colidname, String colname, String values);

        int insertscreenfooter(double fscreenper0, double fscreenvalue0, int fscreenAccpost0, double fscreenper1, double fscreenvalue1, int fscreenAccpost1, double fscreenper2, double fscreenvalue2, int fscreenAccpost2, double fscreenper3, double fscreenvalue3, int fscreenAccpost3, double fscreenper4, double fscreenvalue4, int fscreenAccpost4, double fscreenper5, double fscreenvalue5, int fscreenAccpost5, double fscreenper6, double fscreenvalue6, int fscreenAccpost6, double fscreenper7, double fscreenvalue7, int fscreenAccpost7, double fscreenper8, double fscreenvalue8, int fscreenAccpost8, double fscreenper9, double fscreenvalue9, int fscreenAccpost9, double fscreenper10, double fscreenvalue10, int fscreenAccpost10, double fscreenper11, double fscreenvalue11, int fscreenAccpost11, double fscreenper12, double fscreenvalue12, int fscreenAccpost12, double fscreenper13, double fscreenvalue13, int fscreenAccpost13, double fscreenper14, double fscreenvalue14, int fscreenAccpost14, double fscreenper15, double fscreenvalue15, int fscreenAccpost15, double fscreenper16, double fscreenvalue16, int fscreenAccpost16);

        bool updatescreenfooter(int masid, double fscreenper0, double fscreenvalue0, int fscreenAccpost0, double fscreenper1, double fscreenvalue1, int fscreenAccpost1, double fscreenper2, double fscreenvalue2, int fscreenAccpost2, double fscreenper3, double fscreenvalue3, int fscreenAccpost3, double fscreenper4, double fscreenvalue4, int fscreenAccpost4, double fscreenper5, double fscreenvalue5, int fscreenAccpost5, double fscreenper6, double fscreenvalue6, int fscreenAccpost6, double fscreenper7, double fscreenvalue7, int fscreenAccpost7, double fscreenper8, double fscreenvalue8, int fscreenAccpost8, double fscreenper9, double fscreenvalue9, int fscreenAccpost9, double fscreenper10, double fscreenvalue10, int fscreenAccpost10, double fscreenper11, double fscreenvalue11, int fscreenAccpost11, double fscreenper12, double fscreenvalue12, int fscreenAccpost12, double fscreenper13, double fscreenvalue13, int fscreenAccpost13, double fscreenper14, double fscreenvalue14, int fscreenAccpost14, double fscreenper15, double fscreenvalue15, int fscreenAccpost15, double fscreenper16, double fscreenvalue16, int fscreenAccpost16);


        bool Getscreenfooter(int fmid, TextBox masid, TextBox fscreenper0, TextBox fscreenvalue0, TextBox fscreenAccpost0, TextBox fscreenper1, TextBox fscreenvalue1, TextBox fscreenAccpost1, TextBox fscreenper2, TextBox fscreenvalue2, TextBox fscreenAccpost2, TextBox fscreenper3, TextBox fscreenvalue3, TextBox fscreenAccpost3, TextBox fscreenper4, TextBox fscreenvalue4, TextBox fscreenAccpost4, TextBox fscreenper5, TextBox fscreenvalue5, TextBox fscreenAccpost5, TextBox fscreenper6, TextBox fscreenvalue6, TextBox fscreenAccpost6, TextBox fscreenper7, TextBox fscreenvalue7, TextBox fscreenAccpost7, TextBox fscreenper8, TextBox fscreenvalue8, TextBox fscreenAccpost8, TextBox fscreenper9, TextBox fscreenvalue9, TextBox fscreenAccpost9, TextBox fscreenper10, TextBox fscreenvalue10, TextBox fscreenAccpost10, TextBox fscreenper11, TextBox fscreenvalue11, TextBox fscreenAccpost11, TextBox fscreenper12, TextBox fscreenvalue12, TextBox fscreenAccpost12, TextBox fscreenper13, TextBox fscreenvalue13, TextBox fscreenAccpost13, TextBox fscreenper14, TextBox fscreenvalue14, TextBox fscreenAccpost14, TextBox fscreenper15, TextBox fscreenvalue15, TextBox fscreenAccpost15, TextBox fscreenper16, TextBox fscreenvalue16, TextBox fscreenAccpost16);

        bool Deletescreenfooter(int mid);


        //financialyearsetting table


        int insertfinancialyearsetting(String fvno, int fvind,int ffinid, String fprefix, String fsuffix, int billwiseadjustment);

        bool updatefinancialyearsetting(int masid, String fvno, int fvind,int ffinid, String fprefix, String fsuffix, int billwiseadjustment);

        bool Getfinancialyearsetting(TextBox  fmid, TextBox fvno, int  fvind,int  ffinid, TextBox fprefix, TextBox fsuffix, ComboBox billwiseadjustment);

        bool Deletefinancialyearsetting(int mid);

        bool LoadFinancialYear(ComboBox cmb);

        bool LoadVoucherType(ComboBox cmb);

        bool LoadVoucherTypeDGV(DataGridView dgv, DataTable cdt, CheckBox chk);

        DataTable LoadVoucherDetailsForCostcenter(int fvind, int ffinid);

        int insertfinancialyearsetting1(String fvno, int fvind, int ffinid, String fprefix, String fsuffix, int billwiseadjustment, int costcenterid, int costcenterflag);

        bool UpdateFinancialSetting1Flag(int vind, int ffinid);

        //salesinvoicecustom table


        //int insertcustomheader(int fcustomid, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, String fcustom10, String fcustom11, String fcustom12, String fcustom13, String fcustom14, String fcustom15, String fcustom16, String fcustom17, String fcustom18, String fcustom19, String fcustom20, String fcustom21, String fcustom22, String fcustom23, String fcustom24, String fcustom25, String fcustom26, String fcustom27, String fcustom28, String fcustom29, String fcustom30);

        //bool updatesalesinvoicecustom(int masid, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, String fcustom10, String fcustom11, String fcustom12, String fcustom13, String fcustom14, String fcustom15, String fcustom16, String fcustom17, String fcustom18, String fcustom19, String fcustom20, String fcustom21, String fcustom22, String fcustom23, String fcustom24, String fcustom25, String fcustom26, String fcustom27, String fcustom28, String fcustom29, String fcustom30);

        //String Getcustomheader(int fmid);

        //bool Deletesalesinvoicecustom(int mid);


        //insert attach
        //int insertattachheader(int fattid, byte[] fimage1, byte[] fimage2, byte[] fimage3, byte[] fimage4, byte[] fimage5);

        //bool DeleteBid(String table, String colidname, int bid, int vind, String voucherno, int finid, int maxbid);

       // bool InsertIDForColumns(int id);

        

    }


    class HeaderClass : Iheader
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();



        /*public int insertheader(String Version, int Nofitems, int fcurrency, int fuserid, int frole, int authorflag1, int authorflag2, int authorflag3, int vind, String vno, int appr0, int appr1, int appr2, int appr3, int appr4, int appr5, double fgross, double ftaxable, double finvoicetot, int fscreeno, int isprint, int printlayoutno, String Computername, int ffinid, String fcustomerorderno, String fcustomerorderdate)
        {
            int id = 0;

            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Insertheader]";
               // cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@Version", Version);
                cmd.Parameters.AddWithValue("@Nofitems", Nofitems);
                cmd.Parameters.AddWithValue("@fcurrency", fcurrency);
                cmd.Parameters.AddWithValue("@fuserid", fuserid);
                cmd.Parameters.AddWithValue("@frole", frole);
                cmd.Parameters.AddWithValue("@creationdate", currdt);
                cmd.Parameters.AddWithValue("@creationtime", currdt);
                cmd.Parameters.AddWithValue("@lasteditdate", currdt);
                cmd.Parameters.AddWithValue("@lastedittime", currdt);
                cmd.Parameters.AddWithValue("@authorflag1", authorflag1);
                cmd.Parameters.AddWithValue("@authorflag2", authorflag2);
                cmd.Parameters.AddWithValue("@authorflag3", authorflag3);
                cmd.Parameters.AddWithValue("@vind", vind);
                cmd.Parameters.AddWithValue("@vno", vno);
                cmd.Parameters.AddWithValue("@appr0", appr0);
                cmd.Parameters.AddWithValue("@appr1", appr1);
                cmd.Parameters.AddWithValue("@appr2", appr2);
                cmd.Parameters.AddWithValue("@appr3", appr3);
                cmd.Parameters.AddWithValue("@appr4", appr4);
                cmd.Parameters.AddWithValue("@appr5", appr5);
                cmd.Parameters.AddWithValue("@fgross", fgross);
                cmd.Parameters.AddWithValue("@ftaxable", ftaxable);
                cmd.Parameters.AddWithValue("@finvoicetot", finvoicetot);
                cmd.Parameters.AddWithValue("@fscreeno", fscreeno);
                cmd.Parameters.AddWithValue("@isprint", isprint);
                cmd.Parameters.AddWithValue("@printlayoutno", printlayoutno);
                cmd.Parameters.AddWithValue("@Computername", Computername);
                cmd.Parameters.AddWithValue("@ffinid", ffinid);
                cmd.Parameters.AddWithValue("@fcustomerorderno", fcustomerorderno);
                cmd.Parameters.AddWithValue("@fcustomerorderdate", fcustomerorderdate);

                cmd.Parameters.Add("@hid", SqlDbType.Int);
                cmd.Parameters["@hid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@hid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                cmd.ExecuteNonQuery();

                id = (int)returnParameter.Value;

                //MessageBox.Show(id.ToString());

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
        }*/



       /* public bool updateheader(int masid, String Version, int Nofitems, int fcurrency, int fuserid, int frole, int authorflag1, int authorflag2, int authorflag3, int vind, String vno, int appr0, int appr1, int appr2, int appr3, int appr4, int appr5, double fgross, double ftaxable, double finvoicetot, int fscreeno, int isprint, int printlayoutno, String Computername, int ffinid, String fcustomerorderno, DateTime fcustomerorderdate)
        {



            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updateheader]";
                cmd.Parameters.AddWithValue("@hid", masid);
                cmd.Parameters.AddWithValue("@Version", Version);
                cmd.Parameters.AddWithValue("@Nofitems", Nofitems);
                cmd.Parameters.AddWithValue("@fcurrency", fcurrency);
                cmd.Parameters.AddWithValue("@fuserid", fuserid);
                cmd.Parameters.AddWithValue("@frole", frole);
                //cmd.Parameters.AddWithValue("@creationdate", currdt);
               // cmd.Parameters.AddWithValue("@creationtime", currdt);
                cmd.Parameters.AddWithValue("@lasteditdate", currdt);
                cmd.Parameters.AddWithValue("@lastedittime", currdt);
                cmd.Parameters.AddWithValue("@authorflag1", authorflag1);
                cmd.Parameters.AddWithValue("@authorflag2", authorflag2);
                cmd.Parameters.AddWithValue("@authorflag3", authorflag3);
                cmd.Parameters.AddWithValue("@vind", vind);
                cmd.Parameters.AddWithValue("@vno", vno);
                cmd.Parameters.AddWithValue("@appr0", appr0);
                cmd.Parameters.AddWithValue("@appr1", appr1);
                cmd.Parameters.AddWithValue("@appr2", appr2);
                cmd.Parameters.AddWithValue("@appr3", appr3);
                cmd.Parameters.AddWithValue("@appr4", appr4);
                cmd.Parameters.AddWithValue("@appr5", appr5);
                cmd.Parameters.AddWithValue("@fgross", fgross);
                cmd.Parameters.AddWithValue("@ftaxable", ftaxable);
                cmd.Parameters.AddWithValue("@finvoicetot", finvoicetot);
                cmd.Parameters.AddWithValue("@fscreeno", fscreeno);
                cmd.Parameters.AddWithValue("@isprint", isprint);
                cmd.Parameters.AddWithValue("@printlayoutno", printlayoutno);
                cmd.Parameters.AddWithValue("@Computername", Computername);
                cmd.Parameters.AddWithValue("@ffinid", ffinid);
                cmd.Parameters.AddWithValue("@fcustomerorderno", fcustomerorderno);
                cmd.Parameters.AddWithValue("@fcustomerorderdate", fcustomerorderdate);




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

        }*/


        /*public bool Getheader(int mid, TextBox masid, TextBox Version, TextBox Nofitems, TextBox fcurrency, TextBox fuserid, TextBox frole, TextBox authorflag1, TextBox authorflag2, TextBox authorflag3, TextBox vind, TextBox vno, TextBox appr0, TextBox appr1, TextBox appr2, TextBox appr3, TextBox appr4, TextBox appr5, TextBox fgross, TextBox ftaxable, TextBox finvoicetot, TextBox fscreeno, TextBox isprint, TextBox printlayoutno, TextBox Computername, TextBox ffinid)
        {

            try
            {
                DateTime currdt = DateTime.Now;


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getheader]";
                cmd.Parameters.AddWithValue("@fmasid", mid);

                cmd.Parameters.Add("@Version", SqlDbType.VarChar, 50);
                cmd.Parameters["@Version"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@Nofitems", SqlDbType.Int);
                cmd.Parameters["@Nofitems"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fcurrency", SqlDbType.Int);
                cmd.Parameters["@fcurrency"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fuserid", SqlDbType.Int);
                cmd.Parameters["@fuserid"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@frole", SqlDbType.Int);
                cmd.Parameters["@frole"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@authorflag1", SqlDbType.Int);
                cmd.Parameters["@authorflag1"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@authorflag2", SqlDbType.Int);
                cmd.Parameters["@authorflag2"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@authorflag3", SqlDbType.Int);
                cmd.Parameters["@authorflag3"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@vind", SqlDbType.Int);
                cmd.Parameters["@vind"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@vno", SqlDbType.VarChar, 50);
                cmd.Parameters["@vno"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@appr0", SqlDbType.Int);
                cmd.Parameters["@appr0"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@appr1", SqlDbType.Int);
                cmd.Parameters["@appr1"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@appr2", SqlDbType.Int);
                cmd.Parameters["@appr2"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@appr3", SqlDbType.Int);
                cmd.Parameters["@appr3"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@appr4", SqlDbType.Int);
                cmd.Parameters["@appr4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@appr5", SqlDbType.Int);
                cmd.Parameters["@appr5"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fgross", SqlDbType.Float);
                cmd.Parameters["@fgross"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ftaxable", SqlDbType.Float);
                cmd.Parameters["@ftaxable"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finvoicetot", SqlDbType.Float);
                cmd.Parameters["@finvoicetot"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreeno", SqlDbType.Int);
                cmd.Parameters["@fscreeno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@isprint", SqlDbType.Int);
                cmd.Parameters["@isprint"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@printlayoutno", SqlDbType.Int);
                cmd.Parameters["@printlayoutno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@Computername", SqlDbType.VarChar, 100);
                cmd.Parameters["@Computername"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@ffinid", SqlDbType.Int);
                cmd.Parameters["@ffinid"].Direction = ParameterDirection.Output;






                cmd.ExecuteNonQuery();



                String fVersion = (string)cmd.Parameters["@Version"].Value;
                Version.Text = fVersion;

                int fNofitems = (int)cmd.Parameters["@Nofitems"].Value;
                Nofitems.Text = fNofitems.ToString();

                int currency = (int)cmd.Parameters["@fcurrency"].Value;
                fcurrency.Text = currency.ToString();

                int userid = (int)cmd.Parameters["@fuserid"].Value;
                fuserid.Text = userid.ToString();

                int role = (int)cmd.Parameters["@frole"].Value;
                frole.Text = role.ToString();

                int fauthorflag1 = (int)cmd.Parameters["@authorflag1"].Value;
                authorflag1.Text = fauthorflag1.ToString();


                int fauthorflag2 = (int)cmd.Parameters["@authorflag2"].Value;
                authorflag2.Text = fauthorflag2.ToString();


                int fauthorflag3 = (int)cmd.Parameters["@authorflag3"].Value;
                authorflag3.Text = fauthorflag3.ToString();


                int fvind = (int)cmd.Parameters["@vind"].Value;
                vind.Text = fvind.ToString();

                String fvno = (string)cmd.Parameters["@vno"].Value;
                vno.Text = fvno;

                int fappr0 = (int)cmd.Parameters["@appr0"].Value;
                appr0.Text = fappr0.ToString();

                int fappr1 = (int)cmd.Parameters["@appr1"].Value;
                appr1.Text = fappr1.ToString();

                int fappr2 = (int)cmd.Parameters["@appr2"].Value;
                appr2.Text = fappr2.ToString();

                int fappr3 = (int)cmd.Parameters["@appr3"].Value;
                appr3.Text = fappr3.ToString();

                int fappr4 = (int)cmd.Parameters["@appr4"].Value;
                appr4.Text = fappr4.ToString();

                int fappr5 = (int)cmd.Parameters["@appr5"].Value;
                appr5.Text = fappr5.ToString();


                double gross = (double)cmd.Parameters["@fgross"].Value;
                fgross.Text = gross.ToString();

                double taxable = (double)cmd.Parameters["@ftaxable"].Value;
                ftaxable.Text = taxable.ToString();

                double invoicetot = (double)cmd.Parameters["@finvoicetot"].Value;
                finvoicetot.Text = invoicetot.ToString();



                int screeno = (int)cmd.Parameters["@fscreeno"].Value;
                fscreeno.Text = screeno.ToString();

                int fisprint = (int)cmd.Parameters["@isprint"].Value;
                isprint.Text = fisprint.ToString();

                int fprintlayoutno = (int)cmd.Parameters["@printlayoutno"].Value;
                printlayoutno.Text = fprintlayoutno.ToString();

                String fComputername = (string)cmd.Parameters["@Computername"].Value;
                Computername.Text = fComputername;

                int finid = (int)cmd.Parameters["@ffinid"].Value;
                ffinid.Text = finid.ToString();




                con.Close();

                return true;
            }

            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return false;

            }

        }*/


       /* public bool Deletehead(int mid)
        {
            //delete the data in table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from dbo.fl_header where hid=" + mid + "";
                SqlCommand cmd = new SqlCommand(sqlqry, con);
                cmd.ExecuteNonQuery();
                con.Close();
                return true;
            }
            catch (Exception E)
            {
                con.Close();
                return false;

            }
        }*/




        //public int insertheaderpost( int fval0accts,int fval1accts, int fval2accts, int fval3accts, int fval4accts, int fval5accts, int fval6accts, int fval7accts, int fval8accts, int fval9accts, int fval10accts, int fval11accts, int fval12accts, int fval13accts, int fval14accts, int fval15accts, int fval16accts, int fval17accts, int fval18accts, int fval19accts, int fval20accts, int fval21accts, int fval22accts, int fval23accts, int fval24accts, int fval25accts, int fval26accts, int fval27accts, int fval28accts, int fval29accts, int fval30accts, int fval31accts, int fval32accts, int fval33accts, int fval34accts, int fval35accts, int fval36accts, int fval37accts, int fval38accts, int fval39accts, int fval40accts, int fval41accts, int fval42accts, int fval43accts, int fval44accts, int fval45accts, int fval46accts, int fval47accts, int fval48accts, int fval49accts, int fval50accts, int fval51accts, int fval52accts, int fval53accts, int fval54accts)
        //{
        //    int id = 0;

        //    try
        //    {
        //       // DateTime currdt = DateTime.Now;


        //        con = connget.Getcompanyconnection();
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.Connection = con;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = "[dbo].[Insertheaderpost]";
        //        cmd.Parameters.AddWithValue("@fmasid", 1);
        //        cmd.Parameters.AddWithValue("@fval0accts", fval0accts);
              
        //        cmd.Parameters.AddWithValue("@fval1accts",  fval1accts);
        //        cmd.Parameters.AddWithValue("@fval2accts",  fval2accts);
        //        cmd.Parameters.AddWithValue("@fval3accts",  fval3accts);
        //        cmd.Parameters.AddWithValue("@fval4accts",  fval4accts);
        //        cmd.Parameters.AddWithValue("@fval5accts",  fval5accts);
        //        cmd.Parameters.AddWithValue("@fval6accts",  fval6accts);
        //        cmd.Parameters.AddWithValue("@fval7accts",  fval7accts);
        //        cmd.Parameters.AddWithValue("@fval8accts",  fval8accts);
        //        cmd.Parameters.AddWithValue("@fval9accts",  fval9accts);
        //        cmd.Parameters.AddWithValue("@fval10accts", fval10accts);
        //        cmd.Parameters.AddWithValue("@fval11accts", fval11accts);
        //        cmd.Parameters.AddWithValue("@fval12accts", fval12accts);
        //        cmd.Parameters.AddWithValue("@fval13accts", fval13accts);
        //        cmd.Parameters.AddWithValue("@fval14accts", fval14accts);
        //        cmd.Parameters.AddWithValue("@fval15accts", fval15accts);
        //        cmd.Parameters.AddWithValue("@fval16accts", fval16accts);
        //        cmd.Parameters.AddWithValue("@fval17accts", fval17accts);
        //        cmd.Parameters.AddWithValue("@fval18accts", fval18accts);
        //        cmd.Parameters.AddWithValue("@fval19accts", fval19accts);
        //        cmd.Parameters.AddWithValue("@fval20accts", fval20accts);
        //        cmd.Parameters.AddWithValue("@fval21accts", fval21accts);
        //        cmd.Parameters.AddWithValue("@fval22accts", fval22accts);
        //        cmd.Parameters.AddWithValue("@fval23accts", fval23accts);
        //        cmd.Parameters.AddWithValue("@fval24accts", fval24accts);
        //        cmd.Parameters.AddWithValue("@fval25accts", fval25accts);
        //        cmd.Parameters.AddWithValue("@fval26accts", fval26accts);
        //        cmd.Parameters.AddWithValue("@fval27accts", fval27accts);
        //        cmd.Parameters.AddWithValue("@fval28accts", fval28accts);
        //        cmd.Parameters.AddWithValue("@fval29accts", fval29accts);
        //        cmd.Parameters.AddWithValue("@fval30accts", fval30accts);
        //        cmd.Parameters.AddWithValue("@fval31accts", fval31accts);
        //        cmd.Parameters.AddWithValue("@fval32accts", fval32accts);
        //        cmd.Parameters.AddWithValue("@fval33accts", fval33accts);
        //        cmd.Parameters.AddWithValue("@fval34accts", fval34accts);
        //        cmd.Parameters.AddWithValue("@fval35accts", fval35accts);
        //        cmd.Parameters.AddWithValue("@fval36accts", fval36accts);
        //        cmd.Parameters.AddWithValue("@fval37accts", fval37accts);
        //        cmd.Parameters.AddWithValue("@fval38accts", fval38accts);
        //        cmd.Parameters.AddWithValue("@fval39accts", fval39accts);
        //        cmd.Parameters.AddWithValue("@fval40accts", fval40accts);
        //        cmd.Parameters.AddWithValue("@fval41accts", fval41accts);
        //        cmd.Parameters.AddWithValue("@fval42accts", fval42accts);
        //        cmd.Parameters.AddWithValue("@fval43accts", fval43accts);
        //        cmd.Parameters.AddWithValue("@fval44accts", fval44accts);
        //        cmd.Parameters.AddWithValue("@fval45accts", fval45accts);
        //        cmd.Parameters.AddWithValue("@fval46accts", fval46accts);
        //        cmd.Parameters.AddWithValue("@fval47accts", fval47accts);
        //        cmd.Parameters.AddWithValue("@fval48accts", fval48accts);
        //        cmd.Parameters.AddWithValue("@fval49accts", fval49accts);
        //        cmd.Parameters.AddWithValue("@fval50accts", fval50accts);
        //        cmd.Parameters.AddWithValue("@fval51accts", fval51accts);
        //        cmd.Parameters.AddWithValue("@fval52accts", fval52accts);
        //        cmd.Parameters.AddWithValue("@fval53accts", fval53accts);
        //        cmd.Parameters.AddWithValue("@fval54accts", fval54accts);
               

        //        cmd.Parameters.Add("@fhid", SqlDbType.Int);
        //        cmd.Parameters["@fhid"].Direction = ParameterDirection.Output;

        //        SqlParameter returnParameter = cmd.Parameters.Add("@fhid", SqlDbType.Int);
        //        returnParameter.Direction = ParameterDirection.ReturnValue;

        //        cmd.ExecuteNonQuery();

        //        id = (int)returnParameter.Value;



        //        con.Close();

        //        return id;
        //    }

        //    catch (SqlException E)
        //    {



        //        con.Close();

        //        if (E.Number == 2627)
        //        {
        //            //Violation of primary key. Handle Exception

        //            MessageBox.Show("Not Saved, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

        //        }
        //        else
        //        {

        //            MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


        //        }

        //        return 0;

        //    }
        //}

        //public bool updateheaderpost(int masid, int fval0accts, int fval1accts, int fval2accts, int fval3accts, int fval4accts, int fval5accts, int fval6accts, int fval7accts, int fval8accts, int fval9accts, int fval10accts, int fval11accts, int fval12accts, int fval13accts, int fval14accts, int fval15accts, int fval16accts, int fval17accts, int fval18accts, int fval19accts, int fval20accts, int fval21accts, int fval22accts, int fval23accts, int fval24accts, int fval25accts, int fval26accts, int fval27accts, int fval28accts, int fval29accts, int fval30accts, int fval31accts, int fval32accts, int fval33accts, int fval34accts, int fval35accts, int fval36accts, int fval37accts, int fval38accts, int fval39accts, int fval40accts, int fval41accts, int fval42accts, int fval43accts, int fval44accts, int fval45accts, int fval46accts, int fval47accts, int fval48accts, int fval49accts, int fval50accts, int fval51accts, int fval52accts, int fval53accts, int fval54accts)
        //{
        //     try
        //    {
        //        //DateTime currdt = DateTime.Now;


        //        con = connget.Getcompanyconnection();
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.Connection = con;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = "[dbo].[Updateheaderpost]";
        //        cmd.Parameters.AddWithValue("@fhid", masid);
        //        cmd.Parameters.AddWithValue("@fval0accts", fval0accts);
        //        cmd.Parameters.AddWithValue("@fval1accts", fval1accts);
        //        cmd.Parameters.AddWithValue("@fval2accts", fval2accts);
        //        cmd.Parameters.AddWithValue("@fval3accts", fval3accts);
        //        cmd.Parameters.AddWithValue("@fval4accts", fval4accts);
        //        cmd.Parameters.AddWithValue("@fval5accts", fval5accts);
        //        cmd.Parameters.AddWithValue("@fval6accts", fval6accts);
        //        cmd.Parameters.AddWithValue("@fval7accts", fval7accts);
        //        cmd.Parameters.AddWithValue("@fval8accts", fval8accts);
        //        cmd.Parameters.AddWithValue("@fval9accts", fval9accts);
        //        cmd.Parameters.AddWithValue("@fval10accts",fval10accts);
        //        cmd.Parameters.AddWithValue("@fval11accts",fval11accts);
        //        cmd.Parameters.AddWithValue("@fval12accts",fval12accts);
        //        cmd.Parameters.AddWithValue("@fval13accts",fval13accts);
        //        cmd.Parameters.AddWithValue("@fval14accts",fval14accts);
        //        cmd.Parameters.AddWithValue("@fval15accts",fval15accts);
        //        cmd.Parameters.AddWithValue("@fval16accts",fval16accts);
        //        cmd.Parameters.AddWithValue("@fval17accts",fval17accts);
        //        cmd.Parameters.AddWithValue("@fval18accts",fval18accts);
        //        cmd.Parameters.AddWithValue("@fval19accts",fval19accts);
        //        cmd.Parameters.AddWithValue("@fval20accts",fval20accts);
        //        cmd.Parameters.AddWithValue("@fval21accts",fval21accts);
        //        cmd.Parameters.AddWithValue("@fval22accts",fval22accts);
        //        cmd.Parameters.AddWithValue("@fval23accts",fval23accts);
        //        cmd.Parameters.AddWithValue("@fval24accts",fval24accts);
        //        cmd.Parameters.AddWithValue("@fval25accts",fval25accts);
        //        cmd.Parameters.AddWithValue("@fval26accts",fval26accts);
        //        cmd.Parameters.AddWithValue("@fval27accts",fval27accts);
        //        cmd.Parameters.AddWithValue("@fval28accts",fval28accts);
        //        cmd.Parameters.AddWithValue("@fval29accts",fval29accts);
        //        cmd.Parameters.AddWithValue("@fval30accts",fval30accts);
        //        cmd.Parameters.AddWithValue("@fval31accts",fval31accts);
        //        cmd.Parameters.AddWithValue("@fval32accts",fval32accts);
        //        cmd.Parameters.AddWithValue("@fval33accts",fval33accts);
        //        cmd.Parameters.AddWithValue("@fval34accts",fval34accts);
        //        cmd.Parameters.AddWithValue("@fval35accts",fval35accts);
        //        cmd.Parameters.AddWithValue("@fval36accts",fval36accts);
        //        cmd.Parameters.AddWithValue("@fval37accts",fval37accts);
        //        cmd.Parameters.AddWithValue("@fval38accts",fval38accts);
        //        cmd.Parameters.AddWithValue("@fval39accts",fval39accts);
        //        cmd.Parameters.AddWithValue("@fval40accts",fval40accts);
        //        cmd.Parameters.AddWithValue("@fval41accts",fval41accts);
        //        cmd.Parameters.AddWithValue("@fval42accts",fval42accts);
        //        cmd.Parameters.AddWithValue("@fval43accts",fval43accts);
        //        cmd.Parameters.AddWithValue("@fval44accts",fval44accts);
        //        cmd.Parameters.AddWithValue("@fval45accts",fval45accts);
        //        cmd.Parameters.AddWithValue("@fval46accts",fval46accts);
        //        cmd.Parameters.AddWithValue("@fval47accts",fval47accts);
        //        cmd.Parameters.AddWithValue("@fval48accts",fval48accts);
        //        cmd.Parameters.AddWithValue("@fval49accts",fval49accts);
        //        cmd.Parameters.AddWithValue("@fval50accts",fval50accts);
        //        cmd.Parameters.AddWithValue("@fval51accts",fval51accts);
        //        cmd.Parameters.AddWithValue("@fval52accts",fval52accts);
        //        cmd.Parameters.AddWithValue("@fval53accts",fval53accts);
        //        cmd.Parameters.AddWithValue("@fval54accts",fval54accts);


        //            cmd.Parameters.Add("@status", SqlDbType.Int);
        //        cmd.Parameters["@status"].Direction = ParameterDirection.Output;



        //        cmd.ExecuteNonQuery();




        //        int stat = (int)cmd.Parameters["@status"].Value;

        //        con.Close();

        //        return true;
        //    }

        //    catch (Exception E)
        //    {

        //        MessageBox.Show("" + E);

        //        con.Close();

        //        return false;

        //    }

        //}
      

        //public   bool Getheaderpost(int fmid, TextBox masid,TextBox  fval0accts,TextBox  fval1accts,TextBox  fval2accts,TextBox  fval3accts,TextBox  fval4accts,TextBox  fval5accts,TextBox  fval6accts,TextBox  fval7accts,TextBox  fval8accts,TextBox  fval9accts,TextBox  fval10accts,TextBox  fval11accts,TextBox  fval12accts,TextBox  fval13accts,TextBox  fval14accts,TextBox  fval15accts,TextBox  fval16accts,TextBox  fval17accts,TextBox  fval18accts,TextBox  fval19accts,TextBox  fval20accts,TextBox  fval21accts,TextBox  fval22accts,TextBox  fval23accts,TextBox  fval24accts,TextBox  fval25accts,TextBox  fval26accts,TextBox  fval27accts,TextBox  fval28accts,TextBox  fval29accts,TextBox  fval30accts,TextBox  fval31accts,TextBox  fval32accts,TextBox  fval33accts,TextBox  fval34accts,TextBox  fval35accts,TextBox  fval36accts,TextBox  fval37accts,TextBox  fval38accts,TextBox  fval39accts,TextBox  fval40accts,TextBox  fval41accts,TextBox  fval42accts,TextBox  fval43accts,TextBox  fval44accts,TextBox  fval45accts,TextBox  fval46accts,TextBox  fval47accts,TextBox  fval48accts, TextBox  fval49accts,TextBox  fval50accts,TextBox  fval51accts,TextBox  fval52accts,TextBox  fval53accts,TextBox  fval54accts)
        //{
        //      try
        //    {
        //        DateTime currdt = DateTime.Now;


        //        con = connget.Getcompanyconnection();
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.Connection = con;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = "[dbo].[Getheaderpost]";
        //        cmd.Parameters.AddWithValue("@fmasid", fmid);

        //        cmd.Parameters.Add("@fval0accts", SqlDbType.Int);
        //        cmd.Parameters["@fval0accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval1accts", SqlDbType.Int);
        //        cmd.Parameters["@fval1accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval2accts", SqlDbType.Int);
        //        cmd.Parameters["@fval2accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval3accts", SqlDbType.Int);
        //        cmd.Parameters["@fval3accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval4accts", SqlDbType.Int);
        //        cmd.Parameters["@fval4accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval5accts", SqlDbType.Int);
        //        cmd.Parameters["@fval5accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval6accts", SqlDbType.Int);
        //        cmd.Parameters["@fval6accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval7accts", SqlDbType.Int);
        //        cmd.Parameters["@fval7accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval8accts", SqlDbType.Int);
        //        cmd.Parameters["@fval8accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval9accts", SqlDbType.Int);
        //        cmd.Parameters["@fval9accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval10accts", SqlDbType.Int);
        //        cmd.Parameters["@fval10accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval11accts", SqlDbType.Int);
        //        cmd.Parameters["@fval11accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval12accts", SqlDbType.Int);
        //        cmd.Parameters["@fval12accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval13accts", SqlDbType.Int);
        //        cmd.Parameters["@fval13accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval14accts", SqlDbType.Int);
        //        cmd.Parameters["@fval14accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval15accts", SqlDbType.Int);
        //        cmd.Parameters["@fval15accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval16accts", SqlDbType.Int);
        //        cmd.Parameters["@fval16accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval17accts", SqlDbType.Int);
        //        cmd.Parameters["@fval17accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval18accts", SqlDbType.Int);
        //        cmd.Parameters["@fval18accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval19accts", SqlDbType.Int);
        //        cmd.Parameters["@fval19accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval20accts", SqlDbType.Int);
        //        cmd.Parameters["@fval20accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval21accts", SqlDbType.Int);
        //        cmd.Parameters["@fval21accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval22accts", SqlDbType.Int);
        //        cmd.Parameters["@fval22accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval23accts", SqlDbType.Int);
        //        cmd.Parameters["@fval23accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval24accts", SqlDbType.Int);
        //        cmd.Parameters["@fval24accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval25accts", SqlDbType.Int);
        //        cmd.Parameters["@fval25accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval26accts", SqlDbType.Int);
        //        cmd.Parameters["@fval26accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval27accts", SqlDbType.Int);
        //        cmd.Parameters["@fval27accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval28accts", SqlDbType.Int);
        //        cmd.Parameters["@fval28accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval29accts", SqlDbType.Int);
        //        cmd.Parameters["@fval29accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval30accts", SqlDbType.Int);
        //        cmd.Parameters["@fval30accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval31accts", SqlDbType.Int);
        //        cmd.Parameters["@fval31accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval32accts", SqlDbType.Int);
        //        cmd.Parameters["@fval32accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval33accts", SqlDbType.Int);
        //        cmd.Parameters["@fval33accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval34accts", SqlDbType.Int);
        //        cmd.Parameters["@fval34accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval35accts", SqlDbType.Int);
        //        cmd.Parameters["@fval35accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval36accts", SqlDbType.Int);
        //        cmd.Parameters["@fval36accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval37accts", SqlDbType.Int);
        //        cmd.Parameters["@fval37accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval38accts", SqlDbType.Int);
        //        cmd.Parameters["@fval38accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval39accts", SqlDbType.Int);
        //        cmd.Parameters["@fval39accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval40accts", SqlDbType.Int);
        //        cmd.Parameters["@fval40accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval41accts", SqlDbType.Int);
        //        cmd.Parameters["@fval41accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval42accts", SqlDbType.Int);
        //        cmd.Parameters["@fval42accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval43accts", SqlDbType.Int);
        //        cmd.Parameters["@fval43accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval44accts", SqlDbType.Int);
        //        cmd.Parameters["@fval44accts"].Direction = ParameterDirection.Output;


        //        cmd.Parameters.Add("@fval45accts", SqlDbType.Int);
        //        cmd.Parameters["@fval45accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval46accts", SqlDbType.Int);
        //        cmd.Parameters["@fval46accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval47accts", SqlDbType.Int);
        //        cmd.Parameters["@fval47accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval48accts", SqlDbType.Int);
        //        cmd.Parameters["@fval48accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval49accts", SqlDbType.Int);
        //        cmd.Parameters["@fval49accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval50accts", SqlDbType.Int);
        //        cmd.Parameters["@fval50accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval51accts", SqlDbType.Int);
        //        cmd.Parameters["@fval51accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval52accts", SqlDbType.Int);
        //        cmd.Parameters["@fval52accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval53accts", SqlDbType.Int);
        //        cmd.Parameters["@fval53accts"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fval54accts", SqlDbType.Int);
        //        cmd.Parameters["@fval54accts"].Direction = ParameterDirection.Output;




               

        //        cmd.ExecuteNonQuery();


        //        int val0accts = (int)cmd.Parameters["@fval0accts"].Value;
        //        fval0accts.Text = val0accts.ToString();

        //        int val1accts = (int)cmd.Parameters["@fval1accts"].Value;
        //        fval1accts.Text = val0accts.ToString();

        //        int val2accts = (int)cmd.Parameters["@fval2accts"].Value;
        //        fval2accts.Text = val2accts.ToString();

        //        int val3accts = (int)cmd.Parameters["@fval3accts"].Value;
        //        fval3accts.Text = val3accts.ToString();

        //        int val4accts = (int)cmd.Parameters["@fval4accts"].Value;
        //        fval4accts.Text = val4accts.ToString();


        //        int val5accts = (int)cmd.Parameters["@fval5accts"].Value;
        //        fval5accts.Text = val5accts.ToString();


        //        int val6accts = (int)cmd.Parameters["@fval6accts"].Value;
        //        fval6accts.Text = val6accts.ToString();


        //        int val7accts = (int)cmd.Parameters["@fval7accts"].Value;
        //        fval7accts.Text = val7accts.ToString();


        //        int val8accts = (int)cmd.Parameters["@fval8accts"].Value;
        //        fval8accts.Text = val8accts.ToString();


        //        int val9accts = (int)cmd.Parameters["@fval9accts"].Value;
        //        fval9accts.Text = val9accts.ToString();


        //        int val10accts = (int)cmd.Parameters["@fval10accts"].Value;
        //        fval10accts.Text = val10accts.ToString();

        //        int val11accts = (int)cmd.Parameters["@fval11accts"].Value;
        //        fval11accts.Text = val11accts.ToString();


        //        int val12accts = (int)cmd.Parameters["@fval12accts"].Value;
        //        fval12accts.Text = val12accts.ToString();

        //        int val13accts = (int)cmd.Parameters["@fval13accts"].Value;
        //        fval13accts.Text =val13accts.ToString();

        //        int val14accts = (int)cmd.Parameters["@fval14accts"].Value;
        //        fval14accts.Text = val14accts.ToString();

        //        int val15accts = (int)cmd.Parameters["@fval15accts"].Value;
        //        fval15accts.Text = val15accts.ToString();

        //        int val16accts = (int)cmd.Parameters["@fval16accts"].Value;
        //        fval16accts.Text = val16accts.ToString();

        //        int val17accts = (int)cmd.Parameters["@fval17accts"].Value;
        //        fval17accts.Text = val17accts.ToString();

        //        int val18accts = (int)cmd.Parameters["@fval18accts"].Value;
        //        fval18accts.Text = val18accts.ToString();

        //        int val19accts = (int)cmd.Parameters["@fval19accts"].Value;
        //        fval19accts.Text = val14accts.ToString();

        //        int val20accts = (int)cmd.Parameters["@fval20accts"].Value;
        //        fval20accts.Text = val20accts.ToString();

        //        int val21accts = (int)cmd.Parameters["@fval21accts"].Value;
        //        fval21accts.Text = val21accts.ToString();

        //        int val22accts = (int)cmd.Parameters["@fval22accts"].Value;
        //        fval22accts.Text = val22accts.ToString();

        //        int val23accts = (int)cmd.Parameters["@fval23accts"].Value;
        //        fval23accts.Text = val23accts.ToString();

        //        int val24accts = (int)cmd.Parameters["@fval24accts"].Value;
        //        fval24accts.Text = val24accts.ToString();

        //        int val25accts = (int)cmd.Parameters["@fval25accts"].Value;
        //        fval25accts.Text = val25accts.ToString();

        //        int val26accts = (int)cmd.Parameters["@fval26accts"].Value;
        //        fval26accts.Text = val26accts.ToString();

        //        int val27accts = (int)cmd.Parameters["@fval27accts"].Value;
        //        fval27accts.Text = val27accts.ToString();

        //        int val28accts = (int)cmd.Parameters["@fval28accts"].Value;
        //        fval28accts.Text = val28accts.ToString();

        //        int val29accts = (int)cmd.Parameters["@fval29accts"].Value;
        //        fval29accts.Text = val29accts.ToString();

        //        int val30accts = (int)cmd.Parameters["@fval30accts"].Value;
        //        fval30accts.Text = val30accts.ToString();

        //        int val31accts = (int)cmd.Parameters["@fval31accts"].Value;
        //        fval31accts.Text = val31accts.ToString();

        //        int val32accts = (int)cmd.Parameters["@fval32accts"].Value;
        //        fval32accts.Text = val32accts.ToString();

        //        int val33accts = (int)cmd.Parameters["@fval33accts"].Value;
        //        fval33accts.Text = val33accts.ToString();

        //        int val34accts = (int)cmd.Parameters["@fval34accts"].Value;
        //        fval34accts.Text = val34accts.ToString();

        //        int val35accts = (int)cmd.Parameters["@fval35accts"].Value;
        //        fval35accts.Text = val35accts.ToString();

        //        int val36accts = (int)cmd.Parameters["@fval36accts"].Value;
        //        fval36accts.Text = val36accts.ToString();

        //        int val37accts = (int)cmd.Parameters["@fval37accts"].Value;
        //        fval37accts.Text = val37accts.ToString();

        //        int val38accts = (int)cmd.Parameters["@fval38accts"].Value;
        //        fval38accts.Text = val38accts.ToString();

        //        int val39accts = (int)cmd.Parameters["@fval39accts"].Value;
        //        fval39accts.Text = val39accts.ToString();

        //        int val40accts = (int)cmd.Parameters["@fval40accts"].Value;
        //        fval40accts.Text = val40accts.ToString();

        //        int val41accts = (int)cmd.Parameters["@fval41accts"].Value;
        //        fval41accts.Text = val41accts.ToString();

        //        int val42accts = (int)cmd.Parameters["@fval42accts"].Value;
        //        fval42accts.Text = val42accts.ToString();

        //        int val43accts = (int)cmd.Parameters["@fval43accts"].Value;
        //        fval43accts.Text = val43accts.ToString();

        //        int val44accts = (int)cmd.Parameters["@fval44accts"].Value;
        //        fval44accts.Text = val44accts.ToString();

        //        int val45accts = (int)cmd.Parameters["@fval45accts"].Value;
        //        fval45accts.Text = val45accts.ToString();

        //        int val46accts = (int)cmd.Parameters["@fval46accts"].Value;
        //        fval46accts.Text = val46accts.ToString();

        //        int val47accts = (int)cmd.Parameters["@fval47accts"].Value;
        //        fval47accts.Text = val47accts.ToString();

        //        int val48accts = (int)cmd.Parameters["@fval48accts"].Value;
        //        fval48accts.Text = val48accts.ToString();

        //        int val49accts = (int)cmd.Parameters["@fval49accts"].Value;
        //        fval49accts.Text = val49accts.ToString();

        //        int val50accts = (int)cmd.Parameters["@fval50accts"].Value;
        //        fval50accts.Text = val50accts.ToString();

        //        int val51accts = (int)cmd.Parameters["@fval51accts"].Value;
        //        fval51accts.Text = val51accts.ToString();

        //        int val52accts = (int)cmd.Parameters["@fval52accts"].Value;
        //        fval52accts.Text = val52accts.ToString();

        //        int val53accts = (int)cmd.Parameters["@fval53accts"].Value;
        //        fval53accts.Text = val53accts.ToString();

        //        int val54accts = (int)cmd.Parameters["@fval54accts"].Value;
        //        fval54accts.Text = val54accts.ToString();






        //       con.Close();

        //        return true;
        //    }

        //    catch (Exception E)
        //    {

        //        MessageBox.Show("" + E);

        //        con.Close();

        //        return false;

        //    }

        //}

       
        //public bool Deleteheadpost(int mid)
        //{

        //     //delete the data in table
        //    String sqlqry = "";
        //    try
        //    {
        //        con = connget.Getcompanyconnection();
        //        sqlqry = "delete from dbo.fl_headerpost where fhid=" + mid + "";
        //        SqlCommand cmd = new SqlCommand(sqlqry, con);
        //        cmd.ExecuteNonQuery();
        //        con.Close();
        //        return true;
        //    }
        //    catch (Exception E)
        //    {
        //        con.Close();
        //        return false;

        //    }
        //}



        public int insertextrabody(int feid, string fextra1, String fextra2, String fextra3, String fextra4, String fextra5, String fextra6, String fextra7, String fextra8, String fextra9, String fextra10, String fextra11, String fextra12, String fextra13, String fextra14, String fextra15)
        {
            int id = 0;

            try
            {



                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Insertextrabody]";
                cmd.Parameters.AddWithValue("@feid", feid);
                cmd.Parameters.AddWithValue("@fextra1", fextra1);
                cmd.Parameters.AddWithValue("@fextra2", fextra2);
                cmd.Parameters.AddWithValue("@fextra3", fextra3);
                cmd.Parameters.AddWithValue("@fextra4", fextra4);
                cmd.Parameters.AddWithValue("@fextra5", fextra5);
                cmd.Parameters.AddWithValue("@fextra6", fextra6);
                cmd.Parameters.AddWithValue("@fextra7", fextra7);
                cmd.Parameters.AddWithValue("@fextra8", fextra8);
                cmd.Parameters.AddWithValue("@fextra9", fextra9);
                cmd.Parameters.AddWithValue("@fextra10", fextra10);
                cmd.Parameters.AddWithValue("@fextra11", fextra11);
                cmd.Parameters.AddWithValue("@fextra12", fextra12);
                cmd.Parameters.AddWithValue("@fextra13", fextra13);
                cmd.Parameters.AddWithValue("@fextra14", fextra14);
                cmd.Parameters.AddWithValue("@fextra15", fextra15);


                //cmd.Parameters.Add("@feid", SqlDbType.Int);
                //cmd.Parameters["@feid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@feid", SqlDbType.Int);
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



        public  bool updateextrabody(int masid, string fextra1, String fextra2, String fextra3, String fextra4, String fextra5, String fextra6, String fextra7, String fextra8, String fextra9, String fextra10, String fextra11, String fextra12, String fextra13, String fextra14, String fextra15)
        {

             try
            {
                


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[updateextrabody]";
                cmd.Parameters.AddWithValue("@feid", masid);
                cmd.Parameters.AddWithValue("@fextra1", fextra1);
                cmd.Parameters.AddWithValue("@fextra2", fextra2);
                cmd.Parameters.AddWithValue("@fextra3", fextra3);
                cmd.Parameters.AddWithValue("@fextra4", fextra4);
                cmd.Parameters.AddWithValue("@fextra5", fextra5);
                cmd.Parameters.AddWithValue("@fextra6", fextra6);
                cmd.Parameters.AddWithValue("@fextra7", fextra7);
                cmd.Parameters.AddWithValue("@fextra8", fextra8);
                cmd.Parameters.AddWithValue("@fextra9", fextra9);
                cmd.Parameters.AddWithValue("@fextra10", fextra10);
                cmd.Parameters.AddWithValue("@fextra11", fextra11);
                cmd.Parameters.AddWithValue("@fextra12", fextra12);
                cmd.Parameters.AddWithValue("@fextra13", fextra13);
                cmd.Parameters.AddWithValue("@fextra14", fextra14);
                cmd.Parameters.AddWithValue("@fextra15", fextra15);

               

           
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

        public  bool Getextrabody(int fmid, TextBox masid, TextBox fextra1, TextBox fextra2, TextBox fextra3, TextBox fextra4, TextBox fextra5, TextBox fextra6, TextBox fextra7, TextBox fextra8, TextBox fextra9, TextBox fextra10, TextBox fextra11, TextBox fextra12, TextBox fextra13, TextBox fextra14, TextBox fextra15)
        {
             try
            {
               


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getextrabody]";
                cmd.Parameters.AddWithValue("@fmasid", fmid);

                cmd.Parameters.Add("@fextra1", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra2", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra3", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra4", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra5", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra6", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra6"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra7", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra7"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra8", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra8"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra9", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra9"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra10", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra11", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra11"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra12", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra12"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra13", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra13"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra14", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra14"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fextra15", SqlDbType.VarChar, 100);
                cmd.Parameters["@fextra15"].Direction = ParameterDirection.Output;

               
               

                cmd.ExecuteNonQuery();



                String extra1 = (string)cmd.Parameters["@fextra1"].Value;
                fextra1.Text = extra1;


                String extra2 = (string)cmd.Parameters["@fextra2"].Value;
                fextra2.Text = extra2;


                String extra3 = (string)cmd.Parameters["@fextra3"].Value;
                fextra3.Text = extra3;


                String extra4 = (string)cmd.Parameters["@fextra4"].Value;
                fextra4.Text = extra4;

                String extra5 = (string)cmd.Parameters["@fextra5"].Value;
                fextra5.Text = extra5;


                String extra6 = (string)cmd.Parameters["@fextra6"].Value;
                fextra6.Text = extra6;


                String extra7 = (string)cmd.Parameters["@fextra7"].Value;
                fextra7.Text = extra7;


                String extra8 = (string)cmd.Parameters["@fextra8"].Value;
                fextra8.Text = extra8;


                String extra9 = (string)cmd.Parameters["@fextra9"].Value;
                fextra9.Text = extra9;


                String extra10 = (string)cmd.Parameters["@fextra10"].Value;
                fextra10.Text = extra10;


                String extra11 = (string)cmd.Parameters["@fextra11"].Value;
                fextra11.Text = extra11;


                String extra12 = (string)cmd.Parameters["@fextra12"].Value;
                fextra12.Text = extra12;


                String extra13 = (string)cmd.Parameters["@fextra13"].Value;
                fextra13.Text = extra13;


                String extra14 = (string)cmd.Parameters["@fextra14"].Value;
                fextra14.Text = extra14;


                String extra15 = (string)cmd.Parameters["@fextra15"].Value;
                fextra15.Text = extra15;

               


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
        public  bool Deleteextrabody(int mid)
        {


             //delete the data in table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from dbo.fl_extrabody where feid=" + mid + "";
                SqlCommand cmd = new SqlCommand(sqlqry, con);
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


        public bool InsertCommonInsert(int id, String table, String colidname,String colname,String values)
        {
            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                //String query = "insert into " + table + " (fscreenid," + colname + ") values (" + id + "," + values + ")";

                String query = "insert into " + table + " (" + colidname + "," + colname + ") values (" + id + "," + values + ")";

                SqlCommand cmd = new SqlCommand("delete from " + table + " where " + colidname + "=" + id + " insert into " + table + " (" + colidname + "," + colname + ") values (" + id + "," + values + ")", con);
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



        public bool InsertScreenData(int id, String table, String colidname, String colname, String values)
        {
            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                //String query = "insert into " + table + " (fscreenid," + colname + ") values (" + id + "," + values + ")";

                //String query = "insert into " + table + " (" + colidname + "," + colname + ") values (" + id + "," + values + ")";

                //Delete fl_screendata from fl_screendata INNER JOIN fl_data ON fl_data.fbid = fl_screendata.fscreenid where fl_data.fvoucherno='22/pap/4003' and fl_data.fbid<=0 and fl_data.fvchindex=3000 and fl_data.ffinid=1 Delete fl_screendata from fl_screendata INNER JOIN fl_data ON fl_data.fbid = fl_screendata.fscreenid where fvoucherno='22/pap/4003' and fvchindex=3000 and ffinid=1 and fbid=0

                //string query = "Delete " + table + " from " + table + " INNER JOIN fl_data ON fl_data.fbid = " + table + "." + colidname + " where fl_data.fvoucherno='" + voucherno + "' and " + table + "." + colidname + "<=" + maxbid + " and fl_data.fvchindex=" + vind + " and fl_data.ffinid=" + finid + " Delete " + table + " from " + table + " INNER JOIN fl_data ON fl_data.fbid = " + table + "." + colidname + " where fl_data.fvoucherno='" + voucherno + "' and fl_data.fvchindex=" + vind + " and fl_data.ffinid=" + finid + " and " + table + "." + colidname + "=" + bid + " insert into " + table + " (" + colidname + "," + colname + ") values (" + id + "," + values + ")";

                SqlCommand cmd = new SqlCommand("insert into " + table + " (" + colidname + "," + colname + ") values (" + id + "," + values + ")", con);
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


        public bool DeleteBid(String table, String colidname,int bid, int vind, String voucherno, int finid, int maxbid)
        {
            try
            {

                con = connget.Getcompanyconnection();

                //String query = "Delete fl_screendata from fl_screendata INNER JOIN fl_data ON fl_data.fbid = fl_screendata.fscreenid where fl_data.fvoucherno='" + voucherno + "' and fl_screendata.fscreenid<=" + maxbid + " and fl_data.fvchindex=" + vind + " and fl_data.ffinid=" + finid + " Delete fl_screendata from fl_screendata INNER JOIN fl_data ON fl_data.fbid = fl_screendata.fscreenid where fl_data.fvoucherno='" + voucherno + "' and fl_data.fvchindex=" + vind + " and fl_data.ffinid=" + finid + " and fl_screendata.fscreenid=" + bid + "";

                SqlCommand cmd = new SqlCommand("Delete " + table + " from " + table + " INNER JOIN fl_data ON fl_data.fbid = " + table + "." + colidname + " where fl_data.fvoucherno='" + voucherno + "' and fl_data.fbid<=" + maxbid + " and fl_data.fvchindex=" + vind + " and fl_data.ffinid=" + finid + " Delete " + table + " from " + table + " INNER JOIN fl_data ON fl_data.fbid = " + table + "." + colidname + " where fl_data.fvoucherno='" + voucherno + "' and fl_data.fvchindex=" + vind + " and fl_data.ffinid=" + finid + " and fl_data.fbid=" + bid + "", con);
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
        




        public  int insertscreenfooter(double  fscreenper0, double  fscreenvalue0, int fscreenAccpost0, double  fscreenper1, double  fscreenvalue1, int fscreenAccpost1, double  fscreenper2, double  fscreenvalue2, int fscreenAccpost2, double  fscreenper3, double  fscreenvalue3, int fscreenAccpost3, double  fscreenper4, double  fscreenvalue4, int fscreenAccpost4, double  fscreenper5, double fscreenvalue5, int fscreenAccpost5, double fscreenper6, double fscreenvalue6, int fscreenAccpost6, double fscreenper7, double fscreenvalue7, int fscreenAccpost7, double fscreenper8, double fscreenvalue8, int fscreenAccpost8, double fscreenper9, double fscreenvalue9, int fscreenAccpost9, double fscreenper10, double fscreenvalue10, int fscreenAccpost10, double fscreenper11, double fscreenvalue11, int fscreenAccpost11, double fscreenper12, double fscreenvalue12, int fscreenAccpost12, double fscreenper13, double fscreenvalue13, int fscreenAccpost13, double fscreenper14, double fscreenvalue14, int fscreenAccpost14, double fscreenper15, double fscreenvalue15, int fscreenAccpost15, double fscreenper16, double fscreenvalue16, int fscreenAccpost16)
        {
              int id = 0;

            try
            {
                


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Insertscreenfooter]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fscreenper0", fscreenper0);
                cmd.Parameters.AddWithValue("@fscreenvalue0", fscreenvalue0);
                cmd.Parameters.AddWithValue("@fscreenAccpost0", fscreenAccpost0);
                cmd.Parameters.AddWithValue("@fscreenper1", fscreenper1);
                cmd.Parameters.AddWithValue("@fscreenvalue1", fscreenvalue1);
                cmd.Parameters.AddWithValue("@fscreenAccpost1", fscreenAccpost1);
                cmd.Parameters.AddWithValue("@fscreenper2", fscreenper2);
                cmd.Parameters.AddWithValue("@fscreenvalue2", fscreenvalue2);
                cmd.Parameters.AddWithValue("@fscreenAccpost2", fscreenAccpost2);
                cmd.Parameters.AddWithValue("@fscreenper3", fscreenper3);
                cmd.Parameters.AddWithValue("@fscreenvalue3", fscreenvalue3);
                cmd.Parameters.AddWithValue("@fscreenAccpost3", fscreenAccpost3);
                cmd.Parameters.AddWithValue("@fscreenper4", fscreenper4);
                cmd.Parameters.AddWithValue("@fscreenvalue4", fscreenvalue4);
                cmd.Parameters.AddWithValue("@fscreenAccpost4", fscreenAccpost4);
                cmd.Parameters.AddWithValue("@fscreenper5", fscreenper5);
                cmd.Parameters.AddWithValue("@fscreenvalue5", fscreenvalue5);
                cmd.Parameters.AddWithValue("@fscreenAccpost5", fscreenAccpost5);
                cmd.Parameters.AddWithValue("@fscreenper6", fscreenper6);
                cmd.Parameters.AddWithValue("@fscreenvalue6", fscreenvalue6);
                cmd.Parameters.AddWithValue("@fscreenAccpost6", fscreenAccpost6);
                cmd.Parameters.AddWithValue("@fscreenper7", fscreenper7);
                cmd.Parameters.AddWithValue("@fscreenvalue7", fscreenvalue7);
                cmd.Parameters.AddWithValue("@fscreenAccpost7", fscreenAccpost7);
                cmd.Parameters.AddWithValue("@fscreenper8", fscreenper8);
                cmd.Parameters.AddWithValue("@fscreenvalue8", fscreenvalue8);
                cmd.Parameters.AddWithValue("@fscreenAccpost8", fscreenAccpost8);
                cmd.Parameters.AddWithValue("@fscreenper9", fscreenper9);
                cmd.Parameters.AddWithValue("@fscreenvalue9", fscreenvalue9);
                cmd.Parameters.AddWithValue("@fscreenAccpost9", fscreenAccpost9);
                cmd.Parameters.AddWithValue("@fscreenper10", fscreenper10);
                cmd.Parameters.AddWithValue("@fscreenvalue10", fscreenvalue10);
                cmd.Parameters.AddWithValue("@fscreenAccpost10", fscreenAccpost10);
                cmd.Parameters.AddWithValue("@fscreenper11", fscreenper11);
                cmd.Parameters.AddWithValue("@fscreenvalue11", fscreenvalue11);
                cmd.Parameters.AddWithValue("@fscreenAccpost11", fscreenAccpost11);
                cmd.Parameters.AddWithValue("@fscreenper12", fscreenper12);
                cmd.Parameters.AddWithValue("@fscreenvalue12", fscreenvalue12);
                cmd.Parameters.AddWithValue("@fscreenAccpost12", fscreenAccpost12);
                cmd.Parameters.AddWithValue("@fscreenper13", fscreenper13);
                cmd.Parameters.AddWithValue("@fscreenvalue13", fscreenvalue13);
                cmd.Parameters.AddWithValue("@fscreenAccpost13", fscreenAccpost13);
                cmd.Parameters.AddWithValue("@fscreenper14", fscreenper14);
                cmd.Parameters.AddWithValue("@fscreenvalue14", fscreenvalue14);
                cmd.Parameters.AddWithValue("@fscreenAccpost14", fscreenAccpost14);
                cmd.Parameters.AddWithValue("@fscreenper15", fscreenper15);
                cmd.Parameters.AddWithValue("@fscreenvalue15", fscreenvalue15);
                cmd.Parameters.AddWithValue("@fscreenAccpost15", fscreenAccpost15);
                cmd.Parameters.AddWithValue("@fscreenper16", fscreenper16);
                cmd.Parameters.AddWithValue("@fscreenvalue16", fscreenvalue16);
                cmd.Parameters.AddWithValue("@fscreenAccpost16", fscreenAccpost16);



                cmd.Parameters.Add("@fscreenid", SqlDbType.Int);
                cmd.Parameters["@fscreenid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@fscreenid", SqlDbType.Int);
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





        public bool updatescreenfooter(int masid, double fscreenper0, double fscreenvalue0, int fscreenAccpost0, double fscreenper1, double fscreenvalue1, int fscreenAccpost1, double fscreenper2, double fscreenvalue2, int fscreenAccpost2, double fscreenper3, double fscreenvalue3, int fscreenAccpost3, double fscreenper4, double fscreenvalue4, int fscreenAccpost4, double fscreenper5, double fscreenvalue5, int fscreenAccpost5, double fscreenper6, double fscreenvalue6, int fscreenAccpost6, double fscreenper7, double fscreenvalue7, int fscreenAccpost7, double fscreenper8, double fscreenvalue8, int fscreenAccpost8, double fscreenper9, double fscreenvalue9, int fscreenAccpost9, double fscreenper10, double fscreenvalue10, int fscreenAccpost10, double fscreenper11, double fscreenvalue11, int fscreenAccpost11, double fscreenper12, double fscreenvalue12, int fscreenAccpost12, double fscreenper13, double fscreenvalue13, int fscreenAccpost13, double fscreenper14, double fscreenvalue14, int fscreenAccpost14, double fscreenper15, double fscreenvalue15, int fscreenAccpost15, double fscreenper16, double fscreenvalue16, int fscreenAccpost16)
        {


              try
            {
                


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updatescreenfooter]";
                cmd.Parameters.AddWithValue("@fscreenid", masid);
                cmd.Parameters.AddWithValue("@fscreenper0", fscreenper0);
                cmd.Parameters.AddWithValue("@fscreenvalue0", fscreenvalue0);
                cmd.Parameters.AddWithValue("@fscreenAccpost0", fscreenAccpost0);
                cmd.Parameters.AddWithValue("@fscreenper1", fscreenper1);
                cmd.Parameters.AddWithValue("@fscreenvalue1", fscreenvalue1);
                cmd.Parameters.AddWithValue("@fscreenAccpost1", fscreenAccpost1);
                cmd.Parameters.AddWithValue("@fscreenper2", fscreenper2);
                cmd.Parameters.AddWithValue("@fscreenvalue2", fscreenvalue2);
                cmd.Parameters.AddWithValue("@fscreenAccpost2", fscreenAccpost2);
                cmd.Parameters.AddWithValue("@fscreenper3", fscreenper3);
                cmd.Parameters.AddWithValue("@fscreenvalue3", fscreenvalue3);
                cmd.Parameters.AddWithValue("@fscreenAccpost3", fscreenAccpost3);
                cmd.Parameters.AddWithValue("@fscreenper4", fscreenper4);
                cmd.Parameters.AddWithValue("@fscreenvalue4", fscreenvalue4);
                cmd.Parameters.AddWithValue("@fscreenAccpost4", fscreenAccpost4);
                cmd.Parameters.AddWithValue("@fscreenper5", fscreenper5);
                cmd.Parameters.AddWithValue("@fscreenvalue5", fscreenvalue5);
                cmd.Parameters.AddWithValue("@fscreenAccpost5", fscreenAccpost5);
                cmd.Parameters.AddWithValue("@fscreenper6", fscreenper6);
                cmd.Parameters.AddWithValue("@fscreenvalue6", fscreenvalue6);
                cmd.Parameters.AddWithValue("@fscreenAccpost6", fscreenAccpost6);
                cmd.Parameters.AddWithValue("@fscreenper7", fscreenper7);
                cmd.Parameters.AddWithValue("@fscreenvalue7", fscreenvalue7);
                cmd.Parameters.AddWithValue("@fscreenAccpost7", fscreenAccpost7);
                cmd.Parameters.AddWithValue("@fscreenper8", fscreenper8);
                cmd.Parameters.AddWithValue("@fscreenvalue8", fscreenvalue8);
                cmd.Parameters.AddWithValue("@fscreenAccpost8", fscreenAccpost8);
                cmd.Parameters.AddWithValue("@fscreenper9", fscreenper9);
                cmd.Parameters.AddWithValue("@fscreenvalue9", fscreenvalue9);
                cmd.Parameters.AddWithValue("@fscreenAccpost9", fscreenAccpost9);
                cmd.Parameters.AddWithValue("@fscreenper10", fscreenper10);
                cmd.Parameters.AddWithValue("@fscreenvalue10", fscreenvalue10);
                cmd.Parameters.AddWithValue("@fscreenAccpost10", fscreenAccpost10);
                cmd.Parameters.AddWithValue("@fscreenper11", fscreenper11);
                cmd.Parameters.AddWithValue("@fscreenvalue11", fscreenvalue11);
                cmd.Parameters.AddWithValue("@fscreenAccpost11", fscreenAccpost11);
                cmd.Parameters.AddWithValue("@fscreenper12", fscreenper12);
                cmd.Parameters.AddWithValue("@fscreenvalue12", fscreenvalue12);
                cmd.Parameters.AddWithValue("@fscreenAccpost12", fscreenAccpost12);
                cmd.Parameters.AddWithValue("@fscreenper13", fscreenper13);
                cmd.Parameters.AddWithValue("@fscreenvalue13", fscreenvalue13);
                cmd.Parameters.AddWithValue("@fscreenAccpost13", fscreenAccpost13);
                cmd.Parameters.AddWithValue("@fscreenper14", fscreenper14);
                cmd.Parameters.AddWithValue("@fscreenvalue14", fscreenvalue14);
                cmd.Parameters.AddWithValue("@fscreenAccpost14", fscreenAccpost14);
                cmd.Parameters.AddWithValue("@fscreenper15", fscreenper15);
                cmd.Parameters.AddWithValue("@fscreenvalue15", fscreenvalue15);
                cmd.Parameters.AddWithValue("@fscreenAccpost15", fscreenAccpost15);
                cmd.Parameters.AddWithValue("@fscreenper16", fscreenper16);
                cmd.Parameters.AddWithValue("@fscreenvalue16", fscreenvalue16);
                cmd.Parameters.AddWithValue("@fscreenAccpost16", fscreenAccpost16);



           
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

        public bool Getscreenfooter(int fmid, TextBox masid, TextBox fscreenper0, TextBox fscreenvalue0, TextBox fscreenAccpost0, TextBox fscreenper1, TextBox fscreenvalue1, TextBox fscreenAccpost1, TextBox fscreenper2, TextBox fscreenvalue2, TextBox fscreenAccpost2, TextBox fscreenper3, TextBox fscreenvalue3, TextBox fscreenAccpost3, TextBox fscreenper4, TextBox fscreenvalue4, TextBox fscreenAccpost4, TextBox fscreenper5, TextBox fscreenvalue5, TextBox fscreenAccpost5, TextBox fscreenper6, TextBox fscreenvalue6, TextBox fscreenAccpost6, TextBox fscreenper7, TextBox fscreenvalue7, TextBox fscreenAccpost7, TextBox fscreenper8, TextBox fscreenvalue8, TextBox fscreenAccpost8, TextBox fscreenper9, TextBox fscreenvalue9, TextBox fscreenAccpost9, TextBox fscreenper10, TextBox fscreenvalue10, TextBox fscreenAccpost10, TextBox fscreenper11, TextBox fscreenvalue11, TextBox fscreenAccpost11, TextBox fscreenper12, TextBox fscreenvalue12, TextBox fscreenAccpost12, TextBox fscreenper13, TextBox fscreenvalue13, TextBox fscreenAccpost13, TextBox fscreenper14, TextBox fscreenvalue14, TextBox fscreenAccpost14, TextBox fscreenper15, TextBox fscreenvalue15, TextBox fscreenAccpost15, TextBox fscreenper16, TextBox fscreenvalue16, TextBox fscreenAccpost16)
        {
               try
            {
               


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getscreen,]";
                cmd.Parameters.AddWithValue("@fmasid", fmid);

                cmd.Parameters.Add("@fscreenper0", SqlDbType. Float);
                cmd.Parameters["@fscreenper0"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue0", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue0"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost0", SqlDbType. Int);
                cmd.Parameters["@fscreenAccpost0"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper1", SqlDbType.Float);
                cmd.Parameters["@fscreenper1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue1", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost1", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost1"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper2", SqlDbType.Float);
                cmd.Parameters["@fscreenper2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue2", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost2", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost2"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper3", SqlDbType.Float);
                cmd.Parameters["@fscreenper3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue3", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue3"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost3", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost3"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper4", SqlDbType.Float);
                cmd.Parameters["@fscreenper4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue4", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue4"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost4", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost4"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper5", SqlDbType.Float);
                cmd.Parameters["@fscreenper5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue5", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue5"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost5", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost5"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper6", SqlDbType.Float);
                cmd.Parameters["@fscreenper6"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue6", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue6"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost6", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost6"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper7", SqlDbType.Float);
                cmd.Parameters["@fscreenper7"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue7", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue7"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost7", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost7"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper8", SqlDbType.Float);
                cmd.Parameters["@fscreenper8"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue8", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue8"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost8", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost8"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper9", SqlDbType.Float);
                cmd.Parameters["@fscreenper9"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue9", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue9"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost9", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost9"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fscreenper10", SqlDbType.Float);
                cmd.Parameters["@fscreenper10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue10", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost10", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost10"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper11", SqlDbType.Float);
                cmd.Parameters["@fscreenper11"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue11", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue11"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost11", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost11"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper12", SqlDbType.Float);
                cmd.Parameters["@fscreenper12"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue12", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue12"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost12", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost12"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper13", SqlDbType.Float);
                cmd.Parameters["@fscreenper13"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue13", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue13"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost13", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost13"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper14", SqlDbType.Float);
                cmd.Parameters["@fscreenper14"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue14", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue14"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost14", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost14"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper15", SqlDbType.Float);
                cmd.Parameters["@fscreenper15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue15", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost15", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenper16", SqlDbType.Float);
                cmd.Parameters["@fscreenper16"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenvalue16", SqlDbType.Float);
                cmd.Parameters["@fscreenvalue16"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fscreenAccpost16", SqlDbType.Int);
                cmd.Parameters["@fscreenAccpost16"].Direction = ParameterDirection.Output;


               

                cmd.ExecuteNonQuery();



                double screenper0 = (double)cmd.Parameters["@fscreenper0"].Value;
                fscreenper0.Text = screenper0.ToString();

                double screenvalue0 = (double)cmd.Parameters["@fscreenvalue0"].Value;
                fscreenvalue0.Text = screenvalue0.ToString();


                int screenAccpost0 = (int)cmd.Parameters["@fscreenAccpost0"].Value;
                fscreenAccpost0.Text = screenAccpost0.ToString();

                double screenper1 = (double)cmd.Parameters["@fscreenper1"].Value;
                fscreenper1.Text = screenper1.ToString();

                double screenvalue1 = (double)cmd.Parameters["@fscreenvalue1"].Value;
                fscreenvalue1.Text = screenvalue1.ToString();


                int screenAccpost1 = (int)cmd.Parameters["@fscreenAccpost1"].Value;
                fscreenAccpost1.Text = screenAccpost1.ToString();


                double screenper2 = (double)cmd.Parameters["@fscreenper2"].Value;
                fscreenper2.Text = screenper2.ToString();

                double screenvalue2 = (double)cmd.Parameters["@fscreenvalue2"].Value;
                fscreenvalue2.Text = screenvalue2.ToString();


                int screenAccpost2 = (int)cmd.Parameters["@fscreenAccpost2"].Value;
                fscreenAccpost2.Text = screenAccpost2.ToString();


                double screenper3 = (double)cmd.Parameters["@fscreenper3"].Value;
                fscreenper3.Text = screenper3.ToString();

                double screenvalue3 = (double)cmd.Parameters["@fscreenvalue3"].Value;
                fscreenvalue3.Text = screenvalue3.ToString();


                int screenAccpost3 = (int)cmd.Parameters["@fscreenAccpost3"].Value;
                fscreenAccpost3.Text = screenAccpost3.ToString();


                double screenper4 = (double)cmd.Parameters["@fscreenper4"].Value;
                fscreenper4.Text = screenper4.ToString();

                double screenvalue4 = (double)cmd.Parameters["@fscreenvalue4"].Value;
                fscreenvalue4.Text = screenvalue4.ToString();


                int screenAccpost4 = (int)cmd.Parameters["@fscreenAccpost4"].Value;
                fscreenAccpost4.Text = screenAccpost4.ToString();


                double screenper5 = (double)cmd.Parameters["@fscreenper5"].Value;
                fscreenper5.Text = screenper5.ToString();

                double screenvalue5 = (double)cmd.Parameters["@fscreenvalue5"].Value;
                fscreenvalue5.Text = screenvalue5.ToString();


                int screenAccpost5 = (int)cmd.Parameters["@fscreenAccpost5"].Value;
                fscreenAccpost5.Text = screenAccpost5.ToString();


                double screenper6 = (double)cmd.Parameters["@fscreenper6"].Value;
                fscreenper6.Text = screenper6.ToString();

                double screenvalue6 = (double)cmd.Parameters["@fscreenvalue6"].Value;
                fscreenvalue6.Text = screenvalue6.ToString();


                int screenAccpost6 = (int)cmd.Parameters["@fscreenAccpost6"].Value;
                fscreenAccpost6.Text = screenAccpost6.ToString();


                double screenper7 = (double)cmd.Parameters["@fscreenper7"].Value;
                fscreenper7.Text = screenper7.ToString();

                double screenvalue7 = (double)cmd.Parameters["@fscreenvalue7"].Value;
                fscreenvalue7.Text = screenvalue7.ToString();


                int screenAccpost7 = (int)cmd.Parameters["@fscreenAccpost7"].Value;
                fscreenAccpost7.Text = screenAccpost7.ToString();


                double screenper8 = (double)cmd.Parameters["@fscreenper8"].Value;
                fscreenper8.Text = screenper8.ToString();

                double screenvalue8 = (double)cmd.Parameters["@fscreenvalue8"].Value;
                fscreenvalue8.Text = screenvalue8.ToString();


                int screenAccpost8 = (int)cmd.Parameters["@fscreenAccpost8"].Value;
                fscreenAccpost8.Text = screenAccpost8.ToString();


                double screenper9 = (double)cmd.Parameters["@fscreenper9"].Value;
                fscreenper9.Text = screenper9.ToString();

                double screenvalue9 = (double)cmd.Parameters["@fscreenvalue9"].Value;
                fscreenvalue9.Text = screenvalue9.ToString();


                int screenAccpost9 = (int)cmd.Parameters["@fscreenAccpost9"].Value;
                fscreenAccpost9.Text = screenAccpost9.ToString();


                double screenper10 = (double)cmd.Parameters["@fscreenper10"].Value;
                fscreenper10.Text = screenper10.ToString();

                double screenvalue10 = (double)cmd.Parameters["@fscreenvalue10"].Value;
                fscreenvalue10.Text = screenvalue10.ToString();


                int screenAccpost10 = (int)cmd.Parameters["@fscreenAccpost10"].Value;
                fscreenAccpost10.Text = screenAccpost10.ToString();

                double screenper11 = (double)cmd.Parameters["@fscreenper11"].Value;
                fscreenper11.Text = screenper11.ToString();

                double screenvalue11 = (double)cmd.Parameters["@fscreenvalue11"].Value;
                fscreenvalue11.Text = screenvalue11.ToString();


                int screenAccpost11 = (int)cmd.Parameters["@fscreenAccpost11"].Value;
                fscreenAccpost11.Text = screenAccpost11.ToString();

                double screenper12 = (double)cmd.Parameters["@fscreenper12"].Value;
                fscreenper12.Text = screenper12.ToString();

                double screenvalue12 = (double)cmd.Parameters["@fscreenvalue12"].Value;
                fscreenvalue12.Text = screenvalue12.ToString();


                int screenAccpost12 = (int)cmd.Parameters["@fscreenAccpost12"].Value;
                fscreenAccpost12.Text = screenAccpost12.ToString();

                double screenper13 = (double)cmd.Parameters["@fscreenper13"].Value;
                fscreenper13.Text = screenper13.ToString();

                double screenvalue13 = (double)cmd.Parameters["@fscreenvalue13"].Value;
                fscreenvalue13.Text = screenvalue13.ToString();


                int screenAccpost13 = (int)cmd.Parameters["@fscreenAccpost13"].Value;
                fscreenAccpost13.Text = screenAccpost13.ToString();

                double screenper14 = (double)cmd.Parameters["@fscreenper14"].Value;
                fscreenper14.Text = screenper14.ToString();

                double screenvalue14 = (double)cmd.Parameters["@fscreenvalue14"].Value;
                fscreenvalue14.Text = screenvalue14.ToString();


                int screenAccpost14 = (int)cmd.Parameters["@fscreenAccpost14"].Value;
                fscreenAccpost14.Text = screenAccpost14.ToString();

                double screenper15 = (double)cmd.Parameters["@fscreenper15"].Value;
                fscreenper15.Text = screenper15.ToString();

                double screenvalue15 = (double)cmd.Parameters["@fscreenvalue15"].Value;
                fscreenvalue15.Text = screenvalue15.ToString();


                int screenAccpost15 = (int)cmd.Parameters["@fscreenAccpost15"].Value;
                fscreenAccpost15.Text = screenAccpost15.ToString();

                double screenper16 = (double)cmd.Parameters["@fscreenper16"].Value;
                fscreenper16.Text = screenper16.ToString();

                double screenvalue16 = (double)cmd.Parameters["@fscreenvalue16"].Value;
                fscreenvalue16.Text = screenvalue16.ToString();


                int screenAccpost16 = (int)cmd.Parameters["@fscreenAccpost16"].Value;
                fscreenAccpost16.Text = screenAccpost16.ToString();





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

        public bool Deletescreenfooter(int mid)
        {


            
             //delete the data in table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from dbo.fl_screenfooter where fscreenid=" + mid + "";
                SqlCommand cmd = new SqlCommand(sqlqry, con);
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



        public  int insertfinancialyearsetting(String fvno, int fvind,int ffinid, String fprefix, String fsuffix, int billwiseadjustment)
        {

             int id = 0;

            try
            {
                


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Insertfinancialyearsetting]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fvno", fvno);
                cmd.Parameters.AddWithValue("@fvind", fvind);
                cmd.Parameters.AddWithValue("@ffinid", ffinid);
                cmd.Parameters.AddWithValue("@fprefix", fprefix);
                cmd.Parameters.AddWithValue("@fsuffix", fsuffix);
                cmd.Parameters.AddWithValue("@billwiseadjustment", billwiseadjustment);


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



        public bool updatefinancialyearsetting(int masid, String fvno, int fvind,int ffinid, String fprefix, String fsuffix, int billwiseadjustment)
        {

               try
            {
                


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Updatefinancialyearsetting]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                
                cmd.Parameters.AddWithValue("@fvno", fvno);
                cmd.Parameters.AddWithValue("@fvind", fvind);
                cmd.Parameters.AddWithValue("@ffinid", ffinid);
                cmd.Parameters.AddWithValue("@fprefix", fprefix);
                cmd.Parameters.AddWithValue("@fsuffix", fsuffix);
                cmd.Parameters.AddWithValue("@billwiseadjustment", billwiseadjustment);



               

           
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

        public  bool Getfinancialyearsetting(TextBox  fmid, TextBox fvno, int  fvind,int  ffinid, TextBox fprefix, TextBox fsuffix, ComboBox billwiseadjustment)
        {

             try
            {
               


                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getfinancialyearsetting]";
                cmd.Parameters.AddWithValue("@fvind", fvind);
                cmd.Parameters.AddWithValue("@ffinid", ffinid);

                cmd.Parameters.Add("@fmasid", SqlDbType.Int);
                cmd.Parameters["@fmasid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fvno", SqlDbType.VarChar, 100);
                cmd.Parameters["@fvno"].Direction = ParameterDirection.Output;

                //cmd.Parameters.Add("@fvind", SqlDbType.Int);
                //cmd.Parameters["@fvind"].Direction = ParameterDirection.Output;

                //cmd.Parameters.Add("@ffinid", SqlDbType.Int);
                //cmd.Parameters["@ffinid"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fprefix", SqlDbType.VarChar, 10);
                cmd.Parameters["@fprefix"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fsuffix", SqlDbType.VarChar, 10);
                cmd.Parameters["@fsuffix"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@billwiseadjustment", SqlDbType.Int);
                cmd.Parameters["@billwiseadjustment"].Direction = ParameterDirection.Output;

               
               

                cmd.ExecuteNonQuery();

                int masid = (int)cmd.Parameters["@fmasid"].Value;
                fmid.Text = masid.ToString();




                String vno = (string)cmd.Parameters["@fvno"].Value;
                fvno.Text = vno;


                //int vind = (int)cmd.Parameters["@fvind"].Value;
                //fvind.SelectedValue = vind.ToString();

                //int finid = (int)cmd.Parameters["@ffinid"].Value;
                //ffinid.SelectedValue = finid.ToString();


                String prefix = (string)cmd.Parameters["@fprefix"].Value;
                fprefix.Text = prefix;


                String suffix = (string)cmd.Parameters["@fsuffix"].Value;
                fsuffix.Text = suffix;

                int fbillwiseadjustment = (int)cmd.Parameters["@billwiseadjustment"].Value;
                billwiseadjustment.SelectedIndex = fbillwiseadjustment;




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
        public bool Deletefinancialyearsetting(int mid)
        {



            //delete the data in table
            String sqlqry = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from dbo.fl_financialyearsetting where fmasterid=" + mid + "";
                SqlCommand cmd = new SqlCommand(sqlqry, con);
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

        public bool LoadFinancialYear(ComboBox cmb)
        {


            try
            {

                con = connget.Getcompanyconnection();

                // SqlDataAdapter da = new SqlDataAdapter("SELECT name FROM sys.databases where name like'Manishee%' order by name", con);

                SqlDataAdapter da = new SqlDataAdapter("select name,id from flview_financialYearmastersearch order by name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "name";
                cmb.ValueMember = "id";
                cmb.SelectedValue = 1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }

        public bool LoadVoucherType(ComboBox cmb)
        {
            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select fvouchertype,fvouchername from fl_vouchertypes order by fvouchername", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cmb.DataSource = dt;

                cmb.DisplayMember = "fvouchername";
                cmb.ValueMember = "fvouchertype";

                cmb.SelectedIndex = -1;

                con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public bool LoadVoucherTypeDGV(DataGridView dgv, DataTable cdt, CheckBox chk)
        {
            try
            {

                con = connget.Getcompanyconnection();



                SqlDataAdapter da = new SqlDataAdapter("select Name,mid from flview_costcentermaster where GrpChk=0 and mid<>0 order by Name", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                int flag = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    var row1 = new DataGridViewRow();
                    dgv.Rows.Add(row1);

                    String Name = dt.Rows[i]["Name"].ToString();
                    String mid = dt.Rows[i]["mid"].ToString();

                    var rows = cdt.Select("fcostcenterid=" + mid + "");
                    if (rows.Length == 1)
                    {

                        String vno = rows[0].Field<String>("fvno");

                        dgv.Rows[i].Cells[2].Value = vno;

                        String prefix = rows[0].Field<String>("fprefix");

                        dgv.Rows[i].Cells[3].Value = prefix;

                        String suffix = rows[0].Field<String>("fsuffix");

                        dgv.Rows[i].Cells[4].Value = suffix;

                        int billajustment = rows[0].Field<int>("billwiseadjustment");

                        dgv.Rows[i].Cells[5].Value = billajustment;

                        int fcostcenterflag = rows[0].Field<int>("fcostcenterflag");

                        if (flag == 0)
                        {
                            if (fcostcenterflag == 1)
                            {
                                chk.Checked = true;
                                flag = 1;
                            }
                        }
                        
                    }

                    dgv.Rows[i].Cells[0].Value = i+1;
                   
                    dgv.Rows[i].Cells[1].Value = Name;
                    dgv.Rows[i].Cells[6].Value = mid;
                }

                 con.Close();

                return true;
            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }

        public DataTable LoadVoucherDetailsForCostcenter(int fvind, int ffinid)
        {
            DataTable dt = new DataTable();
            try
            {

                con = connget.Getcompanyconnection();//new

                SqlDataAdapter da = new SqlDataAdapter("select fvno,fprefix,fsuffix,billwiseadjustment,fcostcenterid,fcostcenterflag from fl_financialyearsetting1 where fvind=" + fvind + " and ffinid=" + ffinid + "", con);

                da.Fill(dt);

                con.Close();

                return dt;
            }

            catch (Exception E)
            {
                con.Close();

                return dt;

            }
        }


        public int insertfinancialyearsetting1(String fvno, int fvind, int ffinid, String fprefix, String fsuffix, int billwiseadjustment, int costcenterid, int costcenterflag)
        {

            int id = 0;

            try
            {



                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Insertfinancialyearsetting1]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fvno", fvno);
                cmd.Parameters.AddWithValue("@fvind", fvind);
                cmd.Parameters.AddWithValue("@ffinid", ffinid);
                cmd.Parameters.AddWithValue("@fprefix", fprefix);
                cmd.Parameters.AddWithValue("@fsuffix", fsuffix);
                cmd.Parameters.AddWithValue("@billwiseadjustment", billwiseadjustment);
                cmd.Parameters.AddWithValue("@fcostcenterid", costcenterid);
                cmd.Parameters.AddWithValue("@fcostcenterflag", costcenterflag);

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

                    //MessageBox.Show("Not Saved, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                   // MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }

                return 0;

            }
        }


        public bool UpdateFinancialSetting1Flag(int vind,int ffinid)
        {

            String sqlqry = "";

            try
            {
                con = connget.Getcompanyconnection();



                sqlqry = "if exists(select * from fl_financialyearsetting1 where fvind=" + vind + " and ffinid=" + ffinid + ") update fl_financialyearsetting1 set fcostcenterflag=0 where fvind=" + vind + " and ffinid=" + ffinid + " ";

               

                SqlCommand cmd = new SqlCommand(sqlqry, con);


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


       // fl_salesinvoicecustom

        public int insertcustomheader(int fcustomid, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, String fcustom10, String fcustom11, String fcustom12, String fcustom13, String fcustom14, String fcustom15, String fcustom16, String fcustom17, String fcustom18, String fcustom19, String fcustom20, String fcustom21, String fcustom22, String fcustom23, String fcustom24, String fcustom25, String fcustom26, String fcustom27, String fcustom28, String fcustom29, String fcustom30)
        {

            int id = 0;

            try
            {



                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Insertcustomheader ]";
                cmd.Parameters.AddWithValue("@fcustomid", fcustomid);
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
                cmd.Parameters.AddWithValue("@fcustom11", fcustom11);
                cmd.Parameters.AddWithValue("@fcustom12", fcustom12);
                cmd.Parameters.AddWithValue("@fcustom13", fcustom13);
                cmd.Parameters.AddWithValue("@fcustom14", fcustom14);
                cmd.Parameters.AddWithValue("@fcustom15", fcustom15);
                cmd.Parameters.AddWithValue("@fcustom16", fcustom16);
                cmd.Parameters.AddWithValue("@fcustom17", fcustom17);
                cmd.Parameters.AddWithValue("@fcustom18", fcustom18);
                cmd.Parameters.AddWithValue("@fcustom19", fcustom19);
                cmd.Parameters.AddWithValue("@fcustom20", fcustom20);
                cmd.Parameters.AddWithValue("@fcustom21", fcustom21);
                cmd.Parameters.AddWithValue("@fcustom22", fcustom22);
                cmd.Parameters.AddWithValue("@fcustom23", fcustom23);
                cmd.Parameters.AddWithValue("@fcustom24", fcustom24);
                cmd.Parameters.AddWithValue("@fcustom25", fcustom25);
                cmd.Parameters.AddWithValue("@fcustom26", fcustom26);
                cmd.Parameters.AddWithValue("@fcustom27", fcustom27);
                cmd.Parameters.AddWithValue("@fcustom28", fcustom28);
                cmd.Parameters.AddWithValue("@fcustom29", fcustom29);
                cmd.Parameters.AddWithValue("@fcustom30", fcustom30);




                // cmd.Parameters.Add("@fcustomid", SqlDbType.Int);
                // cmd.Parameters["@fcustomid"].Direction = ParameterDirection.Output;

                //SqlParameter returnParameter = cmd.Parameters.Add("@fcustomid", SqlDbType.Int);
                //returnParameter.Direction = ParameterDirection.ReturnValue;

                cmd.Parameters.Add("@statusid", SqlDbType.Int);
                cmd.Parameters["@statusid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@statusid", SqlDbType.Int);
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



        //public bool updatesalesinvoicecustom(int masid, String fcustom1, String fcustom2, String fcustom3, String fcustom4, String fcustom5, String fcustom6, String fcustom7, String fcustom8, String fcustom9, String fcustom10, String fcustom11, String fcustom12, String fcustom13, String fcustom14, String fcustom15, String fcustom16, String fcustom17, String fcustom18, String fcustom19, String fcustom20, String fcustom21, String fcustom22, String fcustom23, String fcustom24, String fcustom25, String fcustom26, String fcustom27, String fcustom28, String fcustom29, String fcustom30)
        //  {

        //        try
        //    {
                


        //        con = connget.Getcompanyconnection();
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.Connection = con;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = "[dbo].[Updatecustomheader]";
        //        cmd.Parameters.AddWithValue("@fcustomid", masid);

        //        cmd.Parameters.AddWithValue("@fcustom1", fcustom1);
        //        cmd.Parameters.AddWithValue("@fcustom2", fcustom2);
        //        cmd.Parameters.AddWithValue("@fcustom3", fcustom3);
        //        cmd.Parameters.AddWithValue("@fcustom4", fcustom4);
        //        cmd.Parameters.AddWithValue("@fcustom5", fcustom5);
        //        cmd.Parameters.AddWithValue("@fcustom6", fcustom6);
        //        cmd.Parameters.AddWithValue("@fcustom7", fcustom7);
        //        cmd.Parameters.AddWithValue("@fcustom8", fcustom8);
        //        cmd.Parameters.AddWithValue("@fcustom9", fcustom9);
        //        cmd.Parameters.AddWithValue("@fcustom10", fcustom10);
        //        cmd.Parameters.AddWithValue("@fcustom11", fcustom11);
        //        cmd.Parameters.AddWithValue("@fcustom12", fcustom12);
        //        cmd.Parameters.AddWithValue("@fcustom13", fcustom13);
        //        cmd.Parameters.AddWithValue("@fcustom14", fcustom14);
        //        cmd.Parameters.AddWithValue("@fcustom15", fcustom15);
        //        cmd.Parameters.AddWithValue("@fcustom16", fcustom16);
        //        cmd.Parameters.AddWithValue("@fcustom17", fcustom17);
        //        cmd.Parameters.AddWithValue("@fcustom18", fcustom18);
        //        cmd.Parameters.AddWithValue("@fcustom19", fcustom19);
        //        cmd.Parameters.AddWithValue("@fcustom20", fcustom20);
        //        cmd.Parameters.AddWithValue("@fcustom21", fcustom21);
        //        cmd.Parameters.AddWithValue("@fcustom22", fcustom22);
        //        cmd.Parameters.AddWithValue("@fcustom23", fcustom23);
        //        cmd.Parameters.AddWithValue("@fcustom24", fcustom24);
        //        cmd.Parameters.AddWithValue("@fcustom25", fcustom25);
        //        cmd.Parameters.AddWithValue("@fcustom26", fcustom26);
        //        cmd.Parameters.AddWithValue("@fcustom27", fcustom27);
        //        cmd.Parameters.AddWithValue("@fcustom28", fcustom28);
        //        cmd.Parameters.AddWithValue("@fcustom29", fcustom29);
        //        cmd.Parameters.AddWithValue("@fcustom30", fcustom30);



               

           
        //        cmd.Parameters.Add("@status", SqlDbType.Int);
        //        cmd.Parameters["@status"].Direction = ParameterDirection.Output;



        //        cmd.ExecuteNonQuery();




        //        int stat = (int)cmd.Parameters["@status"].Value;

        //        con.Close();

        //        return true;
        //    }

        //    catch (Exception E)
        //    {

        //        MessageBox.Show("" + E);

        //        con.Close();

        //        return false;

        //    }

        //}


        //public String Getcustomheader(int fmid)
        //{
        //    try
        //    {



        //        con = connget.Getcompanyconnection();
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.Connection = con;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = "[dbo].[Getcustomheader]";
        //        cmd.Parameters.AddWithValue("@fmasid", fmid);

        //        cmd.Parameters.Add("@fcustom1", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom1"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom2", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom2"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom3", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom3"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom4", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom4"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom5", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom5"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom6", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom6"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom7", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom7"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom8", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom8"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom9", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom9"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom10", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom10"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom11", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom11"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom12", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom12"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom13", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom13"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom14", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom14"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom15", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom15"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom16", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom16"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom17", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom17"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom18", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom18"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom19", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom19"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom20", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom20"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom21", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom21"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom22", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom22"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom23", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom23"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom24", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom24"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom25", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom25"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom26", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom26"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom27", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom27"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom28", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom28"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom29", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom29"].Direction = ParameterDirection.Output;

        //        cmd.Parameters.Add("@fcustom30", SqlDbType.VarChar, 2000);
        //        cmd.Parameters["@fcustom30"].Direction = ParameterDirection.Output;





        //        cmd.ExecuteNonQuery();




        //        String custom1 = (string)cmd.Parameters["@fcustom1"].Value;

        //        String custom2 = (string)cmd.Parameters["@fcustom2"].Value;
                
        //        String custom3 = (string)cmd.Parameters["@fcustom3"].Value;
                
        //        String custom4 = (string)cmd.Parameters["@fcustom4"].Value;

        //        String custom5 = (string)cmd.Parameters["@fcustom5"].Value;

        //        String custom6 = (string)cmd.Parameters["@fcustom6"].Value;
               
        //        String custom7 = (string)cmd.Parameters["@fcustom7"].Value;
               
        //        String custom8 = (string)cmd.Parameters["@fcustom8"].Value;
                
        //        String custom9 = (string)cmd.Parameters["@fcustom9"].Value;
                
        //        String custom10 = (string)cmd.Parameters["@fcustom10"].Value;
                
        //        String custom11 = (string)cmd.Parameters["@fcustom11"].Value;
                
        //        String custom12 = (string)cmd.Parameters["@fcustom12"].Value;
                
        //        String custom13 = (string)cmd.Parameters["@fcustom13"].Value;
                
        //        String custom14 = (string)cmd.Parameters["@fcustom14"].Value;
                
        //        String custom15 = (string)cmd.Parameters["@fcustom15"].Value;
                
        //        String custom16 = (string)cmd.Parameters["@fcustom16"].Value;
                
        //        String custom17 = (string)cmd.Parameters["@fcustom17"].Value;
                
        //        String custom18 = (string)cmd.Parameters["@fcustom18"].Value;
                
        //        String custom19 = (string)cmd.Parameters["@fcustom19"].Value;
               
        //        String custom20 = (string)cmd.Parameters["@fcustom20"].Value;
               
        //        String custom21 = (string)cmd.Parameters["@fcustom21"].Value;
                
        //        String custom22 = (string)cmd.Parameters["@fcustom22"].Value;
                
        //        String custom23 = (string)cmd.Parameters["@fcustom23"].Value;
                
        //        String custom24 = (string)cmd.Parameters["@fcustom24"].Value;
                
        //        String custom25 = (string)cmd.Parameters["@fcustom25"].Value;
                
        //        String custom26 = (string)cmd.Parameters["@fcustom26"].Value;
              
        //        String custom27 = (string)cmd.Parameters["@fcustom27"].Value;
                
        //        String custom28 = (string)cmd.Parameters["@fcustom28"].Value;
                
        //        String custom29 = (string)cmd.Parameters["@fcustom29"].Value;
                
        //        String custom30 = (string)cmd.Parameters["@fcustom30"].Value;
               


        //        String cusheader = "";

        //        cusheader = cusheader + "fcustom1=" + custom1 + ",";
        //        cusheader = cusheader + "fcustom2=" + custom2 + ",";
        //        cusheader = cusheader + "fcustom3=" + custom3 + ",";
        //        cusheader = cusheader + "fcustom4=" + custom4 + ",";
        //        cusheader = cusheader + "fcustom5=" + custom5 + ",";
        //        cusheader = cusheader + "fcustom6=" + custom6 + ",";
        //        cusheader = cusheader + "fcustom7=" + custom7 + ",";
        //        cusheader = cusheader + "fcustom8=" + custom8 + ",";
        //        cusheader = cusheader + "fcustom9=" + custom9 + ",";
        //        cusheader = cusheader + "fcustom10=" + custom10 + ",";
        //        cusheader = cusheader + "fcustom11=" + custom11 + ",";
        //        cusheader = cusheader + "fcustom12=" + custom12 + ",";
        //        cusheader = cusheader + "fcustom13=" + custom13 + ",";
        //        cusheader = cusheader + "fcustom14=" + custom14 + ",";
        //        cusheader = cusheader + "fcustom15=" + custom15 + ",";
        //        cusheader = cusheader + "fcustom16=" + custom16 + ",";
        //        cusheader = cusheader + "fcustom17=" + custom17 + ",";
        //        cusheader = cusheader + "fcustom18=" + custom18 + ",";
        //        cusheader = cusheader + "fcustom19=" + custom19 + ",";
        //        cusheader = cusheader + "fcustom20=" + custom20 + ",";
        //        cusheader = cusheader + "fcustom21=" + custom21 + ",";
        //        cusheader = cusheader + "fcustom22=" + custom22 + ",";
        //        cusheader = cusheader + "fcustom23=" + custom23 + ",";
        //        cusheader = cusheader + "fcustom24=" + custom24 + ",";
        //        cusheader = cusheader + "fcustom25=" + custom25 + ",";
        //        cusheader = cusheader + "fcustom26=" + custom26 + ",";
        //        cusheader = cusheader + "fcustom27=" + custom27 + ",";
        //        cusheader = cusheader + "fcustom28=" + custom28 + ",";
        //        cusheader = cusheader + "fcustom29=" + custom29 + ",";
        //        cusheader = cusheader + "fcustom30=" + custom30 + ",";





        //        //   MessageBox.Show(cusheader);

        //        con.Close();

        //        return cusheader;
        //    }

        //    catch (Exception E)
        //    {

        //        MessageBox.Show("" + E);

        //        con.Close();

        //        return "";

        //    }

        //}



        //public  bool Deletesalesinvoicecustom(int mid)
        //{
        //    //delete the data in table
        //    String sqlqry = "";
        //    try
        //    {
        //        con = connget.Getcompanyconnection();
        //        sqlqry = "delete from dbo.fl_customheader where fcustomid=" + mid + "";
        //        SqlCommand cmd = new SqlCommand(sqlqry, con);
        //        cmd.ExecuteNonQuery();
        //        con.Close();
        //        return true;
        //    }
        //    catch (Exception E)
        //    {
        //        con.Close();
        //        return false;

        //    }


        //}


        //insert attach
        //public int insertattachheader(int fattid, byte[] fimage1, byte[] fimage2, byte[] fimage3, byte[] fimage4, byte[] fimage5)
        //{

        //    int id = 0;

        //    try
        //    {



        //        con = connget.Getcompanyconnection();
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.Connection = con;
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.CommandText = "[dbo].[Insertattachheader]";
        //        cmd.Parameters.AddWithValue("@fattid", fattid);
        //        cmd.Parameters.AddWithValue("@fimage1", fimage1);
        //        cmd.Parameters.AddWithValue("@fimage2", fimage2);
        //        cmd.Parameters.AddWithValue("@fimage3", fimage3);
        //        cmd.Parameters.AddWithValue("@fimage4", fimage4);
        //        cmd.Parameters.AddWithValue("@fimage5", fimage5);




        //        //cmd.Parameters.Add("@fattid", SqlDbType.Int);
        //        //cmd.Parameters["@fattid"].Direction = ParameterDirection.Output;

        //        //SqlParameter returnParameter = cmd.Parameters.Add("@fattid", SqlDbType.Int);
        //        //returnParameter.Direction = ParameterDirection.ReturnValue;

        //        cmd.Parameters.Add("@statusid ", SqlDbType.Int);
        //        cmd.Parameters["@statusid "].Direction = ParameterDirection.Output;

        //        SqlParameter returnParameter = cmd.Parameters.Add("@statusid ", SqlDbType.Int);
        //        returnParameter.Direction = ParameterDirection.ReturnValue;

        //        cmd.ExecuteNonQuery();

        //        id = (int)returnParameter.Value;



        //        con.Close();

        //        return id;
        //    }

        //    catch (SqlException E)
        //    {



        //        con.Close();

        //        if (E.Number == 2627)
        //        {
        //            //Violation of primary key. Handle Exception

        //            MessageBox.Show("Not Saved, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

        //        }
        //        else
        //        {

        //            MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


        //        }

        //        return 0;

        //    }
        //}



        //public bool InsertIDForColumns(int id)
        //{
        //    try
        //    {

        //        con = connget.Getcompanyconnection();

        //        SqlCommand cmd = new SqlCommand("Update fl_data set fcustomid=" + id + ",fscreenid=" + id + ",fcustombid=" + id + ",fbatchid=" + id + " where fbid=" + id + "", con);
        //        cmd.ExecuteNonQuery();


        //        con.Close();

        //        return true;
        //    }

        //    catch (Exception E)
        //    {
        //        con.Close();

        //        return false;

        //    }

        //}


        





        }


          }

        


        
        



        



        

    
        
         

    


        

        


        

        
        
        

        


        

        


        

        

        

    
    



      