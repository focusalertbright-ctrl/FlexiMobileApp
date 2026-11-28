namespace Manishee.Domain.Gst;

/// <summary>
/// The E_Way Bill, E-Invoice and Export tabs of a voucher (frm_salinv + TransportTabBuilder): what fl_ewaybill, fl_einvoice
/// and fl_eexport hold for it (keyed by fl_header.hid). Lists are stored as the desktop's combo box indexes.
/// </summary>
public sealed class VoucherEDocInput
{
    // ---- E_Way Bill (BuildTransportTab)
    public int TransportMode { get; set; }
    public double Distance { get; set; }
    public string? TransporterName { get; set; }
    public string? TransporterId { get; set; }
    public string? TransDocNo { get; set; }
    public DateTime TransDocDate { get; set; } = DateTime.Today;
    public string? VehicleNo { get; set; }
    public int SupplyType { get; set; }
    public int SubSupplyType { get; set; }
    public int DocType { get; set; }
    public int EwbCancelReason { get; set; }
    public int ETransType { get; set; }
    public double RemainingDistance { get; set; }
    /// <summary>Typed as text (fl_ewaybill's varchar columns hold them as entered; empty when not typed).</summary>
    public string? EwbCancelDate { get; set; }
    public string? EwbRejectDate { get; set; }
    public string? TripSheetNo { get; set; }
    public string? TripSheetDate { get; set; }

    /// <summary>Read-only on the form: filled when the e-way bill is generated.</summary>
    public string? EwbNo { get; set; }
    public string? EwbGenDate { get; set; }
    public string? EwbValidUpto { get; set; }

    // ---- E-Invoice (BuildEinvoiceTab)
    /// <summary>"", Regular, Bill to Shipto, Bill From Ship From, Combination 2 and 3.</summary>
    public int TransactionType { get; set; }
    /// <summary>Typed as text (fl_einvoice's varchar column holds it as entered; empty when not typed).</summary>
    public string? EInvoiceCancelDate { get; set; }
    public int EInvoiceReason { get; set; }
    public string? DespatchName { get; set; }
    public string? DespatchAddress1 { get; set; }
    public string? DespatchAddress2 { get; set; }
    public int DespatchCity { get; set; }
    public string? DespatchPin { get; set; }
    public int DespatchState { get; set; }

    /// <summary>Read-only on the form: filled when the IRN is generated.</summary>
    public string? Irn { get; set; }
    public string? AckNo { get; set; }
    public string? AckDate { get; set; }
    public string? SignedQrCode { get; set; }
    public string? QrCode { get; set; }

    // ---- Export (BuildTransportTabExport)
    public int ClaimRefund { get; set; }
    public int ExportType { get; set; }
    public string? PortCode { get; set; }
    public string? ShippingBillNo { get; set; }
    /// <summary>Typed as text (dd-MM-yyyy); fl_eexport's date column gets it read by <see cref="EDocOptions.TryDate"/>, today when empty.</summary>
    public string? ShippingBillDate { get; set; }
    public string? PortOfLoading { get; set; }
    public string? Destination { get; set; }
    public string? ModeOfShipment { get; set; }

    /// <summary>
    /// ShowOptionSelectionDialog on save, when the IRN or the e-way bill number is still empty: 0 None, 1 e-Invoice, 2 e-Way
    /// Bill, 3 Both. Not stored.
    /// </summary>
    public int Generate { get; set; }

    public bool BothGenerated => !string.IsNullOrWhiteSpace(Irn) && !string.IsNullOrWhiteSpace(EwbNo);
}

/// <summary>
/// Which tabs a voucher type shows (frm_salinv load): it is mapped in GST › Voucher Type (fl_gstvouchertype), and then
/// E_Way Bill when GST Configuration's e-way bill is active (fcol2 "1"), E-Invoice when its e-invoice is (fcol3 "1"), and
/// Export when one of its mappings is the EXP business type.
/// </summary>
public sealed record VoucherEDocState(bool EWayBill, bool EInvoice, bool Export)
{
    public static readonly VoucherEDocState None = new(false, false, false);
    public bool Any => EWayBill || EInvoice || Export;
}

/// <summary>TransportTabBuilder's combo box items, by index.</summary>
public static class EDocOptions
{
    public static readonly IReadOnlyList<string> TransportModes = ["NA", "Road-Regular", "Rail", "Air", "Ship", "Road-ODC", "Ship-ODC"];
    public static readonly IReadOnlyList<string> SupplyTypes = ["Outward", "Inward"];
    public static readonly IReadOnlyList<string> SubSupplyTypes =
        ["Supply", "Import", "Export", "Job Work", "For Own Use", "Job work Returns", "Sales Return", "Others", "SKD/CKD/Lots", "Line Sales", "Recipient Not Known", "Exhibition or Fairs"];
    public static readonly IReadOnlyList<string> DocTypes = ["Tax Invoice", "Bill of Supply", "Bill of Entry", "Challan", "Credit Note", "Others"];
    public static readonly IReadOnlyList<string> EwbCancelReasons =
        ["", "U1-Due to Break Down", "U2-Due to Transshipment", "U3-Others", "U4-First Time", "C1-Duplicate", "C2-Order Cancelled", "C3-Data Entry mistake", "C4-Others",
         "E1-Natural Calamity", "E2-Law and Order Situation", "E3-Accident", "E4-Transshipment", "E5-Other"];
    public static readonly IReadOnlyList<string> ETransTypes =
        ["NA", "OSUP–Outward Supply", "OEXP–Outward Export", "OJOB–Outward Job Work", "OSCD–Outward SKD/CKD", "ORNK–Outward Recipient Not Known", "OFOU-Outward For Own Use",
         "OEOF-Outward Exhibitions & Fairs", "OLNS-Outward Line Sales", "OOTH-Outward Others", "ISUP-Inward Supply", "IIMP-Inward Import", "ISCD-Inward SKD/CKD",
         "IJWR-Inward Job Work Returns", "ISLR-Inward Sales Returns", "IEOF-Inward Exhibitions & Fairs", "IOTH-Inward Others"];
    public static readonly IReadOnlyList<string> EInvoiceTransactionTypes = ["", "Regular", "Bill to Shipto", "Bill From Ship From", "Combination 2 and 3"];
    public static readonly IReadOnlyList<string> EInvoiceReasons = ["", "Duplicate", "Data Entry Mistake"];
    public static readonly IReadOnlyList<string> ClaimRefund = ["No", "Yes"];
    public static readonly IReadOnlyList<string> ExportTypes = ["WPAY", "WOPAY", "SEWP", "SEWOP", "DE"];
    public static readonly IReadOnlyList<string> GenerateOptions = ["None", "e-Invoice", "e-Way Bill", "Both"];

    /// <summary>The E-Invoice transaction type whose despatch-from address is typed on the tab (cmb_SupTyp_SelectedIndexChanged).</summary>
    public const int BillFromShipFrom = 3;

    /// <summary>The index is within the list (anything else is the first entry, as an unchosen combo box).</summary>
    public static int Valid(int index, IReadOnlyList<string> list) => index >= 0 && index < list.Count ? index : 0;

    /// <summary>The shown form of a typed date (Shipping Bill Date).</summary>
    public const string DateFormat = "dd-MM-yyyy";

    private static readonly string[] DateFormats = ["dd-MM-yyyy", "d-M-yyyy", "dd/MM/yyyy", "d/M/yyyy", "dd.MM.yyyy", "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss.fff"];

    /// <summary>A date typed in a text box (dd-MM-yyyy, dd/MM/yyyy, yyyy-MM-dd ...); false when it is not one.</summary>
    public static bool TryDate(string? text, out DateTime date) =>
        DateTime.TryParseExact(text?.Trim(), DateFormats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out date);

    /// <summary>
    /// Distance 0 asks the e-way bill portal to calculate the PIN-to-PIN distance; its reply says it in an alert / remarks
    /// text, e.g. ", Distance between these two pincodes is 172, " or "Distance between 600001 and 560001 is 345".
    /// The kilometres, or null when the reply does not say.
    /// </summary>
    public static double? PortalDistance(string? reply)
    {
        if (string.IsNullOrEmpty(reply))
            return null;
        var m = System.Text.RegularExpressions.Regex.Match(reply, @"distance between .*? is\s*(\d+(?:\.\d+)?)",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        return m.Success && double.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var km) && km > 0
            ? km : null;
    }
}
