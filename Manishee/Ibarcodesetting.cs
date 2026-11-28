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
using System.Globalization;

namespace Manishee
{
    interface Ibarcodesetting
    {

        DataTable getsetting(DataGridView dgv_bar);

        int Insertfl_barcode(int fid, string fvouchertype, string fbarlname, string fwidth, string fheight, string fleftmargin, string fgap, string fhorizontal, string fvertical, string fcol1, string fcol2);

        bool Updatefl_barcode(int fid, string fvouchertype, string fbarlname, string fwidth, string fheight, string fleftmargin, string fgap, string fhorizontal, string fvertical, string fcol1, string fcol2);

        string bcode(string code);

        string code();


        bool reportDelete(int index);
        string barname(int index);

        List<String> rolecontrol();
        int Tcount();


    }

    class fl_barcode : Ibarcodesetting
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        Iemailtemplate dlist = new fl_emailtemplate();
         string cd="";

         DataTable promaster = new DataTable();
         DataTable ratmaster = new DataTable();
         List<string> Pmastername = new List<string>();
         List<string> Rmastername = new List<string>();
         int count = 0;
        public DataTable getsetting(DataGridView dgv_bar)
        {

            ComboBox cnv_vouchertype = new ComboBox();
            //dlist.LoadVoucherType(cnv_vouchertype);
            string voucherflg = "";
           /* if(fname =="frm_salinv")
            {
                voucherflg = "3000";
            }*/
            
            DataTable dtab = new DataTable();
            
                con = connget.Getcompanyconnection();
                SqlDataAdapter dgvcm = new SqlDataAdapter("select fid,fvouchertype,fbarlname,fwidth,fheight,fleftmargin,fgap,fhorizontal,fvertical,fcol1,fcol2 from fl_barcode", con);

                // Clear the existing columns before filling the DataGridView
                dgv_bar.Columns.Clear();






                dgvcm.Fill(dtab);

                count = dtab.Rows.Count;

               try
{
    // ... (your existing code)

    DataGridViewComboBoxColumn comboBoxColumn = new DataGridViewComboBoxColumn();
    comboBoxColumn.HeaderText = "Voucher Type";
    comboBoxColumn.DataPropertyName = "fvouchertype";
    comboBoxColumn.DisplayMember = "fvouchername";
    comboBoxColumn.ValueMember = "fvouchertype";
    comboBoxColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
    dgv_bar.Columns.Add(comboBoxColumn);

    con = connget.Getcompanyconnection();

    SqlDataAdapter da = new SqlDataAdapter("select fvouchertype, fvouchername from fl_vouchertypes order by fvouchername", con);

    DataTable dt = new DataTable();
    da.Fill(dt);
    DataRow newRow = dt.NewRow();
    newRow["fvouchername"] = "";
    newRow["fvouchertype"] = 0;

    // Insert the new row at position 0
    dt.Rows.InsertAt(newRow, 0);

    comboBoxColumn.DataSource = dt;

    con.Close();

    DataGridViewTextBoxColumn newColumn = new DataGridViewTextBoxColumn();
    newColumn.DataPropertyName = "fbarlname";
    dgv_bar.Columns.Add(newColumn);
    DataGridViewTextBoxColumn newColumn1 = new DataGridViewTextBoxColumn();
    newColumn1.DataPropertyName = "fwidth";
    dgv_bar.Columns.Add(newColumn1);
    DataGridViewTextBoxColumn newColumn2 = new DataGridViewTextBoxColumn();
    newColumn2.DataPropertyName = "fheight";
    dgv_bar.Columns.Add(newColumn2);
    DataGridViewTextBoxColumn newColumn3 = new DataGridViewTextBoxColumn();
    newColumn3.DataPropertyName = "fleftmargin";
    dgv_bar.Columns.Add(newColumn3);
    DataGridViewTextBoxColumn newColumn4 = new DataGridViewTextBoxColumn();
    newColumn4.DataPropertyName = "fgap";
    dgv_bar.Columns.Add(newColumn4);
    DataGridViewTextBoxColumn newColumn5 = new DataGridViewTextBoxColumn();
    newColumn5.DataPropertyName = "fhorizontal";
    dgv_bar.Columns.Add(newColumn5);

  





    DataGridViewComboBoxColumn MainBarcode = new DataGridViewComboBoxColumn();
    MainBarcode.HeaderText = "MainColumn";
    MainBarcode.DataPropertyName = "fvertical";
    MainBarcode.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
    dgv_bar.Columns.Add(MainBarcode);
    MainBarcode.Items.Add("");
    MainBarcode.Items.Add("fname");
    MainBarcode.Items.Add("fcode");
    MainBarcode.Items.Add("fbarcode");
    MainBarcode.Items.Add("fbarcode1");
   // MainBarcode.Items.Add("fbarcode2");


    DataGridViewComboBoxColumn productmaster = new DataGridViewComboBoxColumn();
    productmaster.HeaderText = "Customize1";
    productmaster.DataPropertyName = "fcol1";
    productmaster.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
    dgv_bar.Columns.Add(productmaster);
    con = connget.Getcompanyconnection();

    SqlDataAdapter pda = new SqlDataAdapter("select * from fl_productmaster order by fname", con);


    pda.Fill(promaster);

    string[] columnNames = new string[promaster.Columns.Count];
    /*for (int i = 0; i < promaster.Columns.Count; i++)
    {
        columnNames[i] = promaster.Columns[i].ColumnName;
    }

    Pmastername.AddRange(columnNames);*/
    List<string> proitems = new List<string>();
    proitems.Add("");
  
    for (int i = 0; i < promaster.Columns.Count; i++)
    {
        if (promaster.Columns[i].ColumnName != "ftax" && promaster.Columns[i].ColumnName != "fcostcenter" && promaster.Columns[i].ColumnName != "fwarehouse" && promaster.Columns[i].ColumnName != "fIsGrp" && promaster.Columns[i].ColumnName != "fValuationMethod" && promaster.Columns[i].ColumnName != "fAccounType" && promaster.Columns[i].ColumnName != "fproductcategory")
        {
        //productmaster.Items.Add(promaster.Columns[i].ColumnName);
            proitems.Add(promaster.Columns[i].ColumnName);
        }
    }

    proitems.Add("bovrr0");
    proitems.Add("bovrr1");
    proitems.Add("bovrr2");
    proitems.Add("bovrr3");
    proitems.Add("bovrr4");
    proitems.Add("bovrr5");
    proitems.Add("bovrr6");
    proitems.Add("bovrr7");
    proitems.Add("bovrr8");

    proitems.Add("sovrr0");
    proitems.Add("sovrr1");
    proitems.Add("sovrr2");
    proitems.Add("sovrr3");
    proitems.Add("sovrr4");
    proitems.Add("sovrr5");
    proitems.Add("sovrr6");
    proitems.Add("sovrr7");
    proitems.Add("sovrr8");


    proitems.Add("baccr0");
    proitems.Add("baccr1");
    proitems.Add("baccr2");
    proitems.Add("baccr3");
    proitems.Add("baccr4");
    proitems.Add("baccr5");
    proitems.Add("baccr6");
    proitems.Add("baccr7");
    proitems.Add("baccr8");

    proitems.Add("saccr0");
    proitems.Add("saccr1");
    proitems.Add("saccr2");
    proitems.Add("saccr3");
    proitems.Add("saccr4");
    proitems.Add("saccr5");
    proitems.Add("saccr6");
    proitems.Add("saccr7");
    proitems.Add("saccr8");


    proitems.Add("bcosr0");
    proitems.Add("bcosr1");
    proitems.Add("bcosr2");
    proitems.Add("bcosr3");
    proitems.Add("bcosr4");
    proitems.Add("bcosr5");
    proitems.Add("bcosr6");
    proitems.Add("bcosr7");
    proitems.Add("bcosr8");

    proitems.Add("scosr0");
    proitems.Add("scosr1");
    proitems.Add("scosr2");
    proitems.Add("scosr3");
    proitems.Add("scosr4");
    proitems.Add("scosr5");
    proitems.Add("scosr6");
    proitems.Add("scosr7");
    proitems.Add("scosr8");
    productmaster.DataSource=proitems;
   /* productmaster.Items.Add("bovrr0");
    productmaster.Items.Add("bovrr1");
    productmaster.Items.Add("bovrr2");
    productmaster.Items.Add("bovrr3");
    productmaster.Items.Add("bovrr4");
    productmaster.Items.Add("bovrr5");
    productmaster.Items.Add("bovrr6");
    productmaster.Items.Add("bovrr7");
    productmaster.Items.Add("bovrr8");

    productmaster.Items.Add("sovrr0");
    productmaster.Items.Add("sovrr1");
    productmaster.Items.Add("sovrr2");
    productmaster.Items.Add("sovrr3");
    productmaster.Items.Add("sovrr4");
    productmaster.Items.Add("sovrr5");
    productmaster.Items.Add("sovrr6");
    productmaster.Items.Add("sovrr7");
    productmaster.Items.Add("sovrr8");


    productmaster.Items.Add("baccr0");
    productmaster.Items.Add("baccr1");
    productmaster.Items.Add("baccr2");
    productmaster.Items.Add("baccr3");
    productmaster.Items.Add("baccr4");
    productmaster.Items.Add("baccr5");
    productmaster.Items.Add("baccr6");
    productmaster.Items.Add("baccr7");
    productmaster.Items.Add("baccr8");

    productmaster.Items.Add("saccr0");
    productmaster.Items.Add("saccr1");
    productmaster.Items.Add("saccr2");
    productmaster.Items.Add("saccr3");
    productmaster.Items.Add("saccr4");
    productmaster.Items.Add("saccr5");
    productmaster.Items.Add("saccr6");
    productmaster.Items.Add("saccr7");
    productmaster.Items.Add("saccr8");


    productmaster.Items.Add("bcosr0");
    productmaster.Items.Add("bcosr1");
    productmaster.Items.Add("bcosr2");
    productmaster.Items.Add("bcosr3");
    productmaster.Items.Add("bcosr4");
    productmaster.Items.Add("bcosr5");
    productmaster.Items.Add("bcosr6");
    productmaster.Items.Add("bcosr7");
    productmaster.Items.Add("bcosr8");

    productmaster.Items.Add("scosr0");
    productmaster.Items.Add("scosr1");
    productmaster.Items.Add("scosr2");
    productmaster.Items.Add("scosr3");
    productmaster.Items.Add("scosr4");
    productmaster.Items.Add("scosr5");
    productmaster.Items.Add("scosr6");
    productmaster.Items.Add("scosr7");
    productmaster.Items.Add("scosr8");*/
    //productmaster.DataSource = Pmastername;




    DataGridViewComboBoxColumn rateMas = new DataGridViewComboBoxColumn();
    rateMas.HeaderText = "Customize2";
    rateMas.DataPropertyName = "fcol2";
    rateMas.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
    dgv_bar.Columns.Add(rateMas);
    rateMas.DataSource = proitems;
    /*rateMas.Items.Add("");

    for (int i = 0; i < promaster.Columns.Count; i++)
    {

        if (promaster.Columns[i].ColumnName != "ftax" && promaster.Columns[i].ColumnName != "fcostcenter" && promaster.Columns[i].ColumnName != "fwarehouse" && promaster.Columns[i].ColumnName != "fIsGrp" && promaster.Columns[i].ColumnName != "fValuationMethod" && promaster.Columns[i].ColumnName != "fAccounType" && promaster.Columns[i].ColumnName != "fproductcategory")
        {
            rateMas.Items.Add(promaster.Columns[i].ColumnName);
        }
    }
   
    rateMas.Items.Add("bovrr0");
    rateMas.Items.Add("bovrr1");
    rateMas.Items.Add("bovrr2");
    rateMas.Items.Add("bovrr3");
    rateMas.Items.Add("bovrr4");
    rateMas.Items.Add("bovrr5");
    rateMas.Items.Add("bovrr6");
    rateMas.Items.Add("bovrr7");
    rateMas.Items.Add("bovrr8");

    rateMas.Items.Add("sovrr0");
    rateMas.Items.Add("sovrr1");
    rateMas.Items.Add("sovrr2");
    rateMas.Items.Add("sovrr3");
    rateMas.Items.Add("sovrr4");
    rateMas.Items.Add("sovrr5");
    rateMas.Items.Add("sovrr6");
    rateMas.Items.Add("sovrr7");
    rateMas.Items.Add("sovrr8");


    rateMas.Items.Add("baccr0");
    rateMas.Items.Add("baccr1");
    rateMas.Items.Add("baccr2");
    rateMas.Items.Add("baccr3");
    rateMas.Items.Add("baccr4");
    rateMas.Items.Add("baccr5");
    rateMas.Items.Add("baccr6");
    rateMas.Items.Add("baccr7");
    rateMas.Items.Add("baccr8");

    rateMas.Items.Add("saccr0");
    rateMas.Items.Add("saccr1");
    rateMas.Items.Add("saccr2");
    rateMas.Items.Add("saccr3");
    rateMas.Items.Add("saccr4");
    rateMas.Items.Add("saccr5");
    rateMas.Items.Add("saccr6");
    rateMas.Items.Add("saccr7");
    rateMas.Items.Add("saccr8");


    rateMas.Items.Add("bcosr0");
    rateMas.Items.Add("bcosr1");
    rateMas.Items.Add("bcosr2");
    rateMas.Items.Add("bcosr3");
    rateMas.Items.Add("bcosr4");
    rateMas.Items.Add("bcosr5");
    rateMas.Items.Add("bcosr6");
    rateMas.Items.Add("bcosr7");
    rateMas.Items.Add("bcosr8");

    rateMas.Items.Add("scosr0");
    rateMas.Items.Add("scosr1");
    rateMas.Items.Add("scosr2");
    rateMas.Items.Add("scosr3");
    rateMas.Items.Add("scosr4");
    rateMas.Items.Add("scosr5");
    rateMas.Items.Add("scosr6");
    rateMas.Items.Add("scosr7");
    rateMas.Items.Add("scosr8");*/
   


    


   




        dgv_bar.DataSource = dtab;




   
   // dgv_bar.Columns[4].DisplayIndex = 9;
    //dgv_bar.Columns[3].DisplayIndex = 8;

   



    dgv_bar.Columns[2].HeaderText = "Layout Name";
    dgv_bar.Columns[3].HeaderText = "Width";
    dgv_bar.Columns[4].HeaderText = "Height";
    dgv_bar.Columns[5].HeaderText = "Left Margin";
    dgv_bar.Columns[6].HeaderText = "Gap";
    dgv_bar.Columns[7].HeaderText = "Column";
    //dgv_bar.Columns[8].HeaderText = "Maincolumn";
   // dgv_bar.Columns[9].HeaderText = "Customize1";
  //  dgv_bar.Columns[10].HeaderText = "Customize2";

    dgv_bar.Columns[0].Visible = false;
   // dgv_bar.Columns[8].Visible = false;
   // dgv_bar.Columns[9].Visible = false;
    //dgv_bar.Columns[10].Visible = false;
   
    dgv_bar.Columns[1].Width = 150;
    dgv_bar.Columns[2].Width = 150;
    dgv_bar.Columns[3].Width = 150;
    dgv_bar.Columns[4].Width = 150;
    dgv_bar.Columns[5].Width = 150;
    dgv_bar.Columns[6].Width = 150;
    dgv_bar.Columns[9].Width = 150;

   // int columnIndex = dgv_bar.Columns["fvertical"].Index;

    // Set the new display index for the column
   // dgv_bar.Columns["fvertical"].DisplayIndex = 8;
    for (int i = 0; i < dgv_bar.Rows.Count; i++)
    {
        string vName="";
        string Vtype = "";
        con = connget.Getcompanyconnection();

        string v=dgv_bar.Rows[i].Cells[2].Value.ToString();
        Vtype = dgv_bar.Rows[i].Cells[1].Value.ToString();
       
       
        vName = "select fvoucherabr from fl_vouchertypes where fvouchertype=" + Vtype;
        //MessageBox.Show(vName);
        SqlCommand cmd = new SqlCommand(vName, con);


        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            if (reader.Read())
            {

                dgv_bar.Rows[i].Cells[2].Value = (string)(reader["fvoucherabr"]);
               // dgv_bar.Rows[i].Cells[10].Value =Convert.ToString((int)(reader["fvouchertype"]));



                
            }
            else if (!reader.Read())
            {

               
                dgv_bar.Rows[i].Cells[2].Value = v;
         
               
            }
        }
       
    }


        return dtab;
}
catch (Exception ex)
{
    // Handle exceptions properly (logging, displaying error messages, etc.)
    return dtab;
}
        }




        public int  Tcount()
        {
            int cc = 0;
            try{
                cc = count;
                return cc;

            }
            catch{
                return 0;
            }
        }

        public int Insertfl_barcode(int fid, string fvouchertype, string fbarlname, string fwidth, string fheight, string fleftmargin, string fgap, string fhorizontal, string fvertical, string fcol1, string fcol2)
        {

            int vtype = Convert.ToInt32(fvouchertype);
            int id = 0;
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertfl_barcode]";
                cmd.Parameters.AddWithValue("@fid", fid);
                cmd.Parameters.AddWithValue("@fvouchertype", vtype);
                cmd.Parameters.AddWithValue("@fbarlname", fbarlname);
                cmd.Parameters.AddWithValue("@fwidth", fwidth);
                cmd.Parameters.AddWithValue("@fheight", fheight);
                cmd.Parameters.AddWithValue("@fleftmargin", fleftmargin);
                cmd.Parameters.AddWithValue("@fgap", fgap);
                cmd.Parameters.AddWithValue("@fhorizontal", fhorizontal);
                cmd.Parameters.AddWithValue("@fvertical", fvertical);
                cmd.Parameters.AddWithValue("@fcol1", fcol1);
                cmd.Parameters.AddWithValue("@fcol2", fcol2);
                
               
                cmd.Parameters.Add("@dataid", SqlDbType.Int);
                cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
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

                    MessageBox.Show("Data Saved", "Manishee - report", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - report", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                return 0;
            }
        }



        public bool Updatefl_barcode(int fid, string fvouchertype, string fbarlname, string fwidth, string fheight, string fleftmargin, string fgap, string fhorizontal, string fvertical, string fcol1, string fcol2)
        {
            int vtype = Convert.ToInt32(fvouchertype);
            int id = 0;
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Updatefl_barcode]";
                cmd.Parameters.AddWithValue("@fid", fid);
                cmd.Parameters.AddWithValue("@fvouchertype", vtype);
                cmd.Parameters.AddWithValue("@fbarlname", fbarlname);
                cmd.Parameters.AddWithValue("@fwidth", fwidth);
                cmd.Parameters.AddWithValue("@fheight", fheight);
                cmd.Parameters.AddWithValue("@fleftmargin", fleftmargin);
                cmd.Parameters.AddWithValue("@fgap", fgap);
                cmd.Parameters.AddWithValue("@fhorizontal", fhorizontal);
                cmd.Parameters.AddWithValue("@fvertical", fvertical);
                cmd.Parameters.AddWithValue("@fcol1", fcol1);
                cmd.Parameters.AddWithValue("@fcol2", fcol2);
                
                cmd.Parameters.Add("@status", SqlDbType.Int);
                cmd.Parameters["@status"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();

                int status = (int)cmd.Parameters["@status"].Value;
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




        public string bcode(string code)
        {
            try
            {
                cd = code;
                return cd;
            }
            catch
            {
                return "";
            }
        }


        public string code()
        {
            try
            {
           
                return cd;
            }
            catch
            {
                return "";
            }
        }

        public bool reportDelete(int index)
        {
            //delete the data in table
            String sqlqry = "''";
            // nametext = "''";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "delete from fl_barcode where fid=" + index ;
               // MessageBox.Show(sqlqry);
                SqlCommand cmd = new SqlCommand(sqlqry, con);
                cmd.ExecuteNonQuery();
                con.Close();
               // MessageBox.Show("deleted successfully");
                return true;
            }
            catch (Exception E)
            {
                con.Close();
                return false;

            }
        }

        public string barname(int index)
        {
            //delete the data in table
            String sqlqry = "''";
            // nametext = "''";
            string a = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "select fvoucherabr from fl_vouchertypes where fvouchertype=" + index;
               // MessageBox.Show(sqlqry);
                SqlCommand cmd = new SqlCommand(sqlqry, con);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {


                       a = (string)(reader["fvoucherabr"]);
                    }
                }
                return a;
            }
            catch (Exception E)
            {
                con.Close();
                return "";

            }
        }


        public List<String> rolecontrol()
        {
            List<string> rcontrol = new List<string>();
            String sqlqry = "''";
            // nametext = "''";
            string a = "";
            try
            {
                con = connget.Getcompanyconnection();
                sqlqry = "select Rights from fl_role   where froleid=2";
                // MessageBox.Show(sqlqry);
                SqlCommand cmd = new SqlCommand(sqlqry, con);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {


                        a = (string)(reader["Rights"]);


                      
                        //MessageBox.Show(row);
                        string[] separatorss = { ";" };
                        String[] sett = a.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                        int fs = sett.Count();

                        for(int i=0;i<fs;i++)
                        {
                            string menu = sett[i].ToString();

                          string stringAfterChar = menu.Substring(menu.IndexOf(",") + 1);
           

                          string stringBeforeChar = menu.Substring(0, menu.IndexOf(","));

                            if(stringBeforeChar =="BarcodeSetting")
                            {
                                rcontrol.Add(stringAfterChar);
                            }
                        }
                    }
                }
                return rcontrol;
            }
            catch (Exception E)
            {
                con.Close();
                return rcontrol;

            }
        }

       
    }
}
