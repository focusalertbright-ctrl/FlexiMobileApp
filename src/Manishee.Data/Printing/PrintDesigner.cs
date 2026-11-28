using System.Globalization;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Data.Printing.Legacy;
using Microsoft.Data.SqlClient;

namespace Manishee.Data.Printing;

/// <summary>A grid of the Print Settings screen: each row's cells (null = never filled) and which cells are read-only.</summary>
public sealed class PrintDesignGrid
{
    public List<string?[]> Rows { get; set; } = [];
    /// <summary>Cells the desktop code made read-only (true) or editable (false); null = the column's default.</summary>
    public List<bool?[]> ReadOnly { get; set; } = [];
}

/// <summary>Everything frm_reportsettings shows for a voucher type and layout name.</summary>
public sealed class PrintDesignState
{
    public int VoucherType { get; set; }
    public string FileName { get; set; } = "";

    /// <summary>txt_mid: the saved layout's id, 0 when the name is new.</summary>
    public int Id { get; set; }

    /// <summary>Header Settings: Header (false) / Body (true).</summary>
    public bool HeaderInBody { get; set; }
    public bool ShipTo { get; set; }
    public bool Logo { get; set; }
    public bool Heading { get; set; }
    public string HeadingText { get; set; } = "";
    public bool Hsn { get; set; }
    public bool FooterVoucherDate { get; set; }
    public bool Bank { get; set; }

    /// <summary>btn_newold: New lets the body and footer grids be edited.</summary>
    public bool NewMode { get; set; }
    public string DocName { get; set; } = "";
    public string DocFormula { get; set; } = "";
    public bool Active { get; set; }
    public bool SetDefault { get; set; }
    public PrintDesignGrid Body { get; set; } = new();
    public PrintDesignGrid Footer { get; set; } = new();
    public PrintDesignGrid Custom { get; set; } = new();
}

/// <summary>btn_save_Click's outcome: saved / updated, or the message it stopped with.</summary>
public sealed record PrintDesignSaveResult(bool Saved, string Message);

public interface IPrintDesigner
{
    /// <summary>LoadFileName: the layouts designed here for the voucher type (fflg 2), by name.</summary>
    Task<IReadOnlyList<string>> FileNamesAsync(int voucherType, CancellationToken ct = default);

    /// <summary>
    /// Choosing the voucher type (clearall) and leaving the file name box (cmb_filename_Leave → loaddgv): the saved design
    /// of that name, or the grids built from the voucher's transaction settings for a new one.
    /// </summary>
    PrintDesignState Load(int voucherType, string fileName);

    /// <summary>btn_save_Click: checks the design, builds the layout from the voucher type's "Default" one and saves it.</summary>
    PrintDesignSaveResult Save(PrintDesignState state);
}

/// <summary>
/// Admin › Print Settings: runs the desktop's own code (Legacy/PrintDesignerForm.cs) against stand-in controls, under the
/// invariant culture (the desktop formats widths and heights with a '.').
/// </summary>
public sealed class PrintDesigner(ICompanyConnectionFactory connections) : IPrintDesigner
{
    public async Task<IReadOnlyList<string>> FileNamesAsync(int voucherType, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<string>(new CommandDefinition(
            "SELECT ffilename FROM fl_printsettings WHERE fflg = 2 AND fvoucherindex = @Type ORDER BY ffilename",
            new { Type = voucherType }, cancellationToken: ct))).AsList();
    }

    public PrintDesignState Load(int voucherType, string fileName) => Run(form =>
    {
        // frm_reportsettings_Load + cmb_vouchertype_SelectedValueChanged (clearall) + cmb_filename_Leave.
        form.cmb_vouchertype.SelectedValue = voucherType;
        form.rbtn_header.Checked = true; form.rbtn_yes.Checked = true; form.rbtn_imgyes.Checked = true; form.rbtn_phdno.Checked = true;
        form.rbtn_hsnyes.Checked = true; form.rbtn_footvdyes.Checked = true;
        form.cmb_filename.Text = fileName;
        form.rbtn_bank_yes.Checked = true;
        form.loaddgv(voucherType);
        if (voucherType == 3000)
            form.rbtn_footvdyes.Checked = true;
        return ToState(form, voucherType, fileName);
    });

    public PrintDesignSaveResult Save(PrintDesignState s) => Run(form =>
    {
        form.cmb_vouchertype.SelectedValue = s.VoucherType;
        form.cmb_filename.Text = s.FileName;
        // txt_mid as loaddgv sets it: the saved design of this name (never taken from the page).
        var id = 0;
        try
        {
            var dt = new PrintsettingsClass(Connect()).GetPrintSettingsValues(s.FileName.Trim(), s.VoucherType);
            id = dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["fmasterid"]) : 0;
        }
        catch (Exception e) when (e is SqlException or FormatException or InvalidCastException) { }
        form.txt_mid.Text = id > 0 ? id.ToString() : "";
        (s.HeaderInBody ? form.rbtn_body : form.rbtn_header).Checked = true;
        (s.ShipTo ? form.rbtn_yes : form.rbtn_no).Checked = true;
        (s.Logo ? form.rbtn_imgyes : form.rbtn_imgno).Checked = true;
        (s.Heading ? form.rbtn_phdyes : form.rbtn_phdno).Checked = true;
        (s.Hsn ? form.rbtn_hsnyes : form.rbtn_hsnno).Checked = true;
        (s.FooterVoucherDate ? form.rbtn_footvdyes : form.rbtn_footvdno).Checked = true;
        (s.Bank ? form.rbtn_bank_yes : form.rbtn_bank_no).Checked = true;
        form.txt_heading.Text = s.HeadingText ?? "";
        form.btn_newold.Value = s.NewMode;
        form.txt_docno.Text = s.DocName ?? "";
        form.txt_docnoformula.Text = s.DocFormula ?? "";
        form.chk_active.Checked = s.Active;
        form.chk_defaultset.Checked = s.SetDefault;
        Fill(form.dgv_rbody, s.Body);
        Fill(form.dgv_pntfooter, s.Footer);
        Fill(form.dgv_custom, s.Custom);

        form.btn_save_Click(null, EventArgs.Empty);
        if (frm_message.Shown is { } done)
            return new PrintDesignSaveResult(true, done);
        return new PrintDesignSaveResult(false, MessageBox.Messages.FirstOrDefault() ?? "Save Failed");
    });

    private Connection Connect() => new(() => (SqlConnection)connections.OpenCompanyConnectionAsync().GetAwaiter().GetResult());

    private T Run<T>(Func<PrintDesignerForm, T> action)
    {
        var culture = CultureInfo.CurrentCulture;
        var uiCulture = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        MessageBox.Reset();
        frm_message.Shown = null;
        try
        {
            return action(new PrintDesignerForm(Connect()));
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = uiCulture;
        }
    }

    private static PrintDesignState ToState(PrintDesignerForm f, int voucherType, string fileName) => new()
    {
        VoucherType = voucherType, FileName = fileName, Id = int.TryParse(f.txt_mid.Text, out var id) ? id : 0,
        HeaderInBody = f.rbtn_body.Checked, ShipTo = f.rbtn_yes.Checked, Logo = f.rbtn_imgyes.Checked, Heading = f.rbtn_phdyes.Checked,
        HeadingText = f.txt_heading.Text, Hsn = f.rbtn_hsnyes.Checked, FooterVoucherDate = f.rbtn_footvdyes.Checked, Bank = f.rbtn_bank_yes.Checked,
        NewMode = f.btn_newold.Value, DocName = f.txt_docno.Text, DocFormula = f.txt_docnoformula.Text,
        Active = f.chk_active.Checked, SetDefault = f.chk_defaultset.Checked,
        Body = Grid(f.dgv_rbody), Footer = Grid(f.dgv_pntfooter), Custom = Grid(f.dgv_custom)
    };

    private static PrintDesignGrid Grid(DataGridView g)
    {
        var grid = new PrintDesignGrid();
        for (var r = 0; r < g.Rows.Count; r++)
        {
            var cells = g.Rows[r].Cells;
            grid.Rows.Add(cells.Select(c => c.Value is null or DBNull ? null : Convert.ToString(c.Value, CultureInfo.InvariantCulture)).ToArray());
            grid.ReadOnly.Add(cells.Select(c => c.ReadOnlySet).ToArray());
        }
        return grid;
    }

    private static void Fill(DataGridView g, PrintDesignGrid grid)
    {
        g.Rows.Clear();
        foreach (var values in grid.Rows)
        {
            var row = new DataGridViewRow();
            g.Rows.Add(row);
            for (var c = 0; c < Math.Min(values.Length, g.ColumnCount); c++)
                row.Cells[c].Value = values[c];
        }
    }
}
