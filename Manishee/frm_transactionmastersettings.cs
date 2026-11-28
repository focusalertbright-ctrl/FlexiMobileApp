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
    public partial class frm_transactionmastersettings : Form
    {
        IUser iuser = new UserClass();
        GetFirstCompany getcompany = new GetFirstCompany();
        GetRegistryValues getreg = new GetRegistryValues();
        String transaction_mastersettings = "fl_transactionsettings";

        String transaction_mastercustom = "fl_transactionmastercustom";
        public frm_transactionmastersettings()
        {
            InitializeComponent();
        }

        private void frm_transactionmastersettings_Load(object sender, EventArgs e)
        {
            try
            {
               LoadTransactionMasterSettings();
            }
            catch { }
        }

        private void LoadTransactionMasterSettings()
        {
           
                for (int i = 0; i <= 17; i++)
                {

                    var row = new DataGridViewRow();

                    dgv_custom.Rows.Add(row);

                    dgv_custom.Rows[i].Cells[0].Value = (i + 1).ToString();
                    dgv_custom.Rows[i].Cells[1].Value = "fcustom" + (i + 1) + "";
                    String colname = iuser.GetMasterCustomField("fcustom" + (i + 1) + "Text", transaction_mastersettings);
                    dgv_custom.Rows[i].Cells[2].Value = colname;
                    String dtype = iuser.GetMasterCustomField("fcustom" + (i + 1) + "dtype", transaction_mastersettings);
                    dgv_custom.Rows[i].Cells[3].Value = dtype;
                    String filedview = iuser.GetMasterCustomField("fcustom" + (i + 1) + "View", transaction_mastersettings);
                    dgv_custom.Rows[i].Cells[4].Value = filedview;
                }

                for (int i = 0; i <= 9; i++)
                {

                    var row = new DataGridViewRow();

                    dgv_attachments.Rows.Add(row);

                    dgv_attachments.Rows[i].Cells[0].Value = (i + 1).ToString();
                    dgv_attachments.Rows[i].Cells[1].Value = "fimage" + (i + 1) + "";
                    String colname = iuser.GetMasterCustomField("fimage" + (i + 1) + "Text", transaction_mastersettings);
                    dgv_attachments.Rows[i].Cells[2].Value = colname;
                    String filedview = iuser.GetMasterCustomField("fimage" + (i + 1) + "View", transaction_mastersettings);
                    dgv_attachments.Rows[i].Cells[4].Value = filedview;

                }
           
            
            String title = "";

            title = iuser.GetMasterCustomField("fTitle", transaction_mastersettings);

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

           
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chk_ebable_CheckedChanged(object sender, EventArgs e)
        {

            if (chk_ebable.Checked == true)
            {

                txt_title.Enabled = true;
                txt_title.Text = "Transaction Master";

            }


            else
            {

                txt_title.Enabled = false;
                txt_title.Text = "";
            }
        }

        private void SaveTransactionMasterSettings()
        {
            String update = "";

            

            
            String titlename = "fTitle=''";
            

            if (chk_ebable.Checked == true)
            {
                try
                {

                    for (int i = 0; i <= 17; i++)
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
                            bool chnflg = iuser.SetCustomTableDtype(dname, dtype, transaction_mastercustom);



                            if (chnflg == false)
                            {
                                MessageBox.Show("" + name + " column datatype cannot be changed", "Manishee - transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                return;

                            }

                        }



                    }

                }
                catch (Exception E)
                { }

                try
                {
                    for (int i = 0; i <= 9; i++)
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
                { }
            }

            if (txt_title.Text.Trim() != "")
            {
                titlename = "fTitle='" + txt_title.Text.Trim() + "'";

            }



            update = "Update " + transaction_mastersettings + " set " + update + "" + titlename + "";


            bool updtflg = iuser.UpdateSettings(update);

            if (updtflg == true)
            {
                MessageBox.Show("Updated", "Manishee - transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            String servertype = getreg.GetRegistryName("ServerType");

            if (servertype != "Server")
            {

                MessageBox.Show("This action can't be perform at Node", "Manishee -transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if ((chk_ebable.Checked == false) || (txt_title.Text.Trim() == ""))
            {
                MessageBox.Show("Enter Title", "Manishee - transaction Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (chk_ebable.Checked == true)
            {
                try
                {
                    SaveTransactionMasterSettings();
                }
                catch { }
            }
        }

        private void dgv_custom_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
           
        }

    }
}
