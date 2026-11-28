using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Manishee.Data.Companies;
using Manishee.Domain.Companies;
using Manishee.Services.Security;
using Manishee.Web.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Manishee.Web.Controllers;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Select Company Name")]
    [Display(Name = "Company")]
    public string? Company { get; set; }

    [Required(ErrorMessage = "Enter User Name")]
    [Display(Name = "User Name")]
    [StringLength(100)]
    public string? UserName { get; set; }

    [Required(ErrorMessage = "Enter Password")]
    [DataType(DataType.Password)]
    [StringLength(100)]
    public string? Password { get; set; }

    /// <summary>Stay signed in on this computer (<see cref="AccountController.RememberedFor"/>) and fill in the user and company next time.</summary>
    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }

    public IReadOnlyList<CompanyInfo> Companies { get; set; } = [];
}

/// <summary>Web replacement for frm_login.</summary>
[AllowAnonymous]
public sealed class AccountController : Controller
{
    public const string LoginRateLimitPolicy = "login";

    /// <summary>
    /// "Remember me": the sign-in survives closing the browser and lasts this long, renewed while the app is used
    /// (sliding). Without it the cookie ends with the browser session or after 8 idle hours (Program.cs).
    /// </summary>
    public static readonly TimeSpan RememberedFor = TimeSpan.FromDays(14);

    /// <summary>The last remembered company and user name (never the password), to fill in the login form.</summary>
    private const string RememberCookie = "manishee.login";

    private readonly ICompanyCatalog _companies;
    private readonly ILoginService _login;
    private readonly Microsoft.Extensions.Caching.Memory.IMemoryCache _cache;

    public AccountController(ICompanyCatalog companies, ILoginService login, Microsoft.Extensions.Caching.Memory.IMemoryCache cache)
    {
        _companies = companies;
        _login = login;
        _cache = cache;
    }

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl, CancellationToken ct)
    {
        var model = new LoginViewModel { ReturnUrl = returnUrl, Companies = await _companies.ListAsync(ct) };
        // Remembered: the company and user name are filled in and the box stays ticked.
        if (Request.Cookies[RememberCookie] is { } saved && saved.Split('|') is [var company, var user])
        {
            model.Company = Uri.UnescapeDataString(company);
            model.UserName = Uri.UnescapeDataString(user);
            model.RememberMe = true;
        }
        return View(model);
    }

    [HttpPost]
    [EnableRateLimiting(LoginRateLimitPolicy)]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
    {
        var companies = await _companies.ListAsync(ct);
        var company = companies.FirstOrDefault(c => c.DatabaseName == model.Company);
        if (ModelState.IsValid && company is null)
            ModelState.AddModelError(nameof(model.Company), "Select Company Name");

        if (ModelState.IsValid && company is not null)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
            var result = await _login.LoginAsync(company.DatabaseName, model.UserName!.Trim(), model.Password!, ip, ct);

            if (result.Succeeded && result.Value!.NeedsCompanySetup)
            {
                // frm_login with no financial year assigned: Edit Company opens to complete the new company, and the
                // login comes back after it. A browser-session sign-in that reaches Edit Company only.
                var setupUser = result.Value!;
                var setup = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, setupUser.UserId.ToString()),
                    new Claim(ClaimTypes.Name, setupUser.UserName),
                    new Claim(ManisheeClaims.Company, company.DatabaseName),
                    new Claim(ManisheeClaims.CompanyName, company.Name),
                    new Claim(ManisheeClaims.FinancialYear, "0"),
                    new Claim(ManisheeClaims.FinancialYearName, ""),
                    new Claim(ManisheeClaims.CompanySetup, "1")
                ], CookieAuthenticationDefaults.AuthenticationScheme);
                _cache.Remove(ManisheeCookieEvents.CacheKey(company.DatabaseName, setupUser.UserId));
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(setup),
                    new AuthenticationProperties { IsPersistent = false });
                return RedirectToAction("Index", "EditCompany");
            }
            if (result.Succeeded)
            {
                var user = result.Value!;
                // The year this user last selected in this company stays selected (while it still exists).
                var (yearId, yearName) = (user.FinancialYearId, user.FinancialYearName);
                if (int.TryParse(Request.Cookies[ManisheeClaims.YearCookie(company.DatabaseName, user.UserId)], out var remembered) && remembered != yearId
                    && await _login.FinancialYearNameAsync(company.DatabaseName, remembered, ct) is { } rememberedName)
                    (yearId, yearName) = (remembered, rememberedName);
                var identity = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ManisheeClaims.Company, company.DatabaseName),
                    new Claim(ManisheeClaims.CompanyName, company.Name),
                    new Claim(ManisheeClaims.FinancialYear, yearId.ToString()),
                    new Claim(ManisheeClaims.FinancialYearName, yearName)
                ], CookieAuthenticationDefaults.AuthenticationScheme);

                // A fresh sign-in always gets the current role and rights.
                _cache.Remove(ManisheeCookieEvents.CacheKey(company.DatabaseName, user.UserId));
                // Remember me: a persistent cookie; otherwise a browser-session cookie, as before.
                var properties = model.RememberMe
                    ? new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.Add(RememberedFor), AllowRefresh = true }
                    : new AuthenticationProperties { IsPersistent = false };
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), properties);
                if (model.RememberMe)
                    Response.Cookies.Append(RememberCookie, $"{Uri.EscapeDataString(company.DatabaseName)}|{Uri.EscapeDataString(user.UserName)}",
                        new CookieOptions { HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Lax, IsEssential = true, Expires = DateTimeOffset.UtcNow.AddDays(90) });
                else
                    Response.Cookies.Delete(RememberCookie);
                return Url.IsLocalUrl(model.ReturnUrl) ? LocalRedirect(model.ReturnUrl) : RedirectToAction("Index", "Home");
            }

            foreach (var (field, message) in result.FieldErrors)
                ModelState.AddModelError(field, message);
            if (result.Error is not null)
                ModelState.AddModelError("", result.Error);
        }

        model.Password = null; // never echo the password back into the form
        model.Companies = companies;
        return View(model);
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
