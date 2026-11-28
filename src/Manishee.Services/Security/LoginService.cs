using Manishee.Data.Security;
using Manishee.Domain.Common;
using Manishee.Domain.Companies;
using Manishee.Domain.Security;
using Microsoft.Extensions.Logging;

namespace Manishee.Services.Security;

/// <summary>Tracks failed sign-ins so repeated guessing gets locked out. Implemented by the web layer.</summary>
public interface ILoginThrottle
{
    bool IsLockedOut(string key);
    void RecordFailure(string key);
    void Reset(string key);
}

public interface ILoginService
{
    Task<Result<SignedInUser>> LoginAsync(string database, string userName, string password, string ipAddress, CancellationToken ct = default);

    /// <summary>The name of a financial year of the company, or null when it does not exist (for the year the user selected).</summary>
    Task<string?> FinancialYearNameAsync(string database, int id, CancellationToken ct = default);
}

/// <summary>
/// Sign-in rules extracted from frm_login.btn_login_Click (license checks intentionally not ported).
/// </summary>
public sealed class LoginService : ILoginService
{
    public const string InvalidCredentials = "Invalid Username or Password";

    private readonly IUserRepository _users;
    private readonly ILoginThrottle _throttle;
    private readonly TimeProvider _clock;
    private readonly ILogger<LoginService> _logger;

    public LoginService(IUserRepository users, ILoginThrottle throttle, TimeProvider clock, ILogger<LoginService> logger)
    {
        _users = users;
        _throttle = throttle;
        _clock = clock;
        _logger = logger;
    }

    public Task<string?> FinancialYearNameAsync(string database, int id, CancellationToken ct = default) =>
        CompanyDatabaseName.IsValid(database) && id > 0 ? _users.FinancialYearNameAsync(database, id, ct) : Task.FromResult<string?>(null);

    public async Task<Result<SignedInUser>> LoginAsync(string database, string userName, string password, string ipAddress, CancellationToken ct = default)
    {
        if (!CompanyDatabaseName.IsValid(database))
            return Fail(Result.Invalid("Company", "Select Company Name"));
        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
            return Fail(Result.Invalid("", InvalidCredentials));

        var throttleKey = $"{database}|{userName.ToLowerInvariant()}";
        if (_throttle.IsLockedOut(throttleKey))
        {
            _logger.LogWarning("Sign-in refused for {User} in {Database}: locked out after repeated failures", userName, database);
            return Fail(Result.Forbidden("Too many failed attempts. Please wait a few minutes and try again."));
        }

        var (userId, blocked) = await _users.CheckCredentialsAsync(database, userName, password, ct);
        if (userId <= 0)
        {
            _throttle.RecordFailure(throttleKey);
            _logger.LogWarning("Failed sign-in for {User} in {Database} from {Ip}", userName, database, ipAddress);
            return Fail(Result.Invalid("", InvalidCredentials));
        }
        _throttle.Reset(throttleKey);

        if (blocked)
            return Fail(Result.Forbidden("This user has been blocked. Please contact the Administrator."));

        var (finYearId, finYearName) = await _users.GetFinancialYearAsync(database, ct);

        var access = await _users.GetAccessAsync(database, userId, ct);
        if (access is null)
            return Fail(Result.Invalid("", InvalidCredentials));

        if (finYearId <= 0)
        {
            // frm_login: no financial year assigned (GetFinanceIDForCompany = 0, a new company) opens Edit Company
            // (frm_companydetails "") instead of the main screen, and the login comes back after it. No login is recorded.
            _logger.LogInformation("User {UserId} signed in to {Database} to complete the company setup", userId, database);
            return Result<SignedInUser>.Ok(new SignedInUser(access.UserId, access.UserName, access.RoleId, access.RoleName, 0, "", NeedsCompanySetup: true));
        }

        await _users.RecordLoginAsync(database, access, ipAddress, _clock.GetLocalNow().DateTime, ct);
        _logger.LogInformation("User {UserId} signed in to {Database} from {Ip}", userId, database, ipAddress);

        return Result<SignedInUser>.Ok(new SignedInUser(
            access.UserId, access.UserName, access.RoleId, access.RoleName, finYearId, finYearName));
    }

    private static Result<SignedInUser> Fail(Result failure) => Result<SignedInUser>.From(failure);
}
