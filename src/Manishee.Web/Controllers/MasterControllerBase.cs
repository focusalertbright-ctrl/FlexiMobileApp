using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

/// <summary>List page model for the code+name+status masters (Views/Shared/MasterIndex.cshtml).</summary>
public sealed class MasterIndexViewModel
{
    public required string Title { get; init; }

    /// <summary>Rights module name, e.g. "City Master".</summary>
    public required string RightsModule { get; init; }
    public required string DetailHeader { get; init; }
    public bool ShowStatus { get; init; } = true;
    public required IReadOnlyList<MasterListItem> Items { get; init; }
    public string? Search { get; init; }
    public MasterSearchField Field { get; init; }
}

/// <summary>Model for Views/Shared/ConfirmDelete.cshtml.</summary>
public sealed class ConfirmDeleteViewModel
{
    public required string Module { get; init; }
    public required int Id { get; init; }
    public required string Name { get; init; }
    public IReadOnlyList<(string Label, string Value)> Details { get; init; } = [];
}

/// <summary>Shared plumbing for master CRUD controllers.</summary>
public abstract class MasterControllerBase : Controller
{
    /// <summary>Rights module name, e.g. "City Master" (drives the Delete button on the edit page).</summary>
    protected abstract string RightsModule { get; }

    /// <summary>Create (id 0) or Edit page: Views/Shared/MasterForm.cshtml + the controller's own _Form partial.</summary>
    protected ViewResult FormView(string title, object model, int id)
    {
        ViewData["Title"] = title;
        ViewData["Id"] = id;
        ViewData["RightsModule"] = RightsModule;
        return View("MasterForm", model);
    }

    /// <summary>Copies a failed Result onto ModelState so the form shows the messages.</summary>
    protected void AddErrors(Result result)
    {
        foreach (var (field, message) in result.FieldErrors)
            ModelState.AddModelError(field, message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
    }

    protected IActionResult AfterDelete(Result result)
    {
        if (result.Succeeded)
            TempData["Success"] = "Deleted Successfully";
        else
            TempData["Error"] = result.Error;
        return RedirectToAction("Index");
    }

    protected IActionResult Saved(string message)
    {
        TempData["Success"] = message;
        return RedirectToAction("Index");
    }
}
