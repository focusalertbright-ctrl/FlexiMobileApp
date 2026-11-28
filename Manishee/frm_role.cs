using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Linq;
using System.Collections.Specialized;

namespace Manishee
{
    public partial class frm_role : Form
    {
        ICommonFunctions icomon = new CommonFunctionClass();
         frm_message mfrm = new frm_message("Saved Sucessfully");
         frm_message mfrmu = new frm_message("Updated Sucessfully");
        Irole dlist = new fl_role();
        string menu = "";
        string parent = "";
        string child = "";
        CheckBox currentlabel ;
        string processedInput = "";
        string sve = "";
        string chi = "";
        string sve1 = "";
        string chi1 = "";
        string resitem = "";
        string hlechild = "";
        string totchd = "";
        string tchdtxt = "";
        string rechkk = "";
        string res = "";
        string risstr = "";
        string totval = "";
        string selnod = "";
        int numberOfNodes = 0;
        string par = "";

        int flag = 0;
        int flg1 = 2;
        int flgdte = 0;
        int flgaddgrp = 0;
        int flgdtegrp = 0;
        int flgmove = 0;
        Label rgt;
        Label ris;
        public frm_role(string mnu, Label lbl_rights, Label lbl_ristrict)
        {
            InitializeComponent();
            menu = mnu;
            rgt = lbl_rights;
            ris = lbl_ristrict;
           

        }



        private void Frm_role_Load(object sender, EventArgs e)
        {

           /* foreach (Control c in pnl_top.Controls)
            {
                string rights = "";
                string bn = "";
                //bn = dlist.rolergt();
                bn = frm_main.instance.lbl_rights.Text;
                string[] separators = { ";" };
                String[] str = bn.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                int cn = str.Count();

                for (int i = 0; i < cn; i++)
                {
                    //MessageBox.Show(strlist[i]);
                    if (c.GetType() == typeof(Button))
                    {

                        var parts = c.Name.Split('_');
                        string nme = string.Join("_", parts.Skip(1));
                        if (nme == "save")
                        {
                            
                            if (str[i] == "Role,add")
                            {
                                flag = 1;
                            }
                            else if (str[i] == "Role,edit")
                            {
                                flg1 = 0;


                            }


                        }



                        
                    }



                }


            }*/





            pnl_rights.Visible = false;
            int mcnt = 0;
           
            string childname = menu;
            String[] spearator = { ";" };
            int cnt = 0;
            int x = 0;
            String[] strlist = childname.Split(spearator, StringSplitOptions.RemoveEmptyEntries);
            int a = strlist.Count();
            
            int chcnt = 0;

            for (int i = 0; i < a; i++)
            {
                chcnt = i;
                string Mas = strlist[i].ToString();

                String[] spe = { "," };

                int y = 0;
                String[] str = Mas.Split(spe, StringSplitOptions.RemoveEmptyEntries);
                y = str.Count();

                for (int j = 0; j < y; j++)
                {
                    if (j == 0)
                    {
                        //par = "";
                        tree_role.Nodes.Add(str[j]);
                        //Console.WriteLine("/n");
                       
                        numberOfNodes = tree_role.Nodes.Count;

                    }
                    else
                    {
                        if (str[j] == "RoleAccount Master")
                        {
                            str[j] = "Account Master";
                        }

                        child = str[j].ToString();
                        tree_role.Nodes[chcnt].Nodes.Add(str[j]);
                        //MessageBox.Show(str[j]);
                        //Console.WriteLine("/n");

                    }


                }

            }
           

            foreach (Control c in pnl_rights.Controls)
            {
                

                if (c.GetType() == typeof(CheckBox))
                {
                    
                       
                    c.Click += HandleClick;


                  

                }

                
            }
            /*try
            {
                txt_Name.Focus();
            }
            catch { }*/
            //txt_rid.ReadOnly = true;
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
                dlist.Loadrole(dgv_role);
            }
            catch { }

        }
        private void Clear()
        {
            try
            {
                //
                ClearTextbox();
                tree_role.CollapseAll();
                ClearCheckbox();
                lst_sve.Items.Clear();
                lst_ristrict.Items.Clear();

                pnl_rights.Visible = false;
                gridviewload();
                txt_Name.Focus();


            }
            catch { }
        }

        /*private void frm_user_Shown(object sender, EventArgs e)
        {
            try
            {
                txt_Name.Focus();
            }
            catch { }
            
        }*/
      
        void HandleClick(object sender, EventArgs e)
        {

            currentlabel = (CheckBox)sender;
            string cur = currentlabel.Name;
            chi1 = "";
            int cou = par.Count();
            resitem = "";
            List<String> output = new List<string>();
            output.Add("Activity List:");
            string[] sep = { "," };
            String[] parent = par.Split(sep, StringSplitOptions.RemoveEmptyEntries);
            int co = parent.Count();
            //for (int k = 0; k < co; k++)
            //{
            string pnt = "";
            pnt = tree_role.SelectedNode.FullPath;
            string prnt = selnod.Split('\\').First();
            if (prnt == "Master")
                
            {
                
                if (currentlabel.Checked == true)
                {


                    string cname = cur;
                    var parts = cname.Split('_');
                    processedInput = string.Join("_", parts.Skip(1));
                    bool found = false;

                    chi = processedInput;
                    sve = child + "," + chi;
                    /*string rechk = sve;
                    string[] separators = { "," };
                    String[] strlist = sve.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    int a = strlist.Count();*/
                    numberOfNodes = tree_role.Nodes.Count;

                    // MessageBox.Show(par);

                    foreach (var item in lst_sve.Items)
                    {
                        if (item.ToString().Equals(sve))
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {

                        lst_sve.Items.Add(sve);

                        for (int i = 0; i < lst_sve.Items.Count; i++)
                        {
                            string lsstr = lst_sve.Items[i].ToString();
                            string[] separators = { "," };
                            String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                            int a = strlist.Count();
                            for (int j = 0; j < a; j++)
                            {
                                if (strlist[0] == child)
                                {
                                    if (strlist[j] == "view")
                                    {
                                        chk_view.Checked = true;


                                    }
                                    else if (strlist[j] == "add")
                                    {
                                        chk_add.Checked = true;
                                    }
                                    else if (strlist[j] == "edit")
                                    {
                                        chk_edit.Checked = true;
                                    }
                                    else if (strlist[j] == "delete")
                                    {
                                        chk_delete.Checked = true;

                                    }
                                    else if (strlist[j] == "addgrp")
                                    {
                                        chk_addgrp.Checked = true;
                                    }
                                    else if (strlist[j] == "delgrp")
                                    {
                                        chk_delgrp.Checked = true;
                                    }
                                    else if (strlist[j] == "move")
                                    {
                                        chk_move.Checked = true;
                                    }


                                    if (strlist[0] != strlist[j])
                                    {
                                        resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                    }
                                }
                            }
                        }

                    }



                }
                else
                {
                   
                    string cname = cur;
                    var parts = cname.Split('_');
                    processedInput = string.Join("_", parts.Skip(1));
                    sve = child + "," + processedInput;

                    //chi1 += sve + ",";

                    lst_sve.Items.Remove(sve);


                    for (int i = 0; i < lst_sve.Items.Count; i++)
                    {
                        string lsstr = lst_sve.Items[i].ToString();
                        string[] separators = { "," };
                        String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        int a = strlist.Count();
                        for (int j = 0; j < a; j++)
                        {
                            if (strlist[0] == child)
                            {
                                if (strlist[j] == "view")
                                {
                                    chk_view.Checked = true;


                                }
                                else if (strlist[j] == "add")
                                {
                                    chk_add.Checked = true;
                                }
                                else if (strlist[j] == "edit")
                                {
                                    chk_edit.Checked = true;
                                }
                                else if (strlist[j] == "delete")
                                {
                                    chk_delete.Checked = true;

                                }
                                else if (strlist[j] == "addgrp")
                                {
                                    chk_addgrp.Checked = true;
                                }
                                else if (strlist[j] == "delgrp")
                                {
                                    chk_delgrp.Checked = true;
                                }
                                else if (strlist[j] == "move")
                                {
                                    chk_move.Checked = true;
                                }

                                if (strlist[0] != strlist[j])
                                {
                                    resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                }
                            }
                        }
                    }

                }

            }

                
                else
                {
                    if (currentlabel.Checked == true)
                    {

                       
                        string cname = cur;
                        var parts = cname.Split('_');
                        processedInput = string.Join("_", parts.Skip(1));
                        bool found = false;

                        chi = processedInput;
                        sve = child + "," + chi;
                        /*string rechk = sve;
                        string[] separators = { "," };
                        String[] strlist = sve.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        int a = strlist.Count();
                        numberOfNodes = tree_role.Nodes.Count;*/

                        // MessageBox.Show(par);

                        foreach (var item in lst_sve.Items)
                        {
                            if (item.ToString().Equals(sve))
                            {
                                found = true;
                                break;
                            }
                        }
                        if (!found)
                        {

                            lst_sve.Items.Add(sve);

                            for (int i = 0; i < lst_sve.Items.Count; i++)
                            {
                                string lsstr = lst_sve.Items[i].ToString();
                                string[] separators = { "," };
                                String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                int a = strlist.Count();
                                for (int j = 0; j < a; j++)
                                {
                                    if (strlist[0] == child)
                                    {
                                        if (strlist[j] == "view")
                                        {
                                            chk_view.Checked = true;


                                        }
                                        else if (strlist[j] == "add")
                                        {
                                            chk_add.Checked = true;
                                        }
                                        else if (strlist[j] == "edit")
                                        {
                                            chk_edit.Checked = true;
                                        }
                                        else if (strlist[j] == "delete")
                                        {
                                            chk_delete.Checked = true;

                                        }

                                        else if (strlist[j] == "alownegativestock")
                                        {
                                           

                                            chk_alownegativestock.Checked = true;
                                        }
                                        else if (strlist[j] == "print")
                                        {
                                            chk_print.Checked = true;
                                        }
                                        else if (strlist[j] == "suspend")
                                        {
                                            chk_suspend.Checked = true;
                                        }
                                        else if (strlist[j] == "allowusercontrol")
                                        {
                                            chk_allowusercontrol.Checked = true;
                                        }

                                        if (strlist[0] != strlist[j])
                                        {
                                            resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                        }
                                    }
                                }
                            }

                        }



                    }
                    else
                    {
                        string cname = cur;
                        var parts = cname.Split('_');
                        processedInput = string.Join("_", parts.Skip(1));
                        sve = child + "," + processedInput;
                        
                        //chi1 += sve + ",";

                        lst_sve.Items.Remove(sve);


                        for (int i = 0; i < lst_sve.Items.Count; i++)
                        {
                            string lsstr = lst_sve.Items[i].ToString();
                            string[] separators = { "," };
                            String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                            int a = strlist.Count();
                            for (int j = 0; j < a; j++)
                            {
                                if (strlist[0] == child)
                                {
                                    if (strlist[j] == "view")
                                    {
                                        chk_view.Checked = true;


                                    }
                                    else if (strlist[j] == "add")
                                    {
                                        chk_add.Checked = true;
                                    }
                                    else if (strlist[j] == "edit")
                                    {
                                        chk_edit.Checked = true;
                                    }
                                    else if (strlist[j] == "delete")
                                    {
                                        chk_delete.Checked = true;

                                    }
                                    else if (strlist[j] == "alownegativestock")
                                    {
                                        chk_alownegativestock.Checked = true;
                                    }
                                    else if (strlist[j] == "print")
                                    {
                                        chk_print.Checked = true;
                                    }
                                    else if (strlist[j] == "suspend")
                                    {
                                        chk_suspend.Checked = true;
                                    }
                                    else if (strlist[j] == "allowusercontrol")
                                    {
                                        chk_allowusercontrol.Checked = true;
                                    }


                                    if (strlist[0] != strlist[j])
                                    {
                                        resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                    }
                                }
                            }
                        }

                    }
                }
            
    
                    //lst_ristrict.Items.Clear();

                    foreach (Control c in pnl_rights.Controls)
                    {
                        if (c.GetType() == typeof(CheckBox))
                        {
                            if (((CheckBox)c).Checked == false)
                            {
                                string rechkk = resitem;
                                string[] separators = { "," };
                                String[] strlist = rechkk.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                int a = strlist.Count();
                                if(par==" Master")
                                { 
                                for (int i = 0; i < a; i++)
                                {
                                    if (c.Text == "Print" || c.Text == "Allow Negative Stock" || c.Text == "suspend" || c.Text == "allowusercontrol")
                                    {
                                       
                                    }
                                    else
                                    {
                                    chi1 += child + "," + c.Text;
                                        break;
                                    }

                                    
                                }
                            }
                                else{
                                    
                                for (int i = 0; i < a; i++)
                                {
                                   
                                    if(c.Text=="grp")
                                    {
                                       
                                    }
                                    else{
                                         chi1 += child + "," + c.Text;
                                        break;
                                    }

                                    
                                }
                            }

                                }
                        }

}





                    // chkallnds();
                    sve = "";
                    processedInput = "";

                    // resitem = "";
               
         }
      
         public void clear()
         {
             ClearCheckbox();
         }

         private void ClearTextbox()
         {
             Action<Control.ControlCollection> func = null;

             func = (controls) =>
             {
                 foreach (Control control in controls)
                     if (control is TextBox)
                         (control as TextBox).Clear();
                     else
                         func(control.Controls);
             };

             func(Controls);




         }
         private void ClearCheckbox()
         {
             Action<Control.ControlCollection> func = null;

             func = (controls) =>
             {
                 foreach (Control control in controls)
                     if (control is CheckBox)
                         (control as CheckBox).CheckState = 0;
                     else
                         func(control.Controls);
             };

             func(Controls);

         }
        
         private void tree_role_AfterSelect(object sender, TreeViewEventArgs e)
         {
             
             string ans = "";
             string nod = tree_role.SelectedNode.Text;
             //ans = e.Node.Parent.Text;
             //par = ans.Split(':').Last();
             // MessageBox.Show(ans);
             selnod=tree_role.SelectedNode.FullPath;
            
             List<String> output = new List<string>();
             output.Add("Activity List:");
             resitem = "";
             chi1 = "";
             par = selnod.Split('\\').First();
             if (par == "Master"  )
             {

                 if (nod == "Payement Terms" || nod == "Tax Master" || nod == "City Master" || nod == "Unit Master" || nod == "Area Master" || nod == "Currency Master" || nod == "Sales Man Master" || nod == "Bank Master" || nod == "Reminder")
                 {
                     chk_alownegativestock.Enabled = false;
                     chk_print.Enabled = false;
                     chk_suspend.Enabled = false;
                     chk_allowusercontrol.Enabled = false;
                     chk_alownegativestock.Hide();
                     chk_print.Hide();
                     chk_suspend.Hide();
                     chk_allowusercontrol.Hide();
                     chk_addgrp.Hide();
                     chk_addgrp.Enabled = false;
                     chk_delgrp.Hide();
                     chk_delgrp.Enabled = false;
                     chk_move.Hide();
                     chk_move.Enabled = false;
                     chk_dsearch.Hide();
                     chk_dsearch.Enabled = false;
                     chk_customize.Hide();
                     chk_customize.Enabled = false;
                     chk_delete.Enabled = true;
                     chk_delete.Show();

                     chk_add.Enabled = true;
                     chk_add.Show();
                     chk_edit.Enabled = true;
                     chk_edit.Show();

                    

                 }
                 else
                 {
                     chk_alownegativestock.Enabled = false;
                     chk_print.Enabled = false;
                     chk_suspend.Enabled = false;
                     chk_allowusercontrol.Enabled = false;
                     chk_alownegativestock.Hide();
                     chk_print.Hide();
                     chk_suspend.Hide();
                     chk_allowusercontrol.Hide();
                     chk_addgrp.Show();
                     chk_addgrp.Enabled = true;
                     chk_delgrp.Show();
                     chk_delgrp.Enabled = true;
                     chk_move.Show();
                     chk_move.Enabled = true;
                     chk_dsearch.Show();
                     chk_dsearch.Enabled = true;
                     chk_customize.Show();
                     chk_customize.Enabled = true;
                     chk_delete.Enabled = true;
                     chk_delete.Show();

                     chk_add.Enabled = true;
                     chk_add.Show();
                     chk_edit.Enabled = true;
                     chk_edit.Show();
                 }

             }
             else if ((par == "Admin") || (par == "Company") || (par == "Report") || (par == "Resave") || (par == "GST"))
             {

                 
                     chk_alownegativestock.Enabled = false;
                     chk_print.Enabled = false;
                     chk_suspend.Enabled = false;
                     chk_allowusercontrol.Enabled = false;
                     chk_alownegativestock.Hide();
                     chk_print.Hide();
                     chk_suspend.Hide();
                     chk_allowusercontrol.Hide();
                     chk_addgrp.Hide();
                     chk_addgrp.Enabled = false;
                     chk_delgrp.Hide();
                     chk_delgrp.Enabled = false;
                     chk_move.Hide();
                     chk_move.Enabled = false;
                     chk_dsearch.Hide();
                     chk_dsearch.Enabled = false;
                     chk_customize.Hide();
                     chk_customize.Enabled = false;

                     chk_delete.Enabled = false;
                     chk_delete.Hide();

                     chk_add.Enabled = false;
                     chk_add.Hide();

                     chk_edit.Enabled = false;
                     chk_edit.Hide();
                 
             }
             else if (par != "Master")
             {
                 chk_addgrp.Enabled = false;
                 chk_addgrp.Hide();
                 chk_delgrp.Enabled = false;
                 chk_delgrp.Hide();
                 chk_move.Enabled = false;
                 chk_move.Hide();
                 chk_dsearch.Enabled = false;
                 chk_dsearch.Hide();
                 chk_customize.Enabled = false;
                 chk_customize.Hide();
                 chk_alownegativestock.Enabled = true;
                 chk_print.Enabled = true;
                 chk_suspend.Enabled = true;
                 chk_allowusercontrol.Enabled = true;


                 chk_delete.Enabled = true;
                 chk_delete.Show();

                 chk_add.Enabled = true;
                 chk_add.Show();
                 chk_edit.Enabled = true;
                 chk_edit.Show();
                 //chk_print.Location = chk_alowns.Location;
                 //chk_alowns.Location = chk_grp.Location;
               //public System.Drawing.Point Location { get; set; }
                 /*foreach (Control c in pnl_rights.Controls)
                 {
                     if (c.GetType() == typeof(CheckBox))
                     {
                         if(c.Name==chk_addgrp.Name)
                         {
                             chk_alownegativestock.Location = c.Location;
                            // chk_alownegativestock.Location = new Point(50, 137);
                             chk_alownegativestock.Show();
                         }
                         else if(c.Name==chk_delgrp.Name)
                         {
                             chk_print.Location = c.Location;
                            // chk_print.Location = new Point(50, 169);
                             chk_print.Show();
                         }
                        // MessageBox.Show(c.Name);
                     }
                 }*/
                 chk_suspend.Location = chk_addgrp.Location;
                 chk_suspend.Show();
                 chk_allowusercontrol.Location = chk_delgrp.Location;
                 chk_allowusercontrol.Show();
                 chk_alownegativestock.Location = chk_move.Location;
                 chk_alownegativestock.Show();
                 chk_print.Location = chk_dsearch.Location;
                 chk_print.Show();
                // this.Controls.Add(chk_alownegativestock);
                 //chk_print.Location = new Point(50,169);

                 //this.Controls.Add(chk_print);
                 
                // chk_print.Show();
                 //if (CB.Location.X >= e.X && CB.Location.Y >= e.Y && CB.Location.X + CB.Width <= e.X && CB.Location.Y + CB.Height <= e.Y) ;
             }

            
             if (nod != selnod)
               
             {
                 child = nod;
                
                 pnl_rights.Visible = true;
             }
            else
             {
                 pnl_rights.Visible = false;
             }
             ClearCheckbox();

             if (lst_sve.Items != null)
             {

                 /*string rechk = sve;
                 string[] separators = { "," };
                 String[] strlist = sve.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                 int a = strlist.Count();*/
                 if (par == "Master")
                 {
                    
                     for (int i = 0; i < lst_sve.Items.Count; i++)
                     {
                         string lsstr = lst_sve.Items[i].ToString();
                         string[] separators = { "," };
                         String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                         int a = strlist.Count();
                         for (int j = 0; j < a; j++)
                         {
                             if (strlist[0] == child)
                             {
                                 if (strlist[j] == "view")
                                 {
                                     chk_view.Checked = true;


                                 }
                                 else if (strlist[j] == "add" )
                                 {
                                     chk_add.Checked = true;
                                 }
                                 else if (strlist[j] == "edit")
                                 {
                                     chk_edit.Checked = true;
                                 }
                                 else if (strlist[j] == "delete")
                                 {
                                     chk_delete.Checked = true;

                                 }
                                 else if (strlist[j] == "addgrp")
                                 {
                                     chk_addgrp.Checked = true;
                                 }
                                 else if (strlist[j] == "delgrp")
                                 {
                                     chk_delgrp.Checked = true;
                                 }
                                 else if (strlist[j] == "move")
                                 {
                                     chk_move.Checked = true;
                                 }
                                 else if (strlist[j] == "dsearch")
                                 {
                                     chk_dsearch.Checked = true;
                                 }
                                 else if (strlist[j] == "customize")
                                 {
                                     chk_customize.Checked = true;
                                 }


                                 if (strlist[0] != strlist[j])
                                 {
                                     resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                 }
                             }
                         }
                     }
                 }
             
             else
             {
                 
                  for (int i = 0; i < lst_sve.Items.Count; i++)
                     {
                         string lsstr = lst_sve.Items[i].ToString();
                         string[] separators = { "," };
                         String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                         int a = strlist.Count();
                         for (int j = 0; j < a; j++)
                         {
                             if (strlist[0] == child)
                             {
                                 if (strlist[j] == "view")
                                 {
                                     chk_view.Checked = true;


                                 }
                                 else if (strlist[j] == "add")
                                 {
                                     chk_add.Checked = true;
                                 }
                                 else if (strlist[j] == "edit")
                                 {
                                     chk_edit.Checked = true;
                                 }
                                 else if (strlist[j] == "delete")
                                 {
                                     chk_delete.Checked = true;

                                 }
                                 else if (strlist[j] == "alownegativestock")
                                 {
                                     chk_alownegativestock.Checked = true;
                                 }
                                 else if (strlist[j] == "print")
                                 {
                                     chk_print.Checked = true;
                                 }
                                 else if (strlist[j] == "suspend")
                                 {
                                     chk_suspend.Checked = true;
                                 }
                                 else if (strlist[j] == "allowusercontrol")
                                 {
                                     chk_allowusercontrol.Checked = true;
                                 }

                                 if (strlist[0] != strlist[j])
                                 {
                                     resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                 }
                             }
                         }
                     }
                 }
             
         }
                 //string[] ck ={ chk_view.ToString(), chk_add.ToString(), chk_edit.ToString(), chk_delete.ToString(), chk_grp.ToString() };

                            foreach (Control c in pnl_rights.Controls)
                             {
                                 if (c.GetType() == typeof(CheckBox))
                                 {
                                     if (((CheckBox)c).Checked == false)
                                     {
                                         string rechkk = resitem;
                                         string[] separators = { "," };
                                         String[] strlist = rechkk.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                         int a = strlist.Count();

                                         for (int i = 0; i < a; i++)
                                         {

                                         chi1 += child + "," + c.Text;
                                        
                                         break;
                                         }
                                     }
                                 }
                             }
                         
                   
               //chkallnds();
         }

         public void mthd()
         {
            

         }
         private void btn_close_Click(object sender, EventArgs e)
         {
             this.Close();
         }

         private void btn_save_Click(object sender, EventArgs e)
         {
             try { 
             
             bool fnd = false;
             var list = new List<string>();
             int roid = 0;
             try
             {
                 roid = int.Parse(txt_rid.Text);
                 
             }
             catch
             {
                 roid = 0; 
             }


             string  name ="";
             try
             {
                 name = txt_Name.Text;
             }
             catch
             {
                 name = ""; 
             }

             if(name=="")
             {
                 MessageBox.Show("Enter Name", "Manishee - Role", MessageBoxButtons.OK, MessageBoxIcon.Information);

                 return;
             }
             //String chkdup = icomon.RoleCheckDuplicate(txt_Name.Text.Trim(), roid, "RoleMasterExists");

             String chkdup = icomon.CheckDuplicate(txt_Name.Text.Trim(), roid, "RoleMasterExists");

             if (chkdup == "Y")
             {
                 MessageBox.Show("Duplicate Name Found !!!!!", "Manishee - Role");

                 return;
             }
             chkallnds();
             /* string view="";
              string rview="";
              try
              {
                  if (chk_view.Checked == true)
                  {
                      view = chk_view.Text;

                  }
                  else 
                  {
                      rview = chk_view.Text;
                  }
              }
              catch
              {

              }

               string add = "";
               string radd = "";
               try
               {


                   if (chk_add.Checked == true)
                   {
                       add = chk_add.Text;

                   }
                   else 
                   {
                       radd = chk_add.Text;
                   }
               }
               catch
               {

               }

               string edit = "";
               string redit = "";
               if (chk_edit.Checked == true)
               {
                   edit = chk_edit.Text;

               }
               else 
               {
                   redit = chk_edit.Text; ;
               }


               string delete = "";
               string rdelete = "";
               try
               {
                   if (chk_delete.Checked == true)
                   {
                       delete = chk_delete.Text;

                   }
                   else 
                   {
                       rdelete = chk_delete.Text;
                   }
               }
               catch
               {

               }

               string group = "";
               string rgroup = "";
               try
               {
                   if (chk_grp.Checked == true)
                   {
                       group = chk_grp.Text;

                   }
                   else 
                   {
                       rgroup = chk_grp.Text;
                   }
               }
               catch
               {

               }
          
                  
                   string right = child + "," + view + "," + add + "," + edit + "," + delete + "," + group;
            
               string restrict = child + "," + rview + "," + radd + "," + redit + "," + rdelete + "," + rgroup;*/
             /*rechkk = resitem;
             string[] separators = { ";" };
             String[] strlist = rechkk.Split(separators, StringSplitOptions.RemoveEmptyEntries);
             int a = strlist.Count();
             //StringCollection myCol = new StringCollection();*/
             if (lst_sve.Items.Count != 0)
             {
                 for (int i = 0; i < lst_sve.Items.Count; i++)
                 {
                     //MessageBox.Show(strlist[i]);
                     rechkk += lst_sve.Items[i] + ";";
                     /*res = tchdtxt;
                     int a = res.Count();
                     string[] separator = { ";" };
                     String[] str = res.Split(separator, StringSplitOptions.RemoveEmptyEntries);
                 
                     int b = str.Count();*/

                     for (int j = 0; j < lst_ristrict.Items.Count; j++)
                     {

                         string x = lst_ristrict.Items[j].ToString();
                         string y = " " + lst_sve.Items[i].ToString();

                         //foreach (var item in lst_sve.Items)
                         //{
                             if (x==y)
                             {
                                 
                                 lst_ristrict.Items.Remove(x);
                                
                             }
                         }
                         risstr = "";
                         foreach (var item in lst_ristrict.Items)
                         {

                             risstr += item.ToString() + ";";
                         }

                     }
                 }
             
             else
             {
                 for (int i = 0; i < lst_ristrict.Items.Count;i++ )
                 {

                     risstr += lst_ristrict.Items[i].ToString() + ";";
                 }
             }
             //MessageBox.Show(risstr);

           if (roid == 0)
            {
                try
                {

                    
           int savchk=  dlist.Insertfl_role(roid, name, rechkk, risstr);
           rechkk = "";
           risstr = "";
           
           //lst_sve.Items.Clear();
           //lst_ristrict.Items.Clear();
           if (savchk > 0)
                    {
                       
                        mfrm.StartPosition = FormStartPosition.CenterScreen;
                        mfrm.ShowDialog();
                        Clear();
                        
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Save Failed", "Manishee - Role", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
               catch{

               }
           }

           else if (roid > 0)
           {
               Clear();
               try
               {
                   
                   dlist.Updatefl_role(roid, name, rechkk, risstr);

                   mfrmu.StartPosition = FormStartPosition.CenterScreen;
                   mfrmu.ShowDialog();
                   Clear();
                   //lst_sve.Items.Clear();
                   //lst_ristrict.Items.Clear();

                      
               }
               catch
               {

               }
               
           }

             }
             catch
             {

             }
             
             //lst_sve.Items.Clear();
           // tchdtxt = ""; 

        }

        private void Frm_role_Click(object sender, EventArgs e)
        {
            
        }

        private void pnl_rights_Click(object sender, EventArgs e)
        {

         
           
        }

        private void chk_view_Click(object sender, EventArgs e)
        {
            
        }

        private void lst_sve_SelectedIndexChanged(object sender, EventArgs e)
        {

            
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            Clear();
        }
        public void chkallnds()
        {

            List<String> output = new List<string>();
            output.Add("Activity List:");
            tchdtxt = "";
            lst_ristrict.Items.Clear();
            string input = "";
            bool found = false;
            string pro = "";
            string stritem = "";
            foreach (TreeNode tn in tree_role.Nodes)
            {
                parent = tn.Text;
              
                if (tn.Nodes.Count == 0)
                {
                    output.Add(tn.Text);
                }
                else
                {
                    if (tree_role.SelectedNode== tn)
                    {
                        lst_ristrict.Items.Clear();
                        break;
                    }
                   
                    foreach (TreeNode child in tn.Nodes)
                    {
                       
                        hlechild = child.Text;
                        if (hlechild != "")
                        {
                            foreach (Control c in pnl_rights.Controls)
                            {
                                if (c.GetType() == typeof(CheckBox))
                                {
                                    
                                        /*(string rechkk = totchd;
                                        string[] separators = { "," };
                                        String[] strlist = rechkk.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                        int a = strlist.Count();

                                        for (int i = 0; i < a; i++)
                                        {*/
                                        
                                        string cname = c.Name;
                                          
                                        var parts = cname.Split('_');
                                        pro = string.Join("_", parts.Skip(1));
                                        if (tn.Text == "Master")
                                        {

                                            if (pro == "print" || pro == "alownegativestock" || pro == "suspend" || pro == "allowusercontrol")
                                            {

                                               
                                            }
                                            else
                                            {
                                                input += child + "," + pro;
                                            }
                                        }
                                        else
                                        {
                                          
                                            if (pro == "grp" )
                                            {
                                                //totchd = "";

                                            }
                                            else
                                            {
                                                input += child + "," + pro;
                                            }
                                        }
                                        //input += child + "," + pro;
                                        totchd = input.Split(':').Last();

                                        foreach (var item in lst_ristrict.Items)
                                        {
                                            if (item.ToString().Equals(totchd))
                                            {
                                                stritem = item.ToString();
                                                found = true;
                                                break;
                                            }
                                        }
                                        if (stritem !=totchd)
                                        {

                                            if (totchd != "")
                                            {
                                                lst_ristrict.Items.Add(totchd);
                                                tchdtxt += totchd + ";";
                                            }
                                                 }

                                        
                                        
                                    }
                                
                               
              }

                            
             }
 }
}
 }
            //MessageBox.Show(tchdtxt);
           
 }

        private void btn_get_Click(object sender, EventArgs e)
        {
             /*lst_sve.Items.Clear();
             ClearCheckbox();
             dlist.Getfl_role(txt_rid, txt_Name, lst_sve);*/
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            string mname="";
            mname=txt_Name.Text;
            
           
            
            if (mname != "")
            {
                try
                {

                     DialogResult dialogresult = MessageBox.Show("Are you Sure Want to Delete Selected User " + mname + "?", "Manishee - User", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                     if (dialogresult == DialogResult.Yes)
                     {

                         int rid = Convert.ToInt32(txt_rid.Text);
                         bool delchk = false;

                         delchk = dlist.Delete(rid, txt_Name);
                         if (delchk == true)
                         {
                             MessageBox.Show("Deleted Sucessfully", "Manishee - Role", MessageBoxButtons.OK, MessageBoxIcon.Information);
                             Clear();
                             // gridviewload();

                             return;
                         }
                         else
                         {
                             MessageBox.Show("Failed to Delete", "Manishee - Role", MessageBoxButtons.OK, MessageBoxIcon.Information);
                             return;
                         }
                     }
                }
                catch
                {

                }
            }
               
           
        }

        private void dgv_role_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tree_role.CollapseAll();
            pnl_rights.Visible = false;
            lst_sve.Items.Clear();
            ClearCheckbox();
           // Clear();
            int index = 0;

            try
            {

                index = dgv_role.CurrentRow.Index;
            }
            catch { }
            

            String mid = "";

            try
            {

                mid = dgv_role.Rows[index].Cells["Id"].Value.ToString();

                txt_rid.Text = mid;
               
            }
           catch { }
            try
            {

               
                dlist.Getfl_role(txt_rid, txt_Name, lst_sve);
            }
            catch
            {

            }
        }

        private void dgv_role_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Frm_role_Shown(object sender, EventArgs e)
        {
            try
            {

                this.dgv_role.Columns["Id"].Visible = false;
            }
            catch { }
            try
            {

                this.dgv_role.Columns["Rights"].Visible = false;
            }
            catch { }

            try
            {
                txt_Name.Focus();
            }
            catch { }
        }

        private void chk_alownegativestock_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pnl_rights_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chk_deletegrp_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dgv_role_Click(object sender, EventArgs e)
        {

        }

        private void lst_sve_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void btn_selectall_Click(object sender, EventArgs e)
        {
            SelectAllCheckboxes();
        }

        private void btn_deselect_Click(object sender, EventArgs e)
        {
            deSelectAllCheckboxes();
        }


        private void SelectAllCheckboxes()
        {

            foreach (Control c in pnl_rights.Controls)
            {
                if (c.GetType() == typeof(CheckBox))
                {
                    if (((CheckBox)c).Visible == true)
                    {
                        ((CheckBox)c).Checked = true;




                        currentlabel = ((CheckBox)c);
                        string cur = currentlabel.Name;
                        chi1 = "";
                        int cou = par.Count();
                        resitem = "";
                        List<String> output = new List<string>();
                        output.Add("Activity List:");
                        string[] sep = { "," };
                        String[] parent = par.Split(sep, StringSplitOptions.RemoveEmptyEntries);
                        int co = parent.Count();
                        //for (int k = 0; k < co; k++)
                        //{
                        string pnt = "";

                        pnt = tree_role.SelectedNode.FullPath;
                        string prnt = selnod.Split('\\').First();
                        if (prnt == "Master")
                        {

                            if (currentlabel.Checked == true)
                            {


                                string cname = cur;
                                var parts = cname.Split('_');
                                processedInput = string.Join("_", parts.Skip(1));
                                bool found = false;

                                chi = processedInput;
                                sve = child + "," + chi;
                                /*string rechk = sve;
                                string[] separators = { "," };
                                String[] strlist = sve.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                int a = strlist.Count();*/
                                numberOfNodes = tree_role.Nodes.Count;

                                // MessageBox.Show(par);

                                foreach (var item in lst_sve.Items)
                                {
                                    if (item.ToString().Equals(sve))
                                    {
                                        found = true;
                                        break;
                                    }
                                }
                                if (!found)
                                {

                                    lst_sve.Items.Add(sve);

                                    for (int i = 0; i < lst_sve.Items.Count; i++)
                                    {
                                        string lsstr = lst_sve.Items[i].ToString();
                                        string[] separators = { "," };
                                        String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                        int a = strlist.Count();
                                        for (int j = 0; j < a; j++)
                                        {
                                            if (strlist[0] == child)
                                            {
                                                if (strlist[j] == "view")
                                                {
                                                    chk_view.Checked = true;


                                                }
                                                else if (strlist[j] == "add")
                                                {
                                                    chk_add.Checked = true;
                                                }
                                                else if (strlist[j] == "edit")
                                                {
                                                    chk_edit.Checked = true;
                                                }
                                                else if (strlist[j] == "delete")
                                                {
                                                    chk_delete.Checked = true;

                                                }
                                                else if (strlist[j] == "addgrp")
                                                {
                                                    chk_addgrp.Checked = true;
                                                }
                                                else if (strlist[j] == "delgrp")
                                                {
                                                    chk_delgrp.Checked = true;
                                                }
                                                else if (strlist[j] == "move")
                                                {
                                                    chk_move.Checked = true;
                                                }


                                                if (strlist[0] != strlist[j])
                                                {
                                                    resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                                }
                                            }
                                        }
                                    }

                                }



                            }
                            else
                            {

                                string cname = cur;
                                var parts = cname.Split('_');
                                processedInput = string.Join("_", parts.Skip(1));
                                sve = child + "," + processedInput;

                                //chi1 += sve + ",";

                                lst_sve.Items.Remove(sve);


                                for (int i = 0; i < lst_sve.Items.Count; i++)
                                {
                                    string lsstr = lst_sve.Items[i].ToString();
                                    string[] separators = { "," };
                                    String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                    int a = strlist.Count();
                                    for (int j = 0; j < a; j++)
                                    {
                                        if (strlist[0] == child)
                                        {
                                            if (strlist[j] == "view")
                                            {
                                                chk_view.Checked = true;


                                            }
                                            else if (strlist[j] == "add")
                                            {
                                                chk_add.Checked = true;
                                            }
                                            else if (strlist[j] == "edit")
                                            {
                                                chk_edit.Checked = true;
                                            }
                                            else if (strlist[j] == "delete")
                                            {
                                                chk_delete.Checked = true;

                                            }
                                            else if (strlist[j] == "addgrp")
                                            {
                                                chk_addgrp.Checked = true;
                                            }
                                            else if (strlist[j] == "delgrp")
                                            {
                                                chk_delgrp.Checked = true;
                                            }
                                            else if (strlist[j] == "move")
                                            {
                                                chk_move.Checked = true;
                                            }

                                            if (strlist[0] != strlist[j])
                                            {
                                                resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                            }
                                        }
                                    }
                                }

                            }

                        }


                        else
                        {
                            if (currentlabel.Checked == true)
                            {


                                string cname = cur;
                                var parts = cname.Split('_');
                                processedInput = string.Join("_", parts.Skip(1));
                                bool found = false;

                                chi = processedInput;
                                sve = child + "," + chi;
                                /*string rechk = sve;
                                string[] separators = { "," };
                                String[] strlist = sve.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                int a = strlist.Count();
                                numberOfNodes = tree_role.Nodes.Count;*/

                                // MessageBox.Show(par);

                                foreach (var item in lst_sve.Items)
                                {
                                    if (item.ToString().Equals(sve))
                                    {
                                        found = true;
                                        break;
                                    }
                                }
                                if (!found)
                                {

                                    lst_sve.Items.Add(sve);

                                    for (int i = 0; i < lst_sve.Items.Count; i++)
                                    {
                                        string lsstr = lst_sve.Items[i].ToString();
                                        string[] separators = { "," };
                                        String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                        int a = strlist.Count();
                                        for (int j = 0; j < a; j++)
                                        {
                                            if (strlist[0] == child)
                                            {
                                                if (strlist[j] == "view")
                                                {
                                                    chk_view.Checked = true;


                                                }
                                                else if (strlist[j] == "add")
                                                {
                                                    chk_add.Checked = true;
                                                }
                                                else if (strlist[j] == "edit")
                                                {
                                                    chk_edit.Checked = true;
                                                }
                                                else if (strlist[j] == "delete")
                                                {
                                                    chk_delete.Checked = true;

                                                }

                                                else if (strlist[j] == "alownegativestock")
                                                {


                                                    chk_alownegativestock.Checked = true;
                                                }
                                                else if (strlist[j] == "print")
                                                {
                                                    chk_print.Checked = true;
                                                }
                                                else if (strlist[j] == "suspend")
                                                {
                                                    chk_suspend.Checked = true;
                                                }
                                                else if (strlist[j] == "allowusercontrol")
                                                {
                                                    chk_allowusercontrol.Checked = true;
                                                }

                                                if (strlist[0] != strlist[j])
                                                {
                                                    resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                                }
                                            }
                                        }
                                    }

                                }



                            }
                            else
                            {
                                string cname = cur;
                                var parts = cname.Split('_');
                                processedInput = string.Join("_", parts.Skip(1));
                                sve = child + "," + processedInput;

                                //chi1 += sve + ",";

                                lst_sve.Items.Remove(sve);


                                for (int i = 0; i < lst_sve.Items.Count; i++)
                                {
                                    string lsstr = lst_sve.Items[i].ToString();
                                    string[] separators = { "," };
                                    String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                    int a = strlist.Count();
                                    for (int j = 0; j < a; j++)
                                    {
                                        if (strlist[0] == child)
                                        {
                                            if (strlist[j] == "view")
                                            {
                                                chk_view.Checked = true;


                                            }
                                            else if (strlist[j] == "add")
                                            {
                                                chk_add.Checked = true;
                                            }
                                            else if (strlist[j] == "edit")
                                            {
                                                chk_edit.Checked = true;
                                            }
                                            else if (strlist[j] == "delete")
                                            {
                                                chk_delete.Checked = true;

                                            }
                                            else if (strlist[j] == "alownegativestock")
                                            {
                                                chk_alownegativestock.Checked = true;
                                            }
                                            else if (strlist[j] == "print")
                                            {
                                                chk_print.Checked = true;
                                            }
                                            else if (strlist[j] == "suspend")
                                            {
                                                chk_suspend.Checked = true;
                                            }
                                            else if (strlist[j] == "allowusercontrol")
                                            {
                                                chk_allowusercontrol.Checked = true;
                                            }


                                            if (strlist[0] != strlist[j])
                                            {
                                                resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                            }
                                        }
                                    }
                                }

                            }
                        }

                        foreach (Control cc in pnl_rights.Controls)
                        {
                            if (cc.GetType() == typeof(CheckBox))
                            {
                                if (((CheckBox)cc).Checked == false)
                                {
                                    string rechkk = resitem;
                                    string[] separators = { "," };
                                    String[] strlist = rechkk.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                    int a = strlist.Count();
                                    if (par == " Master")
                                    {
                                        for (int i = 0; i < a; i++)
                                        {
                                            if (cc.Text == "Print" || cc.Text == "Allow Negative Stock" || cc.Text == "suspend" || cc.Text == "allowusercontrol")
                                            {

                                            }
                                            else
                                            {
                                                chi1 += child + "," + cc.Text;
                                                break;
                                            }


                                        }
                                    }
                                    else
                                    {

                                        for (int i = 0; i < a; i++)
                                        {

                                            if (cc.Text == "grp")
                                            {

                                            }
                                            else
                                            {
                                                chi1 += child + "," + cc.Text;
                                                break;
                                            }


                                        }
                                    }

                                }
                            }

                        }





                        // chkallnds();
                        sve = "";
                        processedInput = "";

                    }
                }
            }
            //lst_ristrict.Items.Clear();


        }



        private void deSelectAllCheckboxes()
        {

            foreach (Control c in pnl_rights.Controls)
            {
                if (c.GetType() == typeof(CheckBox))
                {
                    if (((CheckBox)c).Visible == true)
                    {
                        ((CheckBox)c).Checked = false;




                        currentlabel = ((CheckBox)c);
                        string cur = currentlabel.Name;
                        chi1 = "";
                        int cou = par.Count();
                        resitem = "";
                        List<String> output = new List<string>();
                        output.Add("Activity List:");
                        string[] sep = { "," };
                        String[] parent = par.Split(sep, StringSplitOptions.RemoveEmptyEntries);
                        int co = parent.Count();
                        //for (int k = 0; k < co; k++)
                        //{
                        string pnt = "";

                        pnt = tree_role.SelectedNode.FullPath;
                        string prnt = selnod.Split('\\').First();
                        if (prnt == "Master")
                        {

                            if (currentlabel.Checked == true)
                            {


                                string cname = cur;
                                var parts = cname.Split('_');
                                processedInput = string.Join("_", parts.Skip(1));
                                bool found = false;

                                chi = processedInput;
                                sve = child + "," + chi;
                                /*string rechk = sve;
                                string[] separators = { "," };
                                String[] strlist = sve.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                int a = strlist.Count();*/
                                numberOfNodes = tree_role.Nodes.Count;

                                // MessageBox.Show(par);

                                foreach (var item in lst_sve.Items)
                                {
                                    if (item.ToString().Equals(sve))
                                    {
                                        found = true;
                                        break;
                                    }
                                }
                                if (!found)
                                {

                                    lst_sve.Items.Add(sve);

                                    for (int i = 0; i < lst_sve.Items.Count; i++)
                                    {
                                        string lsstr = lst_sve.Items[i].ToString();
                                        string[] separators = { "," };
                                        String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                        int a = strlist.Count();
                                        for (int j = 0; j < a; j++)
                                        {
                                            if (strlist[0] == child)
                                            {
                                                if (strlist[j] == "view")
                                                {
                                                    chk_view.Checked = true;


                                                }
                                                else if (strlist[j] == "add")
                                                {
                                                    chk_add.Checked = true;
                                                }
                                                else if (strlist[j] == "edit")
                                                {
                                                    chk_edit.Checked = true;
                                                }
                                                else if (strlist[j] == "delete")
                                                {
                                                    chk_delete.Checked = true;

                                                }
                                                else if (strlist[j] == "addgrp")
                                                {
                                                    chk_addgrp.Checked = true;
                                                }
                                                else if (strlist[j] == "delgrp")
                                                {
                                                    chk_delgrp.Checked = true;
                                                }
                                                else if (strlist[j] == "move")
                                                {
                                                    chk_move.Checked = true;
                                                }


                                                if (strlist[0] != strlist[j])
                                                {
                                                    resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                                }
                                            }
                                        }
                                    }

                                }



                            }
                            else
                            {

                                string cname = cur;
                                var parts = cname.Split('_');
                                processedInput = string.Join("_", parts.Skip(1));
                                sve = child + "," + processedInput;

                                //chi1 += sve + ",";

                                lst_sve.Items.Remove(sve);


                                for (int i = 0; i < lst_sve.Items.Count; i++)
                                {
                                    string lsstr = lst_sve.Items[i].ToString();
                                    string[] separators = { "," };
                                    String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                    int a = strlist.Count();
                                    for (int j = 0; j < a; j++)
                                    {
                                        if (strlist[0] == child)
                                        {
                                            if (strlist[j] == "view")
                                            {
                                                chk_view.Checked = true;


                                            }
                                            else if (strlist[j] == "add")
                                            {
                                                chk_add.Checked = true;
                                            }
                                            else if (strlist[j] == "edit")
                                            {
                                                chk_edit.Checked = true;
                                            }
                                            else if (strlist[j] == "delete")
                                            {
                                                chk_delete.Checked = true;

                                            }
                                            else if (strlist[j] == "addgrp")
                                            {
                                                chk_addgrp.Checked = true;
                                            }
                                            else if (strlist[j] == "delgrp")
                                            {
                                                chk_delgrp.Checked = true;
                                            }
                                            else if (strlist[j] == "move")
                                            {
                                                chk_move.Checked = true;
                                            }

                                            if (strlist[0] != strlist[j])
                                            {
                                                resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                            }
                                        }
                                    }
                                }

                            }

                        }


                        else
                        {
                            if (currentlabel.Checked == true)
                            {


                                string cname = cur;
                                var parts = cname.Split('_');
                                processedInput = string.Join("_", parts.Skip(1));
                                bool found = false;

                                chi = processedInput;
                                sve = child + "," + chi;
                                /*string rechk = sve;
                                string[] separators = { "," };
                                String[] strlist = sve.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                int a = strlist.Count();
                                numberOfNodes = tree_role.Nodes.Count;*/

                                // MessageBox.Show(par);

                                foreach (var item in lst_sve.Items)
                                {
                                    if (item.ToString().Equals(sve))
                                    {
                                        found = true;
                                        break;
                                    }
                                }
                                if (!found)
                                {

                                    lst_sve.Items.Add(sve);

                                    for (int i = 0; i < lst_sve.Items.Count; i++)
                                    {
                                        string lsstr = lst_sve.Items[i].ToString();
                                        string[] separators = { "," };
                                        String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                        int a = strlist.Count();
                                        for (int j = 0; j < a; j++)
                                        {
                                            if (strlist[0] == child)
                                            {
                                                if (strlist[j] == "view")
                                                {
                                                    chk_view.Checked = true;


                                                }
                                                else if (strlist[j] == "add")
                                                {
                                                    chk_add.Checked = true;
                                                }
                                                else if (strlist[j] == "edit")
                                                {
                                                    chk_edit.Checked = true;
                                                }
                                                else if (strlist[j] == "delete")
                                                {
                                                    chk_delete.Checked = true;

                                                }

                                                else if (strlist[j] == "alownegativestock")
                                                {


                                                    chk_alownegativestock.Checked = true;
                                                }
                                                else if (strlist[j] == "print")
                                                {
                                                    chk_print.Checked = true;
                                                }
                                                else if (strlist[j] == "suspend")
                                                {
                                                    chk_suspend.Checked = true;
                                                }
                                                else if (strlist[j] == "allowusercontrol")
                                                {
                                                    chk_allowusercontrol.Checked = true;
                                                }

                                                if (strlist[0] != strlist[j])
                                                {
                                                    resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                                }
                                            }
                                        }
                                    }

                                }



                            }
                            else
                            {
                                string cname = cur;
                                var parts = cname.Split('_');
                                processedInput = string.Join("_", parts.Skip(1));
                                sve = child + "," + processedInput;

                                //chi1 += sve + ",";

                                lst_sve.Items.Remove(sve);


                                for (int i = 0; i < lst_sve.Items.Count; i++)
                                {
                                    string lsstr = lst_sve.Items[i].ToString();
                                    string[] separators = { "," };
                                    String[] strlist = lsstr.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                    int a = strlist.Count();
                                    for (int j = 0; j < a; j++)
                                    {
                                        if (strlist[0] == child)
                                        {
                                            if (strlist[j] == "view")
                                            {
                                                chk_view.Checked = true;


                                            }
                                            else if (strlist[j] == "add")
                                            {
                                                chk_add.Checked = true;
                                            }
                                            else if (strlist[j] == "edit")
                                            {
                                                chk_edit.Checked = true;
                                            }
                                            else if (strlist[j] == "delete")
                                            {
                                                chk_delete.Checked = true;

                                            }
                                            else if (strlist[j] == "alownegativestock")
                                            {
                                                chk_alownegativestock.Checked = true;
                                            }
                                            else if (strlist[j] == "print")
                                            {
                                                chk_print.Checked = true;
                                            }
                                            else if (strlist[j] == "suspend")
                                            {
                                                chk_suspend.Checked = true;
                                            }
                                            else if (strlist[j] == "allowusercontrol")
                                            {
                                                chk_allowusercontrol.Checked = true;
                                            }


                                            if (strlist[0] != strlist[j])
                                            {
                                                resitem += strlist[0].ToString() + "," + strlist[j].ToString() + ";";

                                            }
                                        }
                                    }
                                }

                            }
                        }

                        foreach (Control cc in pnl_rights.Controls)
                        {
                            if (cc.GetType() == typeof(CheckBox))
                            {
                                if (((CheckBox)cc).Checked == false)
                                {
                                    string rechkk = resitem;
                                    string[] separators = { "," };
                                    String[] strlist = rechkk.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                                    int a = strlist.Count();
                                    if (par == " Master")
                                    {
                                        for (int i = 0; i < a; i++)
                                        {
                                            if (cc.Text == "Print" || cc.Text == "Allow Negative Stock" || cc.Text == "suspend" || cc.Text == "allowusercontrol")
                                            {

                                            }
                                            else
                                            {
                                                chi1 += child + "," + cc.Text;
                                                break;
                                            }


                                        }
                                    }
                                    else
                                    {

                                        for (int i = 0; i < a; i++)
                                        {

                                            if (cc.Text == "grp")
                                            {

                                            }
                                            else
                                            {
                                                chi1 += child + "," + cc.Text;
                                                break;
                                            }


                                        }
                                    }

                                }
                            }

                        }





                        // chkallnds();
                        sve = "";
                        processedInput = "";

                    }
                }
            }
            //lst_ristrict.Items.Clear();


        }
          
     
    }
}
