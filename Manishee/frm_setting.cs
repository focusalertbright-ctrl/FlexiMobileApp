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
    public partial class frm_setting : Form
    {
        public frm_setting
            ()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void textBox18_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox19_TextChanged(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void textBox26_TextChanged(object sender, EventArgs e)
        {

        }

        private void label35_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox29_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frm_stockadjustment_Load(object sender, EventArgs e)
        {

            //dgv_sdj.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //dgv_sdj.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgv_sdj.Columns[11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //dgv_sdj.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgv_sdj.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgv_sdj.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //dgv_sdj.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            

        }

        private void dgv_sales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void tab_Pro_Info_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string a = Invoice_Date.Text;
            string b = Invoice_No.Text;
            string c = Due_Date.Text;
            string d = sales_ac.Text;
            string f = customer.Text;
            string g = payment_terms.Text;
            string h = place_of_supply.Text;
            string i = currencyy.Text;
            string j = conversion.Text;
            string k = customer_order_no.Text;
            string l = customer_order_date.Text;
            string m = freifht.Text;
            string n = add_shipping.Text;
            string o = make_receipt.Text;
            string p = update_stock.Text;

            for (int mi= 0; mi < 14;mi++ )
            {
                if(mi==0)
                {
                    if (a == b)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(b);
                    }
                    else 
                    {
                        MessageBox.Show("not null");
                    }
                }

                if (mi == 1)
                {
                    if (a == c)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(c);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 2)
                {
                    if (a == d)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(d);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 3)
                {
                    if (a == f)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(f);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 4)
                {
                    if (a == g)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(g);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 5)
                {
                    if (a == h)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(h);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 6)
                {
                    if (a == i)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(i);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 7)
                {
                    if (a == j)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(j);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 8)
                {
                    if (a == k)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(k);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 9)
                {
                    if (a == l)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(l);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 10)
                {
                    if (a == m)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(m);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 11)
                {
                    if (a == n)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(n);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 12)
                {
                    if (a == o)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(o);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
                if (mi == 13)
                {
                    if (a == p)
                    {
                        MessageBox.Show("Duplicate value");
                        MessageBox.Show(p);
                    }
                    else
                    {
                        MessageBox.Show("not null");
                    }
                }
            }
                
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Invoicenooo_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
           
        }

        private void Due_Date_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }
    }
}
