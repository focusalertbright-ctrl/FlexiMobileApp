namespace Manishee.Domain.Security;

/// <summary>
/// Form1_Load: the menu items a license takes away (RemoveMenuItemsVersion), as they actually disappear on the desktop.
/// <para>
/// With release 1.1 the desktop lists sub-items to remove (Purchase Order, Sales Order, Journal, Currency Master, ...,
/// and for module 2 the price books, Area, Sales Man, Barcode Settings), but removes each through
/// <c>GetCurrentParent()?.Items.Remove(x)</c>: an item in a drop-down that has not been opened yet has no parent, so
/// those calls do nothing and the items stay. Only top-level menus are laid out at load, so the one removal that takes
/// effect is module 1 (sales only) dropping the whole Purchase, Cash And Bank and Stock menus.
/// </para>
/// Items are the menu captions, as rights use them.
/// </summary>
public static class MenuLicensing
{
    /// <summary>Top menus a module-1 license removes with everything in them.</summary>
    private static readonly string[] Module1Menus = ["Purchase", "Cash And Bank", "Stock"];

    /// <summary>
    /// The menu items (rights names) that do not show. <paramref name="modules"/> is the license's module count (the
    /// desktop takes 2 when the license has no subscription date); other releases than 1.1 remove nothing here.
    /// </summary>
    public static IReadOnlySet<string> Removed(int modules, bool version11)
    {
        var removed = new HashSet<string>(StringComparer.Ordinal);
        if (version11 && modules == 1)
            foreach (var menu in Module1Menus)
                removed.UnionWith(RightsCatalog.Sections.First(s => s.Name == menu).Items.Select(i => i.Name));
        return removed;
    }
}
