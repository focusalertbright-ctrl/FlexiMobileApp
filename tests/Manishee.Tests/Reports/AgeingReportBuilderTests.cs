using Manishee.Domain.Reports;

namespace Manishee.Tests.Reports;

public class AgeingReportBuilderTests
{
    private static AgeingBill Bill(int account, string name, string no, double invoice, double balance, int days, int vindex = 3000, double adjust = 0) =>
        new(account, name, no, "01/04/2026", "01/05/2026", invoice, adjust, balance, 0, 0, days, no, vindex, 100 + account);

    // Account 31 has three bills (natural number order: 2 before 10); account 5 one bill, sorted first by account id.
    private static readonly AgeingBill[] Bills =
    [
        Bill(31, "Customer1", "10", 1000, 900, 31, adjust: 100),
        Bill(31, "Customer1", "2", 500, 500, 30),
        Bill(5, "Alpha", "7", 250, 250, 181),
        Bill(31, "Customer1", "26-27-001", 200, 200, 180)
    ];

    private static string[] Texts(VoucherReportRow row) => row.Cells.Select(c => c.Text).ToArray();

    [Fact]
    public void BillWise_orders_by_account_then_number_with_a_sub_total_per_party()
    {
        var result = AgeingReportBuilder.Build(AgeingSide.Receivables, AgeingView.BillWise, Bills, out var owners);

        Assert.Equal(["S.No", "Bill No", "Date", "Due Date", "Customer Name", "Invoice Amount", "Adjust Amount", "Balance Amount", "TCS", "Credit Amount",
            "Ageing Days", "0-30 days", "31-60 days", "61-90 days", "91-120 days", "121-180 days", "Above 180 days"], result.Columns.Select(c => c.Label));
        Assert.Equal(["1", "Sub Total", "2", "3", "4", "Sub Total"], result.Rows.Select(r => r.Cells[0].Text));
        Assert.Equal(["7", "", "2", "10", "26-27-001", ""], result.Rows.Select(r => r.Cells[1].Text));
        Assert.True(result.Rows[5].Emphasis);
        Assert.False(result.Rows[4].Emphasis);
        Assert.Null(owners[5]);
        Assert.Equal("26-27-001", owners[4]?.BillNo);
        Assert.Equal(131, result.Rows[2].VoucherId);

        // Customer1's sub total: buckets by days (30 → 0-30, 31 → 31-60, 180 → 121-180).
        var sub = Texts(result.Rows[5]);
        Assert.Equal(["1,700.00", "100.00", "1,600.00"], sub[5..8]);
        Assert.Equal(["500.00", "900.00", "0.00", "0.00", "200.00", "0.00"], sub[11..]);
        // 181 days is above 180.
        Assert.Equal("250.00", result.Rows[0].Cells[16].Text);
    }

    [Fact]
    public void Summary_has_one_row_per_party_and_the_total()
    {
        var result = AgeingReportBuilder.Build(AgeingSide.Payables, AgeingView.Summary, Bills, out _);

        Assert.Equal(["S.No", "Vendor Name", "Invoice Amount", "Adjust Amount", "Balance Amount", "TDS", "Debit Amount",
            "0-30 days", "31-60 days", "61-90 days", "91-120 days", "121-180 days", "Above 180 days"], result.Columns.Select(c => c.Label));
        Assert.Equal(["1", "Alpha", "250.00", "0.00", "250.00"], Texts(result.Rows[0])[..5]);
        Assert.Equal(["2", "Customer1", "1,700.00", "100.00", "1,600.00"], Texts(result.Rows[1])[..5]);
        Assert.Equal(31, result.Rows[1].Group?.MasterId);
        Assert.Null(result.Totals[0]);
        Assert.Equal("1,950.00", result.Totals[2]?.Text);
        Assert.Equal("1,850.00", result.Totals[4]?.Text);
    }

    [Fact]
    public void Amounts_use_indian_grouping_like_the_desktop()
    {
        var result = AgeingReportBuilder.Build(AgeingSide.Receivables, AgeingView.Summary, [Bill(1, "A", "1", 1234567.5, 1234567.5, 0)], out _);

        Assert.Equal("12,34,567.50", result.Rows[0].Cells[2].Text);
        Assert.Equal(1234567.5, result.Rows[0].Cells[2].Number);
    }

    [Fact]
    public void No_bills_gives_no_rows_and_empty_totals()
    {
        var result = AgeingReportBuilder.Build(AgeingSide.Receivables, AgeingView.BillWise, [], out var owners);

        Assert.Empty(result.Rows);
        Assert.Empty(owners);
        Assert.All(result.Totals, Assert.Null);
    }
}
