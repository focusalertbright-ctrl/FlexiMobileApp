using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Services.Masters;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

/// <summary>
/// List / create / edit / delete for a code+name master, using the shared MasterIndex, MasterForm
/// and ConfirmDelete views plus the derived controller's own Views/&lt;Controller&gt;/_Form.cshtml.
/// </summary>
public abstract class MasterCrudController<TEntity, TInput> : MasterControllerBase
    where TEntity : class, IMasterEntity
    where TInput : class, IMasterInput, new()
{
    private readonly IMasterService<TEntity, TInput> _service;

    protected MasterCrudController(IMasterService<TEntity, TInput> service) => _service = service;

    /// <summary>Page title, e.g. "City Master".</summary>
    protected abstract string Title { get; }

    /// <summary>Singular name for "New City" / "Delete City".</summary>
    protected abstract string Module { get; }

    protected abstract string DetailHeader { get; }

    /// <summary>False for tables without a status column (Currency, Sales Man).</summary>
    protected virtual bool ShowStatus => true;

    protected abstract TInput ToInput(TEntity entity);

    protected virtual TInput NewInput() => new();

    protected abstract Task<IReadOnlyList<(string Label, string Value)>> DeleteDetailsAsync(TEntity entity, CancellationToken ct);

    /// <summary>Loads dropdown data into ViewData before the form renders.</summary>
    protected virtual Task PrepareFormAsync(CancellationToken ct) => Task.CompletedTask;

    [HttpGet]
    public async Task<IActionResult> Index(string? q, MasterSearchField field, CancellationToken ct) =>
        View("MasterIndex", new MasterIndexViewModel
        {
            Title = Title,
            RightsModule = RightsModule,
            DetailHeader = DetailHeader,
            ShowStatus = ShowStatus,
            Items = await _service.ListAsync(q, field, ct),
            Search = q,
            Field = field
        });

    [HttpGet]
    public Task<IActionResult> Create(CancellationToken ct) => FormAsync(NewInput(), ct);

    [HttpPost]
    public async Task<IActionResult> Create(TInput input, CancellationToken ct)
    {
        input.Id = 0;
        if (ModelState.IsValid)
        {
            var result = await _service.CreateAsync(input, ct);
            if (result.Succeeded)
                return await PopupSavedAsync(result.Value, ct) ?? Saved("Saved Successfully");
            AddErrors(result);
        }
        return await FormAsync(input, ct);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var result = await _service.GetAsync(id, ct);
        return result.Succeeded ? await FormAsync(ToInput(result.Value!), ct) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, TInput input, CancellationToken ct)
    {
        input.Id = id;
        if (ModelState.IsValid)
        {
            var result = await _service.UpdateAsync(input, ct);
            if (result.Succeeded)
                return await PopupSavedAsync(id, ct) ?? Saved("Updated Successfully");
            if (result.Status == ResultStatus.NotFound)
                return NotFound();
            AddErrors(result);
        }
        return await FormAsync(input, ct);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _service.GetAsync(id, ct);
        if (!result.Succeeded)
            return NotFound();

        var entity = result.Value!;
        return View("ConfirmDelete", new ConfirmDeleteViewModel
        {
            Module = Module,
            Id = entity.Id,
            Name = entity.Name,
            Details = await DeleteDetailsAsync(entity, ct)
        });
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct) =>
        AfterDelete(await _service.DeleteAsync(id, ct));

    /// <summary>Saved from a transaction screen's label (popup): hand the record back to it; null otherwise.</summary>
    private async Task<IActionResult?> PopupSavedAsync(int id, CancellationToken ct)
    {
        if (!Manishee.Web.Infrastructure.MasterPopup.IsPopup(Request))
            return null;
        var saved = await _service.GetAsync(id, ct);
        return saved.Succeeded
            ? View(Manishee.Web.Infrastructure.MasterPopup.SavedView, new Manishee.Web.Infrastructure.MasterPopupSaved(id, saved.Value!.Name, saved.Value.Code))
            : null;
    }

    private async Task<IActionResult> FormAsync(TInput input, CancellationToken ct)
    {
        await PrepareFormAsync(ct);
        return FormView(input.Id > 0 ? $"Edit {Module}" : $"New {Module}", input, input.Id);
    }

    protected static string ActiveText(bool isActive) => isActive ? "Active" : "Inactive";

    protected static string NameOf(IEnumerable<LookupItem> items, int id) =>
        items.FirstOrDefault(i => i.Id == id)?.Name ?? "";
}
