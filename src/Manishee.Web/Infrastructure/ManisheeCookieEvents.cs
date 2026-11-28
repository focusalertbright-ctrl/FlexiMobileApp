using System.Security.Claims;
using Manishee.Data.Security;
using Manishee.Domain.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;

namespace Manishee.Web.Infrastructure;

/// <summary>
/// On every request, re-reads the user's role and rights from the company database (cached briefly)
/// and adds them as claims. Rights stay out of the cookie, rights changes apply without re-login,
/// and a user who is blocked or deleted is signed out within <see cref="CacheDuration"/>.
/// </summary>
public sealed class ManisheeCookieEvents : CookieAuthenticationEvents
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(2);

    /// <summary>Cache entry holding a user's role/rights; remove it to make changes apply on the next request.</summary>
    public static string CacheKey(string? database, int userId) => $"user-access:{database}:{userId}";

    private readonly IUserRepository _users;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ManisheeCookieEvents> _logger;

    public ManisheeCookieEvents(IUserRepository users, IMemoryCache cache, ILogger<ManisheeCookieEvents> logger)
    {
        _users = users;
        _cache = cache;
        _logger = logger;
    }

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var principal = context.Principal;
        var database = principal?.FindFirstValue(ManisheeClaims.Company);
        if (principal?.Identity is not ClaimsIdentity identity
            || database is null
            || !int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            await RejectAsync(context);
            return;
        }

        var access = await _cache.GetOrCreateAsync(CacheKey(database, userId), entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            return _users.GetAccessAsync(database, userId, context.HttpContext.RequestAborted);
        });

        if (access is null || access.IsBlocked)
        {
            _logger.LogInformation("Signing out user {UserId} in {Database}: user {Reason}", userId, database, access is null ? "no longer exists" : "is blocked");
            await RejectAsync(context);
            return;
        }

        // Per-request only (no ShouldRenew), so these claims are never written to the cookie.
        var enriched = identity.Clone();
        enriched.AddClaim(new Claim(ManisheeClaims.RoleName, access.RoleName));
        foreach (var right in access.Rights)
            enriched.AddClaim(new Claim(ManisheeClaims.Right, right));
        context.ReplacePrincipal(new ClaimsPrincipal(enriched));
    }

    private static async Task RejectAsync(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
