using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manishee
{
    public partial class frm_purinv : Form
    {
        public frm_purinv()
        {
            InitializeComponent();
        }

        private void pnl_top_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void dgv_purinv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgv_purinv.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_purinv.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv_purinv.Columns[11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_purinv.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv_purinv.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv_purinv.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_purinv.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_purinv.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv_purinv.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv_purinv.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv_purinv.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv_purinv.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox22_TextChanged(object sender, EventArgs e)
        {

        }

        private void tab_Header_Click(object sender, EventArgs e)
        {

        }

        private void but_edit_Click(object sender, EventArgs e)
        {

        }

        private void But_Save_Click(object sender, EventArgs e)
        {
            var managementObjectSearcher = new ManagementObjectSearcher("Select * From Win32_BaseBoard");
            foreach (var managementObject in managementObjectSearcher.Get())
            {
                Console.WriteLine(managementObject["SerialNumber"].ToString());

                MessageBox.Show(managementObject["SerialNumber"].ToString());


            }

            String ip = Dns.GetHostName();

            MessageBox.Show(Dns.GetHostByName(ip).AddressList[0].ToString());
        }
    }
}
