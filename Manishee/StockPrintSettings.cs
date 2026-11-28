using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Manishee
{
    public class StockPrintSettings : IDisposable
    {
        // =========================================================
        // REPORT DATA
        // =========================================================

        private DataTable _dt;

        private List<string> _columns;
        private List<string> _headers;

        // Kept for compatibility with existing SetReportData().
        // Content-based sizing no longer depends on this list.
        private List<float> _sourceColumnWidths;

        private string _companyName;
        private string _companyAddress;

        private DateTime _fromDate;
        private DateTime _toDate;

        private string _productName;
        private string _warehouseName;
        private string _mobileno;

        // Label heading is printed AFTER Product and Warehouse
        private string _labelHeading;

        // =========================================================
        // PRINT SETTINGS
        // =========================================================

        private PaperKind _paperKind = PaperKind.A4;

        private bool _landscape = false;

        // Values are hundredths of an inch
        private int _marginLeft = 40;
        private int _marginRight = 40;
        private int _marginTop = 40;
        private int _marginBottom = 40;

        // =========================================================
        // PRINT STATE
        // =========================================================

        private int _currentRow = 0;
        private int _pageNumber = 1;

        private List<float> _columnWidths;

        private PrintDocument _document;

        // =========================================================
        // FONTS
        // =========================================================

        private readonly Font _companyFont =
            new Font(
                "Arial",
                14f,
                FontStyle.Bold);

        private readonly Font _addressFont =
            new Font(
                "Arial",
                9f,
                FontStyle.Regular);

        private readonly Font _headerFont =
            new Font(
                "Arial",
                9f,
                FontStyle.Bold);

        private readonly Font _bodyFont =
            new Font(
                "Arial",
                8.5f,
                FontStyle.Regular);

        private readonly Font _boldBodyFont =
            new Font(
                "Arial",
                8.5f,
                FontStyle.Bold);

        private readonly Font _footerFont =
            new Font(
                "Arial",
                8f,
                FontStyle.Regular);

        private readonly Font _labelHeadingFont =
            new Font(
                "Arial",
                11f,
                FontStyle.Bold);

        // =========================================================
        // CONSTANTS
        // =========================================================

        private const float FOOTER_HEIGHT = 30f;

        private const float ROW_PADDING = 4f;

        // Minimum width of a column
        private const float MIN_COLUMN_WIDTH = 30f;

        // Maximum width of a column
        private const float MAX_COLUMN_WIDTH = 160f;

        // Horizontal padding inside a cell
        private const float CELL_HORIZONTAL_PADDING = 12f;

        // Maximum number of rows inspected while calculating
        // preferred column widths.
        private const int WIDTH_CHECK_ROW_LIMIT = 100;

        private readonly Pen _borderPen =
            new Pen(
                Color.Black,
                0.7f);

        // =========================================================
        // PAPER OPTION
        // =========================================================

        private sealed class PaperOption
        {
            public string Name { get; }

            public PaperKind Kind { get; }

            public PaperOption(
                string name,
                PaperKind kind)
            {
                Name = name;
                Kind = kind;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        // =========================================================
        // MARGIN OPTION
        // =========================================================

        private sealed class MarginOption
        {
            public string Name { get; }

            public Margins Margins { get; }

            public MarginOption(
                string name,
                Margins margins)
            {
                Name = name;
                Margins = margins;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        // =========================================================
        // SET REPORT DATA
        // =========================================================

        public void SetReportData(
            DataTable dt,
            List<string> columns,
            List<string> headers,
            List<float> sourceColumnWidths,
            string companyName,
            string companyAddress,
            DateTime fromDate,
            DateTime toDate,
            string productName,
            string warehouseName,
            string labelHeading,
            String mobileno)
        {
            _dt = dt;

            _columns =
                columns != null
                    ? new List<string>(columns)
                    : new List<string>();

            _headers =
                headers != null
                    ? new List<string>(headers)
                    : new List<string>();

            _sourceColumnWidths =
                sourceColumnWidths != null
                    ? new List<float>(
                        sourceColumnWidths)
                    : new List<float>();

            _companyName =
                companyName ?? "";

            _companyAddress =
                PrepareAddress(
                    companyAddress);

            _mobileno =
                mobileno ?? "";

            _fromDate =
                fromDate;

            _toDate =
                toDate;

            _productName =
                productName ?? "";

            _warehouseName =
                warehouseName ?? "";

            _labelHeading =
                labelHeading ?? "";

            // Force recalculation whenever report data changes.
            _columnWidths = null;
        }

        // =========================================================
        // PREPARE ADDRESS
        // =========================================================

        private string PrepareAddress(
            string address)
        {
            if (string.IsNullOrWhiteSpace(
                address))
            {
                return "";
            }

            string text =
                address
                    .Replace("\r\n", "\n")
                    .Replace("\r", "\n");

            string[] lines =
                text
                    .Split('\n')
                    .Select(x => x.Trim())
                    .Where(
                        x =>
                            !string.IsNullOrWhiteSpace(x))
                    .ToArray();

            if (lines.Length == 0)
                return "";

            if (lines.Length <= 3)
            {
                return string.Join(
                    Environment.NewLine,
                    lines);
            }

            string line1 =
                lines[0];

            string line2 =
                lines[1];

            string line3 =
                string.Join(
                    " ",
                    lines.Skip(2));

            return line1 +
                   Environment.NewLine +
                   line2 +
                   Environment.NewLine +
                   line3;
        }

        // =========================================================
        // PAGE FORMAT DIALOG
        // =========================================================

        public bool ShowPageFormatDialog()
        {
            using (Form form =
                   new Form())
            {
                form.Text =
                    "Print Page Setup";

                form.StartPosition =
                    FormStartPosition.CenterParent;

                form.FormBorderStyle =
                    FormBorderStyle.FixedDialog;

                form.MaximizeBox =
                    false;

                form.MinimizeBox =
                    false;

                form.ShowInTaskbar =
                    false;

                form.ClientSize =
                    new Size(
                        400,
                        230);

                // =================================================
                // TITLE
                // =================================================

                Label lblTitle =
                    new Label();

                lblTitle.Text =
                    "Select Print Page Settings";

                lblTitle.Font =
                    new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Bold);

                lblTitle.Location =
                    new Point(
                        25,
                        15);

                lblTitle.Size =
                    new Size(
                        340,
                        25);

                form.Controls.Add(
                    lblTitle);

                // =================================================
                // PAPER SIZE
                // =================================================

                Label lblPaper =
                    new Label();

                lblPaper.Text =
                    "Paper Size:";

                lblPaper.Location =
                    new Point(
                        30,
                        55);

                lblPaper.Size =
                    new Size(
                        100,
                        25);

                form.Controls.Add(
                    lblPaper);

                ComboBox cmbPaper =
                    new ComboBox();

                cmbPaper.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cmbPaper.Location =
                    new Point(
                        140,
                        52);

                cmbPaper.Size =
                    new Size(
                        210,
                        25);

                form.Controls.Add(
                    cmbPaper);

                cmbPaper.Items.Add(
                    new PaperOption(
                        "A4",
                        PaperKind.A4));

                cmbPaper.Items.Add(
                    new PaperOption(
                        "A5",
                        PaperKind.A5));

                cmbPaper.Items.Add(
                    new PaperOption(
                        "Letter",
                        PaperKind.Letter));

                cmbPaper.Items.Add(
                    new PaperOption(
                        "Legal",
                        PaperKind.Legal));

                cmbPaper.Items.Add(
                    new PaperOption(
                        "B5",
                        PaperKind.B5));

                cmbPaper.Items.Add(
                    new PaperOption(
                        "Executive",
                        PaperKind.Executive));

                for (int i = 0;
                     i < cmbPaper.Items.Count;
                     i++)
                {
                    PaperOption option =
                        cmbPaper.Items[i]
                        as PaperOption;

                    if (option != null &&
                        option.Kind ==
                        _paperKind)
                    {
                        cmbPaper.SelectedIndex =
                            i;

                        break;
                    }
                }

                if (cmbPaper.SelectedIndex < 0)
                {
                    cmbPaper.SelectedIndex = 0;
                }

                // =================================================
                // ORIENTATION
                // =================================================

                Label lblOrientation =
                    new Label();

                lblOrientation.Text =
                    "Orientation:";

                lblOrientation.Location =
                    new Point(
                        30,
                        95);

                lblOrientation.Size =
                    new Size(
                        100,
                        25);

                form.Controls.Add(
                    lblOrientation);

                ComboBox cmbOrientation =
                    new ComboBox();

                cmbOrientation.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cmbOrientation.Location =
                    new Point(
                        140,
                        92);

                cmbOrientation.Size =
                    new Size(
                        210,
                        25);

                cmbOrientation.Items.Add(
                    "Portrait");

                cmbOrientation.Items.Add(
                    "Landscape");

                cmbOrientation.SelectedIndex =
                    _landscape
                        ? 1
                        : 0;

                form.Controls.Add(
                    cmbOrientation);

                // =================================================
                // MARGINS
                // =================================================

                Label lblMargin =
                    new Label();

                lblMargin.Text =
                    "Margins:";

                lblMargin.Location =
                    new Point(
                        30,
                        135);

                lblMargin.Size =
                    new Size(
                        100,
                        25);

                form.Controls.Add(
                    lblMargin);

                ComboBox cmbMargin =
                    new ComboBox();

                cmbMargin.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cmbMargin.Location =
                    new Point(
                        140,
                        132);

                cmbMargin.Size =
                    new Size(
                        210,
                        25);

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Normal",
                        new Margins(
                            40,
                            40,
                            40,
                            40)));

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Small",
                        new Margins(
                            25,
                            25,
                            25,
                            25)));

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Large",
                        new Margins(
                            70,
                            70,
                            70,
                            70)));

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Very Small",
                        new Margins(
                            10,
                            10,
                            10,
                            10)));

                int marginIndex = 0;

                if (_marginLeft == 25 &&
                    _marginRight == 25 &&
                    _marginTop == 25 &&
                    _marginBottom == 25)
                {
                    marginIndex = 1;
                }
                else if (_marginLeft == 70 &&
                         _marginRight == 70 &&
                         _marginTop == 70 &&
                         _marginBottom == 70)
                {
                    marginIndex = 2;
                }
                else if (_marginLeft == 10 &&
                         _marginRight == 10 &&
                         _marginTop == 10 &&
                         _marginBottom == 10)
                {
                    marginIndex = 3;
                }

                cmbMargin.SelectedIndex =
                    marginIndex;

                form.Controls.Add(
                    cmbMargin);

                // =================================================
                // OK
                // =================================================

                Button btnOK =
                    new Button();

                btnOK.Text =
                    "OK";

                btnOK.Location =
                    new Point(
                        190,
                        180);

                btnOK.Size =
                    new Size(
                        75,
                        30);

                btnOK.DialogResult =
                    DialogResult.OK;

                form.Controls.Add(
                    btnOK);

                // =================================================
                // CANCEL
                // =================================================

                Button btnCancel =
                    new Button();

                btnCancel.Text =
                    "Cancel";

                btnCancel.Location =
                    new Point(
                        275,
                        180);

                btnCancel.Size =
                    new Size(
                        75,
                        30);

                btnCancel.DialogResult =
                    DialogResult.Cancel;

                form.Controls.Add(
                    btnCancel);

                form.AcceptButton =
                    btnOK;

                form.CancelButton =
                    btnCancel;

                DialogResult result =
                    form.ShowDialog();

                if (result !=
                    DialogResult.OK)
                {
                    return false;
                }

                PaperOption selectedPaper =
                    cmbPaper.SelectedItem
                    as PaperOption;

                if (selectedPaper != null)
                {
                    _paperKind =
                        selectedPaper.Kind;
                }

                _landscape =
                    cmbOrientation.SelectedIndex ==
                    1;

                MarginOption selectedMargin =
                    cmbMargin.SelectedItem
                    as MarginOption;

                if (selectedMargin != null)
                {
                    _marginLeft =
                        selectedMargin.Margins.Left;

                    _marginRight =
                        selectedMargin.Margins.Right;

                    _marginTop =
                        selectedMargin.Margins.Top;

                    _marginBottom =
                        selectedMargin.Margins.Bottom;
                }

                // Paper/orientation/margin changes can change
                // printable width, so force recalculation.
                _columnWidths = null;

                return true;
            }
        }

        // =========================================================
        // CREATE PRINT DOCUMENT
        // =========================================================

        private PrintDocument CreatePrintDocument()
        {
            PrintDocument document =
                new PrintDocument();

            document.DefaultPageSettings.PaperSize =
                new PaperSize(
                    _paperKind.ToString(),
                    GetPaperWidth(
                        _paperKind),
                    GetPaperHeight(
                        _paperKind));

            document.DefaultPageSettings.Landscape =
                _landscape;

            document.DefaultPageSettings.Margins =
                new Margins(
                    _marginLeft,
                    _marginRight,
                    _marginTop,
                    _marginBottom);

            document.BeginPrint +=
                Document_BeginPrint;

            document.PrintPage +=
                Document_PrintPage;

            document.EndPrint +=
                Document_EndPrint;

            return document;
        }

        // =========================================================
        // PAPER WIDTH
        // =========================================================

        private int GetPaperWidth(
            PaperKind kind)
        {
            switch (kind)
            {
                case PaperKind.A4:
                    return 827;

                case PaperKind.A5:
                    return 583;

                case PaperKind.Letter:
                    return 850;

                case PaperKind.Legal:
                    return 850;

                case PaperKind.B5:
                    return 709;

                case PaperKind.Executive:
                    return 756;

                default:
                    return 827;
            }
        }

        // =========================================================
        // PAPER HEIGHT
        // =========================================================

        private int GetPaperHeight(
            PaperKind kind)
        {
            switch (kind)
            {
                case PaperKind.A4:
                    return 1169;

                case PaperKind.A5:
                    return 827;

                case PaperKind.Letter:
                    return 1100;

                case PaperKind.Legal:
                    return 1400;

                case PaperKind.B5:
                    return 1001;

                case PaperKind.Executive:
                    return 1092;

                default:
                    return 1169;
            }
        }

        // =========================================================
        // BEGIN PRINT
        // =========================================================

        private void Document_BeginPrint(
            object sender,
            PrintEventArgs e)
        {
            _currentRow = 0;

            _pageNumber = 1;

            _columnWidths = null;
        }

        // =========================================================
        // END PRINT
        // =========================================================

        private void Document_EndPrint(
            object sender,
            PrintEventArgs e)
        {
        }

        // =========================================================
        // PRINT PAGE
        // =========================================================

        private void Document_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            if (_dt == null ||
                _columns == null ||
                _headers == null)
            {
                e.HasMorePages = false;
                return;
            }

            Graphics g =
                e.Graphics;

            g.SmoothingMode =
                SmoothingMode.HighQuality;

            g.TextRenderingHint =
                System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle bounds =
                e.MarginBounds;

            float x =
                bounds.Left;

            float y =
                bounds.Top;

            float width =
                bounds.Width;

            float bottom =
                bounds.Bottom -
                FOOTER_HEIGHT;

            // =====================================================
            // CONTENT BASED COLUMN WIDTHS
            // =====================================================

            CalculateColumnWidths(
                g,
                width);

            // =====================================================
            // REPORT HEADER
            // =====================================================

            y =
                DrawReportHeader(
                    g,
                    x,
                    y,
                    width);

            // =====================================================
            // TABLE HEADER
            // =====================================================

            float headerHeight =
                CalculateHeaderHeight(
                    g);

            if (y + headerHeight >
                bottom)
            {
                DrawFooter(
                    g,
                    bounds);

                _pageNumber++;

                e.HasMorePages = true;

                return;
            }

            DrawTableHeader(
                g,
                x,
                y,
                headerHeight,
                width);

            y +=
                headerHeight;

            // =====================================================
            // DATA ROWS
            // =====================================================

            while (_currentRow <
                   _dt.Rows.Count)
            {
                DataRow row =
                    _dt.Rows[
                        _currentRow];

                float rowHeight =
                    CalculateRowHeight(
                        g,
                        row);

                if (y + rowHeight >
                    bottom)
                {
                    break;
                }

                DrawDataRow(
                    g,
                    x,
                    y,
                    row,
                    rowHeight,
                    width);

                y +=
                    rowHeight;

                _currentRow++;
            }

            // =====================================================
            // FOOTER
            // =====================================================

            DrawFooter(
                g,
                bounds);

            // =====================================================
            // MORE PAGES
            // =====================================================

            if (_currentRow <
                _dt.Rows.Count)
            {
                _pageNumber++;

                e.HasMorePages = true;
            }
            else
            {
                e.HasMorePages = false;
            }
        }

        // =========================================================
        // REPORT HEADER
        //
        // ORDER:
        //
        // Company
        // Address
        // Date
        // Product
        // Warehouse
        // Label Heading
        // =========================================================

        private float DrawReportHeader(
            Graphics g,
            float x,
            float y,
            float width)
        {
            // =====================================================
            // COMPANY NAME
            // =====================================================

            if (!string.IsNullOrWhiteSpace(
                _companyName))
            {
                RectangleF companyRect =
                    new RectangleF(
                        x,
                        y,
                        width,
                        24);

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.None;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    g.DrawString(
                        _companyName,
                        _companyFont,
                        Brushes.Black,
                        companyRect,
                        sf);
                }

                y += 28;
            }

            // =====================================================
            // COMPANY ADDRESS
            // =====================================================

            if (!string.IsNullOrWhiteSpace(
                _companyAddress))
            {
                float addressHeight =
                    52f;

                RectangleF addressRect =
                    new RectangleF(
                        x,
                        y,
                        width,
                        addressHeight);

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Near;

                    sf.Trimming =
                        StringTrimming.None;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    g.DrawString(
                        _companyAddress,
                        _addressFont,
                        Brushes.Black,
                        addressRect,
                        sf);
                }

                y += 55;
            }

            if (!string.IsNullOrWhiteSpace(
                _mobileno))
            {
                string productText =
                    "Mobile : " +
                    _mobileno;

                RectangleF productRect =
                    new RectangleF(
                        x,
                        y,
                        width,
                        22);

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.None;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    g.DrawString(
                        productText,
                        _addressFont,
                        Brushes.Black,
                        productRect,
                        sf);
                }

                y += 25;
            }



            // =====================================================
            // DATE
            // =====================================================

            string dateText =
                "From : " +
                _fromDate.ToString(
                    "dd-MM-yyyy") +
                "    To : " +
                _toDate.ToString(
                    "dd-MM-yyyy");

            RectangleF dateRect =
                new RectangleF(
                    x,
                    y,
                    width,
                    20);

            using (StringFormat sf =
                   new StringFormat())
            {
                sf.Alignment =
                    StringAlignment.Center;

                sf.LineAlignment =
                    StringAlignment.Center;

                sf.Trimming =
                    StringTrimming.None;

                sf.FormatFlags =
                    StringFormatFlags.LineLimit;

                g.DrawString(
                    dateText,
                    _addressFont,
                    Brushes.Black,
                    dateRect,
                    sf);
            }

            y += 23;

            // =====================================================
            // PRODUCT
            // =====================================================

            if (!string.IsNullOrWhiteSpace(
                _productName))
            {
                string productText =
                    "Product : " +
                    _productName;

                RectangleF productRect =
                    new RectangleF(
                        x,
                        y,
                        width,
                        22);

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.None;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    g.DrawString(
                        productText,
                        _headerFont,
                        Brushes.Black,
                        productRect,
                        sf);
                }

                y += 25;
            }

            // =====================================================
            // WAREHOUSE
            // =====================================================

            if (!string.IsNullOrWhiteSpace(
                _warehouseName))
            {
                string warehouseText =
                    "Warehouse : " +
                    _warehouseName;

                RectangleF warehouseRect =
                    new RectangleF(
                        x,
                        y,
                        width,
                        22);

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.None;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    g.DrawString(
                        warehouseText,
                        _headerFont,
                        Brushes.Black,
                        warehouseRect,
                        sf);
                }

                y += 25;
            }

            // =====================================================
            // LABEL HEADING
            //
            // IMPORTANT:
            // This is deliberately AFTER Product and Warehouse.
            // =====================================================

            if (!string.IsNullOrWhiteSpace(
                _labelHeading))
            {
                RectangleF labelRect =
                    new RectangleF(
                        x,
                        y,
                        width,
                        25);

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.None;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    g.DrawString(
                        _labelHeading,
                        _labelHeadingFont,
                        Brushes.Black,
                        labelRect,
                        sf);
                }

                y += 28;
            }

            // =====================================================
            // SPACE BEFORE TABLE
            // =====================================================

            return y + 5;
        }

        // =========================================================
        // CONTENT-BASED COLUMN WIDTHS
        //
        // This replaces the old _sourceColumnWidths based method.
        //
        // Algorithm:
        //
        // 1. Measure header.
        // 2. Measure first 100 rows.
        // 3. Use the largest measured value.
        // 4. Add cell padding.
        // 5. Clamp to MIN/MAX width.
        // 6. If too wide, shrink proportionally.
        // 7. If too narrow, distribute remaining space.
        // 8. Correct final total to exactly printable width.
        // =========================================================

        private void CalculateColumnWidths(
            Graphics graphics,
            float printableWidth)
        {
            if (_columns == null ||
                _columns.Count == 0)
            {
                _columnWidths =
                    new List<float>();

                return;
            }

            int count =
                _columns.Count;

            float[] widths =
                new float[count];

            float[] preferred =
                new float[count];

            float totalPreferred =
                0f;

            // =====================================================
            // 1. FIND PREFERRED WIDTH OF EACH COLUMN
            // =====================================================

            for (int c = 0;
                 c < count;
                 c++)
            {
                float width =
                    MIN_COLUMN_WIDTH;

                // =================================================
                // HEADER
                // =================================================

                string header =
                    c < _headers.Count
                        ? _headers[c] ?? ""
                        : "";

                if (string.IsNullOrWhiteSpace(
                    header))
                {
                    header = "";
                }

                SizeF headerSize =
                    graphics.MeasureString(
                        header,
                        _headerFont);

                width =
                    Math.Max(
                        width,
                        headerSize.Width +
                        CELL_HORIZONTAL_PADDING);

                // =================================================
                // DATA
                //
                // Check maximum 100 rows.
                // =================================================

                int checkCount =
                    Math.Min(
                        _dt != null
                            ? _dt.Rows.Count
                            : 0,
                        WIDTH_CHECK_ROW_LIMIT);

                for (int r = 0;
                     r < checkCount;
                     r++)
                {
                    DataRow row =
                        _dt.Rows[r];

                    string text =
                        GetDisplayValue(
                            row,
                            _columns[c],
                            c);

                    if (string.IsNullOrWhiteSpace(
                        text))
                    {
                        continue;
                    }

                    // =============================================
                    // TOTAL / SUBTOTAL
                    // =============================================

                    Font measureFont =
                        _bodyFont;

                    if (IsSubtotalRow(row))
                    {
                        measureFont =
                            _boldBodyFont;
                    }

                    SizeF size =
                        graphics.MeasureString(
                            text,
                            measureFont);

                    width =
                        Math.Max(
                            width,
                            size.Width +
                            CELL_HORIZONTAL_PADDING);
                }

                // =================================================
                // MAXIMUM COLUMN WIDTH
                // =================================================

                width =
                    Math.Min(
                        width,
                        MAX_COLUMN_WIDTH);

                // Safety
                if (width < MIN_COLUMN_WIDTH)
                {
                    width =
                        MIN_COLUMN_WIDTH;
                }

                preferred[c] =
                    width;

                totalPreferred +=
                    width;
            }

            // =====================================================
            // SPECIAL CASE
            //
            // If printable width is smaller than the absolute
            // minimum required width, distribute the printable
            // width proportionally.
            // =====================================================

            if (printableWidth <= 0)
            {
                _columnWidths =
                    preferred.ToList();

                return;
            }

            // =====================================================
            // 2. TABLE NEEDS TO SHRINK
            // =====================================================

            if (totalPreferred >
                printableWidth)
            {
                float scale =
                    printableWidth /
                    totalPreferred;

                for (int c = 0;
                     c < count;
                     c++)
                {
                    widths[c] =
                        preferred[c] *
                        scale;
                }
            }

            // =====================================================
            // 3. TABLE NEEDS TO GROW
            // =====================================================

            else
            {
                float extraSpace =
                    printableWidth -
                    totalPreferred;

                float extraPerColumn =
                    extraSpace /
                    count;

                for (int c = 0;
                     c < count;
                     c++)
                {
                    widths[c] =
                        preferred[c] +
                        extraPerColumn;
                }
            }

            // =====================================================
            // 4. FINAL CORRECTION
            //
            // Make sure the sum is exactly printableWidth.
            // =====================================================

            float currentTotal =
                0f;

            for (int c = 0;
                 c < count;
                 c++)
            {
                currentTotal +=
                    widths[c];
            }

            if (currentTotal > 0)
            {
                float correction =
                    printableWidth /
                    currentTotal;

                for (int c = 0;
                     c < count;
                     c++)
                {
                    widths[c] *=
                        correction;
                }
            }

            // =====================================================
            // SAVE RESULT
            // =====================================================

            _columnWidths =
                widths.ToList();
        }

        // =========================================================
        // TABLE START X
        // =========================================================

        private float GetTableStartX(
            float pageLeft,
            float pageWidth)
        {
            if (_columnWidths == null ||
                _columnWidths.Count == 0)
            {
                return pageLeft;
            }

            float totalWidth =
                _columnWidths.Sum();

            // Normally content-based calculation fills the complete
            // printable width. This keeps the centering logic for
            // any future situation where it does not.
            if (totalWidth < pageWidth)
            {
                return pageLeft +
                       ((pageWidth -
                         totalWidth) / 2f);
            }

            return pageLeft;
        }

        // =========================================================
        // HEADER HEIGHT
        // =========================================================

        private float CalculateHeaderHeight(
            Graphics g)
        {
            float maxHeight = 28f;

            if (_columnWidths == null)
                return maxHeight;

            for (int i = 0;
                 i < _headers.Count;
                 i++)
            {
                if (i >= _columnWidths.Count)
                    break;

                string header =
                    _headers[i] ?? "";

                float w =
                    _columnWidths[i] - 6;

                if (w < 10)
                    w = 10;

                SizeF size =
                    g.MeasureString(
                        header,
                        _headerFont,
                        new SizeF(
                            w,
                            200));

                float h =
                    size.Height + 8;

                if (h > maxHeight)
                    maxHeight = h;
            }

            if (maxHeight > 70)
                maxHeight = 70;

            return maxHeight;
        }

        // =========================================================
        // TABLE HEADER
        // =========================================================

        private void DrawTableHeader(
            Graphics g,
            float x,
            float y,
            float height,
            float pageWidth)
        {
            if (_columnWidths == null ||
                _columnWidths.Count == 0)
            {
                return;
            }

            float tableX =
                GetTableStartX(
                    x,
                    pageWidth);

            float currentX =
                tableX;

            for (int i = 0;
                 i < _columns.Count;
                 i++)
            {
                float width =
                    _columnWidths[i];

                RectangleF rect =
                    new RectangleF(
                        currentX,
                        y,
                        width,
                        height);

                // =================================================
                // WHITE BACKGROUND
                // =================================================

                using (Brush brush =
                       new SolidBrush(
                           Color.White))
                {
                    g.FillRectangle(
                        brush,
                        rect);
                }

                // =================================================
                // BORDER
                // =================================================

                g.DrawRectangle(
                    _borderPen,
                    rect.X,
                    rect.Y,
                    rect.Width,
                    rect.Height);

                // =================================================
                // HEADER TEXT
                // =================================================

                string header =
                    i < _headers.Count
                        ? _headers[i] ?? ""
                        : "";

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.None;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    g.DrawString(
                        header,
                        _headerFont,
                        Brushes.Black,
                        new RectangleF(
                            rect.X + 3,
                            rect.Y + 2,
                            rect.Width - 6,
                            rect.Height - 4),
                        sf);
                }

                currentX += width;
            }
        }

        // =========================================================
        // ROW HEIGHT
        // =========================================================

        private float CalculateRowHeight(
            Graphics g,
            DataRow row)
        {
            float maxHeight = 22f;

            bool subtotal =
                IsSubtotalRow(row);

            Font rowFont =
                subtotal
                    ? _boldBodyFont
                    : _bodyFont;

            if (_columnWidths == null)
                return maxHeight;

            for (int i = 0;
                 i < _columns.Count;
                 i++)
            {
                if (i >= _columnWidths.Count)
                    break;

                string text =
                    GetDisplayValue(
                        row,
                        _columns[i],
                        i);

                if (string.IsNullOrEmpty(
                    text))
                {
                    continue;
                }

                float width =
                    _columnWidths[i] - 6;

                if (width < 10)
                    width = 10;

                SizeF size =
                    g.MeasureString(
                        text,
                        rowFont,
                        new SizeF(
                            width,
                            500));

                float height =
                    size.Height +
                    ROW_PADDING;

                if (height > maxHeight)
                    maxHeight = height;
            }

            return maxHeight;
        }

        // =========================================================
        // DRAW DATA ROW
        // =========================================================

        private void DrawDataRow(
            Graphics g,
            float x,
            float y,
            DataRow row,
            float height,
            float pageWidth)
        {
            if (_columnWidths == null ||
                _columnWidths.Count == 0)
            {
                return;
            }

            float tableWidth =
                _columnWidths.Sum();

            if (tableWidth <= 0)
                return;

            float tableX =
                GetTableStartX(
                    x,
                    pageWidth);

            float currentX =
                tableX;

            bool subtotal =
                IsSubtotalRow(row);

            Font rowFont =
                subtotal
                    ? _boldBodyFont
                    : _bodyFont;

            for (int i = 0;
                 i < _columns.Count;
                 i++)
            {
                float width =
                    _columnWidths[i];

                RectangleF rect =
                    new RectangleF(
                        currentX,
                        y,
                        width,
                        height);

                // =================================================
                // WHITE BACKGROUND
                // =================================================

                g.FillRectangle(
                    Brushes.White,
                    rect);

                // =================================================
                // BORDER
                // =================================================

                g.DrawRectangle(
                    _borderPen,
                    rect.X,
                    rect.Y,
                    rect.Width,
                    rect.Height);

                // =================================================
                // VALUE
                // =================================================

                string text =
                    GetDisplayValue(
                        row,
                        _columns[i],
                        i);

                bool numeric =
                    IsNumericColumn(
                        _columns[i]);

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.None;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    if (numeric)
                    {
                        sf.Alignment =
                            StringAlignment.Far;
                    }
                    else
                    {
                        sf.Alignment =
                            StringAlignment.Center;
                    }

                    g.DrawString(
                        text,
                        rowFont,
                        Brushes.Black,
                        new RectangleF(
                            rect.X + 3,
                            rect.Y + 2,
                            rect.Width - 6,
                            rect.Height - 4),
                        sf);
                }

                currentX += width;
            }
        }

        // =========================================================
        // GET DISPLAY VALUE
        // =========================================================

        private string GetDisplayValue(
            DataRow row,
            string columnName,
            int printColumnIndex)
        {
            if (_dt == null ||
                !_dt.Columns.Contains(
                    columnName))
            {
                return "";
            }

            object value =
                row[columnName];

            if (value == null ||
                value == DBNull.Value)
            {
                return "";
            }

            int rowValue =
                GetRowValue(
                    row);

            // =====================================================
            // ROW = -3
            // ONLY VOUCHER IS DISPLAYED
            // =====================================================

            if (rowValue == -3)
            {
                if (!IsVoucherColumn(
                    columnName,
                    printColumnIndex))
                {
                    return "";
                }
            }

            // =====================================================
            // SERIAL NUMBER
            // =====================================================

            if (IsSerialNumberColumn(
                columnName,
                printColumnIndex))
            {
                return Convert.ToString(
                    value,
                    CultureInfo.InvariantCulture);
            }

            // =====================================================
            // DATE
            // =====================================================

            if (value is DateTime)
            {
                return ((DateTime)value)
                    .ToString(
                        "dd-MM-yyyy");
            }

            // =====================================================
            // NUMERIC
            // =====================================================

            if (IsNumericColumn(
                columnName))
            {
                decimal number;

                if (decimal.TryParse(
                    Convert.ToString(value),
                    out number))
                {
                    // Hide zero values on subtotal rows
                    if (number == 0 &&
                        IsSubtotalRow(row))
                    {
                        return "";
                    }

                    return number.ToString(
                        "#,##0.00",
                        CultureInfo.InvariantCulture);
                }
            }

            return Convert.ToString(
                value);
        }

        // =========================================================
        // GET ROW VALUE
        // =========================================================

        private int GetRowValue(
            DataRow row)
        {
            if (_dt == null ||
                !_dt.Columns.Contains("row"))
            {
                return 0;
            }

            object value =
                row["row"];

            if (value == null ||
                value == DBNull.Value)
            {
                return 0;
            }

            int result;

            if (int.TryParse(
                Convert.ToString(value),
                out result))
            {
                return result;
            }

            return 0;
        }

        // =========================================================
        // SERIAL NUMBER COLUMN
        // =========================================================

        private bool IsSerialNumberColumn(
            string columnName,
            int index)
        {
            string name =
                NormalizeText(
                    columnName);

            if (name == "sno" ||
                name == "serialno" ||
                name == "serialnumber")
            {
                return true;
            }

            return index == 0;
        }

        // =========================================================
        // NUMERIC COLUMN
        // =========================================================

        private bool IsNumericColumn(
            string columnName)
        {
            if (_dt == null ||
                !_dt.Columns.Contains(
                    columnName))
            {
                return false;
            }

            Type type =
                _dt.Columns[columnName]
                   .DataType;

            if (type == typeof(int) ||
                type == typeof(long) ||
                type == typeof(short) ||
                type == typeof(decimal) ||
                type == typeof(double) ||
                type == typeof(float))
            {
                return true;
            }

            string name =
                NormalizeText(
                    columnName);

            string[] numericNames =
            {
                "qty",
                "quantity",
                "rate",
                "amount",
                "value",
                "total",
                "tax",
                "discount",
                "balance",
                "stock",
                "opening",
                "closing"
            };

            return numericNames.Any(
                n => name.Contains(n));
        }

        // =========================================================
        // VOUCHER COLUMN
        // =========================================================

        private bool IsVoucherColumn(
            string columnName,
            int printColumnIndex)
        {
            string name =
                NormalizeText(
                    columnName);

            if (name.Contains("voucher"))
                return true;

            if (name.Contains("voucherno"))
                return true;

            if (name.Contains("invoice"))
                return true;

            if (name.Contains("invno"))
                return true;

            return false;
        }

        // =========================================================
        // SUBTOTAL
        // =========================================================

        private bool IsSubtotalRow(
            DataRow row)
        {
            if (row == null ||
                _dt == null)
            {
                return false;
            }

            // =====================================================
            // CHECK DISPLAYED COLUMNS FOR "SUB TOTAL"
            // =====================================================

            for (int i = 0;
                 i < _columns.Count;
                 i++)
            {
                string columnName =
                    _columns[i];

                if (!_dt.Columns.Contains(
                    columnName))
                {
                    continue;
                }

                object value =
                    row[columnName];

                if (value == null ||
                    value == DBNull.Value)
                {
                    continue;
                }

                string text =
                    Convert.ToString(
                        value)?.Trim();

                if (string.Equals(
                    text,
                    "Sub Total",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                if (string.Equals(
                    text,
                    "Total",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            int rowValue =
                GetRowValue(
                    row);

            if (rowValue < 0)
            {
                return true;
            }

            return false;
        }

        // =========================================================
        // NORMALIZE TEXT
        // =========================================================

        private string NormalizeText(
            string value)
        {
            if (string.IsNullOrWhiteSpace(
                value))
            {
                return "";
            }

            return new string(
                value
                    .ToLowerInvariant()
                    .Where(
                        char.IsLetterOrDigit)
                    .ToArray());
        }

        // =========================================================
        // FOOTER
        // =========================================================

        private void DrawFooter(
            Graphics g,
            Rectangle bounds)
        {
            float y =
                bounds.Bottom -
                FOOTER_HEIGHT;

            g.DrawLine(
                _borderPen,
                bounds.Left,
                y,
                bounds.Right,
                y);

            RectangleF rect =
                new RectangleF(
                    bounds.Left,
                    y + 5,
                    bounds.Width,
                    20);

            using (StringFormat sf =
                   new StringFormat())
            {
                sf.Alignment =
                    StringAlignment.Center;

                sf.LineAlignment =
                    StringAlignment.Center;

                sf.Trimming =
                    StringTrimming.None;

                g.DrawString(
                    "Page " +
                    _pageNumber,
                    _footerFont,
                    Brushes.Black,
                    rect,
                    sf);
            }
        }

        // =========================================================
        // PRINT
        // =========================================================

        public void Print()
        {
            using (PrintDocument document =
                   CreatePrintDocument())
            {
                document.Print();
            }
        }

        // =========================================================
        // PRINT DIALOG
        // =========================================================

        public void ShowPrintDialog(
            IWin32Window owner)
        {
            using (PrintDocument document =
                   CreatePrintDocument())
            {
                using (PrintDialog dialog =
                       new PrintDialog())
                {
                    dialog.Document =
                        document;

                    dialog.AllowSomePages =
                        true;

                    if (dialog.ShowDialog(
                        owner) ==
                        DialogResult.OK)
                    {
                        document.Print();
                    }
                }
            }
        }

        // =========================================================
        // PREVIEW
        // =========================================================

        public void ShowPreview(
            IWin32Window owner)
        {
            _document =
                CreatePrintDocument();

            try
            {
                using (PrintPreviewDialog preview =
                       new PrintPreviewDialog())
                {
                    preview.Document =
                        _document;

                    preview.WindowState =
                        FormWindowState.Maximized;

                    preview.ShowDialog(
                        owner);
                }
            }
            finally
            {
                if (_document != null)
                {
                    _document.Dispose();

                    _document = null;
                }
            }
        }

        // =========================================================
        // DISPOSE
        // =========================================================

        public void Dispose()
        {
            if (_document != null)
            {
                _document.Dispose();

                _document = null;
            }

            if (_companyFont != null)
                _companyFont.Dispose();

            if (_addressFont != null)
                _addressFont.Dispose();

            if (_headerFont != null)
                _headerFont.Dispose();

            if (_bodyFont != null)
                _bodyFont.Dispose();

            if (_boldBodyFont != null)
                _boldBodyFont.Dispose();

            if (_footerFont != null)
                _footerFont.Dispose();

            if (_labelHeadingFont != null)
                _labelHeadingFont.Dispose();

            if (_borderPen != null)
                _borderPen.Dispose();
        }
    }
}
