using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Manishee
{
    /// <summary>
    /// Export (Excel / PDF / CSV) and Graph of the voucher report, as the web version has them: every row of the report with
    /// its column captions and totals; the graph of a summary view by value or quantity.
    /// </summary>
    public partial class frm_reportsetting_report
    {
        /// <summary>Columns the report reads but never shows or exports (as the Excel export leaves them out).</summary>
        private static readonly string[] HiddenExportColumns = { "fbid", "InvNoCodingTera", "fvchindex", "ffinid" };

        /// <summary>The summary views that have a graph, and the column (fl_reportvchcolumn.freportcolumn) naming each bar.</summary>
        private static readonly Dictionary<string, string> GraphViews = new Dictionary<string, string>
        {
            { "monthwise", "Date" }, { "weekwise", "Date" }, { "annualwise", "Date" },
            { "account1", "fdebitacc1" }, { "account2", "fcreditacc1" }, { "product", "fprodid1" },
            { "costcenter", "fcostcenter1" }, { "warehouse", "fwarehouse1" }
        };

        private ContextMenuStrip exportMenu;

        /// <summary>Export: a menu of Excel (.xlsx), PDF and CSV under the button.</summary>
        private void ShowExportMenu()
        {
            if (exportMenu == null)
            {
                exportMenu = new ContextMenuStrip { Font = new Font("Segoe UI", 9F) };
                exportMenu.Items.Add("Excel (.xlsx)", null, (s, e) => ExportAs("xlsx"));
                exportMenu.Items.Add("PDF", null, (s, e) => ExportAs("pdf"));
                exportMenu.Items.Add("CSV", null, (s, e) => ExportAs("csv"));
            }
            exportMenu.Show(btn_print, new Point(0, btn_print.Height));
        }

        private string ViewTitle()
        {
            return redbtn_voucherwise.Checked ? "Voucher Wise" : cmb_salpur.Text;
        }

        private string ExportFileName()
        {
            string name = new string((lbl_report.Text + "-" + ViewTitle()).Where(ch => char.IsLetterOrDigit(ch) || ch == '-').ToArray());
            return name + "-" + dt_frmdt.Value.ToString("yyyyMMdd") + "-" + dt_todate.Value.ToString("yyyyMMdd");
        }

        /// <summary>Company, report and view, period and row count: the heading of every export.</summary>
        private List<string> ExportHeading(int rows)
        {
            List<string> heading = new List<string>();
            try
            {
                string[] company = repsetting.comdetaile().Split(new[] { "<>" }, StringSplitOptions.RemoveEmptyEntries);
                if (company.Length > 0 && company[0].Trim().Length > 0)
                    heading.Add(company[0].Trim());
            }
            catch
            {
                // no company line
            }
            heading.Add(lbl_report.Text.Trim() + " · " + ViewTitle());
            heading.Add(dt_frmdt.Value.ToString("dd-MM-yyyy") + " to " + dt_todate.Value.ToString("dd-MM-yyyy")
                + (chk_suspend.Checked ? " · suspended only" : "") + " · " + rows + " row(s)");
            return heading;
        }

        private void ExportAs(string format)
        {
            DataTable dtfull = repvch.dtfull();
            if (dtfull == null || dtfull.Rows.Count == 0)
            {
                MessageBox.Show("No rows to export. Submit the report first.", "Manishee - " + lbl_report.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string filter = format == "pdf" ? "PDF (*.pdf)|*.pdf" : format == "csv" ? "CSV (*.csv)|*.csv" : "Excel Workbook (*.xlsx)|*.xlsx";
            using (SaveFileDialog sfd = new SaveFileDialog
            {
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                Filter = filter, DefaultExt = format, AddExtension = true, FileName = ExportFileName()
            })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK)
                    return;
                pictureBoxLoading.Visible = true;
                pictureBoxLoading.BringToFront();
                pictureBoxLoading.Refresh();
                Cursor = Cursors.WaitCursor;
                try
                {
                    ReportTable table = BuildReportTable(dtfull);
                    ReportFileExport.Save(table, sfd.FileName);
                    mfrmu1.StartPosition = FormStartPosition.CenterScreen;
                    mfrmu1.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    pictureBoxLoading.Visible = false;
                    Cursor = Cursors.Default;
                }
            }
        }

        /// <summary>
        /// Every row of the report (repvch.dtfull, not only the page on screen) with the grid's captions, and the totals as the
        /// Excel export makes them (coldesignstring with the export flag, then the screen's totals again).
        /// </summary>
        private ReportTable BuildReportTable(DataTable dtfull)
        {
            ReportTable table = new ReportTable();
            List<int> columns = new List<int>();
            for (int j = 0; j < dtfull.Columns.Count && j < dgv_repsetting.Columns.Count; j++)
            {
                string header = dgv_repsetting.Columns[j].HeaderText;
                if (HiddenExportColumns.Contains(header))
                    continue;
                columns.Add(j);
                table.Headers.Add(header);
                Type type = dtfull.Columns[j].DataType;
                table.Numeric.Add(type == typeof(double) || type == typeof(decimal) || type == typeof(float));
            }

            foreach (DataRow r in dtfull.Rows)
                table.Rows.Add(new ReportRow(columns.Select((j, c) => ReportTable.CellOf(r[j], table.Numeric[c])).ToList()));

            // The totals row, as btn_print (Export To Excel) builds it.
            dgv_tot.DataSource = null;
            DataTable totalTable = dtfull.Copy();
            totalTable.Clear();
            if (totalTable.Columns.Contains("SNO"))
                totalTable.Columns.Remove("SNO");
            if (!totalTable.Columns.Contains("Tot"))
                totalTable.Columns.Add("Tot", typeof(string)).SetOrdinal(0);
            totalTable.Rows.Add(totalTable.NewRow());
            dgv_tot.DataSource = totalTable;
            exportflg = 1;
            try
            {
                repvch.coldesignstring(dgv_repsetting, dgv_tot, voucherflg, exportflg, specificcolumn);
                table.Totals = new List<ReportCell>();
                for (int c = 0; c < table.Headers.Count; c++)
                {
                    ReportCell total = null;
                    if (c > 0 && table.Numeric[c] && dgv_tot.Rows.Count > 0)
                    {
                        foreach (DataGridViewColumn col in dgv_tot.Columns)
                        {
                            double n;
                            if (col.HeaderText == table.Headers[c] && dgv_tot.Rows[0].Cells[col.Index].Value != null
                                && ReportTable.TryNumber(dgv_tot.Rows[0].Cells[col.Index].Value.ToString(), out n))
                            {
                                total = new ReportCell(ReportTable.Format(n), n);
                                break;
                            }
                        }
                    }
                    table.Totals.Add(total);
                }
            }
            finally
            {
                exportflg = 0;
                try
                {
                    repvch.coldesignstring(dgv_repsetting, dgv_tot, voucherflg, exportflg, specificcolumn);
                }
                catch
                {
                    // the screen keeps its totals as they were
                }
            }

            table.Heading.AddRange(ExportHeading(table.Rows.Count));
            table.Printed = ReportTable.PrintedLine();
            return table;
        }

        /// <summary>Graph: the summary rows as bars, by value or quantity (the web version's graph of a summary view).</summary>
        private void btn_graph_Click(object sender, EventArgs e)
        {
            DataTable dtfull = repvch.dtfull();
            string labelColumn;
            if (redbtn_voucherwise.Checked || !GraphViews.TryGetValue(specificcolumn ?? "", out labelColumn))
            {
                MessageBox.Show("The graph is shown for the Summary views: MonthWIse, Weekly, Annually, Account1, Account2, Product, Costcenter and Warehouse.",
                    "Manishee - " + lbl_report.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dtfull == null || dtfull.Rows.Count == 0)
            {
                MessageBox.Show("No rows to show. Submit the report first.", "Manishee - " + lbl_report.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                // The report's columns are named by their captions (fl_reportvchcolumn.falies): find the label, net and quantity.
                Dictionary<string, string> captions = ReportColumnCaptions();
                Func<string, string> column = db =>
                {
                    string caption;
                    return captions.TryGetValue(db, out caption) && dtfull.Columns.Contains(caption) ? caption : null;
                };
                Func<DataColumn, bool> numeric = c => c.DataType == typeof(double) || c.DataType == typeof(decimal) || c.DataType == typeof(float);
                List<DataColumn> numbers = dtfull.Columns.Cast<DataColumn>()
                    .Where(c => numeric(c) && !HiddenExportColumns.Contains(c.ColumnName) && c.ColumnName != "SNO").ToList();

                string label = column(labelColumn) ?? dtfull.Columns.Cast<DataColumn>()
                    .Where(c => c.DataType == typeof(string) && !HiddenExportColumns.Contains(c.ColumnName)).Select(c => c.ColumnName).FirstOrDefault();
                string value = column("fscreenvalue16") ?? column("fscreenper16") ?? numbers.Select(c => c.ColumnName).LastOrDefault();
                string quantity = column("fqty");
                if (label == null || value == null)
                {
                    MessageBox.Show("This view has no amount column to graph (Report Settings).", "Manishee - " + lbl_report.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Func<DataRow, string, double> num = (r, c) =>
                {
                    double n;
                    if (c == null || r[c] == DBNull.Value) return 0;
                    return ReportTable.TryNumber(Convert.ToString(r[c], CultureInfo.InvariantCulture), out n) ? n : 0;
                };
                List<ReportGraphPoint> points = dtfull.Rows.Cast<DataRow>().Select(r =>
                {
                    string name = r[label] == DBNull.Value ? "" : Convert.ToString(r[label]).Trim();
                    return new ReportGraphPoint(name.Length > 0 ? name : "(none)", Math.Round(num(r, value), 2), quantity == null ? 0 : Math.Round(num(r, quantity), 3));
                }).ToList();

                bool byPeriod = labelColumn == "Date";
                using (frm_reportgraph graph = new frm_reportgraph(points, byPeriod, ExportHeading(points.Count), ExportFileName()))
                    graph.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Graph Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>The view's columns: database column → caption (the name of the report's column).</summary>
        private Dictionary<string, string> ReportColumnCaptions()
        {
            Dictionary<string, string> captions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            SqlConnection conn = connget.Getcompanyconnection();
            try
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(freportcolumn, ''), ISNULL(falies, '') FROM fl_reportvchcolumn WHERE fflg = @flg AND fcol2 = @view ORDER BY freportid", conn))
                {
                    cmd.Parameters.AddWithValue("@flg", voucherflg);
                    cmd.Parameters.AddWithValue("@view", specificcolumn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string db = reader.GetString(0).Trim(), alias = reader.GetString(1).Trim();
                            if (db.Length > 0 && !captions.ContainsKey(db))
                                captions[db] = alias.Length > 0 ? alias : db;
                        }
                    }
                }
            }
            finally
            {
                conn.Close();
            }
            return captions;
        }
    }
}
