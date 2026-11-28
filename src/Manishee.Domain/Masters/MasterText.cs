namespace Manishee.Domain.Masters;

/// <summary>
/// A master offered in a type-to-search box: shown as "Name (Code)", or as "Code (Name)" when its master searches by
/// code (<see cref="CodeFirst"/>); just the name when it has no code.
/// </summary>
public sealed record MasterOption(int Id, string Name, string Code)
{
    /// <summary>The master's settings search by code (Master Settings › Search by Code): the code leads.</summary>
    public bool CodeFirst { get; init; }

    public string Text => MasterText.Of(Name, Code, CodeFirst);
}

/// <summary>
/// The text of type-to-search boxes (customers, products, accounts, groups): the master's name and code, never its
/// internal id. The page carries the id beside each entry; the server resolves the posted text itself.
/// </summary>
public static class MasterText
{
    /// <summary>"Name (Code)", or "Code (Name)" when <paramref name="codeFirst"/>; the name alone without a code.</summary>
    public static string Of(string? name, string? code, bool codeFirst = false)
    {
        var n = name?.Trim() ?? "";
        var c = code?.Trim() ?? "";
        return c.Length == 0 ? n : codeFirst ? $"{c} ({n})" : $"{n} ({c})";
    }

    /// <summary>
    /// The master a posted box text means: the exact entry ("Name (Code)" or "Code (Name)", whichever way it was shown),
    /// else a unique exact name or code — the code first when the master searches by code — (case-insensitive); the
    /// older "Name #id" form is still understood. 0 when nothing (or several) match.
    /// </summary>
    public static int Resolve(string? text, IReadOnlyCollection<MasterOption> options)
    {
        var t = text?.Trim() ?? "";
        if (t.Length == 0)
            return 0;
        var hash = t.LastIndexOf('#');
        if (hash >= 0 && int.TryParse(t[(hash + 1)..].Trim(), out var legacy) && options.Any(o => o.Id == legacy))
            return legacy;
        Func<MasterOption, bool> byName = o => string.Equals(o.Name.Trim(), t, StringComparison.OrdinalIgnoreCase);
        Func<MasterOption, bool> byCode = o => o.Code.Trim().Length > 0 && string.Equals(o.Code.Trim(), t, StringComparison.OrdinalIgnoreCase);
        var codeFirst = options.Any(o => o.CodeFirst);
        foreach (var match in new Func<MasterOption, bool>[]
                 {
                     o => string.Equals(o.Text, t, StringComparison.OrdinalIgnoreCase),
                     o => string.Equals(Of(o.Name, o.Code, !o.CodeFirst), t, StringComparison.OrdinalIgnoreCase),
                     codeFirst ? byCode : byName,
                     codeFirst ? byName : byCode
                 })
        {
            var found = options.Where(match).Select(o => o.Id).Distinct().Take(2).ToList();
            if (found.Count == 1)
                return found[0];
            if (found.Count > 1)
                return 0;
        }
        return 0;
    }
}

/// <summary>The masters whose settings say whether they are searched (and listed) by name or by code.</summary>
public enum SearchMaster { Account, Product, CostCenter, ShipTo, Warehouse }

/// <summary>
/// Master Settings › Search by Name / Code, per master (fcustomer in each *mastersettings row 0; the desktop's
/// CustomerSearch, ProductSearch, CostcenterSearch, ShiptoSearch, WarehouseSearch): true = by code.
/// </summary>
public sealed record MasterSearchModes(bool Account, bool Product, bool CostCenter, bool ShipTo, bool Warehouse)
{
    public static readonly MasterSearchModes AllByName = new(false, false, false, false, false);

    public bool ByCode(SearchMaster master) => master switch
    {
        SearchMaster.Account => Account, SearchMaster.Product => Product, SearchMaster.CostCenter => CostCenter,
        SearchMaster.ShipTo => ShipTo, _ => Warehouse
    };
}
