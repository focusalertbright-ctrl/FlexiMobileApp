using Manishee.Domain.Settings;

namespace Manishee.Tests.Settings;

public class BarcodeTests
{
    [Fact]
    public void Every_symbol_used_is_eleven_modules_wide()
    {
        // All printable ASCII (values 0-94 of set B) and all digit pairs (values 0-99 of set C): start + data + checksum
        // symbols of 11 modules, the stop's 13, and 10 quiet modules each side. A pattern of another width shows here.
        var ascii = new string(Enumerable.Range(32, 95).Select(c => (char)c).ToArray());
        Assert.Contains($"viewBox=\"0 0 {11 * (1 + 95 + 1) + 13 + 20} 1\"", Code128.Svg(ascii));
        var pairs = string.Concat(Enumerable.Range(0, 100).Select(n => n.ToString("00")));
        Assert.Contains($"viewBox=\"0 0 {11 * (1 + 100 + 1) + 13 + 20} 1\"", Code128.Svg(pairs));
    }

    [Fact]
    public void Code_set_b_with_its_checksum()
    {
        // "Wikipedia": Start B, W i k i p e d i a, checksum 88, Stop.
        Assert.Equal([104, 55, 73, 75, 73, 80, 69, 68, 73, 65, 88, 106], Code128.Encode("Wikipedia"));
    }

    [Fact]
    public void Even_digits_use_code_set_c()
    {
        // Start C (105), 12 34 56, checksum (105 + 12 + 34*2 + 56*3) % 103 = 353 % 103 = 44, Stop.
        Assert.Equal([105, 12, 34, 56, 44, 106], Code128.Encode("123456"));
    }

    [Fact]
    public void The_bars_span_the_symbols_and_the_quiet_zones()
    {
        // 3 symbols of 11 modules (start, "A", checksum) + stop 13 + 10 quiet modules each side = 66.
        Assert.Contains("viewBox=\"0 0 66 1\"", Code128.Svg("A"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("café")]
    public void What_code128_cannot_hold_gives_no_barcode(string text) => Assert.Null(Code128.Svg(text));

    [Theory]
    [InlineData("sovrr0", 1, "ovr", "frate")]
    [InlineData("baccr3", 2, "acc", "frate3")]
    [InlineData("scosr8", 1, "cos", "frate8")]
    public void Rate_fields_as_the_desktop_reads_them(string code, int accountType, string scope, string column) =>
        Assert.Equal(new BarcodeRate(accountType, scope, column), BarcodeRate.Parse(code));

    [Theory]
    [InlineData("fname")]
    [InlineData("sovrr9")]
    [InlineData("xovrr0")]
    [InlineData("sovr0")]
    public void Anything_else_is_not_a_rate(string code) => Assert.Null(BarcodeRate.Parse(code));

    [Fact]
    public void Rate_list_has_six_kinds_of_nine_rates() => Assert.Equal(54, BarcodeFields.Rates.Count);
}
