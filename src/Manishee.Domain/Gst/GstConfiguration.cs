using System.Globalization;

namespace Manishee.Domain.Gst;

/// <summary>
/// GST › GST Configuration (frm_gstconfiguration): fl_gstconfiguration, one row for the company. The Company Details tab
/// (name, GSTIN, registration date, state, PIN, turnover, PAN, taxpayer type) is read-only: copied from the company when
/// the configuration is first created. The e-way bill / e-invoice passwords are never shown; left empty, they are kept.
/// </summary>
public sealed class GstConfigurationInput
{
    public string? LegalName { get; set; }

    // Details tab: bank and address details.
    public string? BankName { get; set; }
    public string? Branch { get; set; }
    public string? AccountNo { get; set; }
    public string? BranchIfsc { get; set; }
    public string? ContactPerson { get; set; }
    public string? Mobile { get; set; }
    public string? Phone { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? Email { get; set; }

    // Miscellaneous tab.
    /// <summary>finvoiceno: "Do not validate invoice number in CN/DN".</summary>
    public bool NoInvoiceValidationInCnDn { get; set; }

    /// <summary>fgstvoucher: "Enable voucher validations in mapped GST vouchers".</summary>
    public bool VoucherValidation { get; set; }

    /// <summary>faccountmaster: "Validate GSTIN in Account Master".</summary>
    public bool ValidateGstinInAccounts { get; set; }

    /// <summary>fcol1: "CNDN delinking date applicable from" (the month below).</summary>
    public bool CnDnDelinking { get; set; }

    /// <summary>fdateapplyfrom: the month (first day) the delinking applies from.</summary>
    public DateTime ApplyFrom { get; set; } = new(DateTime.Today.Year, DateTime.Today.Month, 1);

    /// <summary>feinvoicehsn: "Generate e-Invoice HSN/SAC".</summary>
    public bool EInvoiceHsn { get; set; }

    /// <summary>fqrcode: "Generate Dynamic QR Code for B2C Invoice".</summary>
    public bool B2cQrCode { get; set; }

    // E_WayBill / E-Invoice tabs (fcol2 / fcol11 / fcol12, fcol3 / fcol13 / fcol14).
    public bool EWayBillActive { get; set; }
    public string? EWayBillUser { get; set; }
    public string? EWayBillPassword { get; set; }
    public bool EInvoiceActive { get; set; }
    public string? EInvoiceUser { get; set; }
    public string? EInvoicePassword { get; set; }
}

/// <summary>The read-only Company Details tab.</summary>
public sealed record GstCompanyDetails(string Name, string Gstin, DateTime? GstDate, string State, int StateId, string Pin, double Turnover,
    string Pan, string Taxpayer, int TaxpayerId);

public sealed record GstConfiguration(int Id, GstCompanyDetails Company, GstConfigurationInput Input, bool HasEWayBillPassword, bool HasEInvoicePassword);

/// <summary>A row of the VoucherType tab (fl_gstvouchertype).</summary>
public sealed record GstVoucherMapping(int Id, int VoucherType, string VoucherName, string BusinessType, string NatureOfDocument);

/// <summary>frm_gstfield's lists.</summary>
public static class GstMappingOptions
{
    public static readonly IReadOnlyList<string> BusinessTypes = ["B2B", "B2C", "EXP"];
    public static readonly IReadOnlyList<string> NaturesOfDocument = ["Outward Supply", "None", "Delivery Notes"];
}

/// <summary>GST Offline Filling (frm_gstofflinefilling): the GSTR-1 offline tool template's sheets filled from sales invoices.</summary>
public static class GstOfflineSheets
{
    /// <summary>The template's sheets the desktop fills (1-based: b2b,sez,de / b2cl / b2cs / hsn), from row 5.</summary>
    public static readonly IReadOnlyList<int> Filled = [2, 4, 6, 19];
    public const int FirstDataRow = 5;

    /// <summary>LoadFinancialYearMonths: each month of the financial year, "MMMM yyyy".</summary>
    public static IReadOnlyList<DateTime> Months(DateTime start, DateTime end)
    {
        var months = new List<DateTime>();
        for (var m = new DateTime(start.Year, start.Month, 1); m <= end; m = m.AddMonths(1))
            months.Add(m);
        return months;
    }

    /// <summary>
    /// A cell as btn_export_Click writes it: column 7 (Reverse Charge) 0 / 1 as "Y" / "N"; numbers rounded to 2 decimals;
    /// dates (dd/MM/yyyy text or a date) as text "dd-MMM-yy"; on the b2b sheet, Invoice Type "B2B" as "Regular B2B".
    /// </summary>
    public static object? Cell(int sheet, int column, object? value)
    {
        if (value is null or DBNull)
            return null;
        if (column == 6 && value is not DateTime && int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out var flag))
            return flag switch { 0 => "Y", 1 => "N", _ => flag.ToString(CultureInfo.InvariantCulture) };
        switch (value)
        {
            case DateTime d:
                return d.ToString("dd-MMM-yy", CultureInfo.InvariantCulture);
            case double or float or decimal or int or long or short:
                return Math.Round(Convert.ToDouble(value, CultureInfo.InvariantCulture), 2);
        }
        var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var n) && !text.Contains('/'))
            return Math.Round(n, 2);
        if (DateTime.TryParseExact(text.Trim(), ["dd/MM/yyyy", "d/M/yyyy", "dd/MM/yyyy HH:mm:ss"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture);
        if (sheet == 2 && column == 8 && text == "B2B")
            return "Regular B2B";
        return text;
    }
}
