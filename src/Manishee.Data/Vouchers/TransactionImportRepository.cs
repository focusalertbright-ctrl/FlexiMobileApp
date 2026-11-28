using System.Data;
using System.Data.Common;
using Dapper;
using Manishee.Data.Connections;

namespace Manishee.Data.Vouchers;

/// <summary>
/// Names to ids the way frm_transaction_import looks them up (GetMasterIdUsingName: "where fname = '...'", the database's
/// case-insensitive collation; the first match wins).
/// </summary>
public sealed class TransactionImportLookups
{
    /// <summary>GetVoucherTypeUsingName: fl_vouchertypes.fvoucherabr.</summary>
    public required IReadOnlyDictionary<string, int> VoucherTypes { get; init; }
    public required IReadOnlyDictionary<string, int> FinancialYears { get; init; }
    public required IReadOnlyDictionary<string, int> Products { get; init; }
    public required IReadOnlyDictionary<string, int> Units { get; init; }

    /// <summary>fl_customermaster: the Debitacc / CreditAcc columns.</summary>
    public required IReadOnlyDictionary<string, int> Accounts { get; init; }
    public required IReadOnlyDictionary<string, int> CostCenters { get; init; }
    public required IReadOnlyDictionary<string, int> Warehouses { get; init; }
    public required IReadOnlyDictionary<string, int> Taxes { get; init; }

    /// <summary>GetCurrencyIdMaster: fl_currency.currName.</summary>
    public required IReadOnlyDictionary<string, int> Currencies { get; init; }

    /// <summary>LoadConversionForCurrency: fl_currency.fconvrate.</summary>
    public required IReadOnlyDictionary<int, double> CurrencyRates { get; init; }

    /// <summary>GetCurrencyId: the first currency (currid &lt;&gt; 0), for stock vouchers without one.</summary>
    public required int FirstCurrency { get; init; }

    /// <summary>GetFinFromYear: Year(fstdate) per financial year.</summary>
    public required IReadOnlyDictionary<int, int> YearStarts { get; init; }

    /// <summary>fl_inventorysettings.fenablewarehousestock.</summary>
    public required bool WarehouseWiseStock { get; init; }
}

/// <summary>The voucher type's transaction settings and signs the import reads (Gettransactionsettings, GetVoucherTypeDetails).</summary>
public sealed record TransactionImportTypeSettings(int DebitGroup, int CreditGroup, bool UpdateFinance, string AccountSign, string InventorySign);

/// <summary>A product's units (flview_unitlist: the unit's column, funit1 … funit6) and fl_unitconversion's base unit and rates.</summary>
public sealed class TransactionImportProduct
{
    public int BaseUnit { get; init; }

    /// <summary>Unit id → its fl_unitconversion column (funit1 … funit6).</summary>
    public required IReadOnlyDictionary<int, string> UnitColumns { get; init; }

    /// <summary>funit4rate … funit6rate by column name.</summary>
    public required IReadOnlyDictionary<string, double> Rates { get; init; }
}

/// <summary>An account's AccType (flview_accountmaster) and state (fl_customermaster.fstate, LoadPlaceOfSupply).</summary>
public sealed record TransactionImportAccount(int AccountType, int State);

/// <summary>One fl_data row of an imported voucher (btn_save_Click_1's Insertfl_data call).</summary>
public sealed class TransactionImportLineWrite
{
    public DateTime Date { get; init; }
    public DateTime DueDate { get; init; }
    public int DebitAccount { get; init; }
    public int CreditAccount { get; init; }
    public int State { get; init; }
    public int ProductId { get; init; }
    public int CostCenterId { get; init; }
    public int WarehouseId { get; init; }
    public bool UpdateFinance { get; init; }
    public int TaxId { get; init; }
    public int UnitId { get; init; }
    public double Conversion { get; init; }
    public int BaseUnit { get; init; }
    public double Quantity { get; init; }
    public double Quantity2 { get; init; }
    public double PostQuantity { get; init; }
    public double Rate { get; init; }
    public double Gross { get; init; }

    /// <summary>fl_screendata columns (TransactionImportColumns.ScreenDataColumns).</summary>
    public required IReadOnlyDictionary<string, double> Screen { get; init; }

    /// <summary>fextra1 … fextra15 cells given.</summary>
    public required IReadOnlyDictionary<string, string> Extras { get; init; }
}

/// <summary>An imported voucher: its header (from its first line) and lines in the sheet's order.</summary>
public sealed class TransactionImportVoucherWrite
{
    public int Type { get; init; }
    public int FinancialYearId { get; init; }
    public required string Number { get; init; }
    public int CurrencyId { get; init; }
    public double ExchangeRate { get; init; }

    /// <summary>The first line's Update Stock: every line of the voucher keeps it (element.updatestock).</summary>
    public bool UpdateStock { get; init; }
    public string CustomerOrderNo { get; init; } = "";
    public DateTime CustomerOrderDate { get; init; }
    public int UserId { get; init; }
    public int RoleId { get; init; }
    public DateTime Now { get; init; }
    public required string Version { get; init; }
    public required string ComputerName { get; init; }

    /// <summary>fcustom1 … fcustom30 cells given (fl_customheaderN).</summary>
    public required IReadOnlyDictionary<string, string> Custom { get; init; }

    /// <summary>fscreenper / fscreenvalue / fscreenAccpost 0-16 cells given (fl_screenfooter).</summary>
    public required IReadOnlyDictionary<string, string> Footer { get; init; }
    public required IReadOnlyList<TransactionImportLineWrite> Lines { get; init; }
}

public enum TransactionImportSaveOutcome { Saved, AlreadyExists, Failed }

/// <summary>Data side of Admin › Transaction Import (frm_transaction_import).</summary>
public interface ITransactionImportRepository
{
    Task<TransactionImportLookups> LookupsAsync(CancellationToken ct = default);
    Task<TransactionImportTypeSettings> TypeSettingsAsync(int voucherType, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, TransactionImportProduct>> ProductsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, TransactionImportAccount>> AccountsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default);

    /// <summary>
    /// LoadChainGroupForTransactionImport: the accounts (not groups) under the settings' group at any depth; when the setting
    /// is an account rather than a group, under that account's group.
    /// </summary>
    Task<IReadOnlySet<int>> GroupAccountsAsync(int setting, CancellationToken ct = default);

    /// <summary>GetheaderID: the voucher's fl_header id, 0 when it is not saved yet.</summary>
    Task<int> HeaderIdAsync(int voucherType, int financialYearId, string number, CancellationToken ct = default);

    /// <summary>
    /// One voucher's header, custom header, attachments, footer, account postings and lines in a transaction (the desktop
    /// deletes what it wrote when a step fails: DeleteUnsavedVoucher). Lines are stored with fsuspendflg 3 (transaction import).
    /// </summary>
    Task<TransactionImportSaveOutcome> SaveAsync(TransactionImportVoucherWrite voucher, CancellationToken ct = default);
}

public sealed class TransactionImportRepository(ICompanyConnectionFactory connections) : ITransactionImportRepository
{
    /// <summary>fl_data.fsuspendflg of an imported line.</summary>
    public const int ImportedStatus = 3;

    public async Task<TransactionImportLookups> LookupsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        async Task<IReadOnlyDictionary<string, int>> Names(string sql)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var (name, id) in await conn.QueryAsync<(string?, int)>(new CommandDefinition(sql, cancellationToken: ct)))
                map.TryAdd(Key(name), id);
            return map;
        }
        string Master(string table) => $"SELECT fname, fmasterid FROM {table} ORDER BY fmasterid";

        return new TransactionImportLookups
        {
            VoucherTypes = await Names("SELECT fvoucherabr, fvouchertype FROM fl_vouchertypes ORDER BY fvouchertype"),
            FinancialYears = await Names(Master("fl_finacialyear")),
            Products = await Names(Master("fl_productmaster")),
            Units = await Names(Master("fl_unitsmaster")),
            Accounts = await Names(Master("fl_customermaster")),
            CostCenters = await Names(Master("fl_costcentermaster")),
            Warehouses = await Names(Master("fl_warehouse")),
            Taxes = await Names(Master("fl_taxmaster")),
            Currencies = await Names("SELECT currName, currid FROM fl_currency ORDER BY currid"),
            CurrencyRates = (await conn.QueryAsync<(int Id, double Rate)>(new CommandDefinition(
                "SELECT currid, CAST(ISNULL(fconvrate, 0) AS float) FROM fl_currency", cancellationToken: ct))).DistinctBy(r => r.Id).ToDictionary(r => r.Id, r => r.Rate),
            FirstCurrency = await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
                "SELECT TOP 1 currid FROM fl_currency WHERE currid <> 0 ORDER BY currid", cancellationToken: ct)) ?? 0,
            YearStarts = (await conn.QueryAsync<(int Id, int Year)>(new CommandDefinition(
                "SELECT fmasterid, YEAR(fstdate) FROM fl_finacialyear WHERE fstdate IS NOT NULL", cancellationToken: ct))).DistinctBy(r => r.Id).ToDictionary(r => r.Id, r => r.Year),
            WarehouseWiseStock = (await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
                "SELECT TOP 1 fenablewarehousestock FROM fl_inventorysettings", cancellationToken: ct)) ?? 0) == 1
        };
    }

    /// <summary>SQL Server compares names ignoring trailing spaces.</summary>
    public static string Key(string? name) => (name ?? "").TrimEnd();

    public async Task<TransactionImportTypeSettings> TypeSettingsAsync(int voucherType, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var settings = await conn.QueryFirstOrDefaultAsync<(string? Debit, string? Credit, string? Finance)>(new CommandDefinition("""
            SELECT CAST(fdebitAccdef AS varchar(20)), CAST(fcreditAccdef AS varchar(20)), CAST(fupdatefinance AS varchar(20))
            FROM fl_salesinvoicetransactionsettings WHERE fvoucherindex = @Type
            """, new { Type = voucherType }, cancellationToken: ct));
        var signs = await conn.QueryFirstOrDefaultAsync<(string? Account, string? Inventory)>(new CommandDefinition(
            "SELECT AccountSign, InventorySign FROM fl_vouchertypes WHERE fvouchertype = @Type", new { Type = voucherType }, cancellationToken: ct));
        static int Int(string? s) => int.TryParse(s?.Trim(), out var n) ? n : 0;
        return new TransactionImportTypeSettings(Int(settings.Debit), Int(settings.Credit), settings.Finance?.Trim() == "1",
            signs.Account?.Trim() ?? "", signs.Inventory?.Trim() ?? "");
    }

    public async Task<IReadOnlyDictionary<int, TransactionImportProduct>> ProductsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
    {
        var result = new Dictionary<int, TransactionImportProduct>();
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        foreach (var chunk in ids.Where(i => i != 0).Distinct().Chunk(1000))
        {
            // GetUnitProduct: flview_unitlist's Name is the unit's fl_unitconversion column (funit1 … funit6).
            var units = (await conn.QueryAsync<(int Product, int Unit, string? Column)>(new CommandDefinition(
                "SELECT ProductId, Unit, MAX(Name) FROM flview_unitlist WHERE ProductId IN @Ids GROUP BY ProductId, Unit",
                new { Ids = chunk }, cancellationToken: ct))).ToLookup(u => u.Product);
            var conversions = (await conn.QueryAsync<(int Product, int Base, double R4, double R5, double R6)>(new CommandDefinition("""
                SELECT fproductid, ISNULL(funit1, 0), CAST(ISNULL(funit4rate, 0) AS float), CAST(ISNULL(funit5rate, 0) AS float), CAST(ISNULL(funit6rate, 0) AS float)
                FROM fl_unitconversion WHERE fproductid IN @Ids
                """, new { Ids = chunk }, cancellationToken: ct))).DistinctBy(c => c.Product).ToDictionary(c => c.Product);
            foreach (var id in chunk)
            {
                conversions.TryGetValue(id, out var c);
                result[id] = new TransactionImportProduct
                {
                    BaseUnit = c.Base,
                    UnitColumns = units[id].DistinctBy(u => u.Unit).ToDictionary(u => u.Unit, u => u.Column?.Trim() ?? ""),
                    Rates = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase) { ["funit4"] = c.R4, ["funit5"] = c.R5, ["funit6"] = c.R6 }
                };
            }
        }
        return result;
    }

    public async Task<IReadOnlyDictionary<int, TransactionImportAccount>> AccountsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
    {
        var result = new Dictionary<int, TransactionImportAccount>();
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        foreach (var chunk in ids.Where(i => i != 0).Distinct().Chunk(1000))
            foreach (var a in await conn.QueryAsync<(int Id, int Type, int State)>(new CommandDefinition("""
                SELECT c.fmasterid, ISNULL((SELECT TOP 1 v.AccType FROM flview_accountmaster v WHERE v.mid = c.fmasterid), 0), ISNULL(c.fstate, 0)
                FROM fl_customermaster c WHERE c.fmasterid IN @Ids
                """, new { Ids = chunk }, cancellationToken: ct)))
                result.TryAdd(a.Id, new TransactionImportAccount(a.Type, a.State));
        return result;
    }

    public async Task<IReadOnlySet<int>> GroupAccountsAsync(int setting, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // LoadChainGroupCount / LoadChainGroupGrpid: a group setting is the group itself, an account setting its group.
        var (isGroup, parent) = await conn.QueryFirstOrDefaultAsync<(int, int)>(new CommandDefinition(
            "SELECT ISNULL(GrpChk, 0), ISNULL(Grpid, 0) FROM flview_accountmaster WHERE mid = @Id", new { Id = setting }, cancellationToken: ct));
        var group = isGroup != 0 ? setting : parent;
        var ids = await conn.QueryAsync<int>(new CommandDefinition("""
            WITH t AS (
                SELECT fmasterid, fIsGrp FROM fl_customermaster WHERE fgrpid = @G AND fmasterid <> @G
                UNION ALL
                SELECT c.fmasterid, c.fIsGrp FROM fl_customermaster c JOIN t ON c.fgrpid = t.fmasterid WHERE c.fmasterid <> c.fgrpid)
            SELECT DISTINCT fmasterid FROM t WHERE fIsGrp = 0
            OPTION (MAXRECURSION 200)
            """, new { G = group }, cancellationToken: ct));
        return ids.ToHashSet();
    }

    public async Task<int> HeaderIdAsync(int voucherType, int financialYearId, string number, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await HeaderIdAsync(conn, null, voucherType, financialYearId, number, ct);
    }

    private static async Task<int> HeaderIdAsync(DbConnection conn, DbTransaction? tx, int voucherType, int financialYearId, string number, CancellationToken ct) =>
        await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            "SELECT TOP 1 hid FROM fl_header WHERE vno = @No AND vind = @Type AND ffinid = @Year ORDER BY hid",
            new { No = number, Type = voucherType, Year = financialYearId }, tx, cancellationToken: ct)) ?? 0;

    public async Task<TransactionImportSaveOutcome> SaveAsync(TransactionImportVoucherWrite v, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        try
        {
            // The same locks as a voucher save: one writer per voucher type and year, and fl_data ids taken one at a time.
            await conn.ExecuteAsync(new CommandDefinition(
                "EXEC sp_getapplock @Resource = @R, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 30000",
                new { R = $"manishee-voucher-{v.Type}-{v.FinancialYearId}" }, tx, cancellationToken: ct));
            await conn.ExecuteAsync(new CommandDefinition(
                "EXEC sp_getapplock @Resource = 'manishee-fl_data', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 30000",
                transaction: tx, cancellationToken: ct));

            if (await HeaderIdAsync(conn, tx, v.Type, v.FinancialYearId, v.Number, ct) > 0)
            {
                await tx.RollbackAsync(ct);
                return TransactionImportSaveOutcome.AlreadyExists;
            }

            var hid = await InsertHeaderAsync(conn, tx, v, ct);
            if (hid <= 0)
            {
                await tx.RollbackAsync(ct);
                return TransactionImportSaveOutcome.Failed;
            }

            await InsertGivenAsync(conn, tx, $"fl_customheader{v.Type}", "fcustomid", hid, CustomColumns, v.Custom, ct);
            var ph = VoucherWriteRepository.DesktopPlaceholderImage;
            await TableWriter.InsertAsync(conn, tx, "fl_attachheader", new Dictionary<string, object?>
            {
                ["fattid"] = hid, ["fimage1"] = ph, ["fimage2"] = ph, ["fimage3"] = ph, ["fimage4"] = ph, ["fimage5"] = ph
            }, ct);
            await InsertGivenAsync(conn, tx, "fl_screenfooter", "fscreenid", hid, FooterColumns, v.Footer, ct);
            // fval0accts … fval54accts: the grid has none of them, so all '0'.
            await TableWriter.InsertAsync(conn, tx, "fl_headerpost", new Dictionary<string, object?> { ["fhid"] = hid }, ct);

            var screenColumns = (await TableWriter.ColumnNamesAsync(conn, tx, "fl_screendata", ct)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var extraTable = $"fl_extrabody{v.Type}";
            for (var i = 0; i < v.Lines.Count; i++)
            {
                var line = v.Lines[i];
                var bid = await InsertLineAsync(conn, tx, v, line, i == 0 ? 0 : 1, hid, ct);
                if (bid <= 0)
                {
                    await tx.RollbackAsync(ct);
                    return TransactionImportSaveOutcome.Failed;
                }
                var screen = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase) { ["fscreenid"] = bid };
                foreach (var (column, value) in line.Screen)
                    if (screenColumns.Contains(column))
                        screen[column] = value;
                await TableWriter.InsertAsync(conn, tx, "fl_screendata", screen, ct);
                await InsertGivenAsync(conn, tx, extraTable, "feid", bid, ExtraColumns, line.Extras, ct);
            }

            await tx.CommitAsync(ct);
            return TransactionImportSaveOutcome.Saved;
        }
        catch (DbException)
        {
            // As the desktop's "Save Failed": nothing of the voucher stays.
            await tx.RollbackAsync(CancellationToken.None);
            return TransactionImportSaveOutcome.Failed;
        }
    }

    /// <summary>
    /// insertcustomheader / InsertScreenFooter / insertextra: every listed column the table has, the cell given as text SQL
    /// Server converts to the column's type, or the desktop's '' / '0' for an empty one (also in nullable columns).
    /// </summary>
    private static async Task InsertGivenAsync(DbConnection conn, DbTransaction tx, string table, string idColumn, int id,
        IEnumerable<string> listed, IReadOnlyDictionary<string, string> cells, CancellationToken ct)
    {
        var types = (await TableWriter.ColumnTypesAsync(conn, tx, table, ct)).ToDictionary(c => c.Name, c => c.Type, StringComparer.OrdinalIgnoreCase);
        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase) { [idColumn] = id };
        foreach (var column in listed)
        {
            if (!types.TryGetValue(column, out var type))
                continue;
            values[column] = cells.TryGetValue(column, out var value) && value.Length > 0 ? value : type switch
            {
                "int" or "smallint" or "tinyint" or "bigint" or "bit" => 0,
                "float" or "real" or "decimal" or "numeric" or "money" => 0d,
                "date" or "datetime" or "datetime2" or "smalldatetime" => new DateTime(1900, 1, 1),
                _ => ""
            };
        }
        await TableWriter.InsertAsync(conn, tx, table, values, ct);
    }

    private static readonly string[] CustomColumns = Enumerable.Range(1, 30).Select(i => $"fcustom{i}").ToArray();
    private static readonly string[] ExtraColumns = Enumerable.Range(1, 15).Select(i => $"fextra{i}").ToArray();
    private static readonly string[] FooterColumns =
        Enumerable.Range(0, 17).SelectMany(i => new[] { $"fscreenper{i}", $"fscreenvalue{i}", $"fscreenAccpost{i}" }).ToArray();

    private static async Task<int> InsertHeaderAsync(DbConnection conn, DbTransaction tx, TransactionImportVoucherWrite v, CancellationToken ct)
    {
        // insertheader(version, 0 items, currency, user, role, 0 …, type, number, 0 …, gross / taxable / total 0, …, year, order no / date).
        var p = new DynamicParameters();
        p.Add("@Version", v.Version);
        p.Add("@Nofitems", 0);
        p.Add("@fcurrency", v.CurrencyId);
        p.Add("@fuserid", v.UserId);
        p.Add("@frole", v.RoleId);
        p.Add("@creationdate", v.Now.Date, DbType.Date);
        p.Add("@creationtime", v.Now, DbType.DateTime);
        p.Add("@lasteditdate", v.Now.Date, DbType.Date);
        p.Add("@lastedittime", v.Now, DbType.DateTime);
        foreach (var n in new[] { "@authorflag1", "@authorflag2", "@authorflag3", "@appr0", "@appr1", "@appr2", "@appr3", "@appr4", "@appr5", "@fscreeno", "@isprint", "@printlayoutno" })
            p.Add(n, 0);
        p.Add("@vind", v.Type);
        p.Add("@vno", v.Number);
        p.Add("@fgross", 0d);
        p.Add("@ftaxable", 0d);
        p.Add("@finvoicetot", 0d);
        p.Add("@Computername", v.ComputerName);
        p.Add("@ffinid", v.FinancialYearId);
        p.Add("@fcustomerorderno", v.CustomerOrderNo);
        p.Add("@fcustomerorderdate", v.CustomerOrderDate.Date, DbType.Date);
        p.Add("@hid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Insertheader", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@hid") ?? 0;
    }

    /// <summary>Insertfl_data with btn_save_Click_1's values; returns the line's fbid.</summary>
    private static async Task<int> InsertLineAsync(DbConnection conn, DbTransaction tx, TransactionImportVoucherWrite v, TransactionImportLineWrite l,
        int firstRowFlag, int hid, CancellationToken ct)
    {
        var p = new DynamicParameters();
        p.Add("@fbyid", 1);
        p.Add("@fseqid", 0);
        p.Add("@fcompid", 0);
        p.Add("@ffinid", v.FinancialYearId);
        p.Add("@fvchindex", v.Type);
        p.Add("@fvoucherno", v.Number);
        p.Add("@fdate", l.Date.ToString("yyyy-MM-dd"));
        p.Add("@fduedate", l.DueDate.ToString("yyyy-MM-dd"));
        p.Add("@fdebitacc", l.DebitAccount);
        p.Add("@fcreditacc", l.CreditAccount);
        p.Add("@fdebitamount", 0d);
        p.Add("@fcreditamount", 0d);
        p.Add("@fshipto", 0);
        p.Add("@facctype", 0);
        p.Add("@ftaxpayer", 0);
        p.Add("@fbusinesstype", 0);
        p.Add("@fstate", l.State);
        p.Add("@flimit", 0d);
        p.Add("@fcreddays", 0);
        p.Add("@fprodid", l.ProductId);
        p.Add("@ffirstrowflag", firstRowFlag);
        foreach (var n in new[] { "@fprodtype", "@fprodcategory", "@fvaluationmethod", "@fpricebookid" })
            p.Add(n, 0);
        p.Add("@fcostcenter", l.CostCenterId);
        p.Add("@fwarehouse", l.WarehouseId);
        foreach (var n in new[] { "@fpaymentterms", "@fcounter", "@fbrand", "@fagent", "@fprodloc", "@fsalesman", "@fmedicalcategory", "@fschedule",
                     "@fpharmacology", "@fformulation", "@fmanufacturer" })
            p.Add(n, 0);
        for (var i = 0; i <= 10; i++)
            p.Add($"@ftag{i}", 0);
        p.Add("@flink", 0);
        for (var i = 1; i <= 9; i++)
            p.Add($"@flink{i}", 0);
        p.Add("@fbilloff", 0);
        p.Add("@ffinupdate", l.UpdateFinance ? 1 : 0);
        p.Add("@finvupdate", v.UpdateStock ? 1 : 0);
        p.Add("@fsuspendflg", ImportedStatus);
        p.Add("@fschemeid", 0);
        p.Add("@fserialnoid", null, DbType.Int32);
        p.Add("@freservid", null, DbType.Int32);
        p.Add("@freservflag", 0);
        p.Add("@fexchangrate", v.ExchangeRate);
        p.Add("@fmakerecipt", 0);
        for (var i = 1; i <= 15; i++)
            p.Add($"@faddition{i}", 0);
        p.Add("@ftax", l.TaxId);
        p.Add("@funit", l.UnitId);
        p.Add("@fconv", l.Conversion);
        p.Add("@fbaseunit", l.BaseUnit);
        p.Add("@fqty", l.Quantity);
        p.Add("@fqty2", l.Quantity2);
        p.Add("@fpostqty", l.PostQuantity);
        p.Add("@ffreeQty", 0d);
        p.Add("@fmrp", 0d);
        p.Add("@fisinclusivetax", 0);
        p.Add("@frate", l.Rate);
        p.Add("@fgross", l.Gross);
        foreach (var n in new[] { "@fcustomid", "@fscreenid", "@fcustombid", "@fbatchid" })
            p.Add(n, 0);
        p.Add("@fhid", hid);
        p.Add("@fcreatedate", v.Now, DbType.DateTime);
        p.Add("@fstockvalue", 0d);
        p.Add("@favgrate", 0d);
        p.Add("@fbid", 0);
        p.Add("@fmaxbid", 0);
        p.Add("@frid", 0);
        p.Add("@fbodyid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        p.Add("@return", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Insertfl_data", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        // The desktop reads the return value; the output carries the same id.
        var id = p.Get<int?>("@return") ?? 0;
        return id > 0 ? id : p.Get<int?>("@fbodyid") ?? 0;
    }
}
