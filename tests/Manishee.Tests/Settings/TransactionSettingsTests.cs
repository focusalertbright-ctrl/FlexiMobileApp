using Manishee.Domain.Vouchers;

namespace Manishee.Tests.Settings;

public class TransactionSettingsTests
{
    [Fact]
    public void Formula_terms_follow_the_panel_order_with_minus_in_front()
    {
        Assert.Equal("fgross+fdisval+fpackingval+ffrieightval", TransactionSettingsOptions.ComposeFormula(["ffrieightval", "fpackingval", "fdisval", "fgross"], false));
        Assert.Equal("-fgross", TransactionSettingsOptions.ComposeFormula(["fgross"], true));
        Assert.Equal("", TransactionSettingsOptions.ComposeFormula(["nonsense"], false));
    }

    [Theory]
    [InlineData("-fgross", true, new[] { "fgross" })]
    [InlineData("fgross+fdisval", false, new[] { "fgross", "fdisval" })]
    // "ftaxval1" must not match inside "faftertaxval1" or "ftaxval10".
    [InlineData("faftertaxval1+ftaxval10", false, new[] { "ftaxval10", "faftertaxval1" })]
    public void Formulas_read_back_into_their_terms(string formula, bool minus, string[] terms)
    {
        var (parsed, isMinus) = TransactionSettingsOptions.ParseFormula(formula);
        Assert.Equal(minus, isMinus);
        Assert.Equal(terms, parsed);
    }

    [Fact]
    public void Locked_cells_follow_the_desktop_rules()
    {
        Assert.Equal(new BodyColumnEditable(true, true, false, false, false), BodyColumnSettings.Editable("fdisper"));
        Assert.Equal(new BodyColumnEditable(false, false, true, true, false), BodyColumnSettings.Editable("fcgstval"));
        Assert.Equal(new BodyColumnEditable(true, false, true, false, false), BodyColumnSettings.Editable("fgross"));
        Assert.Equal(new BodyColumnEditable(false, true, true, true, false), BodyColumnSettings.Editable("ftaxableval"));
        Assert.Equal(new BodyColumnEditable(true, false, false, false, true), BodyColumnSettings.Editable("fextra3"));
        Assert.Equal(new BodyColumnEditable(true, true, false, false, false), BodyColumnSettings.Editable("fbeforetaxper2"));
        Assert.Equal(new BodyColumnEditable(false, false, false, false, false), BodyColumnSettings.Editable("fprodid"));
    }

    [Fact]
    public void Body_list_round_trips_in_the_desktop_format()
    {
        var rows = BodyColumnSettings.Defaults(1);
        Assert.Equal(143, rows.Count);
        var text = BodyColumnSettings.Serialize(rows);
        Assert.StartsWith("DBname1=SNo,Fieldname1=SNo,preload1=,view1=Readonly,index1=,formula1=,formulatype1=Percentage,addtonet1=No,Roff1=,postaccount1=0,columnindex1=0,fieldtypes1=,width1=1,", text);
        var back = BodyColumnSettings.Parse(text, (rows.Count - 1).ToString())!;
        Assert.Equal(text, BodyColumnSettings.Serialize(back));
    }

    [Fact]
    public void Free_text_loses_commas_and_apostrophes()
    {
        var text = BodyColumnSettings.Serialize([new BodyColumnSetting { DbName = "fextra1", FieldName = "Cheque, No's" }]);
        Assert.Contains("Fieldname1=Cheque Nos,", text);
    }

    [Fact]
    public void Cash_vouchers_default_to_their_columns()
    {
        var rows = BodyColumnSettings.Defaults(16).ToDictionary(r => r.DbName);
        Assert.Equal(("Amount", "Normal", "5"), (rows["fgross"].FieldName, rows["fgross"].View, rows["fgross"].Index));
        Assert.Equal(("Cheque Date", "Masked Date"), (rows["fextra2"].FieldName, rows["fextra2"].FieldType));
        Assert.Equal("Hidden", rows["fprodid"].View);
    }

    [Fact]
    public void A_stored_list_gets_the_missing_columns_as_hidden()
    {
        var text = BodyColumnSettings.Serialize([new BodyColumnSetting { DbName = "fqty", FieldName = "Qty", View = "Normal", ColumnIndex = 101 }]);
        var rows = BodyColumnSettings.Load(text, "0", 1);
        Assert.Equal(143, rows.Count);
        Assert.Equal("fqty", rows[0].DbName);
        Assert.All(rows.Skip(1), r => Assert.Equal("Hidden", r.View));
        Assert.Equal(BodyColumnCatalog.Columns.First(c => c.Name == "SNo").Position, rows.First(r => r.DbName == "SNo").ColumnIndex);
    }
}
