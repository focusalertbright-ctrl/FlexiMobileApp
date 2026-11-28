using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml;

namespace Manishee
{
    interface IChartSettings
    {
        bool ChartLoad(Chart charts, ComboBox cmb, int finid);

        bool copytoclipboard(Chart cht);

        void FormPanelResize(Panel pnl1, int width, int height);


        bool SalPurChartLoad(Chart charts, ComboBox cmb, int finid);

        String GetVoucherStockValue(int type);


        bool UpdateChartSettingsTable(int type, String charttxt);


        bool LoadVoucherStatics(DataGridView dgv, String finid);

        // Query-only versions for the dashboard: they touch no controls, so they can run off the UI thread.
        DataTable GetVoucherStaticsData(String finid, String versioncontrol, int modules);

        DataTable GetRemenderData();

        void UpdateDataGridView(DataGridView dgv, DataTable dt);

        void UpdateDataGridView1(DataGridView dgv, DataTable dt);


        int GetUserDashBoardDetailsLogin(int mid);

        bool LoadRemender(DataGridView dgv);


        void UpdateDatagridviewSize(DataGridView dgv, int width, int height);


        void UpdateChartSize(Chart cht, int width, int height);


        void UpdatePanelLocationSettings(Panel pnlt_p_l_1, Panel pnlt_p_l2_2, Panel pnlb_l, Panel pnlb_l2);



        void UpdateComboboxText(ComboBox cmb, String text);


        bool UpdateRemainderFlag(int id);


        bool ClearColumns(int fmasterid, string fname, string fdescription, DateTime fremainderdate);


        //bool ChartLoad2026(Chart charts, ComboBox cmb, int finid, Panel panelchart, Graphics g, int vchindex);
        DataTable ChartLoad2026(int finid, int vchindex);

        void LoadDashboardChart2026(DataTable dt,ComboBox cmb,Panel panelChart);


        bool CopyPanelToClipboard(Panel panel);

    }

    class ChartSettingClass : IChartSettings
    {

        Connection connget = new Connection();
        public SqlConnection con;
        



        public bool ChartLoad(Chart charts, ComboBox cmb, int finid)
        {
            DataTable dt = new DataTable();


            try
            {
                String value = cmb.Text.Trim();

                String qry = @"select Month,TotalAmount from (select  DATENAME(MONTH,fdate) as Month,SUM(fscreenvalue16) as TotalAmount,MAX(fdate) as fdate from fl_data inner join fl_screenfooter on fl_data.fhid=fl_screenfooter.fscreenid where fvchindex=3000 and ffinid=" + finid + " and fsuspendflg in(0) and ffirstrowflag in(0,1) group by DATENAME(MONTH,fdate)) t order by fdate asc";


                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(qry, con);

                da.Fill(dt);

                

                if (dt.Rows.Count > 0)
                {

                    charts.Visible = true;

                    charts.Series.Clear();

                    charts.Series.Add("Invoice");


                    charts.Series[0].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), value);

                    /*2026 code*/
                    ChartArea area = charts.ChartAreas[0];
                    // Chart Background
                    charts.BackColor = Color.White;
                    area.BackColor = Color.White;


                    // Disable 3D
                    area.Area3DStyle.Enable3D = false;


                    // Axis Font
                    Font axisFont = new Font(
                        "Segoe UI",
                        9F,
                        FontStyle.Regular
                    );

                    area.AxisX.LabelStyle.Font = axisFont;
                    area.AxisY.LabelStyle.Font = axisFont;


                    // Axis Text Color
                    area.AxisX.LabelStyle.ForeColor = Color.FromArgb(75, 85, 99);
                    area.AxisY.LabelStyle.ForeColor = Color.FromArgb(75, 85, 99);


                    // Axis Title Font (if used)
                    area.AxisX.TitleFont = new Font(
                        "Segoe UI",
                        10F,
                        FontStyle.Bold
                    );

                    area.AxisY.TitleFont = new Font(
                        "Segoe UI",
                        10F,
                        FontStyle.Bold
                    );


                    // Grid Lines
                    area.AxisX.MajorGrid.Enabled = false;

                    area.AxisY.MajorGrid.Enabled = true;
                    area.AxisY.MajorGrid.LineColor = Color.FromArgb(229, 231, 235);
                    area.AxisY.MajorGrid.LineWidth = 1;
                    area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;


                    // Remove Axis Lines
                    area.AxisX.LineColor = Color.Transparent;
                    area.AxisY.LineColor = Color.Transparent;


                    // Remove Tick Marks
                    area.AxisX.MajorTickMark.Enabled = false;
                    area.AxisY.MajorTickMark.Enabled = false;


                    // Better spacing
                    area.AxisX.IsMarginVisible = true;


                    // Chart Border
                    charts.BorderlineWidth = 0;
                    charts.BorderlineColor = Color.Transparent;

                    charts.Series.Clear();

                    Series s = new Series("Invoice");

                    s.ChartType = (SeriesChartType)Enum.Parse(
                        typeof(SeriesChartType),
                        cmb.Text);

                    s.XValueMember = "Month";
                    s.YValueMembers = "TotalAmount";



                    // Legend
                    if (charts.Legends.Count > 0)
                    {
                        charts.Legends[0].BackColor = Color.White;

                        charts.Legends[0].Font =
                            new Font("Segoe UI", 9);

                        charts.Legends[0].ForeColor =
                            Color.FromArgb(55, 65, 81);

                        charts.Legends[0].Docking = Docking.Top;
                    }


                    // Series Style
                    foreach (Series ss in charts.Series)
                    {
                        ss.Font =
                            new Font("Segoe UI", 9);

                        ss.BorderWidth = 3;


                        // Modern blue
                        ss.Color =
                            Color.FromArgb(59, 130, 246);


                        // Line/Spline marker
                        if (ss.ChartType == SeriesChartType.Line ||
                            ss.ChartType == SeriesChartType.Spline)
                        {
                            ss.MarkerStyle = MarkerStyle.Circle;
                            ss.MarkerSize = 8;
                            ss.MarkerColor = Color.White;
                            ss.MarkerBorderColor = s.Color;
                            ss.MarkerBorderWidth = 2;
                        }


                        // Column / Bar
                        if (ss.ChartType == SeriesChartType.Column ||
                            ss.ChartType == SeriesChartType.Bar)
                        {
                            ss["PointWidth"] = "0.6";
                        }
                    }

                    charts.Series.Add(s);

                    charts.DataSource = dt;

                    charts.DataBind();

                    /*2026 code*/


                    /* 2026 before
                    charts.ChartAreas[0].Area3DStyle.Enable3D = true;

                    charts.ChartAreas[0].Area3DStyle.Inclination = 30;

                    charts.ChartAreas[0].Area3DStyle.IsClustered = true;


                    charts.ChartAreas[0].AxisX.LabelStyle.Interval = 1;

                    charts.DataSource = dt;

                    charts.Series[0].XValueMember = "Month";


                    charts.Series[0].YValueMembers = "TotalAmount";

                    charts.Legends[0].Enabled = true;   2026 before */
                }
                else
                {
                    

                    charts.Series.Clear();

                    charts.Series.Add("Invoice");

                    charts.Visible = false;

                    
                }

                
                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }




        public bool copytoclipboard(Chart cht)
        {
            try
            {

                using (MemoryStream ms = new MemoryStream())
                {
                    cht.SaveImage(ms, ChartImageFormat.Bmp);
                    Bitmap bm = new Bitmap(ms);
                    Clipboard.SetImage(bm);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }


        public void FormPanelResize(Panel pnl1, int width, int height)
        {
            try
            {
                //pnl1.Size = new Size(width, height);

                UpdatePanelSettings(pnl1, width, height);
            }
            catch
            {

            }
        }


        public bool SalPurChartLoad(Chart charts, ComboBox cmb, int finid)
        {
            DataTable dt = new DataTable();


            try
            {
                String value = cmb.Text.Trim();

                String qry = "";

                int flg = 0;

                if ((value == "Pie") || (value == "Pyramid"))
                {
                    qry = @"with cte as (select  case when fpostqty<0 then fdate else '' end as salMonth,case when fpostqty<0 then fscreenvalue16 else 0 end as TotalAmount,case when fpostqty>0 then fdate else '' end as PurMonth,case when fpostqty>0 then fscreenvalue16 else 0 end as PurTotalAmount from fl_data inner join fl_screenfooter on fl_data.fhid=fl_screenfooter.fscreenid where (fvchindex in(3000) or fvchindex in(1)) and ffinid in(" + finid + ") and fsuspendflg in(0) and ffirstrowflag in(0,1) ),cte2 as(select DateName(Month,salMonth) as salMonth,DATENAME(year,salMonth) as salyear,MONTH(salMonth) as salnmonth,sum(TotalAmount) as TotalAmount from cte where salMonth<>'' group by DateName(Month,salMonth),DATENAME(year,salMonth),MONTH(salMonth)),cte3 as(select DateName(Month,PurMonth) as PurMonth,DATENAME(year,PurMonth) as Puryear,MONTH(PurMonth) as PurNmonth,sum(PurTotalAmount) as PurTotalAmount from cte where PurMonth<>'' group by DateName(Month,PurMonth),DATENAME(year,PurMonth),MONTH(PurMonth)),cte4 as(Select ('Invoice '+salMonth) as salMonth,TotalAmount,salnmonth,salyear  from cte2  union All select ('Purchase '+PurMonth) as PurMonth,PurTotalAmount,PurNmonth,Puryear from cte3)select * from (select * from cte4) t order by t.salyear asc,t.salnmonth asc";
                }
                else
                {
                    qry = @"with cte as (select  case when fpostqty<0 then fdate else '' end as salMonth,case when fpostqty<0 then fscreenvalue16 else 0 end as TotalAmount,case when fpostqty>0 then fdate else '' end as PurMonth,case when fpostqty>0 then fscreenvalue16 else 0 end as PurTotalAmount from fl_data inner join fl_screenfooter on fl_data.fhid=fl_screenfooter.fscreenid where (fvchindex in(3000) or fvchindex in(1)) and ffinid in(" + finid + ") and fsuspendflg in(0) and ffirstrowflag in(0,1) ),cte2 as(select DateName(Month,salMonth) as salMonth,DATENAME(year,salMonth) as salyear,MONTH(salMonth) as salnmonth,sum(TotalAmount) as TotalAmount from cte where salMonth<>'' group by DateName(Month,salMonth),DATENAME(year,salMonth),MONTH(salMonth)),cte3 as(select DateName(Month,PurMonth) as PurMonth,DATENAME(year,PurMonth) as Puryear,MONTH(PurMonth) as PurNmonth,sum(PurTotalAmount) as PurTotalAmount from cte where PurMonth<>'' group by DateName(Month,PurMonth),DATENAME(year,PurMonth),MONTH(PurMonth)),cte4 as(select salMonth,TotalAmount,isnull(PurTotalAmount,0) as PurTotalAmount,salyear,salnmonth from cte2 left join cte3 on cte3.PurMonth=cte2.salMonth),cte5 as (select PurMonth as salMonth,isnull(TotalAmount,0) as TotalAmount,PurTotalAmount as PurTotalAmount,Puryear,PurNmonth from cte3 left join cte2 on cte3.PurMonth=cte2.salMonth where salMonth is null)select * from (select salMonth,TotalAmount,PurTotalAmount,salyear,salnmonth from cte4 where salMonth<>'' union all select salMonth,TotalAmount,PurTotalAmount,Puryear,PurNmonth from cte5) t order by t.salyear asc,t.salnmonth asc";

                    flg = 1;
                }
                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(qry, con);

                da.Fill(dt);

                

                if (dt.Rows.Count > 0)
                {


                    charts.Visible = true;

                    if (flg == 1)
                    {

                        charts.Series.Clear();

                        charts.Series.Add("Invoice");

                        charts.Series.Add("Purchase");

                        charts.Series[0].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), value);

                        charts.Series[1].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), value);
                    }
                    else
                    {
                        charts.Series.Clear();

                        charts.Series.Add("Invoice");

                        charts.Series[0].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), value);

                    }

                    charts.ChartAreas[0].Area3DStyle.Enable3D = true;

                    charts.ChartAreas[0].Area3DStyle.Inclination = 30;

                    charts.ChartAreas[0].Area3DStyle.IsClustered = true;

                    charts.DataSource = dt;

                    if (flg == 1)
                    {
                        charts.Series[0].XValueMember = "salMonth";

                        charts.Series[0].YValueMembers = "TotalAmount";

                        charts.Series[1].XValueMember = "salMonth";

                        charts.Series[1].YValueMembers = "PurTotalAmount";
                    }
                    else
                    {
                        charts.Series[0].XValueMember = "salMonth";

                        charts.Series[0].YValueMembers = "TotalAmount";

                        charts.Series[0].IsValueShownAsLabel = true;



                    }


                    charts.ChartAreas[0].AxisX.LabelStyle.Interval = 1;



                    charts.Legends[0].Enabled = true;
                }
                else
                {
                    charts.Visible = false;
                }

                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }


        public String GetVoucherStockValue(int type)
        {



            try
            {
                con = connget.Getcompanyconnection();

                String query = "";

                query = @"select fcharttype from fl_chartsettings where ftype=" + type + "";


                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        String result = reader.GetString(0);

                        con.Close();



                        return result;

                    }

                    else
                    {
                        con.Close();

                        return "";
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();

                return "";
            }

        }


        public bool UpdateChartSettingsTable(int type, String charttxt)
        {

            String sqlqry = "";


            try
            {
                con = connget.Getcompanyconnection();


                sqlqry = @"update fl_chartsettings set fcharttype='" + charttxt + "' where ftype=" + type + "";


                SqlCommand cmd = new SqlCommand(sqlqry, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;


            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }
        }


        public bool LoadVoucherStatics(DataGridView dgv, String finid)
        {
            DataTable dt = GetVoucherStaticsData(finid, frm_main.instance.lbl_versioncontrol.Text, frm_main.instance.modulesw);

            if (dt == null)
            {
                return false;
            }

            UpdateDataGridView(dgv, dt);

            return true;
        }

        public DataTable GetVoucherStaticsData(String finid, String versioncontrol, int modules)
        {
            DataTable dt = new DataTable();

            String subqry = "";
            String qry = "";
            if (modules > 0)
            {

                if (versioncontrol == "1.1")
                {
                    String qryext = " and  ((t.vtype between 3000 and 3100) or (t.vtype between 1 and 100) or (t.vtype between 101 and 200) or (t.vtype between 201 and 300) or (t.vtype between 301 and 400) or (t.vtype between 1001 and 1100) or (t.vtype between 3101 and 3200) or (t.vtype between 3401 and 3500) or (t.vtype between 701 and 800) or (t.vtype between 3701 and 3800) or (t.vtype between 3801 and 3900) or (t.vtype between 3201 and 3300))";

                    if (modules == 1)
                    {
                        subqry = "inner join fl_vouchertypes on t.vtype=fl_vouchertypes.fvouchertype where fl_vouchertypes.fmenupostion in(1) "+ qryext + "";
                    }
                    else if (modules == 2)
                    {
                        subqry = "inner join fl_vouchertypes on t.vtype=fl_vouchertypes.fvouchertype where fl_vouchertypes.fmenupostion in(1,2) "+ qryext + "";
                    }

                }

                qry = @"with cte as (select fvouchername,(select COUNT(*) from fl_data where fl_data.fvchindex in(fl_vouchertypes.fvouchertype) and fl_data.fsuspendflg in(0) and fl_data.ffirstrowflag in(0) and fl_data.ffinid in(" + finid + ")) as ApprovedCount,(select COUNT(*) from fl_data where fl_data.fvchindex in(fl_vouchertypes.fvouchertype) and fl_data.fsuspendflg in(1) and fl_data.ffirstrowflag in(0) and fl_data.ffinid in(" + finid + ")) as SuspendedCount,fvouchertype from fl_vouchertypes) select ROW_NUMBER() over(order by vtype) as Sno,isnull((select fTitle from fl_salesinvoicetransactionsettings where fvoucherindex=t.vtype),'') as Name,App_cnt,Sus_cnt,Totalcnt from (select fvouchername as Name,ApprovedCount as App_cnt,SuspendedCount as Sus_cnt,(ApprovedCount+SuspendedCount) as Totalcnt,fvouchertype as vtype from cte)t " + subqry + " order by t.vtype asc";

            }
            try
            {

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(qry, con);

                da.SelectCommand.CommandTimeout = 30;

                da.Fill(dt);

                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                if (con != null) con.Close();

                return null;

            }

        }


        public int GetUserDashBoardDetailsLogin(int mid)
        {
            try
            {
                con = connget.Getcompanyconnection();

                String query = "";

                query = @"select fdashboard from fl_userdashboard where fuserid=" + mid + "";


                SqlCommand command = new SqlCommand(query, con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int dhboaedresult = reader.GetInt32(0);

                        
                        con.Close();



                        return dhboaedresult;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }

            }
            catch (Exception E)
            {



                con.Close();

                return 0;

            }
        }



        public bool LoadRemender(DataGridView dgv)
        {
            DataTable dt = GetRemenderData();

            if (dt == null)
            {
                return false;
            }

            UpdateDataGridView1(dgv, dt);

            return true;
        }

        public DataTable GetRemenderData()
        {

            try
            {

                DataTable dt = new DataTable();

                DateTime dy = DateTime.Now;

                String date = dy.Date.ToString("yyyy-MM-dd");


                //String qry = @"Declare @fdate date='" + date + "';Declare @t table(mid int,fremdate date);Declare @t1 table(diff int,mid int);insert into @t(mid,fremdate)select fmasterid,fremainderdate from fl_remainder;insert into @t1(diff,mid)select DATEDIFF(day,@fdate,fremdate) as diff,mid from @t;select fl_remainder.fmasterid as id,ROW_NUMBER() over(order by fl_remainder.fremainderdate ASC,fl_remainder.fname)as SNo,fl_remainder.fname as fname,fl_remainder.fdescription as fdescription,convert(varchar(max),fl_remainder.fremainderdate,103) as fremainderdate,fperiodicdays,fperiodicbefore,flastdate from fl_remainder inner join @t1 t on t.mid=fl_remainder.fmasterid where t.diff<=fl_remainder.fperiodicbefore";

                String qry = "Declare @fdate date='" + date + "'; WITH CTE AS ( SELECT fmasterid, DATEDIFF(day, @fdate, fremainderdate) AS diff FROM fl_remainder) SELECT fl_remainder.fmasterid AS id, ROW_NUMBER() OVER (ORDER BY fl_remainder.fremainderdate ASC, fl_remainder.fname) AS SNo, fl_remainder.fname AS fname, fl_remainder.fdescription AS fdescription, CONVERT(varchar(max), fl_remainder.fremainderdate, 103) AS fremainderdate, fl_remainder.fperiodicdays, fl_remainder.fperiodicbefore, fl_remainder.flastdate FROM fl_remainder INNER JOIN CTE ON CTE.fmasterid = fl_remainder.fmasterid WHERE CTE.diff <= fl_remainder.fperiodicbefore";

                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(qry, con);

                da.SelectCommand.CommandTimeout = 30;

                da.Fill(dt);

                con.Close();

                return dt;

            }

            catch (Exception E)
            {
                if (con != null) con.Close();

                return null;

            }

        }



        public bool ControlInvokeRequired(Control c, Action a)
        {
            if (c.InvokeRequired) c.Invoke(new MethodInvoker(delegate { a(); }));
            else return false;

            return true;
        }


        /*public void UpdateDataGridView(DataGridView dgv, DataTable dt)
        {
            //Check if invoke requied if so return - as i will be recalled in correct thread
            if (ControlInvokeRequired(dgv, () => UpdateDataGridView(dgv, dt))) return;
            dgv.DataSource = dt;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

                //col.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                //col.DefaultCellStyle.BackColor = Color.White;
                //col.DefaultCellStyle.ForeColor = Color.Black;

            }
        }*/

        public void UpdateDataGridView(DataGridView dgv, DataTable dt)
        {
            try
            {
                if (dgv == null ||
                    dgv.IsDisposed ||
                    dgv.Disposing)
                {
                    return;
                }

                if (dt == null)
                {
                    return;
                }

                // -----------------------------------------
                // Move to UI thread if required
                // -----------------------------------------
                if (dgv.InvokeRequired)
                {
                    dgv.BeginInvoke(new Action(() =>
                    {
                        UpdateDataGridView(dgv, dt);
                    }));

                    return;
                }

                // -----------------------------------------
                // UI THREAD
                // -----------------------------------------

                dgv.SuspendLayout();

                try
                {
                    dgv.DataSource = dt;


                    // -----------------------------------------
                    // Default DataGridView Style
                    // -----------------------------------------

                    dgv.DefaultCellStyle.Font =
                        new Font(
                            "Segoe UI",
                            9,
                            FontStyle.Regular);

                    dgv.DefaultCellStyle.BackColor =
                        Color.White;

                    dgv.DefaultCellStyle.ForeColor =
                        Color.Black;


                    // Selected row style
                    dgv.DefaultCellStyle.SelectionBackColor =
                        Color.LightBlue;

                    dgv.DefaultCellStyle.SelectionForeColor =
                        Color.Black;


                    // -----------------------------------------
                    // Column Style
                    // -----------------------------------------

                    foreach (DataGridViewColumn col
                             in dgv.Columns)
                    {
                        // Disable sorting
                        col.SortMode =
                            DataGridViewColumnSortMode.NotSortable;


                        // Font
                        col.DefaultCellStyle.Font =
                            new Font(
                                "Segoe UI",
                                9,
                                FontStyle.Regular);


                        // Background
                        col.DefaultCellStyle.BackColor =
                            Color.White;


                        // Text color
                        col.DefaultCellStyle.ForeColor =
                            Color.Black;
                    }


                    // -----------------------------------------
                    // SNo
                    // -----------------------------------------

                    if (dgv.Columns.Contains("Sno"))
                    {
                        dgv.Columns["Sno"].Width = 50;

                        dgv.Columns["Sno"].HeaderText = "SNo";

                        dgv.Columns["Sno"]
                            .DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleCenter;
                    }


                    // -----------------------------------------
                    // Name
                    // -----------------------------------------

                    if (dgv.Columns.Contains("Name"))
                    {
                        dgv.Columns["Name"].Width = 150;

                        dgv.Columns["Name"].HeaderText =
                            "Voucher Type";

                        dgv.Columns["Name"]
                            .DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleLeft;
                    }


                    // -----------------------------------------
                    // Approved Count
                    // -----------------------------------------

                    if (dgv.Columns.Contains("App_cnt"))
                    {
                        dgv.Columns["App_cnt"].HeaderText =
                            "Approved " +
                            Environment.NewLine +
                            "Count";

                        dgv.Columns["App_cnt"]
                            .DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleCenter;

                        dgv.Columns["App_cnt"]
                            .DefaultCellStyle.ForeColor =
                            Color.Black;

                        dgv.Columns["App_cnt"]
                            .DefaultCellStyle.BackColor =
                            Color.White;
                    }


                    // -----------------------------------------
                    // Suspended Count
                    // -----------------------------------------

                    if (dgv.Columns.Contains("Sus_cnt"))
                    {
                        dgv.Columns["Sus_cnt"].HeaderText =
                            "Suspended " +
                            Environment.NewLine +
                            "Count";

                        dgv.Columns["Sus_cnt"]
                            .DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleCenter;

                        dgv.Columns["Sus_cnt"]
                            .DefaultCellStyle.ForeColor =
                            Color.Black;

                        dgv.Columns["Sus_cnt"]
                            .DefaultCellStyle.BackColor =
                            Color.White;
                    }


                    // -----------------------------------------
                    // Total Count
                    // -----------------------------------------

                    if (dgv.Columns.Contains("Totalcnt"))
                    {
                        dgv.Columns["Totalcnt"].HeaderText =
                            "Total " +
                            Environment.NewLine +
                            "Count";

                        dgv.Columns["Totalcnt"]
                            .DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleCenter;

                        dgv.Columns["Totalcnt"]
                            .DefaultCellStyle.ForeColor =
                            Color.Black;

                        dgv.Columns["Totalcnt"]
                            .DefaultCellStyle.BackColor =
                            Color.White;
                    }
                }
                finally
                {
                    dgv.ResumeLayout();
                }
            }
            catch (Exception ex)
            {
                
            }
        }




        public void UpdatePanelSettings(Panel pnl, int width, int height)
        {
            //Check if invoke requied if so return - as i will be recalled in correct thread
            if (ControlInvokeRequired(pnl, () => UpdatePanelSettings(pnl, width, height))) return;
            pnl.Size = new Size(width, height);
        }


        public void UpdateDatagridviewSize(DataGridView dgv, int width, int height)
        {
            //Check if invoke requied if so return - as i will be recalled in correct thread
            if (ControlInvokeRequired(dgv, () => UpdateDatagridviewSize(dgv, width, height))) return;

            dgv.Size = new System.Drawing.Size(width, height);

        }

        public void UpdateChartSize(Chart cht, int width, int height)
        {
            //Check if invoke requied if so return - as i will be recalled in correct thread
            if (ControlInvokeRequired(cht, () => UpdateChartSize(cht, width, height))) return;

            cht.Size = new System.Drawing.Size(width, height);

        }

        public void UpdatePanelLocationSettings(Panel pnlt_p_l_1, Panel pnlt_p_l2_2, Panel pnlb_l, Panel pnlb_l2)
        {
            //Check if invoke requied if so return - as i will be recalled in correct thread
            if (ControlInvokeRequired(pnlb_l, () => UpdatePanelLocationSettings(pnlt_p_l_1, pnlt_p_l2_2, pnlb_l, pnlb_l2))) return;
            pnlb_l.Location = new Point(pnlt_p_l_1.Location.X, pnlt_p_l_1.Height);

            if (ControlInvokeRequired(pnlt_p_l2_2, () => UpdatePanelLocationSettings(pnlt_p_l_1, pnlt_p_l2_2, pnlb_l, pnlb_l2))) return;
            pnlt_p_l2_2.Location = new Point(pnlt_p_l_1.Width, pnlt_p_l_1.Location.Y);

            if (ControlInvokeRequired(pnlb_l2, () => UpdatePanelLocationSettings(pnlt_p_l_1, pnlt_p_l2_2, pnlb_l, pnlb_l2))) return;
            pnlb_l2.Location = new Point(pnlt_p_l2_2.Location.X, pnlt_p_l2_2.Height);
        }


        public void UpdateComboboxText(ComboBox cmb, String text)
        {
            //Check if invoke requied if so return - as i will be recalled in correct thread
            if (ControlInvokeRequired(cmb, () => UpdateComboboxText(cmb, text))) return;

            cmb.Text = text;

            cmb.Visible = false;

        }


        /*public void UpdateDataGridView1(DataGridView dgv, DataTable dt)
        {
            try
            {

                //Check if invoke requied if so return - as i will be recalled in correct thread
                if (ControlInvokeRequired(dgv, () => UpdateDataGridView1(dgv, dt))) return;

                dgv.Columns.Clear();
                dgv.DataSource = dt;

                DataGridViewButtonColumn ButtonColumn = new DataGridViewButtonColumn();
                ButtonColumn.Name = "Button_column";
                ButtonColumn.Text = "Clear";
                ButtonColumn.HeaderText = "Clear";
                
                ButtonColumn.FlatStyle = FlatStyle.Popup;
                ButtonColumn.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                ButtonColumn.DefaultCellStyle.BackColor = Color.White;
                ButtonColumn.DefaultCellStyle.ForeColor = Color.Black;
                ButtonColumn.UseColumnTextForButtonValue = true;

                if (dt.Columns.Count > 0)
                {
                    dgv.Columns.Insert(dt.Columns.Count, ButtonColumn);
                }

                try
                {
                    dgv.Columns["SNo"].Width = 50;

                }
                catch
                {

                }

                try
                {

                    dgv.Columns["id"].Visible = false;
                }
                catch
                {

                }

                try
                {

                    dgv.Columns["fperiodicbefore"].Visible = false;
                }
                catch
                {

                }

                try
                {

                    dgv.Columns["fperiodicdays"].Visible = false;
                }
                catch
                {

                }

                try
                {

                    dgv.Columns["flastdate"].Visible = false;
                }
                catch
                {

                }

                try
                {

                    dgv.Columns["fname"].HeaderText = "Reminder Name";
                }
                catch
                {

                }

                try
                {

                    dgv.Columns["fdescription"].HeaderText = "Description";
                }
                catch
                {

                }

                try
                {

                    dgv.Columns["fremainderdate"].HeaderText = "Reminder Date";
                }
                catch
                {

                }

                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;

                    //col.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                    //col.DefaultCellStyle.BackColor = Color.White;
                    //col.DefaultCellStyle.ForeColor = Color.Black;

                }
            }
            catch
            {

            }
        }*/

        public void UpdateDataGridView1(DataGridView dgv, DataTable dt)
        {
            try
            {
                if (dgv == null || dgv.IsDisposed || dgv.Disposing)
                    return;

                if (dt == null)
                    return;


                // -------------------------------------------------------
                // If called from background thread, asynchronously
                // send the update to UI thread.
                // -------------------------------------------------------

                if (dgv.InvokeRequired)
                {
                    dgv.BeginInvoke(new Action(() =>
                    {
                        UpdateDataGridView1(dgv, dt);
                    }));

                    return;
                }


                // -------------------------------------------------------
                // UI THREAD
                // -------------------------------------------------------

                dgv.SuspendLayout();

                try
                {
                    // Prevent unnecessary redraw while changing grid
                    dgv.Visible = false;


                    // ---------------------------------------------------
                    // Bind data
                    // ---------------------------------------------------

                    dgv.DataSource = null;

                    dgv.Columns.Clear();

                    dgv.DataSource = dt;


                    // ---------------------------------------------------
                    // Clear button
                    // ---------------------------------------------------

                    DataGridViewButtonColumn buttonColumn =
                        new DataGridViewButtonColumn();

                    buttonColumn.Name = "Button_column";
                    buttonColumn.Text = "Clear";
                    buttonColumn.HeaderText = "Clear";

                    buttonColumn.FlatStyle =
                        FlatStyle.Popup;

                    buttonColumn.DefaultCellStyle.Font =
                        new Font(
                            "Segoe UI",
                            9,
                            FontStyle.Regular);

                    buttonColumn.DefaultCellStyle.BackColor =
                        Color.White;

                    buttonColumn.DefaultCellStyle.ForeColor =
                        Color.Black;

                    buttonColumn.UseColumnTextForButtonValue =
                        true;


                    // ---------------------------------------------------
                    // Insert button column
                    // ---------------------------------------------------

                    if (dt.Columns.Count > 0)
                    {
                        dgv.Columns.Insert(
                            dt.Columns.Count,
                            buttonColumn);
                    }


                    // ---------------------------------------------------
                    // SNo
                    // ---------------------------------------------------

                    if (dgv.Columns.Contains("SNo"))
                    {
                        dgv.Columns["SNo"].Width = 50;
                    }


                    // ---------------------------------------------------
                    // Hide columns
                    // ---------------------------------------------------

                    HideColumn(dgv, "id");
                    HideColumn(dgv, "fperiodicbefore");
                    HideColumn(dgv, "fperiodicdays");
                    HideColumn(dgv, "flastdate");


                    // ---------------------------------------------------
                    // Header names
                    // ---------------------------------------------------

                    if (dgv.Columns.Contains("fname"))
                    {
                        dgv.Columns["fname"].HeaderText =
                            "Reminder Name";
                    }

                    if (dgv.Columns.Contains("fdescription"))
                    {
                        dgv.Columns["fdescription"].HeaderText =
                            "Description";
                    }

                    if (dgv.Columns.Contains("fremainderdate"))
                    {
                        dgv.Columns["fremainderdate"].HeaderText =
                            "Reminder Date";
                    }


                    // ---------------------------------------------------
                    // Disable sorting
                    // ---------------------------------------------------

                    foreach (DataGridViewColumn col
                             in dgv.Columns)
                    {
                        col.SortMode =
                            DataGridViewColumnSortMode.NotSortable;
                    }
                }
                finally
                {
                    dgv.Visible = true;
                    dgv.ResumeLayout();
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        private void HideColumn(
    DataGridView dgv,
    string columnName)
        {
            try
            {
                if (dgv.Columns.Contains(columnName))
                {
                    dgv.Columns[columnName].Visible = false;
                }
            }
            catch
            {
            }
        }




        public bool UpdateRemainderFlag(int id)
        {
            String query = "";



            query = @"Update fl_remainder set fflags=0 where fmasterid=" + id + "";


            try
            {

                con = connget.Getcompanyconnection();

                SqlCommand cmd = new SqlCommand(query, con);


                cmd.ExecuteNonQuery();


                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }

        }



        public bool ClearColumns(int fmasterid, string fname, string fdescription, DateTime fremainderdate)
        {

            try
            {
                string formattedReminderDate = fremainderdate.ToString("yyyy-MM-dd");

                using (SqlConnection con = connget.Getcompanyconnection())
                {
                    string updateQuery = "UPDATE fl_remainder SET fname=@fname, fdescription=@fdescription, fremainderdate=@fremainderdate WHERE fmasterid=@fmasterid";

                    //MessageBox.Show(updateQuery);

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                        cmd.Parameters.AddWithValue("@fname", fname);
                        cmd.Parameters.AddWithValue("@fdescription", fdescription);
                        cmd.Parameters.AddWithValue("@fremainderdate", fremainderdate);
                        //cmd.Parameters.AddWithValue("@fperiodicdays", fperiodicdays); 


                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception: " + ex.Message);
                return false;
            }
        }


        /* 2026 */
        /*private void DrawFunnelBar(Graphics g,int x,double value,double maxValue,string month,Panel panelChart)
        {
            int chartBottom = panelChart.Height - 50;//60
            int maxHeight = panelChart.Height - 120;

            //int height = (int)(value / maxValue * maxHeight);

            int height = (int)(Math.Log10(value + 1) / Math.Log10(maxValue + 1) * maxHeight);

            int top = chartBottom - height;

            int topWidth = 30;//60
            int neckWidth = 10;//24
            int neckHeight = 30;

            Point[] funnel =
            {
                new Point(x, top),
                new Point(x + topWidth, top),
                new Point(x + (topWidth + neckWidth)/2, chartBottom-neckHeight),
                new Point(x + (topWidth - neckWidth)/2, chartBottom-neckHeight)
            };

            using (LinearGradientBrush br =
                new LinearGradientBrush(
                    new Point(x, top),
                    new Point(x, chartBottom),
                    Color.Red,
                    Color.DarkRed))
            {
                g.FillPolygon(br, funnel);

                g.FillRectangle(br,
                    x + (topWidth - neckWidth) / 2,
                    chartBottom - neckHeight,
                    neckWidth,
                    neckHeight);
            }

            using (Pen pen = new Pen(Color.DarkRed, 2))
            {
                g.DrawPolygon(pen, funnel);

                g.DrawRectangle(pen,
                    x + (topWidth - neckWidth) / 2,
                    chartBottom - neckHeight,
                    neckWidth,
                    neckHeight);
            }

            using (Font f = new Font("Segoe UI", 8))
            {
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;

                string shortMonth = month.Length >= 3 ? month.Substring(0, 3) : month;

                // Value
                g.DrawString(
                    value.ToString("N0"),
                    f,
                    Brushes.Black,
                    x + topWidth / 2,
                    top - 20,
                    sf);

                // Month
                g.DrawString(
                    shortMonth,
                    f,
                    Brushes.Black,
                    x + topWidth / 2,
                    chartBottom + 5,
                    sf);
            }
        }*/

        /* private void DrawFunnelBar(
     Graphics g,
     int x,
     double value,
     double maxValue,
     string month,
     Panel panelChart)
         {
             try
             {
                 if (g == null ||
                     panelChart == null)
                 {
                     return;
                 }


                 if (maxValue <= 0)
                     return;


                 if (value < 0)
                     value = 0;


                 int chartBottom =
                     panelChart.Height - 50;


                 int maxHeight =
                     panelChart.Height - 120;


                 if (maxHeight <= 0)
                     return;


                 // -----------------------------------------
                 // Calculate funnel height
                 // -----------------------------------------

                 double denominator =
                     Math.Log10(
                         maxValue + 1);


                 if (denominator <= 0)
                     return;


                 double ratio =
                     Math.Log10(value + 1) /
                     denominator;


                 if (ratio < 0)
                     ratio = 0;


                 if (ratio > 1)
                     ratio = 1;


                 int height =
                     (int)(
                         ratio *
                         maxHeight);


                 int top =
                     chartBottom -
                     height;


                 // -----------------------------------------
                 // Funnel dimensions
                 // -----------------------------------------

                 int topWidth = 30;

                 int neckWidth = 10;

                 int neckHeight = 30;


                 int neckTop =
                     chartBottom -
                     neckHeight;


                 Point[] funnel =
                 {
             new Point(
                 x,
                 top),

             new Point(
                 x + topWidth,
                 top),

             new Point(
                 x + (topWidth + neckWidth) / 2,
                 neckTop),

             new Point(
                 x + (topWidth - neckWidth) / 2,
                 neckTop)
         };


                 // -----------------------------------------
                 // Gradient
                 // -----------------------------------------

                 using (LinearGradientBrush brush =
                        new LinearGradientBrush(
                            new Point(x, top),
                            new Point(x, chartBottom),
                            Color.Red,
                            Color.DarkRed))
                 {
                     g.FillPolygon(
                         brush,
                         funnel);


                     g.FillRectangle(
                         brush,
                         x +
                         (topWidth - neckWidth) / 2,
                         neckTop,
                         neckWidth,
                         neckHeight);
                 }


                 // -----------------------------------------
                 // Border
                 // -----------------------------------------

                 using (Pen pen =
                        new Pen(
                            Color.DarkRed,
                            2))
                 {
                     g.DrawPolygon(
                         pen,
                         funnel);


                     g.DrawRectangle(
                         pen,
                         x +
                         (topWidth - neckWidth) / 2,
                         neckTop,
                         neckWidth,
                         neckHeight);
                 }


                 // -----------------------------------------
                 // Month
                 // -----------------------------------------

                 string shortMonth =
                     month ?? "";


                 if (shortMonth.Length > 3)
                 {
                     shortMonth =
                         shortMonth.Substring(0, 3);
                 }


                 // -----------------------------------------
                 // Text
                 // -----------------------------------------

                 using (Font font =
                        new Font(
                            "Segoe UI",
                            8,
                            FontStyle.Regular))
                 using (StringFormat sf =
                        new StringFormat())
                 {
                     sf.Alignment =
                         StringAlignment.Center;


                     // Amount
                     g.DrawString(
                         value.ToString("N0"),
                         font,
                         Brushes.Black,
                         x + topWidth / 2,
                         top - 20,
                         sf);


                     // Month
                     g.DrawString(
                         shortMonth,
                         font,
                         Brushes.Black,
                         x + topWidth / 2,
                         chartBottom + 5,
                         sf);
                 }
             }
             catch (Exception ex)
             {

             }
         }*/


        private void DrawFunnelBar(
    Graphics g,
    int x,
    double value,
    double maxValue,
    string month,
    Panel panelChart,
    int funnelWidth)
        {
            try
            {
                if (g == null ||
                    panelChart == null ||
                    maxValue <= 0 ||
                    funnelWidth <= 0)
                {
                    return;
                }


                // -----------------------------------------
                // Graphics quality
                // -----------------------------------------

                g.SmoothingMode =
                    System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                g.TextRenderingHint =
                    System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;


                // -----------------------------------------
                // Panel size
                // -----------------------------------------

                int width =
                    panelChart.ClientSize.Width;

                int height =
                    panelChart.ClientSize.Height;

                if (width <= 0 || height <= 0)
                    return;


                // -----------------------------------------
                // Responsive margins
                // -----------------------------------------

                int topMargin =
                    Math.Max(
                        20,
                        Math.Min(
                            40,
                            height / 15));


                int bottomMargin =
                    Math.Max(
                        30,
                        Math.Min(
                            55,
                            height / 10));


                // -----------------------------------------
                // Chart area
                // -----------------------------------------

                int chartBottom =
                    height - bottomMargin;


                int maxHeight =
                    chartBottom - topMargin;


                if (maxHeight <= 10)
                    return;


                // -----------------------------------------
                // Value
                // -----------------------------------------

                if (value < 0)
                    value = 0;


                // -----------------------------------------
                // Calculate height
                // -----------------------------------------

                double denominator =
                    Math.Log10(maxValue + 1);

                if (denominator <= 0)
                    return;


                double ratio =
                    Math.Log10(value + 1) /
                    denominator;


                ratio =
                    Math.Max(
                        0,
                        Math.Min(
                            1,
                            ratio));


                int funnelHeight =
                    (int)(ratio * maxHeight);


                if (value > 0)
                {
                    funnelHeight =
                        Math.Max(
                            5,
                            funnelHeight);
                }


                int top =
                    chartBottom -
                    funnelHeight;


                if (top < topMargin)
                    top = topMargin;


                // -----------------------------------------
                // Funnel dimensions
                // -----------------------------------------

                int topWidth =
                    funnelWidth;


                int neckWidth =
                    Math.Max(
                        5,
                        topWidth / 3);


                int neckHeight =
                    Math.Min(
                        30,
                        Math.Max(
                            10,
                            topWidth));


                // Prevent neck from exceeding height
                if (funnelHeight > 0 &&
                    neckHeight > funnelHeight)
                {
                    neckHeight =
                        Math.Max(
                            5,
                            funnelHeight / 2);
                }


                int neckTop =
                    chartBottom - neckHeight;


                // -----------------------------------------
                // Center
                // -----------------------------------------

                int centerX =
                    x + topWidth / 2;


                int neckLeft =
                    centerX - neckWidth / 2;


                // -----------------------------------------
                // Funnel polygon
                // -----------------------------------------

                Point[] funnel =
                {
            new Point(
                x,
                top),

            new Point(
                x + topWidth,
                top),

            new Point(
                centerX + neckWidth / 2,
                neckTop),

            new Point(
                centerX - neckWidth / 2,
                neckTop)
        };


                // -----------------------------------------
                // Gradient
                // -----------------------------------------

                using (LinearGradientBrush brush =
                       new LinearGradientBrush(
                           new Point(
                               centerX,
                               top),

                           new Point(
                               centerX,
                               chartBottom),

                           Color.Red,
                           Color.DarkRed))
                {
                    g.FillPolygon(
                        brush,
                        funnel);


                    if (neckHeight > 0)
                    {
                        g.FillRectangle(
                            brush,
                            neckLeft,
                            neckTop,
                            neckWidth,
                            neckHeight);
                    }
                }


                // -----------------------------------------
                // Border
                // -----------------------------------------

                using (Pen pen =
                       new Pen(
                           Color.DarkRed,
                           1.5f))
                {
                    g.DrawPolygon(
                        pen,
                        funnel);


                    if (neckHeight > 0)
                    {
                        g.DrawRectangle(
                            pen,
                            neckLeft,
                            neckTop,
                            neckWidth,
                            neckHeight);
                    }
                }


                // -----------------------------------------
                // Month
                // -----------------------------------------

                string shortMonth =
                    month ?? "";


                if (shortMonth.Length > 3)
                {
                    shortMonth =
                        shortMonth.Substring(
                            0,
                            3);
                }


                // -----------------------------------------
                // Responsive font
                // -----------------------------------------

                float fontSize =
                    Math.Max(
                        7f,
                        Math.Min(
                            10f,
                            funnelWidth / 4f));


                using (Font font =
                       new Font(
                           "Segoe UI",
                           fontSize,
                           FontStyle.Regular))
                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;


                    // -------------------------------------
                    // Amount
                    // -------------------------------------

                    Rectangle amountRect =
                        new Rectangle(
                            x - 15,
                            Math.Max(
                                0,
                                top - 22),
                            topWidth + 30,
                            20);


                    g.DrawString(
                        value.ToString("N0"),
                        font,
                        Brushes.Black,
                        amountRect,
                        sf);


                    // -------------------------------------
                    // Month
                    // -------------------------------------

                    Rectangle monthRect =
                        new Rectangle(
                            x - 15,
                            chartBottom + 2,
                            topWidth + 30,
                            20);


                    g.DrawString(
                        shortMonth,
                        font,
                        Brushes.Black,
                        monthRect,
                        sf);
                }
            }
            catch (Exception ex)
            {
                // Log exception if required
            }
        }





        /*private void DrawBarChart(Graphics g, int x, double value, double maxValue, string month, Panel panelChart)
        {
            if (maxValue <= 0)
                return;

            int topMargin = 20;
            int bottomMargin = 30;//50

            int chartHeight = panelChart.Height - topMargin - bottomMargin;
            int chartBottom = panelChart.Height - bottomMargin;

            int barWidth = 40;

            // Calculate bar height
            int barHeight = (int)((value / maxValue) * chartHeight);

            if (barHeight == 0 && value > 0)
                barHeight = 10;


            int y = chartBottom - barHeight;

            Rectangle bar = new Rectangle(
                x,
                y,
                barWidth,
                barHeight
            );

            // Bar color
            using (LinearGradientBrush brush = new LinearGradientBrush(
                bar,
                Color.Red,
                Color.DarkRed,
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, bar);
            }

            g.DrawRectangle(Pens.DarkOrange, bar);


            using (Font font = new Font("Segoe UI", 8))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;


                // Amount above bar
                g.DrawString(
                    value.ToString("N0"),
                    font,
                    Brushes.Black,
                    x + barWidth / 2,
                    y - 18,
                    sf);


                // Month below bar
                string shortMonth = month.Length > 3
                                    ? month.Substring(0, 3)
                                    : month;

                g.DrawString(
                    shortMonth,
                    font,
                    Brushes.Black,
                    x + barWidth / 2,
                    chartBottom + 5,
                    sf);
            }
        }*/


        private void DrawBarChart(
    Graphics g,
    int x,
    double value,
    double maxValue,
    string month,
    Panel panelChart)
        {
            try
            {
                if (g == null ||
                    panelChart == null)
                {
                    return;
                }


                if (maxValue <= 0)
                    return;


                if (value < 0)
                    value = 0;


                int topMargin = 20;

                int bottomMargin = 30;


                int chartHeight =
                    panelChart.Height -
                    topMargin -
                    bottomMargin;


                if (chartHeight <= 0)
                    return;


                int chartBottom =
                    panelChart.Height -
                    bottomMargin;


                int barWidth = 40;


                // -----------------------------------------
                // Calculate bar height
                // -----------------------------------------

                double ratio =
                    value / maxValue;


                if (ratio < 0)
                    ratio = 0;


                if (ratio > 1)
                    ratio = 1;


                int barHeight =
                    (int)(
                        ratio *
                        chartHeight);


                if (barHeight == 0 &&
                    value > 0)
                {
                    barHeight = 10;
                }


                if (barHeight > chartHeight)
                {
                    barHeight = chartHeight;
                }


                int y =
                    chartBottom -
                    barHeight;


                Rectangle bar =
                    new Rectangle(
                        x,
                        y,
                        barWidth,
                        barHeight);


                // -----------------------------------------
                // Bar gradient
                // -----------------------------------------

                using (LinearGradientBrush brush =
                       new LinearGradientBrush(
                           bar,
                           Color.Red,
                           Color.DarkRed,
                           LinearGradientMode.Vertical))
                {
                    g.FillRectangle(
                        brush,
                        bar);
                }


                // -----------------------------------------
                // Border
                // -----------------------------------------

                using (Pen borderPen =
                       new Pen(Color.DarkOrange, 1))
                {
                    g.DrawRectangle(
                        borderPen,
                        bar);
                }


                // -----------------------------------------
                // Month
                // -----------------------------------------

                string shortMonth =
                    month ?? "";


                if (shortMonth.Length > 3)
                {
                    shortMonth =
                        shortMonth.Substring(0, 3);
                }


                // -----------------------------------------
                // Labels
                // -----------------------------------------

                using (Font font =
                       new Font(
                           "Segoe UI",
                           8,
                           FontStyle.Regular))
                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;


                    // Amount
                    g.DrawString(
                        value.ToString("N0"),
                        font,
                        Brushes.Black,
                        x + barWidth / 2,
                        y - 18,
                        sf);


                    // Month
                    g.DrawString(
                        shortMonth,
                        font,
                        Brushes.Black,
                        x + barWidth / 2,
                        chartBottom + 5,
                        sf);
                }
            }
            catch (Exception ex)
            {
                
            }
        }




        /*public bool ChartLoad2026(Chart charts, ComboBox cmb, int finid,Panel panelchart, Graphics g, int vchindex)
        {
            DataTable dt = new DataTable();


            try
            {
                String value = cmb.Text.Trim();

                String qry = @"select Month,TotalAmount from (select  DATENAME(MONTH,fdate) as Month,SUM(fscreenvalue16) as TotalAmount,MAX(fdate) as fdate from fl_data inner join fl_screenfooter on fl_data.fhid=fl_screenfooter.fscreenid where fvchindex="+ vchindex + " and ffinid=" + finid + " and fsuspendflg in(0) and ffirstrowflag in(0,1) group by DATENAME(MONTH,fdate)) t order by fdate asc";


                con = connget.Getcompanyconnection();

                SqlDataAdapter da = new SqlDataAdapter(qry, con);

                da.Fill(dt);

                charts.Visible = false;

                if (dt.Rows.Count > 0)
                {
                    
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    double maxValue = dt.AsEnumerable()
                                        .Max(r => Convert.ToDouble(r["TotalAmount"]));

                    int barWidth = 50;//70
                    int gap = 10;//30
                    int x = 20;//30


                    if ("Bar" == cmb.Text)
                    {
                        x = 22;
                        int left = 22;
                        int bottom = panelchart.Height - 30;

                        g.DrawLine(
                            Pens.Black,
                            left,
                            bottom,
                            panelchart.Width - 20,
                            bottom);

                        g.DrawLine(
                            Pens.Black,
                            left,
                            20,
                            left,
                            bottom);

                        

                    }

                    if ("Pie" == cmb.Text)
                    {
                        DrawPieChart(g, dt, panelchart);
                    }
                    else if("Line" == cmb.Text)
                    {
                        DrawWaveChart(g, dt, panelchart);
                    }
                    else
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            string month = row["Month"].ToString();
                            double amount = Convert.ToDouble(row["TotalAmount"]);

                            if ("Funnel" == cmb.Text)
                            {
                                DrawFunnelBar(g, x, amount, maxValue, month, panelchart);

                                x += barWidth + gap;
                            }
                            else if ("Bar" == cmb.Text)
                            {
                                DrawBarChart(g, x, amount, maxValue, month, panelchart);

                                x += barWidth + gap;
                            }



                        }
                    }
                }


                con.Close();

                return true;

            }

            catch (Exception E)
            {
                con.Close();

                return false;

            }


        }*/


        public DataTable ChartLoad2026(int finid,int vchindex)
        {
            DataTable dt = new DataTable();

            SqlConnection con = null;

            try
            {
                string qry = @"
            SELECT 
                Month,
                TotalAmount
            FROM
            (
                SELECT
                    DATENAME(MONTH, fdate) AS Month,
                    SUM(fscreenvalue16) AS TotalAmount,
                    MAX(fdate) AS fdate
                FROM fl_data
                INNER JOIN fl_screenfooter
                    ON fl_data.fhid = fl_screenfooter.fscreenid
                WHERE fvchindex = @vchindex
                    AND ffinid = @finid
                    AND fsuspendflg IN (0)
                    AND ffirstrowflag IN (0,1)
                GROUP BY DATENAME(MONTH, fdate)
            ) t
            ORDER BY fdate ASC";

                
                con = connget.Getcompanyconnection();


                using (SqlCommand cmd =
                       new SqlCommand(qry, con))
                {

                    cmd.CommandTimeout = 30;

                    cmd.Parameters.Add(
                        "@vchindex",
                        SqlDbType.Int).Value = vchindex;


                    cmd.Parameters.Add(
                        "@finid",
                        SqlDbType.Int).Value = finid;


                    using (SqlDataAdapter da =
                           new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }


                return dt;
            }
            catch (Exception ex)
            {
                

                return dt;
            }
            finally
            {
                try
                {
                    if (con != null &&
                        con.State != ConnectionState.Closed)
                    {
                        con.Close();
                    }
                }
                catch
                {
                }
            }
        }



        public void LoadDashboardChart2026(DataTable dt,ComboBox cmb,Panel panelChart)
        {
            try
            {
                if (dt == null ||
                    panelChart == null)
                {
                    return;
                }


                if (dt.Rows.Count == 0)
                    return;


                using (Graphics g =
                       panelChart.CreateGraphics())
                {
                    g.SmoothingMode =
                        SmoothingMode.AntiAlias;

                    g.Clear(
                        panelChart.BackColor);


                    string chartType =
                        cmb.Text.Trim();


                    // -----------------------------------------
                    // Calculate maximum
                    // -----------------------------------------

                    double maxValue = 0;


                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["TotalAmount"] ==
                            DBNull.Value)
                        {
                            continue;
                        }


                        double value;


                        if (double.TryParse(
                            row["TotalAmount"].ToString(),
                            out value))
                        {
                            if (value > maxValue)
                            {
                                maxValue = value;
                            }
                        }
                    }


                    if (maxValue <= 0)
                        return;


                    // -----------------------------------------
                    // BAR
                    // -----------------------------------------

                    if (chartType == "Bar")
                    {
                        

                        
                            // =====================================================
                            // ACTUAL PANEL SIZE
                            // =====================================================

                            int panelWidth =
                                panelChart.ClientSize.Width;

                            int panelHeight =
                                panelChart.ClientSize.Height;

                            if (panelWidth <= 0 ||
                                panelHeight <= 0)
                            {
                                return;
                            }


                            // =====================================================
                            // NUMBER OF BARS
                            // =====================================================

                            int barCount =
                                dt.Rows.Count;

                            if (barCount <= 0)
                                return;


                            // =====================================================
                            // GRAPHICS QUALITY
                            // =====================================================

                            g.SmoothingMode =
                                SmoothingMode.AntiAlias;

                            g.InterpolationMode =
                                InterpolationMode.HighQualityBicubic;

                            g.PixelOffsetMode =
                                PixelOffsetMode.HighQuality;

                            g.TextRenderingHint =
                                TextRenderingHint.ClearTypeGridFit;


                            // =====================================================
                            // RESPONSIVE SCALE
                            // =====================================================

                            float scaleX =
                                panelWidth / 900f;

                            float scaleY =
                                panelHeight / 400f;

                            float scale =
                                Math.Min(
                                    scaleX,
                                    scaleY);


                            scale =
                                Math.Max(
                                    0.75f,
                                    Math.Min(
                                        1.40f,
                                        scale));


                            // =====================================================
                            // CHART MARGINS
                            // =====================================================

                            int leftMargin =
                                Math.Max(
                                    22,
                                    (int)(30f * scale));

                            int rightMargin =
                                Math.Max(
                                    15,
                                    (int)(20f * scale));

                            int topMargin =
                                Math.Max(
                                    20,
                                    (int)(30f * scale));

                            int bottomMargin =
                                Math.Max(
                                    30,
                                    (int)(45f * scale));


                            // =====================================================
                            // CHART AREA
                            // =====================================================

                            int chartWidth =
                                panelWidth -
                                leftMargin -
                                rightMargin;

                            int chartHeight =
                                panelHeight -
                                topMargin -
                                bottomMargin;


                            if (chartWidth <= 0 ||
                                chartHeight <= 0)
                            {
                                return;
                            }


                            // =====================================================
                            // CHART BOTTOM
                            // =====================================================

                            int chartBottom =
                                panelHeight -
                                bottomMargin;


                            // =====================================================
                            // SLOT WIDTH
                            // =====================================================
                            //
                            // Each month gets one slot.
                            //
                            // Example:
                            //
                            // 12 months
                            // chartWidth = 840
                            //
                            // slotWidth = 840 / 12
                            //
                            // =====================================================

                            double slotWidth =
                                (double)chartWidth /
                                12;


                            if (slotWidth <= 1)
                                return;


                            // =====================================================
                            // GAP BETWEEN BARS
                            // =====================================================

                            int gap =
                                Math.Max(
                                    5,
                                    (int)(12f * scale));


                            // =====================================================
                            // PREVENT GAP FROM BECOMING TOO LARGE
                            // =====================================================

                            int maxGap =
                                Math.Max(
                                    2,
                                    (int)(slotWidth * 0.25));


                            gap =
                                Math.Min(
                                    gap,
                                    maxGap);


                            // =====================================================
                            // BAR WIDTH
                            // =====================================================

                            int barWidth =
                                (int)Math.Floor(
                                    slotWidth - gap);


                            // =====================================================
                            // MINIMUM BAR WIDTH
                            // =====================================================

                            int minimumBarWidth;

                            /*if (barCount <= 6)
                            {
                                minimumBarWidth =
                                    Math.Max(
                                        12,
                                        (int)(20f * scale));
                            }
                            else if (barCount <= 12)
                            {
                                minimumBarWidth =
                                    Math.Max(
                                        7,
                                        (int)(12f * scale));
                            }
                            else if (barCount <= 18)
                            {
                                minimumBarWidth =
                                    Math.Max(
                                        6,
                                        (int)(11f * scale));
                            }
                            else
                            {
                                minimumBarWidth =
                                    Math.Max(
                                        5,
                                        (int)(8f * scale));
                            }*/

                            minimumBarWidth =
                                   Math.Max(
                                       7,
                                       (int)(12f * scale));

                            // =====================================================
                            // MAXIMUM BAR WIDTH
                            // =====================================================

                            int maximumBarWidth =
                                Math.Max(
                                    minimumBarWidth,
                                    (int)(55f * scale));


                            // =====================================================
                            // FINAL BAR WIDTH
                            // =====================================================

                            barWidth =
                                Math.Max(
                                    minimumBarWidth,
                                    Math.Min(
                                        maximumBarWidth,
                                        barWidth));


                            // =====================================================
                            // MAKE SURE BAR FITS SLOT
                            // =====================================================

                            if (barWidth >= slotWidth)
                            {
                                barWidth =
                                    Math.Max(
                                        5,
                                        (int)Math.Floor(
                                            slotWidth - 2));
                            }


                            // =====================================================
                            // DRAW X AXIS
                            // =====================================================

                            using (Pen axisPen =
                                   new Pen(
                                       Color.Black,
                                       Math.Max(
                                           1f,
                                           scale)))
                            {
                                g.DrawLine(
                                    axisPen,
                                    leftMargin,
                                    chartBottom,
                                    panelWidth - rightMargin,
                                    chartBottom);


                                // =================================================
                                // Y AXIS
                                // =================================================

                                g.DrawLine(
                                    axisPen,
                                    leftMargin,
                                    topMargin,
                                    leftMargin,
                                    chartBottom);
                            }


                            // =====================================================
                            // DRAW EACH BAR
                            // =====================================================

                            for (int i = 0;
                                 i < barCount;
                                 i++)
                            {
                                DataRow row =
                                    dt.Rows[i];


                                // =================================================
                                // VALUE
                                // =================================================

                                double value = 0;

                                if (row["TotalAmount"] !=
                                    DBNull.Value)
                                {
                                    double.TryParse(
                                        row["TotalAmount"].ToString(),
                                        out value);
                                }


                                if (value < 0)
                                    value = 0;


                                // =================================================
                                // MONTH
                                // =================================================

                                string month = "";

                                if (row["Month"] !=
                                    DBNull.Value)
                                {
                                    month =
                                        row["Month"].ToString();
                                }


                                // =================================================
                                // SLOT LEFT
                                // =================================================

                                double slotLeft =
                                    leftMargin +
                                    (i * slotWidth);


                                // =================================================
                                // CENTER X
                                // =================================================

                                int centerX =
                                    (int)Math.Round(
                                        slotLeft +
                                        (slotWidth / 2.0));


                                // =================================================
                                // BAR LEFT
                                // =================================================

                                int x =
                                    centerX -
                                    (barWidth / 2);


                                // =================================================
                                // SAFETY
                                // =================================================

                                if (x < leftMargin)
                                    x = leftMargin;


                                if (x + barWidth >
                                    panelWidth - rightMargin)
                                {
                                    x =
                                        panelWidth -
                                        rightMargin -
                                        barWidth;
                                }


                                // =================================================
                                // DRAW BAR
                                // =================================================

                                DrawBarChart(
                                    g,
                                    x,
                                    value,
                                    maxValue,
                                    month,
                                    panelChart,
                                    barWidth,
                                    scale,
                                    chartBottom,
                                    chartHeight);
                            }
                        

                    }


                    // -----------------------------------------
                    // FUNNEL
                    // -----------------------------------------

                    else if (chartType == "Funnel")
                    {


                        // =====================================================
                        // ACTUAL PANEL SIZE
                        // =====================================================

                        int panelWidth = panelChart.ClientSize.Width;
                        int panelHeight = panelChart.ClientSize.Height;

                        if (panelWidth <= 0 || panelHeight <= 0)
                            return;


                        // =====================================================
                        // NUMBER OF FUNNELS
                        // =====================================================

                        int barCount = dt.Rows.Count;

                        if (barCount <= 0)
                            return;


                        // =====================================================
                        // GRAPHICS QUALITY
                        // =====================================================

                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;


                        // =====================================================
                        // IMPORTANT
                        // DO NOT USE g.DpiX / 96 HERE
                        // DO NOT USE DPI COMPENSATION
                        // =====================================================


                        // =====================================================
                        // RESPONSIVE SCALE
                        // Based on actual chart panel
                        // =====================================================

                        float scaleX = panelWidth / 900f;
                        float scaleY = panelHeight / 400f;

                        float scale = Math.Min(scaleX, scaleY);

                        scale = Math.Max(0.75f, scale);
                        scale = Math.Min(1.40f, scale);


                        // =====================================================
                        // SIDE MARGIN
                        // =====================================================

                        int sideMargin = Math.Max(
                            18,
                            (int)(25f * scale));


                        // =====================================================
                        // TOP / BOTTOM AREA
                        // =====================================================

                        int topMargin = Math.Max(
                            25,
                            (int)(35f * scale));

                        int bottomMargin = Math.Max(
                            35,
                            (int)(55f * scale));


                        // =====================================================
                        // AVAILABLE WIDTH
                        // =====================================================

                        int availableWidth =
                            panelWidth -
                            (sideMargin * 2);

                        if (availableWidth <= 20)
                            return;


                        // =====================================================
                        // SLOT WIDTH
                        // =====================================================

                        double slotWidth =
                            (double)availableWidth /
                            12;

                        if (slotWidth <= 1)
                            return;


                        // =====================================================
                        // GAP
                        // =====================================================

                        int gap = Math.Max(
                            4,
                            (int)(10f * scale));


                        // =====================================================
                        // LIMIT GAP
                        // =====================================================

                        int maxGap =
                            Math.Max(
                                2,
                                (int)(slotWidth * 0.25));

                        gap = Math.Min(
                            gap,
                            maxGap);


                        // =====================================================
                        // FUNNEL WIDTH
                        // =====================================================

                        int funnelWidth =
                            (int)Math.Floor(
                                slotWidth - gap);


                        // =====================================================
                        // MINIMUM WIDTH
                        // =====================================================

                        int minimumWidth;

                        /*if (barCount <= 6)
                        {
                            minimumWidth = Math.Max(
                                8,
                                (int)(15f * scale));
                        }
                        else if (barCount <= 12)
                        {
                            minimumWidth = Math.Max(
                                7,
                                (int)(12f * scale));
                        }
                        else if (barCount <= 18)
                        {
                            minimumWidth = Math.Max(
                                6,
                                (int)(10f * scale));
                        }
                        else
                        {
                            minimumWidth = Math.Max(
                                5,
                                (int)(8f * scale));
                        }*/

                        minimumWidth = Math.Max(
                                7,
                                (int)(12f * scale));


                        // =====================================================
                        // MAXIMUM WIDTH
                        // =====================================================

                        int maximumWidth =
    Math.Max(
        minimumWidth,
        (int)(55f * scale));


                        // =====================================================
                        // FINAL FUNNEL WIDTH
                        // =====================================================

                        funnelWidth =
                            Math.Max(
                                minimumWidth,
                                Math.Min(
                                    maximumWidth,
                                    funnelWidth));


                        // =====================================================
                        // MAKE SURE FUNNEL FITS SLOT
                        // =====================================================

                        if (funnelWidth >= slotWidth)
                        {
                            funnelWidth =
                                Math.Max(
                                    6,
                                    (int)Math.Floor(slotWidth - 2));
                        }


                       


                        // =====================================================
                        // DRAW EACH FUNNEL
                        // =====================================================

                        for (int i = 0; i < barCount; i++)
                        {
                            DataRow row = dt.Rows[i];


                            // =================================================
                            // VALUE
                            // =================================================

                            double value = 0;

                            if (row["TotalAmount"] != DBNull.Value)
                            {
                                double.TryParse(
                                    row["TotalAmount"].ToString(),
                                    out value);
                            }

                            if (value < 0)
                                value = 0;


                            // =================================================
                            // MONTH
                            // =================================================

                            string month = "";

                            if (row["Month"] != DBNull.Value)
                            {
                                month =
                                    row["Month"].ToString();
                            }


                            // =================================================
                            // SLOT LEFT
                            // =================================================

                            double slotLeft =
                                sideMargin +
                                (i * slotWidth);


                            // =================================================
                            // CENTER
                            // =================================================

                            int centerX =
                                (int)Math.Round(
                                    slotLeft +
                                    (slotWidth / 2.0));


                            // =================================================
                            // FUNNEL LEFT
                            // =================================================

                            int x =
                                centerX -
                                (funnelWidth / 2);


                            // =================================================
                            // SAFETY
                            // Keep funnel completely inside panel
                            // =================================================

                            if (x < 0)
                                x = 0;

                            if (x + funnelWidth > panelWidth)
                            {
                                x =
                                    panelWidth -
                                    funnelWidth;
                            }


                            // =================================================
                            // DRAW
                            // =================================================

                            DrawFunnelBar(
                                g,
                                x,
                                value,
                                maxValue,
                                month,
                                panelChart,
                                funnelWidth,
                                scale);
                        }


                    }


                    // -----------------------------------------
                    // PIE
                    // -----------------------------------------

                    else if (chartType == "Pie")
                    {
                        DrawPieChart(
                            g,
                            dt,
                            panelChart);
                    }


                    // -----------------------------------------
                    // LINE
                    // -----------------------------------------

                    else if (chartType == "Line")
                    {
                        DrawWaveChart(
                            g,
                            dt,
                            panelChart);
                    }
                }
            }
            catch (Exception ex)
            {
               
            }
        }







        private void DrawFunnelBar(
    Graphics g,
    int x,
    double value,
    double maxValue,
    string month,
    Panel panelChart,
    int funnelWidth,
    float scale)
        {
            try
            {
                // =====================================================
                // VALIDATION
                // =====================================================

                if (g == null ||
                    panelChart == null ||
                    maxValue <= 0 ||
                    funnelWidth <= 0)
                {
                    return;
                }


                // =====================================================
                // PANEL SIZE
                // =====================================================

                int width =
                    panelChart.ClientSize.Width;

                int height =
                    panelChart.ClientSize.Height;

                if (width <= 0 ||
                    height <= 0)
                {
                    return;
                }


                // =====================================================
                // GRAPHICS
                // =====================================================

                g.SmoothingMode =
                    SmoothingMode.AntiAlias;

                g.InterpolationMode =
                    InterpolationMode.HighQualityBicubic;

                g.PixelOffsetMode =
                    PixelOffsetMode.HighQuality;

                g.TextRenderingHint =
                    TextRenderingHint.ClearTypeGridFit;


                // =====================================================
                // SCALE
                // =====================================================

                scale =
                    Math.Max(
                        0.75f,
                        Math.Min(
                            1.40f,
                            scale));


                // =====================================================
                // TOP MARGIN
                // =====================================================

                int topMargin =
                    Math.Max(
                        25,
                        (int)(35f * scale));


                // =====================================================
                // BOTTOM MARGIN
                // =====================================================

                int bottomMargin =
                    Math.Max(
                        35,
                        (int)(55f * scale));


                // =====================================================
                // CHART BOTTOM
                // =====================================================

                int chartBottom =
                    height -
                    bottomMargin;


                // =====================================================
                // MAX HEIGHT
                // =====================================================

                int maxHeight =
                    chartBottom -
                    topMargin;

                if (maxHeight <= 10)
                    return;


                // =====================================================
                // VALUE
                // =====================================================

                if (value < 0)
                    value = 0;


                // =====================================================
                // LOG SCALE
                // =====================================================

                double denominator =
                    Math.Log10(
                        maxValue + 1);

                if (denominator <= 0)
                    return;


                double ratio =
                    Math.Log10(
                        value + 1) /
                    denominator;


                ratio =
                    Math.Max(
                        0,
                        Math.Min(
                            1,
                            ratio));


                // =====================================================
                // FUNNEL HEIGHT
                // =====================================================

                int funnelHeight =
                    (int)Math.Round(
                        ratio *
                        maxHeight);


                if (value > 0)
                {
                    funnelHeight =
                        Math.Max(
                            8,
                            funnelHeight);
                }


                // =====================================================
                // FUNNEL TOP
                // =====================================================

                int top =
                    chartBottom -
                    funnelHeight;


                if (top < topMargin)
                    top = topMargin;


                // =====================================================
                // FUNNEL WIDTH
                // =====================================================

                int topWidth =
                    Math.Max(
                        6,
                        funnelWidth);


                // =====================================================
                // CENTER X
                // =====================================================

                int centerX =
                    x +
                    (topWidth / 2);


                // =====================================================
                // NECK WIDTH
                // =====================================================

                int neckWidth =
                    Math.Max(
                        4,
                        topWidth / 3);


                // =====================================================
                // NECK HEIGHT
                // =====================================================

                int neckHeight =
                    Math.Max(
                        6,
                        (int)(30f * scale));


                neckHeight =
                    Math.Min(
                        neckHeight,
                        Math.Max(
                            6,
                            topWidth));


                // =====================================================
                // PREVENT NECK FROM EXCEEDING FUNNEL
                // =====================================================

                if (funnelHeight > 0 &&
                    neckHeight > funnelHeight)
                {
                    neckHeight =
                        Math.Max(
                            4,
                            funnelHeight / 2);
                }


                // =====================================================
                // NECK POSITION
                // =====================================================

                int neckLeft =
                    centerX -
                    (neckWidth / 2);


                int neckTop =
                    chartBottom -
                    neckHeight;


                // =====================================================
                // FUNNEL POLYGON
                // =====================================================

                Point[] funnel =
                {
            new Point(
                x,
                top),

            new Point(
                x + topWidth,
                top),

            new Point(
                centerX + (neckWidth / 2),
                neckTop),

            new Point(
                centerX - (neckWidth / 2),
                neckTop)
        };


                // =====================================================
                // GRADIENT
                // =====================================================

                using (LinearGradientBrush brush =
                    new LinearGradientBrush(
                        new Point(
                            centerX,
                            top),

                        new Point(
                            centerX,
                            chartBottom),

                        Color.Red,
                        Color.DarkRed))
                {
                    // Main funnel

                    g.FillPolygon(
                        brush,
                        funnel);


                    // Neck

                    if (neckHeight > 0)
                    {
                        g.FillRectangle(
                            brush,
                            neckLeft,
                            neckTop,
                            neckWidth,
                            neckHeight);
                    }
                }


                // =====================================================
                // BORDER
                // =====================================================

                float borderWidth =
                    Math.Max(
                        1f,
                        Math.Min(
                            2f,
                            1.3f * scale));


                using (Pen pen =
                    new Pen(
                        Color.DarkRed,
                        borderWidth))
                {
                    g.DrawPolygon(
                        pen,
                        funnel);


                    if (neckHeight > 0)
                    {
                        g.DrawRectangle(
                            pen,
                            neckLeft,
                            neckTop,
                            neckWidth,
                            neckHeight);
                    }
                }


                // =====================================================
                // MONTH TEXT
                // =====================================================

                string shortMonth =
                    month ?? "";


                if (shortMonth.Length > 3)
                {
                    shortMonth =
                        shortMonth.Substring(
                            0,
                            3);
                }


                // =====================================================
                // FONT SIZE
                // =====================================================

                float fontSize =
    Math.Max(
        7f,
        Math.Min(
            9f,
            7.5f * scale));


                using (Font font =
                    new Font(
                        "Segoe UI",
                        fontSize,
                        FontStyle.Regular))

                using (StringFormat sf =
                    new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.FormatFlags =
                        StringFormatFlags.NoWrap;


                    // =================================================
                    // AMOUNT
                    // =================================================

                    int amountHeight =
    Math.Max(
        15,
        (int)(18f * scale));

                    int amountPadding =
                        Math.Max(
                            3,
                            (int)(5f * scale));


                    Rectangle amountRect =
                        new Rectangle(
                            x - amountPadding,

                            Math.Max(
                                0,
                                top -
                                amountHeight -
                                3),

                            topWidth +
                            (amountPadding * 2),

                            amountHeight);


                    // =================================================
                    // IMPORTANT
                    // KEEP AMOUNT INSIDE PANEL
                    // =================================================

                    if (amountRect.Left < 0)
                    {
                        amountRect.X = 0;
                    }

                    if (amountRect.Right > width)
                    {
                        amountRect.X =
                            width -
                            amountRect.Width;
                    }

                    if (amountRect.X < 0)
                    {
                        amountRect.X = 0;
                        amountRect.Width = width;
                    }


                    // =================================================
                    // AMOUNT
                    // =================================================

                    g.DrawString(
                        value.ToString("#,##0.00"),
                        font,
                        Brushes.Black,
                        amountRect,
                        sf);


                    // =================================================
                    // MONTH
                    // =================================================

                    int monthHeight =
     Math.Max(
         15,
         (int)(18f * scale));


                    Rectangle monthRect =
                        new Rectangle(
                            x - amountPadding,

                            chartBottom + 3,

                            topWidth +
                            (amountPadding * 2),

                            monthHeight);


                    // =================================================
                    // KEEP MONTH INSIDE PANEL
                    // =================================================

                    if (monthRect.Left < 0)
                    {
                        monthRect.X = 0;
                    }

                    if (monthRect.Right > width)
                    {
                        monthRect.X =
                            width -
                            monthRect.Width;
                    }

                    if (monthRect.X < 0)
                    {
                        monthRect.X = 0;
                        monthRect.Width = width;
                    }


                    // =================================================
                    // MONTH
                    // =================================================

                    g.DrawString(
                        shortMonth,
                        font,
                        Brushes.Black,
                        monthRect,
                        sf);
                }
            }
            catch (Exception)
            {
                // Optional logging
            }
        }



        private void DrawBarChart(
    Graphics g,
    int x,
    double value,
    double maxValue,
    string month,
    Panel panelChart,
    int barWidth,
    float scale,
    int chartBottom,
    int chartHeight)
        {
            try
            {
                // =====================================================
                // VALIDATION
                // =====================================================

                if (g == null ||
                    panelChart == null ||
                    maxValue <= 0 ||
                    barWidth <= 0 ||
                    chartHeight <= 0)
                {
                    return;
                }


                // =====================================================
                // VALUE
                // =====================================================

                if (value < 0)
                    value = 0;


                // =====================================================
                // RATIO
                // =====================================================

                double ratio =
                    value / maxValue;


                ratio =
                    Math.Max(
                        0,
                        Math.Min(
                            1,
                            ratio));


                // =====================================================
                // BAR HEIGHT
                // =====================================================

                int barHeight =
                    (int)Math.Round(
                        ratio *
                        chartHeight);


                if (value > 0)
                {
                    barHeight =
                        Math.Max(
                            5,
                            barHeight);
                }


                if (barHeight >
                    chartHeight)
                {
                    barHeight =
                        chartHeight;
                }


                // =====================================================
                // BAR Y
                // =====================================================

                int y =
                    chartBottom -
                    barHeight;


                // =====================================================
                // BAR RECTANGLE
                // =====================================================

                Rectangle bar =
                    new Rectangle(
                        x,
                        y,
                        barWidth,
                        barHeight);


                // =====================================================
                // GRADIENT
                // =====================================================

                using (LinearGradientBrush brush =
                       new LinearGradientBrush(
                           bar,
                           Color.Red,
                           Color.DarkRed,
                           LinearGradientMode.Vertical))
                {
                    if (barHeight > 0)
                    {
                        g.FillRectangle(
                            brush,
                            bar);
                    }
                }


                // =====================================================
                // BORDER
                // =====================================================

                using (Pen borderPen =
                       new Pen(
                           Color.DarkRed,
                           Math.Max(
                               1f,
                               1.2f * scale)))
                {
                    if (barHeight > 0)
                    {
                        g.DrawRectangle(
                            borderPen,
                            bar);
                    }
                }


                // =====================================================
                // SHORT MONTH
                // =====================================================

                string shortMonth =
                    month ?? "";


                if (shortMonth.Length > 3)
                {
                    shortMonth =
                        shortMonth.Substring(
                            0,
                            3);
                }


                // =====================================================
                // FONT
                // =====================================================

                float fontSize =
                    Math.Max(
                        7f,
                        Math.Min(
                            9f,
                            7.5f * scale));


                using (Font font =
                       new Font(
                           "Segoe UI",
                           fontSize,
                           FontStyle.Regular))

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.FormatFlags =
                        StringFormatFlags.NoWrap;


                    // =================================================
                    // AMOUNT
                    // =================================================

                    int amountHeight =
                        Math.Max(
                            15,
                            (int)(18f * scale));


                    int amountPadding =
                        Math.Max(
                            3,
                            (int)(5f * scale));


                    Rectangle amountRect =
                        new Rectangle(
                            x - amountPadding,
                            Math.Max(
                                0,
                                y -
                                amountHeight -
                                3),
                            barWidth +
                            (amountPadding * 2),
                            amountHeight);


                    // =================================================
                    // AMOUNT INSIDE PANEL
                    // =================================================

                    if (amountRect.Left < 0)
                    {
                        amountRect.X = 0;
                    }


                    if (amountRect.Right >
                        panelChart.ClientSize.Width)
                    {
                        amountRect.X =
                            panelChart.ClientSize.Width -
                            amountRect.Width;
                    }


                    if (amountRect.X < 0)
                    {
                        amountRect.X = 0;

                        amountRect.Width =
                            panelChart.ClientSize.Width;
                    }


                    // =================================================
                    // AMOUNT
                    // =================================================

                    g.DrawString(
                        value.ToString("#,##0.00"),
                        font,
                        Brushes.Black,
                        amountRect,
                        sf);


                    // =================================================
                    // MONTH
                    // =================================================

                    int monthHeight =
                        Math.Max(
                            15,
                            (int)(18f * scale));


                    Rectangle monthRect =
                        new Rectangle(
                            x - amountPadding,
                            chartBottom + 3,
                            barWidth +
                            (amountPadding * 2),
                            monthHeight);


                    // =================================================
                    // MONTH INSIDE PANEL
                    // =================================================

                    if (monthRect.Left < 0)
                    {
                        monthRect.X = 0;
                    }


                    if (monthRect.Right >
                        panelChart.ClientSize.Width)
                    {
                        monthRect.X =
                            panelChart.ClientSize.Width -
                            monthRect.Width;
                    }


                    if (monthRect.X < 0)
                    {
                        monthRect.X = 0;

                        monthRect.Width =
                            panelChart.ClientSize.Width;
                    }


                    // =================================================
                    // MONTH
                    // =================================================

                    g.DrawString(
                        shortMonth,
                        font,
                        Brushes.Black,
                        monthRect,
                        sf);
                }
            }
            catch (Exception)
            {
                // Optional logging
            }
        }



        /*private void DrawPieChart(Graphics g, DataTable dt, Panel panelChart)
        {
            if (dt.Rows.Count == 0)
                return;

            double total = dt.AsEnumerable()
                             .Sum(r => Convert.ToDouble(r["TotalAmount"]));

            if (total <= 0)
                return;


            int pieSize = 280;//180

            int centerX = panelChart.Width / 2 - pieSize / 2;
            int centerY = 100;


            Rectangle pieRect = new Rectangle(
                centerX,
                centerY,
                pieSize,
                pieSize
            );


            Color[] colors =
            {
        Color.Red,
        Color.Orange,
        Color.Yellow,
        Color.Green,
        Color.Blue,
        Color.Purple,
        Color.Cyan,
        Color.Brown,
        Color.Pink
    };


            float startAngle = 0;
            int index = 0;


            // Store label positions to prevent overlap
            List<Point> labelPositions = new List<Point>();


            using (Font font = new Font("Segoe UI", 9))
            {
                foreach (DataRow row in dt.Rows)
                {
                    double amount = Convert.ToDouble(row["TotalAmount"]);

                    float sweepAngle =
                        (float)(amount / total * 360);


                    Color color = colors[index % colors.Length];


                    // Draw pie slice
                    using (Brush brush = new SolidBrush(color))
                    {
                        g.FillPie(
                            brush,
                            pieRect,
                            startAngle,
                            sweepAngle);
                    }


                    // Slice border
                    g.DrawPie(
                        Pens.White,
                        pieRect,
                        startAngle,
                        sweepAngle);



                    // Percentage
                    double percentage = (amount / total) * 100;


                    // Middle angle
                    double middleAngle =
                        (startAngle + sweepAngle / 2) *
                        Math.PI / 180;


                    int radius = pieSize / 2;


                    // Point on pie edge
                    int x1 = centerX + radius +
                             (int)(Math.Cos(middleAngle) * radius);

                    int y1 = centerY + radius +
                             (int)(Math.Sin(middleAngle) * radius);



                    // Label position
                    int labelRadius = radius + 70;


                    int x2 = centerX + radius +
                             (int)(Math.Cos(middleAngle) * labelRadius);

                    int y2 = centerY + radius +
                             (int)(Math.Sin(middleAngle) * labelRadius);



                    // Avoid overlapping labels
                    foreach (Point p in labelPositions)
                    {
                        if (Math.Abs(p.Y - y2) < 18 &&
                            Math.Abs(p.X - x2) < 80)
                        {
                            y2 += 20;
                        }
                    }


                    labelPositions.Add(new Point(x2, y2));



                    // Connector line
                    using (Pen pen = new Pen(Color.Gray, 1))
                    {
                        int midX = centerX + radius +
                                   (int)(Math.Cos(middleAngle) *
                                   (radius + 25));


                        int midY = centerY + radius +
                                   (int)(Math.Sin(middleAngle) *
                                   (radius + 25));


                        g.DrawLine(
                            pen,
                            x1,
                            y1,
                            midX,
                            midY);


                        g.DrawLine(
                            pen,
                            midX,
                            midY,
                            x2,
                            y2);
                    }



                    // Label text
                    string month = row["Month"].ToString();

                    month = month.Length >= 3 ? month.Substring(0, 3) : month;

                    string text =
                        month + ": " +
                        percentage.ToString("0.00") +
                        "%";



                    StringFormat sf = new StringFormat();


                    if (x2 < centerX + radius)
                    {
                        sf.Alignment = StringAlignment.Far;
                    }
                    else
                    {
                        sf.Alignment = StringAlignment.Near;
                    }



                    g.DrawString(
                        text,
                        font,
                        Brushes.Black,
                        x2,
                        y2 - 8,
                        sf);



                    startAngle += sweepAngle;

                    index++;
                }
            }
        }*/


        /*private void DrawPieChart(
    Graphics g,
    DataTable dt,
    Panel panelChart)
        {
            try
            {
                if (g == null ||
                    dt == null ||
                    panelChart == null)
                {
                    return;
                }


                if (dt.Rows.Count == 0)
                    return;


                // -----------------------------------------
                // Calculate total
                // -----------------------------------------

                double total = 0;


                foreach (DataRow row in dt.Rows)
                {
                    if (row["TotalAmount"] ==
                        DBNull.Value)
                    {
                        continue;
                    }


                    double amount;


                    if (double.TryParse(
                        row["TotalAmount"].ToString(),
                        out amount))
                    {
                        if (amount > 0)
                        {
                            total += amount;
                        }
                    }
                }


                if (total <= 0)
                    return;


                // -----------------------------------------
                // Pie size
                // -----------------------------------------

                int pieSize = 280;


                int centerX =
                    panelChart.Width / 2 -
                    pieSize / 2;


                int centerY = 100;


                Rectangle pieRect =
                    new Rectangle(
                        centerX,
                        centerY,
                        pieSize,
                        pieSize);


                // -----------------------------------------
                // Colors
                // -----------------------------------------

                Color[] colors =
                {
            Color.Red,
            Color.Orange,
            Color.Yellow,
            Color.Green,
            Color.Blue,
            Color.Purple,
            Color.Cyan,
            Color.Brown,
            Color.Pink
        };


                float startAngle = 0;

                int index = 0;


                // -----------------------------------------
                // Label positions
                // -----------------------------------------

                List<Point> labelPositions =
                    new List<Point>();


                // -----------------------------------------
                // Drawing resources
                // -----------------------------------------

                using (Font font =
                       new Font(
                           "Segoe UI",
                           9,
                           FontStyle.Regular))
                using (Pen connectorPen =
                       new Pen(
                           Color.Gray,
                           1))
                using (StringFormat leftFormat =
                       new StringFormat())
                using (StringFormat rightFormat =
                       new StringFormat())
                {
                    leftFormat.Alignment =
                        StringAlignment.Near;


                    rightFormat.Alignment =
                        StringAlignment.Far;


                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["TotalAmount"] ==
                            DBNull.Value)
                        {
                            continue;
                        }


                        double amount;


                        if (!double.TryParse(
                            row["TotalAmount"].ToString(),
                            out amount))
                        {
                            continue;
                        }


                        if (amount <= 0)
                            continue;


                        // -------------------------------------
                        // Slice angle
                        // -------------------------------------

                        float sweepAngle =
                            (float)(
                                amount /
                                total *
                                360.0);


                        Color color =
                            colors[
                                index %
                                colors.Length];


                        // -------------------------------------
                        // Slice
                        // -------------------------------------

                        using (SolidBrush brush =
                               new SolidBrush(color))
                        {
                            g.FillPie(
                                brush,
                                pieRect,
                                startAngle,
                                sweepAngle);
                        }


                        // -------------------------------------
                        // Border
                        // -------------------------------------

                        g.DrawPie(
                            Pens.White,
                            pieRect,
                            startAngle,
                            sweepAngle);


                        // -------------------------------------
                        // Percentage
                        // -------------------------------------

                        double percentage =
                            amount /
                            total *
                            100.0;


                        // -------------------------------------
                        // Middle angle
                        // -------------------------------------

                        double middleAngle =
                            (startAngle +
                             sweepAngle / 2.0) *
                            Math.PI /
                            180.0;


                        int radius =
                            pieSize / 2;


                        // -------------------------------------
                        // Pie edge
                        // -------------------------------------

                        int x1 =
                            centerX +
                            radius +
                            (int)(
                                Math.Cos(middleAngle) *
                                radius);


                        int y1 =
                            centerY +
                            radius +
                            (int)(
                                Math.Sin(middleAngle) *
                                radius);


                        // -------------------------------------
                        // Label position
                        // -------------------------------------

                        int labelRadius =
                            radius + 70;


                        int x2 =
                            centerX +
                            radius +
                            (int)(
                                Math.Cos(middleAngle) *
                                labelRadius);


                        int y2 =
                            centerY +
                            radius +
                            (int)(
                                Math.Sin(middleAngle) *
                                labelRadius);


                        // -------------------------------------
                        // Prevent overlap
                        // -------------------------------------

                        foreach (Point p
                                 in labelPositions)
                        {
                            if (Math.Abs(p.Y - y2) < 18 &&
                                Math.Abs(p.X - x2) < 80)
                            {
                                y2 += 20;
                            }
                        }


                        labelPositions.Add(
                            new Point(x2, y2));


                        // -------------------------------------
                        // Connector
                        // -------------------------------------

                        int midX =
                            centerX +
                            radius +
                            (int)(
                                Math.Cos(middleAngle) *
                                (radius + 25));


                        int midY =
                            centerY +
                            radius +
                            (int)(
                                Math.Sin(middleAngle) *
                                (radius + 25));


                        g.DrawLine(
                            connectorPen,
                            x1,
                            y1,
                            midX,
                            midY);


                        g.DrawLine(
                            connectorPen,
                            midX,
                            midY,
                            x2,
                            y2);


                        // -------------------------------------
                        // Month
                        // -------------------------------------

                        string month =
                            row["Month"]?.ToString() ?? "";


                        if (month.Length > 3)
                        {
                            month =
                                month.Substring(0, 3);
                        }


                        string text =
                            month +
                            ": " +
                            percentage.ToString("0.00") +
                            "%";


                        StringFormat format;


                        if (x2 <
                            centerX + radius)
                        {
                            format =
                                rightFormat;
                        }
                        else
                        {
                            format =
                                leftFormat;
                        }


                        // -------------------------------------
                        // Label
                        // -------------------------------------

                        g.DrawString(
                            text,
                            font,
                            Brushes.Black,
                            x2,
                            y2 - 8,
                            format);


                        startAngle +=
                            sweepAngle;


                        index++;
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
        }*/


        private void DrawPieChart(
    Graphics g,
    DataTable dt,
    Panel panelChart)
        {
            try
            {
                // =====================================================
                // VALIDATION
                // =====================================================

                if (g == null ||
                    dt == null ||
                    panelChart == null ||
                    dt.Rows.Count == 0)
                {
                    return;
                }


                // =====================================================
                // PANEL SIZE
                // =====================================================

                int panelWidth =
                    panelChart.ClientSize.Width;

                int panelHeight =
                    panelChart.ClientSize.Height;

                if (panelWidth <= 0 ||
                    panelHeight <= 0)
                {
                    return;
                }


                // =====================================================
                // GRAPHICS
                // =====================================================

                g.SmoothingMode =
                    SmoothingMode.AntiAlias;

                g.InterpolationMode =
                    InterpolationMode.HighQualityBicubic;

                g.PixelOffsetMode =
                    PixelOffsetMode.HighQuality;

                g.TextRenderingHint =
                    TextRenderingHint.ClearTypeGridFit;


                // =====================================================
                // RESPONSIVE SCALE
                // =====================================================

                float widthScale =
                    panelWidth / 900f;

                float heightScale =
                    panelHeight / 400f;

                float scale =
                    Math.Min(
                        widthScale,
                        heightScale);

                scale =
                    Math.Max(
                        0.65f,
                        Math.Min(
                            1.30f,
                            scale));


                // =====================================================
                // MARGINS
                // =====================================================

                int leftMargin =
                    Math.Max(
                        25,
                        (int)(35 * scale));

                int rightMargin =
                    Math.Max(
                        25,
                        (int)(35 * scale));

                int topMargin =
                    Math.Max(
                        25,
                        (int)(25 * scale));

                int bottomMargin =
                    Math.Max(
                        20,
                        (int)(25 * scale));


                // =====================================================
                // AVAILABLE AREA
                // =====================================================

                int availableWidth =
                    panelWidth -
                    leftMargin -
                    rightMargin;

                int availableHeight =
                    panelHeight -
                    topMargin -
                    bottomMargin;

                if (availableWidth <= 0 ||
                    availableHeight <= 0)
                {
                    return;
                }


                // =====================================================
                // PIE SIZE
                // =====================================================

                int pieSize =
                    (int)(
                        Math.Min(
                            availableWidth,
                            availableHeight) *
                        0.48f);


                pieSize =
                    Math.Max(
                        130,
                        pieSize);

                pieSize =
                    Math.Min(
                        250,
                        pieSize);


                // =====================================================
                // PIE POSITION
                // =====================================================

                int pieOffsetY =
                    Math.Max(
                        10,
                        (int)(18 * scale));


                int pieLeft =
                    (panelWidth -
                     pieSize) / 2;


                int pieTop =
                    (panelHeight -
                     pieSize) / 2 +
                    pieOffsetY;


                // =====================================================
                // KEEP PIE INSIDE PANEL
                // =====================================================

                if (pieLeft < leftMargin)
                {
                    pieLeft =
                        leftMargin;
                }


                if (pieLeft + pieSize >
                    panelWidth - rightMargin)
                {
                    pieLeft =
                        panelWidth -
                        rightMargin -
                        pieSize;
                }


                if (pieTop < topMargin)
                {
                    pieTop =
                        topMargin;
                }


                if (pieTop + pieSize >
                    panelHeight - bottomMargin)
                {
                    pieTop =
                        panelHeight -
                        bottomMargin -
                        pieSize;
                }


                // =====================================================
                // PIE RECTANGLE
                // =====================================================

                Rectangle pieRect =
                    new Rectangle(
                        pieLeft,
                        pieTop,
                        pieSize,
                        pieSize);


                // =====================================================
                // CENTER
                // =====================================================

                int centerX =
                    pieRect.Left +
                    pieRect.Width / 2;

                int centerY =
                    pieRect.Top +
                    pieRect.Height / 2;


                // =====================================================
                // TOTAL
                // =====================================================

                double total = 0;


                foreach (DataRow row
                         in dt.Rows)
                {
                    if (row["TotalAmount"] ==
                        DBNull.Value)
                    {
                        continue;
                    }


                    double amount;

                    if (double.TryParse(
                        row["TotalAmount"].ToString(),
                        out amount))
                    {
                        if (amount > 0)
                        {
                            total += amount;
                        }
                    }
                }


                if (total <= 0)
                    return;


                // =====================================================
                // COLORS
                // =====================================================

                Color[] colors =
                {
            Color.Red,
            Color.Orange,
            Color.Yellow,
            Color.Green,
            Color.Blue,
            Color.Purple,
            Color.Cyan,
            Color.Brown,
            Color.Pink,
            Color.DarkGreen,
            Color.DarkOrange,
            Color.DarkBlue
        };


                // =====================================================
                // FIRST PASS
                // DRAW PIE + STORE LABEL INFORMATION
                // =====================================================

                List<string> months =
                    new List<string>();

                List<double> percentages =
                    new List<double>();

                List<double> angles =
                    new List<double>();

                List<bool> rightSide =
                    new List<bool>();

                List<int> labelY =
                    new List<int>();


                float startAngle =
                    -90f;

                int index = 0;


                foreach (DataRow row
                         in dt.Rows)
                {
                    if (row["TotalAmount"] ==
                        DBNull.Value)
                    {
                        continue;
                    }


                    double amount;

                    if (!double.TryParse(
                        row["TotalAmount"].ToString(),
                        out amount))
                    {
                        continue;
                    }


                    if (amount <= 0)
                        continue;


                    // =================================================
                    // SWEEP
                    // =================================================

                    float sweepAngle =
                        (float)(
                            amount /
                            total *
                            360.0);


                    // =================================================
                    // COLOR
                    // =================================================

                    Color sliceColor =
                        colors[
                            index %
                            colors.Length];


                    // =================================================
                    // DRAW PIE
                    // =================================================

                    using (SolidBrush brush =
                           new SolidBrush(
                               sliceColor))
                    {
                        g.FillPie(
                            brush,
                            pieRect,
                            startAngle,
                            sweepAngle);
                    }


                    // =================================================
                    // BORDER
                    // =================================================

                    using (Pen pen =
                           new Pen(
                               Color.White,
                               Math.Max(
                                   1f,
                                   1.2f * scale)))
                    {
                        g.DrawPie(
                            pen,
                            pieRect,
                            startAngle,
                            sweepAngle);
                    }


                    // =================================================
                    // MONTH
                    // =================================================

                    string month =
                        row["Month"]?.ToString() ??
                        "";


                    if (month.Length > 3)
                    {
                        month =
                            month.Substring(
                                0,
                                3);
                    }


                    // =================================================
                    // PERCENTAGE
                    // =================================================

                    double percentage =
                        amount /
                        total *
                        100.0;


                    // =================================================
                    // MIDDLE ANGLE
                    // =================================================

                    double middleAngle =
                        (startAngle +
                         sweepAngle / 2.0)
                        *
                        Math.PI /
                        180.0;


                    // =================================================
                    // SIDE
                    // =================================================

                    bool isRight =
                        Math.Cos(
                            middleAngle) >= 0;


                    // =================================================
                    // INITIAL LABEL Y
                    // =================================================

                    int radius =
                        pieSize / 2;


                    int labelDistance =
                        Math.Max(
                            30,
                            (int)(45 * scale));


                    int initialY =
                        centerY +
                        (int)(
                            Math.Sin(
                                middleAngle) *
                            (radius +
                             labelDistance));


                    // =================================================
                    // STORE
                    // =================================================

                    months.Add(month);

                    percentages.Add(
                        percentage);

                    angles.Add(
                        middleAngle);

                    rightSide.Add(
                        isRight);

                    labelY.Add(
                        initialY);


                    // =================================================
                    // NEXT ANGLE
                    // =================================================

                    startAngle +=
                        sweepAngle;

                    index++;
                }


                // =====================================================
                // LABEL HEIGHT
                // =====================================================

                int labelHeight =
                    Math.Max(
                        16,
                        (int)(18 * scale));


                // =====================================================
                // MINIMUM LABEL SPACE
                // =====================================================

                int minimumSpacing =
                    Math.Max(
                        18,
                        labelHeight + 3);


                // =====================================================
                // TOP / BOTTOM LIMIT
                // =====================================================

                int topLimit =
                    labelHeight / 2 +
                    5;

                int bottomLimit =
                    panelHeight -
                    labelHeight / 2 -
                    5;


                // =====================================================
                // FIX OVERLAPPING LABELS
                // =====================================================
                //
                // We process LEFT and RIGHT separately.
                //
                // =====================================================

                for (int side = 0;
                     side < 2;
                     side++)
                {
                    List<int> indexes =
                        new List<int>();


                    // =================================================
                    // COLLECT SIDE
                    // =================================================

                    for (int i = 0;
                         i < rightSide.Count;
                         i++)
                    {
                        bool wantRight =
                            side == 1;

                        if (rightSide[i] ==
                            wantRight)
                        {
                            indexes.Add(i);
                        }
                    }


                    // =================================================
                    // SORT BY Y
                    // =================================================

                    indexes.Sort(
                        delegate (int a, int b)
                        {
                            return labelY[a]
                                .CompareTo(
                                    labelY[b]);
                        });


                    // =================================================
                    // FORWARD FIX
                    // =================================================

                    for (int i = 1;
                         i < indexes.Count;
                         i++)
                    {
                        int previous =
                            indexes[i - 1];

                        int current =
                            indexes[i];


                        int requiredY =
                            labelY[previous] +
                            minimumSpacing;


                        if (labelY[current] <
                            requiredY)
                        {
                            labelY[current] =
                                requiredY;
                        }
                    }


                    // =================================================
                    // BOTTOM LIMIT
                    // =================================================

                    if (indexes.Count > 0)
                    {
                        int last =
                            indexes[
                                indexes.Count - 1];


                        if (labelY[last] >
                            bottomLimit)
                        {
                            labelY[last] =
                                bottomLimit;


                            // =========================================
                            // MOVE BACK UP
                            // =========================================

                            for (int i =
                                 indexes.Count - 2;
                                 i >= 0;
                                 i--)
                            {
                                int current =
                                    indexes[i];

                                int next =
                                    indexes[i + 1];


                                int requiredY =
                                    labelY[next] -
                                    minimumSpacing;


                                if (labelY[current] >
                                    requiredY)
                                {
                                    labelY[current] =
                                        requiredY;
                                }
                            }
                        }
                    }


                    // =================================================
                    // TOP LIMIT
                    // =================================================

                    if (indexes.Count > 0)
                    {
                        int first =
                            indexes[0];


                        if (labelY[first] <
                            topLimit)
                        {
                            labelY[first] =
                                topLimit;


                            // =========================================
                            // MOVE DOWN
                            // =========================================

                            for (int i = 1;
                                 i < indexes.Count;
                                 i++)
                            {
                                int current =
                                    indexes[i];

                                int previous =
                                    indexes[i - 1];


                                int requiredY =
                                    labelY[previous] +
                                    minimumSpacing;


                                if (labelY[current] <
                                    requiredY)
                                {
                                    labelY[current] =
                                        requiredY;
                                }
                            }
                        }
                    }
                }


                // =====================================================
                // FONT
                // =====================================================

                float fontSize =
                    Math.Max(
                        7f,
                        Math.Min(
                            9f,
                            8f * scale));


                // =====================================================
                // LABEL WIDTH
                // =====================================================

                int labelWidth =
                    Math.Max(
                        70,
                        (int)(90 * scale));


                // =====================================================
                // CONNECTOR
                // =====================================================

                int connectorDistance =
                    Math.Max(
                        8,
                        (int)(12 * scale));


                // =====================================================
                // DRAW LABELS
                // =====================================================

                using (Font font =
                       new Font(
                           "Segoe UI",
                           fontSize,
                           FontStyle.Regular))

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.FormatFlags =
                        StringFormatFlags.NoWrap;


                    for (int i = 0;
                         i < months.Count;
                         i++)
                    {
                        // =============================================
                        // RADIUS
                        // =============================================

                        int radius =
                            pieSize / 2;


                        // =============================================
                        // PIE EDGE
                        // =============================================

                        int x1 =
                            centerX +
                            (int)(
                                Math.Cos(
                                    angles[i]) *
                                radius);


                        int y1 =
                            centerY +
                            (int)(
                                Math.Sin(
                                    angles[i]) *
                                radius);


                        // =============================================
                        // CONNECTOR
                        // =============================================

                        int connectorRadius =
                            radius +
                            connectorDistance;


                        int x2 =
                            centerX +
                            (int)(
                                Math.Cos(
                                    angles[i]) *
                                connectorRadius);


                        int y2 =
                            centerY +
                            (int)(
                                Math.Sin(
                                    angles[i]) *
                                connectorRadius);


                        // =============================================
                        // LABEL X
                        // =============================================

                        int labelX;


                        if (rightSide[i])
                        {
                            labelX =
                                pieRect.Right +
                                (int)(35 * scale);
                        }
                        else
                        {
                            labelX =
                                pieRect.Left -
                                (int)(35 * scale);
                        }


                        // =============================================
                        // KEEP INSIDE PANEL
                        // =============================================

                        if (rightSide[i])
                        {
                            labelX =
                                Math.Min(
                                    labelX,
                                    panelWidth -
                                    labelWidth / 2 -
                                    5);
                        }
                        else
                        {
                            labelX =
                                Math.Max(
                                    labelX,
                                    labelWidth / 2 +
                                    5);
                        }


                        // =============================================
                        // LABEL EDGE
                        // =============================================

                        int x3;


                        if (rightSide[i])
                        {
                            x3 =
                                labelX -
                                labelWidth / 2;
                        }
                        else
                        {
                            x3 =
                                labelX +
                                labelWidth / 2;
                        }


                        int y3 =
                            labelY[i];


                        // =============================================
                        // CONNECTOR LINE
                        // =============================================

                        using (Pen connectorPen =
                               new Pen(
                                   Color.Gray,
                                   Math.Max(
                                       1f,
                                       scale)))
                        {
                            g.DrawLine(
                                connectorPen,
                                x1,
                                y1,
                                x2,
                                y2);

                            g.DrawLine(
                                connectorPen,
                                x2,
                                y2,
                                x3,
                                y3);
                        }


                        // =============================================
                        // LABEL TEXT
                        // =============================================

                        string labelText =
                            months[i] +
                            " " +
                            percentages[i]
                                .ToString("0.00") +
                            "%";


                        // =============================================
                        // LABEL RECTANGLE
                        // =============================================

                        Rectangle labelRect =
                            new Rectangle(
                                labelX -
                                labelWidth / 2,

                                labelY[i] -
                                labelHeight / 2,

                                labelWidth,

                                labelHeight);


                        // =============================================
                        // DRAW TEXT
                        // =============================================

                        g.DrawString(
                            labelText,
                            font,
                            Brushes.Black,
                            labelRect,
                            sf);
                    }
                }
            }
            catch (Exception)
            {
                // Optional logging
            }
        }



        /*private void DrawWaveChart(Graphics g, DataTable dt, Panel panelChart)
        {
            if (dt.Rows.Count == 0)
                return;


            int chartWidth = panelChart.Width - 80;
            int chartHeight = 220;

            int startX = 40;
            int startY = 50;


            // Calculate total amount
            double total = dt.AsEnumerable()
                             .Sum(r => Convert.ToDouble(r["TotalAmount"]));


            if (total <= 0)
                return;


            // Percentage max value will be 100
            double maxValue = 100;


            using (GraphicsPath path = new GraphicsPath())
            {
                PointF[] points = new PointF[dt.Rows.Count];


                int index = 0;


                foreach (DataRow row in dt.Rows)
                {
                    double amount =
                        Convert.ToDouble(row["TotalAmount"]);


                    // Convert amount to percentage
                    double percentage =
                        (amount / total) * 100;

                    float x = 0;
                    if (dt.Rows.Count == 1)
                    {
                        x = startX + (chartWidth / 2);
                    }
                    else
                    {
                        x = startX +
                              (chartWidth / (float)(dt.Rows.Count - 1)) * index;
                    }    


                    float y = startY +
                              chartHeight -
                              (float)(percentage / maxValue * chartHeight);


                    points[index] = new PointF(x, y);

                    index++;
                }



                // Smooth wave
                //path.AddCurve(points, 0.5f);

                // Draw wave
                if (points.Length == 1)
                {
                    // Draw single point
                    using (Brush brush = new SolidBrush(Color.Green))
                    {
                        g.FillEllipse(
                            brush,
                            points[0].X - 5,
                            points[0].Y - 5,
                            10,
                            10);
                    }
                }
                else
                {
                    // Smooth wave
                    path.AddCurve(points, 0.5f);
                }




                // Close area
                path.AddLine(
                    points[points.Length - 1].X,
                    points[points.Length - 1].Y,
                    points[points.Length - 1].X,
                    startY + chartHeight);


                path.AddLine(
                    points[0].X,
                    startY + chartHeight,
                    points[0].X,
                    points[0].Y);



                // Fill wave
                using (Brush brush =
                       new SolidBrush(Color.FromArgb(100, Color.Green)))
                {
                    //g.FillPath(brush, path);
                    if (points.Length > 1)
                    {
                        g.FillPath(brush, path);
                    }

                }



                // Wave line
                using (Pen pen = new Pen(Color.Green, 3))
                {
                    //g.DrawPath(pen, path);
                    if (points.Length > 1)
                    {
                        g.DrawPath(pen, path);
                    }

                }




                // Labels
                using (Font font = new Font("Segoe UI", 9))
                {
                    index = 0;


                    foreach (DataRow row in dt.Rows)
                    {
                        double amount =
                            Convert.ToDouble(row["TotalAmount"]);



                        double percentage =
                            (amount / total) * 100;



                        string month =
                            row["Month"].ToString();


                        month = month.Length >= 3
                                ? month.Substring(0, 3)
                                : month;



                        float x = points[index].X;
                        float y = points[index].Y;



                        // Month label
                        g.DrawString(
                            month,
                            font,
                            Brushes.Black,
                            x - 10,
                            startY + chartHeight + 5);



                        // Percentage label
                        g.DrawString(
                            percentage.ToString("0.00") + "%",
                            font,
                            Brushes.Black,
                            x - 15,
                            y - 20);



                        index++;
                    }
                }
            }
        }*/


        private void DrawWaveChart(
    Graphics g,
    DataTable dt,
    Panel panelChart)
        {
            try
            {
                if (g == null ||
                    dt == null ||
                    panelChart == null)
                {
                    return;
                }


                if (dt.Rows.Count == 0)
                    return;


                int rowCount =
                    dt.Rows.Count;


                int chartWidth =
                    panelChart.Width - 80;


                int chartHeight = 220;


                int startX = 40;

                int startY = 50;


                if (chartWidth <= 0 ||
                    chartHeight <= 0)
                {
                    return;
                }


                // -----------------------------------------
                // Calculate total
                // -----------------------------------------

                double total = 0;


                foreach (DataRow row in dt.Rows)
                {
                    if (row["TotalAmount"] ==
                        DBNull.Value)
                    {
                        continue;
                    }


                    double amount;


                    if (double.TryParse(
                        row["TotalAmount"].ToString(),
                        out amount))
                    {
                        if (amount > 0)
                        {
                            total += amount;
                        }
                    }
                }


                if (total <= 0)
                    return;


                // -----------------------------------------
                // Create points
                // -----------------------------------------

                PointF[] points =
                    new PointF[rowCount];


                for (int i = 0;
                     i < rowCount;
                     i++)
                {
                    double amount = 0;


                    if (dt.Rows[i]["TotalAmount"] !=
                        DBNull.Value)
                    {
                        double.TryParse(
                            dt.Rows[i]["TotalAmount"].ToString(),
                            out amount);
                    }


                    if (amount < 0)
                        amount = 0;


                    double percentage =
                        amount /
                        total *
                        100.0;


                    float x;


                    if (rowCount == 1)
                    {
                        x =
                            startX +
                            chartWidth / 2f;
                    }
                    else
                    {
                        x =
                            startX +
                            chartWidth /
                            (float)(rowCount - 1) *
                            i;
                    }


                    float y =
                        startY +
                        chartHeight -
                        (float)(
                            percentage /
                            100.0 *
                            chartHeight);


                    points[i] =
                        new PointF(
                            x,
                            y);
                }


                // -----------------------------------------
                // Drawing resources
                // -----------------------------------------

                using (Font font =
                       new Font(
                           "Segoe UI",
                           9,
                           FontStyle.Regular))
                using (Pen wavePen =
                       new Pen(
                           Color.Green,
                           3))
                using (SolidBrush fillBrush =
                       new SolidBrush(
                           Color.FromArgb(
                               100,
                               Color.Green)))
                using (SolidBrush pointBrush =
                       new SolidBrush(
                           Color.Green))
                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;


                    // -------------------------------------
                    // Multiple points
                    // -------------------------------------

                    if (points.Length > 1)
                    {
                        using (GraphicsPath path =
                               new GraphicsPath())
                        {
                            // Smooth curve
                            path.AddCurve(
                                points,
                                0.5f);


                            // Close right side
                            path.AddLine(
                                points[
                                    points.Length - 1].X,
                                points[
                                    points.Length - 1].Y,
                                points[
                                    points.Length - 1].X,
                                startY + chartHeight);


                            // Close bottom/left
                            path.AddLine(
                                points[0].X,
                                startY + chartHeight,
                                points[0].X,
                                points[0].Y);


                            // Fill
                            g.FillPath(
                                fillBrush,
                                path);


                            // Wave line
                            g.DrawPath(
                                wavePen,
                                path);
                        }
                    }
                    else
                    {
                        // -------------------------------------
                        // Single point
                        // -------------------------------------

                        g.FillEllipse(
                            pointBrush,
                            points[0].X - 5,
                            points[0].Y - 5,
                            10,
                            10);
                    }


                    // -----------------------------------------
                    // Labels
                    // -----------------------------------------

                    for (int i = 0;
                         i < rowCount;
                         i++)
                    {
                        DataRow row =
                            dt.Rows[i];


                        double amount = 0;


                        if (row["TotalAmount"] !=
                            DBNull.Value)
                        {
                            double.TryParse(
                                row["TotalAmount"].ToString(),
                                out amount);
                        }


                        double percentage =
                            amount /
                            total *
                            100.0;


                        string month =
                            row["Month"]?.ToString() ?? "";


                        if (month.Length > 3)
                        {
                            month =
                                month.Substring(0, 3);
                        }


                        float x =
                            points[i].X;


                        float y =
                            points[i].Y;


                        // Month
                        g.DrawString(
                            month,
                            font,
                            Brushes.Black,
                            x,
                            startY +
                            chartHeight +
                            5,
                            sf);


                        // Percentage
                        g.DrawString(
                            percentage.ToString("0.00") +
                            "%",
                            font,
                            Brushes.Black,
                            x,
                            y - 20,
                            sf);
                    }
                }
            }
            catch (Exception ex)
            {
               
            }
        }



        public bool CopyPanelToClipboard(Panel panel)
        {
            try
            {
                Bitmap bmp = new Bitmap(
                    panel.Width,
                    panel.Height
                );

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(panel.BackColor);

                    panel.DrawToBitmap(
                        bmp,
                        panel.ClientRectangle
                    );
                }

                Clipboard.SetImage(bmp);

                bmp.Dispose();

                return true;
            }
            catch
            {
                return false;
            }
        }



        /* 2026 */


    }
}
