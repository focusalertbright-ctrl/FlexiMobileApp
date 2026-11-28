namespace Manishee.Services.Security;

/// <summary>
/// Signed-in user. Replaces frm_main.instance.usrid / lbl_rights. Implemented by the web layer.
/// </summary>
public interface ICurrentUser
{
    int UserId { get; }

    /// <summary>The financial year selected for this sign-in (Form1.lbl_finid); 0 when unknown.</summary>
    int FinancialYearId { get; }

    /// <summary>
    /// Same check frm_bankmaster does on load: user 1 has every right, otherwise the
    /// rights list must contain "{module},{action}".
    /// </summary>
    bool HasRight(string module, string action);
}
