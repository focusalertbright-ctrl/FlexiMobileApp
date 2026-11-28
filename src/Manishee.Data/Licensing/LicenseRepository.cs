using System.Data.Common;
using System.Globalization;
using System.Management;
using System.Runtime.Versioning;
using System.Xml.Linq;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Licensing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Win32;

namespace Manishee.Data.Licensing;

/// <summary>Configuration section "License".</summary>
public sealed class LicenseOptions
{
    /// <summary>The database on the Manishee server holding fl_licensedetails (the desktop's localdb "TFlxy").</summary>
    public string LocalDatabase { get; set; } = "TFlxy";

    /// <summary>
    /// The license server (the desktop's Serverconnections: Focus5010 on the vendor's server). Empty: the web app
    /// does not contact it, and Register / Update / Uninstall are unavailable. Supply via user-secrets or environment.
    /// </summary>
    public string ServerConnectionString { get; set; } = "";

    /// <summary>The desktop install folder (Releases.xml, Manishee.exe); empty: HKCU\SOFTWARE\TManishee InstallDirectory.</summary>
    public string InstallDirectory { get; set; } = "";
}

/// <summary>
/// The desktop's ILicensedetails / LicensedetailsClass for the web. As on the desktop, no method throws: a database,
/// registry or hardware failure gives false, null or "" (and is logged), and the screen shows its message.
/// </summary>
public interface ILicenseRepository
{
    /// <summary>The license server is configured (the desktop's hard-coded Serverconnections).</summary>
    bool ServerConfigured { get; }

    /// <summary>
    /// frm_licensedetails_Load: this machine's id, the motherboard serial number (Win32_BaseBoard), else the BIOS's;
    /// "" when it cannot be read. The web server is the machine the license is registered to.
    /// </summary>
    string SystemId();

    /// <summary>AboutBox1_Load: product, version (Releases.xml) and release date (Manishee.exe) of the install.</summary>
    LicenseAbout About();

    /// <summary>LoadLicenseDetails: the license registered for the encrypted system id, or null (none, or unreadable).</summary>
    Task<LocalLicense?> LoadLicenseDetailsAsync(string encryptedSystemId, CancellationToken ct = default);

    /// <summary>FindLicenseDetailsFromServer: the license by number on the license server, or null (none, or unreachable).</summary>
    Task<ServerLicense?> FindLicenseDetailsFromServerAsync(string licenseId, CancellationToken ct = default);

    /// <summary>UpdateServerLicenseDetails: binds a server license to a machine, or frees it with "" (u0042.SystemIDYH).</summary>
    Task<bool> UpdateServerLicenseDetailsAsync(string systemId, int extraId, CancellationToken ct = default);

    /// <summary>insertlocaldb: the password, system id, users, modules and dates already encrypted.</summary>
    Task<bool> InsertLocalDbAsync(string licenseId, string licenseName, string dealer, string password, string systemId, string productName, string version,
        string users, string modules, string cautionDate, string subscriptionDate, CancellationToken ct = default);

    /// <summary>Updatelocaldb: the users, modules and dates already encrypted.</summary>
    Task<bool> UpdateLocalDbAsync(string dealer, string users, string modules, string cautionDate, string subscriptionDate, string encryptedSystemId, CancellationToken ct = default);

    /// <summary>DeleteLicenseDetailsLDb.</summary>
    Task<bool> DeleteLicenseDetailsLDbAsync(string encryptedSystemId, CancellationToken ct = default);
}

public sealed class LicenseRepository(IOptions<ManisheeDbOptions> db, IOptions<LicenseOptions> options, ILogger<LicenseRepository> log) : ILicenseRepository
{
    private readonly LicenseOptions _options = options.Value;

    public bool ServerConfigured => !string.IsNullOrWhiteSpace(_options.ServerConnectionString);

    public string SystemId()
    {
        if (!OperatingSystem.IsWindows())
            return "";
        try
        {
            var id = Serial("Win32_BaseBoard");
            return string.IsNullOrWhiteSpace(id) ? Serial("Win32_BIOS") : id;
        }
        catch (Exception e) when (e is ManagementException or System.Runtime.InteropServices.COMException or UnauthorizedAccessException or PlatformNotSupportedException)
        {
            log.LogError(e, "Reading the system id (motherboard / BIOS serial number) failed");
            return "";
        }
    }

    /// <summary>The last instance's SerialNumber, as the desktop's foreach leaves it.</summary>
    [SupportedOSPlatform("windows")]
    private static string Serial(string wmiClass)
    {
        var id = "";
        using var searcher = new ManagementObjectSearcher($"Select * From {wmiClass}");
        foreach (var o in searcher.Get())
            id = o["SerialNumber"]?.ToString()?.Trim() ?? "";
        return id;
    }

    public LicenseAbout About()
    {
        var version = "";
        var released = "";
        try
        {
            var dir = InstallDirectory();
            if (dir.Length > 0)
            {
                // frm_main: the last Release's Versionid in Releases.xml; AboutBox1: Manishee.exe's creation date.
                var releases = Path.Combine(dir, "Releases.xml");
                if (File.Exists(releases))
                    version = XDocument.Load(releases).Descendants("Release").LastOrDefault()?.Element("Versionid")?.Value.Trim() ?? "";
                var exe = Path.Combine(dir, "Manishee.exe");
                if (File.Exists(exe))
                    released = File.GetCreationTime(exe).ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Xml.XmlException or System.Security.SecurityException or ArgumentException)
        {
            log.LogWarning(e, "Reading the desktop install's version and release date failed");
        }
        return new LicenseAbout("Manishee", version.Length > 0 ? "Version " + version : "Version", released,
            "Copyright © 2026 Tera ERP Solutions",
            "Warning:- This computer program is protected by copyright laws and international treaties, unauthorized reproduction or distribution of this program or any portion of it may result in severe civil and criminal penalities and will be prosecuted to the maximum extent possible.");
    }

    private string InstallDirectory()
    {
        if (!string.IsNullOrWhiteSpace(_options.InstallDirectory))
            return _options.InstallDirectory;
        if (!OperatingSystem.IsWindows())
            return "";
        using var key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\TManishee");
        return key?.GetValue("InstallDirectory")?.ToString() ?? "";
    }

    public async Task<LocalLicense?> LoadLicenseDetailsAsync(string encryptedSystemId, CancellationToken ct = default)
    {
        if (encryptedSystemId.Length == 0)
            return null;
        try
        {
            await using var conn = await OpenLocalAsync(ct);
            var row = await conn.QueryFirstOrDefaultAsync<LocalRow>(new CommandDefinition("""
                SELECT ISNULL(flicenseid, '') AS Id, ISNULL(flicensename, '') AS Name, ISNULL(fdealer, '') AS Dealer,
                       ISNULL(CONVERT(varchar(max), flicensepassword), '') AS Password, ISNULL(fproductname, '') AS Product, ISNULL(fversion, '') AS Version,
                       ISNULL(CONVERT(varchar(max), fusers), '') AS Users, ISNULL(CONVERT(varchar(max), fmodules), '') AS Modules,
                       ISNULL(CONVERT(varchar(max), fcautiondt), '') AS Caution, ISNULL(CONVERT(varchar(max), fsubscriptiondt), '') AS Subscription
                FROM fl_licensedetails WHERE CONVERT(varchar(max), fsystemid) = @SystemId
                """, new { SystemId = encryptedSystemId }, cancellationToken: ct));
            if (row is null)
                return null;
            static int Number(string encrypted) => int.TryParse(LicenseCrypto.Decrypt(encrypted), out var n) ? n : 0;
            return new LocalLicense(row.Id, row.Name, row.Dealer, LicenseCrypto.Decrypt(row.Password), row.Product, row.Version,
                Number(row.Users), Number(row.Modules), LicenseCrypto.ParseStoredDate(LicenseCrypto.Decrypt(row.Caution)),
                LicenseCrypto.ParseStoredDate(LicenseCrypto.Decrypt(row.Subscription)));
        }
        catch (Exception e) when (e is DbException or InvalidOperationException or ArgumentException)
        {
            log.LogError(e, "Loading the license details from {Database} failed", _options.LocalDatabase);
            return null;
        }
    }

    public async Task<ServerLicense?> FindLicenseDetailsFromServerAsync(string licenseId, CancellationToken ct = default)
    {
        if (!ServerConfigured || licenseId.Length == 0)
            return null;
        try
        {
            await using var conn = await OpenAsync(_options.ServerConnectionString, ct);
            var row = await conn.QueryFirstOrDefaultAsync<ServerRow>(new CommandDefinition("""
                SELECT CAST(VoucherNo AS nvarchar(200)) AS VoucherNo, CAST(LicenseName AS nvarchar(400)) AS LicenseName, CAST(Tera AS nvarchar(400)) AS Tera,
                       CAST(LicensePassword AS nvarchar(400)) AS LicensePassword, CAST(Systemid AS nvarchar(400)) AS Systemid,
                       CAST(Productname AS nvarchar(400)) AS Productname, CAST(Vesion AS nvarchar(100)) AS Vesion,
                       CAST(UsersYH AS nvarchar(50)) AS UsersYH, CAST(Modules AS nvarchar(50)) AS Modules,
                       CAST(CautionDt AS nvarchar(50)) AS CautionDt, CAST(Subscriptiondt AS nvarchar(50)) AS Subscriptiondt, ExtraId
                FROM FlexiLicenseDetails WHERE VoucherNo = @Id
                """, new { Id = licenseId }, cancellationToken: ct));
            if (row is null)
                return null;
            // The desktop's int.Parse of the numeric text, 0 when it does not parse.
            static int Number(string? s) => decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? (int)d : 0;
            return new ServerLicense((row.VoucherNo ?? "").Trim(), row.LicenseName ?? "", row.Tera ?? "", row.LicensePassword ?? "", (row.Systemid ?? "").Trim(),
                row.Productname ?? "", row.Vesion ?? "", Number(row.UsersYH), Number(row.Modules), row.CautionDt ?? "", row.Subscriptiondt ?? "", row.ExtraId);
        }
        catch (Exception e) when (e is DbException or InvalidOperationException or ArgumentException)
        {
            log.LogError(e, "Finding license {LicenseId} on the license server failed", licenseId);
            return null;
        }
    }

    public async Task<bool> UpdateServerLicenseDetailsAsync(string systemId, int extraId, CancellationToken ct = default)
    {
        if (!ServerConfigured)
            return false;
        try
        {
            await using var conn = await OpenAsync(_options.ServerConnectionString, ct);
            await conn.ExecuteAsync(new CommandDefinition("UPDATE u0042 SET SystemIDYH = @SystemId WHERE ExtraId = @ExtraId",
                new { SystemId = systemId, ExtraId = extraId }, cancellationToken: ct));
            return true;
        }
        catch (Exception e) when (e is DbException or InvalidOperationException or ArgumentException)
        {
            log.LogError(e, "Updating the license server's system id (ExtraId {ExtraId}) failed", extraId);
            return false;
        }
    }

    // The encrypted values go in as the desktop's convert(varbinary(max), '<base64>'): the Base64 text's bytes.
    public Task<bool> InsertLocalDbAsync(string licenseId, string licenseName, string dealer, string password, string systemId, string productName, string version,
        string users, string modules, string cautionDate, string subscriptionDate, CancellationToken ct = default) =>
        ExecuteLocalAsync("""
            INSERT INTO fl_licensedetails (flicenseid, flicensename, fdealer, flicensepassword, fsystemid, fproductname, fversion, fusers, fmodules, fcautiondt, fsubscriptiondt)
            VALUES (@LicenseId, @LicenseName, @Dealer, CONVERT(varbinary(max), CAST(@Password AS varchar(max))), CONVERT(varbinary(max), CAST(@SystemId AS varchar(max))),
                    @ProductName, @Version, CONVERT(varbinary(max), CAST(@Users AS varchar(max))), CONVERT(varbinary(max), CAST(@Modules AS varchar(max))),
                    CONVERT(varbinary(max), CAST(@CautionDate AS varchar(max))), CONVERT(varbinary(max), CAST(@SubscriptionDate AS varchar(max))))
            """, new
        {
            LicenseId = licenseId, LicenseName = licenseName, Dealer = dealer, Password = password, SystemId = systemId, ProductName = productName,
            Version = version, Users = users, Modules = modules, CautionDate = cautionDate, SubscriptionDate = subscriptionDate
        }, "Saving the license", ct);

    public Task<bool> UpdateLocalDbAsync(string dealer, string users, string modules, string cautionDate, string subscriptionDate, string encryptedSystemId, CancellationToken ct = default) =>
        ExecuteLocalAsync("""
            UPDATE fl_licensedetails SET fdealer = @Dealer, fusers = CONVERT(varbinary(max), CAST(@Users AS varchar(max))),
                fmodules = CONVERT(varbinary(max), CAST(@Modules AS varchar(max))), fcautiondt = CONVERT(varbinary(max), CAST(@CautionDate AS varchar(max))),
                fsubscriptiondt = CONVERT(varbinary(max), CAST(@SubscriptionDate AS varchar(max)))
            WHERE CONVERT(varchar(max), fsystemid) = @SystemId
            """, new { SystemId = encryptedSystemId, Dealer = dealer, Users = users, Modules = modules, CautionDate = cautionDate, SubscriptionDate = subscriptionDate },
            "Updating the license", ct);

    public Task<bool> DeleteLicenseDetailsLDbAsync(string encryptedSystemId, CancellationToken ct = default) =>
        ExecuteLocalAsync("DELETE FROM fl_licensedetails WHERE CONVERT(varchar(max), fsystemid) = @SystemId",
            new { SystemId = encryptedSystemId }, "Deleting the license", ct);

    private async Task<bool> ExecuteLocalAsync(string sql, object args, string what, CancellationToken ct)
    {
        try
        {
            await using var conn = await OpenLocalAsync(ct);
            await conn.ExecuteAsync(new CommandDefinition(sql, args, cancellationToken: ct));
            return true;
        }
        catch (Exception e) when (e is DbException or InvalidOperationException or ArgumentException)
        {
            log.LogError(e, "{What} in {Database} failed", what, _options.LocalDatabase);
            return false;
        }
    }

    /// <summary>The desktop's Localconnections: the Manishee server's TFlxy database.</summary>
    private Task<DbConnection> OpenLocalAsync(CancellationToken ct) =>
        OpenAsync(new SqlConnectionStringBuilder(db.Value.ServerConnectionString) { InitialCatalog = _options.LocalDatabase }.ConnectionString, ct);

    private static async Task<DbConnection> OpenAsync(string connectionString, CancellationToken ct)
    {
        var connection = new SqlConnection(connectionString);
        try
        {
            await connection.OpenAsync(ct);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    private sealed class LocalRow
    {
        public string Id { get; init; } = "";
        public string Name { get; init; } = "";
        public string Dealer { get; init; } = "";
        public string Password { get; init; } = "";
        public string Product { get; init; } = "";
        public string Version { get; init; } = "";
        public string Users { get; init; } = "";
        public string Modules { get; init; } = "";
        public string Caution { get; init; } = "";
        public string Subscription { get; init; } = "";
    }

    private sealed class ServerRow
    {
        public string? VoucherNo { get; init; }
        public string? LicenseName { get; init; }
        public string? Tera { get; init; }
        public string? LicensePassword { get; init; }
        public string? Systemid { get; init; }
        public string? Productname { get; init; }
        public string? Vesion { get; init; }
        public string? UsersYH { get; init; }
        public string? Modules { get; init; }
        public string? CautionDt { get; init; }
        public string? Subscriptiondt { get; init; }
        public int? ExtraId { get; init; }
    }
}
