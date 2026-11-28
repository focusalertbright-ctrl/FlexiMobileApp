namespace Manishee.Domain.Security;

/// <summary>
/// A user's current access in one company database: fl_user joined to fl_role.
/// Replaces frm_main's lbl_uname / lbl_urole / lbl_rights labels.
/// </summary>
public sealed class UserAccess
{
    public int UserId { get; init; }
    public string UserName { get; init; } = "";
    public bool IsBlocked { get; init; }
    public int RoleId { get; init; }
    public string RoleName { get; init; } = "";

    /// <summary>Entries such as "Bank Master,add".</summary>
    public IReadOnlyCollection<string> Rights { get; init; } = [];

    /// <summary>Splits fl_role.Rights ("Bank Master,add;Bank Master,edit;...") the way frm_bankmaster does.</summary>
    public static IReadOnlyCollection<string> ParseRights(string? rights) =>
        (rights ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries)
            .ToHashSet(StringComparer.Ordinal);
}

/// <summary>
/// Outcome of a successful sign-in. <paramref name="NeedsCompanySetup"/>: the company has no financial year assigned yet
/// (a new company), so frm_login opens Edit Company to complete it instead of the main screen.
/// </summary>
public sealed record SignedInUser(
    int UserId,
    string UserName,
    int RoleId,
    string RoleName,
    int FinancialYearId,
    string FinancialYearName,
    bool NeedsCompanySetup = false);
