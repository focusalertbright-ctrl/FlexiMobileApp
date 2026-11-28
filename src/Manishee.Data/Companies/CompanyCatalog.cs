using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Companies;
using Microsoft.Extensions.Logging;

namespace Manishee.Data.Companies;

public interface ICompanyCatalog
{
    Task<IReadOnlyList<CompanyInfo>> ListAsync(CancellationToken ct = default);
}

/// <summary>
/// Lists company databases the way the WinForms login combo does
/// (sys.databases LIKE 'Manishee%'), with display names from fl_companydetails.
/// </summary>
public sealed class CompanyCatalog : ICompanyCatalog
{
    private readonly ICompanyConnectionFactory _connections;
    private readonly ILogger<CompanyCatalog> _logger;

    public CompanyCatalog(ICompanyConnectionFactory connections, ILogger<CompanyCatalog> logger)
    {
        _connections = connections;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CompanyInfo>> ListAsync(CancellationToken ct = default)
    {
        IEnumerable<string> databases;
        await using (var server = await _connections.OpenServerConnectionAsync(ct))
        {
            databases = await server.QueryAsync<string>(new CommandDefinition(
                "SELECT name FROM sys.databases WHERE name LIKE 'Manishee[0-9][0-9][0-9][0-9][0-9]' AND state_desc = 'ONLINE' ORDER BY name",
                cancellationToken: ct));
        }

        var companies = new List<CompanyInfo>();
        foreach (var db in databases.Where(CompanyDatabaseName.IsValid))
        {
            try
            {
                await using var conn = await _connections.OpenCompanyConnectionAsync(db, ct);
                var name = await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition(
                    "SELECT TOP (1) fname FROM fl_companydetails ORDER BY fmasterid", cancellationToken: ct));
                companies.Add(new CompanyInfo(db, string.IsNullOrWhiteSpace(name) ? db : name.Trim()));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // A DB the login can't open, or one missing fl_companydetails, is simply not offered.
                _logger.LogWarning(ex, "Skipping company database {Database}", db);
            }
        }
        return companies;
    }
}
