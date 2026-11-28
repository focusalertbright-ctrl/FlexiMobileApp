namespace Manishee.Domain.Common;

public enum ResultStatus
{
    Ok,
    Invalid,
    NotFound,
    Forbidden,
    Conflict
}

/// <summary>
/// Outcome of a service operation. Replaces the WinForms pattern of returning
/// bool/0 and showing a MessageBox from inside the data layer.
/// </summary>
public class Result
{
    private static readonly IReadOnlyDictionary<string, string> NoFieldErrors =
        new Dictionary<string, string>();

    protected Result(ResultStatus status, string? error, IReadOnlyDictionary<string, string>? fieldErrors)
    {
        Status = status;
        Error = error;
        FieldErrors = fieldErrors ?? NoFieldErrors;
    }

    public ResultStatus Status { get; }
    public bool Succeeded => Status == ResultStatus.Ok;

    /// <summary>Message not tied to a single field.</summary>
    public string? Error { get; }

    /// <summary>Validation errors keyed by input property name.</summary>
    public IReadOnlyDictionary<string, string> FieldErrors { get; }

    public static Result Ok() => new(ResultStatus.Ok, null, null);
    public static Result Invalid(IReadOnlyDictionary<string, string> fieldErrors) => new(ResultStatus.Invalid, null, fieldErrors);
    public static Result Invalid(string field, string message) => Invalid(new Dictionary<string, string> { [field] = message });
    public static Result NotFound(string message) => new(ResultStatus.NotFound, message, null);
    public static Result Forbidden(string message) => new(ResultStatus.Forbidden, message, null);
    public static Result Conflict(string message) => new(ResultStatus.Conflict, message, null);
}

public sealed class Result<T> : Result
{
    private Result(T value) : base(ResultStatus.Ok, null, null) => Value = value;

    private Result(Result failure) : base(failure.Status, failure.Error, failure.FieldErrors) { }

    /// <summary>Only meaningful when <see cref="Result.Succeeded"/> is true.</summary>
    public T? Value { get; }

    public static Result<T> Ok(T value) => new(value);
    public static Result<T> From(Result failure) =>
        failure.Succeeded ? throw new ArgumentException("Use Ok(value) for success.", nameof(failure)) : new(failure);
}
