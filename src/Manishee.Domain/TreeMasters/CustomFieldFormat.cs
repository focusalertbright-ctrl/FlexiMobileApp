using System.Globalization;

namespace Manishee.Domain.TreeMasters;

/// <summary>
/// Converts custom-field values between the stored text (fcustomN nvarchar) and what the form edits,
/// using the formats the desktop writes: numbers as text, combobox as the option id, dates as "yyyy-M-d"
/// with "1950-01-01" meaning empty.
/// </summary>
public static class CustomFieldFormat
{
    public const string EmptyDate = "1950-01-01";

    private static readonly string[] DateFormats =
        ["yyyy-M-d", "yyyy-MM-dd", "d-M-yyyy", "dd-MM-yyyy", "d/M/yyyy", "dd/MM/yyyy", "yyyy-M-d H:mm:ss", "yyyy-MM-dd HH:mm:ss"];

    /// <summary>Stored text to the value shown in the form input.</summary>
    public static string ToInput(CustomFieldType type, string? stored)
    {
        var s = stored?.Trim() ?? "";
        return type switch
        {
            CustomFieldType.Number or CustomFieldType.Decimal => s is "0" or "" ? "" : s,
            CustomFieldType.Combobox => s is "0" ? "" : s,
            CustomFieldType.Date or CustomFieldType.MaskedDate => TryParseDate(s, out var d) ? d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "",
            _ => s
        };
    }

    /// <summary>Form input to stored text; null when the input is not valid for the type.</summary>
    public static string? ToStored(CustomFieldType type, string? input)
    {
        var s = input?.Trim() ?? "";
        switch (type)
        {
            case CustomFieldType.Number:
                if (s.Length == 0) return "0";
                return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n.ToString(CultureInfo.InvariantCulture) : null;
            case CustomFieldType.Decimal:
                if (s.Length == 0) return "0";
                return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) && double.IsFinite(d)
                    ? d.ToString(CultureInfo.InvariantCulture) : null;
            case CustomFieldType.Combobox:
                if (s.Length == 0) return "0";
                return int.TryParse(s, out var id) && id >= 0 ? id.ToString(CultureInfo.InvariantCulture) : null;
            case CustomFieldType.Date:
            case CustomFieldType.MaskedDate:
                if (s.Length == 0) return EmptyDate;
                return TryParseDate(s, out var date) ? $"{date.Year}-{date.Month}-{date.Day}" : null;
            default:
                return s;
        }
    }

    /// <summary>True when the stored/converted value counts as "not filled in" for Mandatory checks.</summary>
    public static bool IsEmpty(CustomFieldType type, string stored) => type switch
    {
        CustomFieldType.Number or CustomFieldType.Decimal or CustomFieldType.Combobox => stored is "" or "0",
        CustomFieldType.Date or CustomFieldType.MaskedDate => !TryParseDate(stored, out _),
        _ => stored.Length == 0
    };

    private static bool TryParseDate(string s, out DateTime date)
    {
        date = default;
        if (s.Length == 0 || !DateTime.TryParseExact(s, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            return false;
        return date.Year > 1950;  // 1950-01-01 / 1900-01-01 are the desktop's "empty" markers
    }
}
