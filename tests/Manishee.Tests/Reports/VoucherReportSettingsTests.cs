using Manishee.Domain.Reports;

namespace Manishee.Tests.Reports;

public class VoucherReportSettingsTests
{
    private static readonly ReportSourceColumn[] Sources =
    [
        new("Date", "String", ReportColumnSource.View), new("fgross", "Double", ReportColumnSource.View),
        new("fHSNCode", "String", ReportColumnSource.View), new("fcustom1", "String", ReportColumnSource.CustomHeader)
    ];

    private static VoucherReportSettingRow Row(string column, string alias, string aggregate = "max", int? id = null, string dec = "", string width = "90") => new()
    {
        Id = id, Column = column, Alias = alias, Aggregate = aggregate, Conversion = "false", Total = "yes", Visible = "true", Decimal = dec, Width = width
    };

    [Fact]
    public void Valid_rows_come_back_in_order_with_their_position_as_index_and_the_column_type()
    {
        var input = new VoucherReportSettingsInput
        {
            Mode = VoucherReportMode.Voucher, Rows = [Row("fgross", "Gross", "sum", id: 7, dec: "2"), Row("date", "Date", id: 3), Row("fcustom1", "Lorry No")]
        };
        var (rows, errors) = VoucherReportSettingOptions.Check(input, Sources);
        Assert.Empty(errors);
        Assert.Equal(new[] { 1, 2, 3 }, rows.Select(r => r.Index));
        Assert.Equal(new[] { "fgross", "Date", "fcustom1" }, rows.Select(r => r.Column));   // the column's own spelling
        Assert.Equal(new[] { "Double", "String", "String" }, rows.Select(r => r.DataType));
        Assert.Equal(new int?[] { 7, 3, null }, rows.Select(r => r.Id));
    }

    [Fact]
    public void The_desktop_checks_are_kept()
    {
        var input = new VoucherReportSettingsInput
        {
            Mode = VoucherReportMode.Detail, GroupBy = "fprodid",
            Rows = [Row("Date", "Date", "sum"), Row("fgross", "date", "sum", dec: "5", width: "9x"), Row("nosuch", ""), Row("fgross", "Gross", "")]
        };
        var (_, errors) = VoucherReportSettingOptions.Check(input, Sources);
        Assert.Contains("Rows[0].Aggregate", errors.Keys);   // sum only on Double columns
        Assert.Contains("Rows[1].Alias", errors.Keys);       // aliases are unique, whatever the case
        Assert.Contains("Rows[1].Decimal", errors.Keys);     // 0 to 4
        Assert.Contains("Rows[1].Width", errors.Keys);
        Assert.Contains("Rows[2].Column", errors.Keys);
        Assert.Contains("Rows[2].Alias", errors.Keys);
        Assert.Contains("Rows[3].Aggregate", errors.Keys);
        Assert.Contains("GroupBy", errors.Keys);             // the detail view takes no Group by
        Assert.Contains("", VoucherReportSettingOptions.Check(new VoucherReportSettingsInput(), Sources).Errors.Keys);
    }

    [Fact]
    public void Text_columns_show_a_shared_value_and_are_never_totalled()
    {
        VoucherReportLine Line(int seq, string hsn) => new()
        {
            HeaderId = 1, LineId = seq, Sequence = seq, Number = "ST/1", Date = new DateTime(2026, 4, 1), Status = 0, IsFirst = seq == 1,
            Debit = (1, "P"), Credit = (2, "S"), Product = (3, "I"), CostCenter = (0, ""), Warehouse = (0, ""),
            Values = new Dictionary<string, double> { ["fgross"] = 10 }, Texts = new Dictionary<string, string> { ["fHSNCode"] = hsn }
        };
        VoucherReportColumn[] columns = [new(1, "fHSNCode", "HSN", 1, true, true, "String", null, 120), new(2, "fgross", "Gross", 2, true, true, "Double", 2)];
        var detail = VoucherReportBuilder.Build(VoucherReportMode.Detail, columns, [Line(1, "1001"), Line(2, "1002")], l => l["fgross"]);
        Assert.Equal(new[] { "1001", "1002" }, detail.Rows.Select(r => r.Cells[0].Text));
        Assert.Null(detail.Totals[0]);
        Assert.Equal(20, detail.Totals[1]!.Number);
        var voucher = VoucherReportBuilder.Build(VoucherReportMode.Voucher, columns, [Line(1, "1001"), Line(2, "1002")], l => l["fgross"]);
        Assert.Equal("", voucher.Rows[0].Cells[0].Text);   // lines differ: no single value
        Assert.Equal(120, voucher.Columns[0].Width);
    }
}
