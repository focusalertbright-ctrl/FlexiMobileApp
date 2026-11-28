using Manishee.Domain.Vouchers;

namespace Manishee.Tests.Vouchers;

public class CurrencyLabelsTests
{
    [Theory]
    [InlineData("₹", "INR", "₹")]
    [InlineData(" $ ", "USD", "$")]
    [InlineData("", "INR", "INR")]
    [InlineData(null, "INR", "INR")]
    [InlineData("?", "INR", "INR")]         // "₹" saved without Unicode (Demo Company)
    [InlineData("??", "INR", "INR")]
    [InlineData("", null, "")]
    public void Symbol_or_the_currency_name(string? symbol, string? name, string expected) =>
        Assert.Equal(expected, CurrencyLabels.For(symbol, name));
}
