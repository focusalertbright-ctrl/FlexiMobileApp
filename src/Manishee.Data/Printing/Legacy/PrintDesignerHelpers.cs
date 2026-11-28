// Ported verbatim from the desktop: the ICommonFunctions / IPrintSettings / Imprintsetting methods frm_reportsettings
// calls, and the DTO classes of DGVReportSettings.cs. Only "connget" is a stand-in and string searches are ordinal.
#pragma warning disable CS0168, CS0219, CS0162, CS8600, CS8601, CS8602, CS8603, CS8604, CS8618, CS8625, IDE0059, IDE0060
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace Manishee.Data.Printing.Legacy;

internal interface ICommonFunctions
{
    String PrintRemoveTextboxSettings(String allvalue, String from, String to);
    String PrintSettVisibility(String txtvalue, int flag, String boxtype);
    String PrintRemoveSettings(String allvalue, String from, String to);
    String Settingvalue(String value,String FirstString);
    String printsettings(String val1, String insertvalue, String insert, String removeto, String removefrom);
    String SettingValueForFieldType(String firststring, String name);
    String SettingsForLessGreater(String vals, String pattern, String replacement);
    String printInsertsettings(String val1, String insertvalue, String insert);
    String printInsertBeforesettings(String val1, String insertvalue, String insert);
    String PrintFindMMent(String allvalue, String from, String to);
    String printsettingsTable(String val1, String val2, String val3, String cstyle, String Textstyle, String tablevalue, String bordervalue, int v);
    String PrintSettingsLastValuesGet(String allvalue, String from);
    String GetString(String table, int mid, String columnname);
    String GetTransactionCustomField(String columnname, String table, int vouchertype);
    String PrintHSettings(String allvalue, String from, String to);
    DataTable GetPrintDetails();
    String SettingValueforsemi(String value, String FirstString);
    String PrintSettingsLastValues(String allvalue, String from);
    String PrintSettingsForFindValues(String allvalue, String from, String to);
    String GetPrintSettingsDRCR(String table, int vindex);
    DataTable GetPrintSettingCustom(String qry,int vindex, String table);
    String CheckDuplicateDefaultFile(String name, int vindex, String Storeproc);
}

internal sealed class CommonFunctionClass(Connection connget) : ICommonFunctions
{
    public SqlConnection con;

        public String PrintRemoveTextboxSettings(String allvalue, String from, String to)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";
                

                rectv1 = allvalue.IndexOfOrdinal(from);

                value = allvalue.Substring(rectv1);

                rectv2 = value.IndexOfOrdinal(to) + to.Length;

                val = allvalue.Substring(rectv1, rectv2);

                

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }

        public String PrintSettVisibility(String txtvalue, int flag, String boxtype)
        {
            String value = txtvalue;
            try
            {
                String visiblechk = PrintRemoveTextboxSettings(value, "<Visibility>", "</Visibility>");

                if (visiblechk != "")
                {
                    value = PrintRemoveSettings(value, "<Visibility>", "</Visibility>");
                }
                string visible = "";
                if (flag == 0)
                {
                    visible = @"<Visibility><Hidden>true</Hidden></Visibility>";
                }
                else
                {
                    visible = @"<Visibility><Hidden>false</Hidden></Visibility>";
                }

                value = printInsertBeforesettings(value, visible, boxtype);

                return value;

            }
            catch
            {
                return "";
            }
        }

        public String PrintRemoveSettings(String allvalue, String from, String to)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOfOrdinal(from);

                value = allvalue.Substring(rectv1);

                rectv2 = value.IndexOfOrdinal(to) + to.Length;

                allvalue = allvalue.Remove(rectv1, rectv2);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }

        public String Settingvalue(String value,String FirstString)
        {
            try
            {

                
                String middle = "";
                String LastString = ",";

                string FinalString;
                //09092023
                int chkpos = value.IndexOfOrdinal(FirstString);
                String chkposstring = value.Substring(chkpos);
                //09092023

                int Pos1 = value.IndexOfOrdinal(FirstString) + FirstString.Length;
                middle = value.Substring(Pos1);

                // MessageBox.Show(middle);


                int Pos2 = middle.IndexOfOrdinal(LastString);
                FinalString = value.Substring(Pos1, Pos2);

                return FinalString;
            }

            catch (Exception E)
            {
                return "";
            }
        }

        public String printsettings(String val1, String insertvalue, String insert, String removeto, String removefrom)
        {
            String value = "";
            try
            {
                String posfind = "";

                int pos = val1.IndexOfOrdinal(insert) + insert.Length;

                val1 = val1.Insert(pos, insertvalue);

                

                int oldpos = val1.IndexOfOrdinal(removefrom);

                posfind = val1.Substring(oldpos);

                

                int oldpos2 = posfind.IndexOfOrdinal(removeto) + removeto.Length;

                val1 = val1.Remove(oldpos, oldpos2);

                value = val1;

                return value;

            }
            catch
            {
                value = "";

                return value;
            }
        }

        public String SettingValueForFieldType(String firststring, String name)
        {
            string FinalString = "";


            try
            {

                int Pos1 = name.IndexOfOrdinal(firststring);

                if (Pos1 != -1)
                {
                    int pos = name.IndexOfOrdinal(firststring) + firststring.Length;

                    FinalString = name.Substring(pos);
                }

                return FinalString;

            }

            catch (Exception E)
            {
                return "";
            }
        }

        public String SettingsForLessGreater(String vals, String pattern, String replacement)
        {
            String results = "";
            try
            {
                Regex rgx = new Regex(pattern);
                results = rgx.Replace(vals, replacement);
                return results;

            }
            catch
            {
                return "";
            }

        }

        public String printInsertsettings(String val1, String insertvalue, String insert)
        {
            String value = "";
            try
            {
               

                int pos = val1.IndexOfOrdinal(insert) + insert.Length;

                val1 = val1.Insert(pos, insertvalue);

                value = val1;

                return value;

            }
            catch
            {
                value = "";

                return value;
            }
        }

        public String printInsertBeforesettings(String val1, String insertvalue, String insert)
        {
            String value = "";
            try
            {


                int pos = val1.IndexOfOrdinal(insert);

                if (pos < 0)
                {
                    value = "";
                }
                else
                {
                    val1 = val1.Insert(pos, insertvalue);

                    value = val1;
                }
                

                return value;

            }
            catch
            {
                value = "";

                return value;
            }
        }

        public String PrintFindMMent(String allvalue, String from, String to)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOfOrdinal(from) + from.Length;

                value = allvalue.Substring(rectv1);

                rectv2 = value.IndexOfOrdinal(to);

                allvalue = allvalue.Substring(rectv1, rectv2);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }

        public String printsettingsTable(String val1, String val2, String val3, String cstyle, String Textstyle, String tablevalue, String bordervalue, int v)
        {
            String value = "";
            try
            {
                String qu=@"""";

                String posfind = "";

                String txtbox = "<Textbox Name=" + qu + "lbl_product_tablix" + qu + ">";

                int pos = val1.IndexOfOrdinal(txtbox) + txtbox.Length;

                String txtname = "<Textbox Name=" + qu + "tablix_txt" + v + "" + qu + ">";

                String txt = "<rd:DefaultName>tablix_txt" + v + "</rd:DefaultName>";

                val1 = val1.Insert(pos, txtname);

                val1 = val1.Remove(0, pos);

                String value1 = printsettings(val1, tablevalue, "</Value>", "</Value>", "<Value>");

                value1 = printsettings(value1, cstyle, "</Style>", "</Style>", "<Style>");
                
                
                
                String value2 = printsettings(val2, Textstyle, "<Style />", "<Style />", "<Style />");


                String value3 = printsettings(val3, txt, "</rd:DefaultName>", "</rd:DefaultName>", "<rd:DefaultName>");


                String value4 = printsettings(value3, bordervalue, "</Border>", "</Border>", "<Border>");


                

                if ((value1 != "") && (value2 != "") && (value4 != ""))
                {
                    value = value1 + value2 + value4;

                }
                else
                {
                    value = "";
                }
                return value;
               
            }
            catch
            {
                value = "";

                return value;
            }
        }

        public String PrintSettingsLastValuesGet(String allvalue, String from)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOfOrdinal(from) + from.Length;

                allvalue = allvalue.Substring(rectv1);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }

        public String GetString(String table, int mid, String columnname)
        {
            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + columnname + " from " + table + " where fvoucherindex=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;
                    }
                    else
                    {
                        con.Close();

                        return "";
                    }
                }
            }
            catch
            {
                con.Close();

                return "";
            }
        }

        public String GetTransactionCustomField(String columnname, String table, int vouchertype)
        {

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select " + columnname + " from " + table + " where fvoucherindex=" + vouchertype + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return "";
            }

        }

        public String PrintHSettings(String allvalue, String from, String to)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOfOrdinal(from) + from.Length;

                value = allvalue.Substring(rectv1);

                rectv2 = value.IndexOfOrdinal(to);

                allvalue = allvalue.Remove(rectv1, rectv2);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }

        public DataTable GetPrintDetails()
        {
            DataTable dt = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter("select * from flview_printsettings where ffinid in(-1)", con);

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

        public String SettingValueforsemi(String value, String FirstString)
        {
            try
            {


                String middle = "";
                String LastString = ";";

                string FinalString;
                int Pos1 = value.IndexOfOrdinal(FirstString) + FirstString.Length;
                middle = value.Substring(Pos1);

              
                int Pos2 = middle.IndexOfOrdinal(LastString);
                FinalString = value.Substring(Pos1, Pos2);

                return FinalString;
            }

            catch (Exception E)
            {
                return "";
            }
        }

        public String PrintSettingsLastValues(String allvalue, String from)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOfOrdinal(from);

                allvalue = allvalue.Substring(rectv1);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }

        public String PrintSettingsForFindValues(String allvalue, String from, String to)
        {
            String val = "";
            try
            {
                int rectv1 = 0;
                int rectv2 = 0;
                String value = "";

                rectv1 = allvalue.IndexOfOrdinal(from) + from.Length;

                value = allvalue.Substring(rectv1);

                rectv2 = value.IndexOfOrdinal(to) + to.Length;

                allvalue = allvalue.Substring(rectv1, rectv2);

                val = allvalue;

                return val;
            }
            catch
            {
                val = "";
                return val;
            }
        }

        public String GetPrintSettingsDRCR(String table, int vindex)
        {

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select AccountSign from " + table + " where fvouchertype=" + vindex + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();

                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return "";
            }

        }

        public DataTable GetPrintSettingCustom(String qry,int vindex, String table)
        {
            DataTable dt = new DataTable();
            String query = "";
            try
            {

                con = connget.Getcompanyconnection();

                query = "select " + qry + " from " + table + " where fvoucherindex=" + vindex + "";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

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

        public String CheckDuplicateDefaultFile(String name, int vindex, String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", name);
                cmd.Parameters.AddWithValue("@fvindex", vindex);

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

}

internal interface IPrintSettings
{
    DataTable GetPrintSettingsValues(String filename, int vindex);
    int GetmasteridPS(String name, int vindex);
    String GetOverallPS(int mid);
    int InsertPrintSettings(int vindex, String filename, int header, int shipto, int complogo, int name, String hname, int hsn, String dgvcustom, String dgvbody, int dgvbodycnt, String dgvfooter, int dgvfootercnt, String body, String page, String overall, int fflg, int fflg1, String docname, String docformula, int sdef, int footervd, int factive, String ffsname);
    bool UpdatePrintSettings(int masid, int vindex, String filename, int header, int shipto, int complogo, int name, String hname, int hsn, String dgvcustom, String dgvbody, int dgvbodycnt, String dgvfooter, int dgvfootercnt, String body, String page, String overall, int fflg, int fflg1, String docname, String docformula, int sdef, int footervd, int factive, String ffsname);
}

internal sealed class PrintsettingsClass(Connection connget) : IPrintSettings
{
    public SqlConnection con;

        public DataTable GetPrintSettingsValues(String filename, int vindex)
        {
            DataTable dt = new DataTable();

            try
            {

                con = connget.Getcompanyconnection();


                SqlDataAdapter da = new SqlDataAdapter("select fmasterid,fheader,fshipto,fcomplogo,fname,fhname,fhsn,fdgvcustom,fdgvbody,fdgvbodycnt,fdgvfooter,fdgvfootercnt,fflg1,fdocname,fdocformula,fsdef,ffootervd,factive from fl_printsettings where fvoucherindex=" + vindex + " and ffilename=@name and fflg<>0 and fflg<>1", con);
                da.SelectCommand.Parameters.Add("@name", SqlDbType.VarChar, 8000).Value = filename;  // web: a parameter, not pasted into the SQL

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

        public int GetmasteridPS(String name, int vindex)
        {

            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select fmasterid from fl_printsettings where ffilename=@name and fvoucherindex=" + vindex + "", con);
                command.Parameters.Add("@name", SqlDbType.VarChar, 8000).Value = name;  // web: a parameter, not pasted into the SQL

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

        public String GetOverallPS(int mid)
        {



            try
            {
                con = connget.Getcompanyconnection();

                SqlCommand command = new SqlCommand("select foverall from fl_printsettings where fmasterid=" + mid + "", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return "";
            }

        }

        public int InsertPrintSettings(int vindex, String filename, int header, int shipto, int complogo, int name, String hname, int hsn, String dgvcustom, String dgvbody, int dgvbodycnt, String dgvfooter, int dgvfootercnt, String body, String page, String overall, int fflg, int fflg1, String docname, String docformula, int sdef, int footervd, int factive, String ffsname)
        {
            int id = 0;

            try
            {
                
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[InsertPrintSettings]";
                cmd.Parameters.AddWithValue("@fmasid", 1);
                cmd.Parameters.AddWithValue("@fvoucherindex", vindex);
                cmd.Parameters.AddWithValue("@ffilename", filename);
                cmd.Parameters.AddWithValue("@fheader", header);
                cmd.Parameters.AddWithValue("@fshipto", shipto);
                cmd.Parameters.AddWithValue("@fcomplogo", complogo);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fhname", hname);
                cmd.Parameters.AddWithValue("@fhsn", hsn);
                cmd.Parameters.AddWithValue("@fdgvcustom", dgvcustom);
                cmd.Parameters.AddWithValue("@fdgvbody", dgvbody);
                cmd.Parameters.AddWithValue("@fdgvbodycnt", dgvbodycnt);

                cmd.Parameters.AddWithValue("@fdgvfooter", dgvfooter);
                cmd.Parameters.AddWithValue("@fdgvfootercnt", dgvfootercnt);
                cmd.Parameters.AddWithValue("@fbody", body);
                cmd.Parameters.AddWithValue("@fpage", page);
                cmd.Parameters.AddWithValue("@foverall", overall);
                cmd.Parameters.AddWithValue("@fflg", fflg);
                cmd.Parameters.AddWithValue("@fflg1", fflg1);

                cmd.Parameters.AddWithValue("@fdocname", docname);
                cmd.Parameters.AddWithValue("@fdocformula", docformula);
                cmd.Parameters.AddWithValue("@fsdef", sdef);
                cmd.Parameters.AddWithValue("@ffootervd", footervd);

                cmd.Parameters.AddWithValue("@factive", factive);
                cmd.Parameters.AddWithValue("@ffsname", ffsname);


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

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Print Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Print Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                

                return 0;

            }
        }

        public bool UpdatePrintSettings(int masid, int vindex, String filename, int header, int shipto, int complogo, int name, String hname, int hsn, String dgvcustom, String dgvbody, int dgvbodycnt, String dgvfooter, int dgvfootercnt, String body, String page, String overall, int fflg, int fflg1, String docname, String docformula, int sdef, int footervd, int factive, String ffsname)
        {
            
            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[UpdatePrintSettings]";
                cmd.Parameters.AddWithValue("@fmasterid", masid);
                cmd.Parameters.AddWithValue("@fvoucherindex", vindex);
                cmd.Parameters.AddWithValue("@ffilename", filename);
                cmd.Parameters.AddWithValue("@fheader", header);
                cmd.Parameters.AddWithValue("@fshipto", shipto);
                cmd.Parameters.AddWithValue("@fcomplogo", complogo);
                cmd.Parameters.AddWithValue("@fname", name);
                cmd.Parameters.AddWithValue("@fhname", hname);
                cmd.Parameters.AddWithValue("@fhsn", hsn);
                cmd.Parameters.AddWithValue("@fdgvcustom", dgvcustom);
                cmd.Parameters.AddWithValue("@fdgvbody", dgvbody);
                cmd.Parameters.AddWithValue("@fdgvbodycnt", dgvbodycnt);

                cmd.Parameters.AddWithValue("@fdgvfooter", dgvfooter);
                cmd.Parameters.AddWithValue("@fdgvfootercnt", dgvfootercnt);
                cmd.Parameters.AddWithValue("@fbody", body);
                cmd.Parameters.AddWithValue("@fpage", page);
                cmd.Parameters.AddWithValue("@foverall", overall);
                cmd.Parameters.AddWithValue("@fflg", fflg);
                cmd.Parameters.AddWithValue("@fflg1", fflg1);

                cmd.Parameters.AddWithValue("@fdocname", docname);
                cmd.Parameters.AddWithValue("@fdocformula", docformula);
                cmd.Parameters.AddWithValue("@fsdef", sdef);
                cmd.Parameters.AddWithValue("@ffootervd", footervd);

                cmd.Parameters.AddWithValue("@factive", factive);
                cmd.Parameters.AddWithValue("@ffsname", ffsname);


                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;



                cmd.ExecuteNonQuery();




                int stat = (int)cmd.Parameters["@status"].Value;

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

}

internal interface Imprintsetting
{
    String CheckDuplicate(String name, int vindex, int mid, String Storeproc);
}

internal sealed class fl_mprintsetting(Connection connget) : Imprintsetting
{
    public SqlConnection con;

        public String CheckDuplicate(String name,int vindex, int mid, String Storeproc)
        {

            try
            {

                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[" + Storeproc + "]";
                cmd.Parameters.AddWithValue("@master", name);
                cmd.Parameters.AddWithValue("@vindex", vindex);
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
}

/// <summary>The web runs where the database is: the desktop's "Contacts server" check always passes.</summary>
internal sealed class GetRegistryValues
{
    public string GetRegistryName(string name) => name == "ServerType" ? "Server" : "";
}

/// <summary>ConfigurationManager.ConnectionStrings["companycon"]: only its database name is read (and not used).</summary>
internal static class ConfigurationManager
{
    [ThreadStatic] private static string? _companyConnection;
    public static string CompanyConnection { get => _companyConnection ?? ""; set => _companyConnection = value; }
    public static IReadOnlyDictionary<string, (string ConnectionString, int _)> ConnectionStrings =>
        new Dictionary<string, (string, int)> { ["companycon"] = (CompanyConnection, 0) };
}

class DGVReportSettings
{
    public String fieldname { get; set; }
    public String fdbname { get; set; }
    public int findex { get; set; }
    public Double fwidth { get; set; }
    public String fRoff { get; set; }
    public String fformula { get; set; }
    public String ftotal { get; set; }
    public String fcolumnhbold { get; set; }
    public String frowhbold { get; set; }
    public String fcolumntalign { get; set; }
    public String frowtalign { get; set; }
}

class DGVPrintRowSettings
{
    public String fieldname { get; set; }
    public String fdbname { get; set; }
    public Double findex { get; set; }
    public String fRoff { get; set; }
    public String fformula { get; set; }
    public String fcolumnhbold { get; set; }
    public String frowhbold { get; set; }
    public String fcolumntalign { get; set; }
    public String frowtalign { get; set; }
}

class DGVPrintsettings
{
    public String fdbname { get; set; }
    public String froff { get; set; }
    public String fformula { get; set; }
    public String findex { get; set; }
    public String fwidth { get; set; }
    public String ftotal { get; set; }
}

class DGVPrintCustom
{
    public String cusfield { get; set; }
    public String cusfieldname { get; set; }
    public String cuscapcha { get; set; }
    public int cusindex { get; set; }
    public String cusdtype { get; set; }
}

class DGVPrintCustom1
{
    public String cusfield { get; set; }
    public String cusfieldname { get; set; }
    public String cuscapcha { get; set; }
    public int cusindex { get; set; }
    public String cusdtype { get; set; }
}

class Withoutdecimal { public string name { get; set; } }
class Withdecimal { public string name { get; set; } }
class withextra { public string name { get; set; } public string type { get; set; } }
class WithScreenFoot { public string name { get; set; } }
