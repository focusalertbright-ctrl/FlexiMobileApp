using System.Data;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Settings;

namespace Manishee.Data.Settings;

/// <summary>Admin › Supply Chain Settings (frm_Supplychainsetting, Isupplychainsetting).</summary>
public interface ISupplyChainSettingsRepository
{
    /// <summary>LoadVoucherTypesale / LoadVoucherTypepurchase: the flows (fl_supplychainsetting1), by name.</summary>
    Task<IReadOnlyList<SupplyChainFlow>> FlowsAsync(CancellationToken ct = default);

    /// <summary>GetSupplychainsetting: a flow's stored rules (fcol1 = flow, fcol2 = 0 sales / 1 purchase); null when none.</summary>
    Task<SupplyChainSetting?> GetAsync(int flow, bool purchase, CancellationToken ct = default);

    /// <summary>
    /// Every flow's rules as the voucher form reads them (ICommonFunctions.LoadLinkEnable / LoadLinkVal / LoadToleranceLink:
    /// the first row of fcol1 = flow, whichever side), by flow.
    /// </summary>
    Task<IReadOnlyDictionary<int, SupplyChainSetting>> AllAsync(CancellationToken ct = default);

    /// <summary>purchasesearch: the first purchase flow with stored rules (fcol1 4, 5 or 6, lowest first); 0 when none.</summary>
    Task<int> FirstPurchaseFlowAsync(CancellationToken ct = default);

    /// <summary>InsertSupplychainsetting / UpdateSupplychainsetting. Returns the row's id (0 when the insert was skipped).</summary>
    Task<int> SaveAsync(SupplyChainSetting setting, CancellationToken ct = default);
}

public sealed class SupplyChainSettingsRepository(ICompanyConnectionFactory connections) : ISupplyChainSettingsRepository
{
    public async Task<IReadOnlyList<SupplyChainFlow>> FlowsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<(int Id, string Name, int Flag)>(new CommandDefinition(
                "SELECT fmasterid, LTRIM(RTRIM(fname)), ISNULL(fflg, 0) FROM fl_supplychainsetting1 ORDER BY fname", cancellationToken: ct)))
            .Select(r => new SupplyChainFlow(r.Id, r.Name, r.Flag == 1)).ToList();
    }

    public async Task<SupplyChainSetting?> GetAsync(int flow, bool purchase, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var r = await conn.QueryFirstOrDefaultAsync(new CommandDefinition("""
            SELECT TOP 1 fmasterid, fcustomeronly, fcostcenteronly, fwarehouseonly, fdocumenteenable, flinkval, ftolerance, fmandatory, flinkex,
                   fenable, fcol1, fcol2, fproductonly
            FROM fl_supplychainsetting WHERE fcol1 = @Flow AND fcol2 = @Side ORDER BY fmasterid
            """, new { Flow = flow, Side = purchase ? 1 : 0 }, cancellationToken: ct));
        return r is null ? null : Map(r, flow, purchase);
    }

    public async Task<IReadOnlyDictionary<int, SupplyChainSetting>> AllAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var rows = await conn.QueryAsync(new CommandDefinition("""
            SELECT fmasterid, fcustomeronly, fcostcenteronly, fwarehouseonly, fdocumenteenable, flinkval, ftolerance, fmandatory, flinkex,
                   fenable, fcol1, fcol2, fproductonly
            FROM fl_supplychainsetting ORDER BY fcol1, fmasterid
            """, cancellationToken: ct));
        var all = new Dictionary<int, SupplyChainSetting>();
        foreach (var r in rows)
            if (Convert.ToInt32(r.fcol1) is int flow && !all.ContainsKey(flow))
                all[flow] = Map(r, flow, Convert.ToInt32(r.fcol2) == 1);
        return all;
    }

    private static SupplyChainSetting Map(dynamic r, int flow, bool purchase)
    {
        static bool On(object? v) => v is not null and not DBNull && Convert.ToInt32(v) == 1;
        return new SupplyChainSetting
        {
            Id = (int)r.fmasterid, Flow = flow, Purchase = purchase,
            CustomerOnly = On(r.fcustomeronly), CostCenterOnly = On(r.fcostcenteronly), WarehouseOnly = On(r.fwarehouseonly),
            ProductOnly = On(r.fproductonly), Mandatory = On(r.fmandatory), Enable = On(r.fenable),
            DocumentLocked = On(r.fdocumenteenable), LinkCannotExceed = On(r.flinkex),
            LinkValue = ((string?)r.flinkval)?.Trim() ?? "",
            Tolerance = r.ftolerance is null ? "" : Convert.ToDouble(r.ftolerance).ToString(System.Globalization.CultureInfo.InvariantCulture)
        };
    }

    public async Task<int> FirstPurchaseFlowAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            "SELECT TOP 1 fcol1 FROM fl_supplychainsetting WHERE fcol1 IN (4, 5, 6) ORDER BY fcol1", cancellationToken: ct)) ?? 0;
    }

    public async Task<int> SaveAsync(SupplyChainSetting s, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var p = new DynamicParameters();
        static int B(bool v) => v ? 1 : 0;
        p.Add(s.Id > 0 ? "@fmasterid" : "@fmasid", s.Id);
        p.Add("@fcustomeronly", B(s.CustomerOnly));
        p.Add("@fcostcenteronly", B(s.CostCenterOnly));
        p.Add("@fwarehouseonly", B(s.WarehouseOnly));
        p.Add("@fdocumenteenable", B(s.DocumentLocked));
        p.Add("@flinkval", s.LinkValue ?? "", DbType.String, size: 100);
        p.Add("@ftolerance", double.Parse(s.Tolerance!, System.Globalization.CultureInfo.InvariantCulture));
        p.Add("@fmandatory", B(s.Mandatory));
        p.Add("@flinkex", B(s.LinkCannotExceed));
        p.Add("@fenable", B(s.Enable));
        // fcol1 = the flow, fcol2 = 0 sales / 1 purchase, the rest as btn_save_Click passes them.
        p.Add("@fcol1", s.Flow);
        p.Add("@fcol2", s.Purchase ? 1 : 0);
        p.Add("@fcol3", 0);
        p.Add("@fcol4", 0);
        p.Add("@fcol5", 0);
        foreach (var n in new[] { "@fcol6", "@fcol7", "@fcol8", "@fcol9", "@fcol10" })
            p.Add(n, "", DbType.AnsiString);
        p.Add("@fproductonly", B(s.ProductOnly));
        if (s.Id > 0)
        {
            p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await conn.ExecuteAsync(new CommandDefinition("dbo.UpdateSupplychainsetting", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            return s.Id;
        }
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertSupplychainsetting", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }
}
