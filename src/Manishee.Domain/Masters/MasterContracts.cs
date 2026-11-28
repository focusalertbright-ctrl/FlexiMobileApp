namespace Manishee.Domain.Masters;

/// <summary>Stored row of a code+name master (City, Units, Tax, ...).</summary>
public interface IMasterEntity
{
    int Id { get; }
    string Name { get; }
    string Code { get; }
}

/// <summary>Create/edit input of a code+name master.</summary>
public interface IMasterInput
{
    int Id { get; set; }

    /// <summary>
    /// Trims text and turns nulls into "" in place, so validation sees "   " as empty
    /// (the desktop forms Trim() every field before checking it).
    /// </summary>
    void Normalize();
}

internal static class InputText
{
    public static string Clean(string? value) => value?.Trim() ?? "";
}
