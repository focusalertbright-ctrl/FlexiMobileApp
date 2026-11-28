using Manishee.Data.Masters;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Security;

namespace Manishee.Services.Masters;

public interface IReminderService
{
    Task<IReadOnlyList<ReminderListItem>> ListAsync(string? search, CancellationToken ct = default);
    Task<Result<ReminderMaster>> GetAsync(int id, CancellationToken ct = default);
    Task<Result<int>> CreateAsync(ReminderInput input, CancellationToken ct = default);
    Task<Result> UpdateAsync(ReminderInput input, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// frm_remainders' btn_save_Click / btn_delete_Click: rights (Reminder,add / edit / delete), Name required, no
/// duplicate name, a Periodic choice, then InsertRemainder / UpdateRemainder. The periodic date saved is the day of
/// saving (the desktop's dtPeriodic, set when the form opens).
/// </summary>
public sealed class ReminderService(IReminderRepository reminders, ICurrentUser user, TimeProvider clock) : IReminderService
{
    private const string Module = "Reminder";

    public Task<IReadOnlyList<ReminderListItem>> ListAsync(string? search, CancellationToken ct = default) => reminders.ListAsync(search, ct);

    public async Task<Result<ReminderMaster>> GetAsync(int id, CancellationToken ct = default)
    {
        var reminder = id > 0 ? await reminders.GetAsync(id, ct) : null;
        return reminder is null ? Result<ReminderMaster>.From(MasterRules.NotFound(Module)) : Result<ReminderMaster>.Ok(reminder);
    }

    public async Task<Result<int>> CreateAsync(ReminderInput input, CancellationToken ct = default)
    {
        if (!user.HasRight(Modules.Reminder, RightActions.Add))
            return Result<int>.From(Result.Forbidden("You dont have rights to save this Name"));
        input.Id = 0;
        var invalid = await ValidateAsync(input, ct);
        if (invalid is not null)
            return Result<int>.From(invalid);
        // InsertRemainder skips a name that exists (0 back): "Save Failed" on the desktop, the duplicate message here.
        return await MasterRules.InsertAsync(() => reminders.InsertAsync(ToEntity(input), ct));
    }

    public async Task<Result> UpdateAsync(ReminderInput input, CancellationToken ct = default)
    {
        if (!user.HasRight(Modules.Reminder, RightActions.Edit))
            return Result.Forbidden("You dont have rights to edit this Name");
        if (input.Id <= 0 || await reminders.GetAsync(input.Id, ct) is null)
            return MasterRules.NotFound(Module);
        var invalid = await ValidateAsync(input, ct);
        if (invalid is not null)
            return invalid;
        return await reminders.UpdateAsync(ToEntity(input), ct) == 1 ? Result.Ok() : Result.Conflict("Update Failed");
    }

    public Task<Result> DeleteAsync(int id, CancellationToken ct = default) =>
        user.HasRight(Modules.Reminder, RightActions.Delete)
            ? MasterRules.DeleteAsync(id, Module, i => reminders.DeleteAsync(i, ct))
            : Task.FromResult(Result.Forbidden("You dont have rights to delete this Name"));

    private async Task<Result?> ValidateAsync(ReminderInput input, CancellationToken ct)
    {
        input.Normalize();
        var invalid = MasterRules.Validate(input);
        if (invalid is not null)
            return invalid;
        return await reminders.NameExistsAsync(input.Name, input.Id, ct) ? Result.Invalid(nameof(ReminderInput.Name), "Duplicate Name Found !!!!!") : null;
    }

    private ReminderMaster ToEntity(ReminderInput input) => new(input.Id, input.Name, input.Description ?? "", input.ReminderDate!.Value.Date,
        clock.GetLocalNow().Date, input.Periodic, input.RemindBefore ?? 0);
}
