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
    interface ISalesInvoice
    {
        //String GetTransactionISettings(int voucherindex);
    }
    class SalesInvoiceClass : ISalesInvoice
    {
        Connection connget = new Connection();
        public SqlConnection con;


        /*public String GetTransactionISettings(int voucherindex)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetSalesInvoiceTransactionSettings]";

                cmd.Parameters.AddWithValue("@fvouindex", voucherindex);

                cmd.Parameters.Add("@fTitle", SqlDbType.VarChar, 100);
                cmd.Parameters["@fTitle"].Direction = ParameterDirection.Output;
                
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

                cmd.Parameters.Add("@fcustom11dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom12dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom13dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom14dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom15dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom16dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom17dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom17dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom18dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom18dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom19dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom19dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom20dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom20dtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom21dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom21dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom22dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom22dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom23dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom23dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom24dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom24dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom25dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom25dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom26dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom26dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom27dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom27dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom28dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom28dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom29dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom29dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom30dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom30dtype"].Direction = ParameterDirection.Output;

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

                cmd.Parameters.Add("@fcustom11View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom12View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom13View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom14View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom15View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom16View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom17View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom17View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom18View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom18View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom19View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom19View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom20View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom20View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom21View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom21View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom22View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom22View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom23View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom23View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom24View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom24View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom25View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom25View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom26View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom26View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom27View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom27View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom28View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom28View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom29View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom29View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom30View", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom30View"].Direction = ParameterDirection.Output;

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

                cmd.Parameters.Add("@fcustom11Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom12Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom13Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom14Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom15Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom16Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom17Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom17Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom18Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom18Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom19Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom19Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom20Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom20Text"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom21Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom21Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom22Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom22Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom23Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom23Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom24Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom24Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom25Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom25Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom26Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom26Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom27Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom27Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom28Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom28Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom29Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom29Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fcustom30Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom30Text"].Direction = ParameterDirection.Output;

              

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



                cmd.Parameters.Add("@fdebitAccdef", SqlDbType.Int);
                cmd.Parameters["@fdebitAccdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fdebitAccview", SqlDbType.Int);
                cmd.Parameters["@fdebitAccview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditAccdef", SqlDbType.Int);
                cmd.Parameters["@fcreditAccdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcreditAccview", SqlDbType.Int);
                cmd.Parameters["@fcreditAccview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenterdef", SqlDbType.Int);
                cmd.Parameters["@fcostcenterdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenterview", SqlDbType.Int);
                cmd.Parameters["@fcostcenterview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehousedef", SqlDbType.Int);
                cmd.Parameters["@fwarehousedef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehouseview", SqlDbType.Int);
                cmd.Parameters["@fwarehouseview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpaymenttermsdef", SqlDbType.Int);
                cmd.Parameters["@fpaymenttermsdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpaymenttermsview", SqlDbType.Int);
                cmd.Parameters["@fpaymenttermsview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcurrencydef", SqlDbType.Int);
                cmd.Parameters["@fcurrencydef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcurrencyview", SqlDbType.Int);
                cmd.Parameters["@fcurrencyview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fplaceofsupplydef", SqlDbType.Int);
                cmd.Parameters["@fplaceofsupplydef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fplaceofsupplyview", SqlDbType.Int);
                cmd.Parameters["@fplaceofsupplyview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fshiptodef", SqlDbType.Int);
                cmd.Parameters["@fshiptodef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fshiptoview", SqlDbType.Int);
                cmd.Parameters["@fshiptoview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustomerorderno", SqlDbType.Int);
                cmd.Parameters["@fcustomerorderno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@forderdate", SqlDbType.Int);
                cmd.Parameters["@forderdate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fupdatestockdef", SqlDbType.Int);
                cmd.Parameters["@fupdatestockdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fupdatestockview", SqlDbType.Int);
                cmd.Parameters["@fupdatestockview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmakereceiptdef", SqlDbType.Int);
                cmd.Parameters["@fmakereceiptdef"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fmakereceiptview", SqlDbType.Int);
                cmd.Parameters["@fmakereceiptview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finvoicedate", SqlDbType.Int);
                cmd.Parameters["@finvoicedate"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finvoiceno", SqlDbType.Int);
                cmd.Parameters["@finvoiceno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fupdatefinance", SqlDbType.Int);
                cmd.Parameters["@fupdatefinance"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fupdateinventory", SqlDbType.Int);
                cmd.Parameters["@fupdateinventory"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@flinewiseAcc", SqlDbType.Int);
                cmd.Parameters["@flinewiseAcc"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcostcenterplace", SqlDbType.Int);
                cmd.Parameters["@fcostcenterplace"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fwarehouseplace", SqlDbType.Int);
                cmd.Parameters["@fwarehouseplace"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom2DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom3DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom4DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom5DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom6DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom7DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom8DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom9DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom10DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom12DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom13DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom14DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom15DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom16DBname", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16DBname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom2DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom3DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom4DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom5DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom6DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom7DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom8DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom9DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom10DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom12DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom13DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom14DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom15DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15DBview"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom16DBview", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16DBview"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@fcustom1DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom1DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom2DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom2DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom3DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom3DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom4DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom4DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom5DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom5DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom6DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom6DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom7DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom7DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom8DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom8DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom9DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom9DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom10DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom10DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom11DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom12DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom12DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom13DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom13DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom14DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom14DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom15DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom15DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom16DBText", SqlDbType.VarChar, 100);
                cmd.Parameters["@fcustom16DBText"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom1Index", SqlDbType.Int);
                cmd.Parameters["@fcustom1Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom2Index", SqlDbType.Int);
                cmd.Parameters["@fcustom2Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom3Index", SqlDbType.Int);
                cmd.Parameters["@fcustom3Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom4Index", SqlDbType.Int);
                cmd.Parameters["@fcustom4Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom5Index", SqlDbType.Int);
                cmd.Parameters["@fcustom5Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom6Index", SqlDbType.Int);
                cmd.Parameters["@fcustom6Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom7Index", SqlDbType.Int);
                cmd.Parameters["@fcustom7Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom8Index", SqlDbType.Int);
                cmd.Parameters["@fcustom8Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom9Index", SqlDbType.Int);
                cmd.Parameters["@fcustom9Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom10Index", SqlDbType.Int);
                cmd.Parameters["@fcustom10Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom11Index", SqlDbType.Int);
                cmd.Parameters["@fcustom11Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom12Index", SqlDbType.Int);
                cmd.Parameters["@fcustom12Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom13Index", SqlDbType.Int);
                cmd.Parameters["@fcustom13Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom14Index", SqlDbType.Int);
                cmd.Parameters["@fcustom14Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom15Index", SqlDbType.Int);
                cmd.Parameters["@fcustom15Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fcustom16Index", SqlDbType.Int);
                cmd.Parameters["@fcustom16Index"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@froundoffauto", SqlDbType.Int);
                cmd.Parameters["@froundoffauto"].Direction = ParameterDirection.Output;


                cmd.ExecuteNonQuery();




                String fTitle = (string)cmd.Parameters["@fTitle"].Value;
                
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
                String fcustom11dtype = (string)cmd.Parameters["@fcustom11dtype"].Value;
                String fcustom12dtype = (string)cmd.Parameters["@fcustom12dtype"].Value;
                String fcustom13dtype = (string)cmd.Parameters["@fcustom13dtype"].Value;
                String fcustom14dtype = (string)cmd.Parameters["@fcustom14dtype"].Value;
                String fcustom15dtype = (string)cmd.Parameters["@fcustom15dtype"].Value;
                String fcustom16dtype = (string)cmd.Parameters["@fcustom16dtype"].Value;
                String fcustom17dtype = (string)cmd.Parameters["@fcustom17dtype"].Value;
                String fcustom18dtype = (string)cmd.Parameters["@fcustom18dtype"].Value;
                String fcustom19dtype = (string)cmd.Parameters["@fcustom19dtype"].Value;
                String fcustom20dtype = (string)cmd.Parameters["@fcustom20dtype"].Value;
                String fcustom21dtype = (string)cmd.Parameters["@fcustom21dtype"].Value;
                String fcustom22dtype = (string)cmd.Parameters["@fcustom22dtype"].Value;
                String fcustom23dtype = (string)cmd.Parameters["@fcustom23dtype"].Value;
                String fcustom24dtype = (string)cmd.Parameters["@fcustom24dtype"].Value;
                String fcustom25dtype = (string)cmd.Parameters["@fcustom25dtype"].Value;
                String fcustom26dtype = (string)cmd.Parameters["@fcustom26dtype"].Value;
                String fcustom27dtype = (string)cmd.Parameters["@fcustom27dtype"].Value;
                String fcustom28dtype = (string)cmd.Parameters["@fcustom28dtype"].Value;
                String fcustom29dtype = (string)cmd.Parameters["@fcustom29dtype"].Value;
                String fcustom30dtype = (string)cmd.Parameters["@fcustom30dtype"].Value;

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

                String fcustom11View = (string)cmd.Parameters["@fcustom11View"].Value;
                String fcustom12View = (string)cmd.Parameters["@fcustom12View"].Value;
                String fcustom13View = (string)cmd.Parameters["@fcustom13View"].Value;
                String fcustom14View = (string)cmd.Parameters["@fcustom14View"].Value;
                String fcustom15View = (string)cmd.Parameters["@fcustom15View"].Value;
                String fcustom16View = (string)cmd.Parameters["@fcustom16View"].Value;
                String fcustom17View = (string)cmd.Parameters["@fcustom17View"].Value;
                String fcustom18View = (string)cmd.Parameters["@fcustom18View"].Value;
                String fcustom19View = (string)cmd.Parameters["@fcustom19View"].Value;
                String fcustom20View = (string)cmd.Parameters["@fcustom20View"].Value;

                String fcustom21View = (string)cmd.Parameters["@fcustom21View"].Value;
                String fcustom22View = (string)cmd.Parameters["@fcustom22View"].Value;
                String fcustom23View = (string)cmd.Parameters["@fcustom23View"].Value;
                String fcustom24View = (string)cmd.Parameters["@fcustom24View"].Value;
                String fcustom25View = (string)cmd.Parameters["@fcustom25View"].Value;
                String fcustom26View = (string)cmd.Parameters["@fcustom26View"].Value;
                String fcustom27View = (string)cmd.Parameters["@fcustom27View"].Value;
                String fcustom28View = (string)cmd.Parameters["@fcustom28View"].Value;
                String fcustom29View = (string)cmd.Parameters["@fcustom29View"].Value;
                String fcustom30View = (string)cmd.Parameters["@fcustom30View"].Value;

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

                String fcustom11Text = (string)cmd.Parameters["@fcustom11Text"].Value;
                String fcustom12Text = (string)cmd.Parameters["@fcustom12Text"].Value;
                String fcustom13Text = (string)cmd.Parameters["@fcustom13Text"].Value;
                String fcustom14Text = (string)cmd.Parameters["@fcustom14Text"].Value;
                String fcustom15Text = (string)cmd.Parameters["@fcustom15Text"].Value;
                String fcustom16Text = (string)cmd.Parameters["@fcustom16Text"].Value;
                String fcustom17Text = (string)cmd.Parameters["@fcustom17Text"].Value;
                String fcustom18Text = (string)cmd.Parameters["@fcustom18Text"].Value;
                String fcustom19Text = (string)cmd.Parameters["@fcustom19Text"].Value;
                String fcustom20Text = (string)cmd.Parameters["@fcustom20Text"].Value;

                String fcustom21Text = (string)cmd.Parameters["@fcustom21Text"].Value;
                String fcustom22Text = (string)cmd.Parameters["@fcustom22Text"].Value;
                String fcustom23Text = (string)cmd.Parameters["@fcustom23Text"].Value;
                String fcustom24Text = (string)cmd.Parameters["@fcustom24Text"].Value;
                String fcustom25Text = (string)cmd.Parameters["@fcustom25Text"].Value;
                String fcustom26Text = (string)cmd.Parameters["@fcustom26Text"].Value;
                String fcustom27Text = (string)cmd.Parameters["@fcustom27Text"].Value;
                String fcustom28Text = (string)cmd.Parameters["@fcustom28Text"].Value;
                String fcustom29Text = (string)cmd.Parameters["@fcustom29Text"].Value;
                String fcustom30Text = (string)cmd.Parameters["@fcustom30Text"].Value;

                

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


                int fdebitAccdef = (int)cmd.Parameters["@fdebitAccdef"].Value;

                int fdebitAccview = (int)cmd.Parameters["@fdebitAccview"].Value;

                int fcreditAccdef = (int)cmd.Parameters["@fcreditAccdef"].Value;

                int fcreditAccview = (int)cmd.Parameters["@fcreditAccview"].Value;

                int fcostcenterdef = (int)cmd.Parameters["@fcostcenterdef"].Value;

                int fcostcenterview = (int)cmd.Parameters["@fcostcenterview"].Value;

                int fwarehousedef = (int)cmd.Parameters["@fwarehousedef"].Value;

                int fwarehouseview = (int)cmd.Parameters["@fwarehouseview"].Value;

                int fpaymenttermsdef = (int)cmd.Parameters["@fpaymenttermsdef"].Value;

                int fpaymenttermsview = (int)cmd.Parameters["@fpaymenttermsview"].Value;

                int fcurrencydef = (int)cmd.Parameters["@fcurrencydef"].Value;

                int fcurrencyview = (int)cmd.Parameters["@fcurrencyview"].Value;

                int fplaceofsupplydef = (int)cmd.Parameters["@fplaceofsupplydef"].Value;

                int fplaceofsupplyview = (int)cmd.Parameters["@fplaceofsupplyview"].Value;

                int fshiptodef = (int)cmd.Parameters["@fshiptodef"].Value;

                int fshiptoview = (int)cmd.Parameters["@fshiptoview"].Value;

                int fcustomerorderno = (int)cmd.Parameters["@fcustomerorderno"].Value;

                int forderdate = (int)cmd.Parameters["@forderdate"].Value;

                int fupdatestockdef = (int)cmd.Parameters["@fupdatestockdef"].Value;

                int fupdatestockview = (int)cmd.Parameters["@fupdatestockview"].Value;

                int fmakereceiptdef = (int)cmd.Parameters["@fmakereceiptdef"].Value;

                int fmakereceiptview = (int)cmd.Parameters["@fmakereceiptview"].Value;

                int finvoicedate = (int)cmd.Parameters["@finvoicedate"].Value;

                int finvoiceno = (int)cmd.Parameters["@finvoiceno"].Value;

                int fupdatefinance = (int)cmd.Parameters["@fupdatefinance"].Value;

                int fupdateinventory = (int)cmd.Parameters["@fupdateinventory"].Value;

                int flinewiseAcc = (int)cmd.Parameters["@flinewiseAcc"].Value;

                int fcostcenterplace = (int)cmd.Parameters["@fcostcenterplace"].Value;

                int fwarehouseplace = (int)cmd.Parameters["@fwarehouseplace"].Value;

                String fcustom1DBname = (string)cmd.Parameters["@fcustom1DBname"].Value;
                String fcustom2DBname = (string)cmd.Parameters["@fcustom2DBname"].Value;
                String fcustom3DBname = (string)cmd.Parameters["@fcustom3DBname"].Value;
                String fcustom4DBname = (string)cmd.Parameters["@fcustom4DBname"].Value;
                String fcustom5DBname = (string)cmd.Parameters["@fcustom5DBname"].Value;
                String fcustom6DBname = (string)cmd.Parameters["@fcustom6DBname"].Value;
                String fcustom7DBname = (string)cmd.Parameters["@fcustom7DBname"].Value;
                String fcustom8DBname = (string)cmd.Parameters["@fcustom8DBname"].Value;
                String fcustom9DBname = (string)cmd.Parameters["@fcustom9DBname"].Value;
                String fcustom10DBname = (string)cmd.Parameters["@fcustom10DBname"].Value;
                String fcustom11DBname = (string)cmd.Parameters["@fcustom11DBname"].Value;
                String fcustom12DBname = (string)cmd.Parameters["@fcustom12DBname"].Value;
                String fcustom13DBname = (string)cmd.Parameters["@fcustom13DBname"].Value;
                String fcustom14DBname = (string)cmd.Parameters["@fcustom14DBname"].Value;
                String fcustom15DBname = (string)cmd.Parameters["@fcustom15DBname"].Value;
                String fcustom16DBname = (string)cmd.Parameters["@fcustom16DBname"].Value;


                String fcustom1DBview = (string)cmd.Parameters["@fcustom1DBview"].Value;
                String fcustom2DBview = (string)cmd.Parameters["@fcustom2DBview"].Value;
                String fcustom3DBview = (string)cmd.Parameters["@fcustom3DBview"].Value;
                String fcustom4DBview = (string)cmd.Parameters["@fcustom4DBview"].Value;
                String fcustom5DBview = (string)cmd.Parameters["@fcustom5DBview"].Value;
                String fcustom6DBview = (string)cmd.Parameters["@fcustom6DBview"].Value;
                String fcustom7DBview = (string)cmd.Parameters["@fcustom7DBview"].Value;
                String fcustom8DBview = (string)cmd.Parameters["@fcustom8DBview"].Value;
                String fcustom9DBview = (string)cmd.Parameters["@fcustom9DBview"].Value;
                String fcustom10DBview = (string)cmd.Parameters["@fcustom10DBview"].Value;
                String fcustom11DBview = (string)cmd.Parameters["@fcustom11DBview"].Value;
                String fcustom12DBview = (string)cmd.Parameters["@fcustom12DBview"].Value;
                String fcustom13DBview = (string)cmd.Parameters["@fcustom13DBview"].Value;
                String fcustom14DBview = (string)cmd.Parameters["@fcustom14DBview"].Value;
                String fcustom15DBview = (string)cmd.Parameters["@fcustom15DBview"].Value;
                String fcustom16DBview = (string)cmd.Parameters["@fcustom16DBview"].Value;

                String fcustom1DBText = (string)cmd.Parameters["@fcustom1DBText"].Value;
                String fcustom2DBText = (string)cmd.Parameters["@fcustom2DBText"].Value;
                String fcustom3DBText = (string)cmd.Parameters["@fcustom3DBText"].Value;
                String fcustom4DBText = (string)cmd.Parameters["@fcustom4DBText"].Value;
                String fcustom5DBText = (string)cmd.Parameters["@fcustom5DBText"].Value;
                String fcustom6DBText = (string)cmd.Parameters["@fcustom6DBText"].Value;
                String fcustom7DBText = (string)cmd.Parameters["@fcustom7DBText"].Value;
                String fcustom8DBText = (string)cmd.Parameters["@fcustom8DBText"].Value;
                String fcustom9DBText = (string)cmd.Parameters["@fcustom9DBText"].Value;
                String fcustom10DBText = (string)cmd.Parameters["@fcustom10DBText"].Value;
                String fcustom11DBText = (string)cmd.Parameters["@fcustom11DBText"].Value;
                String fcustom12DBText = (string)cmd.Parameters["@fcustom12DBText"].Value;
                String fcustom13DBText = (string)cmd.Parameters["@fcustom13DBText"].Value;
                String fcustom14DBText = (string)cmd.Parameters["@fcustom14DBText"].Value;
                String fcustom15DBText = (string)cmd.Parameters["@fcustom15DBText"].Value;
                String fcustom16DBText = (string)cmd.Parameters["@fcustom16DBText"].Value;

                int fcustom1Index = (int)cmd.Parameters["@fcustom1Index"].Value;
                int fcustom2Index = (int)cmd.Parameters["@fcustom2Index"].Value;
                int fcustom3Index = (int)cmd.Parameters["@fcustom3Index"].Value;
                int fcustom4Index = (int)cmd.Parameters["@fcustom4Index"].Value;
                int fcustom5Index = (int)cmd.Parameters["@fcustom5Index"].Value;
                int fcustom6Index = (int)cmd.Parameters["@fcustom6Index"].Value;
                int fcustom7Index = (int)cmd.Parameters["@fcustom7Index"].Value;
                int fcustom8Index = (int)cmd.Parameters["@fcustom8Index"].Value;
                int fcustom9Index = (int)cmd.Parameters["@fcustom9Index"].Value;
                int fcustom10Index = (int)cmd.Parameters["@fcustom10Index"].Value;
                int fcustom11Index = (int)cmd.Parameters["@fcustom11Index"].Value;
                int fcustom12Index = (int)cmd.Parameters["@fcustom12Index"].Value;
                int fcustom13Index = (int)cmd.Parameters["@fcustom13Index"].Value;
                int fcustom14Index = (int)cmd.Parameters["@fcustom14Index"].Value;
                int fcustom15Index = (int)cmd.Parameters["@fcustom15Index"].Value;
                int fcustom16Index = (int)cmd.Parameters["@fcustom16Index"].Value;

                int froundoffauto = (int)cmd.Parameters["@froundoffauto"].Value;


                con.Close();

                String accstring = "";

                accstring = "fTitle=" + fTitle + ",";
                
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

                accstring = accstring + "fcustom11dtype=" + fcustom11dtype + ",";
                accstring = accstring + "fcustom12dtype=" + fcustom12dtype + ",";
                accstring = accstring + "fcustom13dtype=" + fcustom13dtype + ",";
                accstring = accstring + "fcustom14dtype=" + fcustom14dtype + ",";
                accstring = accstring + "fcustom15dtype=" + fcustom15dtype + ",";
                accstring = accstring + "fcustom16dtype=" + fcustom16dtype + ",";
                accstring = accstring + "fcustom17dtype=" + fcustom17dtype + ",";
                accstring = accstring + "fcustom18dtype=" + fcustom18dtype + ",";
                accstring = accstring + "fcustom19dtype=" + fcustom19dtype + ",";
                accstring = accstring + "fcustom20dtype=" + fcustom20dtype + ",";

                accstring = accstring + "fcustom21dtype=" + fcustom21dtype + ",";
                accstring = accstring + "fcustom22dtype=" + fcustom22dtype + ",";
                accstring = accstring + "fcustom23dtype=" + fcustom23dtype + ",";
                accstring = accstring + "fcustom24dtype=" + fcustom24dtype + ",";
                accstring = accstring + "fcustom25dtype=" + fcustom25dtype + ",";
                accstring = accstring + "fcustom26dtype=" + fcustom26dtype + ",";
                accstring = accstring + "fcustom27dtype=" + fcustom27dtype + ",";
                accstring = accstring + "fcustom28dtype=" + fcustom28dtype + ",";
                accstring = accstring + "fcustom29dtype=" + fcustom29dtype + ",";
                accstring = accstring + "fcustom30dtype=" + fcustom30dtype + ",";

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

                accstring = accstring + "fcustom11View=" + fcustom11View + ",";
                accstring = accstring + "fcustom12View=" + fcustom12View + ",";
                accstring = accstring + "fcustom13View=" + fcustom13View + ",";
                accstring = accstring + "fcustom14View=" + fcustom14View + ",";
                accstring = accstring + "fcustom15View=" + fcustom15View + ",";
                accstring = accstring + "fcustom16View=" + fcustom16View + ",";
                accstring = accstring + "fcustom17View=" + fcustom17View + ",";
                accstring = accstring + "fcustom18View=" + fcustom18View + ",";
                accstring = accstring + "fcustom19View=" + fcustom19View + ",";
                accstring = accstring + "fcustom20View=" + fcustom20View + ",";

                accstring = accstring + "fcustom21View=" + fcustom21View + ",";
                accstring = accstring + "fcustom22View=" + fcustom22View + ",";
                accstring = accstring + "fcustom23View=" + fcustom23View + ",";
                accstring = accstring + "fcustom24View=" + fcustom24View + ",";
                accstring = accstring + "fcustom25View=" + fcustom25View + ",";
                accstring = accstring + "fcustom26View=" + fcustom26View + ",";
                accstring = accstring + "fcustom27View=" + fcustom27View + ",";
                accstring = accstring + "fcustom28View=" + fcustom28View + ",";
                accstring = accstring + "fcustom29View=" + fcustom29View + ",";
                accstring = accstring + "fcustom30View=" + fcustom30View + ",";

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

                accstring = accstring + "fcustom11Text=" + fcustom11Text + ",";
                accstring = accstring + "fcustom12Text=" + fcustom12Text + ",";
                accstring = accstring + "fcustom13Text=" + fcustom13Text + ",";
                accstring = accstring + "fcustom14Text=" + fcustom14Text + ",";
                accstring = accstring + "fcustom15Text=" + fcustom15Text + ",";
                accstring = accstring + "fcustom16Text=" + fcustom16Text + ",";
                accstring = accstring + "fcustom17Text=" + fcustom17Text + ",";
                accstring = accstring + "fcustom18Text=" + fcustom18Text + ",";
                accstring = accstring + "fcustom19Text=" + fcustom19Text + ",";
                accstring = accstring + "fcustom20Text=" + fcustom20Text + ",";

                accstring = accstring + "fcustom21Text=" + fcustom21Text + ",";
                accstring = accstring + "fcustom22Text=" + fcustom22Text + ",";
                accstring = accstring + "fcustom23Text=" + fcustom23Text + ",";
                accstring = accstring + "fcustom24Text=" + fcustom24Text + ",";
                accstring = accstring + "fcustom25Text=" + fcustom25Text + ",";
                accstring = accstring + "fcustom26Text=" + fcustom26Text + ",";
                accstring = accstring + "fcustom27Text=" + fcustom27Text + ",";
                accstring = accstring + "fcustom28Text=" + fcustom28Text + ",";
                accstring = accstring + "fcustom29Text=" + fcustom29Text + ",";
                accstring = accstring + "fcustom30Text=" + fcustom30Text + ",";

                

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


                accstring = accstring + "fdebitAccdef=" + fdebitAccdef + ",";
                accstring = accstring + "fdebitAccview=" + fdebitAccview + ",";

                accstring = accstring + "fcreditAccdef=" + fcreditAccdef + ",";
                accstring = accstring + "fcreditAccview=" + fcreditAccview + ",";

                accstring = accstring + "fcostcenterdef=" + fcostcenterdef + ",";
                accstring = accstring + "fcostcenterview=" + fcostcenterview + ",";

                accstring = accstring + "fwarehousedef=" + fwarehousedef + ",";
                accstring = accstring + "fwarehouseview=" + fwarehouseview + ",";

                accstring = accstring + "fpaymenttermsdef=" + fpaymenttermsdef + ",";
                accstring = accstring + "fpaymenttermsview=" + fpaymenttermsview + ",";

                accstring = accstring + "fcurrencydef=" + fcurrencydef + ",";
                accstring = accstring + "fcurrencyview=" + fcurrencyview + ",";

                accstring = accstring + "fplaceofsupplydef=" + fplaceofsupplydef + ",";
                accstring = accstring + "fplaceofsupplyview=" + fplaceofsupplyview + ",";

                accstring = accstring + "fshiptodef=" + fshiptodef + ",";
                accstring = accstring + "fshiptoview=" + fshiptoview + ",";

                accstring = accstring + "fcustomerorderno=" + fcustomerorderno + ",";

                accstring = accstring + "forderdate=" + forderdate + ",";

                accstring = accstring + "fupdatestockdef=" + fupdatestockdef + ",";
                accstring = accstring + "fupdatestockview=" + fupdatestockview + ",";

                accstring = accstring + "fmakereceiptdef=" + fmakereceiptdef + ",";
                accstring = accstring + "fmakereceiptview=" + fmakereceiptview + ",";

                accstring = accstring + "finvoicedate=" + finvoicedate + ",";

                accstring = accstring + "finvoiceno=" + finvoiceno + ",";

                accstring = accstring + "fupdatefinance=" + fupdatefinance + ",";
                accstring = accstring + "fupdateinventory=" + fupdateinventory + ",";
                accstring = accstring + "flinewiseAcc=" + flinewiseAcc + ",";
                accstring = accstring + "fcostcenterplace=" + fcostcenterplace + ",";
                accstring = accstring + "fwarehouseplace=" + fwarehouseplace + ",";

                accstring = accstring + "fcustom1DBname=" + fcustom1DBname + ",";
                accstring = accstring + "fcustom2DBname=" + fcustom2DBname + ",";
                accstring = accstring + "fcustom3DBname=" + fcustom3DBname + ",";
                accstring = accstring + "fcustom4DBname=" + fcustom4DBname + ",";
                accstring = accstring + "fcustom5DBname=" + fcustom5DBname + ",";
                accstring = accstring + "fcustom6DBname=" + fcustom6DBname + ",";
                accstring = accstring + "fcustom7DBname=" + fcustom7DBname + ",";
                accstring = accstring + "fcustom8DBname=" + fcustom8DBname + ",";
                accstring = accstring + "fcustom9DBname=" + fcustom9DBname + ",";
                accstring = accstring + "fcustom10DBname=" + fcustom10DBname + ",";
                accstring = accstring + "fcustom11DBname=" + fcustom11DBname + ",";
                accstring = accstring + "fcustom12DBname=" + fcustom12DBname + ",";
                accstring = accstring + "fcustom13DBname=" + fcustom13DBname + ",";
                accstring = accstring + "fcustom14DBname=" + fcustom14DBname + ",";
                accstring = accstring + "fcustom15DBname=" + fcustom15DBname + ",";
                accstring = accstring + "fcustom16DBname=" + fcustom16DBname + ",";

                accstring = accstring + "fcustom1DBview=" + fcustom1DBview + ",";
                accstring = accstring + "fcustom2DBview=" + fcustom2DBview + ",";
                accstring = accstring + "fcustom3DBview=" + fcustom3DBview + ",";
                accstring = accstring + "fcustom4DBview=" + fcustom4DBview + ",";
                accstring = accstring + "fcustom5DBview=" + fcustom5DBview + ",";
                accstring = accstring + "fcustom6DBview=" + fcustom6DBview + ",";
                accstring = accstring + "fcustom7DBview=" + fcustom7DBview + ",";
                accstring = accstring + "fcustom8DBview=" + fcustom8DBview + ",";
                accstring = accstring + "fcustom9DBview=" + fcustom9DBview + ",";
                accstring = accstring + "fcustom10DBview=" + fcustom10DBview + ",";
                accstring = accstring + "fcustom11DBview=" + fcustom11DBview + ",";
                accstring = accstring + "fcustom12DBview=" + fcustom12DBview + ",";
                accstring = accstring + "fcustom13DBview=" + fcustom13DBview + ",";
                accstring = accstring + "fcustom14DBview=" + fcustom14DBview + ",";
                accstring = accstring + "fcustom15DBview=" + fcustom15DBview + ",";
                accstring = accstring + "fcustom16DBview=" + fcustom16DBview + ",";

                accstring = accstring + "fcustom1DBText=" + fcustom1DBText + ",";
                accstring = accstring + "fcustom2DBText=" + fcustom2DBText + ",";
                accstring = accstring + "fcustom3DBText=" + fcustom3DBText + ",";
                accstring = accstring + "fcustom4DBText=" + fcustom4DBText + ",";
                accstring = accstring + "fcustom5DBText=" + fcustom5DBText + ",";
                accstring = accstring + "fcustom6DBText=" + fcustom6DBText + ",";
                accstring = accstring + "fcustom7DBText=" + fcustom7DBText + ",";
                accstring = accstring + "fcustom8DBText=" + fcustom8DBText + ",";
                accstring = accstring + "fcustom9DBText=" + fcustom9DBText + ",";
                accstring = accstring + "fcustom10DBText=" + fcustom10DBText + ",";
                accstring = accstring + "fcustom11DBText=" + fcustom11DBText + ",";
                accstring = accstring + "fcustom12DBText=" + fcustom12DBText + ",";
                accstring = accstring + "fcustom13DBText=" + fcustom13DBText + ",";
                accstring = accstring + "fcustom14DBText=" + fcustom14DBText + ",";
                accstring = accstring + "fcustom15DBText=" + fcustom15DBText + ",";
                accstring = accstring + "fcustom16DBText=" + fcustom16DBText + ",";

                accstring = accstring + "fcustom1Index=" + fcustom1Index + ",";
                accstring = accstring + "fcustom2Index=" + fcustom2Index + ",";
                accstring = accstring + "fcustom3Index=" + fcustom3Index + ",";
                accstring = accstring + "fcustom4Index=" + fcustom4Index + ",";
                accstring = accstring + "fcustom5Index=" + fcustom5Index + ",";
                accstring = accstring + "fcustom6Index=" + fcustom6Index + ",";
                accstring = accstring + "fcustom7Index=" + fcustom7Index + ",";
                accstring = accstring + "fcustom8Index=" + fcustom8Index + ",";
                accstring = accstring + "fcustom9Index=" + fcustom9Index + ",";
                accstring = accstring + "fcustom10Index=" + fcustom10Index + ",";
                accstring = accstring + "fcustom11Index=" + fcustom11Index + ",";
                accstring = accstring + "fcustom12Index=" + fcustom12Index + ",";
                accstring = accstring + "fcustom13Index=" + fcustom13Index + ",";
                accstring = accstring + "fcustom14Index=" + fcustom14Index + ",";
                accstring = accstring + "fcustom15Index=" + fcustom15Index + ",";
                accstring = accstring + "fcustom16Index=" + fcustom16Index + ",";

                accstring = accstring + "froundoffauto=" + froundoffauto + ",";


                return accstring;
            }


            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return "";


            }


        }*/


        public String GetFooterSettings(int voucherindex)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetFooterTransactionSettings]";

                cmd.Parameters.AddWithValue("@fvouindex", voucherindex);

                cmd.Parameters.Add("@finput1dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput1dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput2dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput2dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput3dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput3dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput4dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput4dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput5dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput5dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput6dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput6dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput7dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput7dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput8dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput8dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput9dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput9dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput10dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput10dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput11dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput11dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput12dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput12dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput13dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput13dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput14dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput14dtype"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput15dtype", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput15dtype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finput1dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput1dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput2dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput2dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput3dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput3dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput4dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput4dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput5dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput5dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput6dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput6dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput7dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput7dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput8dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput8dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput9dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput9dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput10dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput10dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput11dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput11dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput12dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput12dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput13dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput13dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput14dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput14dbname"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput15dbname", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput15dbname"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finput1View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput1View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput2View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput2View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput3View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput3View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput4View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput4View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput5View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput5View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput6View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput6View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput7View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput7View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput8View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput8View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput9View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput9View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput10View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput10View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput11View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput11View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput12View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput12View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput13View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput13View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput14View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput14View"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput15View", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput15View"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@finput1Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput1Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput2Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput2Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput3Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput3Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput4Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput4Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput5Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput5Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput6Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput6Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput7Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput7Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput8Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput8Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput9Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput9Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput10Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput10Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput11Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput11Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput12Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput12Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput13Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput13Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput14Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput14Text"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@finput15Text", SqlDbType.VarChar, 100);
                cmd.Parameters["@finput15Text"].Direction = ParameterDirection.Output;


                cmd.Parameters.Add("@faccountposting1", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting2", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting3", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting4", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting5", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting6", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting7", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting8", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting9", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting10", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting11", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting12", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting13", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting14", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faccountposting15", SqlDbType.VarChar, 100);
                cmd.Parameters["@faccountposting15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@faddtonet1", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet2", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet3", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet4", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet5", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet6", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet7", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet8", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet9", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet10", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet11", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet12", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet13", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet14", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@faddtonet15", SqlDbType.VarChar, 100);
                cmd.Parameters["@faddtonet15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@froff1", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff2", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff3", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff4", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff5", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff6", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff7", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff8", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff9", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff10", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff11", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff12", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff13", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff14", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@froff15", SqlDbType.VarChar, 100);
                cmd.Parameters["@froff15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpreload1", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload2", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload3", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload4", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload5", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload6", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload7", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload8", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload9", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload10", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload11", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload12", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload13", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload14", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fpreload15", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpreload15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fformula1", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula2", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula3", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula4", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula5", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula6", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula7", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula8", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula9", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula10", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula11", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula12", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula13", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula14", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformula15", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformula15"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fformulatype1", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype1"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype2", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype2"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype3", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype3"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype4", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype4"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype5", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype5"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype6", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype6"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype7", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype7"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype8", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype8"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype9", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype9"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype10", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype10"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype11", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype11"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype12", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype12"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype13", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype13"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype14", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype14"].Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@fformulatype15", SqlDbType.VarChar, 100);
                cmd.Parameters["@fformulatype15"].Direction = ParameterDirection.Output;


                cmd.ExecuteNonQuery();

                String finput1dtype = (string)cmd.Parameters["@finput1dtype"].Value;
                String finput2dtype = (string)cmd.Parameters["@finput2dtype"].Value;
                String finput3dtype = (string)cmd.Parameters["@finput3dtype"].Value;
                String finput4dtype = (string)cmd.Parameters["@finput4dtype"].Value;
                String finput5dtype = (string)cmd.Parameters["@finput5dtype"].Value;
                String finput6dtype = (string)cmd.Parameters["@finput6dtype"].Value;
                String finput7dtype = (string)cmd.Parameters["@finput7dtype"].Value;
                String finput8dtype = (string)cmd.Parameters["@finput8dtype"].Value;
                String finput9dtype = (string)cmd.Parameters["@finput9dtype"].Value;
                String finput10dtype = (string)cmd.Parameters["@finput10dtype"].Value;
                String finput11dtype = (string)cmd.Parameters["@finput11dtype"].Value;
                String finput12dtype = (string)cmd.Parameters["@finput12dtype"].Value;
                String finput13dtype = (string)cmd.Parameters["@finput13dtype"].Value;
                String finput14dtype = (string)cmd.Parameters["@finput14dtype"].Value;
                String finput15dtype = (string)cmd.Parameters["@finput15dtype"].Value;

                String finput1dbname = (string)cmd.Parameters["@finput1dbname"].Value;
                String finput2dbname = (string)cmd.Parameters["@finput2dbname"].Value;
                String finput3dbname = (string)cmd.Parameters["@finput3dbname"].Value;
                String finput4dbname = (string)cmd.Parameters["@finput4dbname"].Value;
                String finput5dbname = (string)cmd.Parameters["@finput5dbname"].Value;
                String finput6dbname = (string)cmd.Parameters["@finput6dbname"].Value;
                String finput7dbname = (string)cmd.Parameters["@finput7dbname"].Value;
                String finput8dbname = (string)cmd.Parameters["@finput8dbname"].Value;
                String finput9dbname = (string)cmd.Parameters["@finput9dbname"].Value;
                String finput10dbname = (string)cmd.Parameters["@finput10dbname"].Value;
                String finput11dbname = (string)cmd.Parameters["@finput11dbname"].Value;
                String finput12dbname = (string)cmd.Parameters["@finput12dbname"].Value;
                String finput13dbname = (string)cmd.Parameters["@finput13dbname"].Value;
                String finput14dbname = (string)cmd.Parameters["@finput14dbname"].Value;
                String finput15dbname = (string)cmd.Parameters["@finput15dbname"].Value;

                String finput1View = (string)cmd.Parameters["@finput1View"].Value;
                String finput2View = (string)cmd.Parameters["@finput2View"].Value;
                String finput3View = (string)cmd.Parameters["@finput3View"].Value;
                String finput4View = (string)cmd.Parameters["@finput4View"].Value;
                String finput5View = (string)cmd.Parameters["@finput5View"].Value;
                String finput6View = (string)cmd.Parameters["@finput6View"].Value;
                String finput7View = (string)cmd.Parameters["@finput7View"].Value;
                String finput8View = (string)cmd.Parameters["@finput8View"].Value;
                String finput9View = (string)cmd.Parameters["@finput9View"].Value;
                String finput10View = (string)cmd.Parameters["@finput10View"].Value;
                String finput11View = (string)cmd.Parameters["@finput11View"].Value;
                String finput12View = (string)cmd.Parameters["@finput12View"].Value;
                String finput13View = (string)cmd.Parameters["@finput13View"].Value;
                String finput14View = (string)cmd.Parameters["@finput14View"].Value;
                String finput15View = (string)cmd.Parameters["@finput15View"].Value;

                String finput1Text = (string)cmd.Parameters["@finput1Text"].Value;
                String finput2Text = (string)cmd.Parameters["@finput2Text"].Value;
                String finput3Text = (string)cmd.Parameters["@finput3Text"].Value;
                String finput4Text = (string)cmd.Parameters["@finput4Text"].Value;
                String finput5Text = (string)cmd.Parameters["@finput5Text"].Value;
                String finput6Text = (string)cmd.Parameters["@finput6Text"].Value;
                String finput7Text = (string)cmd.Parameters["@finput7Text"].Value;
                String finput8Text = (string)cmd.Parameters["@finput8Text"].Value;
                String finput9Text = (string)cmd.Parameters["@finput9Text"].Value;
                String finput10Text = (string)cmd.Parameters["@finput10Text"].Value;
                String finput11Text = (string)cmd.Parameters["@finput11Text"].Value;
                String finput12Text = (string)cmd.Parameters["@finput12Text"].Value;
                String finput13Text = (string)cmd.Parameters["@finput13Text"].Value;
                String finput14Text = (string)cmd.Parameters["@finput14Text"].Value;
                String finput15Text = (string)cmd.Parameters["@finput15Text"].Value;

                String faccountposting1 = (string)cmd.Parameters["@faccountposting1"].Value;
                String faccountposting2 = (string)cmd.Parameters["@faccountposting2"].Value;
                String faccountposting3 = (string)cmd.Parameters["@faccountposting3"].Value;
                String faccountposting4 = (string)cmd.Parameters["@faccountposting4"].Value;
                String faccountposting5 = (string)cmd.Parameters["@faccountposting5"].Value;
                String faccountposting6 = (string)cmd.Parameters["@faccountposting6"].Value;
                String faccountposting7 = (string)cmd.Parameters["@faccountposting7"].Value;
                String faccountposting8 = (string)cmd.Parameters["@faccountposting8"].Value;
                String faccountposting9 = (string)cmd.Parameters["@faccountposting9"].Value;
                String faccountposting10 = (string)cmd.Parameters["@faccountposting10"].Value;
                String faccountposting11 = (string)cmd.Parameters["@faccountposting11"].Value;
                String faccountposting12 = (string)cmd.Parameters["@faccountposting12"].Value;
                String faccountposting13 = (string)cmd.Parameters["@faccountposting13"].Value;
                String faccountposting14 = (string)cmd.Parameters["@faccountposting14"].Value;
                String faccountposting15 = (string)cmd.Parameters["@faccountposting15"].Value;

                String faddtonet1 = (string)cmd.Parameters["@faddtonet1"].Value;
                String faddtonet2 = (string)cmd.Parameters["@faddtonet2"].Value;
                String faddtonet3 = (string)cmd.Parameters["@faddtonet3"].Value;
                String faddtonet4 = (string)cmd.Parameters["@faddtonet4"].Value;
                String faddtonet5 = (string)cmd.Parameters["@faddtonet5"].Value;
                String faddtonet6 = (string)cmd.Parameters["@faddtonet6"].Value;
                String faddtonet7 = (string)cmd.Parameters["@faddtonet7"].Value;
                String faddtonet8 = (string)cmd.Parameters["@faddtonet8"].Value;
                String faddtonet9 = (string)cmd.Parameters["@faddtonet9"].Value;
                String faddtonet10 = (string)cmd.Parameters["@faddtonet10"].Value;
                String faddtonet11 = (string)cmd.Parameters["@faddtonet11"].Value;
                String faddtonet12 = (string)cmd.Parameters["@faddtonet12"].Value;
                String faddtonet13 = (string)cmd.Parameters["@faddtonet13"].Value;
                String faddtonet14 = (string)cmd.Parameters["@faddtonet14"].Value;
                String faddtonet15 = (string)cmd.Parameters["@faddtonet15"].Value;

                String froff1 = (string)cmd.Parameters["@froff1"].Value;
                String froff2 = (string)cmd.Parameters["@froff2"].Value;
                String froff3 = (string)cmd.Parameters["@froff3"].Value;
                String froff4 = (string)cmd.Parameters["@froff4"].Value;
                String froff5 = (string)cmd.Parameters["@froff5"].Value;
                String froff6 = (string)cmd.Parameters["@froff6"].Value;
                String froff7 = (string)cmd.Parameters["@froff7"].Value;
                String froff8 = (string)cmd.Parameters["@froff8"].Value;
                String froff9 = (string)cmd.Parameters["@froff9"].Value;
                String froff10 = (string)cmd.Parameters["@froff10"].Value;
                String froff11 = (string)cmd.Parameters["@froff11"].Value;
                String froff12 = (string)cmd.Parameters["@froff12"].Value;
                String froff13 = (string)cmd.Parameters["@froff13"].Value;
                String froff14 = (string)cmd.Parameters["@froff14"].Value;
                String froff15 = (string)cmd.Parameters["@froff15"].Value;

                String fpreload1 = (string)cmd.Parameters["@fpreload1"].Value;
                String fpreload2 = (string)cmd.Parameters["@fpreload2"].Value;
                String fpreload3 = (string)cmd.Parameters["@fpreload3"].Value;
                String fpreload4 = (string)cmd.Parameters["@fpreload4"].Value;
                String fpreload5 = (string)cmd.Parameters["@fpreload5"].Value;
                String fpreload6 = (string)cmd.Parameters["@fpreload6"].Value;
                String fpreload7 = (string)cmd.Parameters["@fpreload7"].Value;
                String fpreload8 = (string)cmd.Parameters["@fpreload8"].Value;
                String fpreload9 = (string)cmd.Parameters["@fpreload9"].Value;
                String fpreload10 = (string)cmd.Parameters["@fpreload10"].Value;
                String fpreload11 = (string)cmd.Parameters["@fpreload11"].Value;
                String fpreload12 = (string)cmd.Parameters["@fpreload12"].Value;
                String fpreload13 = (string)cmd.Parameters["@fpreload13"].Value;
                String fpreload14 = (string)cmd.Parameters["@fpreload14"].Value;
                String fpreload15 = (string)cmd.Parameters["@fpreload15"].Value;

                String fformula1 = (string)cmd.Parameters["@fformula1"].Value;
                String fformula2 = (string)cmd.Parameters["@fformula2"].Value;
                String fformula3 = (string)cmd.Parameters["@fformula3"].Value;
                String fformula4 = (string)cmd.Parameters["@fformula4"].Value;
                String fformula5 = (string)cmd.Parameters["@fformula5"].Value;
                String fformula6 = (string)cmd.Parameters["@fformula6"].Value;
                String fformula7 = (string)cmd.Parameters["@fformula7"].Value;
                String fformula8 = (string)cmd.Parameters["@fformula8"].Value;
                String fformula9 = (string)cmd.Parameters["@fformula9"].Value;
                String fformula10 = (string)cmd.Parameters["@fformula10"].Value;
                String fformula11 = (string)cmd.Parameters["@fformula11"].Value;
                String fformula12 = (string)cmd.Parameters["@fformula12"].Value;
                String fformula13 = (string)cmd.Parameters["@fformula13"].Value;
                String fformula14 = (string)cmd.Parameters["@fformula14"].Value;
                String fformula15 = (string)cmd.Parameters["@fformula15"].Value;

                String fformulatype1 = (string)cmd.Parameters["@fformulatype1"].Value;
                String fformulatype2 = (string)cmd.Parameters["@fformulatype2"].Value;
                String fformulatype3 = (string)cmd.Parameters["@fformulatype3"].Value;
                String fformulatype4 = (string)cmd.Parameters["@fformulatype4"].Value;
                String fformulatype5 = (string)cmd.Parameters["@fformulatype5"].Value;
                String fformulatype6 = (string)cmd.Parameters["@fformulatype6"].Value;
                String fformulatype7 = (string)cmd.Parameters["@fformulatype7"].Value;
                String fformulatype8 = (string)cmd.Parameters["@fformulatype8"].Value;
                String fformulatype9 = (string)cmd.Parameters["@fformulatype9"].Value;
                String fformulatype10 = (string)cmd.Parameters["@fformulatype10"].Value;
                String fformulatype11 = (string)cmd.Parameters["@fformulatype11"].Value;
                String fformulatype12 = (string)cmd.Parameters["@fformulatype12"].Value;
                String fformulatype13 = (string)cmd.Parameters["@fformulatype13"].Value;
                String fformulatype14 = (string)cmd.Parameters["@fformulatype14"].Value;
                String fformulatype15 = (string)cmd.Parameters["@fformulatype15"].Value;

                String accstring = "";

                accstring = accstring + "finput1dtype=" + finput1dtype + ",";
                accstring = accstring + "finput2dtype=" + finput2dtype + ",";
                accstring = accstring + "finput3dtype=" + finput3dtype + ",";
                accstring = accstring + "finput4dtype=" + finput4dtype + ",";
                accstring = accstring + "finput5dtype=" + finput5dtype + ",";
                accstring = accstring + "finput6dtype=" + finput6dtype + ",";
                accstring = accstring + "finput7dtype=" + finput7dtype + ",";
                accstring = accstring + "finput8dtype=" + finput8dtype + ",";
                accstring = accstring + "finput9dtype=" + finput9dtype + ",";
                accstring = accstring + "finput10dtype=" + finput10dtype + ",";
                accstring = accstring + "finput11dtype=" + finput11dtype + ",";
                accstring = accstring + "finput12dtype=" + finput12dtype + ",";
                accstring = accstring + "finput13dtype=" + finput13dtype + ",";
                accstring = accstring + "finput14dtype=" + finput14dtype + ",";
                accstring = accstring + "finput15dtype=" + finput15dtype + ",";


                accstring = accstring + "finput1dbname=" + finput1dbname + ",";
                accstring = accstring + "finput2dbname=" + finput2dbname + ",";
                accstring = accstring + "finput3dbname=" + finput3dbname + ",";
                accstring = accstring + "finput4dbname=" + finput4dbname + ",";
                accstring = accstring + "finput5dbname=" + finput5dbname + ",";
                accstring = accstring + "finput6dbname=" + finput6dbname + ",";
                accstring = accstring + "finput7dbname=" + finput7dbname + ",";
                accstring = accstring + "finput8dbname=" + finput8dbname + ",";
                accstring = accstring + "finput9dbname=" + finput9dbname + ",";
                accstring = accstring + "finput10dbname=" + finput10dbname + ",";
                accstring = accstring + "finput11dbname=" + finput11dbname + ",";
                accstring = accstring + "finput12dbname=" + finput12dbname + ",";
                accstring = accstring + "finput13dbname=" + finput13dbname + ",";
                accstring = accstring + "finput14dbname=" + finput14dbname + ",";
                accstring = accstring + "finput15dbname=" + finput15dbname + ",";

                accstring = accstring + "finput1View=" + finput1View + ",";
                accstring = accstring + "finput2View=" + finput2View + ",";
                accstring = accstring + "finput3View=" + finput3View + ",";
                accstring = accstring + "finput4View=" + finput4View + ",";
                accstring = accstring + "finput5View=" + finput5View + ",";
                accstring = accstring + "finput6View=" + finput6View + ",";
                accstring = accstring + "finput7View=" + finput7View + ",";
                accstring = accstring + "finput8View=" + finput8View + ",";
                accstring = accstring + "finput9View=" + finput9View + ",";
                accstring = accstring + "finput10View=" + finput10View + ",";
                accstring = accstring + "finput11View=" + finput11View + ",";
                accstring = accstring + "finput12View=" + finput12View + ",";
                accstring = accstring + "finput13View=" + finput13View + ",";
                accstring = accstring + "finput14View=" + finput14View + ",";
                accstring = accstring + "finput15View=" + finput15View + ",";

                accstring = accstring + "finput1Text=" + finput1Text + ",";
                accstring = accstring + "finput2Text=" + finput2Text + ",";
                accstring = accstring + "finput3Text=" + finput3Text + ",";
                accstring = accstring + "finput4Text=" + finput4Text + ",";
                accstring = accstring + "finput5Text=" + finput5Text + ",";
                accstring = accstring + "finput6Text=" + finput6Text + ",";
                accstring = accstring + "finput7Text=" + finput7Text + ",";
                accstring = accstring + "finput8Text=" + finput8Text + ",";
                accstring = accstring + "finput9Text=" + finput9Text + ",";
                accstring = accstring + "finput10Text=" + finput10Text + ",";
                accstring = accstring + "finput11Text=" + finput11Text + ",";
                accstring = accstring + "finput12Text=" + finput12Text + ",";
                accstring = accstring + "finput13Text=" + finput13Text + ",";
                accstring = accstring + "finput14Text=" + finput14Text + ",";
                accstring = accstring + "finput15Text=" + finput15Text + ",";


                accstring = accstring + "faccountposting1=" + faccountposting1 + ",";
                accstring = accstring + "faccountposting2=" + faccountposting2 + ",";
                accstring = accstring + "faccountposting3=" + faccountposting3 + ",";
                accstring = accstring + "faccountposting4=" + faccountposting4 + ",";
                accstring = accstring + "faccountposting5=" + faccountposting5 + ",";
                accstring = accstring + "faccountposting6=" + faccountposting6 + ",";
                accstring = accstring + "faccountposting7=" + faccountposting7 + ",";
                accstring = accstring + "faccountposting8=" + faccountposting8 + ",";
                accstring = accstring + "faccountposting9=" + faccountposting9 + ",";
                accstring = accstring + "faccountposting10=" + faccountposting10 + ",";
                accstring = accstring + "faccountposting11=" + faccountposting11 + ",";
                accstring = accstring + "faccountposting12=" + faccountposting12 + ",";
                accstring = accstring + "faccountposting13=" + faccountposting13 + ",";
                accstring = accstring + "faccountposting14=" + faccountposting14 + ",";
                accstring = accstring + "faccountposting15=" + faccountposting15 + ",";

                accstring = accstring + "faddtonet1=" + faddtonet1 + ",";
                accstring = accstring + "faddtonet2=" + faddtonet2 + ",";
                accstring = accstring + "faddtonet3=" + faddtonet3 + ",";
                accstring = accstring + "faddtonet4=" + faddtonet4 + ",";
                accstring = accstring + "faddtonet5=" + faddtonet5 + ",";
                accstring = accstring + "faddtonet6=" + faddtonet6 + ",";
                accstring = accstring + "faddtonet7=" + faddtonet7 + ",";
                accstring = accstring + "faddtonet8=" + faddtonet8 + ",";
                accstring = accstring + "faddtonet9=" + faddtonet9 + ",";
                accstring = accstring + "faddtonet10=" + faddtonet10 + ",";
                accstring = accstring + "faddtonet11=" + faddtonet11 + ",";
                accstring = accstring + "faddtonet12=" + faddtonet12 + ",";
                accstring = accstring + "faddtonet13=" + faddtonet13 + ",";
                accstring = accstring + "faddtonet14=" + faddtonet14 + ",";
                accstring = accstring + "faddtonet15=" + faddtonet15 + ",";


                accstring = accstring + "froff1=" + froff1 + ",";
                accstring = accstring + "froff2=" + froff2 + ",";
                accstring = accstring + "froff3=" + froff3 + ",";
                accstring = accstring + "froff4=" + froff4 + ",";
                accstring = accstring + "froff5=" + froff5 + ",";
                accstring = accstring + "froff6=" + froff6 + ",";
                accstring = accstring + "froff7=" + froff7 + ",";
                accstring = accstring + "froff8=" + froff8 + ",";
                accstring = accstring + "froff9=" + froff9 + ",";
                accstring = accstring + "froff10=" + froff10 + ",";
                accstring = accstring + "froff11=" + froff11 + ",";
                accstring = accstring + "froff12=" + froff12 + ",";
                accstring = accstring + "froff13=" + froff13 + ",";
                accstring = accstring + "froff14=" + froff14 + ",";
                accstring = accstring + "froff15=" + froff15 + ",";


                accstring = accstring + "fpreload1=" + fpreload1 + ",";
                accstring = accstring + "fpreload2=" + fpreload2 + ",";
                accstring = accstring + "fpreload3=" + fpreload3 + ",";
                accstring = accstring + "fpreload4=" + fpreload4 + ",";
                accstring = accstring + "fpreload5=" + fpreload5 + ",";
                accstring = accstring + "fpreload6=" + fpreload6 + ",";
                accstring = accstring + "fpreload7=" + fpreload7 + ",";
                accstring = accstring + "fpreload8=" + fpreload8 + ",";
                accstring = accstring + "fpreload9=" + fpreload9 + ",";
                accstring = accstring + "fpreload10=" + fpreload10 + ",";
                accstring = accstring + "fpreload11=" + fpreload11 + ",";
                accstring = accstring + "fpreload12=" + fpreload12 + ",";
                accstring = accstring + "fpreload13=" + fpreload13 + ",";
                accstring = accstring + "fpreload14=" + fpreload14 + ",";
                accstring = accstring + "fpreload15=" + fpreload15 + ",";


                accstring = accstring + "fformula1=" + fformula1 + ",";
                accstring = accstring + "fformula2=" + fformula2 + ",";
                accstring = accstring + "fformula3=" + fformula3 + ",";
                accstring = accstring + "fformula4=" + fformula4 + ",";
                accstring = accstring + "fformula5=" + fformula5 + ",";
                accstring = accstring + "fformula6=" + fformula6 + ",";
                accstring = accstring + "fformula7=" + fformula7 + ",";
                accstring = accstring + "fformula8=" + fformula8 + ",";
                accstring = accstring + "fformula9=" + fformula9 + ",";
                accstring = accstring + "fformula10=" + fformula10 + ",";
                accstring = accstring + "fformula11=" + fformula11 + ",";
                accstring = accstring + "fformula12=" + fformula12 + ",";
                accstring = accstring + "fformula13=" + fformula13 + ",";
                accstring = accstring + "fformula14=" + fformula14 + ",";
                accstring = accstring + "fformula15=" + fformula15 + ",";


                accstring = accstring + "fformulatype1=" + fformulatype1 + ",";
                accstring = accstring + "fformulatype2=" + fformulatype2 + ",";
                accstring = accstring + "fformulatype3=" + fformulatype3 + ",";
                accstring = accstring + "fformulatype4=" + fformulatype4 + ",";
                accstring = accstring + "fformulatype5=" + fformulatype5 + ",";
                accstring = accstring + "fformulatype6=" + fformulatype6 + ",";
                accstring = accstring + "fformulatype7=" + fformulatype7 + ",";
                accstring = accstring + "fformulatype8=" + fformulatype8 + ",";
                accstring = accstring + "fformulatype9=" + fformulatype9 + ",";
                accstring = accstring + "fformulatype10=" + fformulatype10 + ",";
                accstring = accstring + "fformulatype11=" + fformulatype11 + ",";
                accstring = accstring + "fformulatype12=" + fformulatype12 + ",";
                accstring = accstring + "fformulatype13=" + fformulatype13 + ",";
                accstring = accstring + "fformulatype14=" + fformulatype14 + ",";
                accstring = accstring + "fformulatype15=" + fformulatype15 + ",";

                con.Close();

                return accstring;

            }
            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return "";


            }

        }


    }
}
