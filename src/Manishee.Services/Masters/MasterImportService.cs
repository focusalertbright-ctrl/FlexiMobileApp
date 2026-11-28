using System.Globalization;
using Manishee.Data.Masters;
using Manishee.Data.TreeMasters;
using Manishee.Domain.Masters;
using Manishee.Domain.TreeMasters;
using Manishee.Services.Common;
using Manishee.Services.Security;
using Trees = Manishee.Domain.TreeMasters.TreeMasters;

namespace Manishee.Services.Masters;

/// <summary>A loaded sheet: each line's cells by grid column (as many as the grid has), or why it could not be loaded.</summary>
public sealed record MasterImportSheet(IReadOnlyList<string[]> Rows, string? Error);

/// <summary>What Import did. The desktop stops at the first line it refuses; the lines before it stay saved.</summary>
public sealed class MasterImportResult
{
    public string? Error { get; init; }

    /// <summary>The sheet line (1 = the first line under the header) the error is about.</summary>
    public int ErrorLine { get; init; }
    public int Added { get; init; }
    public int Updated { get; init; }

    /// <summary>Lines whose name exists, left alone without "Update Data If Name Exists".</summary>
    public int Skipped { get; init; }

    /// <summary>Lines the database refused (the desktop passes over them without a message).</summary>
    public IReadOnlyList<string> NotSaved { get; init; } = [];
}

/// <summary>A sheet line (1 = the first line under the header) that fails the import checks, and its first problem.</summary>
public sealed record MasterImportLineError(int Line, string Message);

public interface IMasterImportService
{
    bool CanView(MasterImportDefinition def);

    /// <summary>LoadData: from the second row on, each row's cells by position into the grid's columns.</summary>
    MasterImportSheet Read(MasterImportDefinition def, Stream file, string fileName);

    /// <summary>btn_save_Click_1's checks, run when the table loads: every line's first problem (empty when all lines are fine).</summary>
    Task<IReadOnlyList<MasterImportLineError>> ValidateAsync(MasterImportDefinition def, IReadOnlyList<string[]> rows, bool updateExisting, CancellationToken ct = default);

    /// <summary>
    /// btn_save_Click_1: each line in turn is added, updated (when the name exists and update is on) or left. The lines are
    /// checked again first, as the data may have changed since they loaded; nothing is saved when one fails.
    /// </summary>
    Task<MasterImportResult> ImportAsync(MasterImportDefinition def, IReadOnlyList<string[]> rows, bool updateExisting, CancellationToken ct = default);

    /// <summary>"Sample Excel File Download": the grid's header row.</summary>
    (string FileName, byte[] Content) Template(MasterImportDefinition def);
}

/// <summary>Admin › Product / Costcenter / Warehouse / Account / Shipto / Tax / Unit / Payment Terms Master Import.</summary>
public sealed class MasterImportService(
    IMasterImportRepository imports, ITreeMasterRepository trees, ITaxRepository taxes, IUnitRepository units, IPaymentTermRepository terms,
    ICurrentUser user, TimeProvider clock) : IMasterImportService
{
    public bool CanView(MasterImportDefinition def) => user.HasRight(def.RightsItem, "view");

    public MasterImportSheet Read(MasterImportDefinition def, Stream file, string fileName)
    {
        if (!ExcelFiles.IsExcelName(fileName))
            return new([], "Invalid Excel File");
        try
        {
            var sheet = ExcelFiles.ReadRows(file);
            var rows = sheet.Skip(1)
                .Select(r => Enumerable.Range(0, def.Columns.Count).Select(c => c < r.Length ? ExcelFiles.Text(r[c]) : "").ToArray())
                .Where(r => r.Any(c => c.Length > 0))  // rows left empty below the data are not lines
                .ToList();
            return rows.Count == 0 ? new([], "No Data Found") : new(rows, null);
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            return new([], "Data Cannot be Loaded");
        }
    }

    public (string FileName, byte[] Content) Template(MasterImportDefinition def) => (def.SampleName + ".xlsx", ExcelFiles.Xlsx(def.Columns));

    // ---------------------------------------------------------------- import

    /// <summary>A grid row read the desktop's way: text trimmed, int.Parse / double.Parse falling back to a default.</summary>
    private sealed class Line(string[] cells)
    {
        public string S(int i) => i < cells.Length ? cells[i].Trim() : "";
        public int I(int i, int fallback = 0) => int.TryParse(S(i), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : fallback;
        public double D(int i) => double.TryParse(S(i), NumberStyles.Float, CultureInfo.InvariantCulture, out var n) ? n : 0;
        public bool Has(int i) => S(i).Length > 0;

        /// <summary>A date column (an Excel serial number or a typed date); the desktop's empty date is 1900-01-01.</summary>
        public DateTime Date(int i) => ExcelFiles.CellDate(S(i)) ?? new DateTime(1900, 1, 1);
    }

    /// <summary>One line's outcome: refused (stops the import), or what was done.</summary>
    private enum Done { Added, Updated, Skipped }
    private sealed class Refused(string message) : Exception(message);

    public async Task<MasterImportResult> ImportAsync(MasterImportDefinition def, IReadOnlyList<string[]> rows, bool updateExisting, CancellationToken ct = default)
    {
        if (rows.Count == 0)
            return new MasterImportResult { Error = "No Data Found" };
        // The lines are checked when the table loads (ValidateAsync); this guards against data changed since (or a tampered post).
        if ((await ValidateAsync(def, rows, updateExisting, ct)).FirstOrDefault() is { } bad)
            return new MasterImportResult { Error = bad.Message, ErrorLine = bad.Line };
        int added = 0, updated = 0, skipped = 0;
        var notSaved = new List<string>();
        for (var i = 0; i < rows.Count; i++)
        {
            Done done;
            try
            {
                done = await ImportLineAsync(def, new Line(rows[i]), i + 1, updateExisting, ct);
            }
            catch (Refused r)
            {
                return new MasterImportResult { Error = r.Message, ErrorLine = i + 1, Added = added, Updated = updated, Skipped = skipped, NotSaved = notSaved };
            }
            catch (Exception e) when (e is System.Data.Common.DbException or InvalidCastException or FormatException or OverflowException)
            {
                notSaved.Add($"Line {i + 1}: {e.Message}");
                continue;
            }
            switch (done)
            {
                case Done.Added: added++; break;
                case Done.Updated: updated++; break;
                default: skipped++; break;
            }
        }
        return new MasterImportResult { Added = added, Updated = updated, Skipped = skipped, NotSaved = notSaved };
    }

    // ---- checks (the save code's refusals, without saving)

    /// <summary>
    /// The names and codes of the lines above: Import saves them before it reaches a line, so a group added by an earlier
    /// line is valid and a code an earlier line took (for another name) is a duplicate.
    /// </summary>
    private sealed class SheetSoFar
    {
        private readonly HashSet<string> _names = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _codes = new(StringComparer.OrdinalIgnoreCase);

        public bool HasName(string name) => _names.Contains(name);
        public bool CodeTaken(string code, string name) => _codes.TryGetValue(code, out var other) && !string.Equals(other, name, StringComparison.OrdinalIgnoreCase);

        public void Add(string name, string code)
        {
            if (name.Length == 0)
                return;
            _names.Add(name);
            if (code.Length > 0)
                _codes.TryAdd(code, name);
        }
    }

    public async Task<IReadOnlyList<MasterImportLineError>> ValidateAsync(MasterImportDefinition def, IReadOnlyList<string[]> rows, bool updateExisting,
        CancellationToken ct = default)
    {
        var errors = new List<MasterImportLineError>();
        var sheet = new SheetSoFar();
        for (var i = 0; i < rows.Count; i++)
        {
            var line = new Line(rows[i]);
            if (await CheckLineAsync(def.Kind, line, i + 1, updateExisting, sheet, ct) is { } error)
                errors.Add(new MasterImportLineError(i + 1, error));
            sheet.Add(line.S(0), line.S(1));
        }
        return errors;
    }

    private static TreeMasterDefinition? TreeFor(MasterImportKind kind) => kind switch
    {
        MasterImportKind.Product => Trees.Product,
        MasterImportKind.CostCenter => Trees.CostCenter,
        MasterImportKind.Warehouse => Trees.Warehouse,
        MasterImportKind.ShipTo => Trees.ShipTo,
        MasterImportKind.Account => Trees.Account,
        _ => null
    };

    /// <summary>
    /// One line's first problem, in the order the save code refuses it; null when the line is fine. A name already in the
    /// master, or on a line above, is refused unless "Update Data If Name Exists" is ticked (the line then updates that row).
    /// </summary>
    private async Task<string?> CheckLineAsync(MasterImportKind kind, Line line, int number, bool updateExisting, SheetSoFar sheet, CancellationToken ct)
    {
        var name = line.S(0);
        if (name.Length == 0)
            return "Name Cannot be Empty";
        var tree = TreeFor(kind);
        var table = tree?.MasterTable ?? kind switch { MasterImportKind.Tax => "fl_taxmaster", MasterImportKind.Unit => "fl_unitsmaster", _ => "fl_paymentterms" };
        var id = await imports.IdByNameAsync(table, name, ct);
        if (!updateExisting && sheet.HasName(name))
            return $"Name {name} is repeated in the file";
        if (!updateExisting && id > 0)
            return $"Name {name} already exists";
        var code = line.S(1);
        var codeMessage = kind switch
        {
            MasterImportKind.Product => "Duplicate Code Found !!!!! (ProductmasterExistsCode)",
            MasterImportKind.CostCenter => "Duplicate Code Found !!!!! (CostcentermasterExistsCode)",
            MasterImportKind.Warehouse => "Duplicate Code Found !!!!! (WarehousemasterExistsCode)",
            MasterImportKind.ShipTo => "Duplicate Code Found !!!!! (ShipToExistsCode)",
            MasterImportKind.Account => $"Duplicate Code Found !!!!! Row No : {number} : {code}",
            MasterImportKind.Tax => "Duplicate Code Found !!!!! (Tax Master)",
            MasterImportKind.Unit => "Duplicate Code Found !!!!! (Units Master)",
            _ => "Duplicate Code Found !!!!! (Payment Terms)"
        };

        if (tree is not null)
        {
            if (code.Length > 0 && (sheet.CodeTaken(code, name) || await trees.CodeExistsAsync(tree, code, id, ct)))
                return codeMessage;
            var group = line.S(2);
            if (!sheet.HasName(group) && await imports.IdByNameAsync(tree.MasterTable, group, ct) == 0)
                return "Group Invalid";
            switch (kind)
            {
                case MasterImportKind.Account:
                    if (await imports.IdByNameAsync("fl_accountype", line.S(28), ct) == 0)
                        return "AccountType Cannot be Empty";
                    break;
                case MasterImportKind.Product:
                    if (await imports.IdByNameAsync("fl_productype", line.S(5), ct) == 0)
                        return "Account type missing";
                    if (await imports.IdByNameAsync("fl_productvaluationmethod", line.S(22), ct) == 0)
                        return "Valuation method missing";
                    break;
                default:  // the contact masters
                    if (line.S(3).Length == 0)
                        return "Print Name Cannot be Empty";
                    break;
            }
            return null;
        }

        if (code.Length > 0 && (sheet.CodeTaken(code, name) || await (kind switch
            {
                MasterImportKind.Tax => taxes.CodeExistsAsync(code, id, ct),
                MasterImportKind.Unit => units.CodeExistsAsync(code, id, ct),
                _ => terms.CodeExistsAsync(code, id, ct)
            })))
            return codeMessage;
        if (kind == MasterImportKind.Tax)
        {
            if (line.S(3).Length == 0)
                return "Print Name Cannot be Empty";
            // CGST, SGST and IGST (columns 6-8): required, and a number (decimals allowed, e.g. 9 or 2.5).
            foreach (var (column, caption) in new[] { (6, "CGST"), (7, "SGST"), (8, "IGST") })
            {
                if (line.S(column).Length == 0)
                    return $"{caption} Cannot be Empty";
                if (!double.TryParse(line.S(column), NumberStyles.Float, CultureInfo.InvariantCulture, out var rate) || !double.IsFinite(rate))
                    return $"{caption} must be a number (e.g. 9 or 2.5)";
            }
        }
        if (kind == MasterImportKind.PaymentTerms)
        {
            // Credit days (column 3): required, and a whole number of days (no decimals).
            if (line.S(3).Length == 0)
                return "Credit Days Cannot be Empty";
            if (!int.TryParse(line.S(3), NumberStyles.Integer, CultureInfo.InvariantCulture, out var days) || days < 0)
                return "Credit Days must be a whole number (e.g. 30)";
        }
        return null;
    }

    private Task<Done> ImportLineAsync(MasterImportDefinition def, Line line, int number, bool update, CancellationToken ct) => def.Kind switch
    {
        MasterImportKind.Product => ProductAsync(line, update, ct),
        MasterImportKind.CostCenter => ContactMasterAsync(Trees.CostCenter, line, update, ct),
        MasterImportKind.Warehouse => ContactMasterAsync(Trees.Warehouse, line, update, ct),
        MasterImportKind.ShipTo => ContactMasterAsync(Trees.ShipTo, line, update, ct),
        MasterImportKind.Account => AccountAsync(line, number, update, ct),
        MasterImportKind.Tax => TaxAsync(line, update, ct),
        MasterImportKind.Unit => UnitAsync(line, update, ct),
        MasterImportKind.PaymentTerms => PaymentTermsAsync(line, update, ct),
        _ => throw new ArgumentOutOfRangeException(nameof(def))
    };

    private int UserOr(int id) => id > 0 ? id : user.UserId;
    private DateTime Now => clock.GetLocalNow().DateTime;

    // ---- tree masters (Insert* / Update*details procedures through the master screens' repository)

    /// <summary>Name, its id (0 when new) and the duplicate-code check every import starts with.</summary>
    private async Task<(string Name, string Code, int Id)> NameAndCodeAsync(TreeMasterDefinition def, Line line, string codeMessage, CancellationToken ct)
    {
        var name = line.S(0);
        if (name.Length == 0)
            throw new Refused("Name Cannot be Empty");
        var id = await imports.IdByNameAsync(def.MasterTable, name, ct);
        var code = line.S(1);
        if (code.Length > 0 && await trees.CodeExistsAsync(def, code, id, ct))
            throw new Refused(codeMessage);
        return (name, code, id);
    }

    private async Task<int> GroupAsync(TreeMasterDefinition def, string group, CancellationToken ct)
    {
        var id = await imports.IdByNameAsync(def.MasterTable, group, ct);
        return id == 0 ? throw new Refused("Group Invalid") : id;
    }

    /// <summary>
    /// Adds the row, or rewrites the stored one with the sheet's values when the name exists and update is on. On update the
    /// sequence, default flag and pictures stay as stored (the desktop reset the sequence and replaced pictures with its blank).
    /// </summary>
    private async Task<Done> SaveTreeAsync(TreeMasterDefinition def, int id, bool update, Dictionary<string, object?> values, IReadOnlyList<string> custom,
        ProductSideWrite? product, CancellationToken ct, Func<int, Task>? after = null)
    {
        if (id > 0 && !update)
            return Done.Skipped;
        var write = new TreeMasterWrite
        {
            Values = values, Custom = custom, Images = new byte[]?[5], UserId = user.UserId, IsActive = true, Now = Now, Product = product
        };
        if (id == 0)
        {
            var newId = await trees.InsertAsync(def, write, ct);
            if (newId <= 0)
                throw new InvalidOperationException("Not saved.");
            if (after is not null)
                await after(newId);
            return Done.Added;
        }
        var existing = await trees.GetAsync(def, id, ct) ?? throw new InvalidOperationException("Not found.");
        var merged = new Dictionary<string, object?>(existing.Row, StringComparer.OrdinalIgnoreCase);
        foreach (var (k, v) in values)
            if (k is not "fdefaultacc")
                merged[k] = v;
        if (await trees.UpdateAsync(def, id, new TreeMasterWrite
            {
                Values = merged, Custom = custom, Images = write.Images, UserId = write.UserId, IsActive = existing.IsActive, Now = write.Now, Product = product
            }, ct) != 1)
            throw new InvalidOperationException("Update Failed");
        if (after is not null)
            await after(id);
        return Done.Updated;
    }

    private static List<string> Custom(Line line, int first, int count) =>
        Enumerable.Range(0, 10).Select(i => i < count ? line.S(first + i) : "").ToList();

    /// <summary>frm_costcenter_m / frm_warehousemaster / frm_shipto_m: the contact masters' 48-column grid.</summary>
    private async Task<Done> ContactMasterAsync(TreeMasterDefinition def, Line line, bool update, CancellationToken ct)
    {
        var codeMessage = def == Trees.CostCenter ? "Duplicate Code Found !!!!! (CostcentermasterExistsCode)"
            : def == Trees.Warehouse ? "Duplicate Code Found !!!!! (WarehousemasterExistsCode)" : "Duplicate Code Found !!!!! (ShipToExistsCode)";
        var (name, code, id) = await NameAndCodeAsync(def, line, codeMessage, ct);
        var group = await GroupAsync(def, line.S(2), ct);
        var printName = line.S(3);
        if (printName.Length == 0)
            throw new Refused("Print Name Cannot be Empty");

        // Ship To has no Budget / Printer column: its columns from Area on sit one place to the left.
        var shipTo = def == Trees.ShipTo;
        var o = shipTo ? -1 : 0;
        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["fname"] = name, ["fcode"] = code, ["fgrpid"] = group, ["fprintname"] = printName,
            ["fcountrycode"] = line.S(4), ["fmobile"] = line.S(5), ["fextn"] = line.S(6), ["falterphone"] = line.S(7), ["femail"] = line.S(8),
            ["fdob"] = line.Date(9), ["fannivarsary"] = line.Date(10), ["faddress"] = line.S(11),
            ["farea"] = await imports.IdByNameAsync("fl_area", line.S(13 + o), ct), ["fpincode"] = line.S(14 + o),
            ["fcity"] = await imports.IdByNameAsync("fl_city", line.S(15 + o), ct),
            ["fstate"] = await imports.IdByNameAsync("fl_state", line.S(16 + o), ct),
            ["fcountry"] = await imports.IdByNameAsync("fl_country", line.S(17 + o), ct),
            ["fGSTIN"] = line.S(18 + o), ["fpan"] = line.S(19 + o), ["ftypeoftexpayer"] = line.I(20 + o), ["fbusinesstype"] = line.I(21 + o),
            ["fshipto"] = line.I(22 + o), ["freffername"] = line.S(23 + o), ["freffernamemobileno"] = line.S(24 + o),
            ["fcustomersource"] = line.I(25 + o), ["fcreditdays"] = (double)line.I(26 + o), ["fcreditlimit"] = line.D(27 + o),
            ["ftamilname"] = line.S(28 + o), ["fAccounType"] = line.I(29 + o, 1), ["fGtype"] = line.I(30 + o), ["fIsGrp"] = line.I(31 + o),
            ["fPayTerms"] = await imports.IdByNameAsync("fl_paymentterms", line.S(32 + o), ct),
            ["fdefaultacc"] = line.I(36 + o)
        };
        if (def == Trees.CostCenter)
            values["fbudget"] = line.D(12);
        if (def == Trees.Warehouse)
            values["fprinter"] = line.I(12);
        // Cost Center takes its cost center as a number, Warehouse and Ship To by name.
        values["fcostcenter"] = def == Trees.CostCenter ? line.I(33) : await imports.IdByNameAsync("fl_costcentermaster", line.S(33 + o), ct);
        if (shipTo)
            values["fcustid"] = line.I(37);
        return await SaveTreeAsync(def, id, update, values, Custom(line, 38, 9), null, ct);
    }

    /// <summary>frm_masterimp (Account Master): names for the lookups, Account Type required, fGtype from the group.</summary>
    private async Task<Done> AccountAsync(Line line, int number, bool update, CancellationToken ct)
    {
        var def = Trees.Account;
        var name = line.S(0);
        if (name.Length == 0)
            throw new Refused("Name Cannot be Empty");
        var code = line.S(1);
        var id = await imports.IdByNameAsync(def.MasterTable, name, ct);
        if (code.Length > 0 && await trees.CodeExistsAsync(def, code, id, ct))
            throw new Refused($"Duplicate Code Found !!!!! Row No : {number} : {code}");
        var group = await GroupAsync(def, line.S(2), ct);
        var accountType = await imports.IdByNameAsync("fl_accountype", line.S(28), ct);
        if (accountType == 0)
            throw new Refused("AccountType Cannot be Empty");

        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["fname"] = name, ["fcode"] = code, ["fgrpid"] = group, ["fprintname"] = line.S(3),
            ["fcountrycode"] = line.S(4), ["fmobile"] = line.S(5), ["fextn"] = line.S(6), ["falterphone"] = line.S(7), ["femail"] = line.S(8),
            ["fdob"] = line.Date(9), ["fannivarsary"] = line.Date(10), ["faddress"] = line.S(11),
            ["farea"] = await imports.IdByNameAsync("fl_area", line.S(12), ct), ["fpincode"] = line.S(13),
            ["fcity"] = await imports.IdByNameAsync("fl_city", line.S(14), ct),
            ["fstate"] = await imports.IdByNameAsync("fl_state", line.S(15), ct),
            ["fcountry"] = await imports.IdByNameAsync("fl_country", line.S(16), ct),
            ["fGSTIN"] = line.S(17), ["fpan"] = line.S(18),
            ["ftypeoftexpayer"] = await imports.IdByNameAsync("fl_taxpayer", line.S(19), ct),
            ["fbusinesstype"] = await imports.IdByNameAsync("fl_businesstype", line.S(20), ct),
            ["fshipto"] = await imports.IdByNameAsync("fl_shiptomaster", line.S(21), ct),
            ["freffername"] = line.S(22), ["freffernamemobileno"] = line.S(23),
            ["fcustomersource"] = 0,  // the desktop reads the Customer Source text but never turns it into an id
            ["fcreditdays"] = (double)line.I(25), ["fcreditlimit"] = line.D(26), ["ftamilname"] = line.S(27),
            ["fAccounType"] = accountType, ["fGtype"] = await imports.AccountTypeAsync(def.MasterTable, group, ct), ["fIsGrp"] = line.I(29),
            ["fPayTerms"] = await imports.IdByNameAsync("fl_paymentterms", line.S(30), ct),
            ["fcostcenter"] = await imports.IdByNameAsync("fl_costcentermaster", line.S(31), ct),
            ["fdefaultacc"] = 0
        };
        return await SaveTreeAsync(def, id, update, values, Custom(line, 32, 9), null, ct);
    }

    /// <summary>frm_product_m: product type and valuation method required; units and both rate rows written with it.</summary>
    private async Task<Done> ProductAsync(Line line, bool update, CancellationToken ct)
    {
        var def = Trees.Product;
        var (name, code, id) = await NameAndCodeAsync(def, line, "Duplicate Code Found !!!!! (ProductmasterExistsCode)", ct);
        var group = await GroupAsync(def, line.S(2), ct);
        var productType = await imports.IdByNameAsync("fl_productype", line.S(5), ct);
        if (productType == 0)
            throw new Refused("Account type missing");
        var valuation = await imports.IdByNameAsync("fl_productvaluationmethod", line.S(22), ct);
        if (valuation == 0)
            throw new Refused("Valuation method missing");

        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["fname"] = name, ["fcode"] = code, ["fgrpid"] = group, ["fprintname"] = line.S(3), ["ftamilname"] = line.S(4),
            ["fAccounType"] = productType, ["fGtype"] = await imports.AccountTypeAsync(def.MasterTable, group, ct), ["fIsGrp"] = line.I(7),
            ["fproductcategory"] = await imports.IdByNameAsync("fl_productcategory", line.S(8), ct), ["fHSNCode"] = line.S(9),
            ["ftax"] = await imports.IdByNameAsync("fl_taxmaster", line.S(10), ct),
            ["fcostcenter"] = await imports.IdByNameAsync("fl_costcentermaster", line.S(11), ct),
            ["fwarehouse"] = await imports.IdByNameAsync("fl_warehouse", line.S(12), ct),
            // The desktop's InsertProductMaster / UpdateProductMaster always send 0 for these.
            ["fpricebookid"] = 0, ["ftaxpurchase"] = 0, ["fsafe1"] = 0, ["fsafe2"] = 0, ["fsafe3"] = 0,
            ["fratetype"] = line.I(14), ["fIsalesitem"] = line.I(19), ["fAllowNegativeStk"] = line.I(20), ["fIsReturnAllow"] = line.I(21),
            ["fValuationMethod"] = valuation, ["fRoorder"] = line.D(23), ["fIgnoreExpiry"] = line.I(24),
            ["fbarcode"] = line.S(25), ["fbarcode1"] = line.S(26), ["fbarcode2"] = line.S(27),
            ["fbrand"] = line.I(62), ["fcounter"] = line.I(63), ["fproductloc"] = line.I(64), ["fmanufacturer"] = line.I(65),
            ["fpharmcology"] = line.I(66), ["fmedicalorrestcategory"] = line.I(67), ["fformulation"] = line.I(68), ["fSchedule"] = line.I(69),
            ["fIndication"] = line.S(70), ["fbom"] = line.I(71), ["fsetid"] = line.I(72), ["fdefaultacc"] = line.I(75)
        };
        var unitsWrite = new UnitConversion(
            await imports.IdByNameAsync("fl_unitsmaster", line.S(38), ct), await imports.IdByNameAsync("fl_unitsmaster", line.S(39), ct),
            await imports.IdByNameAsync("fl_unitsmaster", line.S(40), ct), [0, 0, 0], [0, 0, 0]);

        var priceBook = await imports.IdByNameAsync("fl_productpricebook", line.S(13), ct);
        var date = line.Date(61);
        var salesTax = await imports.IdByNameAsync("fl_taxmaster", line.S(59), ct);
        var purchaseTax = await imports.IdByNameAsync("fl_taxmaster", line.S(60), ct);
        var selling = new MasterImportRate(RateKinds.Selling, priceBook, date, Enumerable.Range(41, 9).Select(line.D).ToList(), salesTax, purchaseTax);
        var buying = new MasterImportRate(RateKinds.Buying, priceBook, date, Enumerable.Range(50, 9).Select(line.D).ToList(), salesTax, purchaseTax);

        return await SaveTreeAsync(def, id, update, values, Custom(line, 28, 10), new ProductSideWrite(unitsWrite, Rates: null), ct, async productId =>
        {
            await imports.WriteRateAsync(productId, selling, ct);
            await imports.WriteRateAsync(productId, buying, ct);
        });
    }

    // ---- simple masters (their screens' repositories: the same Insert / Update procedures)

    private static async Task<int> NameAndCodeAsync<T>(IMasterImportRepository imports, Data.Common.IMasterRepository<T> repository, string table, Line line,
        string codeMessage, CancellationToken ct) where T : class, IMasterEntity
    {
        if (line.S(0).Length == 0)
            throw new Refused("Name Cannot be Empty");
        var id = await imports.IdByNameAsync(table, line.S(0), ct);
        if (line.S(1).Length > 0 && await repository.CodeExistsAsync(line.S(1), id, ct))
            throw new Refused(codeMessage);
        return id;
    }

    /// <summary>A status column: 0 is inactive; an empty one is active (the desktop's missing column gave 0, i.e. inactive).</summary>
    private static bool Active(Line line, int i) => !line.Has(i) || line.I(i) != 0;

    /// <summary>frm_tax: the 27-column grid; the user by name.</summary>
    private async Task<Done> TaxAsync(Line line, bool update, CancellationToken ct)
    {
        var id = await NameAndCodeAsync(imports, taxes, "fl_taxmaster", line, "Duplicate Code Found !!!!! (Tax Master)", ct);
        if (line.S(3).Length == 0)
            throw new Refused("Print Name Cannot be Empty");
        if (id > 0 && !update)
            return Done.Skipped;
        var tax = new TaxMaster
        {
            Id = id, SeqId = id > 0 ? (await taxes.GetAsync(id, ct))?.SeqId ?? 0 : 0,
            Name = line.S(0), Code = line.S(1), PrintName = line.S(3), TamilName = line.S(4), TaxType = line.I(5),
            Cgst = line.D(6), Sgst = line.D(7), Igst = line.D(8), Cess = line.D(9),
            ExtraTaxes = Enumerable.Range(10, 10).Select(line.D).ToArray(), TaxVoucher = line.I(20), IsActive = Active(line, 22)
        };
        var userId = UserOr(await imports.IdByNameAsync("fl_user", line.S(21), ct));
        if (id == 0)
            return await taxes.InsertAsync(tax, userId, Now, ct) > 0 ? Done.Added : throw new InvalidOperationException("Not saved.");
        return await taxes.UpdateAsync(tax, userId, Now, ct) == 1 ? Done.Updated : throw new InvalidOperationException("Update Failed");
    }

    /// <summary>frm_unitm: Name, Code, Decimalpoints, user.</summary>
    private async Task<Done> UnitAsync(Line line, bool update, CancellationToken ct)
    {
        var id = await NameAndCodeAsync(imports, units, "fl_unitsmaster", line, "Duplicate Code Found !!!!! (Units Master)", ct);
        if (id > 0 && !update)
            return Done.Skipped;
        var unit = new UnitMaster
        {
            Id = id, SeqId = id > 0 ? (await units.GetAsync(id, ct))?.SeqId ?? 0 : 0,
            Name = line.S(0), Code = line.S(1), DecimalPoints = (int)line.D(2), IsActive = true
        };
        if (id == 0)
            return await units.InsertAsync(unit, UserOr(line.I(3)), Now, ct) > 0 ? Done.Added : throw new InvalidOperationException("Not saved.");
        return await units.UpdateAsync(unit, UserOr(line.I(3)), Now, ct) == 1 ? Done.Updated : throw new InvalidOperationException("Update Failed");
    }

    /// <summary>frm_payterms: Name, Code, grpid, creditdays, discount, termtype, user.</summary>
    private async Task<Done> PaymentTermsAsync(Line line, bool update, CancellationToken ct)
    {
        var id = await NameAndCodeAsync(imports, terms, "fl_paymentterms", line, "Duplicate Code Found !!!!! (Payment Terms)", ct);
        if (id > 0 && !update)
            return Done.Skipped;
        var term = new PaymentTerm
        {
            Id = id, SeqId = id > 0 ? (await terms.GetAsync(id, ct))?.SeqId ?? 0 : 0,
            Name = line.S(0), Code = line.S(1), CreditDays = line.I(3), IsActive = true
        };
        Done done;
        if (id == 0)
        {
            id = await terms.InsertAsync(term, UserOr(line.I(6)), Now, ct);
            done = id > 0 ? Done.Added : throw new InvalidOperationException("Not saved.");
        }
        else
            done = await terms.UpdateAsync(term, UserOr(line.I(6)), Now, ct) == 1 ? Done.Updated : throw new InvalidOperationException("Update Failed");
        await imports.SetPaymentTermExtrasAsync(id, line.D(4), line.I(5), ct);
        return done;
    }
}
