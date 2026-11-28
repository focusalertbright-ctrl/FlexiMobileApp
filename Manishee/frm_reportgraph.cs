using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Manishee
{
    /// <summary>A summary row as graphed: its name, its value and its quantity.</summary>
    public sealed class ReportGraphPoint
    {
        public ReportGraphPoint(string label, double value, double quantity)
        {
            Label = label;
            Value = value;
            Quantity = quantity;
        }

        public string Label { get; private set; }
        public double Value { get; private set; }
        public double Quantity { get; private set; }
    }

    /// <summary>
    /// The graph of a summary report, as in the web version: one bar per row by value, or by quantity when the report has one;
    /// month / week / year rows in date order, rows by account, product, cost center or warehouse largest first with the rest
    /// past the top 15 added up as "Others (n)". Saved as an image (.png) or a PDF with the report's heading.
    /// </summary>
    public sealed class frm_reportgraph : Form
    {
        /// <summary>Bars by master past this many are added up as one "Others (n)" bar (web: VoucherReportChart.Top).</summary>
        public const int TopBars = 15;

        private readonly IList<ReportGraphPoint> points;
        private readonly bool byPeriod;
        private readonly bool hasQuantity;
        private readonly List<string> heading;
        private readonly string fileName;
        private readonly Chart chart = new Chart();
        private readonly RadioButton rbValue = new RadioButton();
        private readonly RadioButton rbQuantity = new RadioButton();

        /// <param name="heading">Company, report and view, period: the PDF's heading (the second line is the window's title).</param>
        /// <param name="fileName">The suggested file name, without extension.</param>
        public frm_reportgraph(IList<ReportGraphPoint> points, bool byPeriod, List<string> heading, string fileName)
        {
            this.points = points;
            this.byPeriod = byPeriod;
            this.hasQuantity = points.Any(p => p.Quantity != 0);
            this.heading = heading;
            this.fileName = fileName;
            BuildLayout();
            Draw();
        }

        /// <summary>The bars as drawn (screen and files alike).</summary>
        public static List<KeyValuePair<string, double>> Bars(IList<ReportGraphPoint> points, bool byPeriod, bool quantity)
        {
            List<KeyValuePair<string, double>> all = points.Select(p => new KeyValuePair<string, double>(p.Label, quantity ? p.Quantity : p.Value)).ToList();
            if (byPeriod)
                return all;
            all = all.OrderByDescending(p => p.Value).ToList();
            if (all.Count <= TopBars + 1)
                return all;
            List<KeyValuePair<string, double>> rest = all.Skip(TopBars).ToList();
            List<KeyValuePair<string, double>> bars = all.Take(TopBars).ToList();
            bars.Add(new KeyValuePair<string, double>("Others (" + rest.Count + ")", Math.Round(rest.Sum(p => p.Value), 3)));
            return bars;
        }

        private bool Quantity
        {
            get { return hasQuantity && rbQuantity.Checked; }
        }

        private void BuildLayout()
        {
            Text = heading.Count > 1 ? heading[1] + " - Graph" : "Graph";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1100, 650);
            MinimumSize = new Size(640, 400);
            Font = new Font("Segoe UI", 9F);
            KeyPreview = true;
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            Panel top = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(0, 95, 216), Padding = new Padding(8) };
            FlowLayoutPanel left = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false, BackColor = Color.Transparent };
            Label by = new Label { Text = "Graph by", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Margin = new Padding(3, 7, 8, 0) };
            rbValue.Text = "&Value";
            rbValue.Checked = true;
            rbQuantity.Text = "&Quantity";
            foreach (RadioButton rb in new[] { rbValue, rbQuantity })
            {
                rb.AutoSize = true;
                rb.ForeColor = Color.White;
                rb.Margin = new Padding(3, 5, 8, 0);
                rb.CheckedChanged += (s, e) => { if (((RadioButton)s).Checked) Draw(); };
            }
            rbQuantity.Visible = hasQuantity;
            left.Controls.AddRange(new Control[] { by, rbValue, rbQuantity });

            FlowLayoutPanel right = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.Transparent };
            right.Controls.Add(Button("Save &Image", SaveImage));
            right.Controls.Add(Button("Save &PDF", SavePdf));
            right.Controls.Add(Button("&Close", (s, e) => Close()));
            top.Controls.Add(right);
            top.Controls.Add(left);

            chart.Dock = DockStyle.Fill;
            chart.BackColor = Color.White;
            ChartArea area = new ChartArea("main");
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(225, 228, 232);
            area.AxisY.LabelStyle.Format = "#,##0";
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F);
            chart.ChartAreas.Add(area);
            chart.Titles.Add(new Title { Font = new Font("Segoe UI", 10F, FontStyle.Bold), Docking = Docking.Top });

            Controls.Add(chart);
            Controls.Add(top);
        }

        private static Button Button(string text, EventHandler click)
        {
            Button b = new Button
            {
                Text = text, AutoSize = true, BackColor = Color.White, FlatStyle = FlatStyle.Popup, Margin = new Padding(4, 0, 0, 0),
                Padding = new Padding(7, 0, 7, 0), Height = 30
            };
            b.Click += click;
            return b;
        }

        private void Draw()
        {
            List<KeyValuePair<string, double>> bars = Bars(points, byPeriod, Quantity);
            chart.Series.Clear();
            Series series = new Series(Quantity ? "Quantity" : "Value")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(13, 110, 253),
                IsValueShownAsLabel = bars.Count <= 31,
                LabelFormat = Quantity ? "#,##0.###" : "#,##0.00",
                Font = new Font("Segoe UI", 7.5F)
            };
            foreach (KeyValuePair<string, double> bar in bars)
            {
                int i = series.Points.AddXY(bar.Key, bar.Value);
                series.Points[i].ToolTip = bar.Key + ": " + bar.Value.ToString(Quantity ? "#,##0.###" : "#,##0.00", CultureInfo.InvariantCulture);
            }
            chart.Series.Add(series);
            // Scale the axis to these bars (switching Value / Quantity would otherwise keep the other scale).
            ChartArea area = chart.ChartAreas[0];
            area.AxisY.Minimum = double.NaN;
            area.AxisY.Maximum = double.NaN;
            area.AxisY.LabelStyle.Format = Quantity ? "#,##0.###" : "#,##0";
            area.RecalculateAxesScale();
            area.AxisX.LabelStyle.Angle = bars.Count > 8 ? -45 : 0;
            chart.Titles[0].Text = (heading.Count > 1 ? heading[1] : "") + (Quantity ? " (Quantity)" : " (Value)");
        }

        private string Suffix
        {
            get { return Quantity ? "-graph-quantity" : "-graph-value"; }
        }

        private void SaveImage(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "PNG Image (*.png)|*.png", FileName = fileName + Suffix, DefaultExt = "png", AddExtension = true })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    chart.SaveImage(sfd.FileName, ChartImageFormat.Png);
                    MessageBox.Show("Saved", "Manishee - Graph", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Not Saved: " + ex.Message, "Manishee - Graph", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>A4 landscape: the report's heading, the graph, and the printed-by footer (the web's graph PDF).</summary>
        private void SavePdf(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = fileName + Suffix, DefaultExt = "pdf", AddExtension = true })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    WritePdf(sfd.FileName);
                    MessageBox.Show("Saved", "Manishee - Graph", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Not Saved: " + ex.Message, "Manishee - Graph", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>The graph as shown (value or quantity) on an A4 landscape page under the report's heading.</summary>
        public void WritePdf(string path)
        {
                    const double margin = 28;
                    PdfDocument doc = new PdfDocument();
                    doc.Info.Title = heading.Count > 1 ? heading[1] : "Graph";
                    PdfPage page = doc.AddPage();
                    page.Size = PageSize.A4;
                    page.Orientation = PageOrientation.Landscape;
                    double width = page.Width.Point - 2 * margin, height = page.Height.Point;
                    using (XGraphics g = XGraphics.FromPdfPage(page))
                    {
                        double y = margin;
                        for (int i = 0; i < heading.Count; i++)
                        {
                            g.DrawString(heading[i] + (i == 1 ? (Quantity ? " · Quantity" : " · Value") : ""), ReportFileExport.Font(i == 0 ? 11 : 8.5, i == 0),
                                XBrushes.Black, new XPoint(margin, y + (i == 0 ? 11 : 9)));
                            y += i == 0 ? 16 : 12;
                        }
                        y += 6;
                        // The graph as on screen, fitted into the space left on the page (its proportions kept).
                        double boxHeight = height - y - margin - 16;
                        using (MemoryStream png = new MemoryStream())
                        {
                            chart.SaveImage(png, ChartImageFormat.Png);
                            png.Position = 0;
                            using (XImage image = XImage.FromStream(png))
                            {
                                double scale = Math.Min(width / image.PixelWidth, boxHeight / image.PixelHeight);
                                double w = image.PixelWidth * scale, h = image.PixelHeight * scale;
                                g.DrawImage(image, margin + (width - w) / 2, y, w, h);
                            }
                        }
                        ReportFileExport.Footer(g, margin, width, height, ReportTable.PrintedLine(), null);
                    }
                    doc.Save(path);
        }
    }
}
