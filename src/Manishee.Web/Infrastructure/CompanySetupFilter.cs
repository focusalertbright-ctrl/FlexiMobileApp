using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Manishee.Web.Infrastructure;

/// <summary>
/// While a sign-in is only for completing a new company's setup (<see cref="ManisheeClaims.CompanySetup"/>), every screen
/// but Edit Company leads back to it, as the desktop shows nothing but frm_companydetails then. Signing out and the
/// company logo (shown on Edit Company) stay reachable.
/// </summary>
public sealed class CompanySetupFilter : IActionFilter
{
    public static bool InSetup(System.Security.Claims.ClaimsPrincipal user) => user.HasClaim(ManisheeClaims.CompanySetup, "1");

    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!InSetup(context.HttpContext.User))
            return;
        var values = context.RouteData.Values;
        var controller = values["controller"] as string;
        var action = values["action"] as string;
        if (string.Equals(controller, "EditCompany", StringComparison.OrdinalIgnoreCase)
            || string.Equals(controller, "Account", StringComparison.OrdinalIgnoreCase)
            || (string.Equals(controller, "Home", StringComparison.OrdinalIgnoreCase) && string.Equals(action, "Logo", StringComparison.OrdinalIgnoreCase)))
            return;
        context.Result = new RedirectToActionResult("Index", "EditCompany", null);
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
