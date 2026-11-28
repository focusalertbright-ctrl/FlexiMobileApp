namespace Manishee.Domain.Reports;

/// <summary>Where a column the report settings can show comes from.</summary>
public enum ReportColumnSource { View, CustomHeader, ExtraBody }

/// <summary>
/// A column a report view can show: one of flview_datareport joined to the voucher type's fl_customheaderN and
/// fl_extrabodyN (the desktop's getcolumnname1), with its .NET type name ("Double", "String", "Int32", ...).
/// </summary>
public sealed record ReportSourceColumn(string Name, string DataType, ReportColumnSource Source);

/// <summary>
/// One row of the desktop's "Setting Reports" grid (frm_setting_reportform, fl_reportvchcolumn). Id is the
/// freportid, null for a row added on this screen.
/// </summary>
public sealed class VoucherReportSettingRow
{
    public int? Id { get; set; }

    /// <summary>freportcolumn / fcolquery: the source column.</summary>
    public string? Column { get; set; }

    /// <summary>faggregate: sum, min, max or count.</summary>
    public string? Aggregate { get; set; }

    /// <summary>fconvertion: "true" to show the Query's result in place of the master id (desktop only).</summary>
    public string? Conversion { get; set; }

    /// <summary>fquery: the conversion's SQL (desktop only; the web never runs it).</summary>
    public string? Query { get; set; }

    /// <summary>fdecimal: 0 to 4, or empty.</summary>
    public string? Decimal { get; set; }

    /// <summary>fwidth: the column width in pixels, or empty.</summary>
    public string? Width { get; set; }

    /// <summary>falies: the column caption.</summary>
    public string? Alias { get; set; }

    /// <summary>ftotal: "yes" or "no".</summary>
    public string? Total { get; set; }

    /// <summary>fvisible: "true" or "false".</summary>
    public string? Visible { get; set; }
}

/// <summary>A report view's settings as edited: the column rows in order and the Setting2 tab (fl_reportconditionsetting).</summary>
public sealed class VoucherReportSettingsInput
{
    public VoucherReportMode Mode { get; set; }
    public List<VoucherReportSettingRow> Rows { get; set; } = [];
    public string? Where { get; set; }
    public string? GroupBy { get; set; }
    public string? OrderBy { get; set; }
}

/// <summary>A settings row as saved: every value checked, in display order.</summary>
public sealed record VoucherReportSettingSave(int? Id, string Column, string Aggregate, string Conversion, string Query, string Decimal, string Width,
    int Index, string Total, string Visible, string Alias, string DataType);

public static class VoucherReportSettingOptions
{
    /// <summary>The desktop grid's dropdowns.</summary>
    public static readonly IReadOnlyList<string> Aggregates = ["sum", "min", "max", "count"];
    public static readonly IReadOnlyList<string> Totals = ["yes", "no"];
    public static readonly IReadOnlyList<string> Visibles = ["true", "false"];
    public static readonly IReadOnlyList<string> Conversions = ["true", "false"];

    /// <summary>fl_reportvchcolumn varchar(50) columns (alias, column, ...).</summary>
    public const int MaxText = 50;

    /// <summary>The desktop's default width for a new column.</summary>
    public const string DefaultWidth = "90";

    /// <summary>Columns the desktop leaves out of the Column Name list: ids and the master columns shown by name elsewhere.</summary>
    public static readonly IReadOnlySet<string> Hidden = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "fbid", "fcostcenter", "fwarehouse", "fprodid", "fdebitacc", "fcreditacc", "Dscreenid", "fvchindex", "ffinid", "fhid", "fcustomid", "feid"
    };

    public static bool IsNumeric(string dataType) => dataType.Trim().ToLowerInvariant() is "double" or "single" or "decimal" or "int16" or "int32" or "int64" or "byte";

    /// <summary>
    /// frm_setting_reportform.btn_save_Click's checks, field keys "Rows[i].Column" etc.: at least one row; every row a
    /// listed column, an aggregate (sum only on Double columns), conversion, total and visible from their lists, a
    /// decimal of 0-4 or none, a whole-number width or none, and an alias not used by another row; the detail view takes
    /// no Group by. Rows come back in order with their position as the index (the desktop saves findex = row number).
    /// </summary>
    public static (IReadOnlyList<VoucherReportSettingSave> Rows, Dictionary<string, string> Errors) Check(VoucherReportSettingsInput input,
        IReadOnlyList<ReportSourceColumn> sources)
    {
        var errors = new Dictionary<string, string>();
        var rows = new List<VoucherReportSettingSave>();
        var bySource = sources.GroupBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var aliases = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        static string T(string? s) => (s ?? "").Trim();
        static bool In(IReadOnlyList<string> list, string value) => list.Contains(value, StringComparer.OrdinalIgnoreCase);

        if (input.Rows.Count == 0)
            errors[""] = "Please enter data before saving.";
        for (var i = 0; i < input.Rows.Count; i++)
        {
            var r = input.Rows[i];
            var key = $"Rows[{i}].";
            var column = T(r.Column);
            var alias = T(r.Alias);
            var aggregate = T(r.Aggregate).ToLowerInvariant();
            var conversion = T(r.Conversion).ToLowerInvariant();
            var total = T(r.Total).ToLowerInvariant();
            var visible = T(r.Visible).ToLowerInvariant();
            var dec = T(r.Decimal);
            var width = T(r.Width);
            var row = i + 1;

            if (column.Length == 0)
                errors[key + "Column"] = $"Please enter a value for 'ColumnName' in row {row}.";
            else if (!bySource.TryGetValue(column, out _))
                errors[key + "Column"] = $"'{column}' is not a column of this voucher's report.";
            if (alias.Length == 0)
                errors[key + "Alias"] = $"Please enter a value for 'Alias' in row {row}.";
            else if (alias.Length > MaxText)
                errors[key + "Alias"] = $"Alias can be at most {MaxText} characters.";
            else if (!aliases.Add(alias))
                errors[key + "Alias"] = $"Duplicate data found in Alias column: {alias} already inserted.";
            if (!In(Aggregates, aggregate))
                errors[key + "Aggregate"] = $"Please enter a value for 'Aggregate' in row {row}.";
            else if (aggregate == "sum" && bySource.TryGetValue(column, out var s) && !s.DataType.Equals("Double", StringComparison.OrdinalIgnoreCase))
                errors[key + "Aggregate"] = "Please select a valid Aggregation value (sum is for amount and quantity columns).";
            if (!In(Conversions, conversion))
                errors[key + "Conversion"] = "Choose true or false.";
            if (!In(Totals, total))
                errors[key + "Total"] = "Choose yes or no.";
            if (!In(Visibles, visible))
                errors[key + "Visible"] = "Choose true or false.";
            if (dec.Length > 0 && !(dec.Length == 1 && dec[0] is >= '0' and <= '4'))
                errors[key + "Decimal"] = $"Invalid data in Decimal column: {dec} is not a number between 0 and 4.";
            if (width.Length > 0 && (width.Length > 4 || !width.All(char.IsAsciiDigit)))
                errors[key + "Width"] = $"Invalid data in Width column: {width} is not a valid number.";

            bySource.TryGetValue(column, out var source);
            rows.Add(new VoucherReportSettingSave(r.Id is > 0 ? r.Id : null, source?.Name ?? column, aggregate, conversion, r.Query?.Trim() ?? "", dec, width,
                row, total, visible, alias, source?.DataType ?? ""));
        }
        if (input.Mode == VoucherReportMode.Detail && T(input.GroupBy).Length > 0)
            errors["GroupBy"] = "The detail view does not accept Group by.";
        return (rows, errors);
    }
}
