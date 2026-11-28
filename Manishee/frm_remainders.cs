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
    public partial class frm_remainders : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
        Iremainder notifyremainder = new remainder();
        frm_message mfrm = new frm_message("Saved Sucessfully");
        frm_message mfrmu = new frm_message("Updated Sucessfully");
        int masid = 0;
        int remainder;
        DateTime dtPeriodic = DateTime.Now;
        int lastdate;

        
       
        int fflagss=1;
        private bool isClearingTextBox = false;

        //
        int saveflag = 0;
        int editflag = 0;
        int deleteflag = 0;
        //

        public frm_remainders()
        {
            InitializeComponent();

           
        }
   
        private void btn_close_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_remainders_Load(object sender, EventArgs e)
        {
            //notifyremainder.LoadDataIntoDataGridView(dgv_remainder);


            //
            try
            {
                if (frm_main.instance.usrid == "1")
                {
                    saveflag = 1;
                    editflag = 1;
                    deleteflag = 1;
                }
                else
                {


                    string bn = "";

                    bn = frm_main.instance.lbl_rights.Text;
                    string[] separators = { ";" };
                    String[] strlist = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    int a = strlist.Count();

                    for (int i = 0; i < a; i++)
                    {


                        if (strlist[i] == "Reminder,add")
                        {
                            saveflag = 1;
                        }
                        else if (strlist[i] == "Reminder,edit")
                        {
                            editflag = 1;


                        }
                        else if (strlist[i] == "Reminder,delete")
                        {
                            deleteflag = 1;


                        }


                    }

                }

            }
            catch
            {

            }
            //

            gridviewload();
            
        }

        

        private void dgv_remainder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int index = dgv_remainder.CurrentRow.Index;
                if (index >= 0 && index < dgv_remainder.Rows.Count)
                {
                    string mid = dgv_remainder.Rows[index].Cells["Id"].Value != null ? dgv_remainder.Rows[index].Cells["Id"].Value.ToString(): string.Empty;

                    if (!string.IsNullOrEmpty(mid))
                    {
                        txt_mid.Text = mid;

                        try
                        {
                            notifyremainder.Getloadd(Convert.ToInt32(txt_mid.Text), txt_mid, txt_Name, txt_description, dt_remainder,cmb_periodic, txt_remainbefore);

                            if (txt_remainbefore.Text == "0")
                            {
                                txt_remainbefore.Text = "";
                            }
                        }
                        catch (FormatException ex)
                        {
                            MessageBox.Show("Error converting 'Id' to integer: " + ex.Message);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Selected row has a null or empty 'Id' value.");
                    }
                }
                else
                {
                    MessageBox.Show("Invalid index or no rows in DataGridView.");
                }
            }
            catch (Exception ex)
            {
              //  MessageBox.Show("Error: " + ex.Message);
            }
        }


        

        private void frm_remainders_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_Name.Focus();
            }
            catch { }

             try
            {

                this.dgv_remainder.Columns["Id"].Visible = false;
            }
             catch { }

             try
             {

                 this.dgv_remainder.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
             }
             catch { }

             try
             {
                 this.dgv_remainder.Columns["Flags"].Visible = false;
                 
             }
             catch { }
            
           
        }

        private void Clear()
        {
            try
            {
                
                gridviewload();


            }
            catch { }

            cleartextbox();

        }

        private void cleartextbox()
        {
            txt_mid.Text = "";
            txt_Name.Text = "";
            txt_description.Text = "";
            dt_remainder.Text = "";
           // dtp_periodic.Text = "";

            txt_remainbefore.Text = "";
            cmb_periodic.Text = "";
        }
        
        private void gridviewload()
        {
            try
            {
                notifyremainder.LoadUserdata(dgv_remainder);
            }
            catch { }

        }

        private void txt_remainbefore_TextChanged_1(object sender, EventArgs e)
        {

            if (!int.TryParse(txt_remainbefore.Text, out remainder))
            {
                if (remainder < 0)
                {
                    MessageBox.Show("Negative values are not allowed", "Manishee - Remainder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                isClearingTextBox = true;
                txt_remainbefore.Text = "";
                txt_remainbefore.Focus();
                return;
            }
            if (isClearingTextBox)
            {
                isClearingTextBox = false;
                return;
            }

            if (remainder == 0 && txt_remainbefore.Text.Length > 10)
            {
               // MessageBox.Show("Please enter a value between 1 and 5.", "Manishee - Remainder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_remainbefore.Text = ""; 
                return;
            }
           
        }
       
        private void btn_save_Click(object sender, EventArgs e)
        {
            
            try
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


                //
                if (masid == 0)
                {
                    if (saveflag == 0)
                    {
                        MessageBox.Show("You dont have rights to save this Name", "Manishee - Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                else if (masid > 0)
                {
                    if (editflag == 0)
                    {
                        MessageBox.Show("You dont have rights to edit this Name", "Manishee - Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return;
                    }
                }
                //

               
                
                string Name = txt_Name.Text;

                if (txt_Name.Text.Trim() == "")
                {
                    MessageBox.Show("Enter Name", "Manishee - Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txt_Name.Focus();
                    return;
                }

                
                string chkdupInt = notifyremainder.CheckDuplicate(txt_Name.Text.Trim(), fflagss, masid, "RemainderExists");
                   // string chkdup = chkdupInt.ToString();

                if (chkdupInt == "Y")
                    {
                        MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - Reminder");
                        //cleartextbox();
                        return;
                    }

                string description = txt_description.Text;

                //int fperiodicbefore = int.Parse(cmb_periodic.Text);

              int val=cmb_periodic.SelectedIndex;
              DateTime dtRemainder = dt_remainder.Value.Date;
               

              try
              {
                   remainder = int.Parse(txt_remainbefore.Text);
                   
              }
              catch
              {
                 remainder = 0;
               }


              if (cmb_periodic.Text.Trim() == "")
              {
                  MessageBox.Show("Please Enter Periodic days", "Manishee - Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                  cmb_periodic.Focus();
                  return;
              }

               int remainderdays = val;
               
                if (masid == 0)
                    {
                        int insertchk = notifyremainder.insert(Name, description, dt_remainder.Value, dtPeriodic, fflagss, int.Parse(cmb_periodic.SelectedIndex.ToString()), remainder, lastdate);
                        if (insertchk >0)
                        {
                            mfrm.StartPosition = FormStartPosition.CenterScreen;
                            mfrm.ShowDialog();
                            Clear();
                            gridviewload();
                            return;
                        }
                        else 
                        {
                            MessageBox.Show("Save Failed", "Manishee - Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                    else if (masid > 0)
                    {
                       
                        bool updflg = false;
                        updflg = notifyremainder.update(masid, Name, description, dt_remainder.Value, dtPeriodic, fflagss, int.Parse(cmb_periodic.SelectedIndex.ToString()), remainder, 31);
                        if (updflg == true)
                        {
                            mfrmu.StartPosition = FormStartPosition.CenterScreen;
                            mfrmu.ShowDialog();
                            Clear();
                            gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Update Failed", "Manishee - Reminder", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error"+ex);
            }

        }


       
        private void txt_name_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                notifyremainder.GetfileList(dgv_remainder, "Name", txt_name_search.Text, "flview_remainders");

            }
            catch { }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            String mid = "";
            String name = "";
            mid = txt_mid.Text;
            name = txt_Name.Text.Trim();
            if (mid != "")
            {
                //
                if (deleteflag == 0)
                {
                    MessageBox.Show("You dont have rights to delete this Name", "Manishee - Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                //
                try
                {
                    DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected Reminder " + name + "?", "Manishee - Reminder", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogresult == DialogResult.Yes)
                    {
                      
                        bool delchk = false;
                        delchk = notifyremainder.Delete(Int32.Parse(mid));
                        if (delchk == true)
                        {
                            MessageBox.Show("Deleted Sucessfully", "Manishee - Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            gridviewload();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Failed to Delete", "Manishee - Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                }
                catch { }
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_mid.Text = "";
            txt_Name.Text = "";
            txt_description.Text = "";
            dt_remainder.Text = "";
            //dtp_periodic.Text = "";
            txt_name_search.Text = "";
            txt_remainbefore.Text = "";
            cmb_periodic.Text = "";
            gridviewload();
        }



        private void txt_Name_TextChanged(object sender, EventArgs e)
        {
            if (txt_Name.Text.Length > 70)
            {
               
                txt_Name.Text = txt_Name.Text.Substring(0, 70);

                //MessageBox.Show("Maximum length is 70 characters.");
            }
        }

        private void txt_description_TextChanged(object sender, EventArgs e)
        {
            if (txt_description.Text.Length > 1000)
            {
                txt_description.Text = txt_description.Text.Substring(0, 1000);

               // MessageBox.Show("Maximum length is 1000 characters.");
            }
        }

       
       
    }

}
