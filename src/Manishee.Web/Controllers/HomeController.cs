using System.Diagnostics;
using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using Manishee.Data.Companies;
using Manishee.Data.Dashboard;
using Manishee.Data.Vouchers;
using Manishee.Services.Security;
using Manishee.Web.Infrastructure;
using Manishee.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace Manishee.Web.Controllers;

public sealed class DashboardViewModel
{
    public required bool Enabled { get; init; }
    public string FinancialYear { get; init; } = "";
    public string SalesChartType { get; init; } = "Line";
    public string SalesPurchaseChartType { get; init; } = "Bar";
    public bool Sales3D { get; init; }
    public bool SalesPurchase3D { get; init; }
    public IReadOnlyList<MonthAmount> Months { get; init; } = [];
    public IReadOnlyList<VoucherStat> Stats { get; init; } = [];
    public IReadOnlyList<Reminder> Reminders { get; init; } = [];
    public bool CanChangeCharts { get; init; }
}

/// <summary>The main window after login: the desktop shows its dashboard when the user's "Show dashboard" is ticked.</summary>
public class HomeController(IDashboardRepository dashboard, IVoucherRepository vouchers, ICurrentUser user, TimeProvider clock,
    Manishee.Data.Security.IUserAdminRepository users) : Controller
{
    public const int AdministratorId = 1;

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        ViewData["Title"] = "Dashboard";
        ViewData["WideLayout"] = true;  // full screen width for the charts and tiles
        if (!await dashboard.ShowDashboardAsync(user.UserId, ct))
            return View(new DashboardViewModel { Enabled = false });

        var year = user.FinancialYearId > 0 ? user.FinancialYearId : await vouchers.CurrentFinancialYearAsync(ct);
        var years = await vouchers.FinancialYearsAsync(ct);
        return View(new DashboardViewModel
        {
            Enabled = true,
            FinancialYear = years.FirstOrDefault(y => y.Id == year)?.Name ?? "",
            SalesChartType = await dashboard.ChartTypeAsync(1, ct),
            SalesPurchaseChartType = await dashboard.ChartTypeAsync(2, ct),
            Sales3D = await dashboard.Chart3DAsync(1, ct),
            SalesPurchase3D = await dashboard.Chart3DAsync(2, ct),
            Months = await dashboard.MonthlyAsync(year, ct),
            Stats = (await dashboard.VoucherStatsAsync(year, ct)).Where(s => s.Total > 0).ToList(),
            Reminders = await dashboard.RemindersAsync(clock.GetLocalNow().DateTime, ct),
            // Form1: the chart settings buttons are visible to the Administrator only.
            CanChangeCharts = user.UserId == AdministratorId
        });
    }

    /// <summary>
    /// The signed-in user's own photo (User Master, fl_user.Photo) for the header; any user may fetch their own,
    /// unlike Users/Image which needs the right to manage users. 404 when there is none (the header shows an initial).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> MyPhoto(CancellationToken ct)
    {
        var bytes = await users.ImageAsync(user.UserId, signature: false, ct);
        if (bytes is null)
            return NotFound();
        var type = bytes[0] switch { 0x89 => "image/png", 0x47 => "image/gif", 0x42 => "image/bmp", _ => "image/jpeg" };
        Response.Headers.CacheControl = "private, max-age=300";
        return File(bytes, type);
    }

    [HttpPost]
    public async Task<IActionResult> ChartType(int chart, string chartType, bool threeD, CancellationToken ct)
    {
        if (user.UserId != AdministratorId)
            return Forbid();
        if (chart is 1 or 2 && DashboardRepository.ChartTypes.Contains(chartType))
        {
            await dashboard.SetChartTypeAsync(chart, chartType, ct);
            await dashboard.SetChart3DAsync(chart, threeD, ct);
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Form1's financial year button: everything (registers, numbering, dates, dashboard) follows the selected year.
    /// The choice is re-issued in the sign-in cookie and remembered for this user and company until another is chosen.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> FinancialYear(int id, string? returnUrl, CancellationToken ct)
    {
        var year = (await vouchers.FinancialYearsAsync(ct)).FirstOrDefault(y => y.Id == id);
        var company = User.FindFirstValue(ManisheeClaims.Company);
        if (year is null || company is null)
            return BadRequest();

        var auth = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        if (!auth.Succeeded)
            return Challenge();
        // Role and rights are added per request (ManisheeCookieEvents), so only the stored claims are carried over.
        var claims = auth.Principal!.Claims
            .Where(c => c.Type is not (ManisheeClaims.FinancialYear or ManisheeClaims.FinancialYearName or ManisheeClaims.RoleName or ManisheeClaims.Right))
            .Append(new Claim(ManisheeClaims.FinancialYear, year.Id.ToString(CultureInfo.InvariantCulture)))
            .Append(new Claim(ManisheeClaims.FinancialYearName, year.Name));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)), auth.Properties);
        Response.Cookies.Append(ManisheeClaims.YearCookie(company, user.UserId), year.Id.ToString(CultureInfo.InvariantCulture),
            ManisheeClaims.YearCookieOptions(clock.GetUtcNow(), Request.IsHttps));

        TempData["Success"] = $"Financial year {year.Name} selected.";
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
    }

    /// <summary>The company logo for the header (the URL carries the company code, so switching company never shows a cached logo).</summary>
    [HttpGet]
    public async Task<IActionResult> Logo([FromServices] ICompanyLogoRepository logos, CancellationToken ct)
    {
        var logo = await logos.LogoAsync(ct);
        if (logo is null || CompanyLogoRepository.ContentType(logo) is not { } type)
            return NotFound();
        var etag = new EntityTagHeaderValue("\"" + Convert.ToHexString(SHA256.HashData(logo), 0, 16) + "\"");
        Response.Headers.CacheControl = "private, max-age=3600";
        return File(logo, type, lastModified: null, etag);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
