using System.ComponentModel.DataAnnotations;

namespace Manishee.Domain.TreeMasters;

/// <summary>A node of the group tree (or a row in a group's list).</summary>
public sealed record TreeNodeItem(int Id, int ParentId, string Name, string Code, bool IsGroup, int SeqId, bool IsActive, bool IsDefault);

/// <summary>
/// A stored master row. Only the columns the form edits are typed; every other column of the
/// (family-specific) master table is kept in <see cref="Row"/> and sent back unchanged on update.
/// </summary>
public sealed class TreeMasterRecord
{
    public int Id { get; init; }
    public int ParentId { get; init; }
    public bool IsGroup { get; init; }
    public bool IsDefault { get; init; }
    public bool IsActive { get; init; }
    public int SeqId { get; init; }
    public DateTime? CreatedAt { get; init; }
    public DateTime? EditedAt { get; init; }

    /// <summary>All master-table columns by name (case-insensitive).</summary>
    public required IReadOnlyDictionary<string, object?> Row { get; init; }

    /// <summary>fcustom1..fcustom10 as stored (index 0 = fcustom1).</summary>
    public required IReadOnlyList<string> Custom { get; init; }

    /// <summary>Which of the 5 attachment slots hold a real image (not empty / not the desktop placeholder).</summary>
    public required IReadOnlyList<bool> HasImage { get; init; }

    public string Text(string column) => Row.TryGetValue(column, out var v) && v is not null and not DBNull ? Convert.ToString(v)!.Trim() : "";
    public int Int(string column) => Row.TryGetValue(column, out var v) && v is not null and not DBNull ? Convert.ToInt32(v) : 0;
    public double Number(string column) => Row.TryGetValue(column, out var v) && v is not null and not DBNull ? Convert.ToDouble(v) : 0;
}

/// <summary>
/// Create/edit input (frm_costcenter_master's main tab plus custom fields). Attachments are passed
/// separately because uploads only exist in the web layer.
/// </summary>
public sealed class TreeMasterInput
{
    public const int MaxNameLength = 100;  // Insert/Update SP @fname varchar(100)
    public const int MaxShortLength = 50;  // @fcode, @fmobile, @fgstin, ... varchar(50)

    public int Id { get; set; }

    [Display(Name = "Group")]
    public int ParentId { get; set; }

    public bool IsGroup { get; set; }

    [Required(ErrorMessage = "Enter Name")]
    [StringLength(MaxNameLength)]
    public string? Name { get; set; }

    [StringLength(MaxShortLength)]
    public string? Code { get; set; }

    [Display(Name = "Print Description")]
    [StringLength(500)]
    public string? PrintName { get; set; }

    [Display(Name = "Country Code")]
    [StringLength(MaxShortLength)]
    public string? CountryCode { get; set; }

    [StringLength(MaxShortLength)]
    public string? Mobile { get; set; }

    [Display(Name = "Extn")]
    [StringLength(MaxShortLength)]
    public string? Extension { get; set; }

    [StringLength(MaxShortLength)]
    public string? Phone { get; set; }

    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(2000)]
    public string? Address { get; set; }

    [Display(Name = "Pin")]
    [StringLength(MaxShortLength)]
    public string? Pin { get; set; }

    [Display(Name = "City")]
    public int CityId { get; set; }

    [Display(Name = "State")]
    public int StateId { get; set; }

    [Display(Name = "Country")]
    public int CountryId { get; set; }

    [Display(Name = "GSTIN")]
    [StringLength(MaxShortLength)]
    public string? Gstin { get; set; }

    [Display(Name = "PAN")]
    [StringLength(MaxShortLength)]
    public string? Pan { get; set; }

    [Display(Name = "Tamil Name")]
    [StringLength(100)]
    public string? TamilName { get; set; }

    /// <summary>Family-specific column (Budget for Cost Center).</summary>
    public double? Extra { get; set; }

    // ---- Account profile (Ship To / Account Master)

    [Display(Name = "Account Type")]
    public int AccountTypeId { get; set; }

    [Display(Name = "Type of Taxpayer")]
    public int TaxpayerId { get; set; }

    [Display(Name = "Business Type")]
    public int BusinessTypeId { get; set; }

    [Display(Name = "Credit Limit")]
    [Range(0, 1_000_000_000_000, ErrorMessage = "Credit Limit cannot be negative")]
    public double? CreditLimit { get; set; }

    [Display(Name = "Credit Days")]
    [Range(0, 9999, ErrorMessage = "Credit Days must be between 0 and 9999")]
    public int? CreditDays { get; set; }

    [Display(Name = "Payment Terms")]
    public int PaymentTermsId { get; set; }

    [Display(Name = "Customer")]
    public int CustomerId { get; set; }

    [Display(Name = "Cost Center")]
    public int CostCenterId { get; set; }

    [Display(Name = "Ship To")]
    public int ShipToId { get; set; }

    /// <summary>Product fields, units and rates (Product Master only).</summary>
    public ProductInput Product { get; set; } = new();

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    /// <summary>Custom field values as typed (index 0 = fcustom1). Always 10 entries after <see cref="Normalize"/>.</summary>
    public List<string?> Custom { get; set; } = [];

    public void Normalize()
    {
        static string Clean(string? s) => s?.Trim() ?? "";
        Name = Clean(Name); Code = Clean(Code); PrintName = Clean(PrintName); CountryCode = Clean(CountryCode);
        Mobile = Clean(Mobile); Extension = Clean(Extension); Phone = Clean(Phone); Email = Clean(Email);
        Address = Clean(Address); Pin = Clean(Pin); Gstin = Clean(Gstin).ToUpperInvariant(); Pan = Clean(Pan).ToUpperInvariant();
        TamilName = Clean(TamilName);
        Custom = Enumerable.Range(0, 10).Select(i => i < Custom.Count ? Clean(Custom[i]) : "").Cast<string?>().ToList();
    }
}

/// <summary>Attachment change for one slot.</summary>
public sealed record ImageChange(int Index, byte[]? NewImage, bool Remove);
