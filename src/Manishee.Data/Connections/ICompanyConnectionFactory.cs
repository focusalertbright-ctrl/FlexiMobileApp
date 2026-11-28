using System.Data.Common;
using Manishee.Domain.Companies;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Manishee.Data.Connections;

/// <summary>Replaces Connection.Getcompanyconnection / Getconnection.</summary>
public interface ICompanyConnectionFactory
{
    /// <summary>Opened connection to the current user's company database. Caller disposes.</summary>
    Task<DbConnection> OpenCompanyConnectionAsync(CancellationToken ct = default);

    /// <summary>Opened connection to a specific company database (e.g. listing companies at login).</summary>
    Task<DbConnection> OpenCompanyConnectionAsync(string databaseName, CancellationToken ct = default);

    /// <summary>Opened connection to the server's master database.</summary>
    Task<DbConnection> OpenServerConnectionAsync(CancellationToken ct = default);
}

public sealed class SqlCompanyConnectionFactory : ICompanyConnectionFactory
{
    private readonly ManisheeDbOptions _options;
    private readonly ICompanyContext _company;

    public SqlCompanyConnectionFactory(IOptions<ManisheeDbOptions> options, ICompanyContext company)
    {
        _options = options.Value;
        _company = company;
    }

    public Task<DbConnection> OpenCompanyConnectionAsync(CancellationToken ct = default) =>
        OpenCompanyConnectionAsync(
            _company.DatabaseName ?? throw new InvalidOperationException("No company is selected for the current user."),
            ct);

    public Task<DbConnection> OpenCompanyConnectionAsync(string databaseName, CancellationToken ct = default)
    {
        if (!CompanyDatabaseName.IsValid(databaseName))
            throw new ArgumentException($"'{databaseName}' is not a valid Manishee company database name.", nameof(databaseName));

        return OpenAsync(databaseName, ct);
    }

    public Task<DbConnection> OpenServerConnectionAsync(CancellationToken ct = default) => OpenAsync("master", ct);

    private async Task<DbConnection> OpenAsync(string database, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.ServerConnectionString))
            throw new InvalidOperationException("ConnectionStrings:ManisheeServer is not configured.");

        var builder = new SqlConnectionStringBuilder(_options.ServerConnectionString) { InitialCatalog = database };
        var connection = new SqlConnection(builder.ConnectionString);
        try
        {
            await connection.OpenAsync(ct);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
