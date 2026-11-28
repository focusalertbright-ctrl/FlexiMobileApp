using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace Manishee
{
    public class CustomerBillwisePrint
    {
        // =============================================================
        // VARIABLES
        // =============================================================

        private readonly DataTable _dataTable;
        private readonly DataGridView _dataGridView;

        private readonly string _companyName;
        private readonly string _address;
        private readonly string _mobile;

        private readonly DateTime _fromDate;
        private readonly DateTime _toDate;

        private readonly string _labelHeading;

        private PrintDocument _printDocument;
        private PrintPreviewDialog _printPreviewDialog;

        private readonly List<int> _visibleColumns =
            new List<int>();

        private float[] _columnWidths;

        private int _currentRow;
        private int _pageNumber;


        // =============================================================
        // FONTS
        // =============================================================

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

        private readonly Font _labelHeadingFont =
            new Font(
                "Segoe UI",
                9,
                FontStyle.Bold);


        // =============================================================
        // ROW / HEADER SETTINGS
        // =============================================================

        private const float MIN_HEADER_HEIGHT = 44f;
        private const float MIN_ROW_HEIGHT = 25f;

        private const float HEADER_EXTRA_HEIGHT = 10f;
        private const float ROW_EXTRA_HEIGHT = 8f;


        // =============================================================
        // PAGE SETTINGS
        // =============================================================

        private PaperKind _paperKind =
            PaperKind.A4;

        private bool _landscape =
            true;

        private Margins _margins =
            new Margins(
                25,
                25,
                25,
                30);


        // =============================================================
        // CONSTRUCTOR
        // =============================================================

        public CustomerBillwisePrint(
            DataTable dataTable,
            DataGridView dataGridView,
            string companyName,
            string address,
            string mobile,
            DateTime fromDate,
            DateTime toDate,
            string labelHeading)
        {
            _dataTable = dataTable;
            _dataGridView = dataGridView;

            _companyName =
                companyName == null
                    ? ""
                    : companyName.Trim();

            _address =
                address == null
                    ? ""
                    : address.Trim();

            _mobile =
                mobile == null
                    ? ""
                    : mobile.Trim();

            _fromDate =
                fromDate.Date;

            _toDate =
                toDate.Date;

            _labelHeading =
                labelHeading == null
                    ? ""
                    : labelHeading.Trim();
        }


        // =============================================================
        // PAPER OPTION
        // =============================================================

        private class PaperOption
        {
            public string Name { get; private set; }

            public PaperKind Kind { get; private set; }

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


        // =============================================================
        // MARGIN OPTION
        // =============================================================

        private class MarginOption
        {
            public string Name { get; private set; }

            public Margins Margins { get; private set; }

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


        // =============================================================
        // SHOW PAGE FORMAT DIALOG
        // =============================================================

        public bool ShowPageFormatDialog()
        {
            using (Form form = new Form())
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
                    new Size(
                        400,
                        230);


                // =====================================================
                // TITLE
                // =====================================================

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


                // =====================================================
                // PAPER SIZE
                // =====================================================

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
                        option.Kind == _paperKind)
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


                // =====================================================
                // ORIENTATION
                // =====================================================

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
                    _landscape ? 1 : 0;

                form.Controls.Add(
                    cmbOrientation);


                // =====================================================
                // MARGINS
                // =====================================================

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
                            25,
                            25,
                            25,
                            30)));

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Small",
                        new Margins(
                            15,
                            15,
                            20,
                            20)));

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Large",
                        new Margins(
                            50,
                            50,
                            50,
                            50)));

                cmbMargin.Items.Add(
                    new MarginOption(
                        "Very Small",
                        new Margins(
                            5,
                            5,
                            10,
                            10)));

                cmbMargin.SelectedIndex =
                    GetMarginIndex(
                        _margins);

                form.Controls.Add(
                    cmbMargin);


                // =====================================================
                // OK
                // =====================================================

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


                // =====================================================
                // CANCEL
                // =====================================================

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


                // =====================================================
                // SHOW
                // =====================================================

                DialogResult result =
                    form.ShowDialog();

                if (result != DialogResult.OK)
                {
                    return false;
                }


                // =====================================================
                // SAVE PAPER
                // =====================================================

                PaperOption selectedPaper =
                    cmbPaper.SelectedItem
                    as PaperOption;

                if (selectedPaper != null)
                {
                    _paperKind =
                        selectedPaper.Kind;
                }


                // =====================================================
                // SAVE ORIENTATION
                // =====================================================

                _landscape =
                    cmbOrientation.SelectedIndex == 1;


                // =====================================================
                // SAVE MARGIN
                // =====================================================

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


        // =============================================================
        // GET MARGIN INDEX
        // =============================================================

        private int GetMarginIndex(
            Margins margins)
        {
            if (margins == null)
            {
                return 0;
            }

            if (margins.Left == 15 &&
                margins.Right == 15 &&
                margins.Top == 20 &&
                margins.Bottom == 20)
            {
                return 1;
            }

            if (margins.Left == 50 &&
                margins.Right == 50 &&
                margins.Top == 50 &&
                margins.Bottom == 50)
            {
                return 2;
            }

            if (margins.Left == 5 &&
                margins.Right == 5 &&
                margins.Top == 10 &&
                margins.Bottom == 10)
            {
                return 3;
            }

            return 0;
        }


        // =============================================================
        // SHOW PRINT PREVIEW
        // =============================================================

        public void ShowPrintPreview()
        {
            try
            {
                if (_dataTable == null ||
                    _dataTable.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No data available to print.",
                        "Print",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }


                FindVisibleColumns();


                if (_visibleColumns.Count == 0)
                {
                    MessageBox.Show(
                        "No columns available to print.",
                        "Print",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }


                if (!ShowPageFormatDialog())
                {
                    return;
                }


                _printDocument =
                    new PrintDocument();


                _printDocument.BeginPrint +=
                    PrintDocument_BeginPrint;

                _printDocument.PrintPage +=
                    PrintDocument_PrintPage;

                _printDocument.EndPrint +=
                    PrintDocument_EndPrint;


                _printDocument
                    .DefaultPageSettings
                    .Landscape =
                    _landscape;


                _printDocument
                    .DefaultPageSettings
                    .Margins =
                    new Margins(
                        _margins.Left,
                        _margins.Right,
                        _margins.Top,
                        _margins.Bottom);


                SetSelectedPaper();


                _printPreviewDialog =
                    new PrintPreviewDialog();

                _printPreviewDialog.Document =
                    _printDocument;

                _printPreviewDialog.WindowState =
                    FormWindowState.Maximized;

                _printPreviewDialog.StartPosition =
                    FormStartPosition.CenterScreen;

                _printPreviewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Print Preview Error:\r\n\r\n" +
                    ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (_printPreviewDialog != null)
                {
                    try
                    {
                        _printPreviewDialog.Close();
                        _printPreviewDialog.Dispose();
                    }
                    catch
                    {
                    }

                    _printPreviewDialog = null;
                }


                if (_printDocument != null)
                {
                    try
                    {
                        _printDocument.Dispose();
                    }
                    catch
                    {
                    }

                    _printDocument = null;
                }
            }
        }


        // =============================================================
        // SET PAPER
        // =============================================================

        private void SetSelectedPaper()
        {
            try
            {
                foreach (PaperSize paperSize
                         in _printDocument
                             .PrinterSettings
                             .PaperSizes)
                {
                    if (paperSize.Kind ==
                        _paperKind)
                    {
                        _printDocument
                            .DefaultPageSettings
                            .PaperSize =
                            paperSize;

                        return;
                    }
                }


                foreach (PaperSize paperSize
                         in _printDocument
                             .PrinterSettings
                             .PaperSizes)
                {
                    if (paperSize.Kind ==
                        PaperKind.A4)
                    {
                        _printDocument
                            .DefaultPageSettings
                            .PaperSize =
                            paperSize;

                        return;
                    }
                }
            }
            catch
            {
            }
        }


        // =============================================================
        // FIND VISIBLE COLUMNS
        // =============================================================

        private void FindVisibleColumns()
        {
            _visibleColumns.Clear();

            for (int i = 0;
                 i < _dataTable.Columns.Count;
                 i++)
            {
                string columnName =
                    _dataTable.Columns[i]
                    .ColumnName;


                if (columnName.Equals(
                        "Voucherno",
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    columnName.Equals(
                        "Vindex",
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    columnName.Equals(
                        "fid",
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    columnName.Equals(
                        "fcusid",
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    columnName.Equals(
                        "SortNo",
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    columnName.Equals(
                        "fbrefid",
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }


                _visibleColumns.Add(i);
            }
        }


        // =============================================================
        // BEGIN PRINT
        // =============================================================

        private void PrintDocument_BeginPrint(
            object sender,
            PrintEventArgs e)
        {
            _currentRow = 0;
            _pageNumber = 0;
            _columnWidths = null;
        }


        // =============================================================
        // END PRINT
        // =============================================================

        private void PrintDocument_EndPrint(
            object sender,
            PrintEventArgs e)
        {
            _currentRow = 0;
            _pageNumber = 0;
        }


        // =============================================================
        // PRINT PAGE
        // =============================================================

        private void PrintDocument_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            try
            {
                _pageNumber++;


                Graphics graphics =
                    e.Graphics;


                graphics.SmoothingMode =
                    SmoothingMode.HighQuality;


                graphics.TextRenderingHint =
                    System.Drawing.Text.TextRenderingHint
                    .SingleBitPerPixelGridFit;


                Rectangle marginBounds =
                    e.MarginBounds;


                float left =
                    marginBounds.Left;

                float top =
                    marginBounds.Top + 5;

                float pageWidth =
                    marginBounds.Width;

                float pageBottom =
                    marginBounds.Bottom;


                // =====================================================
                // CONTENT BASED COLUMN WIDTHS
                // =====================================================

                _columnWidths =
                    CalculateColumnWidths(
                        graphics,
                        pageWidth);


                float currentY =
                    top;


                // =====================================================
                // COMPANY NAME
                // =====================================================

                if (!string.IsNullOrWhiteSpace(
                        _companyName))
                {
                    RectangleF companyRect =
                        new RectangleF(
                            left,
                            currentY,
                            pageWidth,
                            22);


                    using (StringFormat format =
                           CreateCenterFormat())
                    {
                        graphics.DrawString(
                            _companyName.Trim(),
                            _companyFont,
                            Brushes.Black,
                            companyRect,
                            format);
                    }


                    currentY += 25;
                }


                // =====================================================
                // ADDRESS
                // =====================================================

                if (!string.IsNullOrWhiteSpace(
                        _address))
                {
                    List<string> addressLines =
                        GetAddressLines(
                            graphics,
                            _normalFont,
                            pageWidth,
                            3);


                    using (StringFormat format =
                           CreateCenterFormat())
                    {
                        for (int i = 0;
                             i < addressLines.Count;
                             i++)
                        {
                            RectangleF addressRect =
                                new RectangleF(
                                    left,
                                    currentY,
                                    pageWidth,
                                    14);


                            graphics.DrawString(
                                addressLines[i],
                                _normalFont,
                                Brushes.Black,
                                addressRect,
                                format);


                            currentY += 14;
                        }
                    }


                    if (addressLines.Count > 0)
                    {
                        currentY += 3;
                    }
                }


                // =====================================================
                // MOBILE
                // =====================================================

                if (!string.IsNullOrWhiteSpace(
                        _mobile))
                {
                    RectangleF mobileRect =
                        new RectangleF(
                            left,
                            currentY,
                            pageWidth,
                            16);


                    using (StringFormat format =
                           CreateCenterFormat())
                    {
                        graphics.DrawString(
                            "Mobile : " +
                            _mobile.Trim(),
                            _normalFont,
                            Brushes.Black,
                            mobileRect,
                            format);
                    }


                    currentY += 18;
                }


                // =====================================================
                // DATE RANGE
                // =====================================================

                RectangleF dateRect =
                    new RectangleF(
                        left,
                        currentY,
                        pageWidth,
                        18);


                using (StringFormat format =
                       CreateCenterFormat())
                {
                    graphics.DrawString(
                        "From : " +
                        _fromDate.ToString(
                            "dd-MM-yyyy") +
                        "    To : " +
                        _toDate.ToString(
                            "dd-MM-yyyy"),
                        _totalFont,
                        Brushes.Black,
                        dateRect,
                        format);
                }


                currentY += 23;


                // =====================================================
                // LABEL HEADING
                // =====================================================

                if (!string.IsNullOrWhiteSpace(
                        _labelHeading))
                {
                    RectangleF labelHeadingRect =
                        new RectangleF(
                            left,
                            currentY,
                            pageWidth,
                            22);


                    using (StringFormat format =
                           CreateCenterFormat())
                    {
                        graphics.DrawString(
                            _labelHeading,
                            _labelHeadingFont,
                            Brushes.Black,
                            labelHeadingRect,
                            format);
                    }


                    currentY += 27;
                }


                // =====================================================
                // TABLE HEADER
                // =====================================================

                float headerHeight =
                    CalculateHeaderHeight(
                        graphics,
                        _headerFont);


                DrawTableHeader(
                    graphics,
                    left,
                    currentY,
                    headerHeight,
                    _headerFont);


                currentY +=
                    headerHeight;


                // =====================================================
                // DATA ROWS
                // =====================================================

                float footerTop =
                    pageBottom - 22;


                while (_currentRow <
                       _dataTable.Rows.Count)
                {
                    DataRow row =
                        _dataTable.Rows[
                            _currentRow];


                    bool totalRow =
                        IsTotalRow(
                            row);


                    float rowHeight =
                        CalculateRowHeight(
                            graphics,
                            row,
                            _normalFont);


                    // -------------------------------------------------
                    // PAGE BREAK
                    // -------------------------------------------------

                    if (currentY + rowHeight >
                        footerTop)
                    {
                        DrawFooter(
                            graphics,
                            marginBounds);


                        e.HasMorePages =
                            true;

                        return;
                    }


                    DrawDataRow(
                        graphics,
                        left,
                        currentY,
                        rowHeight,
                        row,
                        _normalFont,
                        totalRow);


                    currentY +=
                        rowHeight;


                    _currentRow++;
                }


                // =====================================================
                // FOOTER
                // =====================================================

                DrawFooter(
                    graphics,
                    marginBounds);


                e.HasMorePages =
                    false;
            }
            catch (Exception ex)
            {
                e.HasMorePages =
                    false;


                MessageBox.Show(
                    "Print Page Error:\r\n\r\n" +
                    ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // =============================================================
        // FOOTER
        // =============================================================

        private void DrawFooter(
            Graphics g,
            Rectangle bounds)
        {
            int y =
                bounds.Bottom - 22;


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


            using (StringFormat sf =
                   new StringFormat())
            {
                sf.Alignment =
                    StringAlignment.Center;

                sf.LineAlignment =
                    StringAlignment.Center;

                g.DrawString(
                    "Page " +
                    _pageNumber,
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


        // =============================================================
        // GET ADDRESS LINES
        // =============================================================

        private List<string> GetAddressLines(
            Graphics graphics,
            Font font,
            float width,
            int maxLines)
        {
            List<string> result =
                new List<string>();


            string address =
                PrepareAddress(
                    _address);


            if (string.IsNullOrWhiteSpace(
                    address))
            {
                return result;
            }


            string[] originalLines =
                address.Split(
                    new string[]
                    {
                        "\r\n"
                    },
                    StringSplitOptions.None);


            float availableWidth =
                width - 10;


            if (availableWidth <= 0)
            {
                availableWidth =
                    width;
            }


            foreach (string originalLine
                     in originalLines)
            {
                string line =
                    originalLine.Trim();


                if (string.IsNullOrWhiteSpace(
                        line))
                {
                    continue;
                }


                string remaining =
                    line;


                while (!string.IsNullOrWhiteSpace(
                           remaining))
                {
                    if (result.Count >= maxLines)
                    {
                        return result;
                    }


                    float measuredWidth =
                        graphics.MeasureString(
                            remaining,
                            font).Width;


                    if (measuredWidth <=
                        availableWidth)
                    {
                        result.Add(
                            remaining.Trim());

                        break;
                    }


                    int bestLength =
                        FindFittingTextLength(
                            graphics,
                            font,
                            remaining,
                            availableWidth);


                    if (bestLength <= 0)
                    {
                        bestLength = 1;
                    }


                    string part =
                        remaining.Substring(
                            0,
                            bestLength)
                        .Trim();


                    if (string.IsNullOrWhiteSpace(
                            part))
                    {
                        part =
                            remaining.Substring(
                                0,
                                Math.Min(
                                    1,
                                    remaining.Length));
                    }


                    result.Add(
                        part);


                    remaining =
                        remaining.Substring(
                            bestLength)
                        .Trim();
                }
            }


            return result;
        }


        // =============================================================
        // FIND FITTING TEXT LENGTH
        // =============================================================

        private int FindFittingTextLength(
            Graphics graphics,
            Font font,
            string text,
            float width)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }


            int low =
                1;

            int high =
                text.Length;

            int best =
                1;


            while (low <= high)
            {
                int middle =
                    (low + high) / 2;


                string test =
                    text.Substring(
                        0,
                        middle);


                float testWidth =
                    graphics.MeasureString(
                        test,
                        font).Width;


                if (testWidth <= width)
                {
                    best =
                        middle;

                    low =
                        middle + 1;
                }
                else
                {
                    high =
                        middle - 1;
                }
            }


            if (best < text.Length)
            {
                int space =
                    text.LastIndexOf(
                        ' ',
                        best - 1);


                if (space > 0)
                {
                    best =
                        space;
                }
            }


            return best;
        }


        // =============================================================
        // PREPARE ADDRESS
        // =============================================================

        private string PrepareAddress(
            string address)
        {
            if (string.IsNullOrWhiteSpace(
                    address))
            {
                return "";
            }


            string result =
                address;


            result =
                result.Replace(
                    "\\r\\n",
                    "\r\n");

            result =
                result.Replace(
                    "/r/n",
                    "\r\n");

            result =
                result.Replace(
                    "\\n",
                    "\r\n");

            result =
                result.Replace(
                    "/n",
                    "\r\n");


            result =
                result.Replace(
                    "\r\n",
                    "\n");

            result =
                result.Replace(
                    "\r",
                    "\n");


            string[] lines =
                result.Split(
                    new string[]
                    {
                        "\n"
                    },
                    StringSplitOptions.None);


            List<string> cleanLines =
                new List<string>();


            foreach (string line
                     in lines)
            {
                if (!string.IsNullOrWhiteSpace(
                        line))
                {
                    cleanLines.Add(
                        line.Trim());
                }
            }


            return string.Join(
                "\r\n",
                cleanLines);
        }


        // =============================================================
        // CENTER FORMAT
        // =============================================================

        private StringFormat CreateCenterFormat()
        {
            StringFormat format =
                new StringFormat();

            format.Alignment =
                StringAlignment.Center;

            format.LineAlignment =
                StringAlignment.Center;

            format.Trimming =
                StringTrimming.None;

            return format;
        }


        // =============================================================
        // CALCULATE COLUMN WIDTHS
        // CONTENT BASED
        // =============================================================

        private float[] CalculateColumnWidths(
            Graphics graphics,
            float printableWidth)
        {
            int count =
                _visibleColumns.Count;


            if (count == 0)
            {
                return new float[0];
            }


            float[] widths =
                new float[count];

            float[] preferred =
                new float[count];


            float totalPreferred =
                0;


            // =========================================================
            // 1. FIND PREFERRED WIDTH OF EACH COLUMN
            // =========================================================

            for (int c = 0;
                 c < count;
                 c++)
            {
                int sourceColumn =
                    _visibleColumns[c];


                float width =
                    30;


                // =====================================================
                // HEADER
                // =====================================================

                string header =
                    GetColumnHeader(
                        sourceColumn);


                if (string.IsNullOrWhiteSpace(
                        header))
                {
                    header = "";
                }


                // -----------------------------------------------------
                // Measure header line by line because headers can
                // contain \n
                // -----------------------------------------------------

                string[] headerLines =
                    header.Split(
                        new string[]
                        {
                            "\n"
                        },
                        StringSplitOptions.None);


                float headerWidth =
                    0;


                foreach (string headerLine
                         in headerLines)
                {
                    SizeF headerSize =
                        graphics.MeasureString(
                            headerLine,
                            _headerFont);


                    if (headerSize.Width >
                        headerWidth)
                    {
                        headerWidth =
                            headerSize.Width;
                    }
                }


                width =
                    Math.Max(
                        width,
                        headerWidth + 12);


                // =====================================================
                // DATA
                // Maximum 100 rows
                // =====================================================

                int checkCount =
                    Math.Min(
                        _dataTable.Rows.Count,
                        100);


                for (int r = 0;
                     r < checkCount;
                     r++)
                {
                    DataRow row =
                        _dataTable.Rows[r];


                    string text =
                        GetPrintValue(
                            row,
                            sourceColumn);


                    if (string.IsNullOrWhiteSpace(
                            text))
                    {
                        continue;
                    }


                    Font measureFont =
                        _normalFont;


                    if (IsTotalRow(row))
                    {
                        measureFont =
                            _totalFont;
                    }


                    // -------------------------------------------------
                    // For multiline data measure every line
                    // -------------------------------------------------

                    string[] lines =
                        text.Split(
                            new string[]
                            {
                                "\r\n",
                                "\n"
                            },
                            StringSplitOptions.None);


                    float dataWidth =
                        0;


                    foreach (string line
                             in lines)
                    {
                        SizeF size =
                            graphics.MeasureString(
                                line,
                                measureFont);


                        if (size.Width >
                            dataWidth)
                        {
                            dataWidth =
                                size.Width;
                        }
                    }


                    width =
                        Math.Max(
                            width,
                            dataWidth + 12);
                }


                // =====================================================
                // MAXIMUM COLUMN WIDTH
                // =====================================================

                width =
                    Math.Min(
                        width,
                        160);


                preferred[c] =
                    width;


                totalPreferred +=
                    width;
            }


            // =========================================================
            // 2. TABLE NEEDS TO SHRINK
            // =========================================================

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


            // =========================================================
            // 3. TABLE NEEDS TO GROW
            // =========================================================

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


            // =========================================================
            // 4. FINAL CORRECTION
            // =========================================================

            float currentTotal =
                0;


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


            return widths;
        }


        // =============================================================
        // CALCULATE HEADER HEIGHT
        // =============================================================

        private float CalculateHeaderHeight(
            Graphics graphics,
            Font font)
        {
            float height =
                MIN_HEADER_HEIGHT;


            using (StringFormat format =
                   new StringFormat())
            {
                format.Alignment =
                    StringAlignment.Center;

                format.LineAlignment =
                    StringAlignment.Center;

                format.Trimming =
                    StringTrimming.None;


                for (int c = 0;
                     c < _visibleColumns.Count;
                     c++)
                {
                    string header =
                        GetColumnHeader(
                            _visibleColumns[c]);


                    float width =
                        _columnWidths[c] - 8;


                    if (width <= 0)
                    {
                        continue;
                    }


                    SizeF size =
                        graphics.MeasureString(
                            header,
                            font,
                            new SizeF(
                                width,
                                1000),
                            format);


                    float requiredHeight =
                        size.Height +
                        HEADER_EXTRA_HEIGHT;


                    if (requiredHeight >
                        height)
                    {
                        height =
                            requiredHeight;
                    }
                }
            }


            return height;
        }


        // =============================================================
        // DRAW TABLE HEADER
        // =============================================================

        private void DrawTableHeader(
            Graphics graphics,
            float left,
            float top,
            float height,
            Font font)
        {
            float x =
                left;


            using (Pen borderPen =
                   new Pen(
                       Color.Black,
                       0.8f))

            using (SolidBrush whiteBrush =
                   new SolidBrush(
                       Color.White))

            using (SolidBrush textBrush =
                   new SolidBrush(
                       Color.Black))

            using (StringFormat format =
                   CreateCenterFormat())
            {
                for (int c = 0;
                     c < _visibleColumns.Count;
                     c++)
                {
                    float width =
                        _columnWidths[c];


                    RectangleF rect =
                        new RectangleF(
                            x,
                            top,
                            width,
                            height);


                    graphics.FillRectangle(
                        whiteBrush,
                        rect);


                    graphics.DrawRectangle(
                        borderPen,
                        rect.X,
                        rect.Y,
                        rect.Width,
                        rect.Height);


                    string header =
                        GetColumnHeader(
                            _visibleColumns[c]);


                    RectangleF textRect =
                        new RectangleF(
                            rect.X + 3,
                            rect.Y + 3,
                            rect.Width - 6,
                            rect.Height - 6);


                    graphics.DrawString(
                        header,
                        font,
                        textBrush,
                        textRect,
                        format);


                    x +=
                        width;
                }
            }
        }


        // =============================================================
        // DRAW DATA ROW
        // =============================================================

        private void DrawDataRow(
            Graphics graphics,
            float left,
            float top,
            float height,
            DataRow row,
            Font font,
            bool totalRow)
        {
            float x =
                left;


            string snoValue =
                GetSnoValue(
                    row);


            bool isSubTotal =
                snoValue.Equals(
                    "Sub Total",
                    StringComparison.OrdinalIgnoreCase);


            bool isTotal =
                snoValue.Equals(
                    "Total",
                    StringComparison.OrdinalIgnoreCase);


            using (Pen borderPen =
                   new Pen(
                       Color.Black,
                       0.6f))

            using (SolidBrush whiteBrush =
                   new SolidBrush(
                       Color.White))

            using (SolidBrush textBrush =
                   new SolidBrush(
                       Color.Black))
            {
                for (int c = 0;
                     c < _visibleColumns.Count;
                     c++)
                {
                    int sourceColumn =
                        _visibleColumns[c];


                    float width =
                        _columnWidths[c];


                    RectangleF rect =
                        new RectangleF(
                            x,
                            top,
                            width,
                            height);


                    graphics.FillRectangle(
                        whiteBrush,
                        rect);


                    graphics.DrawRectangle(
                        borderPen,
                        rect.X,
                        rect.Y,
                        rect.Width,
                        rect.Height);


                    string value =
                        GetPrintValue(
                            row,
                            sourceColumn);


                    StringAlignment alignment =
                        GetColumnAlignment(
                            sourceColumn);


                    using (StringFormat format =
                           new StringFormat())
                    {
                        format.Alignment =
                            alignment;

                        format.LineAlignment =
                            StringAlignment.Center;

                        format.Trimming =
                            StringTrimming.None;


                        bool isSnoColumn =
                            IsSnoColumn(
                                sourceColumn);


                        Font drawFont;


                        if (isSnoColumn ||
                            isSubTotal ||
                            isTotal ||
                            totalRow)
                        {
                            drawFont =
                                _totalFont;
                        }
                        else
                        {
                            drawFont =
                                font;
                        }


                        RectangleF textRect =
                            new RectangleF(
                                rect.X + 4,
                                rect.Y + 2,
                                rect.Width - 8,
                                rect.Height - 4);


                        graphics.DrawString(
                            value,
                            drawFont,
                            textBrush,
                            textRect,
                            format);
                    }


                    x +=
                        width;
                }
            }
        }


        // =============================================================
        // CHECK SNO COLUMN
        // =============================================================

        private bool IsSnoColumn(
            int sourceColumn)
        {
            if (sourceColumn < 0 ||
                sourceColumn >=
                _dataTable.Columns.Count)
            {
                return false;
            }


            string name =
                _dataTable.Columns[
                    sourceColumn]
                .ColumnName;


            return
                name.Equals(
                    "SNO",
                    StringComparison.OrdinalIgnoreCase);
        }


        // =============================================================
        // GET SNO
        // =============================================================

        private string GetSnoValue(
            DataRow row)
        {
            try
            {
                if (!_dataTable.Columns.Contains(
                        "SNO"))
                {
                    return "";
                }


                object value =
                    row["SNO"];


                if (value == null ||
                    value == DBNull.Value)
                {
                    return "";
                }


                return value
                    .ToString()
                    .Trim();
            }
            catch
            {
                return "";
            }
        }


        // =============================================================
        // CALCULATE ROW HEIGHT
        // =============================================================

        private float CalculateRowHeight(
            Graphics graphics,
            DataRow row,
            Font font)
        {
            float height =
                MIN_ROW_HEIGHT;


            using (StringFormat format =
                   new StringFormat())
            {
                format.Alignment =
                    StringAlignment.Near;

                format.LineAlignment =
                    StringAlignment.Center;

                format.Trimming =
                    StringTrimming.None;


                for (int c = 0;
                     c < _visibleColumns.Count;
                     c++)
                {
                    int sourceColumn =
                        _visibleColumns[c];


                    string value =
                        GetPrintValue(
                            row,
                            sourceColumn);


                    if (string.IsNullOrWhiteSpace(
                            value))
                    {
                        continue;
                    }


                    float availableWidth =
                        _columnWidths[c] - 8;


                    if (availableWidth <= 0)
                    {
                        continue;
                    }


                    SizeF size =
                        graphics.MeasureString(
                            value,
                            font,
                            new SizeF(
                                availableWidth,
                                2000),
                            format);


                    float requiredHeight =
                        size.Height +
                        ROW_EXTRA_HEIGHT;


                    if (requiredHeight >
                        height)
                    {
                        height =
                            requiredHeight;
                    }
                }
            }


            if (height <
                MIN_ROW_HEIGHT)
            {
                height =
                    MIN_ROW_HEIGHT;
            }


            return height;
        }


        // =============================================================
        // GET PRINT VALUE
        // =============================================================

        private string GetPrintValue(
            DataRow row,
            int sourceColumn)
        {
            DataColumn column =
                _dataTable.Columns[
                    sourceColumn];


            object value =
                row[sourceColumn];


            if (value == null ||
                value == DBNull.Value)
            {
                return "";
            }


            string text =
                value.ToString();


            string columnName =
                column.ColumnName;


            // =========================================================
            // DATE
            // =========================================================

            if (IsDateColumn(
                    columnName))
            {
                DateTime dateValue;


                if (value is DateTime)
                {
                    dateValue =
                        (DateTime)value;


                    return FormatDate(
                        dateValue);
                }


                if (DateTime.TryParse(
                        text,
                        out dateValue))
                {
                    return FormatDate(
                        dateValue);
                }


                return text;
            }


            // =========================================================
            // DECIMAL
            // =========================================================

            if (column.DataType ==
                typeof(decimal))
            {
                decimal decimalValue;


                if (decimal.TryParse(
                        text,
                        out decimalValue))
                {
                    return decimalValue.ToString(
                        "#,##0.00");
                }
            }


            // =========================================================
            // DOUBLE
            // =========================================================

            if (column.DataType ==
                typeof(double))
            {
                double doubleValue;


                if (double.TryParse(
                        text,
                        out doubleValue))
                {
                    return doubleValue.ToString(
                        "#,##0.00");
                }
            }


            // =========================================================
            // INTEGER / FLOAT
            // =========================================================

            if (column.DataType ==
                    typeof(int)
                ||
                column.DataType ==
                    typeof(long)
                ||
                column.DataType ==
                    typeof(short)
                ||
                column.DataType ==
                    typeof(byte)
                ||
                column.DataType ==
                    typeof(float))
            {
                try
                {
                    double number =
                        Convert.ToDouble(
                            value);


                    return number.ToString(
                        "#,##0.00");
                }
                catch
                {
                }
            }


            return text;
        }


        // =============================================================
        // FORMAT DATE
        // =============================================================

        private string FormatDate(
            DateTime date)
        {
            return date.ToString(
                "dd-MM-yyyy");
        }


        // =============================================================
        // CHECK DATE COLUMN
        // =============================================================

        private bool IsDateColumn(
            string columnName)
        {
            return
                columnName.Equals(
                    "Date",
                    StringComparison.OrdinalIgnoreCase)
                ||
                columnName.Equals(
                    "DueDate",
                    StringComparison.OrdinalIgnoreCase)
                ||
                columnName.Equals(
                    "fduedate",
                    StringComparison.OrdinalIgnoreCase)
                ||
                columnName.Equals(
                    "Due Date",
                    StringComparison.OrdinalIgnoreCase);
        }


        // =============================================================
        // GET COLUMN HEADER
        // =============================================================

        private string GetColumnHeader(
            int sourceColumn)
        {
            string columnName =
                _dataTable.Columns[
                    sourceColumn]
                .ColumnName;


            string name =
                columnName.Trim();


            if (name.Equals(
                    "SNO",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "S.No";
            }


            if (name.Equals(
                    "BillNo",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Bill\nNo";
            }


            if (name.Equals(
                    "Date",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Date";
            }


            if (name.Equals(
                    "DueDate",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Due\nDate";
            }


            if (name.Equals(
                    "CustomerName",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Customer\nName";
            }


            if (name.Equals(
                    "InvoiceAmount",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Invoice\nAmount";
            }


            if (name.Equals(
                    "AdjustAmount",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Adjust\nAmount";
            }


            if (name.Equals(
                    "BalanceAmount",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Balance\nAmount";
            }


            if (name.Equals(
                    "TDS",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "TDS";
            }


            if (name.Equals(
                    "DebitAmount",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Debit\nAmount";
            }


            if (name.Equals(
                    "AgeingDays",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Ageing\nDays";
            }


            if (name.IndexOf(
                    "0-30",
                    StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "0-30\nDays";
            }


            if (name.IndexOf(
                    "31-60",
                    StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "31-60\nDays";
            }


            if (name.IndexOf(
                    "61-90",
                    StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "61-90\nDays";
            }


            if (name.IndexOf(
                    "91-120",
                    StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "91-120\nDays";
            }


            if (name.IndexOf(
                    "121-180",
                    StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "121-180\nDays";
            }


            if (name.IndexOf(
                    "Above 180",
                    StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Above\n180 Days";
            }


            string header =
                "";


            try
            {
                if (_dataGridView != null &&
                    sourceColumn <
                    _dataGridView.Columns.Count)
                {
                    header =
                        _dataGridView
                        .Columns[sourceColumn]
                        .HeaderText;
                }
            }
            catch
            {
            }


            if (string.IsNullOrWhiteSpace(
                    header))
            {
                header =
                    name;
            }


            return MakeHeaderReadable(
                header);
        }


        // =============================================================
        // MAKE UNKNOWN HEADER READABLE
        // =============================================================

        private string MakeHeaderReadable(
            string header)
        {
            if (string.IsNullOrWhiteSpace(
                    header))
            {
                return "";
            }


            string result =
                header.Trim();


            result =
                result.Replace(
                    "_",
                    " ");


            StringBuilder sb =
                new StringBuilder();


            for (int i = 0;
                 i < result.Length;
                 i++)
            {
                char ch =
                    result[i];


                if (i > 0 &&
                    char.IsUpper(ch) &&
                    char.IsLower(
                        result[i - 1]))
                {
                    sb.Append(
                        '\n');
                }


                sb.Append(
                    ch);
            }


            return sb.ToString();
        }


        // =============================================================
        // GET ALIGNMENT
        // =============================================================

        private StringAlignment GetColumnAlignment(
            int sourceColumn)
        {
            DataColumn column =
                _dataTable.Columns[
                    sourceColumn];


            string header =
                column.ColumnName;


            if (column.DataType ==
                    typeof(decimal)
                ||
                column.DataType ==
                    typeof(double)
                ||
                column.DataType ==
                    typeof(int)
                ||
                column.DataType ==
                    typeof(long)
                ||
                column.DataType ==
                    typeof(short)
                ||
                column.DataType ==
                    typeof(byte)
                ||
                column.DataType ==
                    typeof(float))
            {
                return StringAlignment.Far;
            }


            if (IsDateColumn(
                    header))
            {
                return StringAlignment.Center;
            }


            if (header.Equals(
                    "SNO",
                    StringComparison.OrdinalIgnoreCase)
                ||
                header.Equals(
                    "BillNo",
                    StringComparison.OrdinalIgnoreCase))
            {
                return StringAlignment.Center;
            }


            if (header.Equals(
                    "AgeingDays",
                    StringComparison.OrdinalIgnoreCase))
            {
                return StringAlignment.Center;
            }


            return StringAlignment.Near;
        }


        // =============================================================
        // TOTAL ROW
        // =============================================================

        private bool IsTotalRow(
            DataRow row)
        {
            string sno =
                GetSnoValue(
                    row);


            return
                sno.Equals(
                    "Sub Total",
                    StringComparison.OrdinalIgnoreCase)
                ||
                sno.Equals(
                    "Total",
                    StringComparison.OrdinalIgnoreCase);
        }
    }
}
