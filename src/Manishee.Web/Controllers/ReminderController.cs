using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Masters;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class ReminderIndexViewModel
{
    public required IReadOnlyList<ReminderListItem> Items { get; init; }
    public string? Search { get; init; }
}

/// <summary>
/// Master › Reminder (frm_remainders): the reminder list with its name search, and the form to add, edit and delete
/// reminders. Not a code + name master, so its own list; the form and delete pages are the shared ones.
/// </summary>
public sealed class ReminderController(IReminderService service) : MasterControllerBase
{
    protected override string RightsModule => Modules.Reminder;

    [HttpGet]
    public async Task<IActionResult> Index(string? q, CancellationToken ct)
    {
        ViewData["Title"] = "Reminder";
        return View(new ReminderIndexViewModel { Items = await service.ListAsync(q, ct), Search = q });
    }

    [HttpGet]
    public IActionResult Create() => FormView("New Reminder", new ReminderInput(), 0);

    [HttpPost]
    public async Task<IActionResult> Create(ReminderInput input, CancellationToken ct)
    {
        input.Id = 0;
        if (ModelState.IsValid)
        {
            var result = await service.CreateAsync(input, ct);
            if (result.Succeeded)
                return Saved("Saved Successfully");
            AddErrors(result);
        }
        return FormView("New Reminder", input, 0);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var result = await service.GetAsync(id, ct);
        return result.Succeeded ? FormView("Edit Reminder", ReminderInput.From(result.Value!), id) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ReminderInput input, CancellationToken ct)
    {
        input.Id = id;
        if (ModelState.IsValid)
        {
            var result = await service.UpdateAsync(input, ct);
            if (result.Succeeded)
                return Saved("Updated Successfully");
            if (result.Status == ResultStatus.NotFound)
                return NotFound();
            AddErrors(result);
        }
        return FormView("Edit Reminder", input, id);
    }

    /// <summary>"Are you Sure Want to Delete Selected Reminder ...?"</summary>
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await service.GetAsync(id, ct);
        if (!result.Succeeded)
            return NotFound();
        var r = result.Value!;
        return View("ConfirmDelete", new ConfirmDeleteViewModel
        {
            Module = "Reminder", Id = r.Id, Name = r.Name,
            Details =
            [
                ("Description", r.Description),
                ("Reminder Date", ReminderInput.DateText(r.ReminderDate)),
                ("Periodic", ReminderPeriodic.Text(r.Periodic)),
                ("Reminder Before", r.RemindBefore == 0 ? "" : $"{r.RemindBefore} day(s)")
            ]
        });
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct) => AfterDelete(await service.DeleteAsync(id, ct));
}
