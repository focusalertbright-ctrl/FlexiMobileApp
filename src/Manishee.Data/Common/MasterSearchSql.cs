using System.Data.Common;
using Dapper;
using Manishee.Domain.Masters;

namespace Manishee.Data.Common;

/// <summary>
/// Master Settings › Search by Name / Code: fcustomer in row 0 of each master's settings table (1 = by code), as the
/// desktop's CustomerSearch / ProductSearch / CostcenterSearch / ShiptoSearch / WarehouseSearch procedures read it.
/// </summary>
public static class MasterSearchSql
{
    public static string SettingsTable(SearchMaster master) => master switch
    {
        SearchMaster.Account => "fl_customermastersettings",
        SearchMaster.Product => "fl_productmastersettings",
        SearchMaster.CostCenter => "fl_costcentermastersettings",
        SearchMaster.ShipTo => "fl_shipTomastersettings",
        _ => "fl_warehousemastersettings"
    };

    /// <summary>"1 when this master searches by code" as a SQL expression (any stored type).</summary>
    public static string ByCodeSql(SearchMaster master) =>
        $"(SELECT CASE WHEN LTRIM(RTRIM(CAST(MAX(fcustomer) AS varchar(10)))) = '1' THEN 1 ELSE 0 END FROM {SettingsTable(master)} WHERE fmasterid = 0)";

    /// <summary>All five settings in one query.</summary>
    public static async Task<MasterSearchModes> ModesAsync(DbConnection conn, CancellationToken ct, DbTransaction? tx = null)
    {
        var sql = "SELECT " + string.Join(", ", Enum.GetValues<SearchMaster>().Select(m => $"{ByCodeSql(m)} AS {m}"));
        var row = await conn.QuerySingleAsync<(int Account, int Product, int CostCenter, int ShipTo, int Warehouse)>(
            new CommandDefinition(sql, transaction: tx, cancellationToken: ct));
        return new MasterSearchModes(row.Account == 1, row.Product == 1, row.CostCenter == 1, row.ShipTo == 1, row.Warehouse == 1);
    }

    /// <summary>
    /// A list item's text in SQL: "Code (Name)" when the master searches by code and the row has a code, else the name.
    /// <paramref name="name"/> / <paramref name="code"/> are column expressions from the caller's own SQL.
    /// </summary>
    public static string TextSql(bool byCode, string name, string code) => byCode
        ? $"CASE WHEN LTRIM(RTRIM(ISNULL({code}, ''))) = '' THEN LTRIM(RTRIM(ISNULL({name}, ''))) ELSE LTRIM(RTRIM({code})) + ' (' + LTRIM(RTRIM(ISNULL({name}, ''))) + ')' END"
        : $"LTRIM(RTRIM(ISNULL({name}, '')))";

    /// <summary>The ORDER BY expression: by code (rows without one after, by name) or by name.</summary>
    public static string OrderSql(bool byCode, string name, string code) => byCode
        ? $"CASE WHEN LTRIM(RTRIM(ISNULL({code}, ''))) = '' THEN 1 ELSE 0 END, {code}, {name}"
        : name;
}
