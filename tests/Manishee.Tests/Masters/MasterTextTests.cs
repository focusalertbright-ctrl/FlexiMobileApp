using Manishee.Domain.Masters;

namespace Manishee.Tests.Masters;

public class MasterTextTests
{
    private static readonly MasterOption[] Options =
    [
        new(52, "360 TOOLINGS", "0001"),
        new(53, "360 Solutions1", ""),
        new(54, "ACME (South)", "AC9"),
        new(55, "Twin", ""),
        new(56, "Twin", "")
    ];

    [Theory]
    [InlineData("360 TOOLINGS", "0001", "360 TOOLINGS (0001)")]
    [InlineData("360 Solutions1", "", "360 Solutions1")]
    [InlineData(" Spaced ", " C1 ", "Spaced (C1)")]
    public void Text_is_name_and_code_never_the_id(string name, string code, string expected) =>
        Assert.Equal(expected, MasterText.Of(name, code));

    [Theory]
    [InlineData("360 TOOLINGS (0001)", 52)]   // the list entry
    [InlineData("360 tooling (0001)", 0)]     // not an entry, not a name
    [InlineData("360 toolings", 52)]          // the name alone, any case
    [InlineData("0001", 52)]                  // the code alone
    [InlineData("360 Solutions1", 53)]        // no code: the name is the entry
    [InlineData("ACME (South) (AC9)", 54)]    // a name with brackets still matches its entry
    [InlineData("ACME (South)", 54)]
    [InlineData("Twin", 0)]                   // two masters with that name: ambiguous
    [InlineData("360 TOOLINGS #52", 52)]      // the older "Name #id" form
    [InlineData("anything #99", 0)]           // an id not offered
    [InlineData("", 0)]
    public void Resolve_finds_the_entry_name_or_code(string text, int expected) =>
        Assert.Equal(expected, MasterText.Resolve(text, Options));

    // ---- a master that searches by code (Master Settings › Search by Code)

    private static readonly MasterOption[] ByCode =
    [
        new(52, "360 TOOLINGS", "0001") { CodeFirst = true },
        new(53, "360 Solutions1", "") { CodeFirst = true },
        new(57, "Plain", "B7") { CodeFirst = true },
        new(58, "B7", "X1") { CodeFirst = true }   // a name that is another master's code
    ];

    [Theory]
    [InlineData("360 TOOLINGS", "0001", "0001 (360 TOOLINGS)")]
    [InlineData("360 Solutions1", "", "360 Solutions1")]   // no code: the name alone
    public void Code_first_text_leads_with_the_code(string name, string code, string expected) =>
        Assert.Equal(expected, MasterText.Of(name, code, codeFirst: true));

    [Theory]
    [InlineData("0001 (360 TOOLINGS)", 52)]   // the entry as shown
    [InlineData("360 TOOLINGS (0001)", 52)]   // the other way round still matches
    [InlineData("0001", 52)]
    [InlineData("360 toolings", 52)]
    [InlineData("B7", 57)]                    // by code first: "B7" is Plain's code before it is a name
    [InlineData("X1", 58)]
    public void Resolve_by_code_prefers_the_code(string text, int expected) =>
        Assert.Equal(expected, MasterText.Resolve(text, ByCode));

    [Fact]
    public void Resolve_by_name_prefers_the_name() =>
        Assert.Equal(58, MasterText.Resolve("B7", ByCode.Select(o => o with { CodeFirst = false }).ToArray()));

    [Fact]
    public void Search_modes_answer_per_master()
    {
        var modes = new MasterSearchModes(Account: true, Product: false, CostCenter: true, ShipTo: false, Warehouse: true);
        Assert.True(modes.ByCode(SearchMaster.Account));
        Assert.False(modes.ByCode(SearchMaster.Product));
        Assert.True(modes.ByCode(SearchMaster.Warehouse));
        Assert.False(MasterSearchModes.AllByName.ByCode(SearchMaster.CostCenter));
    }
}
