namespace Manishee.Data.Connections;

/// <summary>
/// The company database chosen by the current user. Replaces the App.config
/// "companycon" value that WinForms rewrites at login (AppConfigUpdateDB).
/// </summary>
public interface ICompanyContext
{
    /// <summary>ManisheeNNNNN database name, or null when no company is selected.</summary>
    string? DatabaseName { get; }
}
