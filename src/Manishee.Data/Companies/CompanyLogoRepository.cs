using Dapper;
using Manishee.Data.Connections;

namespace Manishee.Data.Companies;

/// <summary>The company logo shown in the main window header (Form1.pic_logo, ICompanyTableCreation.GetCompanyLogo).</summary>
public interface ICompanyLogoRepository
{
    /// <summary>fl_companydetails.flogo of the signed-in company; null when none is stored.</summary>
    Task<byte[]?> LogoAsync(CancellationToken ct = default);
}

public sealed class CompanyLogoRepository(ICompanyConnectionFactory connections) : ICompanyLogoRepository
{
    public async Task<byte[]?> LogoAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var logo = await conn.ExecuteScalarAsync<byte[]?>(new CommandDefinition(
            "SELECT flogo FROM fl_companydetails WHERE fmasterid = 1", cancellationToken: ct));
        return logo is { Length: > 0 } ? logo : null;
    }

    /// <summary>The image type from its signature (the desktop stores whatever file was picked).</summary>
    public static string? ContentType(byte[] image) => image switch
    {
        [0x89, 0x50, 0x4E, 0x47, ..] => "image/png",
        [0xFF, 0xD8, 0xFF, ..] => "image/jpeg",
        [0x47, 0x49, 0x46, 0x38, ..] => "image/gif",
        [0x42, 0x4D, ..] => "image/bmp",
        [0x49, 0x49, 0x2A, 0x00, ..] or [0x4D, 0x4D, 0x00, 0x2A, ..] => "image/tiff",
        _ => null
    };
}
