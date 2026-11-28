using Manishee.Data.Connections;
using Manishee.Data.Vouchers;
using Manishee.Domain.Security;
using Manishee.Domain.Vouchers;
using Manishee.Services.Licensing;
using Manishee.Services.Security;
using Microsoft.Extensions.Caching.Memory;

namespace Manishee.Web.Infrastructure;

/// <summary>
/// What the main menu shows, as Form1_Load decides it on the desktop:
/// <list type="number">
/// <item>the license takes items away (<see cref="MenuLicensing"/>: release 1.1, modules 1 / 2);</item>
/// <item>voucher items, and their reports, carry the voucher's title from Transaction Settings (funcToolStripMenuItem,
/// GetVoucherName);</item>
/// <item>a user who is not the administrator sees an item only with "&lt;item&gt;,view", and a menu only when one of its
/// items shows.</item>
/// </list>
/// </summary>
public sealed class MenuAccess(IReadOnlySet<string> removed, IReadOnlyDictionary<int, string> titles, ICurrentUser user)
{
    /// <summary>The item is licensed and the user may view it.</summary>
    public bool Shows(string item) => !removed.Contains(item) && user.HasRight(item, "view");

    /// <summary>The voucher's menu caption: its Transaction Settings title, else the usual name.</summary>
    public string Caption(VoucherDefinition type) => titles.TryGetValue(type.Index, out var t) ? t : type.Title;

    /// <summary>The voucher's report caption: "&lt;title&gt; Report", else the desktop's ("Sales Report", ...).</summary>
    public string ReportCaption(VoucherDefinition type) => titles.TryGetValue(type.Index, out var t) ? t + " Report" : type.ReportRightsItem;

    /// <summary>The report is licensed and the user holds its report right.</summary>
    public bool ShowsReport(VoucherDefinition type) => Shows(type.ReportRightsItem);
}

public interface IMenuAccessProvider
{
    Task<MenuAccess> GetAsync(CancellationToken ct = default);
}

/// <summary>
/// Builds <see cref="MenuAccess"/> once per request. The license and the voucher titles are read for the company at most
/// once a minute: every page draws the menu.
/// </summary>
public sealed class MenuAccessProvider(ILicenseService licenses, IVoucherRepository vouchers, ICompanyContext company, ICurrentUser user,
    IMemoryCache cache, ILogger<MenuAccessProvider> log) : IMenuAccessProvider
{
    private static readonly TimeSpan CacheFor = TimeSpan.FromMinutes(1);
    private MenuAccess? _access;

    public async Task<MenuAccess> GetAsync(CancellationToken ct = default)
    {
        if (_access is not null)
            return _access;
        var key = "menu-access:" + (company.DatabaseName ?? "");
        if (!cache.TryGetValue(key, out (IReadOnlySet<string> Removed, IReadOnlyDictionary<int, string> Titles) facts))
        {
            facts = (MenuLicensing.Removed(await ModulesAsync(ct), Version11()), await TitlesAsync(ct));
            cache.Set(key, facts, CacheFor);
        }
        return _access = new MenuAccess(facts.Removed, facts.Titles, user);
    }

    /// <summary>
    /// frm_main.modulesw: the license's modules; 2 when there is no license or it has no subscription date (the desktop
    /// sets modules = "2" when fsubscriptiondt is empty).
    /// </summary>
    private async Task<int> ModulesAsync(CancellationToken ct)
    {
        try
        {
            var license = (await licenses.StatusAsync(ct)).License;
            return license is { SubscriptionDate: not null } ? license.Modules : 2;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogWarning(e, "License unreadable; the menu uses the default modules.");
            return 2;
        }
    }

    /// <summary>lbl_versioncontrol == "1.1" (the release this web app ports), as VoucherTypeChoices reads it.</summary>
    private bool Version11()
    {
        try
        {
            return licenses.About().Version is "Version" or "Version 1.1";
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            return true;
        }
    }

    private async Task<IReadOnlyDictionary<int, string>> TitlesAsync(CancellationToken ct)
    {
        if (string.IsNullOrEmpty(company.DatabaseName))
            return new Dictionary<int, string>();
        try
        {
            return await vouchers.VoucherTitlesAsync(ct);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogWarning(e, "Voucher titles unreadable; the menu uses the usual names.");
            return new Dictionary<int, string>();
        }
    }
}
