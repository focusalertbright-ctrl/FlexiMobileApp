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
    public partial class frm_Calulator : Form
    {
        ICommonFunctions icommon = new CommonFunctionClass();
        public static frm_Calulator instance;
        string Operator = "";
        double firstnum, secondnum;
        double num = 0;
        int flg = 0;
        bool operat_press = false;
        string total = "";
        int eqlflg = 0;
        DataGridView dgv_sal;
        DataGridViewTextBoxEditingControl tb;
        double totval = 0;
        int currentrow = 0;
        string name = "";
        string curcolumn = "";
        public frm_Calulator(DataGridView dgv_salinv, int currow, string s, DataGridViewTextBoxEditingControl txt, string curcol)
        {
            InitializeComponent();
            dgv_sal=dgv_salinv;
            currentrow = currow;
            name = s;
            tb = txt;
            curcolumn = curcol;
           
        }

       
        private void frm_Calulator_Load(object sender, EventArgs e)

        {
            //dgv_sal += new DataGridViewEditingControlShowingEventHandler(dgv_sal_EditingControlShowing);
        }

        //private void dgv_sal_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        //{

        //}

        private void txt_foutgoingaddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_click(object sender, EventArgs e)
        {
          


                flg = 1;
                if (flg == 1)
                {
                    double a = 0;
                    if ((txt_bx.Text == "0" || operat_press))

                        txt_bx.Clear();



                    operat_press = false;
                    Button button = (Button)sender;
                    if (button.Text == ".")
                    {
                        if (txt_bx.Text == "" )
                            {
                                txt_bx.Text = "0" + button.Text;
                            }
                        /*else if (txt_bx.Text != "")
                        {
                            txt_bx.Text = txt_bx.Text + button.Text;
                            MessageBox.Show("hello");
                        }*/
                         if (!txt_bx.Text.Contains("."))
                        {
                            

                            txt_bx.Text = txt_bx.Text + button.Text;

                            
                        }
                       
                    }



                    else if (txt_bx.Text != "0" && lbl_math.Text == "0-")
                    {
                       

                            a = 0 - double.Parse(button.Text);






                            txt_bx.Text += button.Text;
                       // lbl_math.Text =txt_bx.Text;

                       
                        

                    }
            
                    else
                        txt_bx.Text = txt_bx.Text + button.Text;




                    //

            }

            
    
    
            
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Operator_click(object sender, EventArgs e)
        {

        }

     
           
            

        

        private void ce_click(object sender, EventArgs e)
        {
            try
            {
                if (txt_bx.Text == "cannot divide by zero")
                {
                    txt_bx.Text = "0";
                }

                else if (txt_bx.Text != "0")
                {
                    txt_bx.Text = txt_bx.Text.Substring(0, txt_bx.Text.Length - 1);

                }
                if (txt_bx.Text == "")
                {
                    txt_bx.Text = "0";
                }
               
            }
            catch
            {

            }
           
        }

        private void c_click(object sender, EventArgs e)
        {
            txt_bx.Text = "0";
            num = 0;
            lbl_math.Text = "";
            
           
        }

     
       

      
     
      
        
     

        
       
        private void btn_eql_Click(object sender, EventArgs e)
        {
            eqlflg = 1;
            if (eqlflg == 1)
            {
                try
                {
                    if (flg == 1)
                    {
                        // secondnum = double.Parse(txt_bx.Text);
                        switch (Operator)
                        {

                            case "+":

                                txt_bx.Text = (num + double.Parse(txt_bx.Text)).ToString();

                                break;

                            case "-":
                                txt_bx.Text = (num - double.Parse(txt_bx.Text)).ToString();

                                /*if (lbl_math.Text == "0-" && txt_bx.Text != "0")
                                {
                                    txt_bx.Text = "-" + txt_bx.Text;
                                }*/

                                break;

                            case "*":
                                txt_bx.Text = (num * double.Parse(txt_bx.Text)).ToString();


                                break;

                            case "/":
                                if (num != 0 && txt_bx.Text == "0")
                                {
                                     txt_bx.Text="cannot divide by zero";
                                     lbl_math.Text = "";
                                }
                                else
                                {
                                    txt_bx.Text = (num / double.Parse(txt_bx.Text)).ToString();
                                }
                                break;


                            default:
                                break;
                        }
                    }
                    if (flg == 0)
                    {
                        num=double.Parse( lbl_math.Text.Substring(0, lbl_math.Text.Length - 1));

                        txt_bx.Text = num.ToString();
                       
                    }
                    else
                    num = double.Parse(txt_bx.Text);
                    total = num.ToString();
                    Operator = "";
                    lbl_math.Text = "";
                    flg = 0;
                    

                }
                catch
                {

                }
            }

            
        }










        
       

        private void Operators_click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            
            try
            {


                if (num != 0)
                {
                   

                    if (flg == 1)
                    {
                        btn_eql.PerformClick();


                    }

                    Operator = button.Text;
                   //num=double.Parse( lbl_math.Text.Substring(0, lbl_math.Text.Length - 1));
                   lbl_math.Text = num + "" + Operator;
                   
                    operat_press = true;

                    if (txt_bx.Text == "cannot divide by zero")
                    {
                        //button.Enabled = false;
                        lbl_math.Text = "";
                        txt_bx.Text = "cannot divide by zero";
                        num = 0;
                    }

                    //txt_bx.Text = "";
                    



                }
                else if (lbl_math.Text == "0*" && txt_bx.Text != "0")
                {
                    //btn_eql.PerformClick();
                    Operator = button.Text;
                    txt_bx.Text = "0";
                    num = 0 ;
                    lbl_math.Text = num + "" + Operator;
                    operat_press = true;

                    //txt_bx.Text = "";
                }

                else if (lbl_math.Text == "0/" && txt_bx.Text != "0")
                {
                    //btn_eql.PerformClick();
                    Operator = button.Text;
                    txt_bx.Text = "0";
                    num = 0;
                    lbl_math.Text = num + "" + Operator;
                    operat_press = true;

                    //txt_bx.Text = "";
                }
               
                else
                {
                   
                    
                    Operator = button.Text;
                    num = double.Parse(txt_bx.Text);

                    if (lbl_math.Text == "0-" && num != 0)
                    {
                        
                        txt_bx.Text = "-" + num;
                        lbl_math.Text = txt_bx.Text + Operator;
                        num = double.Parse(txt_bx.Text);
                        operat_press = true;
                        flg = 0;
                    }
                    else
                    {
                        lbl_math.Text = num + "" + Operator;
                        operat_press = true;



                        flg = 0;
                    }
                    


                }
            }
            catch
            {

            }
            
        }

       
     public void mthd()
        {
            txt_bx.Text = "";

        }

     private void Transfer(object sender, EventArgs e)
     {
         try
         {

             if (lbl_math.Text == "")
             {
                 if (eqlflg == 1)
                 {

                    
                     totval = double.Parse(txt_bx.Text);
                     //MessageBox.Show(txt_bx.Text);

                     tb.Text = totval.ToString();
                     if (name != curcolumn)
                     {
                         dgv_sal.Rows[currentrow].Cells["" + name + ""].Value = totval;


                         string x = "";
                         tb.Text = x;

                         dgv_sal.Rows[currentrow].Cells["" + curcolumn + ""].Value = x;
                     }
                     else if(name==curcolumn)
                     {
                         dgv_sal.Rows[currentrow].Cells["" + name + ""].Value = totval;
                     }
                     this.Close();
                         


                 }
             }
         }
         catch
         {

         }
     }

   
    }
}
