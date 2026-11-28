using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Text.RegularExpressions;

namespace Manishee
{
    public partial class frm_fsetting : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        Iheader isetting = new HeaderClass();
        public String user = "";
        int masid = 0;

        int fvind = 0;
        int billwiseadjustment = 0;
        int ffinid = 0;

        String fvno = "";
        String fsuffix = "";
        String fprefix = "";
        
       

         frm_message mfrm = new frm_message("Saved Sucessfully");
         frm_message mfrmu = new frm_message("Updated Sucessfully");

         DataTable dt = new DataTable();
         public frm_fsetting()
         
             
        {

            InitializeComponent();

           
        }
         


        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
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

           


        }
    

   

     private void btn_delete_Click(object sender, EventArgs e)
     {
        
     }

     private void frm_fsetting_Load(object sender, EventArgs e)
     {

         

         masid = 0;



         icomon.LoadVoucherType(com_vind);
         icomon.LoadFinancialYear(com_ffinid);


         dgv_costcenter.Hide();
       
        

     }

     private void btn_update_Click(object sender, EventArgs e)
     {

         

     }

     private void btn_Get_Click_1(object sender, EventArgs e)
     {
         

     }

     private void btn_save_Click_1(object sender, EventArgs e)
     {

         masid = 0;
         try
         {

             masid = int.Parse(txt_mid.Text);
         }

         catch
         {
             masid = 0;

         }

         fvind = 0;
         try
         {

             fvind = int.Parse(com_vind.SelectedValue.ToString());
         }

         catch
         {
             fvind = 0;

         }

         billwiseadjustment = 0;
         try
         {

             billwiseadjustment = int.Parse(com_billadtmt.SelectedIndex.ToString());
         }

         catch
         {
             ffinid = 0;

         }
         try
         {

             ffinid = int.Parse(com_ffinid.SelectedValue.ToString());
         }

         catch
         {
             ffinid = 0;

         }

         int chk_costflag=0;
         try
         {

             if(chk_costcenter.Checked==true)
             {
                 chk_costflag=1;
             }
             else
             {
                  chk_costflag=0;
             }
         }

         catch
         {
             chk_costflag=0;

         }

        //20092023
         String vnum = "";
         try
         {
             vnum = Regex.Replace(txt_fvno.Text.Trim(), @"\s", "");
         }
         catch
         {
             MessageBox.Show("Save Failed", "Manishee - financialyearsetting", MessageBoxButtons.OK, MessageBoxIcon.Information);
             return;
         }

         txt_fvno.Text = vnum;


         String prefix = "";
         try
         {
             prefix = Regex.Replace(txt_fprefix.Text.Trim(), @"\s", "");
         }
         catch
         {
             MessageBox.Show("Save Failed", "Manishee - financialyearsetting", MessageBoxButtons.OK, MessageBoxIcon.Information);
             return;
         }

         txt_fprefix.Text = prefix;


         String suffix = "";
         try
         {
             suffix = Regex.Replace(txt_fsuffix.Text.Trim(), @"\s", "");
         }
         catch
         {
             MessageBox.Show("Save Failed", "Manishee - financialyearsetting", MessageBoxButtons.OK, MessageBoxIcon.Information);
             return;
         }

         txt_fsuffix.Text = suffix;
        //20092023

         if (masid == 0)
         {
             try
             {

                 int savechk = isetting.insertfinancialyearsetting(txt_fvno.Text.Trim(), fvind, ffinid, txt_fprefix.Text.Trim(), txt_fsuffix.Text.Trim(), billwiseadjustment);
                 if (savechk > 0)
                 {
                     if (chk_costflag == 1)
                     {
                         //isetting.insertfinancialyearsetting1(txt_fvno.Text.Trim(), fvind, ffinid, txt_fprefix.Text.Trim(), txt_fsuffix.Text.Trim(), billwiseadjustment, 0, chk_costflag);
                         costcenterinsert(fvind, ffinid, chk_costflag);
                     }
                     else
                     {
                         isetting.UpdateFinancialSetting1Flag(fvind, ffinid);
                     }
                     
                     mfrm.StartPosition = FormStartPosition.CenterScreen;
                     mfrm.ShowDialog();
                     ClearTextbox();
                     //gridviewload();
                     return;
                 }
                 else
                 {
                     MessageBox.Show("Save Failed", "Manishee - financialyearsetting", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     return;
                 }
             }
             catch { }
         }

         else if (masid > 0)
         {
             try
             {
                 
                 bool updateflg = false;
                 updateflg = isetting.updatefinancialyearsetting(masid, txt_fvno.Text.Trim(), fvind, ffinid, txt_fprefix.Text.Trim(), txt_fsuffix.Text.Trim(), billwiseadjustment);
                 if (updateflg == true)
                 {
                     if (chk_costflag == 1)
                     {
                         costcenterinsert(fvind, ffinid, chk_costflag);
                     }
                     else
                     {
                         //isetting.insertfinancialyearsetting1(txt_fvno.Text.Trim(), fvind, ffinid, txt_fprefix.Text.Trim(), txt_fsuffix.Text.Trim(), billwiseadjustment, 0, chk_costflag);
                         isetting.UpdateFinancialSetting1Flag(fvind, ffinid);
                     }

                     mfrmu.StartPosition = FormStartPosition.CenterScreen;
                     mfrmu.ShowDialog();
                     ClearTextbox();
                     

                     return;
                 }
                 else
                 {
                     MessageBox.Show("Update Failed", "Manishee - financialyearsetting", MessageBoxButtons.OK, MessageBoxIcon.Error);
                     return;
                 }
             }
             catch { }

         }




     }

     private void costcenterinsert(int fvind, int ffinid,int chk_costflag)
     {
         for (int i = 0; i < dgv_costcenter.Rows.Count; i++)
         {
             String vno = "";
             try
             {
                 vno = dgv_costcenter.Rows[i].Cells[2].Value.ToString();

             }
             catch
             {
                 vno = "";
             }

             //20092023
             try
             {
                 vno = Regex.Replace(vno.Trim(), @"\s", "");
             }
             catch
             {
                 vno = "";
             }
             //20092023

             String prefix = "";
             try
             {
                 prefix = dgv_costcenter.Rows[i].Cells[3].Value.ToString();

             }
             catch
             {
                 prefix = "";
             }

             //20092023
             try
             {
                 prefix = Regex.Replace(prefix.Trim(), @"\s", "");
             }
             catch
             {
                 prefix = "";
             }
             //20092023

             String suffix = "";
             try
             {
                 suffix = dgv_costcenter.Rows[i].Cells[4].Value.ToString();

             }
             catch
             {
                 suffix = "";
             }

             //20092023
             try
             {
                 suffix = Regex.Replace(suffix.Trim(), @"\s", "");
             }
             catch
             {
                 suffix = "";
             }
             //20092023

             int billadjust = 0;
             try
             {
                 billadjust = Convert.ToInt32(dgv_costcenter.Rows[i].Cells[5].Value.ToString());

             }
             catch
             {
                 billadjust = 0;
             }

             int costcenterid = Convert.ToInt32(dgv_costcenter.Rows[i].Cells[6].Value.ToString());

             isetting.insertfinancialyearsetting1(vno, fvind, ffinid, prefix, suffix, billadjust, costcenterid, chk_costflag);
         }
     }

     private void txt_fprefix_TextChanged(object sender, EventArgs e)
     {

     }

     private void com_ffinid_Leave(object sender, EventArgs e)
     {

         //masid = 0;
         //try
         //{

         //    masid = int.Parse(txt_mid.Text);
         //}

         //catch
         //{
         //    masid = 0;

         //}

         //fvind = 0;
         //try
         //{

         //    fvind = int.Parse(com_vind.SelectedValue.ToString());
         //}

         //catch
         //{
         //    fvind = 0;

         //}

         //ffinid = 0;
         //try
         //{

         //    ffinid = int.Parse(com_ffinid.SelectedValue.ToString());
         //}

         //catch
         //{
         //    ffinid = 0;

         //}



         //try
         //{
         //    bool getchk = isetting.Getfinancialyearsetting(txt_mid, txt_fvno, fvind, ffinid, txt_fprefix, txt_fsuffix, com_billadtmt);




         //}
         //catch { }

        
         //try
         //{
         //    dt = isetting.LoadVoucherDetailsForCostcenter(fvind, ffinid);
         //}
         //catch
         //{

         //}

         //try
         //{
         //    dgv_costcenter.Columns[0].ReadOnly = true;
         //    dgv_costcenter.Columns[1].ReadOnly = true;
         //    dgv_costcenter.Columns[6].ReadOnly = true;
         //    dgv_costcenter.Rows.Clear();
         //    isetting.LoadVoucherTypeDGV(dgv_costcenter, dt, chk_costcenter);
         //}
         //catch { }
         LoadingMethod();

     }


     private void LoadingMethod()
     {
         masid = 0;
         try
         {

             masid = int.Parse(txt_mid.Text);
         }

         catch
         {
             masid = 0;

         }

         fvind = 0;
         try
         {

             fvind = int.Parse(com_vind.SelectedValue.ToString());
         }

         catch
         {
             fvind = 0;

         }

         if (fvind == 0)
         {
             //ClearTextbox();
             chk_costcenter.Checked = false;
             return;
         }

         ffinid = 0;
         try
         {

             ffinid = int.Parse(com_ffinid.SelectedValue.ToString());
         }

         catch
         {
             ffinid = 0;

         }


         if (ffinid == 0)
         {
             //ClearTextbox();
             chk_costcenter.Checked = false;
             return;
         }


         try
         {
             bool getchk = isetting.Getfinancialyearsetting(txt_mid, txt_fvno, fvind, ffinid, txt_fprefix, txt_fsuffix, com_billadtmt);

             int chk = icomon.Financialcostcenter(fvind, ffinid);

             if (chk == 0)
             {
                 chk_costcenter.Checked = false;
             }
             else
             {
                 chk_costcenter.Checked = true;
             }

         }
         catch { }


         //try
         //{
         //    dt = isetting.LoadVoucherDetailsForCostcenter(fvind, ffinid);
         //}
         //catch
         //{

         //}

         //try
         //{
         //    dgv_costcenter.Columns[0].ReadOnly = true;

         //    dgv_costcenter.Columns[1].ReadOnly = true;

         //    dgv_costcenter.Columns[6].ReadOnly = true;

         //    dgv_costcenter.Rows.Clear();

         //    isetting.LoadVoucherTypeDGV(dgv_costcenter, dt, chk_costcenter);
         //}
         //catch { }
     }

     private void com_ffinid_SelectedIndexChanged(object sender, EventArgs e)
     {

        

     }

     private void txt_fvno_TextChanged(object sender, EventArgs e)
     {

     }

     private void pnl_body_Paint(object sender, PaintEventArgs e)
     {

     }

     private void com_vind_Leave(object sender, EventArgs e)
     {
         

         LoadingMethod();

     }

     private void dgv_costcenter_DataError(object sender, DataGridViewDataErrorEventArgs e)
     {
        
     }

     private void chk_costcenter_CheckedChanged(object sender, EventArgs e)
     {
         if (chk_costcenter.Checked == true)
         {
             dgv_costcenter.Visible = true;
             fvind = 0;
             try
             {

                 fvind = int.Parse(com_vind.SelectedValue.ToString());
             }

             catch
             {
                 fvind = 0;

             }

             if (fvind == 0)
             {
                 return;
             }

             ffinid = 0;
             try
             {

                 ffinid = int.Parse(com_ffinid.SelectedValue.ToString());
             }

             catch
             {
                 ffinid = 0;

             }

             if (ffinid == 0)
             {
                 return;
             }

             try
             {
                 dt = isetting.LoadVoucherDetailsForCostcenter(fvind, ffinid);
             }
             catch
             {

             }

             try
             {
                 dgv_costcenter.Columns[0].ReadOnly = true;

                 dgv_costcenter.Columns[1].ReadOnly = true;

                 dgv_costcenter.Columns[6].ReadOnly = true;

                 dgv_costcenter.Rows.Clear();

                 isetting.LoadVoucherTypeDGV(dgv_costcenter, dt, chk_costcenter);
             }
             catch { }
         }
         else
         {
             try
             {
                 dgv_costcenter.Rows.Clear();
                 dgv_costcenter.Hide();
             }
             catch
             {

             }
            

         }
         
     }

   
    
    
     }

}




