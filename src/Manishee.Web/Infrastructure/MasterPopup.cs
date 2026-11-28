using Manishee.Domain.Masters;

namespace Manishee.Web.Infrastructure;

/// <summary>
/// A transaction field's label that opens its master (Views/Shared/_MasterLabel.cshtml): <see cref="Target"/> is the
/// field ("party", "product" or a select's id); <see cref="CreateValues"/> the route values of a new record.
/// </summary>
public sealed record MasterLabel(string Text, string Target, string Module, string Controller, object CreateValues);

/// <summary>A master saved from a popup window: what the opener (a transaction screen) puts into its box.</summary>
public sealed record MasterPopupSaved(int Id, string Name, string Code)
{
    public string Text => MasterText.Of(Name, Code);
}

/// <summary>
/// Master forms opened from a transaction screen's label (desktop frm_salinv: clicking "Customer", "Sales A/c", ...
/// opens the master to add or change a record, then selects it): <c>?popup=1</c> shows the form alone, and a save
/// answers with <see cref="MasterPopupSaved"/> (Views/Shared/MasterPopupSaved.cshtml) instead of the list page.
/// </summary>
public static class MasterPopup
{
    public const string Parameter = "popup";

    public static bool IsPopup(HttpRequest request) =>
        request.Query[Parameter] == "1" || (request.HasFormContentType && request.Form[Parameter] == "1");

    public const string SavedView = "MasterPopupSaved";

    /// <summary>
    /// Which screen opened the popup (<c>from=pos</c>): the point of sale's New customer opens a new account with its
    /// own rules (TreeMasterController.PosCustomer).
    /// </summary>
    public const string Source = "from";

    public const string FromPos = "pos";

    public static bool IsFromPos(HttpRequest request) =>
        IsPopup(request) && (request.Query[Source] == FromPos || (request.HasFormContentType && request.Form[Source] == FromPos));
}
