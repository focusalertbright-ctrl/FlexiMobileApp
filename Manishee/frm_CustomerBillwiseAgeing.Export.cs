using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Manishee
{
    /// <summary>
    /// Export (Excel / PDF / CSV) of the Receivables / Payables ageing, as the web version has it: every row with the
    /// "Sub Total" and "Total" rows bold, under the company, the report, the party and the period.
    /// </summary>
    public partial class frm_CustomerBillwiseAgeing
    {
        /// <summary>The columns the screen hides and the Excel export leaves out.</summary>
        private static readonly string[] HiddenAgeingColumns = { "Voucherno", "Vindex", "fid", "fcusid", "SortNo", "fbrefid" };

        private ContextMenuStrip exportMenu;

        private void ShowExportMenu()
        {
            if (exportMenu == null)
            {
                exportMenu = new ContextMenuStrip { Font = new Font("Segoe UI", 9F) };
                exportMenu.Items.Add("Excel (.xlsx)", null, (s, e) => ExportAgeingAs("xlsx"));
                exportMenu.Items.Add("PDF", null, (s, e) => ExportAgeingAs("pdf"));
                exportMenu.Items.Add("CSV", null, (s, e) => ExportAgeingAs("csv"));
            }
            exportMenu.Show(btn_print, new Point(0, btn_print.Height));
        }

        private void ExportAgeingAs(string format)
        {
            if (dtstock1 == null || dtstock1.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string title = string.IsNullOrWhiteSpace(LabelHeading) ? "Customer Billwise Ageing" : LabelHeading.Trim();
            string filter = format == "pdf" ? "PDF (*.pdf)|*.pdf" : format == "csv" ? "CSV (*.csv)|*.csv" : "Excel Workbook (*.xlsx)|*.xlsx";
            using (SaveFileDialog sfd = new SaveFileDialog
            {
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                Filter = filter, DefaultExt = format, AddExtension = true,
                FileName = title.Replace(" ", "") + "-" + dt_frmdt.Value.ToString("yyyyMMdd") + "-" + dt_todate.Value.ToString("yyyyMMdd")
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
                    ReportFileExport.Save(BuildAgeingTable(title), sfd.FileName);
                    mfrmu1.StartPosition = FormStartPosition.CenterScreen;
                    mfrmu1.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export Error:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    pictureBoxLoading.Visible = false;
                    Cursor = Cursors.Default;
                }
            }
        }

        /// <summary>Every row of the report as loaded (dtstock1, not only the page on screen).</summary>
        private ReportTable BuildAgeingTable(string title)
        {
            ReportTable table = new ReportTable();
            List<DataColumn> columns = dtstock1.Columns.Cast<DataColumn>().Where(c => !HiddenAgeingColumns.Contains(c.ColumnName)).ToList();
            foreach (DataColumn c in columns)
            {
                table.Headers.Add(c.ColumnName);
                table.Numeric.Add(c.DataType == typeof(decimal) || c.DataType == typeof(double) || c.DataType == typeof(float));
            }
            foreach (DataRow r in dtstock1.Rows)
            {
                string sno = dtstock1.Columns.Contains("SNO") ? Convert.ToString(r["SNO"]).Trim() : "";
                table.Rows.Add(new ReportRow(columns.Select((c, i) => ReportTable.CellOf(r[c], table.Numeric[i])).ToList(), sno == "Sub Total" || sno == "Total"));
            }

            string company = "";
            try
            {
                DataTable dt2 = icommon.CompanyReports();
                if (dt2 != null && dt2.Rows.Count > 0)
                    company = dt2.Rows[0]["companyname"].ToString().Trim();
            }
            catch
            {
                company = "";
            }
            if (company.Length > 0)
                table.Heading.Add(company);
            table.Heading.Add(title);
            table.Heading.Add((lbl_customername.Text.Trim() + ": " + cmb_customer.Text.Trim()) + " · "
                + dt_frmdt.Value.ToString("dd-MM-yyyy") + " to " + dt_todate.Value.ToString("dd-MM-yyyy") + " · " + table.Rows.Count + " row(s)");
            table.Printed = ReportTable.PrintedLine();
            return table;
        }
    }
}
