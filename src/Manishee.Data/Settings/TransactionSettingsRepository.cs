using System.Data.Common;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Masters;
using Manishee.Domain.TreeMasters;
using Manishee.Domain.Vouchers;
using Microsoft.Extensions.Logging;

namespace Manishee.Data.Settings;

/// <summary>The stored settings of one voucher type, as read for the Transaction Settings screen.</summary>
public sealed class TransactionSettingsRow
{
    public required IReadOnlyDictionary<string, object?> Settings { get; init; }
    public required IReadOnlyDictionary<string, object?> Footer { get; init; }

    public string Text(string column) => Get(Settings, column);
    public int Int(string column) => int.TryParse(Get(Settings, column), out var v) ? v : 0;
    public string FooterText(string column) => Get(Footer, column);

    private static string Get(IReadOnlyDictionary<string, object?> row, string column) =>
        row.TryGetValue(column, out var v) && v is not null and not DBNull ? Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture)!.Trim() : "";
}

/// <summary>A header custom field / attachment of the Header Custom Settings tab.</summary>
public sealed record TransactionField(string Name, string Type, string View);

/// <summary>A footer input row (finputN...).</summary>
public sealed record FooterInput(string Text, string DbName, string Type, string View, int AccountPosting, string AddToNet, string Roff, string Preload, string Formula,
    string FormulaType);

/// <summary>The header fields' defaults and views (UpdateDefaultandView) and the voucher switches.</summary>
public sealed record HeaderDefaults(
    int DebitDefault, int DebitView, int CreditDefault, int CreditView, int CostCenterDefault, int CostCenterView, int WarehouseDefault, int WarehouseView,
    int PaymentTermsDefault, int PaymentTermsView, int CurrencyDefault, int CurrencyView, int PlaceOfSupplyDefault, int PlaceOfSupplyView,
    bool ShipTo, int ShipToView, int CustomerOrderNoView, int OrderDateView, bool UpdateStock, int UpdateStockView, bool MakeReceipt, int MakeReceiptView,
    int InvoiceDateView, int InvoiceNoView, bool UpdateFinance, bool RoundOff, int RoundOffAccount, string StockValue);

/// <summary>Admin › Transaction Settings (frm_salesinvoice_transactionsettings, ISalesInvoiceTransactionSettings).</summary>
public interface ITransactionSettingsRepository
{
    /// <summary>The voucher type's fl_salesinvoicetransactionsettings and fl_salesinvoicefootersettings rows; null without a settings row.</summary>
    Task<TransactionSettingsRow?> GetAsync(int voucherType, CancellationToken ct = default);

    /// <summary>
    /// SaveTransactionMasterSettings in one transaction: each named custom field whose type is new or changed retypes its
    /// column in fl_customheader{type} (SetCustomTableDtype), then the fields, attachments, title and declaration are saved.
    /// Returns 0, or the field number (1-30) whose column could not take its type (nothing is saved then).
    /// </summary>
    Task<int> SaveHeaderAsync(int voucherType, string title, IReadOnlyList<TransactionField> custom, IReadOnlyList<TransactionField> attachments, string declaration,
        CancellationToken ct = default);

    /// <summary>
    /// btn_update1_Click in one transaction: defaults and views, the product box (fcustom1DBname), the body columns
    /// (fdgvsettings / fdgvcount, retyping each fextra column of fl_extrabody{type} whose type is new or changed) and the
    /// footer inputs. Returns null, or the body row whose column could not take its type (nothing is saved then).
    /// </summary>
    Task<int?> SaveVoucherAsync(int voucherType, HeaderDefaults defaults, int productPick, IReadOnlyList<BodyColumnSetting> body,
        IReadOnlyList<FooterInput> footer, CancellationToken ct = default);

    /// <summary>frm_custommastervoucher load: a Combobox field's values (header: fl_customcomboboxvoucher, body: fl_customdgvcomboboxvoucher).</summary>
    Task<IReadOnlyList<ComboValueInput>> ComboValuesAsync(int voucherType, bool body, int columnIndex, CancellationToken ct = default);

    /// <summary>Insertcustomcomboboxvoucher.</summary>
    Task SaveComboValuesAsync(int voucherType, bool body, int columnIndex, IReadOnlyList<ComboValueInput> values, CancellationToken ct = default);

    /// <summary>Currencies (LoadCurrency) for the Currency default.</summary>
    Task<IReadOnlyList<LookupItem>> CurrenciesAsync(CancellationToken ct = default);

    /// <summary>
    /// LoadAccountMasterSITS / LoadcostcenterSITS / LoadWarehouseSITS: every group and every record of the master, for the
    /// debit / credit / cost center / warehouse defaults - a group or a child may be chosen.
    /// </summary>
    Task<IReadOnlyList<TransactionChoice>> ChoicesAsync(SearchMaster master, CancellationToken ct = default);
}

/// <summary>A group or a record offered as a header default in Transaction Settings.</summary>
public sealed record TransactionChoice(int Id, string Name, bool IsGroup);

public sealed class TransactionSettingsRepository(ICompanyConnectionFactory connections, ILogger<TransactionSettingsRepository> log) : ITransactionSettingsRepository
{
    private static string CustomTable(int v) => $"fl_customheader{v}";
    private static string ExtraTable(int v) => $"fl_extrabody{v}";
    private static string ComboTable(bool body) => body ? "fl_customdgvcomboboxvoucher" : "fl_customcomboboxvoucher";

    public async Task<TransactionSettingsRow?> GetAsync(int voucherType, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var settings = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            "SELECT * FROM fl_salesinvoicetransactionsettings WHERE fvoucherindex = @V", new { V = voucherType }, cancellationToken: ct));
        if (settings is null)
            return null;
        var footer = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            "SELECT * FROM fl_salesinvoicefootersettings WHERE fvoucherindex = @V", new { V = voucherType }, cancellationToken: ct));
        return new TransactionSettingsRow
        {
            Settings = new Dictionary<string, object?>(settings, StringComparer.OrdinalIgnoreCase),
            Footer = footer is null ? new Dictionary<string, object?>() : new Dictionary<string, object?>(footer, StringComparer.OrdinalIgnoreCase)
        };
    }

    public async Task<int> SaveHeaderAsync(int voucherType, string title, IReadOnlyList<TransactionField> custom, IReadOnlyList<TransactionField> attachments,
        string declaration, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var stored = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition(
            "SELECT * FROM fl_salesinvoicetransactionsettings WHERE fvoucherindex = @V", new { V = voucherType }, tx, cancellationToken: ct));
        var old = stored is null ? new Dictionary<string, object?>() : new Dictionary<string, object?>(stored, StringComparer.OrdinalIgnoreCase);
        string Old(string key) => old.TryGetValue(key, out var v) && v is not null and not DBNull ? Convert.ToString(v)!.Trim() : "";

        for (var i = 1; i <= custom.Count; i++)
        {
            var f = custom[i - 1];
            if (f.Name.Length == 0 || f.Type == Old($"fcustom{i}dtype") || MasterSettingsOptions.SqlType(f.Type) is not { } sqlType)
                continue;
            if (!await AlterAsync(conn, tx, CustomTable(voucherType), $"fcustom{i}", sqlType, ct))
            {
                await tx.RollbackAsync(ct);
                return i;
            }
        }

        var p = new DynamicParameters();
        var sets = new List<string>();
        void Set(string column, object value)
        {
            p.Add("@" + column, value);
            sets.Add($"{column} = @{column}");
        }
        for (var i = 1; i <= custom.Count; i++)
        {
            Set($"fcustom{i}dtype", custom[i - 1].Type);
            Set($"fcustom{i}View", custom[i - 1].View);
            Set($"fcustom{i}Text", custom[i - 1].Name);
        }
        for (var i = 1; i <= attachments.Count; i++)
        {
            Set($"fimage{i}View", attachments[i - 1].View);
            Set($"fimage{i}Text", attachments[i - 1].Name);
        }
        Set("fTitle", title);
        Set("fcustom2DBname", declaration);
        p.Add("@V", voucherType);
        await conn.ExecuteAsync(new CommandDefinition($"UPDATE fl_salesinvoicetransactionsettings SET {string.Join(", ", sets)} WHERE fvoucherindex = @V", p, tx,
            cancellationToken: ct));
        await tx.CommitAsync(ct);
        return 0;
    }

    public async Task<int?> SaveVoucherAsync(int voucherType, HeaderDefaults d, int productPick, IReadOnlyList<BodyColumnSetting> body, IReadOnlyList<FooterInput> footer,
        CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var stored = await conn.QueryFirstOrDefaultAsync<(string Settings, string Count)>(new CommandDefinition(
            "SELECT ISNULL(fdgvsettings, ''), ISNULL(fdgvcount, '') FROM fl_salesinvoicetransactionsettings WHERE fvoucherindex = @V",
            new { V = voucherType }, tx, cancellationToken: ct));
        var oldTypes = (BodyColumnSettings.Parse(stored.Settings, stored.Count) ?? [])
            .GroupBy(r => r.DbName).ToDictionary(g => g.Key, g => g.First().FieldType ?? "", StringComparer.Ordinal);

        // SetCustomTableDtype on the extra body table, for extra columns whose type is new or changed.
        for (var i = 0; i < body.Count; i++)
        {
            var r = body[i];
            if (!BodyColumnSettings.IsExtra(r.DbName) || string.IsNullOrEmpty(r.FieldType)
                || (oldTypes.TryGetValue(r.DbName, out var was) && was == r.FieldType) || MasterSettingsOptions.SqlType(r.FieldType) is not { } sqlType)
                continue;
            if (!await AlterAsync(conn, tx, ExtraTable(voucherType), r.DbName, sqlType, ct))
            {
                await tx.RollbackAsync(ct);
                return i;
            }
        }

        await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE fl_salesinvoicetransactionsettings SET
                fdebitAccdef = @DebitDefault, fdebitAccview = @DebitView, fcreditAccdef = @CreditDefault, fcreditAccview = @CreditView,
                fcostcenterdef = @CostCenterDefault, fcostcenterview = @CostCenterView, fwarehousedef = @WarehouseDefault, fwarehouseview = @WarehouseView,
                fpaymenttermsdef = @PaymentTermsDefault, fpaymenttermsview = @PaymentTermsView, fcurrencydef = @CurrencyDefault, fcurrencyview = @CurrencyView,
                fplaceofsupplydef = @PlaceOfSupplyDefault, fplaceofsupplyview = @PlaceOfSupplyView, fshiptodef = @ShipToFlag, fshiptoview = @ShipToView,
                fcustomerorderno = @CustomerOrderNoView, forderdate = @OrderDateView, fupdatestockdef = @UpdateStockFlag, fupdatestockview = @UpdateStockView,
                fmakereceiptdef = @MakeReceiptFlag, fmakereceiptview = @MakeReceiptView, finvoicedate = @InvoiceDateView, finvoiceno = @InvoiceNoView,
                fupdatefinance = @UpdateFinanceFlag, froundoffauto = @RoundOffFlag, froundoffaccpost = @RoundOffAccount, fstockvalue = @StockValue,
                fcustom1DBname = @ProductPick, fdgvsettings = @Body, fdgvcount = @Count
            WHERE fvoucherindex = @V
            """, new
        {
            d.DebitDefault, d.DebitView, d.CreditDefault, d.CreditView, d.CostCenterDefault, d.CostCenterView, d.WarehouseDefault, d.WarehouseView,
            d.PaymentTermsDefault, d.PaymentTermsView, d.CurrencyDefault, d.CurrencyView, d.PlaceOfSupplyDefault, d.PlaceOfSupplyView,
            ShipToFlag = d.ShipTo ? 1 : 0, d.ShipToView, d.CustomerOrderNoView, d.OrderDateView, UpdateStockFlag = d.UpdateStock ? 1 : 0, d.UpdateStockView,
            MakeReceiptFlag = d.MakeReceipt ? 1 : 0, d.MakeReceiptView, d.InvoiceDateView, d.InvoiceNoView, UpdateFinanceFlag = d.UpdateFinance ? 1 : 0,
            RoundOffFlag = d.RoundOff ? 1 : 0, d.RoundOffAccount, d.StockValue,
            ProductPick = productPick.ToString(), Body = BodyColumnSettings.Serialize(body), Count = (body.Count - 1).ToString(), V = voucherType
        }, tx, cancellationToken: ct));

        var p = new DynamicParameters();
        var sets = new List<string>();
        void Set(string column, object value)
        {
            p.Add("@" + column, value);
            sets.Add($"{column} = @{column}");
        }
        for (var i = 1; i <= footer.Count; i++)
        {
            var f = footer[i - 1];
            Set($"finput{i}Text", f.Text);
            Set($"finput{i}dbname", f.DbName);
            Set($"finput{i}dtype", f.Type);
            Set($"finput{i}View", f.View);
            Set($"faccountposting{i}", f.AccountPosting.ToString());
            Set($"faddtonet{i}", f.AddToNet);
            Set($"froff{i}", f.Roff);
            Set($"fpreload{i}", f.Preload);
            Set($"fformula{i}", f.Formula);
            Set($"fformulatype{i}", f.FormulaType);
        }
        p.Add("@V", voucherType);
        await conn.ExecuteAsync(new CommandDefinition($"""
            IF NOT EXISTS (SELECT 1 FROM fl_salesinvoicefootersettings WHERE fvoucherindex = @V)
                INSERT fl_salesinvoicefootersettings (fvoucherindex) VALUES (@V);
            UPDATE fl_salesinvoicefootersettings SET {string.Join(", ", sets)} WHERE fvoucherindex = @V
            """, p, tx, cancellationToken: ct));
        await tx.CommitAsync(ct);
        return null;
    }

    public async Task<IReadOnlyList<ComboValueInput>> ComboValuesAsync(int voucherType, bool body, int columnIndex, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<ComboValueInput>(new CommandDefinition($"""
            SELECT fmasterid AS Id, ISNULL(fseqid, 0) AS Seq, ISNULL(fname, '') AS Name, ISNULL(NULLIF(LTRIM(RTRIM(fview)), ''), 'Normal') AS [View]
            FROM {ComboTable(body)} WHERE fcolumnindex = @Column AND fvoucherindex = @Voucher AND fmasterid <> 0
            ORDER BY fseqid, fmasterid
            """, new { Column = columnIndex.ToString(), Voucher = voucherType.ToString() }, cancellationToken: ct))).AsList();
    }

    public async Task SaveComboValuesAsync(int voucherType, bool body, int columnIndex, IReadOnlyList<ComboValueInput> values, CancellationToken ct = default)
    {
        var table = ComboTable(body);
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        foreach (var v in values)
        {
            var args = new { v.Id, v.Seq, Name = (v.Name ?? "").Trim(), v.View, Column = columnIndex.ToString(), Voucher = voucherType.ToString() };
            if (v.Id == 0 && args.Name.Length > 0)
                await conn.ExecuteAsync(new CommandDefinition($"""
                    INSERT {table} (fmasterid, fseqid, fname, fview, fcolumnindex, fvoucherindex, fother1, fother2, fother3)
                    VALUES ((SELECT ISNULL(MAX(fmasterid), 0) + 1 FROM {table} WITH (UPDLOCK, HOLDLOCK)), @Seq, @Name, @View, @Column, @Voucher, '', '', '')
                    """, args, tx, cancellationToken: ct));
            else if (v.Id > 0)
                await conn.ExecuteAsync(new CommandDefinition($"""
                    UPDATE {table} SET fseqid = @Seq, fname = @Name, fview = @View
                    WHERE fmasterid = @Id AND fcolumnindex = @Column AND fvoucherindex = @Voucher
                    """, args, tx, cancellationToken: ct));
        }
        await tx.CommitAsync(ct);
    }

    public async Task<IReadOnlyList<LookupItem>> CurrenciesAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<LookupItem>(new CommandDefinition(
            "SELECT currid AS Id, LTRIM(RTRIM(ISNULL(currName, ''))) AS Name FROM fl_currency WHERE currid <> 0 ORDER BY currName", cancellationToken: ct))).AsList();
    }

    public async Task<IReadOnlyList<TransactionChoice>> ChoicesAsync(SearchMaster master, CancellationToken ct = default)
    {
        var view = master switch
        {
            SearchMaster.Account => "flview_accountmaster",
            SearchMaster.CostCenter => "flview_costcentermaster",
            SearchMaster.Warehouse => "flview_warehousemaster",
            _ => throw new ArgumentOutOfRangeException(nameof(master))
        };
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var byCode = (await Common.MasterSearchSql.ModesAsync(conn, ct)).ByCode(master);
        return (await conn.QueryAsync<TransactionChoice>(new CommandDefinition($"""
            SELECT mid AS Id, {Common.MasterSearchSql.TextSql(byCode, "Name", "Code")} AS Name, CAST(CASE WHEN GrpChk = 0 THEN 0 ELSE 1 END AS bit) AS IsGroup
            FROM {view} WHERE mid <> 0 ORDER BY {Common.MasterSearchSql.OrderSql(byCode, "Name", "Code")}
            """, cancellationToken: ct))).AsList();
    }

    private async Task<bool> AlterAsync(DbConnection conn, DbTransaction tx, string table, string column, string sqlType, CancellationToken ct)
    {
        try
        {
            await conn.ExecuteAsync(new CommandDefinition($"ALTER TABLE [{table}] ALTER COLUMN [{column}] {sqlType}", transaction: tx, cancellationToken: ct));
            return true;
        }
        catch (DbException e)
        {
            log.LogWarning(e, "Changing {Table}.{Column} to {Type} failed", table, column, sqlType);
            return false;
        }
    }
}
