using System.ComponentModel.DataAnnotations;

namespace Manishee.Domain.Masters;

/// <summary>Id/name pair for dropdowns (state, country, ...).</summary>
public sealed record LookupItem(int Id, string Name);

/// <summary>Grid row shared by the code+name masters.</summary>
public sealed class MasterListItem
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Code { get; init; } = "";
    public bool IsActive { get; init; }

    /// <summary>Module-specific extra column (state for City, credit days, decimal points, ...).</summary>
    public string Detail { get; init; } = "";
}

/// <summary>Which column the list search applies to (the desktop grids have a Name box and a Code box).</summary>
public enum MasterSearchField
{
    Name,
    Code,

    /// <summary>Name or code starts with the text (the tree masters' default search).</summary>
    NameOrCode
}

// ---------------------------------------------------------------- City (fl_city, frm_city)

public sealed class CityMaster : IMasterEntity
{
    public int Id { get; init; }
    public int SeqId { get; init; }
    public string Name { get; init; } = "";
    public string Code { get; init; } = "";
    public int StateId { get; init; }
    public int CountryId { get; init; }
    public bool IsActive { get; init; }
}

public sealed class CityInput : IMasterInput
{
    public int Id { get; set; }

    [Display(Name = "City Name")]
    [Required(ErrorMessage = "Enter City Name")]
    [StringLength(100)]  // UpdateCity @fname varchar(100)
    public string? Name { get; set; }

    [Display(Name = "City Code")]
    [StringLength(50)]
    public string? Code { get; set; }

    [Display(Name = "State")]
    [Range(1, int.MaxValue, ErrorMessage = "Select State")]
    public int StateId { get; set; }

    [Display(Name = "Country")]
    [Range(1, int.MaxValue, ErrorMessage = "Select Country")]
    public int CountryId { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public void Normalize()
    {
        Name = InputText.Clean(Name);
        Code = InputText.Clean(Code);
    }

    public static CityInput From(CityMaster city) => new()
    {
        Id = city.Id, Name = city.Name, Code = city.Code,
        StateId = city.StateId, CountryId = city.CountryId, IsActive = city.IsActive
    };

    public CityMaster ToEntity(CityMaster? existing) => new()
    {
        Id = Id, SeqId = existing?.SeqId ?? 0, Name = InputText.Clean(Name), Code = InputText.Clean(Code),
        StateId = StateId, CountryId = CountryId, IsActive = IsActive
    };
}

// ---------------------------------------------------------------- Payment Terms (fl_paymentterms, frm_paymentterms)

public sealed class PaymentTerm : IMasterEntity
{
    public int Id { get; init; }
    public int SeqId { get; init; }
    public string Name { get; init; } = "";
    public string Code { get; init; } = "";
    public int CreditDays { get; init; }
    public bool IsActive { get; init; }
}

public sealed class PaymentTermInput : IMasterInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter Name")]
    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(50)]
    public string? Code { get; set; }

    [Display(Name = "Credit Days")]
    [Required(ErrorMessage = "Enter Credit Days")]
    [Range(0, 9999, ErrorMessage = "Credit Days must be between 0 and 9999")]
    public int? CreditDays { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public void Normalize()
    {
        Name = InputText.Clean(Name);
        Code = InputText.Clean(Code);
    }

    public static PaymentTermInput From(PaymentTerm term) => new()
    {
        Id = term.Id, Name = term.Name, Code = term.Code, CreditDays = term.CreditDays, IsActive = term.IsActive
    };

    public PaymentTerm ToEntity(PaymentTerm? existing) => new()
    {
        Id = Id, SeqId = existing?.SeqId ?? 0, Name = InputText.Clean(Name), Code = InputText.Clean(Code),
        CreditDays = CreditDays ?? 0, IsActive = IsActive
    };
}

// ---------------------------------------------------------------- Units (fl_unitsmaster, frm_unitsmaster)

public sealed class UnitMaster : IMasterEntity
{
    public int Id { get; init; }
    public int SeqId { get; init; }
    public string Name { get; init; } = "";
    public string Code { get; init; } = "";
    public int DecimalPoints { get; init; }
    public bool IsActive { get; init; }
}

public sealed class UnitInput : IMasterInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter Name")]
    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(50)]
    public string? Code { get; set; }

    /// <summary>Stored as float; the desktop accepts any number (blank = 0). Whole numbers 0-6 here.</summary>
    [Display(Name = "Decimal Points")]
    [Range(0, 6, ErrorMessage = "Decimal Points must be a whole number from 0 to 6")]
    public int DecimalPoints { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public void Normalize()
    {
        Name = InputText.Clean(Name);
        Code = InputText.Clean(Code);
    }

    public static UnitInput From(UnitMaster unit) => new()
    {
        Id = unit.Id, Name = unit.Name, Code = unit.Code, DecimalPoints = unit.DecimalPoints, IsActive = unit.IsActive
    };

    public UnitMaster ToEntity(UnitMaster? existing) => new()
    {
        Id = Id, SeqId = existing?.SeqId ?? 0, Name = InputText.Clean(Name), Code = InputText.Clean(Code),
        DecimalPoints = DecimalPoints, IsActive = IsActive
    };
}
