using System.Data;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Common;

/// <summary>Helpers shared by the master repositories.</summary>
public static class MasterSql
{
    /// <summary>
    /// Runs one of the "...Exists"/"...ExistsCode" SPs (IUser.CheckDuplicate/CheckDuplicateCode).
    /// All share @master varchar(max), @fmid int, @status char(1) output ('Y' = taken by another row);
    /// the odd one out (currencyname) names the id parameter @currid.
    /// </summary>
    public static async Task<bool> ExistsAsync(this ICompanyConnectionFactory connections, string procedure, string value, int excludeId, CancellationToken ct, string idParameter = "@fmid")
    {
        var p = new DynamicParameters();
        p.Add("@master", value, DbType.AnsiString, size: -1);
        p.Add(idParameter, excludeId, DbType.Int32);
        p.Add("@status", dbType: DbType.AnsiStringFixedLength, size: 1, direction: ParameterDirection.Output);

        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("dbo." + procedure, p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<string?>("@status") == "Y";
    }

    /// <summary>Escapes LIKE wildcards; use with <c>LIKE @Prefix + '%' ESCAPE '\'</c>.</summary>
    public static string EscapeLike(string value) =>
        value.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_").Replace("[", @"\[");

    /// <summary>Parameters for a name/code prefix search; column names never come from user input.</summary>
    public static (string? Prefix, string Column) SearchArgs(string? text, MasterSearchField field, string nameColumn = "fname", string codeColumn = "fcode") =>
        (string.IsNullOrWhiteSpace(text) ? null : EscapeLike(text.Trim()),
         field == MasterSearchField.Code ? codeColumn : nameColumn);

    /// <summary>Timestamp/user parameters every Insert*/Update* SP takes.</summary>
    public static void AddAudit(this DynamicParameters p, int userId, DateTime now, bool includeCreation)
    {
        p.Add("@fuser", userId, DbType.Int32);
        p.Add("@flasteditdt", now.Date, DbType.Date);
        p.Add("@flastedittime", now, DbType.DateTime);
        if (includeCreation)
        {
            p.Add("@fcreationdt", now.Date, DbType.Date);
            p.Add("@fcreationtime", now, DbType.DateTime);
        }
    }
}
