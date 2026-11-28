using System.Collections.Concurrent;
using System.Data.Common;
using Dapper;

namespace Manishee.Data.Vouchers;

/// <summary>
/// Inserts full rows the way the desktop does: voucher tables have (almost) only NOT NULL columns without defaults,
/// so every column not given is written as the desktop's zero value (0, '', empty bytes, 1900-01-01), or NULL when nullable.
/// </summary>
internal static class TableWriter
{
    private sealed record Column(string Name, string Type, bool Identity, bool Nullable);

    private static readonly ConcurrentDictionary<string, IReadOnlyList<Column>> Columns = new(StringComparer.OrdinalIgnoreCase);

    public static async Task<IReadOnlyList<string>> ColumnNamesAsync(DbConnection conn, DbTransaction tx, string table, CancellationToken ct) =>
        (await ColumnsAsync(conn, tx, table, ct)).Select(c => c.Name).ToList();

    public static async Task<IReadOnlyList<(string Name, string Type)>> ColumnTypesAsync(DbConnection conn, DbTransaction tx, string table, CancellationToken ct) =>
        (await ColumnsAsync(conn, tx, table, ct)).Select(c => (c.Name, c.Type)).ToList();

    public static async Task InsertAsync(DbConnection conn, DbTransaction tx, string table, IReadOnlyDictionary<string, object?> values, CancellationToken ct)
    {
        var columns = (await ColumnsAsync(conn, tx, table, ct)).Where(c => !c.Identity).ToList();
        var p = new DynamicParameters();
        var names = new List<string>();
        for (var i = 0; i < columns.Count; i++)
        {
            var c = columns[i];
            names.Add($"[{c.Name}]");
            // Columns not given: NULL when nullable (as the desktop's SPs leave them), else the zero value.
            p.Add($"p{i}", values.TryGetValue(c.Name, out var v) ? v ?? ZeroOf(c.Type) : c.Nullable ? null : ZeroOf(c.Type));
        }
        var sql = $"INSERT INTO [{table}] ({string.Join(", ", names)}) VALUES ({string.Join(", ", Enumerable.Range(0, columns.Count).Select(i => "@p" + i))})";
        await conn.ExecuteAsync(new CommandDefinition(sql, p, tx, cancellationToken: ct));
    }

    /// <summary>INSERT INTO archive (common columns) SELECT ... FROM source WHERE ...; overrides replace selected values.</summary>
    public static async Task CopyAsync(DbConnection conn, DbTransaction tx, string source, string archive, string where, object args,
        IReadOnlyDictionary<string, string>? overrides, CancellationToken ct)
    {
        var src = (await ColumnsAsync(conn, tx, source, ct)).Select(c => c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var cols = (await ColumnsAsync(conn, tx, archive, ct)).Where(c => !c.Identity && src.Contains(c.Name)).Select(c => c.Name).ToList();
        var select = cols.Select(c => overrides is not null && overrides.TryGetValue(c, out var o) ? o : $"[{c}]");
        await conn.ExecuteAsync(new CommandDefinition(
            $"INSERT INTO [{archive}] ({string.Join(", ", cols.Select(c => $"[{c}]"))}) SELECT {string.Join(", ", select)} FROM [{source}] WHERE {where}",
            args, tx, cancellationToken: ct));
    }

    private static object ZeroOf(string type) => type switch
    {
        "int" or "smallint" or "tinyint" or "bigint" or "bit" => 0,
        "float" or "real" or "decimal" or "numeric" or "money" => 0d,
        "date" or "datetime" or "datetime2" or "smalldatetime" => new DateTime(1900, 1, 1),
        "image" or "varbinary" or "binary" => Array.Empty<byte>(),
        _ => ""
    };

    private static async Task<IReadOnlyList<Column>> ColumnsAsync(DbConnection conn, DbTransaction tx, string table, CancellationToken ct)
    {
        var key = conn.Database + "|" + table;
        if (Columns.TryGetValue(key, out var cached))
            return cached;
        var rows = (await conn.QueryAsync<Column>(new CommandDefinition(
            "SELECT c.name AS Name, type_name(c.user_type_id) AS Type, c.is_identity AS [Identity], c.is_nullable AS Nullable FROM sys.columns c WHERE c.object_id = OBJECT_ID(@T) ORDER BY c.column_id",
            new { T = "dbo." + table }, tx, cancellationToken: ct))).ToList();
        if (rows.Count == 0)
            throw new InvalidOperationException($"Table {table} not found.");
        Columns[key] = rows;
        return rows;
    }
}
