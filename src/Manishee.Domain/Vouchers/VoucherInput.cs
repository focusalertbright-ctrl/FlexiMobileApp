namespace Manishee.Domain.Vouchers;

/// <summary>A voucher as entered on the web form (frm_salinv's header controls and grid).</summary>
public sealed class VoucherInput
{
    public int Id { get; set; }

    /// <summary>Blank on create: the next number is assigned (ICommonFunctions.NextGetVno).</summary>
    public string? Number { get; set; }

    /// <summary>The next number shown on the new form; left unchanged, the number is assigned again at save time.</summary>
    public string? SuggestedNumber { get; set; }

    /// <summary>Allow User ("A"): the number typed by a user with the "allowusercontrol" right is kept.</summary>
    public bool UserNumber { get; set; }

    public DateTime Date { get; set; } = DateTime.Today;
    public DateTime DueDate { get; set; } = DateTime.Today;
    public int PartyId { get; set; }

    /// <summary>Text of the type-to-search party box ("Name #id"); resolved when PartyId is 0.</summary>
    public string? PartyText { get; set; }
    public int AccountId { get; set; }
    public int PlaceOfSupplyId { get; set; }
    public int ShipToId { get; set; }

    /// <summary>"Add Shipping": a ship to (of the party) must be chosen; off = no ship to. Stored as fshipto &lt;&gt; 0.</summary>
    public bool AddShipping { get; set; }
    public int PaymentTermsId { get; set; }
    public int PriceBookId { get; set; }
    public int CostCenterId { get; set; }
    public int WarehouseId { get; set; }
    public int CurrencyId { get; set; }
    public bool UpdateStock { get; set; } = true;

    /// <summary>Round-off typed by the user; used when the voucher type has no automatic round-off.</summary>
    public double RoundOff { get; set; }
    public string? CustomerOrderNo { get; set; }
    public DateTime? CustomerOrderDate { get; set; }

    /// <summary>Header custom fields by slot (1-30).</summary>
    public Dictionary<int, string?> Custom { get; set; } = [];

    /// <summary>Footer inputs as typed, by slot (0-14, fl_screenfooter.fscreenperN).</summary>
    public Dictionary<int, string?> Footer { get; set; } = [];

    /// <summary>Attachment slots whose stored picture the user removes (Attachment tab "Remove").</summary>
    public List<int> RemoveAttachments { get; set; } = [];

    /// <summary>Pictures uploaded on this save, by slot (filled from the request's files, not bound from fields).</summary>
    public Dictionary<int, byte[]> UploadedAttachments { get; set; } = [];

    public List<VoucherLineInput> Lines { get; set; } = [];

    /// <summary>Cash vouchers: the amount of their single line.</summary>
    public double Amount { get; set; }

    /// <summary>Cash vouchers: the line's extra fields by column (fextra1 = Cheque No, fextra2 = Cheque Date, ...).</summary>
    public Dictionary<string, string?> Extras { get; set; } = [];

    /// <summary>Cash and journal vouchers: the part not adjusted against bills is "on account" (true) or a new reference.</summary>
    public bool RemainderOnAccount { get; set; } = true;

    /// <summary>
    /// Bill-wise adjustment against the party's open bills; the rest of the net becomes a new reference. Journal kind: the
    /// first line's customer / supplier account and its debit or credit (frm_salinv faddition1 of that row).
    /// </summary>
    public List<BillAdjustmentInput> Adjustments { get; set; } = [];

    /// <summary>Set when the user confirmed the negative-stock warning (desktop: Yes on "you want to continue").</summary>
    public bool ConfirmNegativeStock { get; set; }

    /// <summary>The E_Way Bill / E-Invoice / Export tabs (shown for voucher types mapped in GST › Voucher Type).</summary>
    public Manishee.Domain.Gst.VoucherEDocInput EDoc { get; set; } = new();
}

public sealed class VoucherLineInput
{
    public int ProductId { get; set; }

    /// <summary>Text typed for the product ("Name #id" from the datalist); resolved to ProductId when that is 0.</summary>
    public string? ProductText { get; set; }

    /// <summary>Stored in fl_extrabodyN.fextra1; defaults to the product's print name.</summary>
    public string? Description { get; set; }

    public int UnitId { get; set; }
    public double Quantity { get; set; }
    public double Rate { get; set; }
    public int TaxId { get; set; }

    /// <summary>Visible entry columns other than tax rates (fdisper, fpackingper, …).</summary>
    public Dictionary<string, double> Entries { get; set; } = [];

    // "Body" settings (Transaction Settings view "Body"): the line's own party, account, cost center and warehouse
    // (the grid's fdebitacc / fcreditacc / fcostcenter / fwarehouse cells). Ignored when the header holds them.
    public int PartyId { get; set; }

    /// <summary>Text of the line's type-to-search party box; resolved when PartyId is 0.</summary>
    public string? PartyText { get; set; }
    public int AccountId { get; set; }
    public int CostCenterId { get; set; }
    public int WarehouseId { get; set; }

    // Journal kind (journal, contra, opening balance): the line's account is PartyId / PartyText (the grid's fdebitacc),
    // with a debit or a credit amount (fdebitamount / fcreditamount cells) and its extra fields (fextra1 = Narration, ...).
    public double Debit { get; set; }
    public double Credit { get; set; }
    public Dictionary<string, string?> Extras { get; set; } = [];

    /// <summary>
    /// Serial numbers of the line (Inventory Settings "Enable Serial No"; frm_salinv's faddition2 cell filled by
    /// frm_Serialnotrack): one per line of text, "serial" or "serial&lt;TAB&gt;alias" (<see cref="VoucherSerials"/>).
    /// </summary>
    public string? SerialText { get; set; }

    /// <summary>
    /// The line's supply chain links by column (0 = flink ... 4 = flink4; <see cref="VoucherLinkFlows"/>): the source line's
    /// own link id, or the id of the line it was linked to (frm_salinv's flink cells). Missing / 0 = none.
    /// </summary>
    public Dictionary<int, int> Links { get; set; } = [];

    /// <summary>"abbr-number" of the voucher the line is linked to (frm_salinv's flinkstatus0 cell); shown, not saved.</summary>
    public string? LinkStatus { get; set; }

    public bool IsBlank => ProductId == 0 && string.IsNullOrWhiteSpace(ProductText) && Quantity == 0 && Rate == 0;

    /// <summary>A journal line with nothing entered (skipped, as the desktop skips rows without an account).</summary>
    public bool IsBlankEntry => PartyId == 0 && string.IsNullOrWhiteSpace(PartyText) && Debit == 0 && Credit == 0
        && Extras.Values.All(string.IsNullOrWhiteSpace);
}

/// <summary>A serial number with its alias, as typed or picked in the serial number window.</summary>
public sealed record VoucherSerial(string No, string Alias);

/// <summary>
/// A serial number in stock: a stock-in row of fl_snotracking (fstype 0) whose serial no voucher has issued yet, with the
/// voucher that brought it in (fvoucherno, fvoucherdate, fvoucherinfo = its party, fcostid, fvindex).
/// </summary>
public sealed record SerialInStock(string No, string Alias, string VoucherNo, DateTime Date, string Info, int CostCenter, int VoucherIndex);

/// <summary>
/// A serial written for a line: stock in (fstype 0) records this voucher; stock out (fstype 1) copies the stock-in row it
/// issues (<paramref name="Source"/>), as frm_Serialnotrack carries fvoucherno / fvoucherinfo / fcostid / fvindex / fdate.
/// </summary>
public sealed record VoucherSerialWrite(string No, string Alias, SerialInStock? Source);

/// <summary>
/// A line's serial numbers as the form posts them (<see cref="VoucherLineInput.SerialText"/>): one per line of text, the
/// alias after a tab. frm_Serialnotrack refuses ';', ''' and ',' in both ("The string contains special characters.").
/// </summary>
public static class VoucherSerials
{
    /// <summary>fl_snotracking.fserialno / faliasno: varchar(200).</summary>
    public const int MaxLength = 200;

    public static List<VoucherSerial> Parse(string? text)
    {
        var list = new List<VoucherSerial>();
        foreach (var raw in (text ?? "").Split('\n'))
        {
            var parts = raw.TrimEnd('\r').Split('\t');
            var no = parts[0].Trim();
            if (no.Length > 0)
                list.Add(new VoucherSerial(no, parts.Length > 1 ? parts[1].Trim() : ""));
        }
        return list;
    }

    public static string Format(IEnumerable<VoucherSerial> serials) =>
        string.Join("\n", serials.Select(s => s.Alias.Length > 0 ? $"{s.No}\t{s.Alias}" : s.No));

    /// <summary>The characters the desktop refuses in a serial or alias number.</summary>
    public static bool HasSpecialCharacters(string text) => text.IndexOfAny([';', '\'', ',', '\t']) >= 0;
}

public sealed class BillAdjustmentInput
{
    /// <summary>Bill number: fl_billadjust.fRef + 432147483648 of the bill's new-reference row.</summary>
    public long BillNo { get; set; }
    public double Amount { get; set; }
}

/// <summary>
/// The journal line with bills (frm_salinv voucherfdflg 18 / 19 / 22, Frm_billadjustment flgchk 2): its account, its side as
/// fl_billadjust signs it (refformula "dr" -1, "cr" +1) and the amount (positive).
/// </summary>
public sealed record JournalBillLine(int AccountId, int Side, double Amount);

/// <summary>An open bill of a party (frm_billadjust's pending list).</summary>
public sealed record OpenBill(long BillNo, string Voucher, DateTime Date, DateTime DueDate, double Balance);

/// <summary>Master data a voucher copies onto its rows.</summary>
public sealed class VoucherPartyInfo
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public int AccountType { get; init; }
    public int TaxPayer { get; init; }
    public int BusinessType { get; init; }
    public int State { get; init; }
    public double CreditLimit { get; init; }
    public double CreditDays { get; init; }
    public int PaymentTerms { get; init; }

    /// <summary>Stock vouchers have no party: frm_salinv saves fdebitacc / fcreditacc 0 and facctype -1.</summary>
    public static readonly VoucherPartyInfo None = new() { Id = 0, AccountType = -1 };
}

public sealed class VoucherProductInfo
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string PrintName { get; init; } = "";
    public int TaxId { get; init; }
    public int ProductType { get; init; }
    public int Category { get; init; }
    public int ValuationMethod { get; init; }
    public int Counter { get; init; }
    public int Brand { get; init; }
    public int Location { get; init; }
    public int MedicalCategory { get; init; }
    public int Schedule { get; init; }
    public int Pharmacology { get; init; }
    public int Formulation { get; init; }
    public int Manufacturer { get; init; }
    public int BaseUnitId { get; init; }

    /// <summary>Units offered for the product (fl_unitconversion funit1-6) with their conversion to the base unit.</summary>
    public IReadOnlyList<VoucherUnitOption> Units { get; init; } = [];

    /// <summary>The "product" of a cash voucher line (no product; the desktop writes fprodtype = -1).</summary>
    public static readonly VoucherProductInfo None = new() { Id = 0, ProductType = -1 };
}

public sealed record VoucherUnitOption(int UnitId, string Name, double Conversion);

public sealed record VoucherTaxRates(int Id, string Name, double Cgst, double Sgst, double Igst, double Cess);

/// <summary>A calculated line ready to write.</summary>
public sealed class VoucherLineWrite
{
    public required VoucherProductInfo Product { get; init; }
    public required string Description { get; init; }
    public required VoucherUnitOption Unit { get; init; }
    public required int TaxId { get; init; }
    public required double Quantity { get; init; }
    public required VoucherLineAmounts Amounts { get; init; }

    /// <summary>Extra fields written to fl_extrabodyN besides the description (typed: string, DateTime, int).</summary>
    public IReadOnlyDictionary<string, object?> Extras { get; init; } = new Dictionary<string, object?>();

    /// <summary>
    /// The row's party (fdebitacc and the party columns facctype / ftaxpayer / fbusinesstype), account (fcreditacc), cost
    /// center and warehouse: the header's, or the line's own where the settings put them in the body. Null = the header's.
    /// </summary>
    public VoucherPartyInfo? Party { get; init; }
    public int? AccountId { get; init; }
    public int? CostCenterId { get; init; }
    public int? WarehouseId { get; init; }

    /// <summary>The line's index in the posted lines (where the stock check puts the cursor, as frm_salinv on its fqty cell).</summary>
    public int LineIndex { get; init; } = -1;

    /// <summary>Serial numbers written to fl_snotracking for the line (serial tracking on); none otherwise.</summary>
    public IReadOnlyList<VoucherSerialWrite> Serials { get; init; } = [];

    /// <summary>Supply chain link ids written to fl_data.flink / flink1 ... by column (checked); 0 = none.</summary>
    public IReadOnlyDictionary<int, int> Links { get; init; } = new Dictionary<int, int>();

    /// <summary>
    /// Journal kind: credit − debit of the line (fl_data.fdebitamount; frm_salinv saves a debit negated, a credit as it is).
    /// <see cref="Party"/> is the line's account and <see cref="AccountId"/> the account it posts against.
    /// </summary>
    public double JournalAmount { get; init; }
}

/// <summary>
/// One footer slot to store: fscreenperN = the input, fscreenvalueN = its amount, fscreenAccpostN = the account. An
/// add-to-net slot with an amount also gets its own posting row in fl_data.
/// </summary>
public sealed record VoucherFooterWrite(int Slot, double Input, double Value, int Account, bool AddToNet);

/// <summary>Everything the repository writes for one voucher.</summary>
public sealed class VoucherWrite
{
    public required VoucherDefinition Type { get; init; }
    public required int FinancialYearId { get; init; }
    public required VoucherInput Header { get; init; }
    public required VoucherPartyInfo Party { get; init; }
    public required IReadOnlyList<VoucherLineWrite> Lines { get; init; }
    public required VoucherTotalAmounts Totals { get; init; }
    public required double Taxable { get; init; }
    public required bool Suspended { get; init; }
    public required bool UpdateFinance { get; init; }

    /// <summary>Bills are written (fl_billadjust): the voucher posts to accounts and its party is a customer / supplier.</summary>
    public bool BillWise { get; init; }
    public required int RoundOffAccountId { get; init; }
    public required IReadOnlyList<VoucherCustomField> CustomFields { get; init; }

    /// <summary>Footer slots 0-14 with a name, as frm_salinv writes them to fl_screenfooter (unnamed slots stay 0).</summary>
    public IReadOnlyList<VoucherFooterWrite> Footer { get; init; } = [];

    /// <summary>Attachment slots to change: a picture to store, or null for "no picture" (the desktop's placeholder).</summary>
    public IReadOnlyDictionary<int, byte[]?> AttachmentChanges { get; init; } = new Dictionary<int, byte[]?>();

    /// <summary>Settings fstockvalue: formula over the line amounts giving the stock value of stock-in rows (purchase: fgross).</summary>
    public string StockValueColumn { get; init; } = "";

    /// <summary>Validated adjustments (amounts positive, as typed) with the adjusted bill's due date.</summary>
    public IReadOnlyList<(long BillNo, double Amount, DateTime DueDate)> Adjustments { get; init; } = [];

    /// <summary>freftype of the part not adjusted: 1 new reference, 2 on account.</summary>
    public int RemainderRefType { get; init; } = 1;

    /// <summary>
    /// Journal kind: the line carrying the bills instead of the header party (its account, its side - debit -1, credit +1 -
    /// and its amount); null = the header party with the voucher's sign and net.
    /// </summary>
    public JournalBillLine? JournalBill { get; init; }

    /// <summary>
    /// Link columns whose flow from this voucher is enabled: each product line without a link id there gets a new one
    /// (frm_salinv → UpdateSupplyLink: MAX + 1 of the column).
    /// </summary>
    public IReadOnlyList<int> NewLinkColumns { get; init; } = [];
    public required int UserId { get; init; }
    public required int RoleId { get; init; }
    public required DateTime Now { get; init; }
    public required string ComputerName { get; init; }
}
