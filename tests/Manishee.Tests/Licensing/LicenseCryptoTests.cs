using Manishee.Domain.Licensing;

namespace Manishee.Tests.Licensing;

public class LicenseCryptoTests
{
    // A system id and the fsystemid the desktop stored for it in TFlxy.fl_licensedetails.
    private const string SystemId = "/2TQZ1P2/CNWSC008AQ00E5/";
    private const string DesktopStored = "Ny/FKujIGLkkncRFXD16F+45cKR1/l4otYY7OWJvQYY=";

    [Fact]
    public void Encrypts_exactly_as_the_desktop() => Assert.Equal(DesktopStored, LicenseCrypto.Encrypt(SystemId));

    [Fact]
    public void Decrypts_what_the_desktop_stored() => Assert.Equal(SystemId, LicenseCrypto.Decrypt(DesktopStored));

    [Theory]
    [InlineData("not base64!")]
    [InlineData("QUJD")]
    [InlineData("")]
    public void Anything_else_decrypts_to_empty(string value) => Assert.Equal("", LicenseCrypto.Decrypt(value));

    [Theory]
    [InlineData("01-01-2050", "2050-01-01")]
    [InlineData("12-12-2050 00:00:00", "2050-12-12")]
    [InlineData("1-1-2050", "")]
    [InlineData(null, "")]
    public void Server_dates_are_stored_year_first(string? server, string stored) => Assert.Equal(stored, LicenseCrypto.ServerDateToStored(server));

    [Fact]
    public void Stored_dates_read_back() => Assert.Equal(new DateTime(2050, 12, 12), LicenseCrypto.ParseStoredDate("2050-12-12"));
}
