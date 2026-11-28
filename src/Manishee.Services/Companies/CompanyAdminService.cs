using System.Globalization;
using Manishee.Data.Common;
using Manishee.Data.Companies;
using Manishee.Domain.Common;
using Manishee.Domain.Companies;
using Manishee.Domain.Masters;
using Manishee.Services.Security;

namespace Manishee.Services.Companies;

/// <summary>The Edit Company form's lists.</summary>
public sealed class CompanyFormLists
{
    public required IReadOnlyList<LookupItem> Cities { get; init; }
    public required IReadOnlyDictionary<int, int> CityStates { get; init; }
    public required IReadOnlyList<LookupItem> States { get; init; }
    public required IReadOnlyList<LookupItem> Countries { get; init; }
    public required IReadOnlyList<LookupItem> Taxpayers { get; init; }
    public required IReadOnlyList<LookupItem> BusinessTypes { get; init; }
    public required IReadOnlyList<FinancialYearRow> FinancialYears { get; init; }
}

/// <summary>A backup ready to download: a zip in the web server's temp folder (the caller deletes it) and its file name.</summary>
public sealed record BackupDownload(string ZipPath, string FileName);

/// <summary>Configuration section "Backup".</summary>
public sealed class BackupOptions
{
    /// <summary>
    /// Staging folder for the .bak files: SQL Server writes them there and the web app reads them into the download, so
    /// both must reach it. The .bak files are removed after each download. Empty: the SQL Server's default backup folder.
    /// </summary>
    public string Directory { get; set; } = "";

    /// <summary>The license database backed up with each company (the desktop backs up TFlxy too); empty: none.</summary>
    public string LicenseDatabase { get; set; } = "TFlxy";
}

public interface ICompanyAdminService
{
    bool CanView(string rightsItem);
    Task<CompanyDetails?> CompanyAsync(CancellationToken ct = default);
    Task<CompanyFormLists> ListsAsync(CancellationToken ct = default);

    /// <summary>
    /// frm_companydetails.btn_save_Click (edit mode). <paramref name="logo"/>: a new picture, or null.
    /// <paramref name="companySetup"/>: opened by the login to complete a new company, which needs no rights.
    /// </summary>
    Task<Result> SaveCompanyAsync(CompanyEditInput input, byte[]? logo, bool companySetup = false, CancellationToken ct = default);

    Task<IReadOnlyList<FinancialYearRow>> FinancialYearsAsync(CancellationToken ct = default);
    Task<FinancialYearRow?> FinancialYearAsync(int id, CancellationToken ct = default);

    /// <summary>frm_financialyear.btn_testconnection_Click (Save): a new year (id 0) or a change of its start date.</summary>
    Task<Result<int>> SaveFinancialYearAsync(int id, DateTime start, CancellationToken ct = default);

    /// <summary>
    /// frm_backup.btn_backup_Click, for the browser: the company database (and the license database) backed up and zipped
    /// for download, named after the company. No folder is chosen: the browser saves the download.
    /// </summary>
    Task<Result<BackupDownload>> BackupAsync(CancellationToken ct = default);
}

public sealed class CompanyAdminService(ICompanyAdminRepository repository, ILookupRepository lookups, ICurrentUser user,
    Manishee.Data.Connections.ICompanyContext company, Microsoft.Extensions.Options.IOptions<BackupOptions> backupOptions, TimeProvider clock) : ICompanyAdminService
{
    public const string EditCompanyRight = "Edit Company", FinancialMasterRight = "Financial Master", BackupRight = "Backup";

    public bool CanView(string rightsItem) => user.HasRight(rightsItem, "view");

    public Task<CompanyDetails?> CompanyAsync(CancellationToken ct = default) => repository.CompanyAsync(ct);

    public async Task<CompanyFormLists> ListsAsync(CancellationToken ct = default) => new()
    {
        Cities = await lookups.CitiesAsync(ct), CityStates = await lookups.CityStatesAsync(ct), States = await lookups.StatesAsync(ct),
        Countries = await lookups.CountriesAsync(ct), Taxpayers = await lookups.TaxpayersAsync(ct), BusinessTypes = await lookups.BusinessTypesAsync(ct),
        FinancialYears = await repository.FinancialYearsAsync(ct)
    };

    public async Task<Result> SaveCompanyAsync(CompanyEditInput input, byte[]? logo, bool companySetup = false, CancellationToken ct = default)
    {
        if (!companySetup && !CanView(EditCompanyRight))
            return Result.Forbidden("You don't have rights to edit the company.");
        if (await repository.CompanyAsync(ct) is null)
            return Result.NotFound("The company details are missing.");
        var lists = await ListsAsync(ct);
        string T(string? s) => s?.Trim() ?? "";
        input.Name = T(input.Name); input.Code = T(input.Code); input.Address = T(input.Address); input.Pin = T(input.Pin);
        input.Gstin = T(input.Gstin).ToUpperInvariant(); input.Pan = T(input.Pan).ToUpperInvariant(); input.Email = T(input.Email);
        input.Extn = T(input.Extn); input.Phone = T(input.Phone); input.CountryCode = T(input.CountryCode); input.Mobile = T(input.Mobile);
        input.Website = T(input.Website);
        // btn_save_Click's checks, in its order; the first failing one is reported for its box.
        var errors = new Dictionary<string, string>();
        void Check(bool failed, string field, string message) { if (failed) errors.TryAdd(field, message); }
        Check(input.Name.Length == 0, nameof(input.Name), "Enter Company Name");
        Check(input.Code.Length == 0, nameof(input.Code), "Enter Company Code");
        Check(input.Address.Length == 0, nameof(input.Address), "Enter Address");
        Check(lists.FinancialYears.All(y => y.Id != input.FinanceTagId), nameof(input.FinanceTagId), "Select Finance Tag");
        Check(lists.Cities.All(c => c.Id != input.CityId || c.Id == 0), nameof(input.CityId), "Select City");
        Check(input.Pin.Length == 0, nameof(input.Pin), "Enter Pin");
        Check(input.Pin.Length is > 0 and not 6, nameof(input.Pin), "Invalid Pin");
        Check(lists.States.All(s => s.Id != input.StateId || s.Id == 0), nameof(input.StateId), "Select State");
        Check(lists.Countries.All(c => c.Id != input.CountryId || c.Id == 0), nameof(input.CountryId), "Select Country");
        var registered = input.TaxpayerId != CompanyFieldRules.UnregisteredTaxpayer;
        Check(registered && input.Gstin.Length == 0, nameof(input.Gstin), "Enter GSTIN");
        Check(registered && input.Gstin.Length is > 0 and not 15, nameof(input.Gstin), "Invalid GSTIN");
        var turnoverOk = double.TryParse(T(input.Turnover).Replace(",", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var turnover)
            && double.IsFinite(turnover) && turnover != 0;
        Check(!turnoverOk, nameof(input.Turnover), "Enter Previous Financial Year Turn Over");
        Check(input.Pan.Length == 0, nameof(input.Pan), "Enter PAN");
        Check(input.Pan.Length is > 0 and not 10, nameof(input.Pan), "Invalid PAN");
        Check(lists.Taxpayers.All(t => t.Id != input.TaxpayerId || t.Id == 0), nameof(input.TaxpayerId), "Select Taxpayer Type");
        Check(lists.BusinessTypes.All(b => b.Id != input.BusinessTypeId || b.Id == 0), nameof(input.BusinessTypeId), "Select Business Type");
        // The password is not shown: empty keeps the stored one; a new one needs its confirmation.
        if (!string.IsNullOrEmpty(input.Password) || !string.IsNullOrEmpty(input.ConfirmPassword))
        {
            Check(string.IsNullOrWhiteSpace(input.Password), nameof(input.Password), "Enter Password");
            Check(string.IsNullOrWhiteSpace(input.ConfirmPassword), nameof(input.ConfirmPassword), "Enter Confirm Password");
            Check(input.Password?.Trim() != input.ConfirmPassword?.Trim(), nameof(input.ConfirmPassword), "Confirm Password Doesn't Match With Password");
            Check(input.Password?.Trim().Length > 50, nameof(input.Password), "At most 50 characters.");
            input.Password = input.Password?.Trim();
        }
        Check(input.Email.Length == 0, nameof(input.Email), "Enter Company Email");
        Check(input.Email.Length > 0 && !CompanyFieldRules.IsEmail(input.Email), nameof(input.Email), "Invalid Email");
        Check(input.CountryCode.Length == 0, nameof(input.CountryCode), "Enter Country Code");
        Check(input.Mobile.Length == 0, nameof(input.Mobile), "Enter Mobile No");
        Check(input.Mobile.Length is > 0 and not 10, nameof(input.Mobile), "Invalid Mobile No");
        Check(input.Code.Length > 50, nameof(input.Code), "At most 50 characters.");
        Check(input.Extn.Length > 50 || input.CountryCode.Length > 50, nameof(input.CountryCode), "At most 50 characters.");
        if (errors.Count > 0)
            return Result.Invalid(errors);
        // Remove: the Manishee logo the desktop puts back (btn_removelogo: Properties.Resources.Logo).
        var newLogo = logo ?? (input.RemoveLogo ? ManisheeLogo.Bytes : null);
        await repository.UpdateCompanyAsync(input, turnover, newLogo, clock.GetLocalNow().DateTime, ct);
        return Result.Ok();
    }

    public Task<IReadOnlyList<FinancialYearRow>> FinancialYearsAsync(CancellationToken ct = default) => repository.FinancialYearsAsync(ct);

    public Task<FinancialYearRow?> FinancialYearAsync(int id, CancellationToken ct = default) => repository.FinancialYearAsync(id, ct);

    public async Task<Result<int>> SaveFinancialYearAsync(int id, DateTime start, CancellationToken ct = default)
    {
        if (!CanView(FinancialMasterRight))
            return Result<int>.From(Result.Forbidden("You don't have rights to the Financial Master."));
        if (id > 0 && await repository.FinancialYearAsync(id, ct) is null)
            return Result<int>.From(Result.NotFound("Financial year not found."));
        if (start.Year < 1990 || start.Year > 2200)
            return Result<int>.From(Result.Invalid("Start", "Enter a valid start date."));
        start = start.Date;
        var end = FinancialYearNaming.End(start);
        var name = FinancialYearNaming.Name(start);
        var code = FinancialYearNaming.Code(start);
        var (nameTaken, codeTaken) = await repository.FinancialYearTakenAsync(name, code, id, ct);
        if (nameTaken)
            return Result<int>.From(Result.Invalid("Start", "Duplicate Name Found !!!!!"));
        if (codeTaken)
            return Result<int>.From(Result.Invalid("Start", "Duplicate Code Found !!!!!"));
        var now = clock.GetLocalNow().DateTime;
        if (id == 0)
        {
            var newId = await repository.InsertFinancialYearAsync(name, code, start, end, now, ct);
            return newId > 0 ? Result<int>.Ok(newId) : Result<int>.From(Result.Conflict("Enrty Not Saved"));
        }
        // (Not on the desktop:) vouchers already entered in the year must stay inside it.
        if (await repository.VouchersOutsideAsync(id, start, end, ct) is var outside and > 0)
            return Result<int>.From(Result.Invalid("Start", $"{outside} voucher(s) of this year are dated outside {name}. Change those vouchers first."));
        await repository.UpdateFinancialYearAsync(id, name, code, start, end, now, ct);
        return Result<int>.Ok(id);
    }

    /// <summary>The staging folder SQL Server writes the .bak files to, or null when none can be found.</summary>
    private async Task<string?> StagingDirectoryAsync(CancellationToken ct)
    {
        var configured = backupOptions.Value.Directory.Trim();
        return configured.Length > 0 ? configured : (await repository.ServerBackupDirectoryAsync(ct))?.Trim();
    }

    public async Task<Result<BackupDownload>> BackupAsync(CancellationToken ct = default)
    {
        if (!CanView(BackupRight))
            return Result<BackupDownload>.From(Result.Forbidden("You don't have rights to back up the company."));
        var database = company.DatabaseName;
        if (string.IsNullOrEmpty(database))
            return Result<BackupDownload>.From(Result.Conflict("No company is selected."));
        var dir = await StagingDirectoryAsync(ct);
        if (string.IsNullOrEmpty(dir))
            return Result<BackupDownload>.From(Result.Conflict("Backup not successful: SQL Server has no default backup folder (set Backup:Directory)."));
        var details = await repository.CompanyAsync(ct);
        var name = new string((details?.Input.Name ?? "").Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray());
        if (name.Length == 0)
            name = database;
        // The desktop: <company><d_M_yyyy_Hmm_s>_.bak, and the same with "TFlxy" for the license database. The staged
        // files carry the database name too, so two companies backing up at once don't collide.
        var stamp = clock.GetLocalNow().ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
        var entries = new List<(string Staged, string Entry)> { (Path.Combine(dir, $"{database}_{name}_{stamp}.bak"), $"{name}_{stamp}.bak") };
        var license = backupOptions.Value.LicenseDatabase.Trim();
        if (license.Length > 0)
            entries.Add((Path.Combine(dir, $"{database}_{name}_TFlxy_{stamp}.bak"), $"{name}_TFlxy_{stamp}.bak"));
        var zip = Path.Combine(Path.GetTempPath(), $"manishee-backup-{Guid.NewGuid():N}.zip");
        try
        {
            await repository.BackupAsync(database, entries[0].Staged, ct);
            if (entries.Count > 1)
                await repository.BackupAsync(license, entries[1].Staged, ct);
            // .bak files are already compressed little; Fastest keeps the wait short.
            using (var archive = System.IO.Compression.ZipFile.Open(zip, System.IO.Compression.ZipArchiveMode.Create))
                foreach (var (staged, entry) in entries)
                    System.IO.Compression.ZipFileExtensions.CreateEntryFromFile(archive, staged, entry, System.IO.Compression.CompressionLevel.Fastest);
        }
        catch (Exception e) when (e is Microsoft.Data.SqlClient.SqlException or InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            TryDelete(zip);
            return Result<BackupDownload>.From(Result.Conflict($"Backup not successful: {e.Message}"));
        }
        finally
        {
            foreach (var (staged, _) in entries)
                TryDelete(staged);
        }
        return Result<BackupDownload>.Ok(new BackupDownload(zip, $"{name}_{stamp}.zip"));
    }

    private static void TryDelete(string path)
    {
        try { File.Delete(path); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }
}

/// <summary>The Manishee logo the desktop shows when a company has none (Properties.Resources.Logo).</summary>
public static class ManisheeLogo
{
    public static byte[] Bytes => _bytes ??= Load();
    private static byte[]? _bytes;

    private static byte[] Load()
    {
        using var stream = typeof(ManisheeLogo).Assembly.GetManifestResourceStream("Manishee.Services.Companies.manishee-logo.jpg");
        if (stream is null)
            return [];
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return ms.ToArray();
    }
}
