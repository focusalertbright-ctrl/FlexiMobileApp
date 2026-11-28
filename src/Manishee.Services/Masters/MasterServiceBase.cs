using Manishee.Data.Common;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.Security;
using Manishee.Services.Security;

namespace Manishee.Services.Masters;

public interface IMasterService<TEntity, TInput>
    where TEntity : class, IMasterEntity
    where TInput : class, IMasterInput
{
    Task<IReadOnlyList<MasterListItem>> ListAsync(string? search, MasterSearchField field, CancellationToken ct = default);
    Task<Result<TEntity>> GetAsync(int id, CancellationToken ct = default);
    Task<Result<int>> CreateAsync(TInput input, CancellationToken ct = default);
    Task<Result> UpdateAsync(TInput input, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// The save/delete flow every desktop master form repeats in btn_save_Click / btn_delete_Click:
/// rights check, required fields, duplicate name, duplicate code (when given), module-specific
/// checks, then the Insert/Update SP.
/// </summary>
public abstract class MasterServiceBase<TEntity, TInput> : IMasterService<TEntity, TInput>
    where TEntity : class, IMasterEntity
    where TInput : class, IMasterInput
{
    private readonly IMasterRepository<TEntity> _repository;

    protected MasterServiceBase(IMasterRepository<TEntity> repository, ICurrentUser user, TimeProvider clock)
    {
        _repository = repository;
        User = user;
        Clock = clock;
    }

    protected ICurrentUser User { get; }
    protected TimeProvider Clock { get; }

    /// <summary>Name used in messages, e.g. "City".</summary>
    protected abstract string Module { get; }

    /// <summary>Rights module, e.g. "City Master".</summary>
    protected abstract string RightsModule { get; }

    /// <summary>Builds the row to save; <paramref name="existing"/> is null on create.</summary>
    protected abstract TEntity ToEntity(TInput input, TEntity? existing);

    /// <summary>Checks beyond annotations and duplicates (e.g. dropdown ids, GST rules). Null when valid.</summary>
    protected virtual Task<Result?> ValidateMoreAsync(TEntity entity, CancellationToken ct) => Task.FromResult<Result?>(null);

    public Task<IReadOnlyList<MasterListItem>> ListAsync(string? search, MasterSearchField field, CancellationToken ct = default) =>
        _repository.ListAsync(search, field, ct);

    public async Task<Result<TEntity>> GetAsync(int id, CancellationToken ct = default)
    {
        var entity = id > 0 ? await _repository.GetAsync(id, ct) : null;
        return entity is null ? Result<TEntity>.From(MasterRules.NotFound(Module)) : Result<TEntity>.Ok(entity);
    }

    public async Task<Result<int>> CreateAsync(TInput input, CancellationToken ct = default)
    {
        if (!User.HasRight(RightsModule, RightActions.Add))
            return Result<int>.From(Result.Forbidden("You don't have rights to save this Name."));

        input.Id = 0;
        var entity = await ValidateAsync(input, existing: null, ct);
        if (entity.Failure is not null)
            return Result<int>.From(entity.Failure);

        return await MasterRules.InsertAsync(() => _repository.InsertAsync(entity.Value!, User.UserId, Now, ct));
    }

    public async Task<Result> UpdateAsync(TInput input, CancellationToken ct = default)
    {
        if (!User.HasRight(RightsModule, RightActions.Edit))
            return Result.Forbidden("You don't have rights to edit this Name.");

        var existing = input.Id > 0 ? await _repository.GetAsync(input.Id, ct) : null;
        if (existing is null)
            return MasterRules.NotFound(Module);

        var entity = await ValidateAsync(input, existing, ct);
        if (entity.Failure is not null)
            return entity.Failure;

        return await _repository.UpdateAsync(entity.Value!, User.UserId, Now, ct) == 1 ? Result.Ok() : Result.Conflict("Update Failed.");
    }

    public Task<Result> DeleteAsync(int id, CancellationToken ct = default) =>
        User.HasRight(RightsModule, RightActions.Delete)
            ? MasterRules.DeleteAsync(id, Module, i => _repository.DeleteAsync(i, ct))
            : Task.FromResult(Result.Forbidden("You don't have rights to delete this Name."));

    protected DateTime Now => Clock.GetLocalNow().DateTime;

    private async Task<(TEntity? Value, Result? Failure)> ValidateAsync(TInput input, TEntity? existing, CancellationToken ct)
    {
        input.Normalize();
        var invalid = MasterRules.Validate(input);
        if (invalid is not null)
            return (null, invalid);

        var entity = ToEntity(input, existing);
        var excludeId = existing?.Id ?? 0;
        if (await _repository.NameExistsAsync(entity.Name, excludeId, ct))
            return (null, MasterRules.DuplicateName());
        if (entity.Code.Length > 0 && await _repository.CodeExistsAsync(entity.Code, excludeId, ct))
            return (null, MasterRules.DuplicateCode());

        invalid = await ValidateMoreAsync(entity, ct);
        return invalid is null ? (entity, null) : (null, invalid);
    }
}
