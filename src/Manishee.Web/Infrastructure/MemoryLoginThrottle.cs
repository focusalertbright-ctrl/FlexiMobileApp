using Manishee.Services.Security;
using Microsoft.Extensions.Caching.Memory;

namespace Manishee.Web.Infrastructure;

/// <summary>
/// Locks a company+user name for <see cref="LockoutWindow"/> after <see cref="MaxFailures"/>
/// consecutive failures. In-memory, so per server instance; move to a shared store if load-balanced.
/// </summary>
public sealed class MemoryLoginThrottle : ILoginThrottle
{
    public const int MaxFailures = 5;
    public static readonly TimeSpan LockoutWindow = TimeSpan.FromMinutes(15);

    private readonly IMemoryCache _cache;
    private readonly object _gate = new();

    public MemoryLoginThrottle(IMemoryCache cache) => _cache = cache;

    public bool IsLockedOut(string key) =>
        _cache.TryGetValue(CacheKey(key), out int failures) && failures >= MaxFailures;

    public void RecordFailure(string key)
    {
        lock (_gate)
        {
            _cache.TryGetValue(CacheKey(key), out int failures);
            _cache.Set(CacheKey(key), failures + 1, LockoutWindow);
        }
    }

    public void Reset(string key) => _cache.Remove(CacheKey(key));

    private static string CacheKey(string key) => "login-failures:" + key;
}
