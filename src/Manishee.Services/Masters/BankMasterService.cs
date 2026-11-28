using Manishee.Data.Masters;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Security;

namespace Manishee.Services.Masters;

public interface IBankMasterService
{
    Task<IReadOnlyList<BankMasterListItem>> ListAsync(string? nameStartsWith, CancellationToken ct = default);
    Task<Result<BankMaster>> GetAsync(int id, CancellationToken ct = default);
    Task<Result<int>> CreateAsync(BankMasterInput input, CancellationToken ct = default);
    Task<Result> UpdateAsync(BankMasterInput input, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Business rules extracted from frm_bankmaster.cs (btn_save_Click / btn_delete_Click).
/// </summary>
public sealed class BankMasterService : IBankMasterService
{
    private const string Module = "Bank Master";

    private readonly IBankMasterRepository _repository;
    private readonly ICurrentUser _user;
    private readonly TimeProvider _clock;

    public BankMasterService(IBankMasterRepository repository, ICurrentUser user, TimeProvider clock)
    {
        _repository = repository;
        _user = user;
        _clock = clock;
    }

    public Task<IReadOnlyList<BankMasterListItem>> ListAsync(string? nameStartsWith, CancellationToken ct = default) =>
        _repository.ListAsync(nameStartsWith, ct);

    public async Task<Result<BankMaster>> GetAsync(int id, CancellationToken ct = default)
    {
        var bank = id > 0 ? await _repository.GetAsync(id, ct) : null;
        return bank is null ? Result<BankMaster>.From(MasterRules.NotFound(Module)) : Result<BankMaster>.Ok(bank);
    }

    public async Task<Result<int>> CreateAsync(BankMasterInput input, CancellationToken ct = default)
    {
        if (!_user.HasRight(Modules.BankMaster, RightActions.Add))
            return Result<int>.From(Result.Forbidden("You don't have rights to save this Name."));

        var bank = input.ToEntity();
        var invalid = await ValidateAsync(bank, excludeId: 0, ct);
        if (invalid is not null)
            return Result<int>.From(invalid);

        return await MasterRules.InsertAsync(() => _repository.InsertAsync(bank, _user.UserId, Now, ct));
    }

    public async Task<Result> UpdateAsync(BankMasterInput input, CancellationToken ct = default)
    {
        if (!_user.HasRight(Modules.BankMaster, RightActions.Edit))
            return Result.Forbidden("You don't have rights to edit this Name.");

        if (input.Id <= 0 || await _repository.GetAsync(input.Id, ct) is null)
            return MasterRules.NotFound(Module);

        var bank = input.ToEntity();
        var invalid = await ValidateAsync(bank, excludeId: bank.Id, ct);
        if (invalid is not null)
            return invalid;

        return await _repository.UpdateAsync(bank, _user.UserId, Now, ct) == 1 ? Result.Ok() : Result.Conflict("Update Failed.");
    }

    public Task<Result> DeleteAsync(int id, CancellationToken ct = default) =>
        _user.HasRight(Modules.BankMaster, RightActions.Delete)
            ? MasterRules.DeleteAsync(id, Module, i => _repository.DeleteAsync(i, ct))
            : Task.FromResult(Result.Forbidden("You don't have rights to delete this Name."));

    /// <summary>Validates the trimmed values so "   " counts as empty, as in the desktop Trim() checks.</summary>
    private async Task<Result?> ValidateAsync(BankMaster bank, int excludeId, CancellationToken ct)
    {
        var invalid = MasterRules.Validate(BankMasterInput.From(bank));
        if (invalid is not null)
            return invalid;

        if (await _repository.NameExistsAsync(bank.Name, excludeId, ct))
            return MasterRules.DuplicateName();

        return null;
    }

    private DateTime Now => _clock.GetLocalNow().DateTime;
}
