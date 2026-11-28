using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;

namespace Manishee.Data.Common;

/// <summary>
/// Dropdown sources. Replaces ICommonFunctions.LoadState/LoadCountry/LoadCity and Isales_man.LoadArea.
/// State/country/city lists come from the *search views, which list active rows only, as on the desktop.
/// </summary>
public interface ILookupRepository
{
    Task<IReadOnlyList<LookupItem>> StatesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> CountriesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> CitiesAsync(CancellationToken ct = default);

    /// <summary>Each city's state (fl_city.fstate), by city id: choosing a city selects its state (GetStateUsingCity).</summary>
    Task<IReadOnlyDictionary<int, int>> CityStatesAsync(CancellationToken ct = default);

    Task<IReadOnlyList<LookupItem>> AreasAsync(CancellationToken ct = default);

    // Account-profile dropdowns (ICommonFunctions.Loadaccountype / Loadtaxpayer / Loadbusinesstype / Loadpaymentterms / Loadaccountmaster)
    Task<IReadOnlyList<LookupItem>> AccountTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> TaxpayersAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> BusinessTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> PaymentTermsAsync(CancellationToken ct = default);

    /// <summary>Non-group accounts ("Customer" dropdown on Ship To), shown as "Name (Code)".</summary>
    Task<IReadOnlyList<LookupItem>> AccountsAsync(CancellationToken ct = default);

    /// <summary>Non-group cost centers / ship-to records (Account Master dropdowns, ICommonFunctions.Loadcostcenter/Loadshipto).</summary>
    Task<IReadOnlyList<LookupItem>> CostCentersAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> ShipTosAsync(CancellationToken ct = default);

    // Product dropdowns (ICommonFunctions.LoadProductType / LoadProductCategory / LoadProductValuationMethod /
    // LoadUnits / LoadTax / LoadProductpricebook / Loadwarehouse)
    Task<IReadOnlyList<LookupItem>> ProductTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> ProductCategoriesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> ValuationMethodsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> UnitsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> TaxesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> PriceBooksAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> WarehousesAsync(CancellationToken ct = default);

    /// <summary>
    /// ICommonFunctions.LoadDateFrom("fl_finacialyear"): the start date of the first financial year by name, the
    /// product form's default Effect From. Null when the company has none.
    /// </summary>
    Task<DateTime?> FinancialYearFromAsync(CancellationToken ct = default);

    /// <summary>
    /// Items (fl_productmaster, groups left out): the point of sale's item list — by name, or in code order shown
    /// "Code (Name)" when Product Master searches by code (<see cref="MasterOption.CodeFirst"/>).
    /// </summary>
    Task<IReadOnlyList<MasterOption>> ProductsAsync(CancellationToken ct = default);

    /// <summary>
    /// The item whose name or code is exactly the one typed (ignoring case and outer spaces), or null; when both an item's
    /// name and another's code match, Product Master's Search by decides (by code: the code first).
    /// </summary>
    Task<LookupItem?> ProductByNameAsync(string name, CancellationToken ct = default);

    /// <summary>Master Settings › Search by Name / Code of Account, Product, Cost Center, Ship To and Warehouse.</summary>
    Task<MasterSearchModes> SearchModesAsync(CancellationToken ct = default);

    /// <summary>The item with exactly this barcode (fl_productmaster.fbarcode, outer spaces ignored), or null.</summary>
    Task<LookupItem?> ProductByBarcodeAsync(string barcode, CancellationToken ct = default);

    /// <summary>
    /// An item's units for a sale (desktop LoadUnitmasterForDgvCmb): its units in fl_unitconversion (funit1-6) named from
    /// the Unit Master, and the sales unit set in Product Master (funit3; the base unit funit1 when none is set).
    /// </summary>
    Task<(IReadOnlyList<LookupItem> Units, int SalesUnitId)> ProductUnitsAsync(int productId, CancellationToken ct = default);

    /// <summary>
    /// The item's selling rate on a date (Product Master › Rates, fl_ratemaster): the overall rate row (no account or
    /// cost center) of the default price book, the latest dated on or before the date — its Selling Rate (frate), or
    /// its Rate1 (frate1) for a wholesale price; 0 when there is none.
    /// </summary>
    Task<double> ProductSellingRateAsync(int productId, DateTime date, bool wholesale = false, CancellationToken ct = default);

    /// <summary>
    /// The item's sales tax on a date, as the desktop's sales screens take it (LoadTaxForDateAndProductinDGVcmb):
    /// fl_ratemaster.fsalestax of the latest overall rate row on or before the date, with its rates from the Tax Master;
    /// null when the item has none.
    /// </summary>
    Task<Manishee.Domain.Vouchers.VoucherTaxRates?> ProductSalesTaxAsync(int productId, DateTime date, CancellationToken ct = default);

    /// <summary>The Sales Man Master (fl_sales) by name: the point of sale's Sales Man box.</summary>
    Task<IReadOnlyList<LookupItem>> SalesmenAsync(CancellationToken ct = default);

    /// <summary>Accounts (groups left out) with their code and mobile, by name: the point of sale's customer search.</summary>
    Task<IReadOnlyList<CustomerOption>> CustomersAsync(CancellationToken ct = default);
}

/// <summary>An account as the customer search lists it.</summary>
public sealed record CustomerOption(int Id, string Name, string Code, string Mobile);

public sealed class LookupRepository : ILookupRepository
{
    private readonly ICompanyConnectionFactory _connections;

    public LookupRepository(ICompanyConnectionFactory connections) => _connections = connections;

    public Task<IReadOnlyList<LookupItem>> StatesAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_statemastersearch WHERE Id <> 0 ORDER BY Name", ct);

    public Task<IReadOnlyList<LookupItem>> CountriesAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_countrymastersearch WHERE Id <> 0 ORDER BY Name", ct);

    public Task<IReadOnlyList<LookupItem>> CitiesAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_citymastersearch WHERE Id <> 0 ORDER BY Name", ct);

    public async Task<IReadOnlyDictionary<int, int>> CityStatesAsync(CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync<(int City, int State)>(new CommandDefinition(
            "SELECT fmasterid, ISNULL(fstate, 0) FROM fl_city WHERE fmasterid <> 0", cancellationToken: ct));
        return rows.GroupBy(r => r.City).ToDictionary(g => g.Key, g => g.First().State);
    }

    public Task<IReadOnlyList<LookupItem>> AreasAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT fmasterid AS Id, fname AS Name FROM fl_area WHERE fmasterid <> 0 AND fstatus <> 0 ORDER BY fname", ct);

    public Task<IReadOnlyList<LookupItem>> AccountTypesAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_accountypesearch WHERE Id <> 0 ORDER BY Name", ct);

    public Task<IReadOnlyList<LookupItem>> TaxpayersAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_taxpayermastersearch WHERE Id <> 0 ORDER BY Name", ct);

    public Task<IReadOnlyList<LookupItem>> BusinessTypesAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_businesstypemastersearch WHERE Id <> 0 ORDER BY Name", ct);

    public Task<IReadOnlyList<LookupItem>> PaymentTermsAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_paymentterms WHERE Id <> 0 ORDER BY Name", ct);

    // The account-style masters' dropdowns follow Master Settings › Search by: by name, or "Code (Name)" in code order.

    public Task<IReadOnlyList<LookupItem>> AccountsAsync(CancellationToken ct = default) =>
        ByModeAsync(SearchMaster.Account, byCode => $"""
            SELECT mid AS Id,
                   {(byCode ? MasterSearchSql.TextSql(true, "Name", "Code") : "CASE WHEN ISNULL(Code, '') = '' THEN Name ELSE Name + ' (' + Code + ')' END")} AS Name
            FROM flview_accountmaster WHERE GrpChk = 0 AND mid <> 0 ORDER BY {MasterSearchSql.OrderSql(byCode, "Name", "Code")}
            """, ct);

    public Task<IReadOnlyList<LookupItem>> CostCentersAsync(CancellationToken ct = default) =>
        ByModeAsync(SearchMaster.CostCenter, byCode => $"""
            SELECT mid AS Id, {MasterSearchSql.TextSql(byCode, "Name", "Code")} AS Name FROM flview_costcentermaster
            WHERE GrpChk = 0 AND mid <> 0 ORDER BY {MasterSearchSql.OrderSql(byCode, "Name", "Code")}
            """, ct);

    public Task<IReadOnlyList<LookupItem>> ShipTosAsync(CancellationToken ct = default) =>
        ByModeAsync(SearchMaster.ShipTo, byCode => $"""
            SELECT mid AS Id, {MasterSearchSql.TextSql(byCode, "Name", "Code")} AS Name FROM flview_shiptomaster
            WHERE GrpChk = 0 AND mid <> 0 ORDER BY {MasterSearchSql.OrderSql(byCode, "Name", "Code")}
            """, ct);

    public Task<IReadOnlyList<LookupItem>> ProductTypesAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_productypesearch WHERE Id <> 0 ORDER BY Name", ct);

    public Task<IReadOnlyList<LookupItem>> ProductCategoriesAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_productcategorysearch WHERE Id <> 0 ORDER BY Name", ct);

    public Task<IReadOnlyList<LookupItem>> ValuationMethodsAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_productvaluationmethodsearch WHERE Id <> 0 ORDER BY Name", ct);

    public Task<IReadOnlyList<LookupItem>> UnitsAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_unitsmaster WHERE Id <> 0 ORDER BY Name", ct);

    public Task<IReadOnlyList<LookupItem>> TaxesAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_taxmaster WHERE Id <> 0 ORDER BY Name", ct);

    public Task<IReadOnlyList<LookupItem>> PriceBooksAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT Id, Name FROM flview_productpricebook WHERE Id <> 0 ORDER BY Name", ct);

    public async Task<DateTime?> FinancialYearFromAsync(CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<DateTime?>(new CommandDefinition(
            "SELECT TOP (1) fstdate FROM fl_finacialyear WHERE fmasterid <> 0 ORDER BY fname", cancellationToken: ct));
    }

    public Task<IReadOnlyList<LookupItem>> WarehousesAsync(CancellationToken ct = default) =>
        ByModeAsync(SearchMaster.Warehouse, byCode => $"""
            SELECT mid AS Id, {MasterSearchSql.TextSql(byCode, "Name", "Code")} AS Name FROM flview_warehousemaster
            WHERE GrpChk = 0 AND mid <> 0 ORDER BY {MasterSearchSql.OrderSql(byCode, "Name", "Code")}
            """, ct);

    /// <summary>A dropdown query built for the master's Search by setting (true = by code).</summary>
    private async Task<IReadOnlyList<LookupItem>> ByModeAsync(SearchMaster master, Func<bool, string> sql, CancellationToken ct)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var byCode = (await MasterSearchSql.ModesAsync(conn, ct)).ByCode(master);
        return (await conn.QueryAsync<LookupItem>(new CommandDefinition(sql(byCode), cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyList<MasterOption>> ProductsAsync(CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var byCode = (await MasterSearchSql.ModesAsync(conn, ct)).Product;
        return (await conn.QueryAsync<MasterOption>(new CommandDefinition($"""
            SELECT fmasterid AS Id, LTRIM(RTRIM(ISNULL(fname, ''))) AS Name, LTRIM(RTRIM(ISNULL(fcode, ''))) AS Code
            FROM fl_productmaster WHERE fmasterid <> 0 AND ISNULL(fIsGrp, 0) = 0
            ORDER BY {MasterSearchSql.OrderSql(byCode, "fname", "fcode")}
            """, cancellationToken: ct))).Select(p => p with { CodeFirst = byCode }).ToList();
    }

    public async Task<LookupItem?> ProductByNameAsync(string name, CancellationToken ct = default)
    {
        name = name.Trim();
        if (name.Length == 0)
            return null;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var byCode = (await MasterSearchSql.ModesAsync(conn, ct)).Product;
        // Case-insensitive whatever the database collation; a name or a code, the setting's field first; then by id.
        var first = byCode ? "fcode" : "fname";
        return await conn.QueryFirstOrDefaultAsync<LookupItem>(new CommandDefinition($"""
            SELECT TOP 1 fmasterid AS Id, LTRIM(RTRIM(fname)) AS Name FROM fl_productmaster
            WHERE fmasterid <> 0 AND ISNULL(fIsGrp, 0) = 0
              AND (UPPER(LTRIM(RTRIM(fname))) = UPPER(@Name) OR (LTRIM(RTRIM(ISNULL(fcode, ''))) <> '' AND UPPER(LTRIM(RTRIM(fcode))) = UPPER(@Name)))
            ORDER BY CASE WHEN UPPER(LTRIM(RTRIM(ISNULL({first}, '')))) = UPPER(@Name) THEN 0 ELSE 1 END, fmasterid
            """, new { Name = name }, cancellationToken: ct));
    }

    public async Task<MasterSearchModes> SearchModesAsync(CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await MasterSearchSql.ModesAsync(conn, ct);
    }

    public async Task<LookupItem?> ProductByBarcodeAsync(string barcode, CancellationToken ct = default)
    {
        barcode = barcode.Trim();
        if (barcode.Length == 0)
            return null;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return await conn.QueryFirstOrDefaultAsync<LookupItem>(new CommandDefinition("""
            SELECT TOP 1 fmasterid AS Id, LTRIM(RTRIM(fname)) AS Name FROM fl_productmaster
            WHERE fmasterid <> 0 AND ISNULL(fIsGrp, 0) = 0 AND LTRIM(RTRIM(fbarcode)) = @Code
            ORDER BY fmasterid
            """, new { Code = barcode }, cancellationToken: ct));
    }

    public async Task<(IReadOnlyList<LookupItem> Units, int SalesUnitId)> ProductUnitsAsync(int productId, CancellationToken ct = default)
    {
        if (productId <= 0)
            return ([], 0);
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var row = await conn.QueryFirstOrDefaultAsync<(int U1, int U2, int U3, int U4, int U5, int U6)>(new CommandDefinition("""
            SELECT ISNULL(funit1, 0), ISNULL(funit2, 0), ISNULL(funit3, 0), ISNULL(funit4, 0), ISNULL(funit5, 0), ISNULL(funit6, 0)
            FROM fl_unitconversion WHERE fproductid = @Id
            """, new { Id = productId }, cancellationToken: ct));
        int[] ids = [row.U1, row.U2, row.U3, row.U4, row.U5, row.U6];
        var wanted = ids.Where(i => i != 0).Distinct().ToArray();
        if (wanted.Length == 0)
            return ([], 0);
        var names = (await conn.QueryAsync<LookupItem>(new CommandDefinition(
            "SELECT fmasterid AS Id, LTRIM(RTRIM(fname)) AS Name FROM fl_unitsmaster WHERE fmasterid IN @Ids", new { Ids = wanted }, cancellationToken: ct)))
            .ToDictionary(u => u.Id);
        // In the order of the product's unit settings (base, purchase, sales, then the conversions); unknown ids left out.
        var units = wanted.Where(names.ContainsKey).Select(i => names[i]).ToList();
        var sales = row.U3 != 0 && names.ContainsKey(row.U3) ? row.U3 : units.FirstOrDefault()?.Id ?? 0;
        return (units, sales);
    }

    public async Task<double> ProductSellingRateAsync(int productId, DateTime date, bool wholesale = false, CancellationToken ct = default)
    {
        if (productId <= 0)
            return 0;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        // Selling rows are faccounttype 1; price book 1 is the one the desktop's sales screens start with.
        var column = wholesale ? "frate1" : "frate";
        return await conn.ExecuteScalarAsync<double?>(new CommandDefinition($"""
            SELECT TOP 1 CAST(ISNULL({column}, 0) AS float) FROM fl_ratemaster
            WHERE fprodid = @Id AND faccounttype = 1 AND faccountid = 0 AND fcostcenterid = 0 AND fpricebookid = 1 AND fdate <= @Date
            ORDER BY fdate DESC, fmasterid DESC
            """, new { Id = productId, Date = date.Date }, cancellationToken: ct)) ?? 0;
    }

    public async Task<Manishee.Domain.Vouchers.VoucherTaxRates?> ProductSalesTaxAsync(int productId, DateTime date, CancellationToken ct = default)
    {
        if (productId <= 0)
            return null;
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        var row = await conn.QueryFirstOrDefaultAsync<(int Id, string? Name, string? Cgst, string? Sgst, string? Igst, string? Cess)>(new CommandDefinition("""
            SELECT t.Id, t.Name, CAST(t.CGST AS varchar(50)), CAST(t.SGST AS varchar(50)), CAST(t.IGST AS varchar(50)), CAST(t.CESS AS varchar(50))
            FROM flview_taxmaster t
            WHERE t.Id <> 0 AND t.Id = (SELECT TOP 1 r.fsalestax FROM fl_ratemaster r
                                        WHERE r.fprodid = @Id AND r.fdate <= @Date AND r.faccountid = 0 AND r.fcostcenterid = 0
                                        ORDER BY r.fdate DESC, r.fmasterid DESC)
            """, new { Id = productId, Date = date.Date }, cancellationToken: ct));
        if (row.Id == 0)
            return null;
        // The Tax Master keeps its percentages as text (blank for none).
        static double P(string? s) => double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 0;
        return new Manishee.Domain.Vouchers.VoucherTaxRates(row.Id, row.Name?.Trim() ?? "", P(row.Cgst), P(row.Sgst), P(row.Igst), P(row.Cess));
    }

    public Task<IReadOnlyList<LookupItem>> SalesmenAsync(CancellationToken ct = default) =>
        QueryAsync("SELECT fmasterid AS Id, LTRIM(RTRIM(fname)) AS Name FROM fl_sales WHERE fmasterid <> 0 ORDER BY fname", ct);

    public async Task<IReadOnlyList<CustomerOption>> CustomersAsync(CancellationToken ct = default)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        // By name, or by code when Account Master searches by code.
        var byCode = (await MasterSearchSql.ModesAsync(conn, ct)).Account;
        return (await conn.QueryAsync<CustomerOption>(new CommandDefinition($"""
            SELECT v.mid AS Id, LTRIM(RTRIM(ISNULL(v.Name, ''))) AS Name, LTRIM(RTRIM(ISNULL(v.Code, ''))) AS Code,
                   LTRIM(RTRIM(ISNULL(c.fmobile, ''))) AS Mobile
            FROM flview_accountmaster v LEFT JOIN fl_customermaster c ON c.fmasterid = v.mid
            WHERE v.GrpChk = 0 AND v.mid <> 0
            ORDER BY {MasterSearchSql.OrderSql(byCode, "v.Name", "v.Code")}
            """, cancellationToken: ct))).AsList();
    }

    private async Task<IReadOnlyList<LookupItem>> QueryAsync(string sql, CancellationToken ct)
    {
        await using var conn = await _connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<LookupItem>(new CommandDefinition(sql, cancellationToken: ct))).AsList();
    }
}
