using System.Globalization;
using System.Text.RegularExpressions;

namespace Manishee.Domain.Companies;

/// <summary>
/// Company › Edit Company (frm_companydetails opened with compflg ""): fl_companydetails row 1. The password is the
/// company's (and the Administrator's) password: never shown; left empty, the stored one is kept.
/// </summary>
public sealed class CompanyEditInput
{
    public string? Name { get; set; }

    /// <summary>txt_database in edit mode: the company code (fcode).</summary>
    public string? Code { get; set; }
    public string? Address { get; set; }

    /// <summary>cmb_fintag: the company's current financial year (ffyear), whose dates the form shows.</summary>
    public int FinanceTagId { get; set; }
    public int CityId { get; set; }
    public string? Pin { get; set; }
    public int StateId { get; set; }
    public int CountryId { get; set; }
    public string? Gstin { get; set; }
    public DateTime GstDate { get; set; } = DateTime.Today;

    /// <summary>Previous financial year turn over, as typed.</summary>
    public string? Turnover { get; set; }
    public string? Pan { get; set; }
    public int TaxpayerId { get; set; }
    public int BusinessTypeId { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }
    public string? Email { get; set; }
    public string? Extn { get; set; }
    public string? Phone { get; set; }
    public string? CountryCode { get; set; }
    public string? Mobile { get; set; }
    public string? Website { get; set; }
    public bool Active { get; set; }

    /// <summary>btn_removelogo: back to the Manishee logo.</summary>
    public bool RemoveLogo { get; set; }
}

/// <summary>The company row as stored, for the edit form (no password).</summary>
public sealed record CompanyDetails(CompanyEditInput Input, bool HasLogo);

/// <summary>A row of Financial Master (flview_financemaster).</summary>
public sealed record FinancialYearRow(int Id, string Name, string Code, DateTime Start, DateTime End, bool Active, DateTime? CreatedOn, DateTime? LastEditedOn);

/// <summary>
/// frm_financialyear: the year is chosen by its start date; the end (start + 12 months − 1 day), the name
/// "(dd/MM/yyyy) - (dd/MM/yyyy)" and the code (the start year) follow from it (txt_financyrname / txt_finyr are disabled).
/// </summary>
public static class FinancialYearNaming
{
    public static DateTime End(DateTime start) => start.Date.AddMonths(12).AddDays(-1);

    public static string Name(DateTime start) =>
        $"({start.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}) - ({End(start).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)})";

    public static string Code(DateTime start) => start.Year.ToString(CultureInfo.InvariantCulture);

    /// <summary>SetFinancialYear: a new year starts on 1 April of the Indian financial year containing the date.</summary>
    public static DateTime DefaultStart(DateTime today) => new(today.Month > 3 ? today.Year : today.Year - 1, 4, 1);
}

/// <summary>Field checks shared by Edit Company and GST Configuration (the desktop's messages).</summary>
public static partial class CompanyFieldRules
{
    /// <summary>ICommonFunctions.ValidateEmail.</summary>
    public static bool IsEmail(string email) => EmailPattern().IsMatch(email);

    public static bool IsDigits(string s) => s.Length > 0 && s.All(char.IsAsciiDigit);

    /// <summary>ftaxpayertype 10 needs no GSTIN (unregistered).</summary>
    public const int UnregisteredTaxpayer = 10;

    [GeneratedRegex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$")]
    private static partial Regex EmailPattern();
}
