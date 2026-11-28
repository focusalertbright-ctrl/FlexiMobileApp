using System.ComponentModel.DataAnnotations;

namespace Manishee.Domain.Masters;

/// <summary>Row of <c>fl_bankmaster</c>.</summary>
public sealed class BankMaster
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string AccountNumber { get; init; } = "";
    public string IfscCode { get; init; } = "";
    public string BankName { get; init; } = "";
    public string BankBranch { get; init; } = "";
    public string BankAddress { get; init; } = "";
}

/// <summary>Row of view <c>flview_bankmaster</c> (grid on frm_bankmaster).</summary>
public sealed class BankMasterListItem
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string AccountNumber { get; init; } = "";
    public string IfscCode { get; init; } = "";
    public string BankName { get; init; } = "";
    public string BankBranch { get; init; } = "";
}

/// <summary>
/// Create/edit input. Rules mirror frm_bankmaster.btn_save_Click; lengths follow the
/// varchar(100) parameters of InsertBankMaster/UpdateBankMaster so nothing is silently truncated.
/// </summary>
public sealed class BankMasterInput
{
    public const int MaxLength = 100;
    public const int MaxAddressLength = 2000;

    public int Id { get; set; }

    [Required(ErrorMessage = "Enter Name")]
    [StringLength(MaxLength)]
    public string? Name { get; set; }

    [Display(Name = "Account Number")]
    [StringLength(MaxLength)]
    public string? AccountNumber { get; set; }

    [Display(Name = "IFSC Code")]
    [Required(ErrorMessage = "Enter IFSC Code")]
    [StringLength(MaxLength)]
    public string? IfscCode { get; set; }

    [Display(Name = "Bank Name")]
    [Required(ErrorMessage = "Enter Bank Name")]
    [StringLength(MaxLength)]
    public string? BankName { get; set; }

    [Display(Name = "Bank Branch")]
    [Required(ErrorMessage = "Enter Bank Branch")]
    [StringLength(MaxLength)]
    public string? BankBranch { get; set; }

    [Display(Name = "Bank Address")]
    [StringLength(MaxAddressLength)]
    public string? BankAddress { get; set; }

    public static BankMasterInput From(BankMaster bank) => new()
    {
        Id = bank.Id,
        Name = bank.Name,
        AccountNumber = bank.AccountNumber,
        IfscCode = bank.IfscCode,
        BankName = bank.BankName,
        BankBranch = bank.BankBranch,
        BankAddress = bank.BankAddress
    };

    /// <summary>Trimmed copy with nulls turned into "" (every fl_bankmaster column is NOT NULL).</summary>
    public BankMaster ToEntity() => new()
    {
        Id = Id,
        Name = Name?.Trim() ?? "",
        AccountNumber = AccountNumber?.Trim() ?? "",
        IfscCode = IfscCode?.Trim() ?? "",
        BankName = BankName?.Trim() ?? "",
        BankBranch = BankBranch?.Trim() ?? "",
        BankAddress = BankAddress?.Trim() ?? ""
    };
}
