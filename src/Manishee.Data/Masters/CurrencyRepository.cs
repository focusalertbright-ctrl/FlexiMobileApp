using System.Data;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Masters;

/// <summary>Replaces ICurrency/CurrencyClass (Manishee/Icurrency.cs). fl_currency has no status or audit columns.</summary>
public interface ICurrencyRepository : IMasterRepository<CurrencyMaster>;

public sealed class CurrencyRepository : ICurrencyRepository
{
    private readonly ICompanyConnectionFactory _connections;

    public CurrencyRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<MasterListItem>> ListAsync(string? search, MasterSearchField field, CancellationToken ct = default)
    {
        var (prefix, column) = MasterSql.SearchArgs(search, field, "currName", "currCode");
        var sql = $"""
            SELECT currid AS Id, currName AS Name, currCode AS Code, CAST(1 AS bit) AS IsActive,
                   CONVERT(varchar(30), fconvrate) AS Detail
            FROM fl_currency
            WHERE currid <> 0 AND (@Prefix IS NULL OR {column} LIKE @Prefix + '%' ESCAPE '\')
            ORDER BY {column}
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<MasterListItem>(new CommandDefinition(sql, new { Prefix = prefix }, cancellationToken: ct))).AsList();
    }

    public async Task<CurrencyMaster?> GetAsync(int id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT currid AS Id, currName AS Name, currCode AS Code, currSymbol AS Symbol, change AS Change,
                   fAccDecimal AS AccDecimal, fconvrate AS ConversionRate, CAST(currImage AS varbinary(max)) AS Image
            FROM fl_currency WHERE currid = @Id AND currid <> 0
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<CurrencyMaster>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("currencyname", name, excludeId, ct, idParameter: "@currid");

    public Task<bool> CodeExistsAsync(string code, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("currencyCode", code, excludeId, ct);

    public async Task<int> InsertAsync(CurrencyMaster currency, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(currency);
        p.Add("@currid", 0, DbType.Int32);  // SP assigns MAX+1
        p.Add("@fcurrencyid", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Insertcurrency", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fcurrencyid") ?? 0;
    }

    public async Task<int> UpdateAsync(CurrencyMaster currency, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(currency);
        p.Add("@currid", currency.Id, DbType.Int32);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Updatecurrency", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@status") ?? 0;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM fl_currency WHERE currid = @Id AND currid <> 0", new { Id = id }, cancellationToken: ct));
    }

    private static DynamicParameters WriteParameters(CurrencyMaster currency)
    {
        var p = new DynamicParameters();
        p.Add("@currName", currency.Name, DbType.AnsiString, size: 50);
        p.Add("@currCode", currency.Code, DbType.AnsiString, size: 50);
        p.Add("@currSymbol", currency.Symbol, DbType.AnsiString, size: 50);
        p.Add("@change", currency.Change, DbType.AnsiString, size: 50);
        p.Add("@fAccDecimal", currency.AccDecimal, DbType.Int32);
        p.Add("@fconvrate", currency.ConversionRate, DbType.Double);
        p.Add("@currImage", currency.Image ?? [], DbType.Binary, size: -1);
        return p;
    }
}
