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
    public partial class frm_billadjust : Form
    {
        public static frm_billadjust instance;
         Ibilladjust billadj = new fl_billadjust();
         long fref = 0;
         DataGridView dgv_dat;
         DataGridView dgv_data;
         int newr =0;
         int onac = 0;
         string z = "";
         int dgvaccf = 0;
         string dc = "";
         public frm_billadjust()
        {
            InitializeComponent();
           
           
        }
         public frm_billadjust(string totstr, int newrefflag, int onaccflag, int dgvamtflag, string drcr)
         {
             InitializeComponent();
             newr = newrefflag;
             onac = onaccflag;
             dgvaccf = dgvamtflag;
             z = totstr;
             dc = drcr;


         }

         


        private void frm_billadjust_Load(object sender, EventArgs e)
         {
             try
             {
                 gridviewload();
             }
             catch { }


             //Form newMDIChildd = new Frm_billadjustment();
             //newMDIChildd.Show(); 
             

        }

        private void gridviewload()
        {
            
           
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
           

            int refid = 0;
            try
            {
                refid = int.Parse(txt_refid.Text);
            }
            catch
            {
                refid = 0; 
            }

            
            //long x = fref - 1;
            try
            {
               
             fref = long.Parse(txt_ref.Text);
                
            }
            catch
            {
                fref = 0;
            }

            DateTime fdate = new DateTime();
            try
            {
                fdate =Convert.ToDateTime( txt_date.Text);
            }
            catch
            {
                
            }

            int accid = 0;
            try
            {
                accid = int.Parse(txt_accid.Text);
            }
            catch
            {
                accid = 0; ;
            }
            int costid = 0;
            try
            {
                costid = int.Parse(txt_costid.Text);
            }
            catch
            {
                costid = 0; 
            }
            double amount = 0;
            try
            {

              /*  string[] separatorss = { "," };
                String[] strlistt = z.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                int cnt = strlistt.Count();



                for (int i = 0; i < cnt;i++ )
                {


                    // amount = Convert.ToDouble(txt_amount.Text);

                    amount = Convert.ToDouble(strlistt[i]);
                    //}
                  
                }*/
                amount = Convert.ToDouble(txt_amount.Text);
               
            }
            catch
            {
                amount = 0;
            }
                   


              
            

            DateTime duedate = new DateTime();
            try
            {
                duedate =Convert.ToDateTime( txt_duedate.Text);
            }
            catch
            {
                
            }
            int reftype = 0;
             try
             {
               

                 if (newr  != 0)
                           {

                              reftype=newr ;
                             
                          }
                         if (onac != 0)
                         {

                             reftype=onac;
                         }
                         if (dgvaccf !=0)
                         {
                            
                         reftype=dgvaccf;
                         }


               
               }
             catch
             {

             }


             //billadj.Insertfl_billadjust(refid, fref, fdate, accid, costid, amount, duedate, z, dc, reftype, newr, onac, dgvaccf);
             //billadj.Insertfl_billadjust(refid, fref, "", accid, costid, amount, "", z, dc, reftype, newr, onac, dgvaccf);

            this.Close();
        
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
           
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            
        }

        private void dgv_billadjust_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_billadjust_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           // billadj.billadjust(dgv_billadjust);
            int currind = dgv_billadjust.CurrentRow.Index;
            int RowNo;
            RowNo = e.RowIndex;
            int refid = 0;
            try
            {
                refid = Convert.ToInt32(dgv_billadjust.Rows[currind].Cells[0].Value.ToString());
                txt_refid.Text = refid.ToString();
                
            }
            catch
            {
                refid = 0; 
            }

            
            //long x = fref - 1;
            

            string fdate = "";
            try
            {
                fdate = dgv_billadjust.Rows[currind].Cells[1].Value.ToString();
                  txt_date.Text=fdate.ToString();
                
            }
            catch
            {
                
            }

            int accid = 0;
            try
            {
                accid = Convert.ToInt32(dgv_billadjust.Rows[currind].Cells[2].Value.ToString());
                txt_accid.Text = accid.ToString();

                
            }
            catch
            {
                accid = 0; ;
            }
            int costid = 0;
            try
            {
                costid = Convert.ToInt32(dgv_billadjust.Rows[currind].Cells[3].Value.ToString());
                 txt_costid.Text=costid.ToString();
                
            }
            catch
            {
                costid = 0; 
            }
            double amount = 0;
            try
            {
                amount = Convert.ToDouble(dgv_billadjust.Rows[currind].Cells[4].Value.ToString());
                 txt_amount.Text=amount.ToString();
               
            }
            catch
            {
                amount = 0; 
            }

            string duedate = "";
            try
            {
                duedate = dgv_billadjust.Rows[currind].Cells[5].Value.ToString();
                txt_duedate.Text=duedate.ToString();
                
            }
            catch
            {
                
            }

        }
    }
}
