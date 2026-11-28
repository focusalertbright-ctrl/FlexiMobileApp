
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Manishee
{
    public partial class Frm_billadjustment : Form
    {
        public static Frm_billadjustment instance;

        Ibilladjust billadj = new fl_billadjust();

        ICommonFunctions icomon = new CommonFunctionClass();

        

        DataTable dt = new DataTable();

        double m = 0;

        double n = 0;

        public string totstr = "";
        public string refstr = "";
        public string Datestr = "";


        string k = "";
        //String l = "";
        String dgvrefid = "";

        public int newrefflag = 0;

        public int onaccflag = 0;

        public int dgvamtflag = 0;

        public string drcr = "";

        string aa = "";

        string bb = "";

        double dgvfullamt = 0;

        public int cancelflag = 0;

        int brefid = 0;

        int accid = 0;

        String sign = "";

        String nref = "";
        String onaccref = "";

        int flag = 0;

        int index = 0;

        

        String date = "";
        String duedate = "";
        String newrefdate = "";
        String onaccdate = "";

        //
        //List<TestingBill> proware = new List<TestingBill>();
        //
       

        //int costid = 0;

        //receipt&payment
        public int flgchk = 0;
        public int indexx = 0;
        
        public String Get_string = "";
        public Double tds = 0;
        public Double debitamt = 0;
        public String tdspayrecstr = "";
        public String debamtpayrecstr = "";
        public String Get_string_id = "";

        public int tdsdbtamtflg = 0;
        public String tdsvalue = "";
        public String debitvalue = "";
        public String Adjamtvalue = "";
        public String chkstring = "";

        String newtds = "";
        String onacctds = "";
        String newdbtamt = "";
        String onaccdbtamt = "";

        public String ovrrefids = "";

        //receipt&payment


        public DataGridView Tdgv;

        public String vno = "";
        public int vouchertype = 0;
        public int finyid = 0;

      
        

        public Frm_billadjustment(int refids,string accsign,double amount,int accountid,String Datedt,String Duedt,int costcenterid)
        {
            InitializeComponent();
            cancelflag = 0;
            newrefflag = 0;
            onaccflag = 0;
            dgvamtflag = 0;
            drcr = "";
            totstr = "";
            brefid = refids;
            accid = accountid;
            //costid = costcenterid;
            drcr = accsign;
            nref = "";
            onaccref = "";
            date = Datedt;
            duedate = Duedt;

           
           
        }
       

        private void txt_refid_TextChanged(object sender, EventArgs e)
        {

        }

        private void Frm_billadjustment_Load(object sender, EventArgs e)
        {
            //
            this.Text = "Billwise Adjustment";
            //
               
            if (drcr != "")
            {
                if (drcr == "dr")
                {
                    sign = ">";
                }
                else
                {
                    sign = "<";
                }

                txt_drcr.Text = drcr;
            }
            if (brefid != 0)
            {
                
                String refamount = "";
                refamount = icomon.BillWiseAmountReference(accid, brefid, 1);
               
                if (refamount != "")
                {
                    String amt = refamount;
                    
                    try
                    {
                        
                        String val = (Math.Abs(Double.Parse(amt))).ToString();
                        txt_newref.Text = icomon.LoadDecimalDGV(val, txt_decimalpoint.Text);
                        
                    }
                    catch
                    {
                        
                        txt_newref.Text = "";
                        
                    }
                   
                    
                   
                }
               String  onacct = "";
               onacct = icomon.BillWiseAmountReference(accid, brefid, 2);
               
               if (onacct != "")
               {
                   String amt = onacct;
                   
                   try
                   {
                       
                       String val = (Math.Abs(Double.Parse(amt))).ToString();
                       txt_onaccnt.Text = icomon.LoadDecimalDGV(val, txt_decimalpoint.Text);
                       
                   }
                   catch
                   {
                       
                       txt_onaccnt.Text = "";
                       
                   }
               }


               

            }


            if (flgchk == 0)
            {

                icomon.BillWiseAdjustmentBody(accid, brefid, sign, dgv_billadjustment, txt_decimalpoint.Text, "", txt_newref, txt_onaccnt, "0", flgchk, Tdgv, 0, drcr,"");

            }
            else if (flgchk == 1) //payment & receipt
            {
                icomon.BillWiseAdjustmentBody(accid, brefid, sign, dgv_billadjustment, txt_decimalpoint.Text, Get_string, txt_newref, txt_onaccnt, Get_string_id, flgchk, Tdgv, indexx, drcr,"");
            }//payment & receipt
            else
            {
                icomon.BillWiseAdjustmentBody(accid, 0, sign, dgv_billadjustment, txt_decimalpoint.Text, Get_string, txt_newref, txt_onaccnt, Get_string_id, flgchk, Tdgv, indexx, drcr, ovrrefids);
            }

            if (frm_salinv.instance.billfocustxtflag == 0)
            {
                if (flgchk == 0)
                {
                    if ((brefid == 0) || (icomon.BillWiseFindSuspendId(brefid) == "1"))
                    {
                        txt_newref.Text = txt_amnt.Text;
                    }
                    else if((brefid!=0) && (frm_salinv.instance.continrflg == 1))
                    {
                        if (frm_salinv.instance.lbl_pending.Text == "Import")
                        {
                            txt_newref.Text = txt_amnt.Text;

                            btn_save.PerformClick();
                        }
                        else
                        {
                            btn_save.PerformClick();
                        }
                    }
                }
            }

        }

        

        private void btn_save_Click(object sender, EventArgs e)
        {

            try
            {
               
                double a = 0;
                double b = 0;
                double c = 0;
                double cc = 0;
                dgvfullamt = 0;
                String rf = "";
                String Duedate = "";
                dgvrefid = "";
                k = "";
                String joindate = "";


                m = 0;
                n = 0;
                //payment&receipt
                Double tdsper = 0;
                Double debamtval = 0;
                String tdsper_get = "";
                String debamtval_get = "";
                double chktds = 0;
                double chkdbtamt = 0;

                
                //payment&receipt

                if ((flgchk == 0) || (flgchk == 2))
                {

                    try
                    {
                        a = Convert.ToDouble(txt_amnt.Text);
                    }
                    catch
                    {
                        return;
                    }
                }
                else
                {
                    if (tdsdbtamtflg == 0)
                    {
                        try
                        {
                            a = Convert.ToDouble(txt_amnt.Text);
                        }
                        catch
                        {
                            return;
                        }
                    }
                    else
                    {
                        try
                        {
                            a = Convert.ToDouble(txt_amnt.Text);
                        }
                        catch
                        {
                            a = 0;
                        }
                    }
                }

                aa = "";

                try
                {

                    aa = txt_newref.Text.ToString();

                    m = Convert.ToDouble(aa);

                    
                    aa = m.ToString();
                    
                }
                catch
                {
                    aa = "";

                }

                DataTable billval = new DataTable();
                if (flgchk == 0)
                {
                    billval = icomon.BillWiseValidation(vno, vouchertype, finyid);

                    if (billval.Rows.Count > 0)
                    {
                        try
                        {
                            DataRow[] foundRows = billval.Select("faccid= " + accid + "");

                            foreach (DataRow row in foundRows)
                            {
                                Double billfAmount = Convert.ToDouble(row.Field<Double>("fAmount").ToString());

                                if (billfAmount > 0)
                                {
                                    if (m < billfAmount)
                                    {
                                        MessageBox.Show("This Bill Amount Is Adjusted, Not Less than " + billfAmount.ToString() + "", "Manishee - Bill Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        return;
                                    }

                                    billval.Rows.Remove(row);

                                    billval.AcceptChanges();
                                }
                                else if (billfAmount < 0)
                                {
                                    if (m < Math.Abs(billfAmount))
                                    {
                                        MessageBox.Show("This Bill Amount Is Adjusted, Not Less than " + Math.Abs(billfAmount).ToString() + "", "Manishee - Bill Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        return;
                                    }

                                    billval.Rows.Remove(row);

                                    billval.AcceptChanges();
                                }
                            }
                        }
                        catch
                        {

                        }
                    }

                    if (billval.Rows.Count > 0)
                    {
                        

                        MessageBox.Show("This Bill No already adjusted with " + billval.Rows[0]["bvoucher"].ToString() + "", "Manishee - Bill Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

               

                if (aa != "")
                {
                    newrefflag = 1;
                    if (nref == "")
                    {
                        nref = "0";
                    }
                    newrefdate = duedate;
                    
                    //payment&receipt
                    newtds = "0";
                    newdbtamt = "0";
                    //payment&receipt
                }
                else
                {
                    newrefflag = 0;
                    nref = "";
                    newrefdate = "";

                    //payment&receipt
                    newtds = "";
                    newdbtamt = "";
                    //payment&receipt
                }

                bb = "";
                try
                {
                    bb = txt_onaccnt.Text.ToString();
                    n = Convert.ToDouble(bb);
                    
                    bb = n.ToString();
                    
                }
                catch
                {
                    bb = "";

                }

                if (bb != "")
                {
                    onaccflag = 2;
                    if (onaccref == "")
                    {
                        onaccref = "0";
                    }
                    onaccdate = duedate;

                    //payment&receipt
                    onacctds = "0";
                    onaccdbtamt = "0";
                    //payment&receipt
                }
                else
                {
                    onaccflag = 0;
                    onaccref = "";
                    onaccdate = "";

                    //payment&receipt
                    onacctds = "";
                    onaccdbtamt = "";
                    //payment&receipt
                }
                
                int x = dgv_billadjustment.Rows.Count;
                for (int i = 0; i < x; i++)
                {
                    
                    try
                    {


                        if (dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value.ToString() != "")
                        {
                            

                            
                            string amt = icomon.LoadDecimalDGV(dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value.ToString(), txt_decimalpoint.Text);
                            try
                            {
                                c = double.Parse(amt);
                                c = Math.Abs(c);
                            }
                            catch
                            {
                                c = 0;
                            }
                            if (c == 0)
                            {
                                //payment&receipt
                                dgv_billadjustment.Rows[i].Cells["Tds"].Value = "";

                                dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = "";
                                //payment&receipt

                                continue;
                            }

                            else
                            {
                                Int64 fref = 0;
                                fref = Convert.ToInt64(dgv_billadjustment.Rows[i].Cells["fRef"].Value.ToString());


                                Double value1 = 0;
                                value1 = icomon.GetPendingAmount(fref, accid, brefid);


                                try
                                {

                                    value1 = Math.Abs(value1);
                                }
                                catch
                                {
                                    value1 = 0;
                                }


                                //payment&receiptValidation
                                if (flgchk == 1)
                                {
                                    if (tds.ToString() != "")
                                    {
                                        
                                        try
                                        {
                                            tdsper = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["Tds"].Value.ToString());
                                        }
                                        catch
                                        {
                                            tdsper = 0;
                                        }

                                        if (tdsper > 0)
                                        {
                                            Double pendingamt = 0;
                                            try
                                            {
                                                pendingamt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["PendingAmount"].Value.ToString());
                                            }
                                            catch
                                            {
                                                pendingamt = 0;
                                            }

                                            Double perval = 0;
                                            try
                                            {
                                                perval = (pendingamt / 100) * tds;
                                            }
                                            catch
                                            {
                                                perval = 0;
                                            }

                                            if (perval.ToString() != tdsper.ToString())
                                            {
                                                MessageBox.Show("Adjusted Amount Is Not Equal", "Manishee - Bill Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                                
                                                return;
                                            }
                                        }
                                    }

                                    
                                }
                                //payment&receiptValidation

                                

                                if (c > value1)
                                {

                                    MessageBox.Show("Adjustment Amount must be less or equal to Pending Amount", "Manishee - Bill Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    dgvrefid = "";
                                    k = "";
                                    return;
                                }

                                cc += c;

                                dgvfullamt = cc;

                                k += c.ToString() + ",";

                                rf = dgv_billadjustment.Rows[i].Cells["fRef"].Value.ToString();

                                Duedate = dgv_billadjustment.Rows[i].Cells["DueDate"].Value.ToString();

                                dgvrefid += rf + ",";


                                //payment&receipt
                                try
                                {
                                    tdsper = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["Tds"].Value.ToString());
                                }
                                catch
                                {
                                    tdsper = 0;
                                }

                                chktds = chktds + tdsper;

                                try
                                {
                                    debamtval = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value.ToString());
                                }
                                catch
                                {
                                    debamtval = 0;
                                }

                                chkdbtamt = chkdbtamt + debamtval;

                                tdsper_get += tdsper + ",";
                                debamtval_get += debamtval + ",";

                                if (tdsdbtamtflg == 1)
                                {
                                    a = a + c + tdsper + debamtval;
                                }

                                //payment&receipt
                                
                                try
                                {
                                    
                                    Duedate = Duedate.Substring(0, 10);

                                    String day = Duedate.Substring(0, 2);

                                    String month = Duedate.Substring(3, 2);

                                    String year = Duedate.Substring(6, 4);

                                    Duedate = "" + year + "-" + month + "-" + day + "";

                                    joindate += Duedate + ",";
                                }
                                catch
                                {

                                }

                            }
                            
                        }
                        
                        
                       
                       
                    }
                    catch
                    {
                      c=0;
                    }
                    
                }
                if (dgvfullamt != 0)
                {
                    dgvamtflag = 3;
                }
                else
                {
                    dgvamtflag = 0;
                }

                
               
                b =m+n + cc;
                //m = 0;
                //n = 0;

                //payment&receipt
                b = b + chktds + chkdbtamt;
                //payment&receipt
                
                String tot = icomon.LoadDecimalDGV(b.ToString(), txt_decimalpoint.Text);
                try
                {
                    b = double.Parse(tot);
                }
                catch
                {
                    b = 0;
                }

                

                drcr = "";
                drcr = txt_drcr.Text;

                if (drcr == "")
                {
                    MessageBox.Show("enter 'dr' or 'cr'");
                    txt_drcr.Focus();
                    k = "";
                    return;
                }

                //if (tds.ToString() != "")
                //{
                //    if (chktds == 0)
                //    {
                //        MessageBox.Show("Tds is not ", "Manishee - Bill Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //        return;
                //    }
                //}

                if (a == b)
                {
                   
                    
                    totstr = "";
                    totstr = aa + "," + bb + "," + k;

                    refstr = "";
                    refstr = nref + "," + onaccref + "," + dgvrefid;

                    Datestr = "";
                    Datestr = newrefdate + "," + onaccdate + "," + joindate;

                    //payment&receipt
                    tdspayrecstr = "";
                    tdspayrecstr = newtds + "," + onacctds + "," + tdsper_get;

                    debamtpayrecstr = "";
                    debamtpayrecstr = newdbtamt + "," + onaccdbtamt + "," + debamtval_get;

                    tdsvalue = "";
                    tdsvalue = chktds.ToString() + ",";

                    debitvalue = "";
                    debitvalue = chkdbtamt.ToString() + ",";

                    Adjamtvalue = "";
                    Adjamtvalue = cc.ToString() + ",";

                    chkstring = "";
                    chkstring = tdsdbtamtflg.ToString() + ",";

                    //payment&receipt

                    cancelflag = 1;
                    this.Close();
                 
                }
                else
                {
                    
                    MessageBox.Show("Adjusted Amount Is Not Equal To Bill Amount", "Manishee - Bill Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //k = "";
                    //dgvrefid = "";
                    return;
                   
                }

               
            
         }
                 

            catch 
            {

            }
           
        }

        private void txt_newref_Leave(object sender, EventArgs e)
        {
            //payment&receipt
            if (tdsdbtamtflg == 1)
            {
                txt_newref.Text = "";
            }
            //payment&receipt


            aa = "";

            try
            {

                aa = txt_newref.Text.ToString();

                m = Convert.ToDouble(aa);
               
            }
            catch
            {
                aa = "";
            }
            flag = 0;
        }

        private void txt_onaccnt_Leave(object sender, EventArgs e)
        {
            //payment&receipt
            if (tdsdbtamtflg == 1)
            {
                txt_onaccnt.Text = "";
            }
            //payment&receipt

            bb = "";
            try
            {
                bb = txt_onaccnt.Text.ToString();
                n = Convert.ToDouble(bb);
            }
            catch
            {
                bb = "";
            }

            flag = 1;
        
        }

        private void dgv_billadjustment_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            index = dgv_billadjustment.CurrentRow.Index;
            flag = 2;
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            cancelflag = 0;
            this.Close();
            
        }

        private void dgv_billadjustment_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
           
        }

        private void Frm_billadjustment_Shown(object sender, EventArgs e)
        {
            try
            {
                this.MaximizeBox = false;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["faccid"].Visible = false;
            }
            catch { }


            

            try
            {

                this.dgv_billadjustment.Columns["fRef"].Visible = false;
            }
            catch { }

            

            try
            {

                this.dgv_billadjustment.Columns["VoucherType"].HeaderText = "Type";

            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["VoucherType"].ReadOnly = true;

            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["VoucherType"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["Voucher"].HeaderText = "Voucher";
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["Voucher"].ReadOnly = true;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["Voucher"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["BillNo"].HeaderText = "Bill No";
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["BillNo"].ReadOnly = true;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["BillNo"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["faccid"].ReadOnly = true;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["faccid"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["fRef"].ReadOnly = true;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["fRef"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["Date"].ReadOnly = true;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["Date"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["DueDate"].HeaderText = "Due Date";
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["DueDate"].ReadOnly = true;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["DueDate"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["BillAmount"].HeaderText = "Bill Amount";
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["BillAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["BillAmount"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["BillAmount"].ReadOnly = true;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["PendingAmount"].HeaderText = "Pending Amount";
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["PendingAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["PendingAmount"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["PendingAmount"].ReadOnly = true;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["AdjAmt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["AdjAmt"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["AdjAmt"].ReadOnly = false;
            }
            catch
            {

            }

            

            if (drcr == "cr")
            {
                try
                {

                    this.dgv_billadjustment.Columns["BillNo"].Visible = false;
                }
                catch { }
            }

            try
            {
                txt_newref.Focus();
            }
            catch
            {

            }

            //Payment&Receipt

            if (flgchk == 1)
            {
                try
                {
                    this.dgv_billadjustment.Columns["Tds"].ReadOnly = true;
                }
                catch
                {

                }
            }
            else
            {
                try
                {
                    this.dgv_billadjustment.Columns["Tds"].ReadOnly = true;
                }
                catch
                {

                }

                try
                {
                    this.dgv_billadjustment.Columns["Tds"].Visible = false;
                }
                catch
                {

                }
            }
            try
            {
                this.dgv_billadjustment.Columns["Tds"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["Tds"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["Tds"].DisplayIndex = 9;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["Tds"].HeaderText = "TDS";
            }
            catch
            {

            }

            
            if (flgchk == 1)
            {
                try
                {
                    this.dgv_billadjustment.Columns["DebitAmt"].ReadOnly = true;
                }
                catch
                {

                }
            }
            else
            {
                try
                {
                    this.dgv_billadjustment.Columns["DebitAmt"].ReadOnly = true;
                }
                catch
                {

                }

                try
                {
                    this.dgv_billadjustment.Columns["DebitAmt"].Visible = false;
                }
                catch
                {

                }
            }

            try
            {
                this.dgv_billadjustment.Columns["DebitAmt"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            catch
            {

            }

            try
            {

                this.dgv_billadjustment.Columns["DebitAmt"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            catch
            {

            }

            try
            {
                this.dgv_billadjustment.Columns["DebitAmt"].DisplayIndex = 10;
            }
            catch
            {

            }
            //Payment&Receipt
            
        }

        private void btn_pick_Click(object sender, EventArgs e)
        {

            if ((flgchk == 0) || (flgchk == 2))
            {


                Double refamt = 0;
                Double onaccamt = 0;
                Double dgvadjamt = 0;
                Double adjamt = 0;
                try
                {
                    refamt = Double.Parse(txt_newref.Text);
                }
                catch { }



                try
                {
                    onaccamt = Double.Parse(txt_onaccnt.Text);
                }
                catch { }



                for (int i = 0; i < dgv_billadjustment.Rows.Count; i++)
                {
                    if (flag == 2)
                    {
                        dgv_billadjustment.Rows[index].Cells["AdjAmt"].Value = "";
                    }
                    try
                    {
                        adjamt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value.ToString());
                    }
                    catch
                    {
                        adjamt = 0;
                    }

                    

                    dgvadjamt = adjamt + dgvadjamt;

                }

                Double billamt = 0;
                try
                {
                    billamt = Double.Parse(txt_amnt.Text);
                }
                catch { }


                if (flag == 0)
                {
                    refamt = onaccamt + dgvadjamt;
                    billamt = billamt - refamt;

                    if (billamt == 0)
                    {
                        txt_newref.Text = "";
                    }
                    else if (billamt < 0)
                    {
                        txt_newref.Text = "";
                    }
                    else
                    {

                        txt_newref.Text = icomon.LoadDecimalDGV(billamt.ToString(), txt_decimalpoint.Text);
                    }
                }
                else if (flag == 1)
                {
                    onaccamt = refamt + dgvadjamt;
                    billamt = billamt - onaccamt;

                    if (billamt == 0)
                    {
                        txt_onaccnt.Text = "";
                    }
                    else if (billamt < 0)
                    {
                        txt_onaccnt.Text = "";
                    }
                    else
                    {

                        txt_onaccnt.Text = icomon.LoadDecimalDGV(billamt.ToString(), txt_decimalpoint.Text);
                    }
                }

                else if (flag == 2)
                {

                    dgvadjamt = refamt + onaccamt + dgvadjamt;
                    billamt = billamt - dgvadjamt;


                    if (billamt == 0)
                    {
                        dgv_billadjustment.Rows[index].Cells["AdjAmt"].Value = "";
                    }
                    else if (billamt < 0)
                    {
                        dgv_billadjustment.Rows[index].Cells["AdjAmt"].Value = "";
                    }
                    else
                    {

                        Double pendingamt = 0;
                        try
                        {
                            pendingamt = Convert.ToDouble(dgv_billadjustment.Rows[index].Cells["PendingAmount"].Value.ToString());
                        }
                        catch
                        {

                        }

                        if (pendingamt >= billamt)
                        {


                            String val = icomon.LoadDecimalDGV(billamt.ToString(), txt_decimalpoint.Text);
                            dgv_billadjustment.Rows[index].Cells["AdjAmt"].Value = val;
                        }
                        else if (pendingamt < billamt)
                        {


                            String val = icomon.LoadDecimalDGV(billamt.ToString(), txt_decimalpoint.Text);
                            dgv_billadjustment.Rows[index].Cells["AdjAmt"].Value = val;
                        }


                    }
                }
            }
            else
            {

                GetAmountFunc(index);
               
                
            }
        }

        private void btn_adjustfifo_Click(object sender, EventArgs e)
        {

            if (tdsdbtamtflg == 0)
            {

                List<int> chkrows = new List<int>();
                Double refamt = 0;
                Double onaccamt = 0;
                Double dgvadjamt = 0;
                Double adjamt = 0;
                try
                {
                    refamt = Double.Parse(txt_newref.Text);
                }
                catch { }



                try
                {
                    onaccamt = Double.Parse(txt_onaccnt.Text);
                }
                catch { }

                int dbtamtflg = 0;

                for (int i = 0; i < dgv_billadjustment.Rows.Count; i++)
                {

                    try
                    {
                        adjamt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value.ToString());
                    }
                    catch
                    {
                        adjamt = 0;
                    }

                    Double pendingamt = 0;
                    try
                    {
                        pendingamt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["PendingAmount"].Value.ToString());
                    }
                    catch
                    {
                        pendingamt = 0;
                    }

                    //Payment&receipt
                    if (flgchk == 1)
                    {
                        if (adjamt == 0)
                        {
                            dgv_billadjustment.Rows[i].Cells["Tds"].Value = "";

                            dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = "";
                        }
                        Double tdss = 0;
                        try
                        {
                            tdss = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["Tds"].Value.ToString());
                        }
                        catch
                        {
                            tdss = 0;
                        }



                        Double DbitAmt = 0;
                        try
                        {
                            DbitAmt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value.ToString());
                        }
                        catch
                        {
                            DbitAmt = 0;
                        }

                        if (adjamt != 0)
                        {
                            Double val = 0;
                            val = DbitAmt + tdss + adjamt;
                            if (val > pendingamt)
                            {
                                dgv_billadjustment.Rows[i].Cells["Tds"].Value = "";

                                dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = "";

                                tdss = 0;

                                DbitAmt = 0;
                            }
                        }

                        dgvadjamt = dgvadjamt + tdss + DbitAmt;
                    }
                    //Payment&receipt

                    if (pendingamt < adjamt)
                    {
                        return;
                    }

                    if (adjamt == 0)
                    {
                        chkrows.Add(i);
                    }



                    dgvadjamt = adjamt + dgvadjamt;


                }


                Double billamt = 0;
                try
                {
                    billamt = Double.Parse(txt_amnt.Text);
                }
                catch { }



                dgvadjamt = refamt + onaccamt + dgvadjamt;

                if (billamt == dgvadjamt)
                {
                    return;
                }

                if (billamt < dgvadjamt)
                {
                    return;
                }

                Double tbillamt = 0;
                tbillamt = billamt - dgvadjamt;
                for (int i = 0; i < dgv_billadjustment.Rows.Count; i++)
                {

                    Double pendingamt = 0;
                    try
                    {
                        pendingamt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["PendingAmount"].Value.ToString());
                    }
                    catch
                    {
                        pendingamt = 0;
                    }
                    Double adjmentamt = 0;
                    try
                    {
                        adjmentamt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value.ToString());
                    }
                    catch
                    {
                        adjmentamt = 0;
                    }



                    if (chkrows.Contains(i))
                    {
                        if (adjmentamt < 0)
                        {
                            adjmentamt = 0;
                        }
                        if (tbillamt == 0)
                        {
                            return;
                        }

                        if (adjmentamt == 0)
                        {
                            if (pendingamt < tbillamt)
                            {
                                if (pendingamt == 0)
                                {
                                    dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value = "";
                                }
                                else
                                {
                                    //Payment&receipt
                                    Double perval = 0;

                                    Double dbtamts = 0;
                                    if (flgchk == 1)
                                    {


                                        try
                                        {
                                            perval = (pendingamt / 100) * tds;
                                        }
                                        catch
                                        {
                                            perval = 0;
                                        }


                                        if (debitamt != 0)
                                        {
                                            if (pendingamt > debitamt)
                                            {
                                                if (dbtamtflg == 0)
                                                {
                                                    dbtamtflg = 1;

                                                    dbtamts = debitamt;
                                                }

                                            }

                                        }

                                        //if (dbtamtflg == 1)
                                        //{
                                        //    dbtamtflg = 2;
                                        //}
                                        if (dbtamtflg != 1)
                                        {
                                            dbtamts = 0;
                                        }

                                        if ((pendingamt - (perval + dbtamts)) < 0)
                                        {
                                            dgv_billadjustment.Rows[i].Cells["Tds"].Value = "";

                                            dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = "";

                                            return;
                                        }

                                        if (perval == 0)
                                        {
                                            dgv_billadjustment.Rows[i].Cells["Tds"].Value = "";
                                        }
                                        else
                                        {
                                            dgv_billadjustment.Rows[i].Cells["Tds"].Value = icomon.LoadDecimalDGV(perval.ToString(), txt_decimalpoint.Text);
                                        }

                                        if (dbtamtflg == 1)
                                        {
                                            dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = icomon.LoadDecimalDGV(dbtamts.ToString(), txt_decimalpoint.Text);

                                            dbtamtflg = 2;
                                        }
                                        else
                                        {
                                            dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = "";
                                        }

                                        dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV((pendingamt - (perval + dbtamts)).ToString(), txt_decimalpoint.Text);


                                    }

                                    //Payment&receipt
                                    else
                                    {



                                        dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV(pendingamt.ToString(), txt_decimalpoint.Text);
                                    }
                                }

                                tbillamt = tbillamt - pendingamt;
                            }
                            else
                            {
                                if (pendingamt == 0)
                                {
                                    dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value = "";
                                }
                                else
                                {
                                    //Payment&receipt
                                    Double perval = 0;


                                    Double dbtamts = 0;
                                    if (flgchk == 1)
                                    {

                                        try
                                        {
                                            perval = (pendingamt / 100) * tds;
                                        }
                                        catch
                                        {
                                            perval = 0;
                                        }



                                        if (debitamt != 0)
                                        {
                                            if (pendingamt > debitamt)
                                            {
                                                if (dbtamtflg == 0)
                                                {
                                                    dbtamtflg = 1;

                                                    dbtamts = debitamt;
                                                }

                                            }

                                        }

                                        //if (dbtamtflg == 1)
                                        //{
                                        //    dbtamtflg = 2;
                                        //}
                                        if (dbtamtflg != 1)
                                        {
                                            dbtamts = 0;
                                        }

                                        if ((tbillamt - (perval + dbtamts)) < 0)
                                        {
                                            dgv_billadjustment.Rows[i].Cells["Tds"].Value = "";

                                            dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = "";

                                            return;
                                        }


                                        if (perval == 0)
                                        {
                                            dgv_billadjustment.Rows[i].Cells["Tds"].Value = "";
                                        }
                                        else
                                        {
                                            dgv_billadjustment.Rows[i].Cells["Tds"].Value = icomon.LoadDecimalDGV(perval.ToString(), txt_decimalpoint.Text);
                                        }

                                        if (dbtamtflg == 1)
                                        {
                                            dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = icomon.LoadDecimalDGV(dbtamts.ToString(), txt_decimalpoint.Text);

                                            dbtamtflg = 2;
                                        }
                                        else
                                        {
                                            dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = "";
                                        }

                                        dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV((tbillamt - (perval + dbtamts)).ToString(), txt_decimalpoint.Text);

                                    }

                                    //Payment&receipt
                                    else
                                    {

                                        dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV(tbillamt.ToString(), txt_decimalpoint.Text);
                                    }
                                }
                                adjamt = 0;
                                adjamt = tbillamt;
                                tbillamt = tbillamt - adjamt;
                            }
                        }
                        else
                        {
                            //Payment&receipt
                            if (flgchk == 1)
                            {
                                Double tdss = 0;
                                try
                                {
                                    tdss = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["Tds"].Value.ToString());
                                }
                                catch
                                {
                                    tdss = 0;
                                }



                                Double DbitAmt = 0;
                                try
                                {
                                    DbitAmt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value.ToString());
                                }
                                catch
                                {
                                    DbitAmt = 0;
                                }

                                dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV(adjmentamt.ToString(), txt_decimalpoint.Text);

                                tbillamt = tbillamt - (adjmentamt + tdss + DbitAmt);
                            }
                            //Payment&receipt
                            else
                            {
                                dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV(adjmentamt.ToString(), txt_decimalpoint.Text);

                                tbillamt = tbillamt - adjmentamt;
                            }

                        }
                    }



                }
            }
            else if (tdsdbtamtflg == 1)
            {
                int dbtamtflg = 0;
                
                for (int i = 0; i < dgv_billadjustment.Rows.Count; i++)
                {
                    Double dbtamts = 0;
                    Double pendingamt = 0;
                    try
                    {
                        pendingamt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["PendingAmount"].Value.ToString());
                    }
                    catch
                    {
                        pendingamt = 0;
                    }
                    Double adjmentamt = 0;
                    try
                    {
                        adjmentamt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value.ToString());
                    }
                    catch
                    {
                        adjmentamt = 0;
                    }

                    Double perval = 0;
                    try
                    {
                        perval = (pendingamt / 100) * tds;
                    }
                    catch
                    {
                        perval = 0;
                    }

                    if (debitamt != 0)
                    {
                        if (pendingamt > debitamt)
                        {
                            if (dbtamtflg == 0)
                            {
                                dbtamtflg = 1;

                                dbtamts = debitamt;
                            }

                        }

                    }

                    if (pendingamt - (perval + dbtamts) > 0)
                    {
                        if (perval > 0)
                        {

                            dgv_billadjustment.Rows[i].Cells["Tds"].Value = icomon.LoadDecimalDGV(perval.ToString(), txt_decimalpoint.Text);
                            dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV((pendingamt - (perval + dbtamts)).ToString(), txt_decimalpoint.Text);
                            dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = icomon.LoadDecimalDGV(dbtamts.ToString(), txt_decimalpoint.Text);
                        }
                        else if ((perval > 0) || (dbtamts > 0))
                        {
                            dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV((pendingamt - (perval + dbtamts)).ToString(), txt_decimalpoint.Text);
                            dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value = icomon.LoadDecimalDGV(dbtamts.ToString(), txt_decimalpoint.Text);
                        }
                        
                        
                    }

                    

                }



                
            }
        }

        private void dgv_billadjustment_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgv_billadjustment_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //Payment&receipt
            int inde = 0;
            try
            {
                inde = e.RowIndex;
            }
            catch
            {
                
                inde = -1;
            }
            if (inde != -1)
            {


                if (flgchk == 1)
                {

                    Double AdjAmtt = 0;
                    try
                    {
                        AdjAmtt = Convert.ToDouble(dgv_billadjustment.Rows[inde].Cells["AdjAmt"].Value.ToString());
                    }
                    catch
                    {
                        AdjAmtt = 0;
                    }

                    if (AdjAmtt == 0)
                    {
                        try
                        {
                            dgv_billadjustment.Rows[inde].Cells["Tds"].Value = "";

                            dgv_billadjustment.Rows[inde].Cells["DebitAmt"].Value = "";
                        }
                        catch
                        {

                        }
                        
                    }
                }
            }
            //Payment&receipt
        }

        private void dgv_billadjustment_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgv_billadjustment_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            
        }

        private void dgv_billadjustment_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int ind = 0;
            try
            {
                ind = dgv_billadjustment.CurrentRow.Index;
            }
            catch
            {
                ind = 0;
            }

            GetAmountFunc(ind);

        }


        public void GetAmountFunc(int ind)
        {
            //Payment&receipt
         
            if (tdsdbtamtflg == 0)
            {

                if (flgchk == 1)
                {



                    Double refamt = 0;
                    Double onaccamt = 0;
                    Double dgvadjamt = 0;
                    Double adjamt = 0;

                    int debtamtflg = -1;

                    Double dbtamt = 0;


                    try
                    {
                        refamt = Double.Parse(txt_newref.Text);
                    }
                    catch { }



                    try
                    {
                        onaccamt = Double.Parse(txt_onaccnt.Text);
                    }
                    catch { }


                    double perval = 0;

                    for (int i = 0; i < dgv_billadjustment.Rows.Count; i++)
                    {
                        if (flag == 2)
                        {
                            dgv_billadjustment.Rows[ind].Cells["AdjAmt"].Value = "";
                        }
                        try
                        {
                            adjamt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["AdjAmt"].Value.ToString());
                        }
                        catch
                        {
                            adjamt = 0;
                        }


                        if (flag == 2)
                        {
                            dgv_billadjustment.Rows[ind].Cells["AdjAmt"].Value = "";

                            dgv_billadjustment.Rows[ind].Cells["Tds"].Value = "";

                            dgv_billadjustment.Rows[ind].Cells["DebitAmt"].Value = "";
                        }

                        Double tdss = 0;
                        try
                        {
                            tdss = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["Tds"].Value.ToString());
                        }
                        catch
                        {
                            tdss = 0;
                        }



                        Double DbitAmt = 0;
                        try
                        {
                            DbitAmt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value.ToString());
                        }
                        catch
                        {
                            DbitAmt = 0;
                        }

                        if (DbitAmt > 0)
                        {
                            debtamtflg = i;
                        }

                        dgvadjamt = dgvadjamt + DbitAmt + tdss;


                        dgvadjamt = adjamt + dgvadjamt;

                    }

                    Double billamt = 0;
                    try
                    {
                        billamt = Double.Parse(txt_amnt.Text);
                    }
                    catch { }



                    if (flag == 0)
                    {
                        refamt = onaccamt + dgvadjamt;
                        billamt = billamt - refamt;

                        if (billamt == 0)
                        {
                            txt_newref.Text = "";
                        }
                        else if (billamt < 0)
                        {
                            txt_newref.Text = "";
                        }
                        else
                        {

                            txt_newref.Text = icomon.LoadDecimalDGV(billamt.ToString(), txt_decimalpoint.Text);
                        }
                    }
                    else if (flag == 1)
                    {
                        onaccamt = refamt + dgvadjamt;
                        billamt = billamt - onaccamt;

                        if (billamt == 0)
                        {
                            txt_onaccnt.Text = "";
                        }
                        else if (billamt < 0)
                        {
                            txt_onaccnt.Text = "";
                        }
                        else
                        {

                            txt_onaccnt.Text = icomon.LoadDecimalDGV(billamt.ToString(), txt_decimalpoint.Text);
                        }
                    }



                    if (flag == 2)
                    {

                        dgvadjamt = refamt + onaccamt + dgvadjamt;
                        billamt = billamt - dgvadjamt;


                        if (billamt == 0)
                        {
                            dgv_billadjustment.Rows[ind].Cells["AdjAmt"].Value = "";
                        }
                        else if (billamt < 0)
                        {
                            dgv_billadjustment.Rows[ind].Cells["AdjAmt"].Value = "";
                        }
                        else
                        {

                            Double pendingamt = 0;
                            try
                            {
                                pendingamt = Convert.ToDouble(dgv_billadjustment.Rows[ind].Cells["PendingAmount"].Value.ToString());
                            }
                            catch
                            {

                            }

                            if (pendingamt >= billamt)
                            {
                                if (debtamtflg == -1)
                                {

                                    if (pendingamt > debitamt)
                                    {
                                        dbtamt = debitamt;
                                    }
                                }
                                Double tot = 0;

                                try
                                {
                                    perval = (pendingamt / 100) * tds;
                                }
                                catch
                                {
                                    perval = 0;
                                }

                                billamt = billamt - (perval + dbtamt);

                                if (billamt <= 0)
                                {
                                    return;
                                }
                                else
                                {
                                    dgv_billadjustment.Rows[ind].Cells["Tds"].Value = icomon.LoadDecimalDGV(perval.ToString(), txt_decimalpoint.Text);
                                    dgv_billadjustment.Rows[ind].Cells["DebitAmt"].Value = icomon.LoadDecimalDGV(dbtamt.ToString(), txt_decimalpoint.Text);
                                }

                                String val = icomon.LoadDecimalDGV(billamt.ToString(), txt_decimalpoint.Text);
                                dgv_billadjustment.Rows[ind].Cells["AdjAmt"].Value = val;
                            }
                            else if (pendingamt < billamt)
                            {

                                if (debtamtflg == -1)
                                {


                                    if (pendingamt > debitamt)
                                    {

                                        dbtamt = debitamt;
                                    }
                                }
                                Double tot = 0;

                                try
                                {
                                    perval = (pendingamt / 100) * tds;
                                }
                                catch
                                {
                                    perval = 0;
                                }

                                pendingamt = pendingamt - (perval + dbtamt);

                                if (pendingamt <= 0)
                                {
                                    return;
                                }
                                else
                                {
                                    dgv_billadjustment.Rows[ind].Cells["Tds"].Value = icomon.LoadDecimalDGV(perval.ToString(), txt_decimalpoint.Text);
                                    dgv_billadjustment.Rows[ind].Cells["DebitAmt"].Value = icomon.LoadDecimalDGV(dbtamt.ToString(), txt_decimalpoint.Text);
                                }


                                String val = icomon.LoadDecimalDGV(pendingamt.ToString(), txt_decimalpoint.Text);
                                dgv_billadjustment.Rows[ind].Cells["AdjAmt"].Value = val;
                            }


                        }
                    }

                }
            }
            else if (tdsdbtamtflg == 1)
            {
                int dbtamtflg = 0;
                int rowflg = -1;

                for (int i = 0; i < dgv_billadjustment.Rows.Count; i++)
                {



                    Double dbtamt = 0;
                    try
                    {
                        dbtamt = Convert.ToDouble(dgv_billadjustment.Rows[i].Cells["DebitAmt"].Value.ToString());
                    }
                    catch
                    {
                        dbtamt = 0;
                    }

                    if (dbtamt > 0)
                    {
                        rowflg = i;
                    }



                }



                Double dbtamts = 0;

                Double pendingamt = 0;
                try
                {
                    pendingamt = Convert.ToDouble(dgv_billadjustment.Rows[ind].Cells["PendingAmount"].Value.ToString());
                }
                catch
                {

                }

                Double perval = 0;
                try
                {
                    perval = (pendingamt / 100) * tds;
                }
                catch
                {
                    perval = 0;
                }

                if (debitamt != 0)
                {
                    if (pendingamt > debitamt)
                    {
                        if (dbtamtflg == 0)
                        {
                            dbtamtflg = 1;

                            dbtamts = debitamt;
                        }

                    }

                }

                if (rowflg != ind)
                {
                    if (rowflg != -1)
                    {
                        dbtamts = 0;
                    }

                }

                if (pendingamt - (perval + dbtamts) > 0)
                {
                    if (perval > 0)
                    {

                        dgv_billadjustment.Rows[ind].Cells["Tds"].Value = icomon.LoadDecimalDGV(perval.ToString(), txt_decimalpoint.Text);
                        dgv_billadjustment.Rows[ind].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV((pendingamt - (perval + dbtamts)).ToString(), txt_decimalpoint.Text);
                        dgv_billadjustment.Rows[ind].Cells["DebitAmt"].Value = icomon.LoadDecimalDGV(dbtamts.ToString(), txt_decimalpoint.Text);
                    }
                    else if ((perval > 0) || (dbtamts > 0))
                    {
                        dgv_billadjustment.Rows[ind].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV((pendingamt - (perval + dbtamts)).ToString(), txt_decimalpoint.Text);
                        dgv_billadjustment.Rows[ind].Cells["DebitAmt"].Value = icomon.LoadDecimalDGV(dbtamts.ToString(), txt_decimalpoint.Text);
                    }

                    else if(perval==0)     //TDS withoutamount 23112024
                    {
                      
                        dgv_billadjustment.Rows[ind].Cells["AdjAmt"].Value = icomon.LoadDecimalDGV(pendingamt.ToString(), txt_decimalpoint.Text);
                    }
                    
                }
            }
            //Payment&receipt
        }

        private void dgv_billadjustment_DoubleClick(object sender, EventArgs e)
        {
            
        }



    }
}