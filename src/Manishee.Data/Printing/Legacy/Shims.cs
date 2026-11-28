using System.Data;
using Microsoft.Data.SqlClient;

// Stand-ins for the WinForms pieces frm_reportsettings' code touches, so that code runs unchanged (PrintDesignerForm).
namespace Manishee.Data.Printing.Legacy;

/// <summary>MessageBox.Show: the first message of a run is kept (the desktop shows it and its code returns).</summary>
internal static class MessageBox
{
    [ThreadStatic] private static List<string>? _messages;

    public static List<string> Messages => _messages ??= [];

    public static void Reset() => Messages.Clear();

    public static DialogResult Show(string text, string? caption = null, MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None)
    {
        Messages.Add(text);
        return DialogResult.OK;
    }
}

internal enum MessageBoxButtons { OK, OKCancel, YesNo }
internal enum MessageBoxIcon { None, Information, Error, Warning, Exclamation, Question }
internal enum DialogResult { None, OK, Cancel, Yes, No }

internal sealed class DataGridViewCell
{
    public object? Value { get; set; }
    private bool? _readOnly;

    /// <summary>The desktop sets it per cell; null = never set (the column's own setting applies).</summary>
    public bool ReadOnly { get => _readOnly ?? false; set => _readOnly = value; }
    public bool? ReadOnlySet => _readOnly;
}

internal sealed class DataGridViewRow
{
    private readonly List<DataGridViewCell> _cells = [];
    internal void EnsureCells(int count)
    {
        while (_cells.Count < count)
            _cells.Add(new DataGridViewCell());
    }
    public IReadOnlyList<DataGridViewCell> Cells => _cells;
}

internal sealed class DataGridViewRowCollection(int columns)
{
    private readonly List<DataGridViewRow> _rows = [];
    public int Count => _rows.Count;
    public DataGridViewRow this[int index] => _rows[index];
    public int Add(DataGridViewRow row)
    {
        row.EnsureCells(columns);
        _rows.Add(row);
        return _rows.Count - 1;
    }
    public void Clear() => _rows.Clear();
}

/// <summary>A DataGridView: its rows of cells (by column index); selection and editing are the browser's.</summary>
internal sealed class DataGridView(int columns)
{
    public int ColumnCount { get; } = columns;
    public DataGridViewRowCollection Rows { get; } = new(columns);
    public DataGridViewCell? CurrentCell { get; set; }
    public bool Enabled { get; set; } = true;
    public bool BeginEdit(bool selectAll) => true;
}

/// <summary>A RadioButton: checking it unchecks the others of its group.</summary>
internal sealed class RadioButton
{
    private bool _checked;
    private readonly List<RadioButton> _group = [];
    public bool Checked
    {
        get => _checked;
        set
        {
            _checked = value;
            if (value)
                foreach (var other in _group.Where(o => o != this))
                    other._checked = false;
        }
    }

    public static void MakeGroup(params RadioButton[] buttons)
    {
        foreach (var b in buttons)
            b._group.AddRange(buttons);
    }
}

internal sealed class CheckBox
{
    public bool Checked { get; set; }
}

internal sealed class TextBox
{
    public string Text { get; set; } = "";
    public bool Focus() => true;
}

internal sealed class ComboBox
{
    public string Text { get; set; } = "";
    public object? SelectedValue { get; set; }
    public bool Focus() => true;
}

/// <summary>btn_newold (a Bunifu switch): New / Old.</summary>
internal sealed class Switch
{
    public bool Value { get; set; }
}

/// <summary>Connection.Getcompanyconnection(): an open connection to the company database.</summary>
internal sealed class Connection(Func<SqlConnection> open)
{
    public SqlConnection Getcompanyconnection()
    {
        var con = open();

        return con;
    }
}

internal static class StringOrdinal
{
    /// <summary>The desktop's string.IndexOf ran on .NET Framework (NLS); on markup an ordinal search gives the same positions.</summary>
    public static int IndexOfOrdinal(this string s, string value) => s.IndexOf(value, StringComparison.Ordinal);
    public static int IndexOfOrdinal(this string s, char value) => s.IndexOf(value);
}

internal static class DataTableExtensions
{
    public static DataTable Fill(SqlConnection con, string query)
    {
        var dt = new DataTable();
        using var da = new SqlDataAdapter(query, con);
        da.Fill(dt);
        return dt;
    }
}

internal enum FormStartPosition { CenterScreen }

/// <summary>frm_message ("Saved Sucessfully" / "Updated Sucessfully"): showing it marks the run as saved.</summary>
internal sealed class frm_message(string text)
{
    [ThreadStatic] private static string? _shown;

    public static string? Shown { get => _shown; set => _shown = value; }
    public FormStartPosition StartPosition { get; set; }
    public DialogResult ShowDialog()
    {
        Shown = text;
        return DialogResult.OK;
    }
}
