using System.ComponentModel.DataAnnotations;

namespace Manishee.Domain.Security;

/// <summary>A row of fl_user as the admin screen sees it. Passwords are never read.</summary>
public sealed class UserRecord
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Email { get; init; } = "";
    public bool HasEmailPassword { get; init; }
    public string CountryCode { get; init; } = "";
    public string Mobile { get; init; } = "";
    public string Extn { get; init; } = "";
    public string Phone { get; init; } = "";
    public bool IsBlocked { get; init; }
    public int CostCenterId { get; init; }
    public int WarehouseId { get; init; }
    public int RoleId { get; init; }
    public string RoleName { get; init; } = "";
    public bool ShowDashboard { get; init; }
    public bool HasPhoto { get; init; }
    public bool HasSignature { get; init; }
}

/// <summary>Input for frm_user. Column sizes from InsertUser / fl_user.</summary>
public sealed class UserInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter Name"), StringLength(70)]
    public string? Name { get; set; }

    /// <summary>Required on create; blank on edit keeps the stored password.</summary>
    [StringLength(70)]
    public string? Password { get; set; }

    [StringLength(70)]
    public string? ConfirmPassword { get; set; }

    [StringLength(150)]
    public string? Email { get; set; }

    /// <summary>Blank keeps the stored mail password (unless <see cref="ClearEmailPassword"/>).</summary>
    [StringLength(70)]
    public string? EmailPassword { get; set; }

    public bool ClearEmailPassword { get; set; }

    [StringLength(50)]
    public string? CountryCode { get; set; }

    [StringLength(70)]
    public string? Mobile { get; set; }

    [StringLength(50)]
    public string? Extn { get; set; }

    [StringLength(70)]
    public string? Phone { get; set; }

    public bool Active { get; set; } = true;
    public int CostCenterId { get; set; }
    public int WarehouseId { get; set; }
    public int RoleId { get; set; }
    public bool ShowDashboard { get; set; }

    public void Normalize()
    {
        Name = Name?.Trim();
        Email = Email?.Trim() ?? "";
        CountryCode = CountryCode?.Trim() ?? "";
        Mobile = Mobile?.Trim() ?? "";
        Extn = Extn?.Trim() ?? "";
        Phone = Phone?.Trim() ?? "";
        Password = Password?.Trim() ?? "";
        ConfirmPassword = ConfirmPassword?.Trim() ?? "";
        EmailPassword = EmailPassword ?? "";
    }
}

/// <summary>New photo/signature bytes, or removal. Null members = unchanged.</summary>
public sealed record UserImages(byte[]? Photo, bool RemovePhoto, byte[]? Signature, bool RemoveSignature)
{
    public static readonly UserImages None = new(null, false, null, false);
}

/// <summary>What the repository writes. Null password / email password = keep stored.</summary>
public sealed record UserWrite(
    int Id, string Name, string? Password, string Email, string? EmailPassword, string CountryCode, string Mobile,
    string Extn, string Phone, bool Blocked, int CostCenterId, int WarehouseId, int RoleId, bool ShowDashboard,
    byte[]? Photo, byte[]? Signature);
