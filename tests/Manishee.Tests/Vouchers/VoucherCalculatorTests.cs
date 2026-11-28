using Manishee.Domain.Vouchers;

namespace Manishee.Tests.Vouchers;

public class VoucherCalculatorTests
{
    // Grid settings as in the Demo Company's Sales Invoice (the columns that matter for the arithmetic).
    private static readonly VoucherSettings Settings = VoucherSettings.Parse(
        new Dictionary<string, string?>
        {
            ["fdgvsettings"] =
                "DBname1=fgross,formulatype1=Percentage,addtonet1=Yes," +
                "DBname2=fdisper,formula2=-fgross,formulatype2=Percentage,addtonet2=No," +
                "DBname3=fdisval,formulatype3=Percentage,addtonet3=Yes," +
                "DBname4=fpackingper,formula4=fgross+fdisval,formulatype4=Percentage,addtonet4=No," +
                "DBname5=fpackingval,formulatype5=Percentage,addtonet5=Yes," +
                "DBname6=ffreightper,formulatype6=Value,addtonet6=No," +
                "DBname7=ffrieightval,formulatype7=Percentage,addtonet7=No," +
                "DBname8=ftaxableval,formula8=fgross+fdisval+fpackingval+ffrieightval,formulatype8=Value,addtonet8=No," +
                "DBname9=fcgstper,formula9=ftaxableval,formulatype9=Percentage,addtonet9=No," +
                "DBname10=fcgstval,formulatype10=Percentage,addtonet10=Yes," +
                "DBname11=fsgstper,formula11=ftaxableval,formulatype11=Percentage,addtonet11=No," +
                "DBname12=fsgstval,formulatype12=Percentage,addtonet12=Yes," +
                "DBname13=figstper,formula13=ftaxableval,formulatype13=Percentage,addtonet13=No," +
                "DBname14=figstval,formulatype14=Percentage,addtonet14=Yes"
        },
        new Dictionary<string, string?>());

    [Theory]
    [InlineData(1.005, 1.01)]     // .NET Framework formatting rounds the 15-digit value away from zero
    [InlineData(0.125, 0.13)]
    [InlineData(-2.155, -2.16)]
    [InlineData(35.329, 35.33)]
    [InlineData(1.3968, 1.4)]
    public void Round_matches_desktop_formatting(double value, double expected) =>
        Assert.Equal(expected, VoucherCalculator.Round(value, 2));

    [Fact]
    public void Line_with_discount_packing_and_gst_matches_reference_invoice()
    {
        // TE-26-27-0002 line 2 (desktop): qty 2 × 36, discount 3%, packing 2%, CGST/SGST 9%.
        var line = VoucherCalculator.CalculateLine(Settings, new VoucherLineEntry
        {
            Quantity = 2, Rate = 36,
            Entries = new Dictionary<string, double> { ["fdisper"] = 3, ["fpackingper"] = 2, ["fcgstper"] = 9, ["fsgstper"] = 9 }
        }, 2);

        Assert.Equal(72, line["fgross"]);
        Assert.Equal(-2.16, line["fdisval"]);
        Assert.Equal(1.4, line["fpackingval"]);
        Assert.Equal(71.24, line["ftaxableval"]);
        Assert.Equal(6.41, line["fcgstval"]);
        Assert.Equal(6.41, line["fsgstval"]);
        Assert.Equal(0, line["figstval"]);
        Assert.Equal(72 - 2.16 + 1.4 + 6.41 + 6.41, line.Net, 6);
    }

    [Theory]
    [InlineData(430.7, 431, 0.3)]
    [InlineData(450.26, 450, -0.26)]
    [InlineData(100.5, 100, -0.5)]    // Math.Round's default: to even
    [InlineData(101.5, 102, 0.5)]
    public void Automatic_round_off_uses_bankers_rounding(double total, double net, double roundOff)
    {
        var line = new VoucherLineAmounts { Values = new Dictionary<string, double> { ["fgross"] = total }, Net = total };
        var totals = VoucherCalculator.Totals(Settings, [line], 0, autoRoundOff: true, decimals: 2);
        Assert.Equal(net, totals.Net);
        Assert.Equal(roundOff, totals.RoundOff);
    }

    private static VoucherLineAmounts Amounts(double gross, double taxable) =>
        new() { Values = new Dictionary<string, double> { ["fgross"] = gross, ["ftaxableval"] = taxable }, Net = gross };

    [Theory]
    // FooterCalculation: (formula type, formula, input) over two lines (gross 100 + 50.55, taxable 90 + 45).
    [InlineData("Percentage", "", 10, 0)]                    // no formula: the desktop's sum is 0
    [InlineData("Percentage", "fgross", 10, 15.06)]          // 150.55 × 10% = 15.055 -> 15.06
    [InlineData("Percentage", "-fgross", 10, -15.06)]
    [InlineData("Percentage", "fgross+ftaxableval", 1, 2.86)] // (150.55 + 135) × 1%
    [InlineData("Value", "", 25.555, 25.56)]                 // the input itself, rounded
    [InlineData("Value", "-", 25, -25)]
    [InlineData("Value", "fgross", 5, 155.55)]               // lines' sum + input
    [InlineData("Value", "x", 5, 0)]                         // a one-letter formula other than "-": no amount
    [InlineData("Percentage", "fgross", 0, 0)]
    public void Footer_value_matches_desktop(string type, string formula, double input, double expected)
    {
        var footer = new VoucherFooterInput(0, "F1", "input0", "Normal", false, formula, type);
        Assert.Equal(expected, VoucherCalculator.FooterValue(footer, input, [Amounts(100, 90), Amounts(50.55, 45)], 2));
    }

    [Theory]
    // FooterCalculationForTCSDisFreight (input12 TCS, input13 overall discount, input14 overall freight): the Percentage
    // branch only; a Value type never sets the amount.
    [InlineData("input12", "Percentage", "fgross", 1, 1.51)]      // TCS 1% of 150.55
    [InlineData("input13", "Percentage", "-fgross", 10, -15.06)]  // overall discount
    [InlineData("input14", "Percentage", "", 10, 0)]              // no formula: 0, as in Manishee00002's settings
    [InlineData("input13", "Value", "-", 25, 0)]                  // the generic box would give -25
    [InlineData("input14", "Value", "", 25, 0)]
    public void Tcs_and_overall_boxes_match_desktop(string db, string type, string formula, double input, double expected)
    {
        var footer = new VoucherFooterInput(12, "Box", db, "Normal", true, formula, type);
        Assert.Equal(expected, VoucherCalculator.FooterValue(footer, input, [Amounts(100, 90), Amounts(50.55, 45)], 2));
    }

    [Theory]
    // GetCustomizationForFooter disables only the generic boxes; the TCS / overall boxes stay editable (only Hidden hides them).
    [InlineData("input0", "ReadOnly", true)]
    [InlineData("input0", "ReadOnly and Mandatory", true)]
    [InlineData("input12", "ReadOnly", false)]
    [InlineData("input13", "ReadOnly and Mandatory", false)]
    [InlineData("input14", "Normal", false)]
    public void Only_generic_footer_boxes_are_read_only(string db, string view, bool readOnly) =>
        Assert.Equal(readOnly, new VoucherFooterInput(0, "Box", db, view, true, "", "Percentage").ReadOnly);

    [Fact]
    public void Add_to_net_footer_joins_the_total_before_round_off_but_not_the_body()
    {
        var line = new VoucherLineAmounts { Values = new Dictionary<string, double> { ["fgross"] = 100.2 }, Net = 100.2 };
        var totals = VoucherCalculator.Totals(Settings, [line], 5.5, autoRoundOff: true, decimals: 2);
        Assert.Equal(105.7, totals.Total, 6);
        Assert.Equal(100.2, totals.Body, 6);
        Assert.Equal(106, totals.Net);
        Assert.Equal(0.3, totals.RoundOff);
    }

    [Fact]
    public void Footer_settings_are_parsed_with_view_and_account()
    {
        var s = VoucherSettings.Parse(new Dictionary<string, string?>(), new Dictionary<string, string?>
        {
            ["finput1Text"] = "F1", ["finput1dbname"] = "input0", ["finput1View"] = "ReadOnly and Mandatory", ["faccountposting1"] = "42", ["faddtonet1"] = "Yes",
            ["finput13Text"] = "TCS", ["finput13dbname"] = "input12", ["finput13View"] = "Normal"
        });
        var f1 = s.FooterInputs[0];
        Assert.True(f1.Visible && f1.Mandatory && f1.ReadOnly && f1.AddToNet);
        Assert.Equal(42, f1.AccountPosting);
        Assert.True(s.FooterInputs[12].IsSpecial);
        Assert.False(s.FooterInputs[1].Visible);
    }
}
