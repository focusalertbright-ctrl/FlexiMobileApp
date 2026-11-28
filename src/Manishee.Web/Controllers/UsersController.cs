using Manishee.Data.Common;
using Manishee.Data.Connections;
using Manishee.Data.Security;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Security;
using Manishee.Services.TreeMasters;
using Manishee.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Manishee.Web.Controllers;

public sealed class UserFormViewModel
{
    public required UserInput Input { get; init; }
    public UserRecord? Existing { get; init; }
    public bool IsEdit => Input.Id > 0;
    public bool CanSave { get; init; }
    public IReadOnlyList<LookupItem> Roles { get; init; } = [];
    public IReadOnlyList<LookupItem> CostCenters { get; init; } = [];
    public IReadOnlyList<LookupItem> Warehouses { get; init; } = [];
}

/// <summary>Web replacement for frm_user.</summary>
public sealed class UsersController(
    IUserAdminService users, IRoleRepository roles, ILookupRepository lookups, ICompanyContext company, IMemoryCache cache) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, CancellationToken ct)
    {
        if (!users.CanManage)
            return Forbid();
        ViewData["Search"] = q;
        return View(await users.ListAsync(q, ct));
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct) =>
        users.CanManage ? await FormAsync(new UserInput(), null, ct) : Forbid();

    [HttpPost]
    public async Task<IActionResult> Create([Bind(Prefix = "Input")] UserInput input, CancellationToken ct)
    {
        var result = await users.CreateAsync(input, await ReadImagesAsync(ct), ct);
        if (result.Succeeded)
        {
            TempData["Success"] = "Saved Successfully";
            return RedirectToAction(nameof(Index));
        }
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        AddErrors(result);
        return await FormAsync(input, null, ct);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        if (!users.CanManage)
            return Forbid();
        var result = await users.GetAsync(id, ct);
        if (!result.Succeeded)
            return NotFound();
        var u = result.Value!;
        return await FormAsync(new UserInput
        {
            Id = u.Id, Name = u.Name, Email = u.Email, CountryCode = u.CountryCode, Mobile = u.Mobile, Extn = u.Extn, Phone = u.Phone,
            Active = !u.IsBlocked, CostCenterId = u.CostCenterId, WarehouseId = u.WarehouseId, RoleId = u.RoleId, ShowDashboard = u.ShowDashboard
        }, u, ct);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "Input")] UserInput input, CancellationToken ct)
    {
        input.Id = id;
        var result = await users.UpdateAsync(input, await ReadImagesAsync(ct), ct);
        if (result.Succeeded)
        {
            // Role / block changes apply on the user's next request.
            cache.Remove(ManisheeCookieEvents.CacheKey(company.DatabaseName, id));
            TempData["Success"] = "Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        if (result.Status == ResultStatus.NotFound)
            return NotFound();
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        AddErrors(result);
        return await FormAsync(input, (await users.GetAsync(id, ct)).Value, ct);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (!users.CanManage)
            return Forbid();
        var result = await users.GetAsync(id, ct);
        if (!result.Succeeded)
            return NotFound();
        var u = result.Value!;
        return View("ConfirmDelete", new ConfirmDeleteViewModel
        {
            Module = "User",
            Id = u.Id,
            Name = u.Name,
            Details = [("Role", u.RoleName.Length > 0 ? u.RoleName : "(none)"), ("Email", u.Email), ("Status", u.IsBlocked ? "Blocked" : "Active")]
        });
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await users.DeleteAsync(id, ct);
        if (result.Succeeded)
        {
            cache.Remove(ManisheeCookieEvents.CacheKey(company.DatabaseName, id));
            TempData["Success"] = "Deleted Successfully";
        }
        else
            TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Image(int id, string kind, CancellationToken ct)
    {
        if (!users.CanManage)
            return Forbid();
        var bytes = await users.ImageAsync(id, kind == "signature", ct);
        if (bytes is null)
            return NotFound();
        var type = bytes[0] switch { 0x89 => "image/png", 0x47 => "image/gif", 0x42 => "image/bmp", _ => "image/jpeg" };
        Response.Headers.CacheControl = "private, no-store";
        return File(bytes, type);
    }

    private async Task<UserImages> ReadImagesAsync(CancellationToken ct)
    {
        if (!Request.HasFormContentType)
            return UserImages.None;
        return new UserImages(await ReadFileAsync("Photo", ct), Request.Form["RemovePhoto"] == "true",
                              await ReadFileAsync("Signature", ct), Request.Form["RemoveSignature"] == "true");
    }

    private async Task<byte[]?> ReadFileAsync(string name, CancellationToken ct)
    {
        var file = Request.Form.Files[name];
        if (file is not { Length: > 0 })
            return null;
        if (file.Length > TreeMasterService.MaxImageBytes)
            return new byte[TreeMasterService.MaxImageBytes + 1];  // let the service report the size error
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms, ct);
        return ms.ToArray();
    }

    private async Task<IActionResult> FormAsync(UserInput input, UserRecord? existing, CancellationToken ct)
    {
        ViewData["Title"] = input.Id > 0 ? "Edit User" : "New User";
        // Never echo passwords back into the page.
        input.Password = input.ConfirmPassword = input.EmailPassword = null;
        var roleList = (await roles.ListAsync(ct)).Select(r => new LookupItem(r.Id, r.Name)).ToList();
        return View("Form", new UserFormViewModel
        {
            Input = input,
            Existing = existing,
            CanSave = input.Id > 0 ? users.CanEdit(input.Id) : users.CanManage,
            Roles = roleList,
            CostCenters = await lookups.CostCentersAsync(ct),
            Warehouses = await lookups.WarehousesAsync(ct)
        });
    }

    private void AddErrors(Result result)
    {
        foreach (var (field, message) in result.FieldErrors)
            ModelState.AddModelError("Input." + field, message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
    }
}
