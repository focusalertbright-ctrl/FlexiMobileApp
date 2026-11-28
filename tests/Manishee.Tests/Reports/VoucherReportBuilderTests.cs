using Manishee.Domain.Reports;

namespace Manishee.Tests.Reports;

public class VoucherReportBuilderTests
{
    private static VoucherReportLine Line(int hid, int seq, string no, DateTime date, int party, int product, double qty, double gross, double cgstPer, double cgst,
        double net, double roff, int costCenter = 1) => new()
    {
        HeaderId = hid, LineId = hid * 10 + seq, Sequence = seq, Number = no, Date = date, Status = 0, IsFirst = seq == 1,
        Debit = (party, $"Party{party}"), Credit = (9, "Sales"), Product = (product, $"Item{product}"),
        CostCenter = (costCenter, $"CC{costCenter}"), Warehouse = (1, "Main"),
        Values = new Dictionary<string, double>
        {
            ["fqty"] = qty, ["fgross"] = gross, ["fcgstper"] = cgstPer, ["fcgstval"] = cgst, ["fscreenvalue16"] = net, ["fscreenper16"] = net, ["fscreenvalue15"] = roff
        }
    };

    private static VoucherReportColumn Col(int index, string name, string label, string type = "Double") => new(index, name, label, index, true, true, type, null);

    private static readonly VoucherReportColumn[] Columns =
    [
        Col(1, "Date", "Date", "String"), Col(2, "InvoiceNo", "Invoice No", "String"), Col(3, "fdebitacc1", "Customer", "Int32"),
        Col(4, "fqty", "Quantity"), Col(5, "fgross", "Gross"), Col(6, "fcgstper", "CGST"), Col(7, "fcgstval", "CGST Value"),
        Col(8, "fscreenvalue15", "Roff"), Col(9, "fscreenper16", "Net Amount")
    ];

    // Two invoices: ST/2 with two lines (net 1,180 incl. -0.2 round-off), ST/10 with one line.
    private static readonly VoucherReportLine[] Lines =
    [
        Line(1, 1, "ST/2", new DateTime(2026, 4, 5), 7, 100, 2, 600, 9, 54, 1180, -0.2),
        Line(1, 2, "ST/2", new DateTime(2026, 4, 5), 7, 101, 1, 400, 9, 36, 1180, -0.2),
        Line(2, 1, "ST/10", new DateTime(2026, 5, 1), 8, 100, 5, 1000, 6, 60, 1060, 0)
    ];

    private static double LineNet(VoucherReportLine l) => l["fgross"] + 2 * l["fcgstval"];

    private static string[] Texts(VoucherReportRow row) => row.Cells.Select(c => c.Text).ToArray();

    [Fact]
    public void Voucher_wise_sums_the_lines_and_counts_the_net_once()
    {
        var r = VoucherReportBuilder.Build(VoucherReportMode.Voucher, Columns, Lines, LineNet);
        Assert.Equal(2, r.Rows.Count);
        Assert.Equal(new[] { "05/04/2026", "ST/2", "Party7", "3", "1,000.00", "9.00", "90.00", "-0.20", "1,180.00" }, Texts(r.Rows[0]));
        Assert.Equal(1, r.Rows[0].VoucherId);
        Assert.Equal(2240, r.Totals[8]!.Number);   // 1,180 + 1,060, not 1,180 × 2 lines
        Assert.Equal(2000, r.Totals[4]!.Number);
        Assert.Null(r.Totals[5]);                  // rates are not totalled
    }

    [Fact]
    public void Summary_views_graph_net_value_and_quantity_per_row()
    {
        var month = VoucherReportBuilder.Build(VoucherReportMode.Month, Columns, Lines, LineNet).Chart!;
        Assert.True(month.ByPeriod);
        Assert.True(month.HasQuantity);
        Assert.Equal(new[] { "April-2026", "May-2026" }, month.Points.Select(p => p.Label));
        Assert.Equal(new[] { 1180d, 1060d }, month.Points.Select(p => p.Value));   // the voucher net once, not per line
        Assert.Equal(new[] { 3d, 5d }, month.Points.Select(p => p.Quantity));

        var product = VoucherReportBuilder.Build(VoucherReportMode.Product, Columns, Lines, LineNet).Chart!;
        Assert.False(product.ByPeriod);
        Assert.Equal(new[] { "Item100", "Item101" }, product.Points.Select(p => p.Label));
        Assert.Equal(new[] { 708d + 1120, 472d }, product.Points.Select(p => p.Value));   // the lines' own net

        Assert.Null(VoucherReportBuilder.Build(VoucherReportMode.Voucher, Columns, Lines, LineNet).Chart);
    }

    [Fact]
    public void Bars_by_master_are_largest_first_with_the_rest_as_others()
    {
        var points = Enumerable.Range(1, 20).Select(i => new VoucherReportChartPoint($"P{i}", i * 10, i)).ToList();
        var bars = new VoucherReportChart(points, ByPeriod: false, HasQuantity: true).Bars(quantity: true);
        Assert.Equal(VoucherReportChart.Top + 1, bars.Count);
        Assert.Equal(("P20", 20d), bars[0]);
        Assert.Equal(("Others (5)", 15d), bars[^1]);   // P1..P5: 1+2+3+4+5

        var periods = new VoucherReportChart(points, ByPeriod: true, HasQuantity: true).Bars(quantity: false);
        Assert.Equal(points.Select(p => p.Label), periods.Select(b => b.Label));   // every period, in date order
    }

    [Fact]
    public void Voucher_numbers_sort_naturally()
    {
        var r = VoucherReportBuilder.Build(VoucherReportMode.Voucher, Columns, Lines.Reverse().ToArray(), LineNet);
        Assert.Equal(new[] { "ST/2", "ST/10" }, r.Rows.Select(x => x.Cells[1].Text));
    }

    [Fact]
    public void Detail_rows_carry_their_own_net_and_the_round_off_on_the_first_line()
    {
        var r = VoucherReportBuilder.Build(VoucherReportMode.Detail, Columns, Lines, LineNet);
        Assert.Equal(3, r.Rows.Count);
        Assert.Equal("708.00", r.Rows[0].Cells[8].Text);   // 600 + 2 × 54
        Assert.Equal("-0.20", r.Rows[0].Cells[7].Text);
        Assert.Equal("", r.Rows[1].Cells[7].Text);
    }

    [Fact]
    public void Month_rows_use_the_desktop_label_and_sum_each_voucher_once()
    {
        var r = VoucherReportBuilder.Build(VoucherReportMode.Month, Columns, Lines, LineNet);
        Assert.Equal(new[] { "April-2026", "May-2026" }, r.Rows.Select(x => x.Cells[0].Text));
        Assert.Equal(1180, r.Rows[0].Cells[8].Number);
        Assert.Equal("Party7", r.Rows[0].Cells[2].Text);   // one party in April: shown
        var both = VoucherReportBuilder.Build(VoucherReportMode.Year, Columns, Lines, LineNet).Rows.Single();
        Assert.Equal("", both.Cells[1].Text);               // two invoices in the year: no single number
        Assert.Equal("", both.Cells[2].Text);
    }

    [Fact]
    public void Party_rows_are_by_name_and_mixed_rates_are_left_blank()
    {
        var lines = Lines.Append(Line(3, 1, "ST/11", new DateTime(2026, 5, 2), 7, 102, 1, 100, 6, 6, 112, 0)).ToArray();
        var r = VoucherReportBuilder.Build(VoucherReportMode.Party, Columns, lines, LineNet);
        Assert.Equal(new[] { "Party7", "Party8" }, r.Rows.Select(x => x.Cells[2].Text));
        Assert.Equal("", r.Rows[0].Cells[5].Text);          // 9% and 6%
        Assert.Equal(1292, r.Rows[0].Cells[8].Number);      // 1,180 + 112
    }

    [Fact]
    public void Product_rows_use_line_nets_not_whole_vouchers()
    {
        var cols = new[] { Col(1, "fprodid1", "Item", "Int32"), Col(2, "fqty", "Quantity"), Col(3, "fscreenvalue15", "Roff"), Col(4, "fscreenvalue16", "Net Amount") };
        var r = VoucherReportBuilder.Build(VoucherReportMode.Product, cols, Lines, LineNet);
        Assert.Equal(new[] { "Item100", "Item101" }, r.Rows.Select(x => x.Cells[0].Text));
        Assert.Equal(708 + 1120, r.Rows[0].Cells[3].Number);  // its two lines' nets (600 + 108, 1,000 + 120)
        Assert.Equal(7, r.Rows[0].Cells[1].Number);
        Assert.Equal("", r.Rows[0].Cells[2].Text);            // round-off is not split by product
        Assert.Null(r.Rows[0].VoucherId);
    }

    [Theory]
    [InlineData(2026, 1, 1, 1)]    // Thursday 1 Jan 2026: week 1
    [InlineData(2026, 1, 3, 1)]    // Saturday
    [InlineData(2026, 1, 4, 2)]    // Sunday starts week 2 (DATEFIRST 7)
    [InlineData(2026, 4, 5, 15)]
    public void Week_numbers_match_sql_server(int y, int m, int d, int week) =>
        Assert.Equal(week, VoucherReportBuilder.SqlWeek(new DateTime(y, m, d)));

    [Fact]
    public void Year_rows_are_financial_years_from_april()
    {
        var lines = Lines.Append(Line(4, 1, "ST/1", new DateTime(2026, 3, 31), 7, 100, 1, 10, 0, 0, 10, 0)).ToArray();
        var r = VoucherReportBuilder.Build(VoucherReportMode.Year, Columns, lines, LineNet);
        Assert.Equal(new[] { "2025-2026", "2026-2027" }, r.Rows.Select(x => x.Cells[0].Text));
        Assert.Equal("2026-April(15week)", VoucherReportBuilder.WeekLabel(2026, 4, 15));
    }

    [Fact]
    public void Hidden_columns_are_left_out_in_settings_order()
    {
        var cols = new[] { Col(2, "fgross", "Gross"), Col(1, "Date", "Date", "String") with { Index = 1 }, new VoucherReportColumn(3, "fqty", "Qty", 3, true, false, "Double", null) };
        var r = VoucherReportBuilder.Build(VoucherReportMode.Voucher, cols, Lines, LineNet);
        Assert.Equal(new[] { "Date", "Gross" }, r.Columns.Select(c => c.Label));
    }

    // ---- drill-down keys (double-click a summary row)

    [Fact]
    public void Master_rows_carry_the_master_for_the_month_wise_drill_down()
    {
        var r = VoucherReportBuilder.Build(VoucherReportMode.Party, Columns, Lines, LineNet);
        Assert.Equal(new[] { 7, 8 }, r.Rows.Select(x => x.Group!.MasterId));
        Assert.All(r.Rows, x => Assert.Null(x.VoucherId));
    }

    [Fact]
    public void Month_rows_cover_their_whole_month()
    {
        var r = VoucherReportBuilder.Build(VoucherReportMode.Month, Columns, Lines, LineNet);
        Assert.Equal(new VoucherReportGroupKey(From: new DateTime(2026, 4, 1), To: new DateTime(2026, 4, 30)), r.Rows[0].Group);
        Assert.Equal(new VoucherReportGroupKey(From: new DateTime(2026, 5, 1), To: new DateTime(2026, 5, 31)), r.Rows[1].Group);
    }

    [Fact]
    public void Week_rows_cover_their_days_within_the_month()
    {
        // 5 April 2026 is a Sunday: its week is 5-11 April. 1 May 2026 is a Friday: its week runs from Sunday 26 April,
        // but the row is May's part of it, 1-2 May.
        var r = VoucherReportBuilder.Build(VoucherReportMode.Week, Columns, Lines, LineNet);
        Assert.Equal(new VoucherReportGroupKey(From: new DateTime(2026, 4, 5), To: new DateTime(2026, 4, 11)), r.Rows[0].Group);
        Assert.Equal(new VoucherReportGroupKey(From: new DateTime(2026, 5, 1), To: new DateTime(2026, 5, 2)), r.Rows[1].Group);
    }

    [Fact]
    public void Year_rows_cover_the_financial_year()
    {
        var r = VoucherReportBuilder.Build(VoucherReportMode.Year, Columns, Lines, LineNet);
        Assert.Equal(new VoucherReportGroupKey(From: new DateTime(2026, 4, 1), To: new DateTime(2027, 3, 31)), Assert.Single(r.Rows).Group);
    }

    [Theory]
    [InlineData("2026-01-01")]
    [InlineData("2026-01-03")]
    [InlineData("2026-01-04")]
    [InlineData("2026-04-05")]
    [InlineData("2026-12-31")]
    [InlineData("2028-02-29")]
    public void Week_days_contain_every_day_of_that_week(string day)
    {
        var date = DateTime.Parse(day);
        var (from, to) = VoucherReportBuilder.SqlWeekDays(date.Year, VoucherReportBuilder.SqlWeek(date));
        Assert.InRange(date, from, to);
        Assert.Equal(VoucherReportBuilder.SqlWeek(from), VoucherReportBuilder.SqlWeek(to));
    }
}
