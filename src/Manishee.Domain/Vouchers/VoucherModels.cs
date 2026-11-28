namespace Manishee.Domain.Vouchers;

public sealed record FinancialYear(int Id, string Name, DateTime Start, DateTime End);

/// <summary>One row of the voucher register.</summary>
/// <summary>The currency shown before an amount (invoice total on the form and the voucher view).</summary>
public static class CurrencyLabels
{
    /// <summary>
    /// fl_currency.currSymbol (₹, $) when one is stored; otherwise the currency name. A "?" means the symbol was saved
    /// without Unicode and lost, so it counts as none.
    /// </summary>
    public static string For(string? symbol, string? name)
    {
        var s = symbol?.Trim() ?? "";
        return s.Length > 0 && !s.Contains('?') ? s : name?.Trim() ?? "";
    }
}

public sealed class VoucherListItem
{
    public int Id { get; init; }
    public string Number { get; init; } = "";
    public DateTime Date { get; init; }
    public string Party { get; init; } = "";
    public double Net { get; init; }

    /// <summary>The voucher's currency name (fl_currency.currName of fl_header.fcurrency).</summary>
    public string Currency { get; init; } = "";
    public VoucherStatus Status { get; init; }
    public DateTime? CreatedOn { get; init; }
    public string CreatedBy { get; init; } = "";
}

/// <summary>A voucher of the year in register order (Resave Voucher: where to start from).</summary>
public sealed class VoucherNumberItem
{
    public int Id { get; init; }
    public string Number { get; init; } = "";
    public DateTime Date { get; init; }
    public VoucherStatus Status { get; init; }
}

public sealed record VoucherPage(IReadOnlyList<VoucherListItem> Items, int Total, int Page, int PageSize)
{
    public int PageCount => Math.Max(1, (Total + PageSize - 1) / PageSize);
}

/// <summary>Header of a stored voucher (fl_header + the first fl_data row + names).</summary>
public sealed class StoredVoucherHeader
{
    public int Id { get; init; }
    public string Number { get; init; } = "";
    public int FinancialYearId { get; init; }
    public DateTime Date { get; init; }
    public DateTime? DueDate { get; init; }
    public VoucherStatus Status { get; init; }

    public int DebitAccountId { get; init; }
    public string DebitAccount { get; init; } = "";
    public int CreditAccountId { get; init; }
    public string CreditAccount { get; init; } = "";
    public string ShipTo { get; init; } = "";
    public string PlaceOfSupply { get; init; } = "";
    public string CostCenter { get; init; } = "";
    public string Warehouse { get; init; } = "";
    public string PaymentTerms { get; init; } = "";
    public string PriceBook { get; init; } = "";
    public string Currency { get; init; } = "";

    /// <summary>fl_currency.currSymbol of the voucher's currency, as stored.</summary>
    public string CurrencySymbol { get; init; } = "";

    /// <summary>What goes before the totals: the symbol, or the currency name (see <see cref="CurrencyLabels.For"/>).</summary>
    public string CurrencyLabel => CurrencyLabels.For(CurrencySymbol, Currency);
    public int CurrencyDecimals { get; init; } = 2;
    public double ExchangeRate { get; init; }
    public bool UpdateStock { get; init; }
    public bool UpdateFinance { get; init; }
    public bool MakeReceipt { get; init; }

    public string CustomerOrderNo { get; init; } = "";
    public DateTime? CustomerOrderDate { get; init; }
    public string CreatedBy { get; init; } = "";
    public DateTime? CreatedOn { get; init; }
    public DateTime? LastEditedOn { get; init; }

    /// <summary>fl_header.fgross: total before round-off.</summary>
    public double TotalBeforeRoundOff { get; init; }
    public double Taxable { get; init; }

    /// <summary>fl_header.finvoicetot (signed by the voucher's account side; negative for sales).</summary>
    public double InvoiceTotal { get; init; }
}

/// <summary>A stored voucher as read from the database: header, raw line values and footer.</summary>
public sealed class StoredVoucher
{
    public required StoredVoucherHeader Header { get; init; }

    /// <summary>fl_data + fl_screendata + fl_extrabodyN columns per line, plus resolved names (keys starting with "_").</summary>
    public required IReadOnlyList<IReadOnlyDictionary<string, object?>> Lines { get; init; }

    /// <summary>fl_screenfooter row (fscreenperN / fscreenvalueN / fscreenAccpostN), empty when missing.</summary>
    public required IReadOnlyDictionary<string, object?> Footer { get; init; }

    /// <summary>fl_customheaderN values by slot (1-30).</summary>
    public required IReadOnlyDictionary<int, string> Custom { get; init; }

    public int? PreviousId { get; init; }
    public int? NextId { get; init; }
}
