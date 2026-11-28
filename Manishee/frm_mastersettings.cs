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
    public partial class frm_mastersettings : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        GetFirstCompany getcompany = new GetFirstCompany();
        GetRegistryValues getreg = new GetRegistryValues();
        IAccountMaster iaccmas = new AccountMasterClass();
        IProductmasterforpname iproductitm = new productmasterpname();
      

        public string barcodeenable = "0"; 
        public frm_mastersettings()
        {
            InitializeComponent();
        }

        private void chk_ebable_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_ebable .Checked == true )
            {

                txt_title.Enabled = true;
                txt_title.Text = "Master";//Account Master

            }


            else {

                txt_title .Enabled =false;
                txt_title.Text = "";
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgv_salinv_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
           

          

        }

        private void frm_mastersettings_Load(object sender, EventArgs e)
        {
            if (barcodeenable == "3")  
            {
                lbl_barcode.Visible = true;
                lbl_barcode1.Visible = true;

                barcodeswitch.Visible = true;
                barcode1switch.Visible = true;

            }
            else
            {
                lbl_barcode.Visible = false;
                lbl_barcode1.Visible = false;

                barcodeswitch.Visible = false;
                barcode1switch.Visible = false;
            }

            try
            {
                LoadAccountMasterSettings();
            }
            catch { }


        }

        private void LoadAccountMasterSettings()
        {

            icomon.LoadGeneralGroup(cmb_accgroup, frm_accountsearch.instance.master_search, frm_accountsearch.instance.master_groupview);
            for (int i = 0; i <= 9; i++)
            {

                var row = new DataGridViewRow();

                dgv_custom.Rows.Add(row);

                dgv_custom.Rows[i].Cells[0].Value = (i + 1).ToString();
                dgv_custom.Rows[i].Cells[1].Value = "fcustom" + (i + 1) + "";
                String colname = icomon.GetMasterCustomField("fcustom" + (i + 1) + "Text", frm_accountsearch.instance.master_mastersettings);
                dgv_custom.Rows[i].Cells[2].Value = colname;
                String dtype = icomon.GetMasterCustomField("fcustom" + (i + 1) + "dtype", frm_accountsearch.instance.master_mastersettings);
                dgv_custom.Rows[i].Cells[3].Value = dtype;
                String filedview = icomon.GetMasterCustomField("fcustom" + (i + 1) + "View", frm_accountsearch.instance.master_mastersettings);
                dgv_custom.Rows[i].Cells[4].Value = filedview;
            }

            for (int i = 0; i <= 4; i++)
            {

                var row = new DataGridViewRow();

                dgv_attachments.Rows.Add(row);

                dgv_attachments.Rows[i].Cells[0].Value = (i + 1).ToString();
                dgv_attachments.Rows[i].Cells[1].Value = "fimage" + (i + 1) + "";
                String colname = icomon.GetMasterCustomField("fimage" + (i + 1) + "Text", frm_accountsearch.instance.master_mastersettings);
                dgv_attachments.Rows[i].Cells[2].Value = colname;
                String filedview = icomon.GetMasterCustomField("fimage" + (i + 1) + "View", frm_accountsearch.instance.master_mastersettings);
                dgv_attachments.Rows[i].Cells[4].Value = filedview;

            }

            String title = "";

            title = icomon.GetMasterCustomField("fTitle", frm_accountsearch.instance.master_mastersettings);

            if (title != "")
            {
                chk_ebable.Checked = true;
                txt_title.Text = title;

                

            }

            else
            {

                txt_title.Text = "";

                chk_ebable.Checked = false;

            }

            int fset1 = 0;

            fset1 = icomon.GetMasterCustomFieldInteger("fset1", frm_accountsearch.instance.master_mastersettings);

            cmb_accgroup.SelectedValue = fset1.ToString();

            int fset2 = 0;

            fset2 = icomon.GetMasterCustomFieldInteger("fset2", frm_accountsearch.instance.master_mastersettings);

            if (fset2 == 0)
            {
                sw_tamilname.Value = false;
            }

            else
            {
                sw_tamilname.Value = true;
            }



            if (barcodeenable == "3")   
            {

                int fset3 = 0;

                fset3 = iproductitm.GetMasterproductFieldInteger("fset3", frm_accountsearch.instance.master_mastersettings);



                int fset4 = 0;

                fset4 = iproductitm.GetMasterproductFieldInteger("fset4", frm_accountsearch.instance.master_mastersettings);

                if (fset3 == 1)
                {
                    barcodeswitch.Value = true;
                }

                else
                {
                    barcodeswitch.Value = false;
                }

                if (fset4 == 1)
                {
                    barcode1switch.Value = true;
                }

                else
                {
                    barcode1switch.Value = false;
                }

            }



            int search = 0;



            search = icomon.AccountSearch(frm_accountsearch.instance.master_search);







            if (search == 0)
            {
                rb_name.Checked = true;


            }

            else if (search == 1)
            {

                rb_code.Checked = true;
            }

            int drefreshprint = 0;

            drefreshprint = icomon.Dontrefreshprintname(frm_accountsearch.instance.master_mastersettings);



            if (drefreshprint == 0)
            {
                chk_loadname.Checked = false;

            }

            else if (drefreshprint == 1)
            {
                chk_loadname.Checked = true;

            }
        }
        private void SaveAccountMasterSettings()
        {
            String update = "";
            String loadname = "DontrefreshDescAccMaster=0,";
            String titlename = "fTitle='',";
            String search = "fcustomer=0";
            String fset1 = "fset1=0";  // To set default account group in master
            String fset2 = "fset2=0";  // To Enable Tamilname






            if (chk_ebable.Checked == true)
            {

                try
                {

                    for (int i = 0; i <= 9; i++)
                    {
                        String name = "";
                        String dtype = "";

                        try
                        {
                            name = dgv_custom.Rows[i].Cells[2].Value.ToString();
                        }

                        catch (Exception E)
                        {
                            name = "";
                        }

                        update = update + "fcustom" + (i + 1) + "dtype='" + dgv_custom.Rows[i].Cells[3].Value.ToString() + "',";
                        update = update + "fcustom" + (i + 1) + "View='" + dgv_custom.Rows[i].Cells[4].Value.ToString() + "',";
                        update = update + "fcustom" + (i + 1) + "Text='" + name + "',";

                        dtype = dgv_custom.Rows[i].Cells[3].Value.ToString();

                        if ((name != "") && (dtype != ""))
                        {
                            String dname = "";
                            dname = "fcustom" + (i + 1) + "";
                            bool chnflg = icomon.SetCustomTableDtype(dname, dtype, frm_accountsearch.instance.master_tablecustom);



                            if (chnflg == false)
                            {
                                MessageBox.Show("" + name + " column datatype cannot be changed", "Manishee - Master Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                return;

                            }

                        }



                    }

                }

                catch (Exception E)
                {

                }


                try
                {

                    for (int i = 0; i <= 4; i++)
                    {
                        String name = "";
                        String dtype = "";

                        try
                        {
                            name = dgv_attachments.Rows[i].Cells[2].Value.ToString();
                        }

                        catch (Exception E)
                        {
                            name = "";
                        }

                        update = update + "fimage" + (i + 1) + "View='" + dgv_attachments.Rows[i].Cells[4].Value.ToString() + "',";
                        update = update + "fimage" + (i + 1) + "Text='" + name + "',";


                    }

                }

                catch (Exception E)
                {

                }

            }

            if (chk_loadname.Checked == true)
            {
                loadname = "DontrefreshDescAccMaster=1,";


            }

            else if (chk_loadname.Checked == false)
            {
                loadname = "DontrefreshDescAccMaster=0,";

            }

            if (txt_title.Text.Trim() != "")
            {
                titlename = "fTitle='" + txt_title.Text.Trim() + "',";

            }


            if (cmb_accgroup.SelectedValue.ToString() != "-1")
            {

                fset1 = "fset1=" + cmb_accgroup.SelectedValue.ToString().Trim() + ",";
            }

            if (sw_tamilname.Value == true)
            {
                fset2 = "fset2=1,";
            }

            else
            {
                fset2 = "fset2=0,";
            }



            if (rb_code.Checked == true)
            {
                search = "fcustomer=1";

            }

            else if (rb_name.Checked == true)
            {

                search = "fcustomer=0";
            }

            update = "Update " + frm_accountsearch.instance.master_mastersettings + " set " + update + "" + loadname + "" + titlename + "" + fset1 + "" + fset2 + "" + search + "";



          




            bool updtflg = icomon.UpdateSettings(update);

            if (barcodeenable == "3")
            {
                if (barcodeswitch.Value == true)
                {
                    update = "Update " + frm_accountsearch.instance.master_mastersettings + " set    fset3=" + 1 + " ";


                }
                else
                {
                    update = "Update " + frm_accountsearch.instance.master_mastersettings + " set    fset3=" + 0 + " ";

                }

                 updtflg = icomon.UpdateSettings(update);
                if (barcode1switch.Value == true)
                {
                    update = "Update " + frm_accountsearch.instance.master_mastersettings + " set    fset4=" + 1 + " ";

                }
                else
                {
                    update = "Update " + frm_accountsearch.instance.master_mastersettings + " set    fset4=" + 0 + " ";

                }

                 updtflg = icomon.UpdateSettings(update);

            }

           

            if (updtflg == true)
            {

                

                MessageBox.Show("Updated", "Manishee - Master Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            
            
            if (cmb_accgroup .SelectedValue ==null)
            {
                MessageBox.Show("Select Group");

                return;
            }



            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {

                MessageBox.Show("This action can't be perform at Node", "Manishee - Master Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if ((chk_ebable.Checked == false)  || (txt_title.Text.Trim() == ""))
            {
                MessageBox.Show("Enter Title", "Manishee - Master Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            


            if (chk_ebable.Checked == true)
            {

                try
                {
                    SaveAccountMasterSettings();
                }
                catch { }

            }

            
            



        }

        private void tab_account_Click(object sender, EventArgs e)
        {

        }

        private void dgv_custom_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            


        }

        private void dgv_custom_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                int ind = dgv_custom.CurrentRow.Index;

                String indval = (ind + 1).ToString();

                String val = dgv_custom.Rows[ind].Cells[3].Value.ToString();

                String fieldval = "";

                try
                {

                    fieldval = dgv_custom.Rows[ind].Cells[2].Value.ToString();

                }

                catch (Exception E)
                {
                    fieldval = "";
                }

                if ((val=="Combobox") && (fieldval !=""))
                {

                    frm_custommaster frm = new frm_custommaster(indval ,"1",fieldval );

                    frm.ShowDialog();

                }


            }
        }

        private void pnl_head_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
