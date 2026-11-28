using System.Globalization;
using System.Text.RegularExpressions;

namespace Manishee.Domain.Vouchers;

/// <summary>
/// fdebitAccview / fcreditAccview (Transaction Settings: Normal, Readonly, Body): the party / account box is normal,
/// disabled, or not on the header at all — "Body": each line carries its own (frm_salinv custmerflag / accountflag = 1).
/// </summary>
public enum AccountFieldMode { Normal = 0, ReadOnly = 1, Body = 2 }

/// <summary>
/// fcostcenterview / fwarehouseview: 0 normal, 1 disabled, 2 hidden (the user's own goes in), 3 "Body" — hidden on the
/// header, chosen per line (costcenterflag / warehouseflag = 1).
/// </summary>
public enum PlaceFieldMode { Normal = 0, ReadOnly = 1, Hidden = 2, Body = 3 }

/// <summary>
/// The header settings of a voucher type as frm_salinv applies them when it opens (Load + LoadSettings): every "view"
/// read the way that screen reads it, and the defaults it fills in.
/// </summary>
public sealed class VoucherHeaderSettings(Func<string, string> value)
{
    private int Int(string key) => int.TryParse(value(key), out var v) ? v : 0;
    private static T Mode<T>(int v, T fallback) where T : struct, Enum => Enum.IsDefined(typeof(T), v) ? (T)(object)v : fallback;

    public AccountFieldMode PartyMode => Mode(Int("fdebitAccview"), AccountFieldMode.Normal);
    public AccountFieldMode AccountMode => Mode(Int("fcreditAccview"), AccountFieldMode.Normal);
    public PlaceFieldMode CostCenterMode => Mode(Int("fcostcenterview"), PlaceFieldMode.Normal);
    public PlaceFieldMode WarehouseMode => Mode(Int("fwarehouseview"), PlaceFieldMode.Normal);

    /// <summary>The group whose accounts the party list holds (fdebitAccdef; 0 = every account).</summary>
    public int PartyGroup => Int("fdebitAccdef");

    /// <summary>The group whose accounts the account list holds (fcreditAccdef; 0 = every account).</summary>
    public int AccountGroup => Int("fcreditAccdef");

    /// <summary>The cost center group the list is limited to (fcostcenterdef; 0 = all: LoadCostCenterMaster).</summary>
    public int CostCenterGroup => Int("fcostcenterdef");

    /// <summary>The warehouse group the list is limited to (fwarehousedef; 0 = all: LoadWareHouseMaster).</summary>
    public int WarehouseGroup => Int("fwarehousedef");

    /// <summary>Payment terms selected on a new voucher (fpaymenttermsdef).</summary>
    public int PaymentTermsDefault => Int("fpaymenttermsdef");

    /// <summary>Place of supply selected on a new voucher when not 0 (fplaceofsupplydef).</summary>
    public int PlaceOfSupplyDefault => Int("fplaceofsupplydef");

    /// <summary>Currency selected on a new voucher when not 0 (fcurrencydef).</summary>
    public int CurrencyDefault => Int("fcurrencydef");

    /// <summary>The boxes only these views touch: "1" disables them, anything else leaves them normal.</summary>
    public bool PaymentTermsReadOnly => value("fpaymenttermsview") == "1";
    public bool CurrencyReadOnly => value("fcurrencyview") == "1";
    public bool PlaceOfSupplyReadOnly => value("fplaceofsupplyview") == "1";
    public bool ShipToReadOnly => value("fshiptoview") == "1";
    public bool OrderNoReadOnly => value("fcustomerorderno") == "1";
    public bool OrderDateReadOnly => value("forderdate") == "1";
    public bool DateReadOnly => value("finvoicedate") == "1";
    public bool NumberReadOnly => value("finvoiceno") == "1";

    /// <summary>Update Stock / Make Receipt boxes show only with view "0".</summary>
    public bool UpdateStockVisible => value("fupdatestockview") == "0";
    public bool MakeReceiptVisible => value("fmakereceiptview") == "0";

    /// <summary>The boxes' ticks on a new voucher: Update Stock "1", Make Receipt "1", Add Shipping anything but "0".</summary>
    public bool UpdateStockDefault => value("fupdatestockdef") == "1";
    public bool MakeReceiptDefault => value("fmakereceiptdef") == "1";
    public bool ShipToDefault => value("fshiptodef") != "0";

    /// <summary>chk_update_finance: ticked only with "1".</summary>
    public bool UpdateFinance => value("fupdatefinance") == "1";
}

/// <summary>One grid column from fdgvsettings ("DBname6=fprodid,Fieldname6=Product,view6=Normal,...").</summary>
public sealed record VoucherColumn(
    int Order, string DbName, string Caption, string View, int ColumnIndex,
    string Formula, string FormulaType, bool AddToNet, int PostAccount, string FieldType, string PreloadText = "", int? DisplayIndex = null, int Width = 1)
{
    public bool Visible => !string.Equals(View, "Hidden", StringComparison.OrdinalIgnoreCase);

    /// <summary>The column's preload (fdgvsettings preloadN), or null when it has none.</summary>
    public VoucherPreload? Preload => VoucherPreload.Parse(PreloadText);

    /// <summary>The tax columns frm_salinv fills from the line's tax (LoadSGSTCGSTIGST): their %s and amounts.</summary>
    public bool IsTaxColumn => DbName is "fcgstper" or "fsgstper" or "figstper" or "fcessper" or "fcgstval" or "fsgstval" or "figstval" or "fcessval";

    /// <summary>
    /// For a percentage column ("fcgstper") the hidden amount column it drives ("fcgstval").
    /// Freight keeps the desktop's column spelling (ffrieightval).
    /// </summary>
    public string? AmountColumn => DbName switch
    {
        "ffreightper" => "ffrieightval",
        _ when DbName.EndsWith("per", StringComparison.Ordinal) => DbName[..^3] + "val",
        _ when Regex.IsMatch(DbName, @"^f(beforetax|tax|aftertax)per\d+$") => DbName.Replace("per", "val", StringComparison.Ordinal),
        _ => null
    };
}

/// <summary>Which accounts' rate a preload reads (fl_ratemaster faccountid / fcostcenterid).</summary>
public enum PreloadScope { Overall, Account, CostCenter }

/// <summary>
/// A column's preload (Transaction Settings › Voucher Settings, "preloadN"): "[$]{s|b}{ovr|acc|cos}{0-8}", e.g. "$bovr1".
/// ICommonFunctions.ActivateDgvForPreload / SettingvalueforRates / GetRates: when a product is picked the column gets the
/// product's rate from Rate Master (dbo.overallRate) — selling (s) or buying (b) rate frate, frate1 … frate8 (the digit)
/// for the price book and date, of the overall row (ovr), the line's account (acc) or cost center (cos). Without "$" only an
/// empty cell is filled; with "$" the value is always replaced, also again when the voucher is saved.
/// </summary>
public sealed record VoucherPreload(bool Always, int RateKind, PreloadScope Scope, string Value)
{
    public static VoucherPreload? Parse(string? text)
    {
        var s = text?.Trim() ?? "";
        if (s.Length == 0)
            return null;
        var always = s[0] == '$';
        var rest = always ? s[1..] : s;
        if (rest.Length < 4)
            return null;
        // An unknown rate letter leaves the cell empty (the desktop clears it).
        var kind = rest[0] switch { 's' => 1, 'b' => 2, _ => 0 };
        PreloadScope? scope = rest.Substring(1, 3) switch { "ovr" => PreloadScope.Overall, "acc" => PreloadScope.Account, "cos" => PreloadScope.CostCenter, _ => null };
        return scope is null ? null : new VoucherPreload(always, kind, scope.Value, rest[4..]);
    }
}

/// <summary>fcustomNdtype of a header custom field (ICommonFunctions.GetTransactionCustomization).</summary>
/// <remarks>Date = the desktop's DateTimePicker (always a date, today by default); MaskedDate = a typed dd/MM/yyyy box
/// that may be left empty (stored as 1950-01-01).</remarks>
public enum CustomFieldKind { Text, Number, Decimal, Combobox, MultilineText, Date, MaskedDate, Image }

/// <summary>Header custom field fcustomN (1-30).</summary>
public sealed record VoucherCustomField(int Slot, string Label, string DataType, string View)
{
    /// <summary>The desktop shows the first 15 visible fields on the "Custom" tab, the rest on "Custom1".</summary>
    public const int FieldsPerTab = 15;

    public bool Visible => !string.Equals(View, "Hidden", StringComparison.OrdinalIgnoreCase);

    /// <summary>"Mandatory" and "ReadOnly and Mandatory" must be filled (frm_salinv: "Enter {column}").</summary>
    public bool Mandatory => View.Contains("Mandatory", StringComparison.OrdinalIgnoreCase);

    /// <summary>"ReadOnly" and "ReadOnly and Mandatory": the box is disabled.</summary>
    public bool ReadOnly => View.StartsWith("ReadOnly", StringComparison.OrdinalIgnoreCase);

    public CustomFieldKind Kind => DataType.Trim().ToLowerInvariant() switch
    {
        "number" => CustomFieldKind.Number,
        "decimal" => CustomFieldKind.Decimal,
        "combobox" => CustomFieldKind.Combobox,
        "multiline text" or "multiline" => CustomFieldKind.MultilineText,
        "date" => CustomFieldKind.Date,
        "masked date" => CustomFieldKind.MaskedDate,
        "image" => CustomFieldKind.Image,
        _ => CustomFieldKind.Text
    };

    /// <summary>Desktop box lengths: 100 (TextBox), 1000 (multiline RichTextBox).</summary>
    public int MaxLength => Kind == CustomFieldKind.MultilineText ? 1000 : 100;

    public bool IsDate => Kind is CustomFieldKind.Date or CustomFieldKind.MaskedDate;
}

/// <summary>
/// Attachment slot fimageN (1-5) of the Attachment tab (ICommonFunctions.GetTransactionAttachmentCustomization):
/// a picture stored in fl_attachheader.fimageN.
/// </summary>
public sealed record VoucherAttachmentField(int Slot, string Label, string View)
{
    public bool Visible => Label.Length > 0 && !string.Equals(View, "Hidden", StringComparison.OrdinalIgnoreCase);

    /// <summary>"Mandatory" / "ReadOnly and Mandatory": saving without a picture shows "{label} Attachment Mandatory".</summary>
    public bool Mandatory => View.Contains("Mandatory", StringComparison.OrdinalIgnoreCase);

    public bool ReadOnly => View.StartsWith("ReadOnly", StringComparison.OrdinalIgnoreCase);
}

/// <summary>Footer input slot 0-14 (finput{slot+1}...; stored in fl_screenfooter.fscreen*{slot}).</summary>
/// <remarks>ICommonFunctions.GetCustomizationForFooter: a Decimal box per named slot; the amount beside it is worked out
/// by FooterCalculation (<see cref="VoucherCalculator.FooterValue"/>).</remarks>
public sealed record VoucherFooterInput(int Slot, string Label, string DbName, string View, bool AddToNet, string Formula, string FormulaType, int AccountPosting = 0)
{
    public bool Visible => Label.Length > 0 && !string.Equals(View, "Hidden", StringComparison.OrdinalIgnoreCase);

    /// <summary>"Mandatory" / "ReadOnly and Mandatory": saving with 0 shows "Enter {label}".</summary>
    public bool Mandatory => View is "Mandatory" or "ReadOnly and Mandatory";

    /// <summary>
    /// "ReadOnly" / "ReadOnly and Mandatory": the box is disabled. Not the TCS / overall boxes: GetCustomizationForFooter
    /// disables only the generic ones (the fixed txt_tcspercentage / txt_overalldis / txt_overallfreight stay enabled).
    /// </summary>
    public bool ReadOnly => !IsSpecial && View is "ReadOnly" or "ReadOnly and Mandatory";

    /// <summary>
    /// input12-14 are the desktop's TCS, overall discount and overall freight boxes (txt_tcspercentage, txt_overalldis,
    /// txt_overallfreight): saved and posted like the generic inputs, but worked out by FooterCalculationForTCSDisFreight.
    /// </summary>
    public bool IsSpecial => DbName is "input12" or "input13" or "input14";
}

/// <summary>
/// Parsed settings for one voucher type: fl_salesinvoicetransactionsettings and
/// fl_salesinvoicefootersettings, the rows frm_salinv.LoadSettings reads.
/// </summary>
public sealed class VoucherSettings
{
    /// <summary>fl_screenfooter slot holding the round-off amount.</summary>
    public const int RoundOffSlot = 15;

    /// <summary>fl_screenfooter slot holding the net amount.</summary>
    public const int NetSlot = 16;

    private readonly IReadOnlyDictionary<string, string> _values;

    private VoucherSettings(IReadOnlyDictionary<string, string> values, IReadOnlyList<VoucherColumn> columns,
        IReadOnlyList<VoucherCustomField> customFields, IReadOnlyList<VoucherFooterInput> footerInputs)
    {
        _values = values;
        Columns = columns;
        CustomFields = customFields;
        FooterInputs = footerInputs;
    }

    public IReadOnlyList<VoucherColumn> Columns { get; }
    public IReadOnlyList<VoucherCustomField> CustomFields { get; }
    public IReadOnlyList<VoucherFooterInput> FooterInputs { get; }

    /// <summary>The five attachment slots (fimageNText / fimageNView).</summary>
    public IReadOnlyList<VoucherAttachmentField> Attachments { get; private init; } = [];

    public string Title => Value("fTitle");

    public string Value(string key) => _values.TryGetValue(key, out var v) ? v : "";

    /// <summary>The header fields' views and defaults, as frm_salinv reads them.</summary>
    public VoucherHeaderSettings Header => new(Value);

    /// <summary>Columns whose amounts make up the line net (addtonet=Yes).</summary>
    public IEnumerable<VoucherColumn> NetColumns => Columns.Where(c => c.AddToNet);

    public static VoucherSettings Parse(IReadOnlyDictionary<string, string?> transaction, IReadOnlyDictionary<string, string?> footer)
    {
        var values = transaction.ToDictionary(p => p.Key, p => p.Value?.Trim() ?? "", StringComparer.OrdinalIgnoreCase);
        var f = footer.ToDictionary(p => p.Key, p => p.Value?.Trim() ?? "", StringComparer.OrdinalIgnoreCase);
        string F(string key) => f.TryGetValue(key, out var v) ? v : "";
        string T(string key) => values.TryGetValue(key, out var v) ? v : "";

        var custom = Enumerable.Range(1, 30)
            .Select(i => new VoucherCustomField(i, T($"fcustom{i}Text"), T($"fcustom{i}dtype"), T($"fcustom{i}View")))
            .Where(c => c.Label.Length > 0)
            .ToList();

        var footerInputs = Enumerable.Range(1, 15)
            .Select(i => new VoucherFooterInput(i - 1, F($"finput{i}Text"), F($"finput{i}dbname"), F($"finput{i}View"),
                string.Equals(F($"faddtonet{i}"), "Yes", StringComparison.OrdinalIgnoreCase), F($"fformula{i}"), F($"fformulatype{i}"),
                int.TryParse(F($"faccountposting{i}"), out var post) ? post : 0))
            .ToList();

        return new VoucherSettings(values, ParseGrid(T("fdgvsettings")), custom, footerInputs)
        {
            Attachments = Enumerable.Range(1, 5).Select(i => new VoucherAttachmentField(i, T($"fimage{i}Text"), T($"fimage{i}View"))).ToList()
        };
    }

    private static readonly Regex GridEntry = new(@"(?<key>[A-Za-z]+)(?<n>\d+)=(?<value>[^,]*)", RegexOptions.Compiled);

    /// <summary>Parses fdgvsettings into columns, in settings order.</summary>
    public static IReadOnlyList<VoucherColumn> ParseGrid(string settings)
    {
        var byNumber = new SortedDictionary<int, Dictionary<string, string>>();
        foreach (Match m in GridEntry.Matches(settings ?? ""))
        {
            var n = int.Parse(m.Groups["n"].Value, CultureInfo.InvariantCulture);
            if (!byNumber.TryGetValue(n, out var entry))
                byNumber[n] = entry = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            entry[m.Groups["key"].Value] = m.Groups["value"].Value.Trim();
        }

        return byNumber
            .Where(e => e.Value.TryGetValue("DBname", out var db) && db.Length > 0)
            .Select(e =>
            {
                string V(string k) => e.Value.TryGetValue(k, out var v) ? v : "";
                return new VoucherColumn(e.Key, V("DBname"), V("Fieldname"), V("view"),
                    int.TryParse(V("columnindex"), out var ci) ? ci : 0, V("formula"), V("formulatype"),
                    string.Equals(V("addtonet"), "Yes", StringComparison.OrdinalIgnoreCase),
                    int.TryParse(V("postaccount"), out var pa) ? pa : 0, V("fieldtypes"), V("preload"),
                    int.TryParse(V("index"), out var ix) && ix > 0 ? ix : null, int.TryParse(V("width"), out var w) && w is >= 1 and <= 4 ? w : 1);
            })
            .ToList();
    }
}
