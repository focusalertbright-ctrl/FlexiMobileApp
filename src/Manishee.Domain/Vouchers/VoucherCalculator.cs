using System.Globalization;

namespace Manishee.Domain.Vouchers;

/// <summary>What the user enters on a line: quantity, rate and the "…per" entries (discount %, packing %, tax rates, …).</summary>
public sealed class VoucherLineEntry
{
    public double Quantity { get; init; }
    public double Rate { get; init; }

    /// <summary>Entries by column name, e.g. fdisper = 2, fcgstper = 9. Missing = empty.</summary>
    public IReadOnlyDictionary<string, double> Entries { get; init; } = new Dictionary<string, double>();
}

/// <summary>Calculated line: every fl_data / fl_screendata amount the desktop stores, plus the line net.</summary>
public sealed class VoucherLineAmounts
{
    public required IReadOnlyDictionary<string, double> Values { get; init; }
    public required double Net { get; init; }

    public double this[string column] => Values.TryGetValue(column, out var v) ? v : 0;
}

/// <summary>Total = body (add-to-net columns) + add-to-net footer amounts, before round-off.</summary>
public sealed record VoucherTotalAmounts(double Total, double RoundOff, double Net)
{
    /// <summary>The add-to-net footer amounts included in <see cref="Total"/>.</summary>
    public double FooterToNet { get; init; }

    /// <summary>The body total: what the first row credits and fl_header.fgross holds (footers post on their own rows).</summary>
    public double Body => Total - FooterToNet;
}

/// <summary>
/// The desktop's line and total arithmetic (frm_salinv.formula → ICommonFunctions.ActivateDgvForFormulaType,
/// ActivateDgvFormulaTypeForTaxableValAdd, RateQtyGrossDgvColumn, GetBodyTotal, Roundoff), driven by the grid
/// settings, with the same rounding.
/// </summary>
public static class VoucherCalculator
{
    /// <summary>Evaluation order of frm_salinv.formula: (entry column, amount column).</summary>
    public static readonly IReadOnlyList<(string Entry, string Amount)> Pairs = BuildPairs();

    private static List<(string, string)> BuildPairs()
    {
        var pairs = new List<(string, string)> { ("fdisper", "fdisval"), ("fdisvalueper", "fdisvalueval"), ("fpackingper", "fpackingval"), ("ffreightper", "ffrieightval") };
        for (var i = 0; i <= 20; i++) pairs.Add(($"fbeforetaxper{i}", $"fbeforetaxval{i}"));
        pairs.Add(("ftaxableper", "ftaxableval"));  // marker: taxable value is evaluated here (ActivateDgvFormulaTypeForTaxableValAdd)
        pairs.AddRange([("fcgstper", "fcgstval"), ("fsgstper", "fsgstval"), ("figstper", "figstval"), ("fcessper", "fcessval")]);
        for (var i = 1; i <= 10; i++) pairs.Add(($"ftaxper{i}", $"ftaxval{i}"));
        for (var i = 1; i <= 15; i++) pairs.Add(($"faftertaxper{i}", $"faftertaxval{i}"));
        return pairs;
    }

    /// <summary>
    /// The desktop's rounding: value.ToString() (.NET Framework, 15 significant digits) then
    /// String.Format("{0:#,0.00}") — round half away from zero on the 15-digit value.
    /// </summary>
    public static double Round(double value, int decimals)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
            return 0;
        var d = decimal.Parse(value.ToString("G15", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture);
        return (double)Math.Round(d, decimals, MidpointRounding.AwayFromZero);
    }

    public static VoucherLineAmounts CalculateLine(VoucherSettings settings, VoucherLineEntry entry, int decimals)
    {
        var columns = settings.Columns.ToDictionary(c => c.DbName, StringComparer.OrdinalIgnoreCase);
        var v = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

        // RateQtyGrossDgvColumn: rate made positive and rounded, gross = rate × qty rounded.
        var rate = Round(Math.Abs(entry.Rate), decimals);
        v["fqty"] = entry.Quantity;
        v["frate"] = rate;
        v["fgross"] = Round(rate * entry.Quantity, decimals);

        foreach (var (entryColumn, amountColumn) in Pairs)
        {
            if (entryColumn == "ftaxableper")
            {
                // Taxable value: its own formula (type Value) summed; no entry of its own.
                // Both formula types store the rounded sum.
                if (columns.TryGetValue("ftaxableval", out var taxable) && taxable.Formula.Length > 1)
                    v["ftaxableval"] = Round(FormulaSum(taxable.Formula, v), decimals);
                continue;
            }

            // The entry is made positive and rounded to the amount decimals (perv = LoadDecimalDGV(Abs(perv))).
            var raw = entry.Entries.TryGetValue(entryColumn, out var e) ? e : 0;
            var per = Round(Math.Abs(raw), decimals);
            v[entryColumn] = per;
            if (per == 0)
            {
                v[amountColumn] = 0;
                continue;
            }

            columns.TryGetValue(entryColumn, out var col);
            var formula = col?.Formula ?? "";
            var isValue = string.Equals(col?.FormulaType, "Value", StringComparison.OrdinalIgnoreCase);

            double amount;
            if (formula.Length == 0)
                amount = isValue ? per : 0;                       // flag 1 / no formula
            else if (formula == "-")
                amount = isValue ? -per : 0;                      // flag 2
            else
            {
                var sum = FormulaSum(formula, v);                 // flag 3: "-a+b" negates the whole sum
                amount = isValue ? Round(sum + per, decimals) : Round(sum * per / 100, decimals);
            }
            v[amountColumn] = amount;
        }

        var net = settings.NetColumns.Sum(c => v.TryGetValue(c.DbName, out var x) ? x : 0);
        return new VoucherLineAmounts { Values = v, Net = net };
    }

    /// <summary>
    /// GetBodyTotal (columns in settings order, rows inner) + footer add-to-net, then Roundoff when automatic:
    /// net = Math.Round(total) — banker's rounding, as .NET's default — and round-off = net − total. Otherwise
    /// the round-off typed by the user is added (AutoMaticROFFWithoutAutoMaticRoff).
    /// </summary>
    public static VoucherTotalAmounts Totals(VoucherSettings settings, IReadOnlyList<VoucherLineAmounts> lines, double footerToNet, bool autoRoundOff, int decimals, double manualRoundOff = 0)
    {
        double total = 0;
        foreach (var column in settings.NetColumns)
            foreach (var line in lines)
                total += line[column.DbName];
        total += footerToNet;

        if (!autoRoundOff)
        {
            var roundOff = Round(manualRoundOff, decimals);
            return new VoucherTotalAmounts(total, roundOff, Round(total + roundOff, decimals)) { FooterToNet = footerToNet };
        }
        var net = Math.Round(total);
        return new VoucherTotalAmounts(total, Round(net - total, decimals), net) { FooterToNet = footerToNet };
    }

    /// <summary>
    /// ICommonFunctions.FooterCalculation: the amount of a footer input. The typed value is rounded (LoadDecimalDGV);
    /// Value type: the input (formula "-": negated; a longer formula: the lines' formula sum + input); Percentage type:
    /// the lines' formula sum × input / 100 — 0 without a formula, as on the desktop.
    /// </summary>
    /// <remarks>
    /// The TCS / overall discount / overall freight boxes (<see cref="VoucherFooterInput.IsSpecial"/>) go through
    /// FooterCalculationForTCSDisFreight instead, which has only the Percentage branch: a Value type never gets an amount (0).
    /// </remarks>
    public static double FooterValue(VoucherFooterInput footer, double input, IReadOnlyList<VoucherLineAmounts> lines, int decimals)
    {
        var n = Round(input, decimals);
        if (n == 0)
            return 0;
        var isValue = string.Equals(footer.FormulaType, "Value", StringComparison.OrdinalIgnoreCase);
        if (footer.IsSpecial && isValue)
            return 0;
        var formula = footer.Formula;
        if (formula.Length == 0)
            return isValue ? n : 0;
        if (formula.Length == 1)
            return isValue && formula == "-" ? -n : 0;
        var sum = 0d;
        foreach (var line in lines)
            sum += FormulaSum(formula, line.Values);
        return isValue ? Round(sum + n, decimals) : Round(sum * n / 100, decimals);
    }

    /// <summary>GetDgvColumnValuesFormulaSum: "a+b+c" over the line's current values; a leading '-' negates the sum.</summary>
    public static double FormulaSum(string formula, IReadOnlyDictionary<string, double> values)
    {
        var negate = formula.StartsWith('-');
        var sum = formula.TrimStart('-')
            .Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Sum(name => values.TryGetValue(name, out var x) ? x : 0);
        return negate ? -sum : sum;
    }
    /// <summary>
    /// Stock value of a line (frm_salinv: purchase / opening stock / order / receipt note only): the settings
    /// formula fstockvalue (e.g. "fgross") over the line's amounts. Other voucher types store 0.
    /// </summary>
    public static double StockValue(string formula, VoucherLineAmounts line) =>
        formula.Length == 0 ? 0 : FormulaSum(formula, line.Values);
}