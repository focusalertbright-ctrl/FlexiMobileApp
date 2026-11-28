

// Initial version Created By : Moosa
// Initial version Creattion Date :13/01/2024
// Last version Created By : Moosa
// Last version Creattion Date :
//************************Bug detail**********************
//Bug No                    Bug Detail





using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Text.RegularExpressions;


using System.Windows.Forms.DataVisualization.Charting;
using System.IO;

namespace Manishee
{
    public partial class frm_chart_settings : Form
    {
        int type = 0;
        String chart_types = "";

        public int chartrtnflg = 0;

        IChartSettings ichartsett = new ChartSettingClass();

        

        public frm_chart_settings(int typechk, String typechart)
        {
            InitializeComponent();

            type = typechk;

            chart_types = typechart;
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            String chttype = "";
            try
            {
                chttype = cmb_charttype.Text;
            }
            catch
            {
                chttype = "";
            }

            ichartsett.UpdateChartSettingsTable(type, chttype);

            chartrtnflg = 1;

            this.Close();
        }

        private void frm_chart_settings_Load(object sender, EventArgs e)
        {
            int flg = 0;

            foreach (int charttype in Enum.GetValues(typeof(SeriesChartType)))
            {
                String value = Enum.GetName(typeof(SeriesChartType), charttype);

                if ((value == "Bar") || (value == "Pie") || (value == "Line"))
                {
                    if (value == chart_types)
                    {
                        flg = 1;
                    }

                    cmb_charttype.Items.Add(value);
                }
                /*2026*/
                if ((value == "Funnel"))
                {
                    if (value == chart_types)
                    {
                        flg = 1;
                    }

                    cmb_charttype.Items.Add(value);
                }
                /*2026*/
            }

            if (flg == 1)
            {
                cmb_charttype.Text = chart_types;
            }
            else
            {
                cmb_charttype.Text = "";
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {

            chartrtnflg = 0;

            this.Close();
        }
    }
}
