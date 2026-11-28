using System.ComponentModel.DataAnnotations;

namespace Manishee.Domain.Masters;

// ---------------------------------------------------------------- Area (fl_area, frm_area)

public sealed class AreaMaster : IMasterEntity
{
    public int Id { get; init; }
    public int SeqId { get; init; }
    public string Name { get; init; } = "";
    public string Code { get; init; } = "";
    public string PrintName { get; init; } = "";
    public string Address { get; init; } = "";
    public string Pin { get; init; } = "";
    public bool IsActive { get; init; }

    /// <summary>Updatearea rewrites the creation columns, so the stored values are sent back unchanged.</summary>
    public DateTime CreationDate { get; init; }
    public DateTime CreationTime { get; init; }
}

public sealed class AreaInput : IMasterInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter Name")]
    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(50)]  // @fcode varchar(50)
    public string? Code { get; set; }

    [Display(Name = "Print Name")]
    [StringLength(200)]
    public string? PrintName { get; set; }

    [StringLength(2000)]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Enter Pin")]
    [StringLength(50)]  // @fpin varchar(50)
    public string? Pin { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public void Normalize()
    {
        Name = InputText.Clean(Name);
        Code = InputText.Clean(Code);
        PrintName = InputText.Clean(PrintName);
        Address = InputText.Clean(Address);
        Pin = InputText.Clean(Pin);
    }

    public static AreaInput From(AreaMaster area) => new()
    {
        Id = area.Id, Name = area.Name, Code = area.Code, PrintName = area.PrintName,
        Address = area.Address, Pin = area.Pin, IsActive = area.IsActive
    };

    public AreaMaster ToEntity(AreaMaster? existing) => new()
    {
        Id = Id, SeqId = existing?.SeqId ?? 0, Name = InputText.Clean(Name), Code = InputText.Clean(Code),
        PrintName = InputText.Clean(PrintName), Address = InputText.Clean(Address), Pin = InputText.Clean(Pin),
        IsActive = IsActive,
        CreationDate = existing?.CreationDate ?? default, CreationTime = existing?.CreationTime ?? default
    };
}

// ---------------------------------------------------------------- Currency (fl_currency, frm_currencymaster)

public sealed class CurrencyMaster : IMasterEntity
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Code { get; init; } = "";
    public string Symbol { get; init; } = "";

    /// <summary>"Change" on the desktop form: the sub-unit name, e.g. Paise.</summary>
    public string Change { get; init; } = "";
    public int AccDecimal { get; init; }
    public double ConversionRate { get; init; }

    /// <summary>currImage. Not editable on the web yet; kept as stored.</summary>
    public byte[]? Image { get; init; }
}

public sealed class CurrencyInput : IMasterInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter Name")]
    [StringLength(50)]  // SP parameters are varchar(50)
    public string? Name { get; set; }

    [StringLength(50)]
    public string? Code { get; set; }

    [StringLength(50)]
    public string? Symbol { get; set; }

    [Display(Name = "Change (sub-unit)")]
    [StringLength(50)]
    public string? Change { get; set; }

    [Display(Name = "AccDecimal")]
    [Required(ErrorMessage = "Enter AccDecimal")]
    [Range(0, 6, ErrorMessage = "AccDecimal must be a whole number from 0 to 6")]
    public int? AccDecimal { get; set; }

    [Display(Name = "Conversion Rate")]
    [Required(ErrorMessage = "Enter Conversion Rate")]
    [Range(0.000001, 1_000_000_000, ErrorMessage = "Conversion Rate must be greater than 0")]
    public double? ConversionRate { get; set; }

    public void Normalize()
    {
        Name = InputText.Clean(Name);
        Code = InputText.Clean(Code);
        Symbol = InputText.Clean(Symbol);
        Change = InputText.Clean(Change);
    }

    public static CurrencyInput From(CurrencyMaster c) => new()
    {
        Id = c.Id, Name = c.Name, Code = c.Code, Symbol = c.Symbol, Change = c.Change,
        AccDecimal = c.AccDecimal, ConversionRate = c.ConversionRate
    };

    public CurrencyMaster ToEntity(CurrencyMaster? existing) => new()
    {
        Id = Id, Name = InputText.Clean(Name), Code = InputText.Clean(Code), Symbol = InputText.Clean(Symbol),
        Change = InputText.Clean(Change), AccDecimal = AccDecimal ?? 0, ConversionRate = ConversionRate ?? 0,
        Image = existing?.Image ?? []  // desktop stores an empty image when none is picked
    };
}

// ---------------------------------------------------------------- Sales Man (fl_sales, frm_salesman)

public sealed class SalesmanMaster : IMasterEntity
{
    public int Id { get; init; }
    public int SeqId { get; init; }
    public string Name { get; init; } = "";
    public string Code { get; init; } = "";
    public string PrintName { get; init; } = "";
    public string CountryCode { get; init; } = "";
    public string Mobile { get; init; } = "";
    public string Extension { get; init; } = "";
    public string Phone { get; init; } = "";
    public string Email { get; init; } = "";
    public string Address { get; init; } = "";
    public int AreaId { get; init; }
    public string PinCode { get; init; } = "";
    public int CityId { get; init; }
    public int StateId { get; init; }
    public int CountryId { get; init; }

    /// <summary>Not on the form; the desktop overwrites both with today's date on every save. Kept as stored on edit.</summary>
    public DateTime DateOfBirth { get; init; }
    public DateTime Anniversary { get; init; }
}

public sealed class SalesmanInput : IMasterInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter Name")]
    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(50)]
    public string? Code { get; set; }

    [Display(Name = "Print Name")]
    [StringLength(200)]
    public string? PrintName { get; set; }

    [Display(Name = "Country Code")]
    [StringLength(50)]
    public string? CountryCode { get; set; }

    [StringLength(50)]
    public string? Mobile { get; set; }

    [Display(Name = "Extn")]
    [StringLength(50)]
    public string? Extension { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(2000)]
    public string? Address { get; set; }

    [Display(Name = "Area")]
    public int AreaId { get; set; }

    [Display(Name = "Pin Code")]
    [StringLength(50)]
    public string? PinCode { get; set; }

    [Display(Name = "City")]
    public int CityId { get; set; }

    [Display(Name = "State")]
    public int StateId { get; set; }

    [Display(Name = "Country")]
    public int CountryId { get; set; }

    public void Normalize()
    {
        Name = InputText.Clean(Name);
        Code = InputText.Clean(Code);
        PrintName = InputText.Clean(PrintName);
        CountryCode = InputText.Clean(CountryCode);
        Mobile = InputText.Clean(Mobile);
        Extension = InputText.Clean(Extension);
        Phone = InputText.Clean(Phone);
        Email = InputText.Clean(Email);
        Address = InputText.Clean(Address);
        PinCode = InputText.Clean(PinCode);
    }

    public static SalesmanInput From(SalesmanMaster s) => new()
    {
        Id = s.Id, Name = s.Name, Code = s.Code, PrintName = s.PrintName, CountryCode = s.CountryCode,
        Mobile = s.Mobile, Extension = s.Extension, Phone = s.Phone, Email = s.Email, Address = s.Address,
        AreaId = s.AreaId, PinCode = s.PinCode, CityId = s.CityId, StateId = s.StateId, CountryId = s.CountryId
    };

    public SalesmanMaster ToEntity(SalesmanMaster? existing, DateTime today) => new()
    {
        Id = Id, SeqId = existing?.SeqId ?? 0, Name = InputText.Clean(Name), Code = InputText.Clean(Code),
        PrintName = InputText.Clean(PrintName), CountryCode = InputText.Clean(CountryCode),
        Mobile = InputText.Clean(Mobile), Extension = InputText.Clean(Extension), Phone = InputText.Clean(Phone),
        Email = InputText.Clean(Email), Address = InputText.Clean(Address), AreaId = AreaId,
        PinCode = InputText.Clean(PinCode), CityId = CityId, StateId = StateId, CountryId = CountryId,
        DateOfBirth = existing?.DateOfBirth ?? today, Anniversary = existing?.Anniversary ?? today
    };
}

// ---------------------------------------------------------------- Tax (fl_taxmaster, frm_taxmaster)

public static class TaxTypes
{
    /// <summary>cmb_tax_type items; fl_taxmaster.ftaxtype stores the index.</summary>
    public static readonly IReadOnlyList<string> Names = ["Taxable", "Non-Taxable", "Exempted Tax", "Nil Tax", "RCM"];

    public const int Taxable = 0;
    public const int Rcm = 4;

    /// <summary>Taxable and RCM need CGST, SGST and IGST (frm_taxmaster.btn_save_Click).</summary>
    public static bool RequiresGst(int taxType) => taxType is Taxable or Rcm;

    public static string NameOf(int taxType) => taxType >= 0 && taxType < Names.Count ? Names[taxType] : "";
}

public sealed class TaxMaster : IMasterEntity
{
    public int Id { get; init; }
    public int SeqId { get; init; }
    public string Name { get; init; } = "";
    public string Code { get; init; } = "";
    public string PrintName { get; init; } = "";
    public int TaxType { get; init; }
    public double Cgst { get; init; }
    public double Sgst { get; init; }
    public double Igst { get; init; }
    public double Cess { get; init; }
    public bool IsActive { get; init; }

    // Hidden on the desktop form (Visible = false): kept as stored on edit.
    public string TamilName { get; init; } = "";
    public IReadOnlyList<double> ExtraTaxes { get; init; } = new double[10];

    /// <summary>Hidden voucher combo; the desktop saves its SelectedIndex, i.e. -1.</summary>
    public int TaxVoucher { get; init; } = -1;
}

public sealed class TaxInput : IMasterInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter Name")]
    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(50)]
    public string? Code { get; set; }

    [Display(Name = "Print Description")]
    [Required(ErrorMessage = "Enter Print Description")]
    [StringLength(200)]
    public string? PrintName { get; set; }

    [Display(Name = "Tax Type")]
    [Range(0, 4, ErrorMessage = "Select Tax Type")]
    public int TaxType { get; set; }

    [Display(Name = "CGST %")]
    [Range(0, 100, ErrorMessage = "CGST must be between 0 and 100")]
    public double Cgst { get; set; }

    [Display(Name = "SGST %")]
    [Range(0, 100, ErrorMessage = "SGST must be between 0 and 100")]
    public double Sgst { get; set; }

    [Display(Name = "IGST %")]
    [Range(0, 100, ErrorMessage = "IGST must be between 0 and 100")]
    public double Igst { get; set; }

    [Display(Name = "Cess %")]
    [Range(0, 100, ErrorMessage = "Cess must be between 0 and 100")]
    public double Cess { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public void Normalize()
    {
        Name = InputText.Clean(Name);
        Code = InputText.Clean(Code);
        PrintName = InputText.Clean(PrintName);
    }

    public static TaxInput From(TaxMaster t) => new()
    {
        Id = t.Id, Name = t.Name, Code = t.Code, PrintName = t.PrintName, TaxType = t.TaxType,
        Cgst = t.Cgst, Sgst = t.Sgst, Igst = t.Igst, Cess = t.Cess, IsActive = t.IsActive
    };

    public TaxMaster ToEntity(TaxMaster? existing) => new()
    {
        Id = Id, SeqId = existing?.SeqId ?? 0, Name = InputText.Clean(Name), Code = InputText.Clean(Code),
        PrintName = InputText.Clean(PrintName), TaxType = TaxType,
        Cgst = Cgst, Sgst = Sgst, Igst = Igst, Cess = Cess, IsActive = IsActive,
        TamilName = existing?.TamilName ?? "",
        ExtraTaxes = existing?.ExtraTaxes ?? new double[10],
        TaxVoucher = existing?.TaxVoucher ?? -1
    };
}
