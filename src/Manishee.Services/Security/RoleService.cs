using System.ComponentModel.DataAnnotations;
using Manishee.Data.Security;
using Manishee.Domain.Common;
using Manishee.Domain.Security;

namespace Manishee.Services.Security;

public interface IRoleService
{
    /// <summary>True when the user may open the role screen at all (any Role right).</summary>
    bool CanView { get; }

    Task<IReadOnlyList<RoleRecord>> ListAsync(CancellationToken ct = default);
    Task<Result<RoleRecord>> GetAsync(int id, CancellationToken ct = default);
    Task<Result<int>> CreateAsync(RoleInput input, CancellationToken ct = default);
    Task<Result> UpdateAsync(RoleInput input, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>Rules from frm_role (btn_save_Click / btn_delete_Click).</summary>
public sealed class RoleService(IRoleRepository roles, ICurrentUser user) : IRoleService
{
    private const string Module = "Role";

    public bool CanView =>
        new[] { RightsCatalog.View.Token, RightActions.Add, RightActions.Edit, RightActions.Delete }.Any(a => user.HasRight(Module, a));

    public Task<IReadOnlyList<RoleRecord>> ListAsync(CancellationToken ct = default) => roles.ListAsync(ct);

    public async Task<Result<RoleRecord>> GetAsync(int id, CancellationToken ct = default)
    {
        var role = id > 0 ? await roles.GetAsync(id, ct) : null;
        return role is null ? Result<RoleRecord>.From(Result.NotFound("Role not found.")) : Result<RoleRecord>.Ok(role);
    }

    public async Task<Result<int>> CreateAsync(RoleInput input, CancellationToken ct = default)
    {
        if (!user.HasRight(Module, RightActions.Add))
            return Result<int>.From(Result.Forbidden("You don't have rights to save this Name."));

        var invalid = await ValidateAsync(input, excludeId: 0, ct);
        if (invalid is not null)
            return Result<int>.From(invalid);

        var id = await roles.InsertAsync(input.Name!, BuildRights(input.Rights, existing: null), restricts: "", ct);
        return id > 0 ? Result<int>.Ok(id) : Result<int>.From(Result.Invalid(nameof(input.Name), "Duplicate Name Found."));
    }

    public async Task<Result> UpdateAsync(RoleInput input, CancellationToken ct = default)
    {
        if (!user.HasRight(Module, RightActions.Edit))
            return Result.Forbidden("You don't have rights to edit this Name.");

        var existing = input.Id > 0 ? await roles.GetAsync(input.Id, ct) : null;
        if (existing is null)
            return Result.NotFound("Role not found. It may have been deleted.");

        var invalid = await ValidateAsync(input, excludeId: existing.Id, ct);
        if (invalid is not null)
            return invalid;

        await roles.UpdateAsync(existing.Id, input.Name!, BuildRights(input.Rights, existing), existing.Restricts, ct);
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        if (!user.HasRight(Module, RightActions.Delete))
            return Result.Forbidden("You don't have rights to delete this Name.");

        var role = id > 0 ? await roles.GetAsync(id, ct) : null;
        if (role is null)
            return Result.NotFound("Role not found. It may have already been deleted.");
        // The desktop deletes it anyway, leaving those users without any rights.
        if (role.UserCount > 0)
            return Result.Conflict($"This role is assigned to {role.UserCount} user(s). Assign them another role first.");

        try
        {
            return await roles.DeleteAsync(id, ct) > 0 ? Result.Ok() : Result.NotFound("Role not found.");
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
        {
            // fl_logindetails.froleid references every role that has been used to sign in.
            return Result.Conflict("This role appears in the login history, so it cannot be deleted.");
        }
    }

    private async Task<Result?> ValidateAsync(RoleInput input, int excludeId, CancellationToken ct)
    {
        input.Name = input.Name?.Trim();
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(input, new ValidationContext(input), errors, validateAllProperties: true))
            return Result.Invalid(nameof(input.Name), errors[0].ErrorMessage ?? "Enter Name");
        if (await roles.NameExistsAsync(input.Name!, excludeId, ct))
            return Result.Invalid(nameof(input.Name), "Duplicate Name Found.");
        return null;
    }

    /// <summary>
    /// "Item,token;" in catalog order for the checked boxes (unknown posted values are ignored), followed by
    /// any stored entries the web catalog does not know, so they are never lost.
    /// </summary>
    private static string BuildRights(IEnumerable<string> posted, RoleRecord? existing)
    {
        var chosen = posted.Select(p => p.Trim()).Where(RightsCatalog.AllEntries.Contains).ToHashSet(StringComparer.Ordinal);
        var ordered = RightsCatalog.Sections
            .SelectMany(s => s.Items)
            .SelectMany(i => i.Options.Select(o => RightsCatalog.Entry(i.Name, o.Token)))
            .Where(chosen.Contains);
        var preserved = (existing?.Rights ?? []).Where(r => !RightsCatalog.AllEntries.Contains(r));
        var all = ordered.Concat(preserved).Distinct(StringComparer.Ordinal).ToList();
        return all.Count == 0 ? "" : string.Join(";", all) + ";";
    }
}
