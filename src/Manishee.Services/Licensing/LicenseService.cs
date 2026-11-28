using Manishee.Data.Licensing;
using Manishee.Domain.Licensing;

namespace Manishee.Services.Licensing;

/// <summary>
/// What frm_licensedetails shows when it opens: this machine's id and the license registered to it. Register is
/// open when there is none; Update and Uninstall when there is one (frm_licensedetails_Load / LoadDetails).
/// </summary>
public sealed record LicenseStatus(string SystemId, LocalLicense? License, bool ServerConfigured)
{
    public bool CanRegister => License is null && SystemId.Length > 0 && ServerConfigured;
    public bool CanUpdate => License is not null && ServerConfigured;
}

/// <summary>The outcome of Register / Update / Uninstall, with the desktop's message box text.</summary>
public sealed record LicenseOutcome(bool Succeeded, string Message);

public interface ILicenseService
{
    LicenseAbout About();

    Task<LicenseStatus> StatusAsync(CancellationToken ct = default);

    Task<LicenseOutcome> RegisterAsync(string? licenseId, string? password, CancellationToken ct = default);

    Task<LicenseOutcome> UpdateAsync(CancellationToken ct = default);

    Task<LicenseOutcome> UninstallAsync(CancellationToken ct = default);
}

/// <summary>
/// frm_licensedetails on the web: a license from the license server is registered to this machine (the web server),
/// kept encrypted in TFlxy.fl_licensedetails, refreshed from the server (Update) or released (Uninstall). The steps,
/// checks and messages are the desktop's; any failure along the way ends in its "... failed" message.
/// </summary>
public sealed class LicenseService(ILicenseRepository ilcen) : ILicenseService
{
    private const string NotConfigured = "The license server is not configured for the web app (License:ServerConnectionString).";

    public LicenseAbout About() => ilcen.About();

    /// <summary>frm_licensedetails_Load.</summary>
    public async Task<LicenseStatus> StatusAsync(CancellationToken ct = default)
    {
        var systemid = ilcen.SystemId();
        var license = systemid.Length > 0 ? await ilcen.LoadLicenseDetailsAsync(LicenseCrypto.Encrypt(systemid), ct) : null;
        return new LicenseStatus(systemid, license, ilcen.ServerConfigured);
    }

    /// <summary>btn_register_Click (the support-only "Active" option left out).</summary>
    public async Task<LicenseOutcome> RegisterAsync(string? licenseId, string? password, CancellationToken ct = default)
    {
        const string failed = "License registration failed";
        licenseId = (licenseId ?? "").Trim();
        password = (password ?? "").Trim();
        if (licenseId.Length == 0)
            return new(false, "Enter license no");
        if (password.Length == 0)
            return new(false, "Enter password");
        if (!ilcen.ServerConfigured)
            return new(false, NotConfigured);

        var systemid = ilcen.SystemId();
        var encrpsysid = LicenseCrypto.Encrypt(systemid);
        if (systemid.Length == 0 || encrpsysid.Length == 0)
            return new(false, failed);
        // The desktop's Register button is disabled when this machine already has a license.
        if (await ilcen.LoadLicenseDetailsAsync(encrpsysid, ct) is not null)
            return new(false, "This license is already register");

        var s = await ilcen.FindLicenseDetailsFromServerAsync(licenseId, ct);
        if (s is null || s.LicenseId != licenseId)
            return new(false, "Invalid License No");
        if (s.Password.Length == 0 || s.Password != password)
            return new(false, "Invalid password");
        if (s.SystemId.Length > 0)
            return new(false, "This license is already register");
        if (s.ExtraId is not { } extraid)
            return new(false, failed);

        if (!await ilcen.UpdateServerLicenseDetailsAsync(systemid, extraid, ct))
            return new(false, failed);
        var saved = await ilcen.InsertLocalDbAsync(licenseId, s.LicenseName, s.Dealer, LicenseCrypto.Encrypt(password), encrpsysid, s.ProductName, s.Version,
            LicenseCrypto.Encrypt(s.Users.ToString()), LicenseCrypto.Encrypt(s.Modules.ToString()),
            LicenseCrypto.Encrypt(LicenseCrypto.ServerDateToStored(s.CautionDate)), LicenseCrypto.Encrypt(LicenseCrypto.ServerDateToStored(s.SubscriptionDate)), ct);
        return saved ? new(true, "License registration Successfully") : new(false, failed);
    }

    /// <summary>btn_update_Click: the dealer, users, modules and dates of the registered license from the license server.</summary>
    public async Task<LicenseOutcome> UpdateAsync(CancellationToken ct = default)
    {
        const string failed = "Update failed";
        if (!ilcen.ServerConfigured)
            return new(false, NotConfigured);
        var (_, encrpsysid, local, s) = await RegisteredAsync(ct);
        if (local is null || s is null)
            return new(false, failed);
        var updated = await ilcen.UpdateLocalDbAsync(s.Dealer, LicenseCrypto.Encrypt(s.Users.ToString()), LicenseCrypto.Encrypt(s.Modules.ToString()),
            LicenseCrypto.Encrypt(LicenseCrypto.ServerDateToStored(s.CautionDate)), LicenseCrypto.Encrypt(LicenseCrypto.ServerDateToStored(s.SubscriptionDate)),
            encrpsysid, ct);
        return updated ? new(true, "Update Successfully") : new(false, failed);
    }

    /// <summary>btn_uninstall_Click: frees the license on the server and removes it from this machine.</summary>
    public async Task<LicenseOutcome> UninstallAsync(CancellationToken ct = default)
    {
        const string failed = "Uninstallation failed";
        if (!ilcen.ServerConfigured)
            return new(false, NotConfigured);
        var (_, encrpsysid, local, s) = await RegisteredAsync(ct);
        if (local is null || s?.ExtraId is not { } extraid)
            return new(false, failed);
        if (!await ilcen.UpdateServerLicenseDetailsAsync("", extraid, ct))
            return new(false, failed);
        return await ilcen.DeleteLicenseDetailsLDbAsync(encrpsysid, ct) ? new(true, "Uninstallation Successfully") : new(false, failed);
    }

    /// <summary>
    /// Update's and Uninstall's checks: this machine's license, and the same license on the server with the same
    /// password, registered to this machine. Either is null when a check fails.
    /// </summary>
    private async Task<(string SystemId, string Encrypted, LocalLicense? Local, ServerLicense? Server)> RegisteredAsync(CancellationToken ct)
    {
        var systemid = ilcen.SystemId();
        var encrpsysid = LicenseCrypto.Encrypt(systemid);
        if (systemid.Length == 0 || encrpsysid.Length == 0)
            return (systemid, encrpsysid, null, null);
        var local = await ilcen.LoadLicenseDetailsAsync(encrpsysid, ct);
        if (local is null)
            return (systemid, encrpsysid, null, null);
        var s = await ilcen.FindLicenseDetailsFromServerAsync(local.LicenseId, ct);
        var ok = s is not null && s.LicenseId == local.LicenseId && s.Password.Length > 0 && s.Password == local.Password && s.SystemId == systemid;
        return (systemid, encrpsysid, local, ok ? s : null);
    }
}
