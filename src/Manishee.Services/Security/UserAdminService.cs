using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Manishee.Data.Common;
using Manishee.Data.Security;
using Manishee.Domain.Common;
using Manishee.Domain.Security;
using Manishee.Services.TreeMasters;

namespace Manishee.Services.Security;

public interface IUserAdminService
{
    /// <summary>The desktop opens frm_user for anyone whose role has "Users,view"; everything inside is then allowed.</summary>
    bool CanManage { get; }

    /// <summary>The Administrator (user 1) can only be edited by itself.</summary>
    bool CanEdit(int userId);

    Task<IReadOnlyList<UserRecord>> ListAsync(string? search, CancellationToken ct = default);
    Task<Result<UserRecord>> GetAsync(int id, CancellationToken ct = default);
    Task<byte[]?> ImageAsync(int id, bool signature, CancellationToken ct = default);
    Task<Result<int>> CreateAsync(UserInput input, UserImages images, CancellationToken ct = default);
    Task<Result> UpdateAsync(UserInput input, UserImages images, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>Rules from frm_user.btn_save_Click / btn_delete_Click.</summary>
public sealed partial class UserAdminService(IUserAdminRepository users, IRoleRepository roles, ILookupRepository lookups, ICurrentUser current) : IUserAdminService
{
    public const string Module = "Users";
    public const int AdministratorId = 1;
    private const string NoRights = "You don't have rights to manage users.";

    public bool CanManage => current.HasRight(Module, RightsCatalog.View.Token);

    public bool CanEdit(int userId) => CanManage && (userId != AdministratorId || current.UserId == AdministratorId);

    public Task<IReadOnlyList<UserRecord>> ListAsync(string? search, CancellationToken ct = default) => users.ListAsync(search, ct);

    public async Task<Result<UserRecord>> GetAsync(int id, CancellationToken ct = default)
    {
        var user = id > 0 ? await users.GetAsync(id, ct) : null;
        return user is null ? Result<UserRecord>.From(Result.NotFound("User not found.")) : Result<UserRecord>.Ok(user);
    }

    public Task<byte[]?> ImageAsync(int id, bool signature, CancellationToken ct = default) => users.ImageAsync(id, signature, ct);

    public async Task<Result<int>> CreateAsync(UserInput input, UserImages images, CancellationToken ct = default)
    {
        if (!CanManage)
            return Result<int>.From(Result.Forbidden(NoRights));
        input.Normalize();
        input.Id = 0;
        if (input.Password!.Length == 0)
            return Result<int>.From(Result.Invalid(nameof(input.Password), "Enter Password"));

        var invalid = await ValidateAsync(input, images, ct);
        if (invalid is not null)
            return Result<int>.From(invalid);

        var id = await users.InsertAsync(ToWrite(input, input.Name!, input.Password, input.EmailPassword!.Length > 0 ? input.EmailPassword : "", images), ct);
        return id > 0 ? Result<int>.Ok(id) : Result<int>.From(Result.Invalid(nameof(input.Name), "Duplicate Name Found."));
    }

    public async Task<Result> UpdateAsync(UserInput input, UserImages images, CancellationToken ct = default)
    {
        if (!CanManage)
            return Result.Forbidden(NoRights);
        var existing = input.Id > 0 ? await users.GetAsync(input.Id, ct) : null;
        if (existing is null)
            return Result.NotFound("User not found. It may have been deleted.");
        if (!CanEdit(existing.Id))
            return Result.Forbidden("Only the Administrator can change the Administrator user.");

        input.Normalize();
        // "Name Update is Not Allowed": the name is the login and appears in the login history.
        if (!string.IsNullOrEmpty(input.Name) && !string.Equals(input.Name, existing.Name, StringComparison.Ordinal))
            return Result.Invalid(nameof(input.Name), "Name Update is Not Allowed");
        input.Name = existing.Name;

        if (existing.Id == AdministratorId)
        {
            // Has every right regardless of role; never blocked (that would lock everyone out of administration).
            input.Active = true;
            input.RoleId = existing.RoleId;
        }
        if (!input.Active && existing.Id == current.UserId)
            return Result.Invalid(nameof(input.Active), "You cannot block yourself.");

        var invalid = await ValidateAsync(input, images, ct);
        if (invalid is not null)
            return invalid;

        string? emailPassword = input.ClearEmailPassword ? "" : input.EmailPassword!.Length > 0 ? input.EmailPassword : null;
        var n = await users.UpdateAsync(ToWrite(input, existing.Name, input.Password!.Length > 0 ? input.Password : null, emailPassword, images), ct);
        return n > 0 ? Result.Ok() : Result.NotFound("User not found. It may have been deleted.");
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        if (!CanManage)
            return Result.Forbidden(NoRights);
        if (id == AdministratorId)
            return Result.Conflict("The Administrator user cannot be deleted.");
        if (id == current.UserId)
            return Result.Conflict("You cannot delete the user you are signed in as.");
        if (id <= 0 || await users.GetAsync(id, ct) is null)
            return Result.NotFound("User not found. It may have already been deleted.");
        try
        {
            return await users.DeleteAsync(id, ct) > 0 ? Result.Ok() : Result.NotFound("User not found.");
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
        {
            // Masters, vouchers and fl_logindetails keep the creating user (17 foreign keys); the desktop said "Failed to Delete".
            return Result.Conflict("This user has signed in or created records, so it cannot be deleted. Block the user instead.");
        }
    }

    private async Task<Result?> ValidateAsync(UserInput input, UserImages images, CancellationToken ct)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(input, new ValidationContext(input), errors, validateAllProperties: true))
            return Result.Invalid(errors[0].MemberNames.FirstOrDefault() ?? nameof(input.Name), errors[0].ErrorMessage ?? "Invalid value");
        if (input.Id == 0 && await users.NameExistsAsync(input.Name!, 0, ct))
            return Result.Invalid(nameof(input.Name), "Duplicate Name Found.");

        if (input.Password!.Length > 0 && input.ConfirmPassword!.Length == 0)
            return Result.Invalid(nameof(input.ConfirmPassword), "Enter Confirm Password");
        if (input.Password != input.ConfirmPassword)
            return Result.Invalid(nameof(input.ConfirmPassword), "Password and Confirm Password Not Match");

        if (input.Email!.Length > 0 && !EmailPattern().IsMatch(input.Email))
            return Result.Invalid(nameof(input.Email), "Invalid Email");
        if ((input.CountryCode!.Length == 0) != (input.Mobile!.Length == 0))
            return Result.Invalid(nameof(input.Mobile), "Please Enter CountryCode And Mobile Number");
        if (input.Mobile.Length > 0 && !TenDigits().IsMatch(input.Mobile))
            return Result.Invalid(nameof(input.Mobile), "Invalid Mobile Number");
        if ((input.Extn!.Length == 0) != (input.Phone!.Length == 0))
            return Result.Invalid(nameof(input.Phone), "Please Enter Extn and Phone Number");

        // Dropdown values must be real rows (0 = none, as in the desktop).
        if (input.RoleId != 0 && await roles.GetAsync(input.RoleId, ct) is null)
            return Result.Invalid(nameof(input.RoleId), "Select a valid Role");
        if (input.CostCenterId != 0 && (await lookups.CostCentersAsync(ct)).All(c => c.Id != input.CostCenterId))
            return Result.Invalid(nameof(input.CostCenterId), "Select a valid Cost Center");
        if (input.WarehouseId != 0 && (await lookups.WarehousesAsync(ct)).All(w => w.Id != input.WarehouseId))
            return Result.Invalid(nameof(input.WarehouseId), "Select a valid Warehouse");

        foreach (var (bytes, field, label) in new[] { (images.Photo, "Photo", "Photo"), (images.Signature, "Signature", "Signature") })
        {
            if (bytes is null) continue;
            if (bytes.Length > TreeMasterService.MaxImageBytes)
                return Result.Invalid(field, $"{label}: image must be 2 MB or smaller");
            if (!TreeMasterService.LooksLikeImage(bytes))
                return Result.Invalid(field, $"{label}: only JPG, PNG, GIF or BMP images");
        }
        return null;
    }

    private static UserWrite ToWrite(UserInput i, string name, string? password, string? emailPassword, UserImages images) => new(
        i.Id, name, password, i.Email!, emailPassword, i.CountryCode!, i.Mobile!, i.Extn!, i.Phone!, Blocked: !i.Active,
        i.CostCenterId, i.WarehouseId, i.RoleId, i.ShowDashboard,
        Photo: images.Photo ?? (images.RemovePhoto ? [] : null),
        Signature: images.Signature ?? (images.RemoveSignature ? [] : null));

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();

    [GeneratedRegex(@"^\d{10}$")]
    private static partial Regex TenDigits();
}
