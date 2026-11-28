using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Linq;
using System.Collections.Specialized;
using System.Windows.Forms.VisualStyles;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;


namespace Manishee
{
    public partial class frm_Serialnotrack : Form
    {

        ICommonFunctions icomon = new CommonFunctionClass();
        Iserialnotrack serialTrack = new fl_serialtrack();
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        private ContextMenuStrip contextMenuStrip1;
        
        int isduplic = 0;
        int fstyle = 0;
        bool serialnotavai = true;

        
        public int snotrackflg = 0;
        public double snoqty = 0;
        public int snoprodid = 0;
        public String snovno = "";
        public String snovnodate = "";
        public String snovnoinfo = "";
        public int snovindex = 0;
        public int snowarehouse = 0;
        public int snocostcenter = 0;
        public int snoaccid = 0;
        
        public String addition2 = "";
        public String addition3 = "";
        public String addition4 = "";
        public String addition5 = "";
        public String addition6 = "";
        public String addition7 = "";
        public String addition8 = "";
        public String addition9 = "";
        public String addition10 = "";
        public String addition11 = "";

        public int okflg = 1;
        public DataGridView dgv;
        public int index = 0;
        public int loadingflg = 0;
        public int ffinid = 0;
        public int selflg = 0;

        String snotfind = "";
        String snotfind1 = "";


        

        public frm_Serialnotrack()
        {
            InitializeComponent();
            SetupDataGridView();
            SetupContextMenuStrip();
        }

        private void frm_Serialnotrack_Load(object sender, EventArgs e)
        {
            txt_serialno.MaxLength = 0;
            txt_quantity.Text = snoqty.ToString();
            txt_totquantity.Text = txt_quantity.Text;
           


            fstyle = snotrackflg;

            if(fstyle==1)
            {
                btn_click.Visible = true;

                
            }
            else
            {
                btn_click.Visible = false;
            }

            
            DateTime vdate = Convert.ToDateTime(snovnodate);

            snovnodate = vdate.ToString("dd-MM-yyyy");

            snovnodate = snovnodate.Replace(@"-", "/");

            


            gridviewload();

            
            
            txt_serialno.Multiline = true;

            for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
            {
                
                    if (dgv_serialnotrack.Rows[i].Cells[0].Value.ToString() != "")
                    {
                        int m = i+1 ;
                        txt_nofitems.Clear();
                        txt_nofitems.Text = m.ToString();
                    }
                
            }
            

            if (fstyle == 1)
            {
                if (selflg == 1)
                {
                    btn_click.Enabled = false;
                }
            }
            
        }

        private void gridviewload()
        {

            int qty = Convert.ToInt32(txt_quantity.Text);
            

            String track = "";
            try
            {
                track = dgv.Rows[index].Cells["faddition2"].Value.ToString();
            }
            catch
            {
                track = "";
            }

            String fserialno = icomon.PrintRemoveTextboxSettings(track, "fserialno=", ";");

            fserialno = fserialno.Replace(@";", string.Empty);

            fserialno = fserialno.Replace(@"fserialno=", string.Empty);


            String faliasno = icomon.PrintRemoveTextboxSettings(track, "faliasno=", ";");

            faliasno = faliasno.Replace(@";", string.Empty);

            faliasno = faliasno.Replace(@"faliasno=", string.Empty);


            String fdate = icomon.PrintRemoveTextboxSettings(track, "fdate=", ";");

            fdate = fdate.Replace(@";", string.Empty);

            fdate = fdate.Replace(@"fdate=", string.Empty);



            String fvoucherno = icomon.PrintRemoveTextboxSettings(track, "fvoucherno=", ";");

            fvoucherno = fvoucherno.Replace(@";", string.Empty);

            fvoucherno = fvoucherno.Replace(@"fvoucherno=", string.Empty);

            String fvoucherinfo = icomon.PrintRemoveTextboxSettings(track, "fvoucherinfo=", ";");

            fvoucherinfo = fvoucherinfo.Replace(@";", string.Empty);

            fvoucherinfo = fvoucherinfo.Replace(@"fvoucherinfo=", string.Empty);

           

            String fcostid = icomon.PrintRemoveTextboxSettings(track, "fcostid=", ";");

            fcostid = fcostid.Replace(@";", string.Empty);

            fcostid = fcostid.Replace(@"fcostid=", string.Empty);

            String fvindex = icomon.PrintRemoveTextboxSettings(track, "fvindex=", ";");

            fvindex = fvindex.Replace(@";", string.Empty);

            fvindex = fvindex.Replace(@"fvindex=", string.Empty);

           
            string[] separatorss = { "," };
            String[] serialno = fserialno.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
            String[] aliasno = faliasno.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
            String[] ddate = fdate.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

            String[] ffvoucherno = fvoucherno.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
            String[] ffvoucherinfo = fvoucherinfo.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
            
            String[] ffcostid = fcostid.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);
            String[] ffvindex = fvindex.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

            int serialnocnt = serialno.Count();

            
            DataTable dt = new DataTable();

            DataColumn dtaColumn;

            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "Serial Number";

            dtaColumn.Caption = "Serial Number";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);


            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "Alias Number";

            dtaColumn.Caption = "Alias Number";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);


            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "Voucher No";

            dtaColumn.Caption = "Voucher No";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);


            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "Voucher Date";

            dtaColumn.Caption = "Voucher Date";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);


            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "Voucher Info";

            dtaColumn.Caption = "Voucher Info";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);


            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "fserialid";

            dtaColumn.Caption = "fserialid";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);


            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "fproductid";

            dtaColumn.Caption = "fproductid";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);

            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "fwarid";

            dtaColumn.Caption = "fwarid";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);

            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "fcostid";

            dtaColumn.Caption = "fcostid";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);

            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "fquantity";

            dtaColumn.Caption = "fquantity";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);


            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "fstype";

            dtaColumn.Caption = "fstype";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);


            dtaColumn = new DataColumn();

            dtaColumn.DataType = typeof(String);

            dtaColumn.ColumnName = "fvindex";

            dtaColumn.Caption = "fvindex";

            dtaColumn.ReadOnly = false;

            dt.Columns.Add(dtaColumn);

            
            for (int sn = 0; sn < qty; sn++)
            {
                

                DataRow rows = dt.NewRow();

                dt.Rows.Add(rows);

                
            }

            dgv_serialnotrack.DataSource = null;

            dgv_serialnotrack.DataSource = dt;

            
            

            
            

            for (int sn = 0; sn < serialnocnt; sn++)
            {

                if (sn < qty)
                {
                    fserialno = serialno[sn];
                    faliasno = aliasno[sn];

                    faliasno = faliasno.Replace(@"''", string.Empty);

                    fdate = ddate[sn];

                    if (fstyle == 0)
                    {
                        dgv_serialnotrack.Rows[sn].Cells[0].Value = fserialno;
                        dgv_serialnotrack.Rows[sn].Cells[1].Value = faliasno;
                        dgv_serialnotrack.Rows[sn].Cells[2].Value = snovno;
                        dgv_serialnotrack.Rows[sn].Cells[3].Value = fdate;
                        dgv_serialnotrack.Rows[sn].Cells[4].Value = snoaccid;

                        dgv_serialnotrack.Rows[sn].Cells[0].ReadOnly = true;
                        dgv_serialnotrack.Rows[sn].Cells[1].ReadOnly = true;
                    }
                    else
                    {



                        fvoucherno = ffvoucherno[sn];
                        fvoucherinfo = ffvoucherinfo[sn];
                        
                        fcostid = ffcostid[sn];
                        fvindex = ffvindex[sn];

                        dgv_serialnotrack.Rows[sn].Cells[0].Value = fserialno;
                        dgv_serialnotrack.Rows[sn].Cells[1].Value = faliasno;
                        dgv_serialnotrack.Rows[sn].Cells[2].Value = fvoucherno;
                        dgv_serialnotrack.Rows[sn].Cells[3].Value = fdate;
                        dgv_serialnotrack.Rows[sn].Cells[4].Value = fvoucherinfo;
                        dgv_serialnotrack.Rows[sn].Cells[6].Value = snoprodid;
                        dgv_serialnotrack.Rows[sn].Cells[7].Value = snowarehouse;
                        dgv_serialnotrack.Rows[sn].Cells[8].Value = fcostid;
                        dgv_serialnotrack.Rows[sn].Cells[11].Value = fvindex;


                        dgv_serialnotrack.Rows[sn].Cells[0].ReadOnly = true;
                        dgv_serialnotrack.Rows[sn].Cells[1].ReadOnly = true;

                        
                    }
                }
                else
                {
                    break;
                }
               
            }

            if (snotfind == "")
            {

                if (loadingflg == 0)
                {
                    snotfind = "";
                }
                else
                {
                    snotfind = "select fserialno from fl_data inner join fl_snotracking on fl_data.fserialnoid=fl_snotracking.fserialid where fl_data.fvchindex=" + snovindex + " and fl_data.fvoucherno='" + snovno + "' and fl_data.ffinid=" + ffinid + "";
                }

                
            }

            if (fstyle == 1)
            {


                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (i != index)
                    {
                        int pids = 0;
                        try
                        {
                            pids = Convert.ToInt32(dgv.Rows[i].Cells["fprodid"].Value.ToString());
                        }
                        catch
                        {
                            pids = 0;
                        }

                        int wids = 0;
                        try
                        {
                            wids = Convert.ToInt32(dgv.Rows[i].Cells["fwarehouse"].Value.ToString());
                        }
                        catch
                        {
                            wids = 0;
                        }

                        String dgvtrack = "";
                        try
                        {
                            dgvtrack = dgv.Rows[i].Cells["faddition2"].Value.ToString();
                        }
                        catch
                        {
                            dgvtrack = "";
                        }

                        if ((pids == snoprodid) && (wids == snowarehouse) && (dgvtrack != ""))
                        {
                            

                            String ffserialno = icomon.PrintRemoveTextboxSettings(dgvtrack, "fserialno=", ";");

                            ffserialno = ffserialno.Replace(@";", string.Empty);

                            ffserialno = ffserialno.Replace(@"fserialno=", string.Empty);
                            if (ffserialno != "")
                            {
                                ffserialno = ffserialno.Remove(ffserialno.Length - 1);
                            }
                            ffserialno = ffserialno.Replace(@",", "','");

                            if (ffserialno != "")
                            {
                                
                                if (snotfind1 == "")
                                {
                                    snotfind1 = snotfind1 + "'" + ffserialno + "'";
                                }
                                else
                                {
                                    snotfind1 = snotfind1 + ",'" + ffserialno + "'";
                                }
                            }

                            
                        }
                    }
                }

                if (snotfind1 == "")
                {
                    snotfind1 = "''";
                }
            }

            
            
            
        }
        private void txt_serialno_Enter_1(object sender, EventArgs e)
        {
           
        }
        private void txt_serialno_Leave(object sender, EventArgs e)
        {

           
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (fstyle == 0)
            {
                

                int prodid = snoprodid;
                
                string voucherno = snovno;

                string voucherdate = snovnodate;

                


                addition2 = "";
                addition3 = "";
                addition4 = "";
                addition5 = "";
                addition6 = "";
                addition7 = "";
                addition8 = "";
                addition9 = "";
                addition10 = "";


                for (int currentRow = 0; currentRow < dgv_serialnotrack.Rows.Count; currentRow++)
                {
                    DataGridViewRow rowToCompare = dgv_serialnotrack.Rows[currentRow];
                    string aliasToCompare = rowToCompare.Cells[0].Value.ToString().Trim();
                    if (rowToCompare.Cells[0].Value != null)
                    {
                        for (int otherRow = currentRow + 1; otherRow < dgv_serialnotrack.Rows.Count; otherRow++)
                        {
                            DataGridViewRow rowToCheckAlias = dgv_serialnotrack.Rows[otherRow];

                            if (rowToCheckAlias.Cells[0].Value != null)
                            {
                                string aliasToCheck = rowToCheckAlias.Cells[0].Value.ToString().Trim();

                                
                                if (aliasToCompare != "" && aliasToCheck != "")
                                {
                                    if (string.Equals(aliasToCompare, aliasToCheck, StringComparison.OrdinalIgnoreCase))
                                    {
                                        MessageBox.Show("Duplicate data found in Serial Number column: " + aliasToCheck + " already inserted");

                                        
                                        dgv_serialnotrack.CurrentCell = dgv_serialnotrack.Rows[rowToCheckAlias.Index].Cells[0];
                                        dgv_serialnotrack.BeginEdit(true);

                                        return;
                                    }

                                }
                            }
                        }
                    }
                }





               
                    foreach (DataGridViewRow row in dgv_serialnotrack.Rows)
                    {
                        if (IsRowEmpty(row))
                        {
                            
                            MessageBox.Show("Empty row found at index: " + row.Index);
                            dgv_serialnotrack.CurrentCell = dgv_serialnotrack.Rows[row.Index].Cells[0];
                            dgv_serialnotrack.BeginEdit(true);
                            return;
                        }
                    }


                

                for (int currentRow = 0; currentRow < dgv_serialnotrack.Rows.Count; currentRow++)
                {
                    DataGridViewRow rowToCompare = dgv_serialnotrack.Rows[currentRow];

                    
                    if (rowToCompare.Cells[0].Value.ToString() == "" && rowToCompare.Cells[2].Value.ToString() != "" && rowToCompare.Cells[3].Value.ToString() != "" && rowToCompare.Cells[4].Value.ToString() != "")
                    {
                        int currentIndex = 0;

                        
                        if (!int.TryParse(rowToCompare.Cells[0].Value.ToString(), out currentIndex) || currentIndex == 0)
                        {
                            MessageBox.Show("Please enter Serial Number");
                            dgv_serialnotrack.CurrentCell = rowToCompare.Cells[0];
                            dgv_serialnotrack.BeginEdit(true);
                            return;
                        }


                    }

                    if (rowToCompare.Cells[2].Value.ToString() == "" && rowToCompare.Cells[0].Value.ToString() != "")
                    {
                        int currentIndex = 0;

                        
                        if (!int.TryParse(rowToCompare.Cells[2].Value.ToString(), out currentIndex) || currentIndex == 0)
                        {
                            MessageBox.Show("Please enter Voucher Number");
                            dgv_serialnotrack.CurrentCell = rowToCompare.Cells[2];
                            dgv_serialnotrack.BeginEdit(true);
                            return;
                        }


                    }

                    if (rowToCompare.Cells[3].Value.ToString() == "" && rowToCompare.Cells[0].Value.ToString() != "")
                    {
                        int currentIndex = 0;

                        
                        if (!int.TryParse(rowToCompare.Cells[3].Value.ToString(), out currentIndex) || currentIndex == 0)
                        {
                            MessageBox.Show("Please enter Date");
                            dgv_serialnotrack.CurrentCell = rowToCompare.Cells[3];
                            dgv_serialnotrack.BeginEdit(true);
                            return;
                        }


                    }

                    


                }


                for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                {
                    if (dgv_serialnotrack.Rows[i].Cells[0].Value.ToString() != "")
                    {
                        string sno = dgv_serialnotrack.Rows[i].Cells[0].Value.ToString();
                        string ano = dgv_serialnotrack.Rows[i].Cells[1].Value.ToString();
                        string vno = dgv_serialnotrack.Rows[i].Cells[2].Value.ToString();
                        string date = dgv_serialnotrack.Rows[i].Cells[3].Value.ToString();
                        DateTime vdate = Convert.ToDateTime(date);
                        string vinfo = dgv_serialnotrack.Rows[i].Cells[4].Value.ToString();
                        string sid = dgv_serialnotrack.Rows[i].Cells[5].Value.ToString();
                        
                        

                        int issuetpe = fstyle;

                        if (sno != "")
                        {

                            bool containsSpecialChars = sno.Contains(";") || sno.Contains("'") || sno.Contains(",");

                            if (containsSpecialChars == true)
                            {
                                MessageBox.Show("The string contains special characters.");


                                return;
                            }


                            containsSpecialChars = ano.Contains(";") || ano.Contains("'") || ano.Contains(",");

                            if (containsSpecialChars == true)
                            {
                                MessageBox.Show("The string contains special characters.");


                                return;
                            }

                        }
                        
                        if (sid == "" || sid == "0")
                        {
                           

                            if (addition2 == "")
                            {
                                addition2 = addition2 + "fserialno=" + sno;
                                if (ano == "")
                                {
                                    ano = "''";
                                }
                                addition3 = addition3 + "faliasno=" + ano;

                                String vdatee = vdate.ToString("dd-MM-yyyy");

                                vdatee = vdatee.Replace(@"-", "/");

                                addition4 = addition4 + "fdate=" + vdatee;

                                addition7 = addition7 + "fproductid=" + snoprodid;

                                addition8 = addition8 + "fwarid=" + snowarehouse;

                                addition9 = addition9 + "fcostid=" + snocostcenter;

                                addition11 = addition11 + "fquantity=" + snoqty.ToString();
                            }
                            else
                            {
                                addition2 = addition2 + "," + sno;

                                if (ano == "")
                                {
                                    ano = "''";
                                }

                                addition3 = addition3 + "," + ano;

                                String vdatee = vdate.ToString("dd-MM-yyyy");

                                vdatee = vdatee.Replace(@"-", "/");

                                addition4 = addition4 + "," + vdatee;

                                
                            }
                        }
                        else
                        {
                            

                            if (addition2 == "")
                            {
                                addition2 = addition2 + "fserialno=" + sno;
                                if (ano == "")
                                {
                                    ano = "''";
                                }
                                addition3 = addition3 + "faliasno=" + ano;

                                String vdatee = vdate.ToString("dd-MM-yyyy");

                                vdatee = vdatee.Replace(@"-", "/");

                                addition4 = addition4 + "fdate=" + vdatee;

                                addition7 = addition7 + "fproductid=" + snoprodid;

                                addition8 = addition8 + "fwarid=" + snowarehouse;

                                addition9 = addition9 + "fcostid=" + snocostcenter;

                                addition11 = addition11 + "fquantity=" + snoqty.ToString();
                            }
                            else
                            {
                                addition2 = addition2 + "," + sno;

                                if (ano == "")
                                {
                                    ano = "''";
                                }

                                addition3 = addition3 + "," + ano;

                                String vdatee = vdate.ToString("dd-MM-yyyy");

                                vdatee = vdatee.Replace(@"-", "/");

                                addition4 = addition4 + "," + vdatee;

                                
                            }
                        }
                    }

                }


                

                okflg = 0;

                this.Close();


            }
            else if(fstyle==1)
            {
                for (int currentRow = 0; currentRow < dgv_serialnotrack.Rows.Count; currentRow++)
                {
                    DataGridViewRow rowToCompare = dgv_serialnotrack.Rows[currentRow];
                    string aliasToCompare = rowToCompare.Cells[0].Value.ToString().Trim();
                    if (rowToCompare.Cells[0].Value != null)
                    {
                        for (int otherRow = currentRow + 1; otherRow < dgv_serialnotrack.Rows.Count; otherRow++)
                        {
                            DataGridViewRow rowToCheckAlias = dgv_serialnotrack.Rows[otherRow];

                            if (rowToCheckAlias.Cells[0].Value != null)
                            {
                                string aliasToCheck = rowToCheckAlias.Cells[0].Value.ToString().Trim();

                                
                                if (aliasToCompare != "" && aliasToCheck != "")
                                {
                                    if (string.Equals(aliasToCompare, aliasToCheck, StringComparison.OrdinalIgnoreCase))
                                    {
                                        MessageBox.Show("Duplicate data found in Serial Number column: " + aliasToCheck + " already inserted");

                                        
                                        dgv_serialnotrack.CurrentCell = dgv_serialnotrack.Rows[rowToCheckAlias.Index].Cells[0];
                                        dgv_serialnotrack.BeginEdit(true);

                                        return;
                                    }

                                }
                            }
                        }
                    }
                }



                for (int currentRow = 0; currentRow < dgv_serialnotrack.Rows.Count; currentRow++)
                {
                    DataGridViewRow rowToCompare = dgv_serialnotrack.Rows[currentRow];

                    
                    if (rowToCompare.Cells[0].Value.ToString() == "" && rowToCompare.Cells[2].Value.ToString() != "" && rowToCompare.Cells[3].Value.ToString() != "" && rowToCompare.Cells[4].Value.ToString() != "")
                    {
                        int currentIndex = 0;

                        
                        if (!int.TryParse(rowToCompare.Cells[0].Value.ToString(), out currentIndex) || currentIndex == 0)
                        {
                            MessageBox.Show("Please enter Serial Number");
                            dgv_serialnotrack.CurrentCell = rowToCompare.Cells[0];
                            dgv_serialnotrack.BeginEdit(true);
                            return;
                        }


                    }

                    if (rowToCompare.Cells[2].Value.ToString() == "" && rowToCompare.Cells[0].Value.ToString() != "")
                    {
                        int currentIndex = 0;

                        
                        if (!int.TryParse(rowToCompare.Cells[2].Value.ToString(), out currentIndex) || currentIndex == 0)
                        {
                            MessageBox.Show("Please enter Voucher Number");
                            dgv_serialnotrack.CurrentCell = rowToCompare.Cells[2];
                            dgv_serialnotrack.BeginEdit(true);
                            return;
                        }


                    }

                    if (rowToCompare.Cells[3].Value.ToString() == "" && rowToCompare.Cells[0].Value.ToString() != "")
                    {
                        int currentIndex = 0;

                        
                        if (!int.TryParse(rowToCompare.Cells[3].Value.ToString(), out currentIndex) || currentIndex == 0)
                        {
                            MessageBox.Show("Please enter Date");
                            dgv_serialnotrack.CurrentCell = rowToCompare.Cells[3];
                            dgv_serialnotrack.BeginEdit(true);
                            return;
                        }


                    }

                   

                }


                for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                {
                    if (dgv_serialnotrack.Rows[i].Cells[0].Value.ToString() != "")
                    {
                        try
                        {


                            string sno = dgv_serialnotrack.Rows[i].Cells[0].Value.ToString();
                            string ano = dgv_serialnotrack.Rows[i].Cells[1].Value.ToString();
                            string vno = dgv_serialnotrack.Rows[i].Cells[2].Value.ToString();
                            string date = dgv_serialnotrack.Rows[i].Cells[3].Value.ToString();
                            DateTime vdate = Convert.ToDateTime(date);
                            string vinfo = dgv_serialnotrack.Rows[i].Cells[4].Value.ToString();
                            string sid = dgv_serialnotrack.Rows[i].Cells[5].Value.ToString();

                            int prodid = Convert.ToInt32(dgv_serialnotrack.Rows[i].Cells[6].Value.ToString());
                            int warid = Convert.ToInt32(dgv_serialnotrack.Rows[i].Cells[7].Value.ToString());

                            int costid = Convert.ToInt32(dgv_serialnotrack.Rows[i].Cells[8].Value.ToString());

                           

                            int issuetpe = fstyle;

                            int fvindex = Convert.ToInt32(dgv_serialnotrack.Rows[i].Cells[11].Value.ToString());

                            if (sno != "")
                            {

                                bool containsSpecialChars = sno.Contains(";") || sno.Contains("'") || sno.Contains(",");

                                if (containsSpecialChars == true)
                                {
                                    MessageBox.Show("The string contains special characters.");


                                    return;
                                }


                                containsSpecialChars = ano.Contains(";") || ano.Contains("'") || ano.Contains(",");

                                if (containsSpecialChars == true)
                                {
                                    MessageBox.Show("The string contains special characters.");


                                    return;
                                }

                            }

                            if (sid == "" || sid == "0")
                            {


                                if (addition2 == "")
                                {
                                    addition2 = addition2 + "fserialno=" + sno;
                                    if (ano == "")
                                    {
                                        ano = "''";
                                    }
                                    addition3 = addition3 + "faliasno=" + ano;

                                    String vdatee = vdate.ToString("dd-MM-yyyy");

                                    vdatee = vdatee.Replace(@"-", "/");

                                    addition4 = addition4 + "fdate=" + vdatee;


                                    addition5 = addition5 + "fvoucherno=" + vno;

                                    addition6 = addition6 + "fvoucherinfo=" + vinfo;

                                    addition7 = addition7 + "fproductid=" + snoprodid;

                                    addition8 = addition8 + "fwarid=" + snowarehouse;

                                    addition9 = addition9 + "fcostid=" + costid;

                                    addition10 = addition10 + "fvindex=" + fvindex;

                                    addition11 = addition11 + "fquantity=" + snoqty.ToString();
                                }
                                else
                                {
                                    addition2 = addition2 + "," + sno;

                                    if (ano == "")
                                    {
                                        ano = "''";
                                    }

                                    addition3 = addition3 + "," + ano;

                                    String vdatee = vdate.ToString("dd-MM-yyyy");

                                    vdatee = vdatee.Replace(@"-", "/");

                                    addition4 = addition4 + "," + vdatee;


                                    addition5 = addition5 + "," + vno;

                                    addition6 = addition6 + "," + vinfo;

                                    addition9 = addition9 + "," + costid;

                                    addition10 = addition10 + "," + fvindex;
                                }
                            }
                            else
                            {


                                if (addition2 == "")
                                {
                                    addition2 = addition2 + "fserialno=" + sno;
                                    if (ano == "")
                                    {
                                        ano = "''";
                                    }
                                    addition3 = addition3 + "faliasno=" + ano;

                                    String vdatee = vdate.ToString("dd-MM-yyyy");

                                    vdatee = vdatee.Replace(@"-", "/");

                                    addition4 = addition4 + "fdate=" + vdatee;

                                    addition5 = addition5 + "fvoucherno=" + vno;

                                    addition6 = addition6 + "fvoucherinfo=" + vinfo;

                                    addition7 = addition7 + "fproductid=" + snoprodid;

                                    addition8 = addition8 + "fwarid=" + snowarehouse;

                                    addition9 = addition9 + "fcostid=" + costid;

                                    addition10 = addition10 + "fvindex=" + fvindex;

                                    addition11 = addition11 + "fquantity=" + snoqty.ToString();
                                }
                                else
                                {
                                    addition2 = addition2 + "," + sno;

                                    if (ano == "")
                                    {
                                        ano = "''";
                                    }

                                    addition3 = addition3 + "," + ano;

                                    String vdatee = vdate.ToString("dd-MM-yyyy");

                                    vdatee = vdatee.Replace(@"-", "/");

                                    addition4 = addition4 + "," + vdatee;

                                    addition5 = addition5 + "," + vno;

                                    addition6 = addition6 + "," + vinfo;


                                    addition9 = addition9 + "," + costid;

                                    addition10 = addition10 + "," + fvindex;

                                }


                            }
                        }
                        catch(Exception E)
                        {
                            MessageBox.Show(E.ToString());
                        }
                    }

                }

                
                

                okflg = 0;

                this.Close();

            }
        }

        private bool IsRowEmpty(DataGridViewRow row)
        {
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.Value != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                {
                    return false; 
                }
            }
            return true; 
        }

        private void txt_aliasno_Leave(object sender, EventArgs e)
        {


         
            
        }

        private void txt_totquantity_TextChanged(object sender, EventArgs e)
        {

        }




        private List<string> RemoveDuplicates(List<string> lines)
        {
            HashSet<string> seen = new HashSet<string>();
            List<string> uniqueLines = new List<string>();

            foreach (string line in lines)
            {
                if (seen.Add(line))
                {
                    uniqueLines.Add(line);
                }
            }

            return uniqueLines;
        }

        private void txt_serialno_KeyDown(object sender, KeyEventArgs e)
        
    {

            if (e.KeyCode == Keys.Enter)
    {


      
if(fstyle==0)
           
{


        if (txt_serialno.Text != "")
        {
            

            if (txt_serialno.Lines.Length==1)
            {

             

                if(fstyle==0)
                {
                int count = 0;
                foreach (DataGridViewRow row in dgv_serialnotrack.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == txt_serialno.Text && row.Cells[0].Value.ToString() != "")
                    {
                        count++;
                        if (count >= 1)
                        {

                            MessageBox.Show("Dupicate Serial Number Found");
                          

                            
                            txt_serialno.Clear();
                            txt_serialno.Focus();
                            return;
                        }
                    }
                }
            }


                bool containsSpecialChars = txt_serialno.Text.Contains(";") || txt_serialno.Text.Contains("'");

                if (containsSpecialChars == true)
                {
                    MessageBox.Show("The string contains special characters.");

                    txt_serialno.Text = "";

                    return;
                }

                

                bool containsComma = txt_serialno.Text.Contains(',');

               



            

            if (containsComma == true)
            {

                int commaCount = txt_serialno.Text.Count(c => c == ',');

                if (commaCount == 1)
                {
                string stringAfterChar = txt_serialno.Text.Substring(txt_serialno.Text.IndexOf(",") + 1);
              int cnt;
              bool isOnlyInteger = int.TryParse(stringAfterChar, out cnt);

              if (isOnlyInteger==false)
{
   

    string[] values = txt_serialno.Text.Split(',').Select(v => v.Trim()).Where(v => !string.IsNullOrEmpty(v)).ToArray();

    
    HashSet<string> existingValues = new HashSet<string>();

    
    foreach (DataGridViewRow row in dgv_serialnotrack.Rows)
    {
        if (row.Cells[0].Value != null)
        {
            existingValues.Add(row.Cells[0].Value.ToString().Trim());
        }
    }

    
    foreach (string value in values)
    {
        
        if (!existingValues.Contains(value))
        {
            bool rowAdded = false;

            
            for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
            {
                if (dgv_serialnotrack.Rows[i].Cells[0].Value == null || string.IsNullOrEmpty(dgv_serialnotrack.Rows[i].Cells[0].Value.ToString()))
                {
                    dgv_serialnotrack.Rows[i].Cells[0].Value = value;
                    dgv_serialnotrack.Rows[i].Cells[1].Value = txt_aliasno.Text;
                    dgv_serialnotrack.Rows[i].Cells[2].Value = snovno;
                    dgv_serialnotrack.Rows[i].Cells[3].Value = snovnodate;
                    dgv_serialnotrack.Rows[i].Cells[4].Value = snoaccid;

                    rowAdded = true;
                    break;
                }
            }

            

            
            existingValues.Add(value);
        }
    }

    
    txt_serialno.Clear();
}

              else if (stringAfterChar != "")
                {

                    







                    
                    
                    string inputstring = txt_serialno.Text.Substring(0, txt_serialno.Text.IndexOf(","));






                    string input = "";
                    string result = "";
                    string pattern = @"\d+";
                    MatchCollection matches = Regex.Matches(inputstring, pattern);

                    if (matches.Count > 0)
                    
                    {
                        string lastMatch = matches[matches.Count - 1].Value;
                      result = lastMatch.TrimStart('0');
                       


                      int index = inputstring.LastIndexOf(result);
        
        if (index != -1)
        {
            int strlen=inputstring.Length-index;
            int actuallen = inputstring.Length - strlen;
            input = inputstring.Substring(0, index );
            
        }
        else
        {
            MessageBox.Show("The string '{searchString}' was not found in the input string.");
        }
                    }
                    else
                    {
                        MessageBox.Show("No numerical value found.");
                    }





                    
                  
                    string numericPrefix = input ;
                    int autocnt = 0;
                    if (result != "")
                    {
                        for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                        {
                            if (dgv_serialnotrack.Rows[i].Cells[0].Value.ToString() == "" && autocnt < cnt)
                            {
                                autocnt++;
                                dgv_serialnotrack.Rows[i].Cells[0].Value = numericPrefix + result;
                                dgv_serialnotrack.Rows[i].Cells[1].Value = txt_aliasno.Text;
                                dgv_serialnotrack.Rows[i].Cells[2].Value = snovno;
                                dgv_serialnotrack.Rows[i].Cells[3].Value = snovnodate;
                                dgv_serialnotrack.Rows[i].Cells[4].Value = snoaccid;

                                int a = Convert.ToInt32(result);
                                a++;
                                result = a.ToString();
                            }
                        }
                        txt_serialno.Clear();
                    }

                  
                }
                txt_serialno.Clear();

            }
                
            }

            else
            {

                List<string> linestxt = new List<string>(txt_serialno.Lines);
                List<string> unique = RemoveDuplicates(linestxt);

                
                txt_serialno.Lines = unique.ToArray();


                 int val=0;

                for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                {
                    if (dgv_serialnotrack.Rows[i].Cells[0].Value.ToString() == "" )
                    {

                        dgv_serialnotrack.Rows[i].Cells[0].Value = txt_serialno.Text;
                        dgv_serialnotrack.Rows[i].Cells[1].Value = txt_aliasno.Text;
                        dgv_serialnotrack.Rows[i].Cells[2].Value = snovno;
                        dgv_serialnotrack.Rows[i].Cells[3].Value = snovnodate;
                        dgv_serialnotrack.Rows[i].Cells[4].Value = snoaccid;
                       
                        break;
                        
                    }

                }
                txt_serialno.Clear();
              
            }
        }


        }
      

                for (int currentRow = 0; currentRow < dgv_serialnotrack.Rows.Count; currentRow++)
                {
                    DataGridViewRow rowToCompare = dgv_serialnotrack.Rows[currentRow];
                    string aliasToCompare = rowToCompare.Cells[0].Value.ToString().Trim();
                    if (rowToCompare.Cells[0].Value != null)
                    {
                        for (int otherRow = currentRow + 1; otherRow < dgv_serialnotrack.Rows.Count; otherRow++)
                        {
                            DataGridViewRow rowToCheckAlias = dgv_serialnotrack.Rows[otherRow];

                            if (rowToCheckAlias.Cells[0].Value != null)
                            {
                                string aliasToCheck = rowToCheckAlias.Cells[0].Value.ToString().Trim();

                                
                                if (aliasToCompare != "" && aliasToCheck != "")
                                {
                                    if (string.Equals(aliasToCompare, aliasToCheck, StringComparison.OrdinalIgnoreCase))
                                    {
                                        MessageBox.Show("Duplicate data found in Serial Number column: " + aliasToCheck + " already inserted");

                                        
                                        dgv_serialnotrack.CurrentCell = dgv_serialnotrack.Rows[rowToCheckAlias.Index].Cells[0];
                                        dgv_serialnotrack.BeginEdit(true);

                                        return;
                                    }

                                }
                            }
                        }
                    }
                }
                for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                {

                    if (dgv_serialnotrack.Rows[i].Cells[0].Value.ToString() != "")
                    {
                        int m = i + 1;
                        txt_nofitems.Clear();
                        txt_nofitems.Text = m.ToString();
                    }

                }
                txt_serialno.Clear();




            }

else if (fstyle == 1)
{


    string[] lines = txt_serialno.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

    
    string[] nonEmptyLines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

    
    txt_serialno.Text = string.Join(Environment.NewLine, nonEmptyLines);


    bool containsSpecialChars = txt_serialno.Text.Contains(";") || txt_serialno.Text.Contains("'");

    if (containsSpecialChars == true)
    {
        MessageBox.Show("The string contains special characters.");

        txt_serialno.Text = "";

        return;
    }
    else
    {




        bool serialnotavai = serialTrack.snoavailablecheck(txt_serialno.Text);

        if (serialnotavai == false)
        {
            MessageBox.Show("this serial number is not found");
            txt_serialno.Clear();

            txt_serialno.Focus();
            return;
        }


        isduplic = serialTrack.issueduplicate(txt_serialno.Text);

        RemoveEmptyLines(txt_serialno);

        string exam = txt_serialno.Text;

        if (isduplic > 1)
        {
            MessageBox.Show("Dupicate Serial Number Found");


            
            txt_serialno.Clear();
            txt_serialno.Focus();
            return;
        }

        int qty = Convert.ToInt32(txt_quantity.Text);

        serialTrack.purchasing(txt_serialno.Text, dgv_serialnotrack, qty, snoprodid, snowarehouse, snotfind1, snotfind);

        txt_serialno.Clear();




    }

    for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
    {

        if (dgv_serialnotrack.Rows[i].Cells[0].Value.ToString() != "")
        {
            int m = i + 1;
            txt_nofitems.Clear();
            txt_nofitems.Text = m.ToString();
        }

    }
    txt_serialno.Clear();

}

            e.SuppressKeyPress = true;
    }
        }


        private void RemoveEmptyLines(TextBox serialno)
        {
            
            var lines = serialno.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

            
            var nonEmptyLines = lines.Where(line => !string.IsNullOrWhiteSpace(line));

            
            serialno.Text = string.Join(Environment.NewLine, nonEmptyLines);
        }

       


        private void txt_serialno_TextChanged(object sender, EventArgs e)
        {


            if (fstyle == 0)
            {






                int l = txt_serialno.Lines.Length;
                List<string> linesList = new List<string>();

                List<string> uniqueLines = new List<string>();
                List<string> uniqueLinesList = new List<string>();
                





                if (txt_serialno.Text != "")
                {
                    if (txt_serialno.Lines.Length > 1)
                    {
                        string textcheck = @"^[a-zA-Z0-9,]+$";


                        bool containsSpecialChars = txt_serialno.Text.Contains(";") || txt_serialno.Text.Contains("'");

                        if (containsSpecialChars == true)
                        {
                            MessageBox.Show("The string contains special characters.");

                            txt_serialno.Text = "";

                            return;
                        }


                        bool containsComma = txt_serialno.Text.Contains(',');

                        if (containsComma == true)
                        {

                            int commaCount = txt_serialno.Text.Count(c => c == ',');

                            if (commaCount > 1)
                            {
                                string[] values = txt_serialno.Text.Split(',').Select(v => v.Trim()).Where(v => !string.IsNullOrEmpty(v)).ToArray();

                                
                                HashSet<string> existingValues = new HashSet<string>();

                                
                                foreach (DataGridViewRow row in dgv_serialnotrack.Rows)
                                {
                                    if (row.Cells[0].Value != null)
                                    {
                                        existingValues.Add(row.Cells[0].Value.ToString().Trim());
                                    }
                                }

                                
                                foreach (string value in values)
                                {
                                   
                                    if (!existingValues.Contains(value))
                                    {
                                        bool rowAdded = false;

                                        
                                        for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                                        {
                                            if (dgv_serialnotrack.Rows[i].Cells[0].Value == null || string.IsNullOrEmpty(dgv_serialnotrack.Rows[i].Cells[0].Value.ToString()))
                                            {
                                                dgv_serialnotrack.Rows[i].Cells[0].Value = value;
                                                dgv_serialnotrack.Rows[i].Cells[1].Value = txt_aliasno.Text;
                                                dgv_serialnotrack.Rows[i].Cells[2].Value = snovno;
                                                dgv_serialnotrack.Rows[i].Cells[3].Value = snovnodate;
                                                dgv_serialnotrack.Rows[i].Cells[4].Value = snoaccid;

                                                rowAdded = true;
                                                break;
                                            }
                                        }

                                        

                                        
                                        existingValues.Add(value);
                                    }
                                }

                                
                                txt_serialno.Clear();
                            }
                        }
                        else
                        {



                            linesList.Clear();
                            uniqueLines.Clear();
                            uniqueLinesList.Clear();

                            string[] lines = txt_serialno.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

                            

                            HashSet<string> existingValues = new HashSet<string>();

                            
                            foreach (DataGridViewRow row in dgv_serialnotrack.Rows)
                            {
                                if (row.Cells[0].Value != null)
                                {
                                    existingValues.Add(row.Cells[0].Value.ToString().Trim());
                                }
                            }


                            
                            foreach (string value in lines)
                            {
                                
                                if (!existingValues.Contains(value))
                                {
                                    bool rowAdded = false;

                                    
                                    for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                                    {
                                        if (dgv_serialnotrack.Rows[i].Cells[0].Value == null || string.IsNullOrEmpty(dgv_serialnotrack.Rows[i].Cells[0].Value.ToString()))
                                        {
                                            dgv_serialnotrack.Rows[i].Cells[0].Value = value;
                                            dgv_serialnotrack.Rows[i].Cells[1].Value = txt_aliasno.Text;
                                            dgv_serialnotrack.Rows[i].Cells[2].Value = snovno;
                                            dgv_serialnotrack.Rows[i].Cells[3].Value = snovnodate;
                                            dgv_serialnotrack.Rows[i].Cells[4].Value = snoaccid;

                                            rowAdded = true;
                                            break;
                                        }
                                    }

                                    

                                    
                                    existingValues.Add(value);
                                }
                            }
                            

                        }
                        txt_serialno.Clear();
                        return;

                    }

                    if (txt_serialno.Lines.Length == 1)
                    {

                        if (fstyle == 0)
                        {



                            bool containsSpecialChars = txt_serialno.Text.Contains(";") || txt_serialno.Text.Contains("'");

                            if (containsSpecialChars == true)
                            {
                                MessageBox.Show("The string contains special characters.");

                                txt_serialno.Text = "";

                                return;
                            }
                            

                            bool containsComma = txt_serialno.Text.Contains(',');







                            if (containsComma == true)
                            {

                                int commaCount = txt_serialno.Text.Count(c => c == ',');

                                if (commaCount > 1)
                                {
                                    string[] values = txt_serialno.Text.Split(',').Select(v => v.Trim()).Where(v => !string.IsNullOrEmpty(v)).ToArray();

                                    
                                    HashSet<string> existingValues = new HashSet<string>();

                                    
                                    foreach (DataGridViewRow row in dgv_serialnotrack.Rows)
                                    {
                                        if (row.Cells[0].Value != null)
                                        {
                                            existingValues.Add(row.Cells[0].Value.ToString().Trim());
                                        }
                                    }

                                    
                                    foreach (string value in values)
                                    {
                                        
                                        if (!existingValues.Contains(value))
                                        {
                                            bool rowAdded = false;

                                            
                                            for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                                            {
                                                if (dgv_serialnotrack.Rows[i].Cells[0].Value == null || string.IsNullOrEmpty(dgv_serialnotrack.Rows[i].Cells[0].Value.ToString()))
                                                {
                                                    dgv_serialnotrack.Rows[i].Cells[0].Value = value;
                                                    dgv_serialnotrack.Rows[i].Cells[1].Value = txt_aliasno.Text;
                                                    dgv_serialnotrack.Rows[i].Cells[2].Value = snovno;
                                                    dgv_serialnotrack.Rows[i].Cells[3].Value = snovnodate;
                                                    dgv_serialnotrack.Rows[i].Cells[4].Value = snoaccid;

                                                    rowAdded = true;
                                                    break;
                                                }
                                            }

                                            

                                            
                                            existingValues.Add(value);
                                        }
                                    }

                                    
                                    txt_serialno.Clear();
                                }
                            }

                        }
                    }


                }

                for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                {

                    if (dgv_serialnotrack.Rows[i].Cells[0].Value.ToString() != "")
                    {
                        int m = i + 1;
                        txt_nofitems.Clear();
                        txt_nofitems.Text = m.ToString();
                    }

                }

            }
        }

        private void dgv_serialnotrack_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            

        if(fstyle==0)
        {
            DataGridViewRow currentRow = dgv_serialnotrack.CurrentRow;
           DataGridViewCell currentCell = dgv_serialnotrack.CurrentCell;


           if (currentCell == null)
           {
               
               return;
           }

          
          

           
           if (currentRow == null)
           {
               
               return;
           }
    
    int currentColumnIndex = currentCell.ColumnIndex;
    
   

            
            int rowIndex = currentRow.Index;

            
            if(currentColumnIndex==0)
            {
            if (currentRow.Cells[0].Value.ToString() != "")
            {

                bool containsSpecialChars = currentRow.Cells[0].Value.ToString().Contains(";") || currentRow.Cells[0].Value.ToString().Contains("'") || currentRow.Cells[0].Value.ToString().Contains(",");

                if (containsSpecialChars == true)
                {
                    MessageBox.Show("The string contains special characters.");

                    currentRow.Cells[0].Value = "";

                    dgv_serialnotrack.CurrentCell = dgv_serialnotrack.Rows[currentRow.Index].Cells[0];

                    dgv_serialnotrack.BeginEdit(true);

                    return;
                }

                
              
                DataGridViewCell editedCell = dgv_serialnotrack[e.ColumnIndex, e.RowIndex];

                if (editedCell.Value != null && !string.IsNullOrEmpty(editedCell.Value.ToString()))
                {
                    string editedValue = editedCell.Value.ToString();

                    foreach (DataGridViewRow row in dgv_serialnotrack.Rows)
                    {
                        if (row.Index != e.RowIndex && row.Cells[e.ColumnIndex].Value != null &&
                            row.Cells[e.ColumnIndex].Value.ToString() == editedValue)
                        {
                            
                            MessageBox.Show("Duplicate Serial Number found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            currentRow.Cells[0].Value= "";
                            dgv_serialnotrack.CurrentCell = dgv_serialnotrack.Rows[currentRow.Index].Cells[0];
                            dgv_serialnotrack.BeginEdit(true);
                            return;
                        }
                    }
                }
               
                
                            currentRow.Cells[1].Value = txt_aliasno.Text;
                            currentRow.Cells[2].Value = snovno;
                            currentRow.Cells[3].Value = snovnodate;
                            currentRow.Cells[4].Value = snoaccid;
                       
                
            }

           
        }
            if (currentColumnIndex == 1)
            {
                if (currentRow.Cells[1].Value.ToString() != "")
                {
                    bool containsSpecialChars = currentRow.Cells[1].Value.ToString().Contains(";") || currentRow.Cells[1].Value.ToString().Contains("'") || currentRow.Cells[1].Value.ToString().Contains(",");

                    if (containsSpecialChars == true)
                    {
                        MessageBox.Show("The string contains special characters.");

                        currentRow.Cells[1].Value = "";

                        dgv_serialnotrack.CurrentCell = dgv_serialnotrack.Rows[currentRow.Index].Cells[1];

                        dgv_serialnotrack.BeginEdit(true);

                        return;
                    }
                }
            }


            for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
            {

                var cellValue = dgv_serialnotrack.Rows[i].Cells[0].Value;

                if (cellValue != null && cellValue.ToString() != "")
                {
                    int m = i + 1;
                    txt_nofitems.Clear();
                    txt_nofitems.Text = m.ToString();
                }

            }

        
        }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you want clear All Data", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

           if (result == DialogResult.Yes)
           {
               foreach (DataGridViewRow row in dgv_serialnotrack.Rows)
               {
                   if (!row.IsNewRow) 
                   {
                       foreach (DataGridViewCell cell in row.Cells)
                       {
                           
                           if (cell.OwningColumn != null && cell.OwningColumn.DataGridView != null)
                           {
                               if (fstyle == 0)
                               {
                                   

                                   if ((cell.ColumnIndex == 0) || (cell.ColumnIndex == 1))
                                   {
                                       cell.ReadOnly = false;
                                   }
                                   
                               }
                               
                              
                               cell.Value = DBNull.Value;
                           }
                       }
                   }
               }
               txt_nofitems.Text = "";

               if (fstyle == 1)
               {
                   btn_click.Enabled = true;
               }
           }
        }

        private void SetupDataGridView()
        {
            

            
            dgv_serialnotrack.CellMouseClick += dgv_serialnotrack_CellMouseClick;
        }


        private void dgv_serialnotrack_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            
            MessageBox.Show("An error occurred while processing data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            e.ThrowException = false; 
        }

        private void dgv_serialnotrack_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    dgv_serialnotrack.CurrentCell = dgv_serialnotrack.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    contextMenuStrip1.Show(dgv_serialnotrack, e.Location);
                    contextMenuStrip1.Show(Cursor.Position); 
                }
            }
        }
        private void SetupContextMenuStrip()
        {
            
            contextMenuStrip1 = new ContextMenuStrip();
            ToolStripMenuItem deleteMenuItem = new ToolStripMenuItem("Delete");
            deleteMenuItem.Click += deleteToolStripMenuItem_Click;
            contextMenuStrip1.Items.Add(deleteMenuItem);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure to delete this Row?", "Manishee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {



                if (fstyle == 1)
                {
                    btn_click.Enabled = true;
                }
                


                if (dgv_serialnotrack.CurrentRow != null)
                {
                    
                    DataRowView rowView = (DataRowView)dgv_serialnotrack.CurrentRow.DataBoundItem;
                    DataRow row = rowView.Row;
                    DataTable dt = (DataTable)dgv_serialnotrack.DataSource;
                    dt.Rows.Remove(row);

                }

                
                DataTable dataTable = (DataTable)dgv_serialnotrack.DataSource;
                int rowCount = dataTable.Rows.Count;

                for (int i = rowCount; i < snoqty; i++)
                {
                    
                    DataRow newRow = dataTable.NewRow();
                    
                    dataTable.Rows.Add(newRow);
                }

                for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                {

                    if (dgv_serialnotrack.Rows[i].Cells[0].Value.ToString() != "")
                    {
                        int m = i + 1;
                        txt_nofitems.Clear();
                        txt_nofitems.Text = m.ToString();
                    }

                }
            }
        }

        private void dgv_serialnotrack_CellLeave(object sender, DataGridViewCellEventArgs e)
        {

        }

       

        private void btn_click_Click(object sender, EventArgs e)
        {

            Form setting = new frm_serialnotracking(dgv_serialnotrack, txt_quantity.Text, snoprodid, snowarehouse, snotfind, snotfind1);
            
            setting.FormClosed += setting_FormClosed;


           
            setting.ShowDialog();


        }

        private void setting_FormClosed(object sender, FormClosedEventArgs e)
        {

            frm_serialnotracking serialnotracking = sender as frm_serialnotracking;

            if (serialnotracking != null)
            {
                List<string> issueditems = new List<string>();
                string getitems = "";
                issueditems.Clear();

                
                issueditems = serialTrack.GetSelectedRowsFirstColumnValues(serialnotracking.DataGridViewSerialNoTrack,dgv_serialnotrack);

                for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                {

                    if (dgv_serialnotrack.Rows[i].Cells[0].Value.ToString() != "")
                    {
                        int m = i + 1;
                        txt_nofitems.Clear();
                        txt_nofitems.Text = m.ToString();
                    }

                }
                txt_serialno.Clear();
            }
        }

        private void txt_aliasno_TextChanged(object sender, EventArgs e)
        {
            bool containsSpecialChars = txt_aliasno.Text.Contains(";") || txt_aliasno.Text.Contains("'") || txt_aliasno.Text.Contains(",");

            if (containsSpecialChars == true)
            {
                MessageBox.Show("The string contains special characters.");

                txt_aliasno.Text = "";

                return;
            }
        }

        private void frm_Serialnotrack_Shown(object sender, EventArgs e)
        {

            try
            {
                dgv_serialnotrack.Columns[0].Width = 320;
            }
            catch
            {

            }

            try
            {
                dgv_serialnotrack.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }
            

            try
            {
                dgv_serialnotrack.Columns[1].Width = 320;
            }
            catch
            {

            }

            try
            {
                dgv_serialnotrack.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {
                dgv_serialnotrack.Columns[2].Width = 320;
            }
            catch
            {

            }

            try
            {
                dgv_serialnotrack.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {
                dgv_serialnotrack.Columns[3].Width = 320;
            }
            catch
            {

            }

            try
            {
                dgv_serialnotrack.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }


            try
            {
                dgv_serialnotrack.Columns[4].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv_serialnotrack.Columns[5].Visible = false;
            }
            catch
            {

            }


            try
            {
                dgv_serialnotrack.Columns[6].Visible = false;
            }
            catch
            {

            }


            try
            {
                dgv_serialnotrack.Columns[7].Visible = false;
            }
            catch
            {

            }


            try
            {
                dgv_serialnotrack.Columns[8].Visible = false;
            }
            catch
            {

            }


            try
            {
                dgv_serialnotrack.Columns[9].Visible = false;
            }
            catch
            {

            }


            try
            {
                dgv_serialnotrack.Columns[10].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv_serialnotrack.Columns[11].Visible = false;
            }
            catch
            {

            }


            try
            {
                dgv_serialnotrack.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }
            catch
            {

            }


            try
            {
                dgv_serialnotrack.Columns[2].ReadOnly = true;
            }
            catch
            {

            }


            try
            {
                dgv_serialnotrack.Columns[3].ReadOnly = true;
            }
            catch
            {

            }


            try
            {
                dgv_serialnotrack.Columns[4].ReadOnly = true;
            }
            catch
            {

            }


        }
    }
}
