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
using System.Configuration;

namespace Manishee
{
    public partial class FormTest : Form
    {
        GetFirstCompany getcompany = new GetFirstCompany();
        GetRegistryValues getreg = new GetRegistryValues();
        bool regresult = false;


        public FormTest()
        {
            InitializeComponent();
        }

      

        private void FormTest_Load(object sender, EventArgs e)
        {
            Loadcompany();
    
        }

        private void Loadcompany()
        {
           // getcompany.Getcompanylist(cmb_city);

           // cmb_city.SelectedIndex = 0;

        }


        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            

           

            
           

         //  String connec = ConfigurationManager.ConnectionStrings["con"].ConnectionString;
            

          


        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            frm_message msg = new frm_message("Updated Sucessfully");
            msg.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string str = "this is a #string";
            string ext = str.Substring(0, str.LastIndexOf("#") + 1);

           // MessageBox.Show(ext);


            String ipstr = "InvoiceNo=167/6/Normal,InvoiceDate=01-04-2020,BillNo=125585588,";

            String FirstString = "BillNo=";
            String middle = "";
            String LastString = ",";

            string FinalString;
            int Pos1 = ipstr.IndexOf(FirstString) + FirstString.Length;
            middle = ipstr.Substring(Pos1);

           // MessageBox.Show(middle);


            int Pos2 = middle.IndexOf(LastString);
            FinalString = ipstr.Substring(Pos1, Pos2 );

          //  MessageBox.Show(FinalString);

           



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

       



    }



}
