using System.Data;
using Dapper;
using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Masters;

/// <summary>Replaces the Payment Terms methods of IUser/UserClass (IUser.cs:1909-2150).</summary>
public interface IPaymentTermRepository : IMasterRepository<PaymentTerm>;

public sealed class PaymentTermRepository : IPaymentTermRepository
{
    private readonly ICompanyConnectionFactory _connections;

    public PaymentTermRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public async Task<IReadOnlyList<MasterListItem>> ListAsync(string? search, MasterSearchField field, CancellationToken ct = default)
    {
        // fl_paymentterms instead of flview_paymentterms, which hides inactive terms.
        var (prefix, column) = MasterSql.SearchArgs(search, field);
        var sql = $"""
            SELECT fmasterid AS Id, fname AS Name, fcode AS Code,
                   CAST(CASE WHEN fstatus <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive,
                   CAST(fcreditdays AS varchar(12)) AS Detail
            FROM fl_paymentterms
            WHERE fmasterid <> 0 AND (@Prefix IS NULL OR {column} LIKE @Prefix + '%' ESCAPE '\')
            ORDER BY {column}
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<MasterListItem>(new CommandDefinition(sql, new { Prefix = prefix }, cancellationToken: ct))).AsList();
    }

    public async Task<PaymentTerm?> GetAsync(int id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT fmasterid AS Id, fseqid AS SeqId, fname AS Name, fcode AS Code, fcreditdays AS CreditDays,
                   CAST(CASE WHEN fstatus <> 0 THEN 1 ELSE 0 END AS bit) AS IsActive
            FROM fl_paymentterms WHERE fmasterid = @Id AND fmasterid <> 0
            """;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<PaymentTerm>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("PaymentTermsMasterExists", name, excludeId, ct);

    public Task<bool> CodeExistsAsync(string code, int excludeId, CancellationToken ct = default) =>
        _connections.ExistsAsync("PaymentTermsmasterExistsCode", code, excludeId, ct);

    public async Task<int> InsertAsync(PaymentTerm term, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(term);
        p.Add("@fmasid", 0, DbType.Int32);
        p.Add("@fdiscount", 0d, DbType.Double);  // not on the form; desktop always sends 0
        p.Add("@ftermtype", 0, DbType.Int32);
        p.AddAudit(userId, now, includeCreation: true);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertPaymentTerms", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }

    public async Task<int> UpdateAsync(PaymentTerm term, int userId, DateTime now, CancellationToken ct = default)
    {
        var p = WriteParameters(term);
        p.Add("@fmasterid", term.Id, DbType.Int32);
        p.AddAudit(userId, now, includeCreation: false);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo.UpdatePaymentTerms", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@status") ?? 0;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition(
            "DELETE FROM fl_paymentterms WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    private static DynamicParameters WriteParameters(PaymentTerm term)
    {
        var p = new DynamicParameters();
        p.Add("@fseqid", term.SeqId, DbType.Int32);
        p.Add("@fname", term.Name, DbType.AnsiString, size: 100);
        p.Add("@fcode", term.Code, DbType.AnsiString, size: 50);
        p.Add("@fgrpid", 0, DbType.Int32);
        p.Add("@fcreditdays", term.CreditDays, DbType.Int32);
        p.Add("@fstatus", term.IsActive ? 1 : 0, DbType.Int32);
        return p;
    }
}
