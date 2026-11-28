using Manishee.Domain.Vouchers;

namespace Manishee.Tests.Vouchers;

public class TransactionImportColumnsTests
{
    [Theory]
    [InlineData("voucher type", "fvouchertype")]
    [InlineData("Narration", "fcustomerorderno")]
    [InlineData("Roff", "fscreenvalue15")]
    [InlineData("Frieight", "ffreightper")]
    [InlineData("fcustom12", "fcustom12")]   // a grid column's own name
    [InlineData("FEXTRA3", "fextra3")]       // grid names match without case, as DataGridView cells do
    [InlineData("fbeforetaxper4", "fbeforetaxper4")]
    public void Excel_headers_map_to_grid_columns(string header, string column) =>
        Assert.Equal(column, TransactionImportColumns.ColumnFor(header));

    [Theory]
    [InlineData("Voucher Type")]  // the desktop's renames are exact
    [InlineData("Remarks")]
    public void Unknown_headers_fill_nothing(string header) => Assert.Null(TransactionImportColumns.ColumnFor(header));

    [Fact]
    public void Grid_shows_columns_in_the_desktops_display_order()
    {
        var shown = TransactionImportColumns.Shown.Select(c => c.Header).Take(13).ToArray();
        Assert.Equal(["VoucherType", "VoucherNo", "FinancialYear", "Debitacc", "CreditAcc", "Tax", "Currency", "Product", "Date", "Due Date",
            "Narration", "Customer Order Date", "Update Stock"], shown);
        Assert.DoesNotContain(TransactionImportColumns.Shown, c => c.Name is "fdisval" or "fscreenvalue0" or "ftaxper1");
        Assert.Contains(TransactionImportColumns.Shown, c => c.Name == "fscreenvalue15" && c.Header == "Roff");
    }

    [Fact]
    public void Screen_data_holds_the_amount_columns_only()
    {
        var columns = TransactionImportColumns.ScreenDataColumns;
        Assert.Contains("fdisper", columns);
        Assert.Contains("fbeforetaxval20", columns);
        Assert.Contains("faftertaxper15", columns);
        Assert.Contains("fnettotalval", columns);
        Assert.DoesNotContain("frate", columns);
        Assert.DoesNotContain("fqty", columns);
        // 10 fixed pairs, 21 before-tax, 10 tax and 15 after-tax pairs.
        Assert.Equal(2 * (10 + 21 + 10 + 15), columns.Count);
    }

    [Theory]
    [InlineData(3000, "sales invoice", false)]
    [InlineData(1, "purchase bill", false)]
    [InlineData(101, "sales return", false)]
    [InlineData(201, "opening stock", true)]
    [InlineData(301, "stock excess", true)]
    [InlineData(1001, "stock shortage", true)]
    [InlineData(3101, "purchase return", false)]
    public void Sample_files_follow_the_voucher_type(int type, string name, bool stock)
    {
        Assert.Equal(name, TransactionImportColumns.TemplateName(type));
        Assert.Equal(stock, TransactionImportColumns.IsStockVoucher(type));
        var headers = TransactionImportColumns.TemplateHeaders(type);
        Assert.Equal(!stock, headers.Contains("DebitAcc"));
        Assert.All(headers, h => Assert.NotNull(TransactionImportColumns.ColumnFor(h)));
    }

    [Fact]
    public void Receipts_have_no_sample_file() => Assert.Null(TransactionImportColumns.TemplateName(701));
}
