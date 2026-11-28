using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Services.Masters;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

/// <summary>Web replacement for frm_bankmaster.</summary>
public sealed class BankMasterController : Controller
{
    private readonly IBankMasterService _service;

    public BankMasterController(IBankMasterService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Index(string? q, CancellationToken ct)
    {
        ViewData["Search"] = q;
        return View(await _service.ListAsync(q, ct));
    }

    [HttpGet]
    public IActionResult Create() => View(new BankMasterInput());

    [HttpPost]
    public async Task<IActionResult> Create(BankMasterInput input, CancellationToken ct)
    {
        input.Id = 0;
        if (!ModelState.IsValid)
            return View(input);

        var result = await _service.CreateAsync(input, ct);
        if (!result.Succeeded)
            return ShowErrors(result, input);

        TempData["Success"] = "Saved Successfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var result = await _service.GetAsync(id, ct);
        return result.Succeeded ? View(BankMasterInput.From(result.Value!)) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, BankMasterInput input, CancellationToken ct)
    {
        input.Id = id;
        if (!ModelState.IsValid)
            return View(input);

        var result = await _service.UpdateAsync(input, ct);
        if (!result.Succeeded)
            return result.Status == ResultStatus.NotFound ? NotFound() : ShowErrors(result, input);

        TempData["Success"] = "Updated Successfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _service.GetAsync(id, ct);
        if (!result.Succeeded)
            return NotFound();

        var bank = result.Value!;
        return View("ConfirmDelete", new ConfirmDeleteViewModel
        {
            Module = "Bank Master",
            Id = bank.Id,
            Name = bank.Name,
            Details =
            [
                ("Account Number", bank.AccountNumber),
                ("IFSC Code", bank.IfscCode),
                ("Bank Name", bank.BankName),
                ("Bank Branch", bank.BankBranch),
                ("Bank Address", bank.BankAddress)
            ]
        });
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(id, ct);
        if (result.Succeeded)
            TempData["Success"] = "Deleted Successfully";
        else
            TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index));
    }

    private ViewResult ShowErrors(Result result, BankMasterInput input)
    {
        foreach (var (field, message) in result.FieldErrors)
            ModelState.AddModelError(field, message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
        return View(input);
    }
}
