using Manishee.Domain.Companies;
using Manishee.Domain.Gst;

namespace Manishee.Tests.Companies;

public class CompanyAdminTests
{
    [Fact]
    public void Financial_year_follows_its_start_date()
    {
        var start = new DateTime(2026, 4, 1);
        Assert.Equal(new DateTime(2027, 3, 31), FinancialYearNaming.End(start));
        // As the desktop stores it (fl_finacialyear: "(01/04/2026) - (31/03/2027)", code 2026).
        Assert.Equal("(01/04/2026) - (31/03/2027)", FinancialYearNaming.Name(start));
        Assert.Equal("2026", FinancialYearNaming.Code(start));
    }

    [Theory]
    [InlineData("2026-10-13", "2026-04-01")]
    [InlineData("2027-03-31", "2026-04-01")]
    [InlineData("2026-04-01", "2026-04-01")]
    [InlineData("2026-01-15", "2025-04-01")]
    public void New_year_starts_on_the_first_of_April(string today, string start) =>
        Assert.Equal(DateTime.Parse(start), FinancialYearNaming.DefaultStart(DateTime.Parse(today)));

    [Theory]
    [InlineData("1@gmail.com", true)]
    [InlineData("a.b-c@mail.co.in", true)]
    [InlineData("no-at.com", false)]
    [InlineData("a@b", false)]
    public void Email_check_is_the_desktops(string email, bool valid) => Assert.Equal(valid, CompanyFieldRules.IsEmail(email));

    [Fact]
    public void Gst_months_cover_the_financial_year()
    {
        var months = GstOfflineSheets.Months(new DateTime(2026, 4, 1), new DateTime(2027, 3, 31));
        Assert.Equal(12, months.Count);
        Assert.Equal(new DateTime(2026, 4, 1), months[0]);
        Assert.Equal(new DateTime(2027, 3, 1), months[^1]);
    }

    [Fact]
    public void Gst_cells_are_written_as_the_desktop_writes_them()
    {
        Assert.Equal("Y", GstOfflineSheets.Cell(2, 6, 0));                       // Reverse Charge 0 / 1
        Assert.Equal("N", GstOfflineSheets.Cell(2, 6, 1));
        Assert.Equal(1180.13, GstOfflineSheets.Cell(2, 4, 1180.125000001));      // rounded to 2 decimals
        Assert.Equal("09-Oct-26", GstOfflineSheets.Cell(2, 3, "09/10/2026"));    // flview_datareport.Date (dd/MM/yyyy)
        Assert.Equal("Regular B2B", GstOfflineSheets.Cell(2, 8, "B2B"));
        Assert.Equal("B2B", GstOfflineSheets.Cell(4, 8, "B2B"));                 // only on b2b,sez,de
        Assert.Equal("33AARFB4347G034", GstOfflineSheets.Cell(2, 0, "33AARFB4347G034"));
        Assert.Equal("33-Tamil Nadu", GstOfflineSheets.Cell(2, 5, "33-Tamil Nadu"));
        Assert.Equal(12d, GstOfflineSheets.Cell(2, 2, "12"));                    // numeric text becomes a number
        Assert.Null(GstOfflineSheets.Cell(2, 1, null));
    }
}
