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
    public partial class frm_serialnotracking : Form
    {

        ICommonFunctions icomon = new CommonFunctionClass();
        Iserialnotrack serialTrack = new fl_serialtrack();
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");

      
        DataGridView dgvmain = new DataGridView();
        List<string> issueditems = new List<string>();

        List<string> listsno = new List<string>();
        int qty = 0;

        
        int pid = 0;
        int wid = 0;
        String snotfindd = "";
        String snotfindd1 = "";

        public frm_serialnotracking(DataGridView dgv_selectedserialno, string quantity, int fpid, int fwid, String snotfind, String snotfind1)
        {
            InitializeComponent();


            dgvmain = dgv_selectedserialno;
            qty = Convert.ToInt32(quantity);

            
            pid = fpid;
            wid = fwid;

            snotfindd = snotfind;
            snotfindd1 = snotfind1;
        }

        private void frm_serialnotracking_Load(object sender, EventArgs e)
        {
            gridviewload();

           
        }

        private void gridviewload()
        {
            try
            {
                serialTrack.loadatagridview(dgv_serialnotrack, dgvmain, qty, pid, wid, snotfindd, snotfindd1);
            }
            catch { }
        }

        private void chkb_selectall_CheckedChanged(object sender, EventArgs e)
        {
            if (chkb_selectall.Checked)
            {
                
                foreach (DataGridViewRow row in dgv_serialnotrack.Rows)
                {
                    DataGridViewCheckBoxCell checkBox = (DataGridViewCheckBoxCell)row.Cells[0];
                    if (checkBox.Value == null || (bool)checkBox.Value == false)
                    {
                        checkBox.Value = true;
                    }
                }

                
                chkb_selectall.Checked = false;
            }
        }

        private void chkbx_unselectall_CheckedChanged(object sender, EventArgs e)
        {

            if (chkbx_unselectall.Checked)
            {
                
                foreach (DataGridViewRow row in dgv_serialnotrack.Rows)
                {
                    DataGridViewCheckBoxCell checkBox = (DataGridViewCheckBoxCell)row.Cells[0];
                    if (checkBox.Value != null && (bool)checkBox.Value)
                    {
                        checkBox.Value = false;
                    }
                }

                
                chkbx_unselectall.Checked = false;
            }
        }

        private void frm_serialnotracking_FormClosing(object sender, FormClosingEventArgs e)
        {

           

           

           
        }

        private void dgv_serialnotrack_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgv_serialnotrack.Columns[0].Index && e.RowIndex >= 0)
            {
                
                bool isChecked = Convert.ToBoolean(dgv_serialnotrack.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);

                
                dgv_serialnotrack.Rows[e.RowIndex].Selected = isChecked;
            }
        }

        private void dgv_serialnotrack_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgv_serialnotrack.IsCurrentCellDirty)
            {
                dgv_serialnotrack.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void frm_serialnotracking_FormClosed(object sender, FormClosedEventArgs e)
        {
           

        }

        public DataGridView DataGridViewSerialNoTrack
        {
            get { return dgv_serialnotrack; }
        }

        private void txt_serialno_TextChanged(object sender, EventArgs e)
     {
         List<string> texchangesno = new List<string>();
            try
            {
              
                int cn = listsno.Count;
                for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
                {
                    bool b = Convert.ToBoolean(dgv_serialnotrack.Rows[i].Cells[0].Value);
                    if (b == true)
                    {
                        string no = dgv_serialnotrack.Rows[i].Cells[1].Value.ToString();

                        listsno.Add(no);
                    }
                }
                texchangesno = serialTrack.chcknamexists(dgv_serialnotrack, "fserialno", txt_serialno.Text, "fl_snotracking", pid, wid, snotfindd, snotfindd1);
               

                listsno.AddRange(texchangesno);
                listsno = listsno.Distinct().ToList();
                int a = texchangesno.Count();
            }
            catch { }

            for (int i = 0; i < dgv_serialnotrack.Rows.Count; i++)
            {
                for (int j = 0; j < listsno.Count; j++)
                {

                    if (dgv_serialnotrack.Rows[i].Cells[1].Value.ToString() == listsno[j])
                    {
                        dgv_serialnotrack.Rows[i].Cells[0].Value=true;

                        
                    }
                }
            }


            
        }

        
        private void btn_ok_Click(object sender, EventArgs e)
        {

            this.Close();
        }
       
    }
}
