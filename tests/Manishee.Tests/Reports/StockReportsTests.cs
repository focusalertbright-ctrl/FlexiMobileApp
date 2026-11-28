using Manishee.Domain.Reports;

namespace Manishee.Tests.Reports;

public class StockReportsTests
{
    [Theory]
    [InlineData(0, "0.00")]
    [InlineData(1234567.891, "12,34,567.89")]   // en-IN grouping, as LoadDecimalDGVForStockReport
    [InlineData(-19, "-19.00")]
    public void Numbers_are_formatted_as_the_desktop(double value, string text) => Assert.Equal(text, StockReports.Format(value));

    private static StockLedgerLine Line(long row, string date = "", double balance = 5) =>
        new(date, "v", "1", 1, 10, 0, 0, balance, 50, 2, "", 0, row, 10, 3000, 7, "");

    [Fact]
    public void Ledger_heading_has_no_numbers_and_sub_total_no_balance()
    {
        var result = StockReports.Ledger([Line(-3), Line(1, "12/09/2026"), Line(2, "Sub Total")], warehouseWise: false, serials: false);
        Assert.Equal(["Date", "Voucher", "Voucher No", "Received Qty", "Received Value", "Issued Qty", "Issued Value", "Balance Qty", "Balance Value", "Avg Rate"],
            result.Columns.Select(c => c.Label));
        Assert.True(result.Rows[0].Emphasis);
        Assert.All(result.Rows[0].Cells.Skip(3), c => Assert.Equal("", c.Text));
        Assert.Equal("5.00", result.Rows[1].Cells[7].Text);
        Assert.True(result.Rows[2].Emphasis);
        Assert.Equal("1.00", result.Rows[2].Cells[3].Text);   // sub total keeps received / issued
        Assert.Equal("", result.Rows[2].Cells[7].Text);       // balance, balance value and average rate blank
        Assert.Equal("", result.Rows[2].Cells[9].Text);
    }

    [Fact]
    public void Warehouse_and_serial_columns_only_when_kept()
    {
        var result = StockReports.Ledger([Line(1)], warehouseWise: true, serials: true);
        Assert.Contains(result.Columns, c => c.Label == "Warehouse");
        Assert.Equal("Serial No", result.Columns[^1].Label);
    }

    [Fact]
    public void Reconciliation_difference_is_physical_minus_stock()
    {
        var line = new StockReconciliationLine(1, "Apple", "Pcs", -69.004, 341.93, 5, 0, "");
        Assert.Equal(74, StockReports.Difference(line, 5));
        var grid = StockReports.Reconciliation([line], false, new Dictionary<string, double> { [StockReports.Key(line)] = 5 });
        Assert.Equal("5.00", grid.Rows[0].Cells[4].Text);
        Assert.Equal("74.00", grid.Rows[0].Cells[5].Text);
    }
}
