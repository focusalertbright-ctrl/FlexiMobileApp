using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Configuration;

namespace Manishee
{
    public partial class frm_accountproperties : Form
    {
        List<fl_customerpropertyy> Custprop;
        IAccountMaster iaccmas = new AccountMasterClass();
        ICommonFunctions icomon = new CommonFunctionClass();
        public frm_accountproperties()
        {
            InitializeComponent();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();

           


        }

        private void LoadData()
        {
            try
            {

                String chkconnstr = "";

                int isexist = 0;

                String sortname = "";
                int inactive = 0;
                int chkmid = 0;
                List<fl_customerpropertyy> Setting;
                List<fl_customerheader> custmas;



                chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
                ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);
                //  String tab = from E in manisheedb.fl_customerproperties where E.fmasterid == 27 select E.fsortgroup;

                //  var result = from row in Setting.AsEnumerable() where row.fmasterid==27;

                Setting = manisheedb.fl_customerpropertyys.ToList();
                custmas = manisheedb.fl_customerheaders.ToList();
                int mid = 0;
                mid = int.Parse(txt_mid.Text);

                try
                {

                    chkmid = icomon.GetPropertyMasteridForMasterindex(int.Parse(txt_mid.Text), int.Parse(txt_masterindex.Text));
                }
                catch { }

                var cm = from cu in manisheedb.GetTable<fl_customerheader>()
                        where cu.fheaderid == mid
                        select new
                        {
                            cu.fheaderid,
                            cu.fstatus
                            

                        };

                foreach (var item in cm)
                {

                    inactive = item.fstatus;
                    if (inactive == 1)
                    {
                        sw_inactive.Value = false;
                    }

                    else if (inactive == 0)
                    {
                        sw_inactive.Value = true;
                    }
                }

                var q = from c in manisheedb.GetTable<fl_customerpropertyy>()
                        where c.fmasterid == chkmid
                        select new
                        {
                            c.fmasterid,
                            c.fsortgroup,
                            
                        };

                foreach (var item in q)
                {
                    sortname = item.fsortgroup;
                 //   chkmid = item.fmasterid;
                    
                    cmb_sort.Text = sortname;
                    
                   
                }
            }
            catch { }
        }

        private void SaveData()
        {
            try
            {

                String chkconnstr = "";

                int isexist = 0;

                String sortname = "";
                int chkmid = 0;
                int inactive = 0;
                int active = 0;
                
                List<fl_customerpropertyy> Setting;
                

                if (sw_inactive.Value == true)
                {
                    inactive = 1;
                    active = 0;
                }

                else { 
                inactive = 0;
                active = 1;
                }


                chkconnstr = ConfigurationManager.ConnectionStrings["companycon"].ConnectionString;
                ManisheeDataContext manisheedb = new ManisheeDataContext(chkconnstr);
                //  String tab = from E in manisheedb.fl_customerproperties where E.fmasterid == 27 select E.fsortgroup;

                //  var result = from row in Setting.AsEnumerable() where row.fmasterid==27;

                try
                {

                    chkmid = icomon.GetPropertyMasteridForMasterindex(int.Parse(txt_mid.Text), int.Parse(txt_masterindex.Text));
                }
                catch { }

                Setting = manisheedb.fl_customerpropertyys.ToList();
                
                int mid = 0;
                mid = int.Parse(txt_mid.Text);

                var q = from c in manisheedb.GetTable<fl_customerpropertyy>()
                        where c.fmasterid == chkmid
                        select new
                        {
                            c.fmasterid,
                            c.fsortgroup
                        };

                foreach (var item in q)
                {
                    sortname = item.fsortgroup;
                   // chkmid = item.fmasterid;

                }


                // string name = datatable.AsEnumerable().Where(row => Convert.ToInt32(row["Id"]) == Id).Select(row => row.Field<string>("name")).ToString();


                // And many more fields




                //List<fl_customerproperty> Setting;

                //Setting = manisheedb.fl_customerproperties.ToList();

                //sortname = Setting[27].fsortgroup;



                //  MessageBox.Show("" + sortname);



                //     fl_customerpropertyy obj = manisheedb.fl_customerpropertyys.SingleOrDefault(E => E.fmasterid == int.Parse(txt_mid.Text));


                String grpequalto = "";

                try
                {

                    grpequalto = icomon.GetGroupItemlistMasterUsingComma(mid.ToString(), frm_accountsearch.instance.master_viewchain);
                }
                catch { }

                //MessageBox .Show (grpequalto );


                try
                {
                    icomon.UpdateInactive(grpequalto, active,frm_accountsearch.instance.master_tableheader);
                }

                catch { }
               

                try
                {

                }
                catch { }

               



                try
                {
                    if (chkmid == 0)
                    {

                        fl_customerpropertyy obj = new fl_customerpropertyy();

                        obj.fmid = int.Parse(txt_mid.Text);

                        obj.fmasterindex = int.Parse(txt_masterindex.Text);

                        obj.fsortgroup = cmb_sort.Text;

                        obj.factive = inactive;

                        manisheedb.fl_customerpropertyys.InsertOnSubmit(obj);

                        manisheedb.SubmitChanges();

                        

                        this.Close();

                        return;

                    }

                    else if (chkmid >0)
                    {
                        fl_customerpropertyy obju = manisheedb.fl_customerpropertyys.SingleOrDefault(E => E.fmasterid == chkmid);
                        obju.fsortgroup = cmb_sort.Text;
                        obju.factive = inactive;
                        obju.fmid = int.Parse(txt_mid.Text);
                        obju.fmasterindex = int.Parse(txt_masterindex.Text);
                        manisheedb.SubmitChanges();
                        
                        this.Close();
                        return;
                        
                    }


                }
                catch (Exception E) { }

            }
            catch (Exception E) { }

            this.Close();
        }
        private void frm_accountproperties_Load(object sender, EventArgs e)
        {
            cmb_sort.SelectedIndex = 0;
            LoadData();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {

            SaveData();
            
        }

        private void pnl_heade_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnl_body_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
