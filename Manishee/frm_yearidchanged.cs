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
    public partial class frm_Financialyearmaster : Form
    {
        public static frm_Financialyearmaster instance;
        Iyearid yearidchd = new fl_yeaidchanged();
        string Yval = "";
         public Label lbl_finyid;
        string fdte = "";
            string endte = "";
            Label fyear;
            String cmpanyname = "";
            String db = "";
            int userid = 0;
            Button btn;
            Label com;
            Label db1;
            Label uid;
        public    string curfinid = "";

        public frm_Financialyearmaster( Label lbl_finid, Label lbl_finyear)
        {
            InitializeComponent();

           // Yval = finid;
            lbl_finyid = lbl_finid;

            fyear = lbl_finyear;

        }

      

        private void frm_yearidchanged_Load(object sender, EventArgs e)
        {
            
            try
            {
                gridviewload();
            }
            catch { }
            
           
        }

        private void gridviewload()
        {
            try
            {
                yearidchd.yeaid(dgv_year);
            }
            catch { }

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
            
            
        }

        private void dgv_year_Click(object sender, EventArgs e)
        {
            yearidchd.Yid(dgv_year);
        }

        private void btn_save_Click(object sender, EventArgs e)
        {

            
            //yearidchd.mainyid(Yval);
           
            curfinid = yearidchd.Yid(dgv_year);

            if (curfinid != "")
            {
                //MessageBox.Show(curfinid);

                lbl_finyid.Text = curfinid;
              
                fyear.Text = dgv_year.CurrentRow.Cells["fname"].Value.ToString();
                this.Close() ;


                //int i = int.Parse(fyear.Text);
                //Form frm = new frm_main(cmpanyname, lbl_finyid.Text, i, db, userid);           
                
            }
          
        }
        

        public void dat()
        {
            
            yearidchd.mainyid(fdte, endte);
        }

        private void frm_yearidchanged_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }

        private void frm_Financialyearmaster_Shown(object sender, EventArgs e)
        {
            //07092023
            try
            {
                dgv_year.Columns["fmasterid"].Visible = false;
            }
            catch
            {

            }

            try
            {
                dgv_year.Columns["fname"].HeaderText = "Name";
            }
            catch
            {

            }

            try
            {
                dgv_year.Columns["fstdate"].HeaderText = "Start date";
            }
            catch
            {

            }

            try
            {
                dgv_year.Columns["fenddt"].HeaderText = "End date";
            }
            catch
            {

            }
            
        }


    }
}
