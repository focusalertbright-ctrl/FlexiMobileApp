using System.Globalization;
using Dapper;
using Manishee.Domain.Vouchers;
using Microsoft.Data.SqlClient;
using Xunit.Abstractions;

namespace Manishee.Tests.Vouchers;

/// <summary>
/// Recomputes every stored voucher of a type from what was entered (qty, rate, the "…per" entries) and requires
/// the stored amounts and totals to match exactly. Uses the Demo Company (MANISHEE_TEST_DB to override); passes
/// with a note when the database is not reachable.
/// </summary>
public class StoredVoucherGoldenTests(ITestOutputHelper output)
{
    private static string ConnectionString =>
        Environment.GetEnvironmentVariable("MANISHEE_TEST_DB") ?? "Server=.;Database=Manishee00002;Integrated Security=True;TrustServerCertificate=True";

    [Theory]
    [InlineData(3000)]  // Sales Invoice
    [InlineData(1)]     // Purchase Bill
    [InlineData(101)]   // Sales Return
    [InlineData(3101)]  // Purchase Return
    public void Calculator_reproduces_every_stored_voucher(int voucherIndex)
    {
        using var conn = new SqlConnection(ConnectionString);
        try { conn.Open(); }
        catch (SqlException ex)
        {
            output.WriteLine($"Skipped: database not reachable ({ex.Message})");
            return;
        }

        var settings = VoucherSettings.Parse(Row(conn, "SELECT * FROM fl_salesinvoicetransactionsettings WHERE fvoucherindex = @V", voucherIndex),
                                             Row(conn, "SELECT * FROM fl_salesinvoicefootersettings WHERE fvoucherindex = @V", voucherIndex));
        var autoRoundOff = settings.Value("froundoffauto") == "1";
        var stockValueColumn = settings.Value("fstockvalue");
        // fl_vouchertypes.AccountSign: dr (party debited) = -1, cr = +1.
        var sign = conn.ExecuteScalar<string>("SELECT AccountSign FROM fl_vouchertypes WHERE fvouchertype = @V", new { V = voucherIndex })?.Trim() == "cr" ? 1 : -1;
        var entryColumns = VoucherCalculator.Pairs.Select(p => p.Entry).Where(c => c != "ftaxableper").ToList();
        var amountColumns = VoucherCalculator.Pairs.Select(p => p.Amount).ToList();

        // Posted and suspended vouchers; imported ones (3) are never totalled, deleted rows (2) never shown.
        var lines = conn.Query($"""
            SELECT d.fhid, d.fvoucherno, d.fqty, d.frate, d.fgross, {string.Join(", ", entryColumns.Concat(amountColumns).Select(c => "s." + c))},
                   h.fgross AS htotal, h.finvoicetot, f.fscreenvalue15 AS roff, f.fscreenvalue16 AS net, d.ffirstrowflag, d.fcreditamount, d.fdebitamount, d.fstockvalue,
                   (SELECT ISNULL(SUM(p.fcreditamount), 0) FROM fl_data p WHERE p.fhid = d.fhid AND p.ffirstrowflag = 2) AS posted2
            FROM fl_data d
            JOIN fl_header h ON h.hid = d.fhid
            JOIN fl_screendata s ON s.fscreenid = d.fbid
            LEFT JOIN fl_screenfooter f ON f.fscreenid = h.hid
            WHERE d.fvchindex = @V AND d.ffirstrowflag <> 2 AND d.fsuspendflg IN (0, 1)
            ORDER BY d.fhid, d.fseqid
            """, new { V = voucherIndex }).Cast<IDictionary<string, object?>>().ToList();

        var mismatches = new List<string>();
        foreach (var voucher in lines.GroupBy(l => (int)l["fhid"]!))
        {
            var computed = new List<VoucherLineAmounts>();
            foreach (var row in voucher)
            {
                var entry = new VoucherLineEntry
                {
                    Quantity = D(row, "fqty"), Rate = D(row, "frate"),
                    Entries = entryColumns.ToDictionary(c => c, c => D(row, c))
                };
                var line = VoucherCalculator.CalculateLine(settings, entry, 2);
                computed.Add(line);
                // The fstockvalue formula applies to receipt types only (purchase, opening stock, PO, MRN); returns use average cost.
                if (new[] { 1, 201, 501, 601 }.Contains(voucherIndex) && Math.Abs(D(row, "fstockvalue") - VoucherCalculator.StockValue(stockValueColumn, line)) > 0.0000001)
                    mismatches.Add($"{row["fvoucherno"]} fstockvalue: stored {D(row, "fstockvalue")} computed {VoucherCalculator.StockValue(stockValueColumn, line)}");
                foreach (var column in amountColumns.Append("fgross"))
                {
                    var stored = D(row, column);
                    if (Math.Abs(stored - line[column]) > 0.0000001)
                        mismatches.Add($"{row["fvoucherno"]} {column}: stored {stored} computed {line[column]}");
                }
            }

            var first = voucher.First();
            // Add-to-net footer amounts as the voucher posted them (settings may have changed since it was saved): the
            // ffirstrowflag-2 rows hold the round-off and one row per add-to-net footer, each -sign × amount.
            var footerToNet = -sign * D(first, "posted2") - D(first, "roff");
            var totals = VoucherCalculator.Totals(settings, computed, footerToNet, autoRoundOff, 2, autoRoundOff ? 0 : D(first, "roff"));  // manual round-off is an entry
            void Expect(string what, double stored, double value)
            {
                if (Math.Abs(stored - value) > 0.0000001)
                    mismatches.Add($"{first["fvoucherno"]} {what}: stored {stored} computed {value}");
            }
            // Header total and the first row's credit are the body only: footers post on their own rows.
            Expect("header total", D(first, "htotal"), totals.Body);
            Expect("round-off", D(first, "roff"), totals.RoundOff);
            Expect("net", D(first, "net"), totals.Net);
            Expect("first row credit", D(first, "fcreditamount"), -sign * totals.Body);
            Expect("first row debit", D(first, "fdebitamount"), sign * totals.Net);
            Expect("invoice total", D(first, "finvoicetot"), sign * totals.Net);
        }

        output.WriteLine($"{lines.Count} lines in {lines.Select(l => l["fhid"]).Distinct().Count()} vouchers checked; {mismatches.Count} mismatch(es)");
        Assert.True(mismatches.Count == 0, string.Join(Environment.NewLine, mismatches.Take(30)));
    }

    private static double D(IDictionary<string, object?> row, string key) =>
        row.TryGetValue(key, out var v) && v is not null and not DBNull ? Convert.ToDouble(v, CultureInfo.InvariantCulture) : 0;

    private static IReadOnlyDictionary<string, string?> Row(SqlConnection conn, string sql, int v)
    {
        var row = (IDictionary<string, object?>?)conn.QueryFirstOrDefault(sql, new { V = v });
        return row?.ToDictionary(p => p.Key, p => p.Value is null or DBNull ? null : Convert.ToString(p.Value, CultureInfo.InvariantCulture), StringComparer.OrdinalIgnoreCase)
               ?? new Dictionary<string, string?>();
    }
}
