using Manishee.Domain.Vouchers;

namespace Manishee.Tests.Vouchers;

public class VoucherGridTests
{
    private static VoucherSettings Settings(string grid) => VoucherSettings.Parse(
        new Dictionary<string, string?> { ["fdgvsettings"] = grid }, new Dictionary<string, string?>());

    private static string Col(int n, string db, string caption, string view, int columnIndex, string index = "", string type = "", int width = 1) =>
        $"DBname{n}={db},Fieldname{n}={caption},preload{n}=,view{n}={view},index{n}={index},formula{n}=,formulatype{n}=Percentage,addtonet{n}=No," +
        $"Roff{n}=,postaccount{n}=0,columnindex{n}={columnIndex},fieldtypes{n}={type},width{n}={width},";

    [Fact]
    public void Receipt_columns_follow_their_index_as_the_desktop_grid()
    {
        // Manishee00002's Receipt (701): Cheque No idx 1, Cheque Date 2, Amount 5, Bill Adjustment 6, Narration 7.
        var s = Settings(Col(1, "SNo", "SNo", "Readonly", 0) + Col(2, "fdebitacc", "Account", "Hidden", 9) + Col(3, "fgross", "Amount", "Normal", 106, "5")
            + Col(4, "fextra1", "Cheque No", "Normal", 219, "1", "Text") + Col(5, "fextra2", "Cheque Date", "Normal", 220, "2", "Masked Date")
            + Col(6, "fextra3", "Narration", "Mandatory", 221, "7", "Multiline Text", 3) + Col(7, "flinkstatus0", "Bill Adjustment", "Normal", 300, "6"));
        var layout = VoucherGrid.Layout(s, VoucherTypes.Receipt);
        Assert.Equal(["SNo", "Cheque No", "Cheque Date", "Amount", "Bill Adjustment", "Narration"], layout.Select(c => c.Caption));
        Assert.Equal(GridRole.CashAmount, layout[3].Role);
        Assert.Equal(GridRole.Extra, layout[1].Role);   // fextra1 is a field of its own on receipts
        Assert.True(layout[5].Mandatory);
        Assert.Equal(3, layout[5].Width);
        Assert.Equal(ExtraFieldType.MaskedDate, layout[2].FieldType);
    }

    [Fact]
    public void Product_grid_keeps_the_grid_order_and_fextra1_is_the_description()
    {
        var s = Settings(Col(1, "SNo", "SNo", "Readonly", 0) + Col(2, "fqty", "Qty", "Normal", 101) + Col(3, "fprodid", "Item", "Normal", 25)
            + Col(4, "fdesc", "Description", "Hidden", 26) + Col(5, "fextra1", "fextra1", "Normal", 219, "", "Text")
            + Col(6, "fextra2", "Batch", "Readonly", 220, "", "Text") + Col(7, "fgross", "Gross", "Normal", 106) + Col(8, "fdisper", "Disc", "Normal", 107));
        var layout = VoucherGrid.Layout(s, VoucherTypes.SalesInvoice);
        Assert.Equal(["SNo", "Item", "Qty", "Gross", "Disc", "fextra1", "Batch"], layout.Select(c => c.Caption));
        Assert.Equal([GridRole.Number, GridRole.Product, GridRole.Quantity, GridRole.Amount, GridRole.Entry, GridRole.Other, GridRole.Extra], layout.Select(c => c.Role));
        Assert.True(layout[6].ReadOnly);
    }

    [Theory]
    [InlineData(ExtraFieldType.MaskedDate, "", "1950-01-01")]
    [InlineData(ExtraFieldType.Date, "2026-10-13", "2026-10-13")]
    [InlineData(ExtraFieldType.Number, "", "0")]
    [InlineData(ExtraFieldType.Combobox, "5", "5")]
    [InlineData(ExtraFieldType.Decimal, "1.50", "1.5")]
    [InlineData(ExtraFieldType.Text, " abc ", "abc")]
    public void Extra_fields_are_stored_as_the_desktop_stores_them(ExtraFieldType type, string text, string stored)
    {
        var (value, error) = ExtraFields.Parse(type, text, "X");
        Assert.Null(error);
        Assert.Equal(stored, value is DateTime d ? d.ToString("yyyy-MM-dd") : value);
    }

    [Fact]
    public void Bad_extra_values_are_refused()
    {
        Assert.NotNull(ExtraFields.Parse(ExtraFieldType.Number, "1.5", "Qty").Error);
        Assert.NotNull(ExtraFields.Parse(ExtraFieldType.Date, "31/02/2026", "Date").Error);
        Assert.NotNull(ExtraFields.Parse(ExtraFieldType.Text, new string('a', 101), "Note").Error);
        Assert.Null(ExtraFields.Parse(ExtraFieldType.MultilineText, new string('a', 1000), "Note").Error);
    }
}
