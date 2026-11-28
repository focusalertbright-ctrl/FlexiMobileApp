using Manishee.Data.Common;
using Manishee.Data.Settings;
using Manishee.Data.TreeMasters;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.TreeMasters;
using Manishee.Domain.Vouchers;
using Manishee.Services.Security;

namespace Manishee.Services.Settings;

/// <summary>Header Custom Settings tab: Enable + Transaction Title, 30 custom fields, 5 attachments, the declaration.</summary>
public sealed class TransactionHeaderInput
{
    public bool Enabled { get; set; }
    public string? Title { get; set; }
    public List<MasterSettingsField> Custom { get; set; } = [];
    public List<MasterSettingsField> Attachments { get; set; } = [];
    public string? Declaration { get; set; }
}

/// <summary>Voucher Settings tab: header defaults and views, switches, the product box, body columns and footer inputs.</summary>
public sealed class TransactionVoucherInput
{
    public int DebitDefault { get; set; }
    public int DebitView { get; set; }
    public int CreditDefault { get; set; }
    public int CreditView { get; set; }
    public int CostCenterDefault { get; set; }
    public int CostCenterView { get; set; }
    public int WarehouseDefault { get; set; }
    public int WarehouseView { get; set; }
    public int PaymentTermsDefault { get; set; }
    public int PaymentTermsView { get; set; }
    public int CurrencyDefault { get; set; }
    public int CurrencyView { get; set; }
    public int PlaceOfSupplyDefault { get; set; }
    public int PlaceOfSupplyView { get; set; }
    public bool ShipTo { get; set; }
    public int ShipToView { get; set; }
    public int CustomerOrderNoView { get; set; }
    public int OrderDateView { get; set; }
    public bool UpdateStock { get; set; }
    public int UpdateStockView { get; set; }
    public bool MakeReceipt { get; set; }
    public int MakeReceiptView { get; set; }
    public int InvoiceDateView { get; set; }
    public int InvoiceNoView { get; set; }
    public bool UpdateFinance { get; set; }
    public bool RoundOff { get; set; }
    public int RoundOffAccount { get; set; }
    public string? StockValue { get; set; }

    /// <summary>Barcode Settings: 0 Item, 1 Barcode, 2 Barcode1 (fcustom1DBname).</summary>
    public int ProductPick { get; set; }

    public List<BodyColumnSetting> Body { get; set; } = [];
    public List<FooterInputRow> Footer { get; set; } = [];
}

public sealed class FooterInputRow
{
    public string? Text { get; set; }
    public string DbName { get; set; } = "";
    public string Type { get; set; } = "Decimal";
    public string View { get; set; } = "Hidden";
    public int AccountPosting { get; set; }
    public string AddToNet { get; set; } = "No";
    public string? Roff { get; set; }
    public string? Preload { get; set; }
    public string? Formula { get; set; }
    public string FormulaType { get; set; } = "Percentage";
}

/// <summary>A voucher type's settings as the screen shows them.</summary>
public sealed class TransactionSettingsEdit
{
    public required int VoucherType { get; init; }
    public required TransactionVoucherKind Kind { get; init; }
    public required TransactionHeaderInput Header { get; init; }
    public required TransactionVoucherInput Voucher { get; init; }

    /// <summary>The voucher had no body column list yet: the desktop's defaults for its kind are shown.</summary>
    public required bool BodyFromDefaults { get; init; }
}

/// <summary>The lists the Voucher Settings tab offers.</summary>
public sealed class TransactionSettingsLookups
{
    public required IReadOnlyList<LookupItem> Accounts { get; init; }
    public required IReadOnlyList<LookupItem> CostCenters { get; init; }
    public required IReadOnlyList<LookupItem> Warehouses { get; init; }
    public required IReadOnlyList<LookupItem> PaymentTerms { get; init; }
    public required IReadOnlyList<LookupItem> Currencies { get; init; }
    public required IReadOnlyList<LookupItem> States { get; init; }

    /// <summary>
    /// The debit / credit, cost center and warehouse defaults (frm_salesinvoice_transactionsettings cmb_debitdef,
    /// cmb_creditdef, cmb_costcenterdef, cmb_warehousedef): groups and children. In the voucher a group lists everything
    /// under it; a child lists its parent group's records and is selected.
    /// </summary>
    public required IReadOnlyList<TransactionChoice> AccountChoices { get; init; }
    public required IReadOnlyList<TransactionChoice> CostCenterChoices { get; init; }
    public required IReadOnlyList<TransactionChoice> WarehouseChoices { get; init; }
}

public interface ITransactionSettingsService
{
    /// <summary>The Admin menu right "Transaction Settings,view".</summary>
    bool CanView { get; }

    Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default);
    Task<TransactionSettingsLookups> LookupsAsync(CancellationToken ct = default);

    /// <summary>frm_transactionmastersettings_Load's check: desktop nodes connected (the desktop closes the screen then).</summary>
    Task<bool> NodesWorkingAsync(CancellationToken ct = default);

    Task<Result<TransactionSettingsEdit>> GetAsync(int voucherType, CancellationToken ct = default);
    Task<Result> SaveHeaderAsync(int voucherType, TransactionHeaderInput input, CancellationToken ct = default);
    Task<Result> SaveVoucherAsync(int voucherType, TransactionVoucherInput input, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ComboValueInput>>> ComboValuesAsync(int voucherType, bool body, int column, CancellationToken ct = default);
    Task<Result> SaveComboValuesAsync(int voucherType, bool body, int column, IReadOnlyList<ComboValueInput> values, CancellationToken ct = default);
}

/// <summary>
/// frm_salesinvoice_transactionsettings: the two Update buttons save the header custom settings and the voucher settings of the
/// chosen voucher type, with the desktop's checks and messages. Locked cells of the body grid (Readonlydgvcolumn) keep their
/// stored values whatever is posted.
/// </summary>
public sealed class TransactionSettingsService(ITransactionSettingsRepository repository, IVoucherTypeChoices voucherTypes, ILookupRepository lookups,
    IMasterSettingsRepository nodes, ICurrentUser user) : ITransactionSettingsService
{
    public const string RightsItem = "Transaction Settings";

    /// <summary>Title and field names: nvarchar(100); the declaration nvarchar(300); preload MaxInputLength 20.</summary>
    public const int MaxText = 50, MaxDeclaration = 300, MaxPreload = 20;

    private static readonly Result NotAllowed = Result.Forbidden("You dont have rights to change the Transaction Settings");
    private static readonly Result NodesWorking = Result.Conflict("Some node are working,Please close the node");

    public bool CanView => user.HasRight(RightsItem, "view");

    public Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default) => voucherTypes.ListAsync(ct);

    public async Task<TransactionSettingsLookups> LookupsAsync(CancellationToken ct = default) => new()
    {
        Accounts = await lookups.AccountsAsync(ct),
        CostCenters = await lookups.CostCentersAsync(ct),
        Warehouses = await lookups.WarehousesAsync(ct),
        PaymentTerms = await lookups.PaymentTermsAsync(ct),
        Currencies = await repository.CurrenciesAsync(ct),
        States = await lookups.StatesAsync(ct),
        AccountChoices = await repository.ChoicesAsync(SearchMaster.Account, ct),
        CostCenterChoices = await repository.ChoicesAsync(SearchMaster.CostCenter, ct),
        WarehouseChoices = await repository.ChoicesAsync(SearchMaster.Warehouse, ct)
    };

    public async Task<bool> NodesWorkingAsync(CancellationToken ct = default) => await nodes.OtherNodesConnectedAsync(ct) is > 0;

    public async Task<Result<TransactionSettingsEdit>> GetAsync(int voucherType, CancellationToken ct = default)
    {
        if (!CanView)
            return Result<TransactionSettingsEdit>.From(NotAllowed);
        // The licensed list (LoadVoucherType), or a voucher the web opens: frm_salinv opens these settings for its own type
        // when it has none yet, whatever the list holds.
        if (TransactionVoucherKind.For(voucherType) is not { } kind
            || ((await voucherTypes.ListAsync(ct)).All(v => v.Id != voucherType) && Manishee.Domain.Vouchers.VoucherTypes.All.All(t => t.Index != voucherType)))
            return Result<TransactionSettingsEdit>.From(Result.NotFound("Select Voucher Type"));
        if (await repository.GetAsync(voucherType, ct) is not { } row)
            return Result<TransactionSettingsEdit>.From(Result.NotFound("This voucher type has no settings row."));

        static string Pick(string value, IReadOnlyList<string> options) => options.FirstOrDefault(o => o == value) ?? options[0];
        var title = row.Text("fTitle");
        var header = new TransactionHeaderInput
        {
            Enabled = title.Length > 0,
            Title = title,
            Custom = Enumerable.Range(1, TransactionSettingsOptions.HeaderCustomFields).Select(i => new MasterSettingsField
            {
                Name = row.Text($"fcustom{i}Text"),
                Type = Pick(row.Text($"fcustom{i}dtype"), TransactionSettingsOptions.FieldTypes),
                View = Pick(row.Text($"fcustom{i}View"), TransactionSettingsOptions.FieldViews)
            }).ToList(),
            Attachments = Enumerable.Range(1, TransactionSettingsOptions.Attachments).Select(i => new MasterSettingsField
            {
                Name = row.Text($"fimage{i}Text"),
                View = Pick(row.Text($"fimage{i}View"), TransactionSettingsOptions.FieldViews)
            }).ToList(),
            Declaration = row.Text("fcustom2DBname")
        };

        var parsed = BodyColumnSettings.Parse(row.Text("fdgvsettings"), row.Text("fdgvcount"));
        var footerStored = row.FooterText("finput1dbname").Length > 0 || row.FooterText("finput1dtype").Length > 0;
        var voucher = new TransactionVoucherInput
        {
            DebitDefault = row.Int("fdebitAccdef"), DebitView = row.Int("fdebitAccview"), CreditDefault = row.Int("fcreditAccdef"), CreditView = row.Int("fcreditAccview"),
            CostCenterDefault = row.Int("fcostcenterdef"), CostCenterView = row.Int("fcostcenterview"),
            WarehouseDefault = row.Int("fwarehousedef"), WarehouseView = row.Int("fwarehouseview"),
            PaymentTermsDefault = row.Int("fpaymenttermsdef"), PaymentTermsView = row.Int("fpaymenttermsview"),
            CurrencyDefault = row.Int("fcurrencydef"), CurrencyView = row.Int("fcurrencyview"),
            PlaceOfSupplyDefault = row.Int("fplaceofsupplydef"), PlaceOfSupplyView = row.Int("fplaceofsupplyview"),
            ShipTo = row.Int("fshiptodef") != 0, ShipToView = row.Int("fshiptoview"),
            CustomerOrderNoView = row.Int("fcustomerorderno"), OrderDateView = row.Int("forderdate"),
            UpdateStock = row.Int("fupdatestockdef") != 0, UpdateStockView = row.Int("fupdatestockview"),
            MakeReceipt = row.Int("fmakereceiptdef") != 0, MakeReceiptView = row.Int("fmakereceiptview"),
            InvoiceDateView = row.Int("finvoicedate"), InvoiceNoView = row.Int("finvoiceno"),
            UpdateFinance = row.Int("fupdatefinance") != 0, RoundOff = row.Int("froundoffauto") != 0, RoundOffAccount = row.Int("froundoffaccpost"),
            StockValue = row.Text("fstockvalue"),
            ProductPick = int.TryParse(row.Text("fcustom1DBname"), out var pick) && pick is 1 or 2 ? pick : 0,
            Body = BodyColumnSettings.Load(row.Text("fdgvsettings"), row.Text("fdgvcount"), kind.Flag),
            // GetfooterSettings: the stored inputs once the voucher has a body list; the blank defaults before that.
            Footer = Enumerable.Range(1, TransactionSettingsOptions.FooterInputs).Select(i => parsed is not null && footerStored
                ? new FooterInputRow
                {
                    Text = row.FooterText($"finput{i}Text"), DbName = row.FooterText($"finput{i}dbname"), Type = row.FooterText($"finput{i}dtype"),
                    View = row.FooterText($"finput{i}View"), AccountPosting = int.TryParse(row.FooterText($"faccountposting{i}"), out var a) ? a : 0,
                    AddToNet = row.FooterText($"faddtonet{i}"), Roff = row.FooterText($"froff{i}"), Preload = row.FooterText($"fpreload{i}"),
                    Formula = row.FooterText($"fformula{i}"), FormulaType = row.FooterText($"fformulatype{i}")
                }
                : new FooterInputRow { DbName = "input" + (i - 1) }).ToList()
        };
        return Result<TransactionSettingsEdit>.Ok(new TransactionSettingsEdit
        {
            VoucherType = voucherType, Kind = kind, Header = header, Voucher = voucher, BodyFromDefaults = parsed is null
        });
    }

    public async Task<Result> SaveHeaderAsync(int voucherType, TransactionHeaderInput input, CancellationToken ct = default)
    {
        var current = await GetAsync(voucherType, ct);
        if (!current.Succeeded)
            return current;
        if (await NodesWorkingAsync(ct))
            return NodesWorking;
        var title = (input.Title ?? "").Trim();
        if (!input.Enabled || title.Length == 0)
            return Result.Invalid(nameof(input.Title), "Enter Title");

        var errors = new Dictionary<string, string>();
        if (title.Length > MaxText) errors[nameof(input.Title)] = $"Up to {MaxText} characters.";
        List<MasterSettingsField> Fill(List<MasterSettingsField>? fields, int count, string key) =>
            Enumerable.Range(0, count).Select(i =>
            {
                var f = fields is not null && i < fields.Count ? fields[i] : new MasterSettingsField();
                // The desktop doubles apostrophes into its SQL; parameters keep them as typed.
                var name = (f.Name ?? "").Trim();
                if (name.Length > MaxText) errors[$"{key}[{i}].Name"] = $"Up to {MaxText} characters.";
                return new MasterSettingsField
                {
                    Name = name,
                    Type = TransactionSettingsOptions.FieldTypes.Contains(f.Type) ? f.Type : TransactionSettingsOptions.FieldTypes[0],
                    View = TransactionSettingsOptions.FieldViews.Contains(f.View) ? f.View : TransactionSettingsOptions.FieldViews[0]
                };
            }).ToList();
        var custom = Fill(input.Custom, TransactionSettingsOptions.HeaderCustomFields, nameof(input.Custom));
        var attachments = Fill(input.Attachments, TransactionSettingsOptions.Attachments, nameof(input.Attachments));
        var declaration = (input.Declaration ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n");
        if (declaration.Length > MaxDeclaration) errors[nameof(input.Declaration)] = $"Up to {MaxDeclaration} characters.";
        if (errors.Count > 0)
            return Result.Invalid(errors);

        var failed = await repository.SaveHeaderAsync(voucherType, title,
            custom.Select(f => new TransactionField(f.Name!, f.Type, f.View)).ToList(),
            attachments.Select(f => new TransactionField(f.Name!, f.Type, f.View)).ToList(), declaration, ct);
        return failed == 0 ? Result.Ok() : Result.Invalid($"Custom[{failed - 1}].Type", $"{custom[failed - 1].Name} column datatype cannot be changed");
    }

    public async Task<Result> SaveVoucherAsync(int voucherType, TransactionVoucherInput input, CancellationToken ct = default)
    {
        var current = await GetAsync(voucherType, ct);
        if (!current.Succeeded)
            return current;
        if (await NodesWorkingAsync(ct))
            return NodesWorking;
        var stored = current.Value!.Voucher;

        // The header views must be one of each list (the desktop's "Select ... View" messages).
        var views = new (int Value, IReadOnlyList<string> List, string Message)[]
        {
            (input.DebitView, TransactionSettingsOptions.AccountViews, "Select DebitAcc View"),
            (input.CreditView, TransactionSettingsOptions.AccountViews, "Select CreditAcc View"),
            (input.CostCenterView, TransactionSettingsOptions.PlaceViews, "Select Costcenter View"),
            (input.WarehouseView, TransactionSettingsOptions.PlaceViews, "Select Warehouse View"),
            (input.PaymentTermsView, TransactionSettingsOptions.NormalReadonly, "Select Paymentterms View"),
            (input.CurrencyView, TransactionSettingsOptions.NormalReadonly, "Select Currency View"),
            (input.PlaceOfSupplyView, TransactionSettingsOptions.NormalReadonly, "Select Placeofsupply View"),
            (input.UpdateStockView, TransactionSettingsOptions.NormalHidden, "Select Updatestock View"),
            (input.CustomerOrderNoView, TransactionSettingsOptions.OrderNoViews, "Select Customerorderno View"),
            (input.OrderDateView, TransactionSettingsOptions.NormalReadonly, "Select Orderdate View"),
            (input.InvoiceDateView, TransactionSettingsOptions.NormalReadonly, "Select Invoicedate View"),
            (input.InvoiceNoView, TransactionSettingsOptions.NormalReadonly, "Select Invoiceno View"),
            (input.ShipToView, TransactionSettingsOptions.NormalReadonly, "Select Shipto View"),
            (input.MakeReceiptView, TransactionSettingsOptions.NormalHidden, "Select Make Receipt View")
        };
        if (views.FirstOrDefault(v => v.Value < 0 || v.Value >= v.List.Count) is { Message: { } badView })
            return Result.Invalid("", badView);
        var stockValue = (input.StockValue ?? "").Trim();
        if (stockValue.Length == 0)
            return Result.Invalid(nameof(input.StockValue), "Enter Formula for StockValue");
        if (stockValue != stored.StockValue)
            stockValue = Normalize(stockValue);

        // The body rows: exactly the stored (or default) columns, in the posted order; locked cells keep their stored values.
        var byName = stored.Body.GroupBy(r => r.DbName).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var posted = (input.Body ?? []).Where(r => byName.ContainsKey(r.DbName ?? "")).GroupBy(r => r.DbName).Select(g => g.First()).ToList();
        posted.AddRange(stored.Body.Where(s => posted.All(p => p.DbName != s.DbName)).Select(s => s));
        var errors = new Dictionary<string, string>();
        var body = new List<BodyColumnSetting>();
        for (var i = 0; i < posted.Count; i++)
        {
            var p = posted[i];
            var s = byName[p.DbName];
            var edit = BodyColumnSettings.Editable(p.DbName);
            var preload = (p.Preload ?? "").Trim();
            if (edit.Preload && preload.Length > MaxPreload) errors[$"Body[{i}].Preload"] = $"Up to {MaxPreload} characters.";
            var index = (p.Index ?? "").Trim();
            if (index.Length > 0 && !int.TryParse(index, out _)) errors[$"Body[{i}].Index"] = "Index is a number.";
            var formula = (p.Formula ?? "").Trim();
            body.Add(new BodyColumnSetting
            {
                DbName = s.DbName,
                FieldName = (p.FieldName ?? "").Trim(),
                Preload = edit.Preload ? preload : s.Preload,
                View = TransactionSettingsOptions.BodyViews.Contains(p.View) ? p.View : s.View,
                Index = index,
                Formula = edit.Formula ? (formula == (s.Formula ?? "") ? formula : Normalize(formula)) : s.Formula,
                FormulaType = edit.Formula && TransactionSettingsOptions.FormulaTypes.Contains(p.FormulaType) ? p.FormulaType : s.FormulaType,
                AddToNet = edit.AddToNet && TransactionSettingsOptions.YesNo.Contains(p.AddToNet) ? p.AddToNet : s.AddToNet,
                Roff = (p.Roff ?? "").Trim(),
                PostAccount = edit.PostAccount ? Math.Max(p.PostAccount, 0) : s.PostAccount,
                ColumnIndex = s.ColumnIndex,
                FieldType = edit.FieldType && TransactionSettingsOptions.FieldTypes.Contains(p.FieldType ?? "") ? p.FieldType : s.FieldType,
                Width = TransactionSettingsOptions.Widths.Contains(p.Width) ? p.Width : s.Width
            });
        }
        if (errors.Count > 0)
            return Result.Invalid(errors);

        // Index validation: two rows may not share an index.
        for (var i = 0; i < body.Count; i++)
        {
            var a = int.TryParse(body[i].Index, out var ia) ? ia : 0;
            for (var j = i + 1; j < body.Count; j++)
            {
                var b = int.TryParse(body[j].Index, out var ib) ? ib : 0;
                if (a == 0 && b == 0) continue;
                if (a == b)
                    return Result.Invalid($"Body[{j}].Index", $"Please change the SNo {j} and Selected index value {b} for SNo {i}");
            }
        }

        // A header field shown in the header (not "Body") cannot also be shown in the body.
        foreach (var r in body.Where(r => r.View is "Normal" or "Readonly" or "Mandatory"))
        {
            var message = r.DbName switch
            {
                "fcostcenter" when input.CostCenterView is 0 or 1 or 2 => "Please change the view in fcostcenter or change the view in costcenter view combobox",
                "fwarehouse" when input.WarehouseView is 0 or 1 or 2 => "Please change the view in fwarehouse or change the view in warehouse view combobox",
                "fcreditacc" when input.CreditView is 0 or 1 => "Please change the view in fcreditacc or change the view in CreditAcc view combobox",
                "fdebitacc" when input.DebitView is 0 or 1 => "Please change the view in fdebitacc or change the view in Debit view combobox",
                _ => null
            };
            if (message is not null)
                return Result.Invalid("", message);
        }

        var footer = Enumerable.Range(0, TransactionSettingsOptions.FooterInputs).Select(i =>
        {
            var s = stored.Footer[i];
            var p = input.Footer is not null && i < input.Footer.Count ? input.Footer[i] : s;
            var formula = (p.Formula ?? "").Trim();
            return new FooterInput(
                Clean(p.Text), s.DbName, s.Type,
                TransactionSettingsOptions.FieldViews.Contains(p.View) || p.View == s.View ? p.View : s.View,
                Math.Max(p.AccountPosting, 0),
                TransactionSettingsOptions.YesNo.Contains(p.AddToNet) ? p.AddToNet : s.AddToNet,
                Clean(p.Roff), Clean(p.Preload),
                formula == (s.Formula ?? "") ? formula : Normalize(formula),
                TransactionSettingsOptions.FormulaTypes.Contains(p.FormulaType) ? p.FormulaType : s.FormulaType);
        }).ToList();

        var defaults = new HeaderDefaults(
            Math.Max(input.DebitDefault, 0), input.DebitView, Math.Max(input.CreditDefault, 0), input.CreditView,
            Math.Max(input.CostCenterDefault, 0), input.CostCenterView, Math.Max(input.WarehouseDefault, 0), input.WarehouseView,
            Math.Max(input.PaymentTermsDefault, 0), input.PaymentTermsView, Math.Max(input.CurrencyDefault, 0), input.CurrencyView,
            Math.Max(input.PlaceOfSupplyDefault, 0), input.PlaceOfSupplyView, input.ShipTo, input.ShipToView, input.CustomerOrderNoView, input.OrderDateView,
            input.UpdateStock, input.UpdateStockView, input.MakeReceipt, input.MakeReceiptView, input.InvoiceDateView, input.InvoiceNoView,
            input.UpdateFinance, input.RoundOff, Math.Max(input.RoundOffAccount, 0), stockValue);
        var failed = await repository.SaveVoucherAsync(voucherType, defaults, input.ProductPick is 1 or 2 ? input.ProductPick : 0, body, footer, ct);
        return failed is { } row ? Result.Invalid($"Body[{row}].FieldType", $"{body[row].FieldName} column datatype cannot be changed") : Result.Ok();
    }

    public async Task<Result<IReadOnlyList<ComboValueInput>>> ComboValuesAsync(int voucherType, bool body, int column, CancellationToken ct = default)
    {
        var current = await GetAsync(voucherType, ct);
        if (!current.Succeeded)
            return Result<IReadOnlyList<ComboValueInput>>.From(current);
        if (column < 1 || column > (body ? current.Value!.Voucher.Body.Count : TransactionSettingsOptions.HeaderCustomFields))
            return Result<IReadOnlyList<ComboValueInput>>.From(Result.NotFound("Field not found."));
        var stored = (await repository.ComboValuesAsync(voucherType, body, column, ct)).Take(MasterSettingsOptions.ComboValues).ToList();
        return Result<IReadOnlyList<ComboValueInput>>.Ok(Enumerable.Range(1, MasterSettingsOptions.ComboValues)
            .Select(n => n <= stored.Count ? stored[n - 1] : new ComboValueInput { Seq = n }).ToList());
    }

    public async Task<Result> SaveComboValuesAsync(int voucherType, bool body, int column, IReadOnlyList<ComboValueInput> values, CancellationToken ct = default)
    {
        var current = await ComboValuesAsync(voucherType, body, column, ct);
        if (!current.Succeeded)
            return current;
        var ids = current.Value!.Where(v => v.Id > 0).Select(v => v.Id).ToHashSet();
        await repository.SaveComboValuesAsync(voucherType, body, column, values.Take(MasterSettingsOptions.ComboValues).Select(v => new ComboValueInput
        {
            Id = ids.Contains(v.Id) ? v.Id : 0, Seq = v.Seq, Name = (v.Name ?? "").Trim(),
            View = MasterSettingsOptions.ComboViews.Contains(v.View) ? v.View : "Normal"
        }).ToList(), ct);
        return Result.Ok();
    }

    /// <summary>A formula as the formula panel writes it: its known terms in the panel's order, "-" kept.</summary>
    private static string Normalize(string formula)
    {
        var (terms, minus) = TransactionSettingsOptions.ParseFormula(formula);
        return TransactionSettingsOptions.ComposeFormula(terms, minus);
    }

    /// <summary>The desktop removes commas and apostrophes from the free text it stores.</summary>
    private static string Clean(string? s) => (s ?? "").Trim().Replace(",", "").Replace("'", "");
}
