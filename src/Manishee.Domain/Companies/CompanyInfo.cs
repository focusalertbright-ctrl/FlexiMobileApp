using System.Text.RegularExpressions;

namespace Manishee.Domain.Companies;

/// <summary>A company = one ManisheeNNNNN database; Name comes from its fl_companydetails.</summary>
public sealed record CompanyInfo(string DatabaseName, string Name);

public static partial class CompanyDatabaseName
{
    /// <summary>
    /// Company database names are always "Manishee" + 5 digits. Validating this before a name
    /// reaches a connection string or USE/three-part SQL rules out injection through it.
    /// </summary>
    public static bool IsValid(string? databaseName) =>
        databaseName is not null && Pattern().IsMatch(databaseName);

    [GeneratedRegex(@"^Manishee\d{5}$")]
    private static partial Regex Pattern();
}
