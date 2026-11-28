using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Manishee.Domain.Masters;

/// <summary>
/// Master › Reminder (frm_remainders, Iremainder): fl_remainder. fperiodicdays is the index of the desktop's Periodic
/// list, fperiodicbefore the days before the reminder date to start reminding, fflags 1 for a live reminder.
/// </summary>
public sealed record ReminderMaster(int Id, string Name, string Description, DateTime ReminderDate, DateTime PeriodicDate, int Periodic, int RemindBefore);

/// <summary>A row of the reminder list (flview_remainders: Name, Description, Remainder Date, Periodic Date).</summary>
public sealed record ReminderListItem(int Id, string Name, string Description, DateTime ReminderDate, DateTime PeriodicDate);

public static class ReminderPeriodic
{
    /// <summary>cmb_periodic's items; the stored value is the index (0, the blank first item, is "not chosen").</summary>
    public static readonly IReadOnlyList<string> Options = ["", "Weekly", "Monthly", "Quarterly", "Annually", "Biannually"];

    public static string Text(int index) => index > 0 && index < Options.Count ? Options[index] : "";
}

/// <summary>The Reminder form (txt_Name, txt_description, dt_remainder, cmb_periodic, txt_remainbefore).</summary>
public sealed class ReminderInput
{
    public int Id { get; set; }

    /// <summary>txt_Name: up to 70 characters.</summary>
    [Required(ErrorMessage = "Enter Name")]
    [StringLength(70, ErrorMessage = "Maximum length is 70 characters.")]
    public string Name { get; set; } = "";

    /// <summary>txt_description (txt_description_TextChanged cuts it at 1000).</summary>
    [StringLength(1000, ErrorMessage = "Maximum length is 1000 characters.")]
    public string? Description { get; set; }

    [Display(Name = "Reminder Date")]
    [Required(ErrorMessage = "Enter Reminder Date")]
    [DataType(DataType.Date)]
    public DateTime? ReminderDate { get; set; } = DateTime.Today;

    /// <summary>Index into <see cref="ReminderPeriodic.Options"/>; the desktop requires one.</summary>
    [Display(Name = "Periodic")]
    [Range(1, 5, ErrorMessage = "Please Enter Periodic days")]
    public int Periodic { get; set; }

    /// <summary>txt_remainbefore: whole days, no negatives; empty saves 0 and 0 shows empty.</summary>
    [Display(Name = "Reminder Before")]
    [Range(0, int.MaxValue, ErrorMessage = "Negative values are not allowed")]
    public int? RemindBefore { get; set; }

    public void Normalize()
    {
        Name = (Name ?? "").Trim();
        Description ??= "";
    }

    public static ReminderInput From(ReminderMaster r) => new()
    {
        Id = r.Id, Name = r.Name, Description = r.Description, ReminderDate = r.ReminderDate, Periodic = r.Periodic,
        RemindBefore = r.RemindBefore == 0 ? null : r.RemindBefore
    };

    public static string DateText(DateTime date) => date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
}
