using Manishee.Domain.Common;
using Manishee.Domain.Companies;
using Manishee.Services.Companies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class EditCompanyViewModel
{
    public required CompanyEditInput Input { get; init; }
    public required CompanyFormLists Lists { get; init; }
    public bool HasLogo { get; init; }
}

/// <summary>
/// Company › Edit Company (frm_companydetails, compflg ""): the company's address, registration, contact, current financial
/// year and logo. Delete Company stays in the desktop app.
/// </summary>
public sealed class EditCompanyController(ICompanyAdminService service) : Controller
{
    private const long MaxLogo = 5 * 1024 * 1024;

    /// <summary>
    /// Signed in only to complete a new company (frm_login with no financial year assigned): the desktop opens
    /// frm_companydetails then whatever the user's rights, and shows the login again once it closes.
    /// </summary>
    private bool InSetup => Manishee.Web.Infrastructure.CompanySetupFilter.InSetup(User);

    private bool Allowed => InSetup || service.CanView(CompanyAdminService.EditCompanyRight);

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (!Allowed)
            return Forbid();
        if (await service.CompanyAsync(ct) is not { } company)
            return NotFound();
        return await ShowAsync(company.Input, company.HasLogo, ct);
    }

    [HttpPost]
    [RequestSizeLimit(MaxLogo + 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxLogo + 1024 * 1024)]
    public async Task<IActionResult> Index([Bind(Prefix = "Input")] CompanyEditInput input, IFormFile? logo, CancellationToken ct)
    {
        if (!Allowed)
            return Forbid();
        var stored = await service.CompanyAsync(ct);
        if (stored is null)
            return NotFound();
        byte[]? picture = null;
        if (logo is { Length: > 0 })
        {
            using var ms = new MemoryStream();
            await logo.CopyToAsync(ms, ct);
            picture = ms.ToArray();
            if (picture.Length > MaxLogo || Manishee.Data.Companies.CompanyLogoRepository.ContentType(picture) is not ("image/png" or "image/jpeg" or "image/gif" or "image/bmp"))
            {
                ModelState.AddModelError("Logo", "Choose a picture (PNG, JPG, GIF or BMP) of at most 5 MB.");
                return await ShowAsync(input, stored.HasLogo, ct);
            }
        }
        foreach (var key in ModelState.Keys.Where(k => ModelState[k]!.Errors.Count > 0).ToList())
            ModelState.Remove(key);  // the service checks each field with the desktop's messages
        var result = await service.SaveCompanyAsync(input, picture, InSetup, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (result.Succeeded && InSetup)
        {
            // The company is complete: as frm_login does after frm_companydetails closes, the login comes back.
            await HttpContext.SignOutAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "Updated Sucessfully. Login again to work in the company.";
            return RedirectToAction("Login", "Account");
        }
        if (result.Succeeded)
        {
            TempData["Success"] = "Updated Sucessfully";
            return RedirectToAction(nameof(Index));
        }
        AdminSettingsErrors.Add(ModelState, result, "Input.");
        input.Password = input.ConfirmPassword = null;
        return await ShowAsync(input, stored.HasLogo, ct);
    }

    private async Task<IActionResult> ShowAsync(CompanyEditInput input, bool hasLogo, CancellationToken ct)
    {
        ViewData["Title"] = "Edit Company";
        return View("~/Views/Company/Edit.cshtml", new EditCompanyViewModel { Input = input, Lists = await service.ListsAsync(ct), HasLogo = hasLogo });
    }
}

public sealed class FinancialMasterViewModel
{
    public required IReadOnlyList<FinancialYearRow> Years { get; init; }

    /// <summary>The year being edited (0 = a new one) and its start date.</summary>
    public int Id { get; init; }
    public DateTime Start { get; init; }
    public string? Search { get; init; }
    public bool Editing { get; init; }
}

/// <summary>
/// Company › Financial Master (frm_financesearch + frm_financialyear): the company's financial years; Add / Edit a year by its
/// start date (end, name and code follow). There is no Delete, as on the desktop.
/// </summary>
public sealed class FinancialMasterController(ICompanyAdminService service, TimeProvider clock) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? id, bool add, string? search, CancellationToken ct)
    {
        if (!service.CanView(CompanyAdminService.FinancialMasterRight))
            return Forbid();
        var start = FinancialYearNaming.DefaultStart(clock.GetLocalNow().Date);
        if (id is > 0)
        {
            if (await service.FinancialYearAsync(id.Value, ct) is not { } year)
                return NotFound();
            start = year.Start;
        }
        return await ShowAsync(id ?? 0, start, add || id is > 0, search, ct);
    }

    [HttpPost]
    public async Task<IActionResult> Index(int id, DateTime start, CancellationToken ct)
    {
        if (!service.CanView(CompanyAdminService.FinancialMasterRight))
            return Forbid();
        var result = await service.SaveFinancialYearAsync(id, start, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (result.Succeeded)
        {
            TempData["Success"] = id > 0 ? "Updated Sucessfully" : "Saved Sucessfully";
            return RedirectToAction(nameof(Index));
        }
        AdminSettingsErrors.Add(ModelState, result);
        return await ShowAsync(id, start, true, null, ct);
    }

    private async Task<IActionResult> ShowAsync(int id, DateTime start, bool editing, string? search, CancellationToken ct)
    {
        ViewData["Title"] = "Financial Master";
        var years = await service.FinancialYearsAsync(ct);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            years = years.Where(y => y.Name.Contains(s, StringComparison.OrdinalIgnoreCase) || y.Code.Contains(s, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        return View("~/Views/Company/FinancialMaster.cshtml", new FinancialMasterViewModel { Years = years, Id = id, Start = start, Search = search, Editing = editing });
    }
}

/// <summary>
/// Company › Backup (frm_backup): the company database (and the license database, as the desktop does) backed up and
/// downloaded by the browser as one zip. There is no folder to pick: the browser saves it. Restore stays in the desktop app.
/// </summary>
public sealed class BackupController(ICompanyAdminService service) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        if (!service.CanView(CompanyAdminService.BackupRight))
            return Forbid();
        ViewData["Title"] = "Backup";
        return View("~/Views/Company/Backup.cshtml");
    }

    [HttpPost]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        if (!service.CanView(CompanyAdminService.BackupRight))
            return Forbid();
        var result = await service.BackupAsync(ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (!result.Succeeded || result.Value is not { } backup)
            return Conflict(new { error = result.Error ?? "Backup not successful" });
        // The zip is a temp file: deleted once it has been sent.
        var stream = new FileStream(backup.ZipPath, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, 81920,
            FileOptions.Asynchronous | FileOptions.DeleteOnClose);
        return File(stream, "application/zip", backup.FileName);
    }
}

public sealed class NewCompanyViewModel
{
    public string? Database { get; init; }
    public required NewCompanyInput Input { get; init; }
}

/// <summary>
/// Company › New Company (frm_companydetails, compflg "1"): company name, address and the first financial year. Create
/// makes the next ManisheeNNNNN database and runs the desktop's TableScript.xml in it (nothing else), then saves the company
/// and its financial year. The new company is then chosen at login.
/// </summary>
public sealed class NewCompanyController(ICompanyCreationService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (!service.CanCreate)
            return Forbid();
        var form = await service.NewCompanyFormAsync(ct);
        return Show(form.Database, new NewCompanyInput { Start = form.Start });
    }

    [HttpPost]
    public async Task<IActionResult> Index([Bind(Prefix = "Input")] NewCompanyInput input, CancellationToken ct)
    {
        if (!service.CanCreate)
            return Forbid();
        ModelState.Clear();
        var result = await service.CreateAsync(input, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (result.Succeeded && result.Value is { } company)
        {
            TempData["Success"] = $"Created Sucessfully: {company.Name} ({company.DatabaseName}). Login to it to complete its details (Edit Company).";
            return RedirectToAction(nameof(Index));
        }
        foreach (var (field, message) in result.FieldErrors)
            ModelState.AddModelError("Input." + field, message);
        if (result.FieldErrors.Count == 0)
            ModelState.AddModelError("", result.Error ?? "Unable to Create Company");
        return Show((await service.NewCompanyFormAsync(ct)).Database, input);
    }

    private ViewResult Show(string? database, NewCompanyInput input)
    {
        ViewData["Title"] = "New Company";
        return View("~/Views/Company/NewCompany.cshtml", new NewCompanyViewModel { Database = database, Input = input });
    }
}

/// <summary>
/// Company › Restore (frm_restore): the backup is uploaded from the browser (a .bak, or the .zip Backup downloads) instead
/// of a path on the server, and restored as the next ManisheeNNNNN database. The new company is then chosen at login.
/// </summary>
public sealed class RestoreController(ICompanyCreationService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (!service.CanRestore)
            return Forbid();
        ViewData["Title"] = "Restore";
        return View("~/Views/Company/Restore.cshtml", (await service.NewCompanyFormAsync(ct)).Database);
    }

    [HttpPost]
    [DisableRequestSizeLimit]
    [RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue)]
    public async Task<IActionResult> Create(IFormFile? backup, CancellationToken ct)
    {
        if (!service.CanRestore)
            return Forbid();
        if (backup is not { Length: > 0 })
            return Conflict(new { error = "Select Path" });
        await using var stream = backup.OpenReadStream();
        var result = await service.RestoreAsync(stream, backup.FileName, ct);
        if (result.Status == ResultStatus.Forbidden)
            return Forbid();
        if (!result.Succeeded || result.Value is not { } company)
            return Conflict(new { error = result.FieldErrors.Values.FirstOrDefault() ?? result.Error ?? "Restored Failed" });
        return Ok(new { message = $"Restored Sucessfully: {company.Name} ({company.DatabaseName}). Choose it at login to work in it.", database = company.DatabaseName, name = company.Name });
    }
}
