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
    public partial class frm_Supplychainsetting : Form
    {

        Isupplychainsetting supplychain = new fl_supplychainsetting();
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");

        
        public frm_Supplychainsetting()
        {
            InitializeComponent();
        }

        private void frm_Supplychainsetting_Load(object sender, EventArgs e)
        {
            supplychain.LoadVoucherTypesale(cmb_sales);
            supplychain.LoadVoucherTypepurchase(cmb_purchase);

            string purindex = supplychain.purchasesearch();

            if (purindex == "")
            {
                // Handle case when purindex is empty
            }
            else
            {
                int selectedIndex = Convert.ToInt32(purindex);
                String selectedind = "";
                if ((selectedIndex == 5) || (selectedIndex == 6))
                {
                    selectedind = "5,6";
                }
                else
                {
                    selectedind = selectedIndex.ToString();
                }
                supplychain.LoadVoucherTypepurchase1(cmb_purchase, selectedind);


               
            }

            Clear();
            
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_tolerence_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            //{
             

            //    e.Handled = true;
            //}
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            int masterid = 0;
            //int allcus = 0;
            int cusonly = 0;
            //int allcostcen = 0;
            int costcenonly = 0;
            int monitory = 0;
            Double tole = 0;
            int supplyindex = 0;
            int supply = 0;

            //int allwarehouse = 0;
            int warehouseonly = 0;
            int enable = 0;
            int documenteenable = 0;
            string flinkval = "";
            int linkex = 0;
            int productonly = 0;

            TabPage currentPage = tab_supplychain2.SelectedTab;

            if (currentPage == tab_supplychain)
            {
                




               
                try
                {

                    masterid = int.Parse(txt_mid.Text);
                }

                catch
                {
                    masterid = 0;

                }

                try
                {

                   if(cmb_sales.SelectedItem ==null)
                   {
                       MessageBox.Show("Select Sales");
                       return;
                   }
                }

                catch
                {
                   

                }

                try
                {

                    if (cmb_flinval.SelectedItem==null)
                    {
                        MessageBox.Show("Select Doclinkvalue");
                        return;
                    }
                }

                catch
                {


                }

                try
                {

                    if (txt_tolerence.Text =="")
                    {
                        MessageBox.Show("Enter Tolerance");
                        return;
                    }
                }

                catch
                {


                }


                if (chk_enable.Checked == true)
                {
                    enable = 1;
                }
                else if (chk_enable.Checked == false)
                {
                    enable = 0;
                }

                

                if (chk_cusonly.Checked == true)
                {
                    cusonly = 1;
                }
                else if (chk_cusonly.Checked == false)
                {
                    cusonly = 0;
                }


                

                if (chk_costonly.Checked == true)
                {
                    costcenonly = 1;
                }
                else if (chk_costonly.Checked == false)
                {
                    costcenonly = 0;
                }

                

                if (chk_warehouse.Checked == true)
                {
                    warehouseonly = 1;
                }
                else if (chk_warehouse.Checked == false)
                {
                    warehouseonly = 0;
                }

                if (chk_linkex.Checked == true)
                {
                    linkex = 1;
                }
                else if (chk_linkex.Checked == false)
                {
                    linkex = 0;
                }

                if (chk_documenteebl.Checked == true)
                {
                    documenteenable = 1;
                }
                else if (chk_documenteebl.Checked == false)
                {
                    documenteenable = 0;
                }

               

                if (txt_tolerence.Text != "")
                {
                    tole = Convert.ToDouble(txt_tolerence.Text);
                }
                else
                {
                    tole = Convert.ToDouble(0);
                }


                if (chk_manitory.Checked == true)
                {
                    monitory = 1;
                }
                else if (chk_manitory.Checked == false)
                {
                    monitory = 0;
                }


              

                flinkval =Convert.ToString(cmb_flinval.SelectedItem);




                supply = 0;
                supplyindex = Convert.ToInt32(cmb_sales.SelectedValue);


                if (chk_productonly.Checked == true)
                {
                    productonly = 1;
                }
                else if (chk_productonly.Checked == false)
                {
                    productonly = 0;
                }

            }

            else if (currentPage ==tab_Supply2)
            {


               // int masterid = 0;
                try
                {

                    masterid = int.Parse(txt_mid.Text);
                }

                catch
                {
                    masterid = 0;

                }


                try
                {

                    if (cmb_purchase.SelectedItem ==null)
                    {
                        MessageBox.Show("Select Purchase");
                        return;
                    }
                }

                catch
                {


                }


                try
                {


                    if (cmb_pflinval.SelectedItem == null)
                    {
                        MessageBox.Show("Select Doclinkvalue");
                        return;
                    }
                }

                catch
                {


                }

                try
                {


                    if (txt_ptole.Text =="")
                    {
                        MessageBox.Show("Enter Tolerance");
                        return;
                    }
                }

                catch
                {


                }

                if (chk_penable.Checked == true)
                {
                    enable = 1;
                }
                else if (chk_penable.Checked == false)
                {
                    enable = 0;
                }


                
                if (chk_pcusonly.Checked == true)
                {
                    cusonly = 1;
                }
                else if (chk_pcusonly.Checked == false)
                {
                    cusonly = 0;
                }


                

                if (chk_pcostonly.Checked == true)
                {
                    costcenonly = 1;
                }
                else if (chk_pcostonly.Checked == false)
                {
                    costcenonly = 0;
                }




                

                if (chk_pwarehouse.Checked == true)
                {
                    warehouseonly = 1;
                }
                else if (chk_pwarehouse.Checked == false)
                {
                    warehouseonly = 0;
                }

                if (chk_plinkex.Checked == true)
                {
                    linkex = 1;
                }
                else if (chk_plinkex.Checked == false)
                {
                    linkex = 0;
                }

                if (chk_pdocumenteebl.Checked == true)
                {
                    documenteenable = 1;
                }
                else if (chk_pdocumenteebl.Checked == false)
                {
                    documenteenable = 0;
                }



                if (txt_ptole.Text != "")
                {
                    tole = Convert.ToDouble(txt_ptole.Text);
                }
                else
                {
                    tole = Convert.ToDouble(0);
                }


                if (chk_pmanitory.Checked == true)
                {
                    monitory = 1;
                }
                else if (chk_pmanitory.Checked == false)
                {
                    monitory = 0;
                }




                flinkval = Convert.ToString(cmb_pflinval.SelectedItem);


                


                supply = 1;

                supplyindex =  Convert.ToInt32(cmb_purchase.SelectedValue);


                if (chk_pproductonly.Checked == true)
                {
                    productonly = 1;
                }
                else if (chk_pproductonly.Checked == false)
                {
                    productonly = 0;
                }
              

            }

            if (masterid == 0)
            {
                try
                {


                    int savchk = supplychain.InsertSupplychainsetting(masterid, cusonly, costcenonly, warehouseonly, documenteenable, flinkval, tole, monitory, linkex, enable, supplyindex, supply, 0, productonly);

                    if (savchk > 0)
                    {
                        mfrm.StartPosition = FormStartPosition.CenterScreen;
                        mfrm.ShowDialog();
                        Clear();
                        this.Close();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Save Failed", "Manishee - SupplyChainSetting", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                catch { }


            }
            else if (masterid > 0)
            {
                try
                {

                    //using interface to update the data in table
                    bool updflg = false;
                    updflg = supplychain.UpdateSupplychainsetting(masterid, cusonly, costcenonly, warehouseonly, documenteenable, flinkval, tole, monitory, linkex, enable, supplyindex, supply, 0, productonly);
                    if (updflg == true)
                    {
                        mfrmu.StartPosition = FormStartPosition.CenterScreen;
                        mfrmu.ShowDialog();
                        Clear();
                        // gridviewload();
                        this.Close();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Update Failed", "Manishee - SupplyChainSetting", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }





                catch { }

            }

        }


       private void Clear()
        {
            
            try
            {
                ClearTextbox();
                ClearCheckbox();
                ClearCombobox();
                
             }
             catch { }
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


          private void ClearCheckbox()
          {
              Action<Control.ControlCollection> func = null;

              func = (controls) =>
              {
                  foreach (Control control in controls)
                      if (control is CheckBox)
                          (control as CheckBox).CheckState = 0;
                      else
                          func(control.Controls);
              };

              func(Controls);

          }

          private void ClearCombobox()
          {
              Action<Control.ControlCollection> func = null;

              func = (controls) =>
              {
                  foreach (Control control in controls)
                  {
                      if (control is ComboBox)
                      {
                          (control as ComboBox).SelectedIndex = -1;
                      }
                      else
                      {
                          func(control.Controls);
                      }
                  }
              };

              func(Controls);
          }


      private void txt_mid_Leave(object sender, EventArgs e)
       {
         
       }

      private void cmb_purchase_SelectedIndexChanged(object sender, EventArgs e)
      {
          ClearTextbox();
          ClearCheckbox();
          try
          {
              TabPage currentPage = tab_supplychain2.SelectedTab;

              if (currentPage == tab_supplychain)
              {
                 
                  int s = 0;
                  int sale = Convert.ToInt32(cmb_sales.SelectedValue);
                  bool loaddata = supplychain.GetSupplychainsetting(txt_mid, sale, chk_cusonly, chk_costonly, chk_warehouse, chk_documenteebl, cmb_flinval, txt_tolerence, chk_manitory, chk_linkex, chk_enable, s, chk_productonly);
              }
              else if (currentPage == tab_Supply2)
              {
                 
                  int s = 1;
                  int purchas = Convert.ToInt32(cmb_purchase.SelectedValue);
                  bool loaddata = supplychain.GetSupplychainsetting(txt_mid, purchas, chk_pcusonly, chk_pcostonly, chk_pwarehouse, chk_pdocumenteebl, cmb_pflinval, txt_ptole, chk_pmanitory, chk_plinkex, chk_penable, s, chk_pproductonly);
              }

          }
          catch { }
      }

      private void cmb_sales_SelectedIndexChanged(object sender, EventArgs e)
      {
          ClearTextbox();
          ClearCheckbox();
          try
          {
              TabPage currentPage = tab_supplychain2.SelectedTab;

              if (currentPage == tab_supplychain)
              {
                 
                  int s = 0;
                  int sale = Convert.ToInt32(cmb_sales.SelectedValue);
                  bool loaddata = supplychain.GetSupplychainsetting(txt_mid, sale, chk_cusonly, chk_costonly, chk_warehouse, chk_documenteebl, cmb_flinval, txt_tolerence, chk_manitory, chk_linkex, chk_enable, s, chk_productonly);

              }
              else if (currentPage == tab_Supply2)
              {
                 
                  int s = 1;
                  int purchas = Convert.ToInt32(cmb_purchase.SelectedValue);
                  bool loaddata = supplychain.GetSupplychainsetting(txt_mid, purchas, chk_pcusonly, chk_pcostonly, chk_pwarehouse, chk_pdocumenteebl, cmb_pflinval, txt_ptole, chk_pmanitory, chk_plinkex, chk_penable, s, chk_pproductonly);

              }


          }
          catch { } 
          
      }

      private void tab_supplychain2_SelectedIndexChanged(object sender, EventArgs e)
      {


          try
          {
              TabPage currentPage = tab_supplychain2.SelectedTab;

              if (currentPage == tab_supplychain)
              {

                  int s = 0;
                  int sale = Convert.ToInt32(cmb_sales.SelectedValue);

                  bool loaddata = supplychain.GetSupplychainsetting(txt_mid, sale, chk_cusonly, chk_costonly, chk_warehouse, chk_documenteebl, cmb_flinval, txt_tolerence, chk_manitory, chk_linkex, chk_enable, s, chk_productonly);
              }
              else if (currentPage == tab_Supply2)
              {
                
                      int s = 1;
                      int purchas = Convert.ToInt32(cmb_purchase.SelectedValue);
                      bool loaddata = supplychain.GetSupplychainsetting(txt_mid, purchas, chk_pcusonly, chk_pcostonly, chk_pwarehouse, chk_pdocumenteebl, cmb_pflinval, txt_ptole, chk_pmanitory, chk_plinkex, chk_penable, s, chk_pproductonly);

                  
              }


          }
          catch { } 

      }

      private void cmb_sales_Leave(object sender, EventArgs e)
      {
         
      }

      private void cmb_purchase_Leave(object sender, EventArgs e)
      {
          
      }

      private void txt_tolerence_TextChanged(object sender, EventArgs e)
      {
          Double val = 0;
          int flg = 0;
          try
          {
              val = Double.Parse(txt_tolerence.Text.Trim());
          }
          catch
          {
              flg = 1;
          }

          if (flg == 1)
          {
              txt_tolerence.Text = "";
          }

      }




    }
}
