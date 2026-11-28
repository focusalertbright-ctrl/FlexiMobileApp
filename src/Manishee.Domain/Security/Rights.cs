namespace Manishee.Domain.Security;

/// <summary>
/// Module names exactly as they appear in the WinForms rights string
/// (frm_main.lbl_rights, e.g. "Bank Master,add;Bank Master,edit;").
/// </summary>
public static class Modules
{
    public const string BankMaster = "Bank Master";
    public const string CityMaster = "City Master";
    public const string PaymentTerms = "Payment Terms";
    public const string UnitMaster = "Unit Master";
    public const string AreaMaster = "Area Master";
    public const string CurrencyMaster = "Currency Master";
    public const string SalesmanMaster = "Sales Man Master";
    public const string TaxMaster = "Tax Master";
    public const string Reminder = "Reminder";
}

/// <summary>Action part of a rights entry ("add" / "edit" / "delete").</summary>
public static class RightActions
{
    public const string Add = "add";
    public const string Edit = "edit";
    public const string Delete = "delete";
}
