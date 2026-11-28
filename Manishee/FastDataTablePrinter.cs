using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Manishee
{
    public class FastDataTablePrinter : IDisposable
    {
        // =========================================================
        // DATA
        // =========================================================

        private DataTable _dt;

        private List<string> _headers;
        private List<int> _exportColumns;
        private object[] _totalValues;

        private string _reportName;

        private string _companyName;
        private string _address;
        private string _mobile;
        private string _reportDate;

        // =========================================================
        // PRINT SETTINGS
        // =========================================================

        private bool _landscape;
        private PaperKind _paperKind;

        private Margins _margins =
            new Margins(30, 30, 30, 30);

        // =========================================================
        // PRINT OBJECTS
        // =========================================================

        private PrintDocument _printDocument;
        private PrintPreviewDialog _previewDialog;

        // =========================================================
        // CACHE
        // =========================================================

        private List<string[]> _cachedRows;

        private string[] _cachedTotal;

        private float[] _columnWidths;

        private int _currentRow;

        private int _pageNumber;

        // =========================================================
        // FONTS
        // =========================================================

        private readonly Font _companyFont =
            new Font(
                "Segoe UI",
                10,
                FontStyle.Bold);

        private readonly Font _normalFont =
            new Font(
                "Segoe UI",
                7.5f,
                FontStyle.Regular);

        private readonly Font _headerFont =
            new Font(
                "Segoe UI",
                7.5f,
                FontStyle.Bold);

        private readonly Font _totalFont =
            new Font(
                "Segoe UI",
                7.5f,
                FontStyle.Bold);

        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public FastDataTablePrinter(
            DataTable dt,
            string reportName,
            List<string> headers,
            List<int> exportColumns,
            object[] totalValues,
            string comname,
            string address,
            string mobile,
            string reportDate,
            PaperKind paperKind,
            bool landscape)
        {
            _dt = dt;

            _reportName =
                reportName ?? "";

            _headers =
                headers ?? new List<string>();

            _exportColumns =
                exportColumns ?? new List<int>();

            _totalValues =
                totalValues;

            _companyName =
                comname ?? "";

            _address =
                address ?? "";

            _mobile =
                mobile ?? "";

            _reportDate =
                reportDate ?? "";

            _paperKind =
                paperKind;

            _landscape =
                landscape;

            _cachedRows =
                new List<string[]>();

            _cachedTotal =
                new string[
                    _exportColumns.Count];

            BuildCache();
        }

        // =========================================================
        // PROPERTIES
        // =========================================================

        public PaperKind PaperKind
        {
            get
            {
                return _paperKind;
            }
            set
            {
                _paperKind = value;
            }
        }

        public bool Landscape
        {
            get
            {
                return _landscape;
            }
            set
            {
                _landscape = value;
            }
        }

        // =========================================================
        // SET PAGE FORMAT
        // =========================================================

        public void SetPageFormat(
            PaperKind paperKind,
            bool landscape)
        {
            _paperKind =
                paperKind;

            _landscape =
                landscape;
        }

        // =========================================================
        // SET A4 PORTRAIT
        // =========================================================

        public void SetA4Portrait()
        {
            _paperKind =
                PaperKind.A4;

            _landscape =
                false;
        }

        // =========================================================
        // SET A4 LANDSCAPE
        // =========================================================

        public void SetA4Landscape()
        {
            _paperKind =
                PaperKind.A4;

            _landscape =
                true;
        }

        // =========================================================
        // SET A5 PORTRAIT
        // =========================================================

        public void SetA5Portrait()
        {
            _paperKind =
                PaperKind.A5;

            _landscape =
                false;
        }

        // =========================================================
        // SET A5 LANDSCAPE
        // =========================================================

        public void SetA5Landscape()
        {
            _paperKind =
                PaperKind.A5;

            _landscape =
                true;
        }

        // =========================================================
        // SET MARGINS
        // =========================================================

        public void SetMargins(
            int left,
            int right,
            int top,
            int bottom)
        {
            _margins =
                new Margins(
                    left,
                    right,
                    top,
                    bottom);
        }

        // =========================================================
        // BUILD CACHE
        // =========================================================

        private void BuildCache()
        {
            if (_dt == null)
                return;

            // =====================================================
            // DATA CACHE
            // =====================================================

            foreach (DataRow row in _dt.Rows)
            {
                string[] values =
                    new string[
                        _exportColumns.Count];

                for (int c = 0;
                     c < _exportColumns.Count;
                     c++)
                {
                    int sourceColumn =
                        _exportColumns[c];

                    if (sourceColumn < 0 ||
                        sourceColumn >=
                        _dt.Columns.Count)
                    {
                        values[c] = "";
                        continue;
                    }

                    object value =
                        row[sourceColumn];

                    values[c] =
                        FormatValue(
                            value,
                            _dt.Columns[
                                sourceColumn]);
                }

                _cachedRows.Add(values);
            }

            // =====================================================
            // TOTAL CACHE
            // =====================================================

            for (int c = 0;
                 c < _exportColumns.Count;
                 c++)
            {
                object value = null;

                if (_totalValues != null &&
                    c < _totalValues.Length)
                {
                    value =
                        _totalValues[c];
                }

                int sourceColumn =
                    _exportColumns[c];

                if (sourceColumn >= 0 &&
                    sourceColumn <
                    _dt.Columns.Count)
                {
                    _cachedTotal[c] =
                        FormatValue(
                            value,
                            _dt.Columns[
                                sourceColumn]);
                }
                else
                {
                    _cachedTotal[c] = "";
                }
            }
        }

        // =========================================================
        // FORMAT VALUE
        // =========================================================

        private string FormatValue(
            object value,
            DataColumn column)
        {
            if (value == null ||
                value == DBNull.Value)
            {
                return "";
            }

            Type type =
                column.DataType;

            // =====================================================
            // DATE
            // =====================================================

            if (type == typeof(DateTime))
            {
                return Convert
                    .ToDateTime(value)
                    .ToString(
                        "dd/MM/yyyy");
            }

            // =====================================================
            // DECIMAL
            // =====================================================

            if (type == typeof(decimal))
            {
                return Convert
                    .ToDecimal(value)
                    .ToString(
                        "N2",
                        CultureInfo.InvariantCulture);
            }

            // =====================================================
            // DOUBLE
            // =====================================================

            if (type == typeof(double))
            {
                return Convert
                    .ToDouble(value)
                    .ToString(
                        "N2",
                        CultureInfo.InvariantCulture);
            }

            // =====================================================
            // FLOAT
            // =====================================================

            if (type == typeof(float))
            {
                return Convert
                    .ToSingle(value)
                    .ToString(
                        "N2",
                        CultureInfo.InvariantCulture);
            }

            // =====================================================
            // INTEGER
            // =====================================================

            if (type == typeof(int) ||
                type == typeof(long) ||
                type == typeof(short) ||
                type == typeof(byte))
            {
                return value.ToString();
            }

            return value.ToString();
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
                    FormStartPosition.CenterScreen;

                form.FormBorderStyle =
                    FormBorderStyle.FixedDialog;

                form.MaximizeBox =
                    false;

                form.MinimizeBox =
                    false;

                form.ShowInTaskbar =
                    false;

                form.ClientSize =
                    new Size(400, 230);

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
                    new Point(25, 15);

                lblTitle.Size =
                    new Size(340, 25);

                form.Controls.Add(lblTitle);

                // =================================================
                // PAPER SIZE LABEL
                // =================================================

                Label lblPaper =
                    new Label();

                lblPaper.Text =
                    "Paper Size:";

                lblPaper.Location =
                    new Point(30, 55);

                lblPaper.Size =
                    new Size(100, 25);

                form.Controls.Add(lblPaper);

                // =================================================
                // PAPER SIZE COMBO
                // =================================================

                ComboBox cmbPaper =
                    new ComboBox();

                cmbPaper.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cmbPaper.Location =
                    new Point(140, 52);

                cmbPaper.Size =
                    new Size(210, 25);

                form.Controls.Add(cmbPaper);

                // =================================================
                // PAPER OPTIONS
                // =================================================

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

                // =================================================
                // SELECT CURRENT PAPER
                // =================================================

                for (int i = 0;
                     i < cmbPaper.Items.Count;
                     i++)
                {
                    PaperOption option =
                        (PaperOption)
                        cmbPaper.Items[i];

                    if (option.Kind ==
                        _paperKind)
                    {
                        cmbPaper.SelectedIndex =
                            i;

                        break;
                    }
                }

                if (cmbPaper.SelectedIndex < 0)
                {
                    cmbPaper.SelectedIndex =
                        0;
                }

                // =================================================
                // ORIENTATION LABEL
                // =================================================

                Label lblOrientation =
                    new Label();

                lblOrientation.Text =
                    "Orientation:";

                lblOrientation.Location =
                    new Point(30, 95);

                lblOrientation.Size =
                    new Size(100, 25);

                form.Controls.Add(
                    lblOrientation);

                // =================================================
                // ORIENTATION COMBO
                // =================================================

                ComboBox cmbOrientation =
                    new ComboBox();

                cmbOrientation.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cmbOrientation.Location =
                    new Point(140, 92);

                cmbOrientation.Size =
                    new Size(210, 25);

                cmbOrientation.Items.Add(
                    "Portrait");

                cmbOrientation.Items.Add(
                    "Landscape");

                cmbOrientation.SelectedIndex =
                    _landscape ? 1 : 0;

                form.Controls.Add(
                    cmbOrientation);

                // =================================================
                // MARGIN LABEL
                // =================================================

                Label lblMargin =
                    new Label();

                lblMargin.Text =
                    "Margins:";

                lblMargin.Location =
                    new Point(30, 135);

                lblMargin.Size =
                    new Size(100, 25);

                form.Controls.Add(
                    lblMargin);

                // =================================================
                // MARGIN COMBO
                // =================================================

                ComboBox cmbMargin =
                    new ComboBox();

                cmbMargin.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cmbMargin.Location =
                    new Point(140, 132);

                cmbMargin.Size =
                    new Size(210, 25);

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Normal",
                        new Margins(
                            30,
                            30,
                            30,
                            30)));

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Small",
                        new Margins(
                            15,
                            15,
                            15,
                            15)));

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Large",
                        new Margins(
                            60,
                            60,
                            60,
                            60)));

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Very Small",
                        new Margins(
                            5,
                            5,
                            5,
                            5)));

                cmbMargin.SelectedIndex =
                    0;

                form.Controls.Add(
                    cmbMargin);

                // =================================================
                // OK BUTTON
                // =================================================

                Button btnOK =
                    new Button();

                btnOK.Text =
                    "OK";

                btnOK.Location =
                    new Point(190, 180);

                btnOK.Size =
                    new Size(75, 30);

                btnOK.DialogResult =
                    DialogResult.OK;

                form.Controls.Add(
                    btnOK);

                // =================================================
                // CANCEL BUTTON
                // =================================================

                Button btnCancel =
                    new Button();

                btnCancel.Text =
                    "Cancel";

                btnCancel.Location =
                    new Point(275, 180);

                btnCancel.Size =
                    new Size(75, 30);

                btnCancel.DialogResult =
                    DialogResult.Cancel;

                form.Controls.Add(
                    btnCancel);

                // =================================================
                // DEFAULT BUTTONS
                // =================================================

                form.AcceptButton =
                    btnOK;

                form.CancelButton =
                    btnCancel;

                // =================================================
                // SHOW
                // =================================================

                DialogResult result =
                    form.ShowDialog();

                if (result !=
                    DialogResult.OK)
                {
                    return false;
                }

                // =================================================
                // SAVE PAPER SIZE
                // =================================================

                PaperOption selectedPaper =
                    cmbPaper.SelectedItem
                    as PaperOption;

                if (selectedPaper != null)
                {
                    _paperKind =
                        selectedPaper.Kind;
                }

                // =================================================
                // SAVE ORIENTATION
                // =================================================

                _landscape =
                    cmbOrientation
                        .SelectedIndex == 1;

                // =================================================
                // SAVE MARGINS
                // =================================================

                MarginOption selectedMargin =
                    cmbMargin.SelectedItem
                    as MarginOption;

                if (selectedMargin != null)
                {
                    _margins =
                        selectedMargin.Margins;
                }

                return true;
            }
        }

        // =========================================================
        // PAPER OPTION CLASS
        // =========================================================

        private class PaperOption
        {
            public string Name { get; }

            public PaperKind Kind { get; }

            public PaperOption(
                string name,
                PaperKind kind)
            {
                Name =
                    name;

                Kind =
                    kind;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        // =========================================================
        // MARGIN OPTION CLASS
        // =========================================================

        private class MarginOption
        {
            public string Name { get; }

            public Margins Margins { get; }

            public MarginOption(
                string name,
                Margins margins)
            {
                Name =
                    name;

                Margins =
                    margins;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        // =========================================================
        // CREATE PRINT DOCUMENT
        // =========================================================

        private void CreatePrintDocument()
        {
            _currentRow = 0;

            _pageNumber = 0;

            _printDocument =
                new PrintDocument();

            _printDocument.DocumentName =
                "Report";

            // =====================================================
            // PAGE SETTINGS
            // =====================================================

            ApplyPageSettings();

            // =====================================================
            // EVENTS
            // =====================================================

            _printDocument.BeginPrint +=
                PrintDocument_BeginPrint;

            _printDocument.PrintPage +=
                PrintDocument_PrintPage;

            _printDocument.EndPrint +=
                PrintDocument_EndPrint;
        }

        // =========================================================
        // APPLY PAGE SETTINGS
        // =========================================================

        private void ApplyPageSettings()
        {
            if (_printDocument == null)
                return;

            PaperSize paperSize =
                GetPaperSize(
                    _paperKind);

            if (paperSize != null)
            {
                _printDocument
                    .DefaultPageSettings
                    .PaperSize =
                    paperSize;
            }

            _printDocument
                .DefaultPageSettings
                .Landscape =
                _landscape;

            _printDocument
                .DefaultPageSettings
                .Margins =
                _margins;
        }

        // =========================================================
        // GET PAPER SIZE
        // =========================================================

        private PaperSize GetPaperSize(
            PaperKind kind)
        {
            if (_printDocument != null)
            {
                foreach (PaperSize ps in
                    _printDocument
                        .PrinterSettings
                        .PaperSizes)
                {
                    if (ps.Kind == kind)
                    {
                        return ps;
                    }
                }
            }

            // =====================================================
            // A4 FALLBACK
            // =====================================================

            if (kind == PaperKind.A4)
            {
                return new PaperSize(
                    "A4",
                    827,
                    1169);
            }

            // =====================================================
            // A5 FALLBACK
            // =====================================================

            if (kind == PaperKind.A5)
            {
                return new PaperSize(
                    "A5",
                    583,
                    827);
            }

            // =====================================================
            // LETTER FALLBACK
            // =====================================================

            if (kind == PaperKind.Letter)
            {
                return new PaperSize(
                    "Letter",
                    850,
                    1100);
            }

            // =====================================================
            // LEGAL FALLBACK
            // =====================================================

            if (kind == PaperKind.Legal)
            {
                return new PaperSize(
                    "Legal",
                    850,
                    1400);
            }

            // =====================================================
            // DEFAULT
            // =====================================================

            return new PaperSize(
                kind.ToString(),
                827,
                1169);
        }

        // =========================================================
        // SHOW PREVIEW
        // =========================================================

        public void ShowPreview()
        {
            CreatePrintDocument();

            _previewDialog =
                new PrintPreviewDialog();

            _previewDialog.Document =
                _printDocument;

            _previewDialog.WindowState =
                FormWindowState.Maximized;

            _previewDialog.StartPosition =
                FormStartPosition.CenterScreen;

            _previewDialog.UseAntiAlias =
                true;

            _previewDialog.ShowDialog();
        }

        // =========================================================
        // SHOW PAGE FORMAT THEN PREVIEW
        // =========================================================

        public void ShowPreviewWithPageSetup()
        {
            if (!ShowPageFormatDialog())
            {
                return;
            }

            ShowPreview();
        }

        // =========================================================
        // PRINT WITH DIALOG
        // =========================================================

        public bool PrintWithDialog()
        {
            CreatePrintDocument();

            using (PrintDialog dlg =
                   new PrintDialog())
            {
                dlg.Document =
                    _printDocument;

                dlg.AllowSomePages =
                    true;

                dlg.AllowSelection =
                    false;

                dlg.UseEXDialog =
                    true;

                DialogResult result =
                    dlg.ShowDialog();

                if (result ==
                    DialogResult.OK)
                {
                    ApplyPageSettings();

                    _printDocument.Print();

                    return true;
                }
            }

            return false;
        }

        // =========================================================
        // PAGE SETUP + PRINT DIALOG
        // =========================================================

        public bool PageSetupAndPrint()
        {
            if (!ShowPageFormatDialog())
            {
                return false;
            }

            return PrintWithDialog();
        }

        // =========================================================
        // DIRECT PRINT
        // =========================================================

        public void Print()
        {
            CreatePrintDocument();

            _printDocument.Print();
        }

        // =========================================================
        // BEGIN PRINT
        // =========================================================

        private void PrintDocument_BeginPrint(
            object sender,
            PrintEventArgs e)
        {
            _currentRow = 0;

            _pageNumber = 0;
        }

        // =========================================================
        // END PRINT
        // =========================================================

        private void PrintDocument_EndPrint(
            object sender,
            PrintEventArgs e)
        {
            _currentRow = 0;
        }

        // =========================================================
        // PRINT PAGE
        // =========================================================

        private void PrintDocument_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            Graphics g =
                e.Graphics;

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            g.TextRenderingHint =
                TextRenderingHint.ClearTypeGridFit;

            Rectangle bounds =
                e.MarginBounds;

            _pageNumber++;

            // =====================================================
            // REPORT HEADER
            // =====================================================

            int y =
                DrawReportHeader(
                    g,
                    bounds);

            // =====================================================
            // COLUMN WIDTHS
            // =====================================================

            CalculateColumnWidths(
                g,
                bounds.Width);

            // =====================================================
            // TABLE HEADER
            // =====================================================

            int headerHeight =
                DrawTableHeader(
                    g,
                    bounds.Left,
                    y,
                    bounds.Width);

            y += headerHeight;

            // =====================================================
            // FOOTER / TOTAL SPACE
            // =====================================================

            int footerHeight = 25;

            int totalHeight = 25;

            // =====================================================
            // DATA ROWS
            // =====================================================

            while (_currentRow <
                   _cachedRows.Count)
            {
                string[] row =
                    _cachedRows[
                        _currentRow];

                int rowHeight =
                    CalculateRowHeight(
                        g,
                        row);

                if (y + rowHeight >
                    bounds.Bottom -
                    footerHeight -
                    totalHeight)
                {
                    break;
                }

                DrawDataRow(
                    g,
                    bounds.Left,
                    y,
                    row,
                    rowHeight);

                y += rowHeight;

                _currentRow++;
            }

            // =====================================================
            // TOTAL
            // =====================================================

            bool lastPage =
                _currentRow >=
                _cachedRows.Count;

            if (lastPage)
            {
                if (y + totalHeight <=
                    bounds.Bottom -
                    footerHeight)
                {
                    DrawTotalRow(
                        g,
                        bounds.Left,
                        y,
                        bounds.Width,
                        totalHeight);
                }
            }

            // =====================================================
            // FOOTER
            // =====================================================

            DrawFooter(
                g,
                bounds);

            // =====================================================
            // NEXT PAGE
            // =====================================================

            e.HasMorePages =
                _currentRow <
                _cachedRows.Count;
        }

        // =========================================================
        // REPORT HEADER
        // =========================================================

        private int DrawReportHeader(
            Graphics g,
            Rectangle bounds)
        {
            int y =
                bounds.Top;

            // =====================================================
            // COMPANY NAME
            // =====================================================

            string companyText =
                (_companyName ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(
                companyText))
            {
                int height = 25;

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.EllipsisCharacter;

                    g.DrawString(
                        companyText,
                        _companyFont,
                        Brushes.Black,
                        new RectangleF(
                            bounds.Left,
                            y,
                            bounds.Width,
                            height),
                        sf);
                }

                y += height;
            }

            // =====================================================
            // ADDRESS
            // =====================================================

            string addressText =
                (_address ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(
                addressText))
            {
                float addressWidth =
                    bounds.Width;

                SizeF addressSize =
                    g.MeasureString(
                        addressText,
                        _normalFont,
                        new SizeF(
                            addressWidth,
                            1000));

                int addressHeight =
                    (int)Math.Ceiling(
                        addressSize.Height) + 4;

                addressHeight =
                    Math.Max(
                        addressHeight,
                        18);

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Near;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    sf.Trimming =
                        StringTrimming.None;

                    g.DrawString(
                        addressText,
                        _normalFont,
                        Brushes.Black,
                        new RectangleF(
                            bounds.Left,
                            y,
                            addressWidth,
                            addressHeight),
                        sf);
                }

                y += addressHeight;
            }

            // =====================================================
            // MOBILE
            // =====================================================

            string mobileText =
                (_mobile ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(
                mobileText))
            {
                int height = 20;

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.EllipsisCharacter;

                    g.DrawString(
                        mobileText,
                        _normalFont,
                        Brushes.Black,
                        new RectangleF(
                            bounds.Left,
                            y,
                            bounds.Width,
                            height),
                        sf);
                }

                y += height;
            }

            // =====================================================
            // FROM / TO DATE
            // =====================================================

            string reportDateText =
                (_reportDate ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(
                reportDateText))
            {
                y += 3;

                int height = 20;

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.EllipsisCharacter;

                    g.DrawString(
                        reportDateText,
                        _normalFont,
                        Brushes.Black,
                        new RectangleF(
                            bounds.Left,
                            y,
                            bounds.Width,
                            height),
                        sf);
                }

                y += height;
            }

            // =====================================================
            // REPORT NAME
            // =====================================================

            string reportNameText =
                (_reportName ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(
                reportNameText))
            {
                y += 3;

                int height = 25;

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.EllipsisCharacter;

                    g.DrawString(
                        reportNameText,
                        _companyFont,
                        Brushes.Black,
                        new RectangleF(
                            bounds.Left,
                            y,
                            bounds.Width,
                            height),
                        sf);
                }

                y += height;
            }

            // =====================================================
            // SPACE BEFORE TABLE
            // =====================================================

            y += 8;

            return y;
        }

        // =========================================================
        // CALCULATE COLUMN WIDTHS
        // =========================================================

        private void CalculateColumnWidths(
            Graphics g,
            int totalWidth)
        {
            int count =
                _headers.Count;

            if (count == 0)
                return;

            _columnWidths =
                new float[count];

            float[] preferred =
                new float[count];

            float totalPreferred = 0;

            for (int c = 0;
                 c < count;
                 c++)
            {
                float width = 30;

                // =================================================
                // HEADER WIDTH
                // =================================================

                string header =
                    _headers[c] ?? "";

                SizeF headerSize =
                    g.MeasureString(
                        header,
                        _headerFont);

                width =
                    Math.Max(
                        width,
                        headerSize.Width + 12);

                // =================================================
                // DATA WIDTH
                // =================================================

                int checkCount =
                    Math.Min(
                        _cachedRows.Count,
                        100);

                for (int r = 0;
                     r < checkCount;
                     r++)
                {
                    if (c >=
                        _cachedRows[r].Length)
                    {
                        continue;
                    }

                    string text =
                        _cachedRows[r][c];

                    if (string.IsNullOrEmpty(
                        text))
                    {
                        continue;
                    }

                    SizeF size =
                        g.MeasureString(
                            text,
                            _normalFont);

                    width =
                        Math.Max(
                            width,
                            size.Width + 12);
                }

                // =================================================
                // TOTAL WIDTH
                // =================================================

                if (_cachedTotal != null &&
                    c < _cachedTotal.Length)
                {
                    SizeF size =
                        g.MeasureString(
                            _cachedTotal[c] ?? "",
                            _totalFont);

                    width =
                        Math.Max(
                            width,
                            size.Width + 12);
                }

                // =================================================
                // MAX COLUMN WIDTH
                // =================================================

                width =
                    Math.Min(
                        width,
                        160);

                preferred[c] =
                    width;

                totalPreferred +=
                    width;
            }

            // =====================================================
            // SCALE DOWN
            // =====================================================

            if (totalPreferred >
                totalWidth)
            {
                float scale =
                    totalWidth /
                    totalPreferred;

                for (int c = 0;
                     c < count;
                     c++)
                {
                    _columnWidths[c] =
                        Math.Max(
                            30,
                            preferred[c] *
                            scale);
                }
            }
            else
            {
                float remaining =
                    totalWidth -
                    totalPreferred;

                for (int c = 0;
                     c < count;
                     c++)
                {
                    _columnWidths[c] =
                        preferred[c] +
                        remaining / count;
                }
            }

            // =====================================================
            // FINAL CORRECTION
            // =====================================================

            float finalWidth =
                _columnWidths.Sum();

            if (finalWidth > 0)
            {
                float factor =
                    totalWidth /
                    finalWidth;

                for (int c = 0;
                     c < count;
                     c++)
                {
                    _columnWidths[c] *=
                        factor;
                }
            }
        }

        // =========================================================
        // TABLE HEADER
        // =========================================================

        private int DrawTableHeader(
            Graphics g,
            int x,
            int y,
            int width)
        {
            int height = 32;

            int currentX = x;

            for (int c = 0;
                 c < _headers.Count;
                 c++)
            {
                int cellWidth =
                    (int)_columnWidths[c];

                Rectangle cell =
                    new Rectangle(
                        currentX,
                        y,
                        cellWidth,
                        height);

                using (Brush brush =
                       new SolidBrush(
                           Color.White))
                {
                    g.FillRectangle(
                        brush,
                        cell);
                }

                using (Pen pen =
                       new Pen(
                           Color.Black,
                           1))
                {
                    g.DrawRectangle(
                        pen,
                        cell);
                }

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.Alignment =
                        StringAlignment.Center;

                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.EllipsisCharacter;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    g.DrawString(
                        _headers[c] ?? "",
                        _headerFont,
                        Brushes.Black,
                        new RectangleF(
                            cell.X + 3,
                            cell.Y + 2,
                            cell.Width - 6,
                            cell.Height - 4),
                        sf);
                }

                currentX +=
                    cellWidth;
            }

            return height;
        }

        // =========================================================
        // CALCULATE ROW HEIGHT
        // =========================================================

        private int CalculateRowHeight(
            Graphics g,
            string[] row)
        {
            int height = 20;

            for (int c = 0;
                 c < row.Length;
                 c++)
            {
                if (_columnWidths == null)
                    continue;

                if (c >=
                    _columnWidths.Length)
                    continue;

                string text =
                    row[c] ?? "";

                if (string.IsNullOrEmpty(
                    text))
                {
                    continue;
                }

                float width =
                    Math.Max(
                        20,
                        _columnWidths[c] - 6);

                SizeF size =
                    g.MeasureString(
                        text,
                        _normalFont,
                        new SizeF(
                            width,
                            1000));

                int required =
                    (int)Math.Ceiling(
                        size.Height) + 4;

                if (required > height)
                {
                    height =
                        required;
                }
            }

            return Math.Max(
                20,
                Math.Min(
                    height,
                    100));
        }

        // =========================================================
        // DATA ROW
        // =========================================================

        private void DrawDataRow(
            Graphics g,
            int x,
            int y,
            string[] row,
            int height)
        {
            int currentX = x;

            for (int c = 0;
                 c < _headers.Count;
                 c++)
            {
                int cellWidth =
                    (int)_columnWidths[c];

                Rectangle cell =
                    new Rectangle(
                        currentX,
                        y,
                        cellWidth,
                        height);

                using (Brush brush =
                       new SolidBrush(
                           Color.White))
                {
                    g.FillRectangle(
                        brush,
                        cell);
                }

                using (Pen pen =
                       new Pen(
                           Color.Black,
                           1))
                {
                    g.DrawRectangle(
                        pen,
                        cell);
                }

                string text = "";

                if (c < row.Length)
                {
                    text =
                        row[c] ?? "";
                }

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.FormatFlags =
                        StringFormatFlags.LineLimit;

                    sf.Trimming =
                        StringTrimming.EllipsisCharacter;

                    if (IsNumericColumn(c))
                    {
                        sf.Alignment =
                            StringAlignment.Far;
                    }
                    else
                    {
                        sf.Alignment =
                            StringAlignment.Near;
                    }

                    RectangleF textRect =
                        new RectangleF(
                            cell.X + 3,
                            cell.Y + 1,
                            cell.Width - 6,
                            cell.Height - 2);

                    g.DrawString(
                        text,
                        _normalFont,
                        Brushes.Black,
                        textRect,
                        sf);
                }

                currentX +=
                    cellWidth;
            }
        }

        // =========================================================
        // TOTAL ROW
        // =========================================================

        private void DrawTotalRow(
            Graphics g,
            int x,
            int y,
            int width,
            int height)
        {
            int currentX = x;

            for (int c = 0;
                 c < _headers.Count;
                 c++)
            {
                int cellWidth =
                    (int)_columnWidths[c];

                Rectangle cell =
                    new Rectangle(
                        currentX,
                        y,
                        cellWidth,
                        height);

                using (Brush brush =
                       new SolidBrush(
                           Color.White))
                {
                    g.FillRectangle(
                        brush,
                        cell);
                }

                using (Pen pen =
                       new Pen(
                           Color.Black,
                           1))
                {
                    g.DrawRectangle(
                        pen,
                        cell);
                }

                string text = "";

                if (_cachedTotal != null &&
                    c < _cachedTotal.Length)
                {
                    text =
                        _cachedTotal[c] ?? "";
                }

                using (StringFormat sf =
                       new StringFormat())
                {
                    sf.LineAlignment =
                        StringAlignment.Center;

                    sf.Trimming =
                        StringTrimming.EllipsisCharacter;

                    if (IsNumericColumn(c))
                    {
                        sf.Alignment =
                            StringAlignment.Far;
                    }
                    else
                    {
                        sf.Alignment =
                            StringAlignment.Near;
                    }

                    RectangleF textRect =
                        new RectangleF(
                            cell.X + 3,
                            cell.Y + 1,
                            cell.Width - 6,
                            cell.Height - 2);

                    g.DrawString(
                        text,
                        _totalFont,
                        Brushes.Black,
                        textRect,
                        sf);
                }

                currentX +=
                    cellWidth;
            }
        }

        // =========================================================
        // CHECK NUMERIC COLUMN
        // =========================================================

        private bool IsNumericColumn(
            int displayColumn)
        {
            if (_dt == null)
                return false;

            if (_exportColumns == null)
                return false;

            if (displayColumn < 0 ||
                displayColumn >=
                _exportColumns.Count)
            {
                return false;
            }

            int sourceColumn =
                _exportColumns[
                    displayColumn];

            if (sourceColumn < 0 ||
                sourceColumn >=
                _dt.Columns.Count)
            {
                return false;
            }

            Type type =
                _dt.Columns[
                    sourceColumn].DataType;

            return
                type == typeof(decimal) ||
                type == typeof(double) ||
                type == typeof(float) ||
                type == typeof(int) ||
                type == typeof(long) ||
                type == typeof(short) ||
                type == typeof(byte);
        }

        // =========================================================
        // FOOTER
        // =========================================================

        private void DrawFooter(
            Graphics g,
            Rectangle bounds)
        {
            // =====================================================
            // FOOTER LINE POSITION
            // =====================================================

            int y =
                bounds.Bottom - 22;

            // =====================================================
            // SOLID HORIZONTAL LINE
            // =====================================================

            using (Pen pen =
                   new Pen(
                       Color.Black,
                       1))
            {
                g.DrawLine(
                    pen,
                    bounds.Left,
                    y,
                    bounds.Right,
                    y);
            }

            // =====================================================
            // PAGE NUMBER
            // =====================================================

            using (StringFormat sf =
                   new StringFormat())
            {
                sf.Alignment =
                    StringAlignment.Center;

                sf.LineAlignment =
                    StringAlignment.Center;

                g.DrawString(
                    "Page " + _pageNumber,
                    _normalFont,
                    Brushes.Black,
                    new RectangleF(
                        bounds.Left,
                        y + 2,
                        bounds.Width,
                        18),
                    sf);
            }
        }

        // =========================================================
        // DISPOSE
        // =========================================================

        public void Dispose()
        {
            if (_previewDialog != null)
            {
                _previewDialog.Dispose();

                _previewDialog = null;
            }

            if (_printDocument != null)
            {
                _printDocument.Dispose();

                _printDocument = null;
            }

            if (_companyFont != null)
                _companyFont.Dispose();

            if (_normalFont != null)
                _normalFont.Dispose();

            if (_headerFont != null)
                _headerFont.Dispose();

            if (_totalFont != null)
                _totalFont.Dispose();
        }
    }
}
