using System.Security.Claims;
using Manishee.Data.Connections;
using Manishee.Services.Security;

namespace Manishee.Web.Infrastructure;

public static class ManisheeClaims
{
    public const string Company = "manishee:company";
    public const string CompanyName = "manishee:company-name";
    public const string FinancialYear = "manishee:financial-year";
    public const string FinancialYearName = "manishee:financial-year-name";

    /// <summary>Added per request by <see cref="ManisheeCookieEvents"/>, not stored in the cookie.</summary>
    public const string RoleName = "manishee:role-name";

    /// <summary>One claim per WinForms rights entry, e.g. "Bank Master,add". Added per request by <see cref="ManisheeCookieEvents"/>.</summary>
    public const string Right = "manishee:right";

    /// <summary>
    /// "1" while the user is signed in only to complete a new company's setup (frm_login opening frm_companydetails):
    /// Edit Company is the only screen (<see cref="CompanySetupFilter"/>), and saving it ends the sign-in.
    /// </summary>
    public const string CompanySetup = "manishee:company-setup";

    /// <summary>WinForms treats user id 1 as administrator (all rights).</summary>
    public const int AdminUserId = 1;

    /// <summary>
    /// Browser cookie keeping the financial year a user selected in a company, so it stays selected across sign-ins
    /// until another year is chosen (the desktop's year button only lasts until the program closes).
    /// </summary>
    public static string YearCookie(string company, int userId) => $"Manishee.Year.{company}.{userId}";

    public static CookieOptions YearCookieOptions(DateTimeOffset now, bool https) => new()
    {
        Expires = now.AddYears(1), HttpOnly = true, Secure = https, SameSite = SameSiteMode.Lax, IsEssential = true
    };
}

/// <summary>Company comes from the auth cookie, so each user has their own (unlike App.config "companycon").</summary>
public sealed class HttpCompanyContext : ICompanyContext
{
    private readonly IHttpContextAccessor _http;

    public HttpCompanyContext(IHttpContextAccessor http) => _http = http;

    public string? DatabaseName => _http.HttpContext?.User.FindFirstValue(ManisheeClaims.Company);
}

public sealed class ClaimsCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _http;

    public ClaimsCurrentUser(IHttpContextAccessor http) => _http = http;

    private ClaimsPrincipal User => _http.HttpContext?.User ?? new ClaimsPrincipal();

    public int UserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    public int FinancialYearId => int.TryParse(User.FindFirstValue(ManisheeClaims.FinancialYear), out var id) ? id : 0;

    public bool HasRight(string module, string action) =>
        UserId == ManisheeClaims.AdminUserId ||
        User.HasClaim(ManisheeClaims.Right, $"{module},{action}");
}
