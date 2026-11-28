using Manishee.Data.Connections;
using Manishee.Data.Security;
using Manishee.Domain.Common;
using Manishee.Domain.Security;
using Manishee.Services.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Manishee.Web.Controllers;

public sealed class RoleFormViewModel
{
    public required RoleInput Input { get; init; }
    public IReadOnlyList<string> PreservedEntries { get; init; } = [];
    public int UserCount { get; init; }
    public bool IsEdit => Input.Id > 0;
}

/// <summary>Web replacement for frm_role: roles and the "Item,action" rights the login reads.</summary>
public sealed class RoleController(IRoleService roles, IRoleRepository repository, ICompanyContext company, IMemoryCache cache) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        roles.CanView ? View(await roles.ListAsync(ct)) : Forbid();

    [HttpGet]
    public IActionResult Create() =>
        roles.CanView ? FormView(new RoleInput(), null) : Forbid();

    [HttpPost]
    public async Task<IActionResult> Create([Bind(Prefix = "Input")] RoleInput input, CancellationToken ct)
    {
        input.Id = 0;
        input.Rights ??= [];
        var result = await roles.CreateAsync(input, ct);
        if (result.Succeeded)
        {
            TempData["Success"] = "Saved Successfully";
            return RedirectToAction(nameof(Index));
        }
        AddErrors(result);
        return FormView(input, null);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        if (!roles.CanView)
            return Forbid();
        var result = await roles.GetAsync(id, ct);
        if (!result.Succeeded)
            return NotFound();
        var role = result.Value!;
        return FormView(new RoleInput { Id = role.Id, Name = role.Name, Rights = role.Rights.ToList() }, role);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "Input")] RoleInput input, CancellationToken ct)
    {
        input.Id = id;
        input.Rights ??= [];
        var result = await roles.UpdateAsync(input, ct);
        if (result.Succeeded)
        {
            await ForgetCachedRightsAsync(id, ct);
            TempData["Success"] = "Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        if (result.Status == ResultStatus.NotFound)
            return NotFound();
        AddErrors(result);
        var existing = await roles.GetAsync(id, ct);
        return FormView(input, existing.Value);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (!roles.CanView)
            return Forbid();
        var result = await roles.GetAsync(id, ct);
        if (!result.Succeeded)
            return NotFound();
        var role = result.Value!;
        return View("ConfirmDelete", new ConfirmDeleteViewModel
        {
            Module = "Role",
            Id = role.Id,
            Name = role.Name,
            Details = [("Users with this role", role.UserCount.ToString()), ("Rights granted", role.Rights.Count.ToString())]
        });
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await roles.DeleteAsync(id, ct);
        if (result.Succeeded)
            TempData["Success"] = "Deleted Successfully";
        else
            TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index));
    }

    private ViewResult FormView(RoleInput input, RoleRecord? existing)
    {
        ViewData["Title"] = input.Id > 0 ? "Edit Role" : "New Role";
        return View("Form", new RoleFormViewModel
        {
            Input = input,
            PreservedEntries = existing?.Rights.Where(r => !RightsCatalog.AllEntries.Contains(r)).ToList() ?? [],
            UserCount = existing?.UserCount ?? 0
        });
    }

    /// <summary>Rights changes apply on the users' next request instead of after the 2-minute access cache.</summary>
    private async Task ForgetCachedRightsAsync(int roleId, CancellationToken ct)
    {
        foreach (var userId in await repository.UserIdsAsync(roleId, ct))
            cache.Remove(Infrastructure.ManisheeCookieEvents.CacheKey(company.DatabaseName, userId));
    }

    private void AddErrors(Result result)
    {
        foreach (var (field, message) in result.FieldErrors)
            ModelState.AddModelError("Input." + field, message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
    }
}
