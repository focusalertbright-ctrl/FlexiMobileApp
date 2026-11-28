using System.ComponentModel.DataAnnotations;

namespace Manishee.Domain.Security;

/// <summary>A row of fl_role.</summary>
public sealed class RoleRecord
{
    public int Id { get; init; }
    public string Name { get; init; } = "";

    /// <summary>Entries of the Rights column ("Bank Master,add" ...), in stored order.</summary>
    public IReadOnlyList<string> Rights { get; init; } = [];

    /// <summary>The restricts column (written by the desktop, read by nothing); kept as stored.</summary>
    public string Restricts { get; init; } = "";

    public int UserCount { get; init; }
}

public sealed class RoleInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter Name")]
    [StringLength(100)]  // Insertfl_role @frolename varchar(100)
    public string? Name { get; set; }

    /// <summary>Checked "Item,token" entries.</summary>
    public List<string> Rights { get; set; } = [];
}
