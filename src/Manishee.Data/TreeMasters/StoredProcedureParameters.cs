using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;
using Dapper;

namespace Manishee.Data.TreeMasters;

/// <summary>
/// Builds Dapper parameters for the family's Insert*/Update* SPs from their real signatures
/// (sys.parameters), filling each one from a column-keyed value map. The SPs take 55-63 parameters
/// that differ slightly per family member; reading the signature keeps one code path for all of them.
/// </summary>
internal static class StoredProcedureParameters
{
    private sealed record ProcParam(string Name, string Type, int MaxLength, bool IsOutput);

    private static readonly ConcurrentDictionary<(string Database, string Proc), IReadOnlyList<ProcParam>> Cache = new();

    /// <summary>SP parameter names that differ from the master-table column they write.</summary>
    private static readonly Dictionary<string, string> ColumnAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ftaxpayertype"] = "ftypeoftexpayer",
        ["freffermobileno"] = "freffernamemobileno",
        ["fcustsource"] = "fcustomersource"
    };

    public static async Task<(DynamicParameters Parameters, string? OutputName)> BuildAsync(
        DbConnection conn, DbTransaction? tx, string proc, IReadOnlyDictionary<string, object?> values, byte[] defaultImage, DateTime now)
    {
        var signature = await GetAsync(conn, tx, proc);
        var p = new DynamicParameters();
        string? output = null;

        foreach (var param in signature)
        {
            var (dbType, size) = Map(param);
            if (param.IsOutput)
            {
                p.Add(param.Name, dbType: dbType, size: size, direction: ParameterDirection.Output);
                output ??= param.Name;
                continue;
            }

            var key = param.Name.TrimStart('@');
            if (!values.TryGetValue(key, out var value) && ColumnAliases.TryGetValue(key, out var column))
                values.TryGetValue(column, out value);

            p.Add(param.Name, Coerce(value, dbType, defaultImage, now), dbType, size: size);
        }
        return (p, output);
    }

    private static async Task<IReadOnlyList<ProcParam>> GetAsync(DbConnection conn, DbTransaction? tx, string proc)
    {
        var key = (conn.Database, proc);
        if (Cache.TryGetValue(key, out var cached))
            return cached;

        const string sql = """
            SELECT p.name AS Name, TYPE_NAME(p.user_type_id) AS Type, CAST(p.max_length AS int) AS MaxLength, p.is_output AS IsOutput
            FROM sys.parameters p WHERE p.object_id = OBJECT_ID(@Proc) ORDER BY p.parameter_id
            """;
        var list = (await conn.QueryAsync<ProcParam>(sql, new { Proc = "dbo." + proc }, tx)).AsList();
        if (list.Count == 0)
            throw new InvalidOperationException($"Stored procedure dbo.{proc} was not found.");
        return Cache[key] = list;
    }

    private static (DbType Type, int? Size) Map(ProcParam p) => p.Type.ToLowerInvariant() switch
    {
        "varchar" or "char" => (DbType.AnsiString, p.MaxLength < 0 ? -1 : p.MaxLength),
        "nvarchar" or "nchar" => (DbType.String, p.MaxLength < 0 ? -1 : p.MaxLength / 2),
        "int" => (DbType.Int32, null),
        "bigint" => (DbType.Int64, null),
        "bit" => (DbType.Boolean, null),
        "float" => (DbType.Double, null),
        "decimal" or "numeric" or "money" => (DbType.Decimal, null),
        "date" => (DbType.Date, null),
        "datetime" or "smalldatetime" or "datetime2" => (DbType.DateTime, null),
        "image" or "varbinary" => (DbType.Binary, -1),
        _ => (DbType.String, -1)
    };

    private static object Coerce(object? value, DbType type, byte[] defaultImage, DateTime now)
    {
        if (value is null or DBNull)
            return type switch
            {
                DbType.AnsiString or DbType.String => "",
                DbType.Date or DbType.DateTime => now,
                DbType.Binary => defaultImage,
                DbType.Boolean => false,
                _ => 0
            };

        return type switch
        {
            DbType.AnsiString or DbType.String => Convert.ToString(value) ?? "",
            DbType.Int32 => Convert.ToInt32(value),
            DbType.Int64 => Convert.ToInt64(value),
            DbType.Double => Convert.ToDouble(value),
            DbType.Decimal => Convert.ToDecimal(value),
            DbType.Boolean => Convert.ToBoolean(value),
            DbType.Date or DbType.DateTime => Convert.ToDateTime(value),
            _ => value
        };
    }
}
