using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Configuration;

using System.IO;



namespace Manishee
{
    public partial class frm_invoice_report : Form
    {
        public static frm_account_master instance;

        public TextBox refname;
        ICommonFunctions icomon = new CommonFunctionClass();
        IAccountMaster iaccmas = new AccountMasterClass();

        List<fl_customermastersetting> Setting;

        frm_message mfrme = new frm_message("Export Sucessfully");
        
        public frm_invoice_report()
        {
            InitializeComponent();

            
        }

      
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                  DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close This Screen ?", "Manishee - Account Master", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                  if (dialogResult == DialogResult.Yes)
                  {



                      this.Close();

                      return true;

                  }


            }

            if ((keyData == Keys.Enter))
            {
                SendKeys.Send("{Tab}");
                return true;
            }
            //for the rest of the keys, proceed as normal
          

            return base.ProcessDialogKey(keyData);
        }
      

        private void FormTest_Load(object sender, EventArgs e)
        {
            


                           

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {


            

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txt_Account_Name_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_Account_Code_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_Print_Discription_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_account_type_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_business_type_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_type_of_taxpayer_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void mul_txt_address_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        private void txt_gstin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_pan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_city_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_state_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_country_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_pin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_mobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_email_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_limit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void txt_credit_days_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void cmb_payterms_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void frm_account_master_Shown(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void chk_active_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {



                this.BeginInvoke(new MethodInvoker(() =>
                {

                    SendKeys.Send("{Tab}");


                }));

            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_pin_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmb_city_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmb_state_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lbl_country_Click(object sender, EventArgs e)
        {

        }

        private void cmb_country_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void lbl_city_Click(object sender, EventArgs e)
        {

        }

        private void lbl_limit_Click(object sender, EventArgs e)
        {

        }

        private void txt_limit_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbl_pan_Click(object sender, EventArgs e)
        {

        }

        private void lbl_gstin_Click(object sender, EventArgs e)
        {

        }

        private void lbl_add_Click(object sender, EventArgs e)
        {

        }

        private void lbl_taxpayertype_Click(object sender, EventArgs e)
        {

        }

        private void lbl_acctype_Click(object sender, EventArgs e)
        {

        }

        private void tab_main_Click(object sender, EventArgs e)
        {

        }

        
        

        private void Clear()
        {
            //try
            //{

            //    ClearTextbox();
            //    ClearCombobox();
            //    ClearRichTextbox();
            //    ClearDate();
            //    ClearMaskedDate();
            //    ClearPictureBox();
            //    LoadDefault(grpmid, acctype);
            //}
            //catch { }
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            


        }

       private void LoadDefault(int grpid,int acctype)
        {

           
        }
        private void ClearTextbox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is TextBox)
                        (control as TextBox).Clear();
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }

        private void ClearPictureBox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is PictureBox)
                    {
                        (control as PictureBox).Image = Manishee.Properties.Resources.pictures;
                        (control as PictureBox).Tag = 0;
                    }

                    else
                    {
                        func(control.Controls);
                    }
            };

            func(Controls);

            //  SetFinancialYear();


        }


        private void ClearRichTextbox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is RichTextBox)
                        (control as RichTextBox).Clear();
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }

        private void ClearDate()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is DateTimePicker)
                        (control as DateTimePicker).Value=DateTime.Now;
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }

        private void ClearMaskedDate()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is MaskedTextBox)
                        (control as MaskedTextBox).Text = "";
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }

        private void ClearCombobox()
        {
            Action<Control.ControlCollection> func = null;

            func = (controls) =>
            {
                foreach (Control control in controls)
                    if (control is ComboBox)
                        (control as ComboBox).SelectedValue = 0;
                    else
                        func(control.Controls);
            };

            func(Controls);

            //  SetFinancialYear();


        }
       
        private void txt_Account_Name_Leave(object sender, EventArgs e)
        {

            
         
           

        }

        private void cmb_payterms_Leave(object sender, EventArgs e)
        {
            
        }

        private void txt_limit_Leave(object sender, EventArgs e)
        {
            
        }

        private void txt_credit_days_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void cmb_type_of_taxpayer_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void tab_custom_Click(object sender, EventArgs e)
        {

        }

        private void btn_nexttab_Click(object sender, EventArgs e)
        {
           

            
        }

        private void btn_prevtab_Click(object sender, EventArgs e)
        {
            
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {

        }

        private void tab_attachments_Click(object sender, EventArgs e)
        {

        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
           

           Clear();

        }

        private void maskedTextBox1_Validating(object sender, CancelEventArgs e)
        {
           
        }

        private void maskedTextBox1_Leave(object sender, EventArgs e)
        {

           

           

           


        }

        private void btn_next_Click(object sender, EventArgs e)
        {
           
        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
           
        }

        private void txt_seqid_Leave(object sender, EventArgs e)
        {
           
        }

        private void txt_limit_Validating(object sender, CancelEventArgs e)
        {
            
        }

        private void frm_account_master_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void cmb_payterms_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_email_Leave(object sender, EventArgs e)
        {
            
        }

        

        private void dt_fromdate_Leave(object sender, EventArgs e)
        {
           String fromdate = dt_fromdate.Value.ToString("yyyy-MM-dd");

           String todate = dt_todate.Value.ToString("yyyy-MM-dd");

           //try
           //{
           //    DateTime fromdt = DateTime.Parse(fromdate);

           //    DateTime todt = DateTime.Parse(todate);

           //    if (fromdt.Date > todt.Date)
           //    {
           //        MessageBox.Show("To Date Cannot be below from From Date" + fromdt.Date + "-" + todt.Date + "", "Inoice - Report", MessageBoxButtons.OK, MessageBoxIcon.Information);


           //        dt_todate.Value = DateTime.Now;

           //        return;
           //    }
           //    else
           //    {
           //        icomon.InvoiceReport(dgv_report, fromdate, todate, "flview_invoicereport");
           //    }
           //}
           //catch
           //{

           //}

            try
            {

                String fyear = fromdate.Substring(0, 4);
                String fmonth = fromdate.Substring(5, 2);
                String fday = fromdate.Substring(8, 2);

                int fd = int.Parse(fday);
                int fm = int.Parse(fmonth);
                int fy = int.Parse(fyear);


                String tyear = todate.Substring(0, 4);
                String tmonth = todate.Substring(5, 2);
                String tday = todate.Substring(8, 2);


                int td = int.Parse(tday);
                int tm = int.Parse(tmonth);
                int ty = int.Parse(tyear);





                if ((td < fd) && (tm == fm))
                {
                    MessageBox.Show("To Date Cannot be below from From Date", "Inoice - Report", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    dt_fromdate.Value = DateTime.Now;

                    return;
                }

                else if ((tm < fm) && (ty == fy))
                {
                    MessageBox.Show("To Date Cannot be below from From Date", "Inoice - Report", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    dt_fromdate.Value = DateTime.Now;

                    return;
                }

                else if ((ty < fy))
                {
                    MessageBox.Show("To Date Cannot be below from From Date", "Inoice - Report", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    dt_fromdate.Value = DateTime.Now;

                    return;
                }





                else
                {

                    icomon.InvoiceReport(dgv_report, fromdate, todate, "flview_invoicereport");

                     
                }





            }
            catch { }
        }

        private void dt_todate_Leave(object sender, EventArgs e)
        {
            String fromdate = dt_fromdate.Value.ToString("yyyy-MM-dd");

            String todate = dt_todate.Value.ToString("yyyy-MM-dd");

            //try
            //{
            //    DateTime fromdt = DateTime.Parse(fromdate);

            //    DateTime todt = DateTime.Parse(todate);

            //    if (fromdt.Date > todt.Date)
            //    {
            //        MessageBox.Show("To Date Cannot be below from From Date" + fromdt.Date + "-" + todt.Date + "", "Inoice - Report", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        dt_todate.Value = DateTime.Now;

            //        return;
            //    }
            //    else
            //    {
            //        icomon.InvoiceReport(dgv_report, fromdate, todate, "flview_invoicereport");
            //    }
            //}
            //catch
            //{

            //}
            

            try
            {

                String fyear = fromdate.Substring(0, 4);
                String fmonth = fromdate.Substring(5, 2);
                String fday = fromdate.Substring(8, 2);

                int fd = int.Parse(fday);
                int fm = int.Parse(fmonth);
                int fy = int.Parse(fyear);


                String tyear = todate.Substring(0, 4);
                String tmonth = todate.Substring(5, 2);
                String tday = todate.Substring(8, 2);


                int td = int.Parse(tday);
                int tm = int.Parse(tmonth);
                int ty = int.Parse(tyear);





                if ((td < fd) && (tm == fm))
                {
                    MessageBox.Show("To Date Cannot be below from From Date", "Inoice - Report", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    dt_todate.Value = DateTime.Now;

                    return;
                }

                else if ((tm < fm) && (ty == fy))
                {
                    MessageBox.Show("To Date Cannot be below from From Date", "Inoice - Report", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    dt_todate.Value = DateTime.Now;

                    return;
                }

                else if ((ty < fy))
                {
                    MessageBox.Show("To Date Cannot be below from From Date", "Inoice - Report", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    dt_todate.Value = DateTime.Now;

                    return;
                }





                else
                {

                    icomon.InvoiceReport(dgv_report, fromdate, todate, "flview_invoicereport");


                }





            }
            catch { }
        }

        private void btn_print_Click(object sender, EventArgs e)
        {

        }

        private void btn_excel_Click(object sender, EventArgs e)
        {
            //if (dgv_report.Rows.Count > 0)
            //{
            //    try
            //    {
            //        Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

            //        Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

            //        Microsoft.Office.Interop.Excel._Worksheet worksheet = null;





            //        worksheet = workbook.Sheets["Sheet1"];
            //        worksheet = workbook.ActiveSheet;




            //        worksheet.Name = "Customer Invoice Details";

            //        String rathna = "Rathna Cement";

            //        try
            //        {
            //            // String rathna = "Rathna Cement";

            //            //String orderdateString = "From Date : " + dt_date.Value.ToString("dd/MM/yyyy") + " to " + "To Date : " + dt_todate.Value.ToString("dd/MM/yyyy");

            //            //DataRowView view = cmb_customer_name.SelectedItem as DataRowView;
            //            //string name = "";

            //            //if (view != null)
            //            //{

            //            //    name = view[cmb_customer_name.DisplayMember].ToString();
            //            //}
            //            //String nameString = "";
            //            //if (name == "")
            //            //{
            //            //    nameString = "Customer  : " + "All Customer Invoice";
            //            //}
            //            //else
            //            //{
            //            //    nameString = "Customer  : " + name;
            //            //}

            //            //worksheet.Cells[1, 8] = rathna;
            //            //worksheet.Cells[2, 8] = orderdateString;
            //            //worksheet.Cells[3, 8] = nameString;

            //        }
            //        catch { }


            //        for (int i = 1; i <= dgv_report.Columns.Count - 1; i++)
            //        {
            //            worksheet.Cells[7, i] = dgv_report.Columns[i - 1].HeaderText;

            //        }

            //        int j = 0;
            //        int k = 0;
            //        int totBags = 0;

            //        Double totmt = 0;

            //        Double cgst = 0;

            //        Double sgst = 0;

            //        Double igst = 0;

            //        Double total = 0;

            //        Double amount = 0;

            //        for (j = 0; j < dgv_report.Rows.Count; j++)
            //        {

            //            for (k = 0; k < dgv_report.Columns.Count - 1; k++)
            //            {

            //                //if (k == 8)
            //                //{
            //                //    worksheet.Cells[j + 8, k + 1] = dgv_customer.Rows[j].Cells[k].Value.ToString();
            //                //    worksheet.Cells[j + 8, k + 1].NumberFormat = "#0.00";
            //                //}

            //                //else if (k == 9)
            //                //{
            //                //    worksheet.Cells[j + 8, k + 1] = dgv_customer.Rows[j].Cells[k].Value.ToString();
            //                //    worksheet.Cells[j + 8, k + 1].NumberFormat = "#0.00";
            //                //}


            //                //else if (k == 10)
            //                //{
            //                //    worksheet.Cells[j + 8, k + 1] = dgv_customer.Rows[j].Cells[k].Value.ToString();
            //                //    worksheet.Cells[j + 8, k + 1].NumberFormat = "#0.00";
            //                //}

            //                //else if (k == 15)
            //                //{
            //                //    worksheet.Cells[j + 8, k + 1] = dgv_customer.Rows[j].Cells[k].Value.ToString();
            //                //    worksheet.Cells[j + 8, k + 1].NumberFormat = "#0.00";
            //                //}

            //                //else if (k == 17)
            //                //{
            //                //    worksheet.Cells[j + 8, k + 1] = dgv_customer.Rows[j].Cells[k].Value.ToString();
            //                //    worksheet.Cells[j + 8, k + 1].NumberFormat = "#0.00";
            //                //}

            //                //else if (k == 19)
            //                //{
            //                //    worksheet.Cells[j + 8, k + 1] = dgv_customer.Rows[j].Cells[k].Value.ToString();
            //                //    worksheet.Cells[j + 8, k + 1].NumberFormat = "#0.00";
            //                //}

            //                //else if (k == 20)
            //                //{
            //                //    worksheet.Cells[j + 8, k + 1] = dgv_customer.Rows[j].Cells[k].Value.ToString();
            //                //    worksheet.Cells[j + 8, k + 1].NumberFormat = "#0.00";
            //                //}

            //                //else if (k == 5)
            //                //{
            //                //    worksheet.Cells[j + 8, k + 1] = dgv_customer.Rows[j].Cells[k].Value.ToString();

            //                //}
            //                //else
            //                //{

            //                worksheet.Cells[j + 8, k + 1] = dgv_report.Rows[j].Cells[k].Value.ToString();
            //                //}



            //            }

            //            //try
            //            //{
            //            //    totmt = totmt + Convert.ToDouble(dgv_customer.Rows[j].Cells["QTYMT"].Value);
            //            //}
            //            //catch
            //            //{
            //            //    totmt = 0;
            //            //}



            //            //try
            //            //{
            //            //    totBags = totBags + Convert.ToInt32(dgv_customer.Rows[j].Cells["QTYBAGS"].Value);
            //            //}
            //            //catch
            //            //{
            //            //    totBags = 0;
            //            //}



            //            //try
            //            //{
            //            //    amount = amount + Convert.ToDouble(dgv_customer.Rows[j].Cells["Amount"].Value);
            //            //}
            //            //catch
            //            //{
            //            //    amount = 0;
            //            //}


            //            //try
            //            //{
            //            //    cgst = cgst + Convert.ToDouble(dgv_customer.Rows[j].Cells["CGST"].Value);
            //            //}
            //            //catch
            //            //{
            //            //    cgst = 0;
            //            //}



            //            //try
            //            //{
            //            //    sgst = sgst + Convert.ToDouble(dgv_customer.Rows[j].Cells["SGST"].Value);
            //            //}
            //            //catch
            //            //{
            //            //    sgst = 0;
            //            //}

            //            //try
            //            //{
            //            //    igst = igst + Convert.ToDouble(dgv_customer.Rows[j].Cells["IGST"].Value);
            //            //}
            //            //catch
            //            //{
            //            //    igst = 0;
            //            //}

            //            //try
            //            //{
            //            //    total = total + Convert.ToDouble(dgv_customer.Rows[j].Cells["Total"].Value);
            //            //}
            //            //catch
            //            //{
            //            //    total = 0;
            //            //}




            //        }


            //        //int next = 2;

            //        //next = next + j + 8;

            //        //worksheet.Cells[next, 4] = "Total QtyMt";

            //        //worksheet.Cells[next + 1, 4] = totmt;

            //        //worksheet.Cells[next, 5] = "Total QtyBags";

            //        //worksheet.Cells[next + 1, 5] = totBags;


            //        //worksheet.Cells[next, 11] = "Total Amount";

            //        //worksheet.Cells[next + 1, 11] = amount;

            //        //worksheet.Cells[next + 1, 11].NumberFormat = "#0.00";


            //        //worksheet.Cells[next, 16] = "Total CGST";

            //        //worksheet.Cells[next + 1, 16] = cgst;

            //        //worksheet.Cells[next + 1, 16].NumberFormat = "#0.00";


            //        //worksheet.Cells[next, 18] = "Total SGST";

            //        //worksheet.Cells[next + 1, 18] = sgst;

            //        //worksheet.Cells[next + 1, 18].NumberFormat = "#0.00";



            //        //worksheet.Cells[next, 20] = "Total IGST";

            //        //worksheet.Cells[next + 1, 20] = igst;

            //        //worksheet.Cells[next + 1, 20].NumberFormat = "#0.00";



            //        //worksheet.Cells[next, 21] = "Total";

            //        //worksheet.Cells[next + 1, 21] = total;

            //        //worksheet.Cells[next + 1, 21].NumberFormat = "#0.00";




            //        //worksheet.Columns.AutoFit();

            //        //app.Visible = true;



            //        try
            //        {
            //            SaveFileDialog sfd = new SaveFileDialog();


            //            sfd.InitialDirectory = @"C:\";

            //            sfd.Filter = "Excel (.xlsx)|  *.xlsx"; 

            //            if (sfd.ShowDialog() == DialogResult.OK)
            //            {

                            
            //                String h = sfd.FileName;


            //                workbook.SaveAs(h, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);


            //                mfrme.StartPosition = FormStartPosition.CenterScreen;
            //                mfrme.ShowDialog();

            //                app.Quit();



            //            }
            //        }
            //        catch { }

            //    }
            //    catch { }
            //}
            Double qty = 0;
            Double Gross = 0;
            Double CGST = 0;
            Double SGST = 0;
            Double IGST = 0;
            Double Total = 0;

            Double tqty = 0;
            Double tGross = 0;
            Double tCGST = 0;
            Double tSGST = 0;
            Double tIGST = 0;
            Double tTotal = 0;

            int count = 0;
            int count1 = 0;

            if (dgv_report.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();

                sfd.InitialDirectory = @"C:\";

                sfd.Filter = "Excel (.xlsx)|  *.xlsx";
               
                bool fileError = false;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                   
                    if (File.Exists(sfd.FileName))
                    {
                        try
                        {
                            File.Delete(sfd.FileName);
                        }
                        catch (IOException ex)
                        {
                            fileError = true;
                            //MessageBox.Show("It wasn't possible to write the data to the disk." + ex.Message);
                        }
                    }
                    if (!fileError)
                    {
                        try
                        {
                            Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();

                            Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);

                            Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

                            worksheet = workbook.Sheets["Sheet1"];
                            worksheet = workbook.ActiveSheet;
                            worksheet.Name = "Sales Report";
                            //worksheet.Application.ActiveWindow.SplitRow = 1;
                            //worksheet.Application.ActiveWindow.FreezePanes = true;

                            //
                            String companyname =icomon.companydetails(1, "fname");
                            String companyaddress = icomon.companydetails(1, "fcompanyaddress");
                            String Report = "Sales Report";

                            String fromdate = dt_fromdate.Value.ToString("yyyy-MM-dd");

                            String fyear = fromdate.Substring(0, 4);
                            String fmonth = fromdate.Substring(5, 2);
                            String fday = fromdate.Substring(8, 2);

                            String fdate = "" + fday + "/" + fmonth + "/" + fyear + "";

                            String todate = dt_todate.Value.ToString("yyyy-MM-dd");

                            String tyear = todate.Substring(0, 4);
                            String tmonth = todate.Substring(5, 2);
                            String tday = todate.Substring(8, 2);

                            String tdate = "" + tday + "/" + tmonth + "/" + tyear + "";

                            String date = "" + fdate + " to " + tdate + "";

                            //

                            //List<string> text = new List<string>();

                            //text.Add(companyname);
                            //text.Add(companyaddress);
                            //text.Add(Report);
                            //text.Add(date);

                            //for (int i = 0; i < text.Count; i++)
                            //{
                            //    String headertext = text[i].ToString();

                            //    worksheet.Cells[i+1, 4] = headertext;

                            //    //worksheet.Cells[i+1, 4].Font.NAME = "Calibri";

                            //    //worksheet.Cells[i+1, 4].Font.Bold = true;

                            //    //worksheet.Cells[i+1, 4].Interior.Color = Color.White;

                            //    //worksheet.Cells[i+1, 4].Font.Size = 12;

                            //    count1 = count1 + 1;
                            //}

                            worksheet.Cells[1, 4] = companyname;
                            worksheet.Cells[1, 4].Font.Bold = true;
                            worksheet.Cells[1, 4].Font.Size = 12;

                            worksheet.Cells[2, 4] = companyaddress;

                            worksheet.Cells[3, 4] = Report;
                            worksheet.Cells[3, 4].Font.Bold = true;
                            worksheet.Cells[3, 4].Font.Size = 12;

                            worksheet.Cells[4, 4] = date;


                            count1 = 4 + 2;
                              
                            for (int i = 1; i < dgv_report.Columns.Count + 1; i++)
                            {
                                String headertext = "";
                                //if (dgv_report.Columns[i - 1].Name == "vno")
                                //{
                                //    headertext = "Invoice No";
                                //}
                                //else if (dgv_report.Columns[i - 1].Name == "SalesAccount")
                                //{
                                //    headertext = "Sales Account";
                                //}
                                //else
                                //{
                                    headertext = dgv_report.Columns[i - 1].HeaderText;
                                //}
                                worksheet.Cells[count1, i] = headertext;
                                worksheet.Cells[count1, i].Font.NAME = "Calibri";
                                worksheet.Cells[count1, i].Font.Bold = true;
                                //worksheet.Cells[count1, i].Interior.Color = Color.White;
                               // worksheet.Cells[1, i].Font.Size = 12;//temp code
                                worksheet.Cells[count1, i].Font.Size = 12;
                            }

                            count1 = count1 + 1;

                            for (int i = 0; i < dgv_report.Rows.Count; i++)
                            {
                                for (int j = 0; j < dgv_report.Columns.Count; j++)
                                {

                                    if (dgv_report.Columns[j].Name == "Qty")
                                    {
                                        //worksheet.Cells[i + 2, j + 1] = dgv_report.Rows[i].Cells[j].Value.ToString();//temp stop

                                        worksheet.Cells[i + count1, j + 1] = dgv_report.Rows[i].Cells[j].Value.ToString();

                                        worksheet.Cells[i + count1, j + 1].NumberFormat = "#0.00";

                                        string test = worksheet.Cells[i + count1, j + 1].Value.ToString();

                                        qty = 0;
                                        try
                                        {
                                            qty = Double.Parse(test);

                                        }
                                        catch
                                        {
                                            qty = 0;
                                        }

                                        tqty = tqty + qty;
                                    }
                                    else if (dgv_report.Columns[j].Name == "Gross")
                                    {
                                        worksheet.Cells[i + count1, j + 1] = dgv_report.Rows[i].Cells[j].Value.ToString();
                                        worksheet.Cells[i + count1, j + 1].NumberFormat = "#0.00";

                                        string test = worksheet.Cells[i + count1, j + 1].Value.ToString();
                                        Gross = 0;
                                        try
                                        {
                                            Gross = Double.Parse(test);

                                        }
                                        catch
                                        {
                                            Gross = 0;
                                        }

                                        tGross = tGross + Gross;
                                    }
                                    else if (dgv_report.Columns[j].Name == "CGST")
                                    {
                                        worksheet.Cells[i + count1, j + 1] = dgv_report.Rows[i].Cells[j].Value.ToString();
                                        worksheet.Cells[i + count1, j + 1].NumberFormat = "#0.00";

                                        string test = worksheet.Cells[i + count1, j + 1].Value.ToString();
                                        CGST = 0;
                                        try
                                        {
                                            CGST = Double.Parse(test);

                                        }
                                        catch
                                        {
                                            CGST = 0;
                                        }

                                        tCGST = tCGST + CGST;
                                    }
                                    else if (dgv_report.Columns[j].Name == "SGST")
                                    {
                                        worksheet.Cells[i + count1, j + 1] = dgv_report.Rows[i].Cells[j].Value.ToString();
                                        worksheet.Cells[i + count1, j + 1].NumberFormat = "#0.00";

                                        string test = worksheet.Cells[i + count1, j + 1].Value.ToString();
                                        SGST = 0;
                                        try
                                        {
                                            SGST = Double.Parse(test);

                                        }
                                        catch
                                        {
                                            SGST = 0;
                                        }

                                        tSGST = tSGST + SGST;
                                    }
                                    else if (dgv_report.Columns[j].Name == "IGST")
                                    {
                                        worksheet.Cells[i + count1, j + 1] = dgv_report.Rows[i].Cells[j].Value.ToString();
                                        worksheet.Cells[i + count1, j + 1].NumberFormat = "#0.00";

                                        string test = worksheet.Cells[i + count1, j + 1].Value.ToString();
                                        IGST = 0;
                                        try
                                        {
                                            IGST = Double.Parse(test);

                                        }
                                        catch
                                        {
                                            IGST = 0;
                                        }

                                        tIGST = tIGST + IGST;
                                    }
                                    else if (dgv_report.Columns[j].Name == "Total")
                                    {
                                        worksheet.Cells[i + count1, j + 1] = dgv_report.Rows[i].Cells[j].Value.ToString();
                                        worksheet.Cells[i + count1, j + 1].NumberFormat = "#0.00";

                                        string test = worksheet.Cells[i + count1, j + 1].Value.ToString();
                                        Total = 0;
                                        try
                                        {
                                            Total = Double.Parse(test);

                                        }
                                        catch
                                        {
                                            Total = 0;
                                        }

                                        tTotal = tTotal + Total;
                                    }
                                    else
                                    {
                                        worksheet.Cells[i + count1, j + 1] = dgv_report.Rows[i].Cells[j].Value.ToString();
                                    }

                                    
                                }

                                count = i + count1 + 1;
                            }

                            if (count > 0)
                            {
                                int flg = 0;

                                for (int j = 0; j < dgv_report.Columns.Count; j++)
                                {

                                    if (dgv_report.Columns[j].Name == "Qty")
                                    {
                                        worksheet.Cells[count + 1, j + 1] = tqty.ToString();

                                        worksheet.Cells[count + 1, j + 1].NumberFormat = "#0.00";

                                        
                                    }
                                    else if (dgv_report.Columns[j].Name == "Gross")
                                    {
                                        worksheet.Cells[count + 1, j + 1] = tGross.ToString();
                                        worksheet.Cells[count + 1, j + 1].NumberFormat = "#0.00";

                                       
                                    }
                                    else if (dgv_report.Columns[j].Name == "CGST")
                                    {
                                        worksheet.Cells[count + 1, j + 1] = tCGST.ToString();
                                        worksheet.Cells[count + 1, j + 1].NumberFormat = "#0.00";

                                       
                                    }
                                    else if (dgv_report.Columns[j].Name == "SGST")
                                    {
                                        worksheet.Cells[count + 1, j + 1] = tSGST.ToString();
                                        worksheet.Cells[count + 1, j + 1].NumberFormat = "#0.00";

                                        
                                    }
                                    else if (dgv_report.Columns[j].Name == "IGST")
                                    {
                                        worksheet.Cells[count + 1, j + 1] = tIGST.ToString();
                                        worksheet.Cells[count + 1, j + 1].NumberFormat = "#0.00";

                                       
                                    }
                                    else if (dgv_report.Columns[j].Name == "Total")
                                    {
                                        worksheet.Cells[count + 1, j + 1] = tTotal.ToString();
                                        worksheet.Cells[count + 1, j + 1].NumberFormat = "#0.00";

                                    }

                                    else
                                    {
                                        if (flg == 0)
                                        {
                                            flg = 1;
                                            worksheet.Cells[count + 1, j + 1] = "Total";
                                            worksheet.Cells[count + 1, j + 1].Font.NAME = "Calibri";
                                            worksheet.Cells[count + 1, j + 1].Font.Bold = true;
                                            //worksheet.Cells[count + 3, j + 1].Interior.Color = Color.White;
                                            worksheet.Cells[count + 1, j + 1].Font.Size = 12;
                                        }
                                    }


                                }
                            }

                            worksheet.Columns.AutoFit();
                            //workbook.SaveAs(sfd.FileName);
                            workbook.SaveAs(sfd.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                            app.Quit();

                            ReleaseObject(worksheet);
                            ReleaseObject(workbook);
                            ReleaseObject(app);


                            mfrme.StartPosition = FormStartPosition.CenterScreen;
                            mfrme.ShowDialog();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error :" + ex.Message);
                        }
                    }
                }
            } 



        }

        private void ReleaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Exception Occured while releasing object " + ex.Message, "Error");
            }
            finally
            {
                GC.Collect();
            }
        } 



    }



}
