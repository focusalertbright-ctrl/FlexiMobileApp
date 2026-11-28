using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Manishee.Domain.Licensing;

/// <summary>
/// The desktop's license encryption (ILicensedetails.Encryption / Decryption): Triple DES, ECB, PKCS7, keyed by the
/// MD5 of <see cref="Key"/>, as Base64. TFlxy.fl_licensedetails holds the Base64 text as varbinary, so values written
/// here are read by the desktop and the other way round. As on the desktop, neither ever throws: a value that cannot
/// be encrypted or decrypted gives "".
/// </summary>
public static class LicenseCrypto
{
    /// <summary>ILicensedetails.EncDecKeys.</summary>
    public const string Key = "Tera33AAJFTerp@!%23478";

    /// <summary>ILicensedetails.Encryption.</summary>
    public static string Encrypt(string? text)
    {
        try
        {
            using var des = Create();
            return Convert.ToBase64String(des.EncryptEcb(Encoding.UTF8.GetBytes(text ?? ""), PaddingMode.PKCS7));
        }
        catch (Exception e) when (e is CryptographicException or PlatformNotSupportedException or ArgumentException)
        {
            return "";
        }
    }

    /// <summary>ILicensedetails.Decryption.</summary>
    public static string Decrypt(string? base64)
    {
        try
        {
            using var des = Create();
            return Encoding.UTF8.GetString(des.DecryptEcb(Convert.FromBase64String(base64 ?? ""), PaddingMode.PKCS7));
        }
        catch (Exception e) when (e is FormatException or CryptographicException or PlatformNotSupportedException or ArgumentException)
        {
            return "";
        }
    }

    /// <summary>
    /// The desktop's key is the 16-byte MD5 (two-key Triple DES), which .NET Framework accepted but the Windows CNG
    /// provider behind .NET 8+ rejects (0xc100000d). Written out as K1 K2 K1 it is the same cipher, so the values match.
    /// </summary>
    private static TripleDES Create()
    {
        var k = MD5.HashData(Encoding.UTF8.GetBytes(Key));
        var des = TripleDES.Create();
        des.Key = [.. k, .. k.AsSpan(0, 8)];
        return des;
    }

    /// <summary>
    /// The license server's dates ("dd-MM-yyyy...") as the desktop stores them before encrypting: "yyyy-MM-dd", or ""
    /// when the text is too short (frm_licensedetails' Substring catch).
    /// </summary>
    public static string ServerDateToStored(string? text)
    {
        if (text is null || text.Length < 10)
            return "";
        var d = text[..10];
        return $"{d.Substring(6, 4)}-{d.Substring(3, 2)}-{d[..2]}";
    }

    /// <summary>A stored (decrypted) date, as the desktop's Convert.ToDateTime reads it.</summary>
    public static DateTime? ParseStoredDate(string text) =>
        DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d
        : DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out d) ? d.Date : null;
}

/// <summary>The license registered for this machine (TFlxy.fl_licensedetails), decrypted.</summary>
public sealed record LocalLicense(string LicenseId, string LicenseName, string Dealer, string Password, string ProductName, string Version,
    int Users, int Modules, DateTime? CautionDate, DateTime? SubscriptionDate);

/// <summary>
/// A license on the license server (Focus5010.FlexiLicenseDetails): VoucherNo, LicenseName, Tera (dealer),
/// LicensePassword, Systemid (the machine it is registered to, plain), Productname, Vesion, UsersYH, Modules,
/// CautionDt / Subscriptiondt ("dd-MM-yyyy") and ExtraId (the u0042 row).
/// </summary>
public sealed record ServerLicense(string LicenseId, string LicenseName, string Dealer, string Password, string SystemId, string ProductName,
    string Version, int Users, int Modules, string CautionDate, string SubscriptionDate, int? ExtraId);

/// <summary>The About box (AboutBox1): product, version and release date of the desktop install.</summary>
public sealed record LicenseAbout(string ProductName, string Version, string ReleaseDate, string Copyright, string Description);
