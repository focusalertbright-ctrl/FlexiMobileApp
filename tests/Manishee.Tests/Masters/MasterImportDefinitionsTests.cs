using Manishee.Domain.Masters;

namespace Manishee.Tests.Masters;

public class MasterImportDefinitionsTests
{
    // The desktop grids' column counts: the sheet is read by position into them, so these decide what is imported.
    [Theory]
    [InlineData("Product", 76, "Productmaster")]
    [InlineData("CostCenter", 47, "costcenter")]
    [InlineData("Warehouse", 47, "warehuse")]
    [InlineData("Account", 41, "AccountMaster")]
    [InlineData("ShipTo", 47, "shiptomaster")]
    [InlineData("Tax", 26, "taxmstr")]
    [InlineData("Unit", 4, "unitsm")]
    [InlineData("PaymentTerms", 7, "paymentterms")]
    public void Each_import_has_the_desktop_grid(string slug, int columns, string sample)
    {
        var def = MasterImports.BySlug(slug);
        Assert.NotNull(def);
        Assert.Equal(columns, def!.Columns.Count);
        Assert.Equal(sample, def.SampleName);
        Assert.Equal(def.Title, def.RightsItem);
    }

    [Fact]
    public void Positions_the_importers_read_match_the_headers()
    {
        Assert.Equal("Selling Rate", MasterImports.Product.Columns[41]);
        Assert.Equal("Buying Rate8", MasterImports.Product.Columns[58]);
        Assert.Equal("Date", MasterImports.Product.Columns[61]);
        Assert.Equal("Defaultacc", MasterImports.Product.Columns[75]);
        Assert.Equal("Budget", MasterImports.CostCenter.Columns[12]);
        Assert.Equal("Printer", MasterImports.Warehouse.Columns[12]);
        Assert.Equal("Area", MasterImports.ShipTo.Columns[12]);   // Ship To has no Budget / Printer column
        Assert.Equal("custid", MasterImports.ShipTo.Columns[37]);
        Assert.Equal("Account Type", MasterImports.Account.Columns[28]);
        Assert.Equal("status", MasterImports.Tax.Columns[22]);
    }

    [Fact]
    public void Slugs_are_found_without_case_and_unknown_ones_are_not()
    {
        Assert.Same(MasterImports.PaymentTerms, MasterImports.BySlug("paymentterms"));
        Assert.Null(MasterImports.BySlug("Area"));
        Assert.Equal(8, MasterImports.All.Count);
    }
}
