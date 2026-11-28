using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Specialized;
using System.Data.OleDb;
using System.Globalization;
using System.Threading;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;

namespace Manishee
{
    interface ISalesInvoiceTransactionSettings
    {

        

        bool UpdateDefaultandView(int vtype, int debitaccdeff, int debitaccview, int creditaccdeff, int creditaccview, int costcenterdeff, int costcenterview, int warehousedeff, int warehouseview, int paymenttermsdeff, int paymenttermsview, int currencydeff, int currencyview, int placeofsupplydeff, int placeofsupplyview, int shiptodeff, int shiptoview, int customerordernoview, int orderdateview, int updatestockdef, int updatestockview, int makereceiptdef, int makereceiptview, int invoicedate, int invoiceno, int updatefinance, int roundoff, int roundofaccpost, String stockvalue);

        bool GetDefaultandView(int vtype, ComboBox debitaccdef, ComboBox debitaccview, ComboBox creditaccdef, ComboBox creditaccview, ComboBox costcenterdef, ComboBox costcenterview, ComboBox warehousedef, ComboBox warehouseview, ComboBox paymenttermsdef, ComboBox paymenttermsview, ComboBox currencydef, ComboBox currencydview, ComboBox posupplydef, ComboBox posupplyview, CheckBox shiptodef, ComboBox shiptoview, CheckBox updatestockdef, ComboBox updatestockview, CheckBox makereceiptdef, ComboBox makereceiptview, ComboBox customerorderno, ComboBox orderdate, ComboBox invoicedate, ComboBox invoiceno, CheckBox updatefinance, CheckBox roff, ComboBox roffaccpost, TextBox stockval);


        bool Updatedgv(String update, String count, int vindex);


        bool loadDefaultandViewproductitem(int vindex, RadioButton productname, RadioButton barcode, RadioButton barcode1,TextBox declaration);


        bool UpdateDefaultandViewproductitem(int vtype, string productname);

        bool Updatedeclaration(int vtype, string declaration);
    }

    class SalesInvoiceTransactionSettingsClass : ISalesInvoiceTransactionSettings
    {
        Connection connget = new Connection();
        public SqlConnection con;
        ICommonFunctions icomon = new CommonFunctionClass();
        GetRegistryValues getreg = new GetRegistryValues();


       


        public bool UpdateDefaultandView(int vtype, int debitaccdeff, int debitaccview, int creditaccdeff, int creditaccview, int costcenterdeff, int costcenterview, int warehousedeff, int warehouseview, int paymenttermsdeff, int paymenttermsview, int currencydeff, int currencyview, int placeofsupplydeff, int placeofsupplyview, int shiptodeff, int shiptoview, int customerordernoview, int orderdateview, int updatestockdef, int updatestockview, int makereceiptdef, int makereceiptview, int invoicedate, int invoiceno, int updatefinance, int roundoff, int roundofaccpost, String stockvalue)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("update fl_salesinvoicetransactionsettings set fdebitAccdef=" + debitaccdeff + ",fdebitAccview=" + debitaccview + ",fcreditAccdef=" + creditaccdeff + ",fcreditAccview=" + creditaccview + ",fcostcenterdef=" + costcenterdeff + ",fcostcenterview=" + costcenterview + ",fwarehousedef=" + warehousedeff + ",fwarehouseview=" + warehouseview + ",fpaymenttermsdef=" + paymenttermsdeff + ",fpaymenttermsview=" + paymenttermsview + ",fcurrencydef=" + currencydeff + ",fcurrencyview=" + currencyview + ",fplaceofsupplydef=" + placeofsupplydeff + ",fplaceofsupplyview=" + placeofsupplyview + ",fshiptodef=" + shiptodeff + ",fshiptoview=" + shiptoview + ",fcustomerorderno=" + customerordernoview + ",forderdate=" + orderdateview + ",fupdatestockdef=" + updatestockdef + ",fupdatestockview=" + updatestockview + ",fmakereceiptdef=" + makereceiptdef + ",fmakereceiptview=" + makereceiptview + ",finvoicedate=" + invoicedate + ",finvoiceno=" + invoiceno + ",fupdatefinance=" + updatefinance + ",froundoffauto=" + roundoff + ",froundoffaccpost=" + roundofaccpost + ",fstockvalue='" + stockvalue + "' where fvoucherindex=" + vtype + "", con);

                command.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch
            {
                con.Close();

                return false;
            }
        }


        public bool GetDefaultandView(int vtype, ComboBox debitaccdef, ComboBox debitaccview, ComboBox creditaccdef, ComboBox creditaccview, ComboBox costcenterdef, ComboBox costcenterview, ComboBox warehousedef, ComboBox warehouseview, ComboBox paymenttermsdef, ComboBox paymenttermsview, ComboBox currencydef, ComboBox currencydview, ComboBox posupplydef, ComboBox posupplyview, CheckBox shiptodef, ComboBox shiptoview, CheckBox updatestockdef, ComboBox updatestockview, CheckBox makereceiptdef, ComboBox makereceiptview, ComboBox customerorderno, ComboBox orderdate, ComboBox invoicedate, ComboBox invoiceno, CheckBox updatefinance, CheckBox roff, ComboBox roffaccpost, TextBox stockval)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[GetDefaultandViewSITSFields]";
                cmd.Parameters.AddWithValue("@fvouindex", vtype);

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

                cmd.Parameters.Add("@froundoffauto", SqlDbType.Int);
                cmd.Parameters["@froundoffauto"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@froundoffaccpost", SqlDbType.Int);
                cmd.Parameters["@froundoffaccpost"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fstockvalue", SqlDbType.VarChar, 5000);
                cmd.Parameters["@fstockvalue"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();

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

                int froundoffauto = (int)cmd.Parameters["@froundoffauto"].Value;

                int froundoffaccpost = (int)cmd.Parameters["@froundoffaccpost"].Value;

                String fstockvalue = (string)cmd.Parameters["@fstockvalue"].Value;

                debitaccdef.SelectedValue = fdebitAccdef.ToString();

                debitaccview.SelectedIndex = fdebitAccview;

                creditaccdef.SelectedValue = fcreditAccdef.ToString();

                creditaccview.SelectedIndex = fcreditAccview;

                costcenterdef.SelectedValue = fcostcenterdef.ToString();

                costcenterview.SelectedIndex = fcostcenterview;

                warehousedef.SelectedValue = fwarehousedef.ToString();

                warehouseview.SelectedIndex = fwarehouseview;

                paymenttermsdef.SelectedValue = fpaymenttermsdef.ToString();

                paymenttermsview.SelectedIndex = fpaymenttermsview;

                currencydef.SelectedValue = fcurrencydef.ToString();

                currencydview.SelectedIndex = fcurrencyview;

                posupplydef.SelectedValue = fplaceofsupplydef.ToString();

                posupplyview.SelectedIndex = fplaceofsupplyview;

                

                if (fshiptodef == 0)
                {
                    shiptodef.Checked = false;
                }
                else
                {
                    shiptodef.Checked = true;
                }

                shiptoview.SelectedIndex = fshiptoview;

                if (fupdatestockdef == 0)
                {
                    updatestockdef.Checked = false;
                }
                else
                {
                    updatestockdef.Checked = true;
                }

                updatestockview.SelectedIndex = fupdatestockview;

                if (fmakereceiptdef == 0)
                {
                    makereceiptdef.Checked = false;
                }
                else
                {
                    makereceiptdef.Checked = true;
                }

                makereceiptview.SelectedIndex = fmakereceiptview;

                customerorderno.SelectedIndex = fcustomerorderno;

                orderdate.SelectedIndex = forderdate;

                invoicedate.SelectedIndex = finvoicedate;

                invoiceno.SelectedIndex = finvoiceno;

                if (fupdatefinance == 0)
                {
                    updatefinance.Checked = false;
                }
                else
                {
                    updatefinance.Checked = true;
                }

                if (froundoffauto == 0)
                {
                    roff.Checked = false;
                }
                else
                {
                    roff.Checked = true;
                }

                roffaccpost.SelectedValue = froundoffaccpost.ToString();

                stockval.Text = fstockvalue;

                con.Close();

                return true;
                
            }
            catch
            {
                con.Close();

                return false;
            }
        }


        public bool Updatedgv(String update, String count, int vindex)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("update fl_salesinvoicetransactionsettings set fdgvsettings='" + update + "',fdgvcount='" + count + "' where fvoucherindex=" + vindex + "", con);

                command.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch
            {
                con.Close();

                return false;
            }
        }

        

        




       


        public bool loadDefaultandViewproductitem(int vindex, RadioButton productname, RadioButton barcode, RadioButton barcode1,TextBox declaration)
        {
            string cmdquery = "";
            int addition4 = 0;
            string dec = "";
            try
            {
                con = connget.Getcompanyconnection();
                cmdquery = "select fcustom1DBname,fcustom2DBname from fl_salesinvoicetransactionsettings  where fvoucherindex=" + vindex + "";
            


                SqlCommand cmd = new SqlCommand(cmdquery, con);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {

                        string product = (string)(reader["fcustom1DBname"]);
                        dec = (string)(reader["fcustom2DBname"]);
                      
                        declaration.Text = dec.Replace("\r\n", "\r\n");
                       

                        try
                        {

                            addition4 = Convert.ToInt32(product);
                            
                        }
                        catch
                        {
                            addition4 = 0;
                        }
                    }


                }


                if (addition4 == 0)
                {
                    productname.Checked = true;
                }
                else if (addition4 == 1)
                {
                    barcode.Checked = true;
                }
                else if (addition4 == 2)
                {
                    barcode1.Checked = true;
                }

                con.Close();
                return true;


            }
            catch
            {
                con.Close();
                return false;
            }
        }


        public bool UpdateDefaultandViewproductitem(int vtype, string productname)
        {
            try
            {



                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("update fl_salesinvoicetransactionsettings set fcustom1DBname='" + productname + "' where fvoucherindex=" + vtype + "", con);


                command.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch
            {
                con.Close();

                return false;
            }
        }


        public bool Updatedeclaration(int vtype, string declaration)
        {
            try
            {



                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("update fl_salesinvoicetransactionsettings set fcustom2DBname='" + declaration + "' where fvoucherindex=" + vtype + "", con);

                MessageBox.Show("update fl_salesinvoicetransactionsettings set fcustom2DBname='" + declaration + "' where fvoucherindex=" + vtype + "");
                command.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch
            {
                con.Close();

                return false;
            }
        }




    }
}
