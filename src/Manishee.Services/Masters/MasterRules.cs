using System.ComponentModel.DataAnnotations;
using Manishee.Domain.Common;
using Microsoft.Data.SqlClient;

namespace Manishee.Services.Masters;

/// <summary>Rules and messages shared by the master services (same wording as the desktop forms).</summary>
internal static class MasterRules
{
    public const int SqlPrimaryKeyViolation = 2627;
    public const int SqlForeignKeyViolation = 547;

    public static readonly Result ConcurrentSave =
        Result.Conflict("Not saved because another user saved at the same time. Please save again.");

    public static Result DuplicateName(string field = "Name") => Result.Invalid(field, "Duplicate Name Found.");
    public static Result DuplicateCode(string field = "Code") => Result.Invalid(field, "Duplicate Code Found.");
    public static Result NotFound(string module) => Result.NotFound($"{module} not found. It may have been deleted.");

    /// <summary>Validates DataAnnotations on an input model; null when valid.</summary>
    public static Result? Validate(object input)
    {
        var errors = new List<ValidationResult>();
        if (Validator.TryValidateObject(input, new ValidationContext(input), errors, validateAllProperties: true))
            return null;

        var fieldErrors = new Dictionary<string, string>();
        foreach (var error in errors)
            foreach (var member in error.MemberNames)
                fieldErrors.TryAdd(member, error.ErrorMessage ?? "Invalid value.");
        return Result.Invalid(fieldErrors);
    }

    /// <summary>
    /// Runs a delete. A row referenced by transactions (FK from fl_data) can't be deleted; the
    /// desktop only says "Failed to Delete", here the user is told why.
    /// </summary>
    public static async Task<Result> DeleteAsync(int id, string module, Func<int, Task<int>> delete)
    {
        if (id <= 0)
            return NotFound(module);
        try
        {
            return await delete(id) > 0 ? Result.Ok() : NotFound(module);
        }
        catch (SqlException ex) when (ex.Number == SqlForeignKeyViolation)
        {
            return Result.Conflict($"This {module} is used in transactions and cannot be deleted. Mark it inactive instead.");
        }
    }

    /// <summary>Runs an Insert* SP call, mapping "SP skipped (name exists)" and MAX+1 id collisions.</summary>
    public static async Task<Result<int>> InsertAsync(Func<Task<int>> insert)
    {
        try
        {
            var id = await insert();
            return id > 0 ? Result<int>.Ok(id) : Result<int>.From(DuplicateName());
        }
        catch (SqlException ex) when (ex.Number == SqlPrimaryKeyViolation)
        {
            return Result<int>.From(ConcurrentSave);
        }
    }
}
