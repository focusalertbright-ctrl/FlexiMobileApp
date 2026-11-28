using System.Globalization;
using System.IO.Compression;
using System.Xml.Linq;
using Manishee.Data.Companies;
using Manishee.Domain.Common;
using Manishee.Domain.Companies;
using Manishee.Services.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Manishee.Services.Companies;

/// <summary>Configuration section "NewCompany".</summary>
public sealed class CompanyCreationOptions
{
    /// <summary>
    /// The desktop's TableScript.xml (InstallDirectory + "TableScript.xml"): the company's tables, procedures and first
    /// rows. The web server reads it. Empty: New Company cannot run.
    /// </summary>
    public string TableScript { get; set; } = "";

    /// <summary>
    /// The desktop's Report.xml (InstallDirectory + "Report.xml"): the print designs (fl_printsettings), one SQL statement
    /// per XML comment (chkxmlreport). Empty: the new company gets no print designs.
    /// </summary>
    public string ReportScript { get; set; } = "";

    /// <summary>
    /// Folder for the new databases' .mdf / .ldf files (the desktop's DatabaseDirectory). SQL Server writes them, so it
    /// must reach it. Empty: the SQL Server's default data folder.
    /// </summary>
    public string DatabaseDirectory { get; set; } = "";
}

/// <summary>New Company's form: the next database name and the financial year start (frm_companydetails_Load, compflg 1).</summary>
public sealed record NewCompanyForm(string? Database, DateTime Start);

public sealed class NewCompanyInput
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public DateTime Start { get; set; }
}

public interface ICompanyCreationService
{
    bool CanCreate { get; }
    bool CanRestore { get; }
    Task<NewCompanyForm> NewCompanyFormAsync(CancellationToken ct = default);

    /// <summary>
    /// frm_companydetails.btn_save_Click (compflg 1), in its order: CREATE DATABASE (and the TFlxy license database),
    /// TableScript.xml, the license table, the company row, Report.xml's print designs, the financial year. The company
    /// is then completed at its first login (Edit Company), as on the desktop.
    /// </summary>
    Task<Result<CompanyInfo>> CreateAsync(NewCompanyInput input, CancellationToken ct = default);

    /// <summary>
    /// frm_restore.btn_restore_Click: the uploaded backup (a .bak, or the .zip Company › Backup downloads) restored as the
    /// next company database. A company whose name already exists is not restored.
    /// </summary>
    Task<Result<CompanyInfo>> RestoreAsync(Stream upload, string fileName, CancellationToken ct = default);
}

public sealed class CompanyCreationService(ICompanyCreationRepository repository, ICompanyAdminRepository admin, ICompanyCatalog catalog,
    ICurrentUser user, IOptions<CompanyCreationOptions> options, IOptions<BackupOptions> backupOptions, TimeProvider clock,
    ILogger<CompanyCreationService> logger) : ICompanyCreationService
{
    public const string NewCompanyRight = "New Company", RestoreRight = "Restore";

    /// <summary>One creation or restore at a time: both take the next database name.</summary>
    private static readonly SemaphoreSlim Gate = new(1, 1);

    public bool CanCreate => user.HasRight(NewCompanyRight, "view");
    public bool CanRestore => user.HasRight(RestoreRight, "view");

    public async Task<NewCompanyForm> NewCompanyFormAsync(CancellationToken ct = default) =>
        new(NextDatabase(await repository.DatabaseNamesAsync(ct)), FinancialYearNaming.DefaultStart(clock.GetLocalNow().DateTime));

    /// <summary>
    /// GetNextCompCodeClass.GetNextCode: Manishee00001 when there is no company, else the highest number plus one, kept to
    /// five digits. Null when the numbers are used up.
    /// </summary>
    private static string? NextDatabase(IReadOnlyList<string> existing)
    {
        var max = existing.Select(n => int.Parse(n.AsSpan("Manishee".Length), CultureInfo.InvariantCulture)).DefaultIfEmpty(0).Max();
        return max >= 99999 ? null : "Manishee" + (max + 1).ToString("D5", CultureInfo.InvariantCulture);
    }

    private async Task<string?> DataDirectoryAsync(CancellationToken ct)
    {
        var configured = options.Value.DatabaseDirectory.Trim();
        return configured.Length > 0 ? configured : (await repository.ServerDataDirectoryAsync(ct))?.Trim();
    }

    /// <summary>GetFirstCompany.CheckDuplicateCompanyName: the name of another company, ignoring case.</summary>
    private async Task<bool> NameTakenAsync(string name, string? except, CancellationToken ct) =>
        (await catalog.ListAsync(ct)).Any(c => c.DatabaseName != except && string.Equals(c.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));

    public async Task<Result<CompanyInfo>> CreateAsync(NewCompanyInput input, CancellationToken ct = default)
    {
        if (!CanCreate)
            return Result<CompanyInfo>.From(Result.Forbidden("You don't have rights to create a company."));
        var name = input.Name?.Trim() ?? "";
        var address = input.Address?.Trim() ?? "";
        // btn_save_Click's checks, in its order.
        if (name.Length > 0 && await NameTakenAsync(name, null, ct))
            return Result<CompanyInfo>.From(Result.Invalid(nameof(input.Name), "Duplicate Company Found"));
        if (name.Length == 0)
            return Result<CompanyInfo>.From(Result.Invalid(nameof(input.Name), "Enter Company Name"));
        if (address.Length == 0)
            return Result<CompanyInfo>.From(Result.Invalid(nameof(input.Address), "Enter Address"));
        if (input.Start.Year is < 1990 or > 2200)
            return Result<CompanyInfo>.From(Result.Invalid(nameof(input.Start), "Enter a valid start date."));

        // GenerateScript reads every <item> of TableScript.xml (entities decoded) and runs them in order; chkxmlreport
        // runs every comment of Report.xml. Both are read before anything is created.
        var scriptPath = options.Value.TableScript.Trim();
        var reportPath = options.Value.ReportScript.Trim();
        List<string> statements;
        List<string> reports = [];
        try
        {
            if (scriptPath.Length == 0)
                return Result<CompanyInfo>.From(Result.Conflict("Script Not Run: set NewCompany:TableScript to the desktop's TableScript.xml."));
            statements = XDocument.Load(scriptPath).Descendants("item").Select(e => e.Value).ToList();
            if (reportPath.Length > 0)
                reports = XDocument.Load(reportPath).DescendantNodes().OfType<XComment>().Select(c => c.Value).ToList();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Xml.XmlException)
        {
            return Result<CompanyInfo>.From(Result.Conflict($"Script Not Run: {e.Message}"));
        }
        if (statements.Count == 0)
            return Result<CompanyInfo>.From(Result.Conflict("Script Not Run: TableScript.xml has no statements."));
        var dir = await DataDirectoryAsync(ct);
        if (string.IsNullOrEmpty(dir))
            return Result<CompanyInfo>.From(Result.Conflict("Unable to Create Company: SQL Server has no default data folder (set NewCompany:DatabaseDirectory)."));

        await Gate.WaitAsync(ct);
        string? database = null;
        try
        {
            database = NextDatabase(await repository.DatabaseNamesAsync(ct));
            if (database is null)
                return Result<CompanyInfo>.From(Result.Conflict("Database Name Cannot be Empty"));
            try
            {
                await repository.CreateDatabaseAsync(database, dir, ct);
            }
            catch (Microsoft.Data.SqlClient.SqlException e)
            {
                database = null;  // not created: nothing to remove
                return Result<CompanyInfo>.From(Result.Conflict($"Unable to Create Company: {e.Message}"));
            }
            var license = backupOptions.Value.LicenseDatabase.Trim();
            var now = clock.GetLocalNow().DateTime;
            var failed = await repository.RunScriptAsync(database, statements, ct);
            if (failed > 0)
                logger.LogWarning("New Company {Database}: {Failed} of {Count} TableScript statements failed", database, failed, statements.Count);
            // DBCreation(dbdir, "TFlxy") and the license table: made when missing.
            if (license.Length > 0)
                await repository.EnsureLicenseDatabaseAsync(license, dir, ct);
            // InsertCompany: active (chk_active is checked), with the Manishee logo the form shows.
            await repository.InsertCompanyAsync(database, name, address, 1, ManisheeLogo.Bytes, now, ct);
            if (reports.Count > 0 && await repository.RunScriptAsync(database, reports, ct) is var reportFailed and > 0)
                logger.LogWarning("New Company {Database}: {Failed} of {Count} Report.xml statements failed", database, reportFailed, reports.Count);
            var start = input.Start.Date;
            var year = await repository.InsertFinancialYearAsync(database, FinancialYearNaming.Name(start), FinancialYearNaming.Code(start),
                start, FinancialYearNaming.End(start), now, ct);
            if (year <= 0 || await repository.CompanyNameAsync(database, ct) is null)
                throw new InvalidOperationException("the company or its financial year was not saved");
            var created = new CompanyInfo(database, name);
            database = null;  // keep it
            return Result<CompanyInfo>.Ok(created);
        }
        catch (Exception e) when (e is Microsoft.Data.SqlClient.SqlException or InvalidOperationException)
        {
            return Result<CompanyInfo>.From(Result.Conflict($"Unable to Create Company: {e.Message}"));
        }
        finally
        {
            // (Not on the desktop:) a half-made company is removed, so it is not offered at login and the name is free again.
            if (database is not null)
                await TryDropAsync(database);
            Gate.Release();
        }
    }

    public async Task<Result<CompanyInfo>> RestoreAsync(Stream upload, string fileName, CancellationToken ct = default)
    {
        if (!CanRestore)
            return Result<CompanyInfo>.From(Result.Forbidden("You don't have rights to restore a company."));
        var extension = Path.GetExtension(fileName ?? "").ToLowerInvariant();
        if (extension is not (".bak" or ".zip"))
            return Result<CompanyInfo>.From(Result.Invalid("Backup", "Select a backup file (.bak, or the .zip Backup downloads)."));
        var staging = backupOptions.Value.Directory.Trim();
        if (staging.Length == 0)
            staging = (await admin.ServerBackupDirectoryAsync(ct))?.Trim() ?? "";
        var dir = await DataDirectoryAsync(ct);
        if (staging.Length == 0 || string.IsNullOrEmpty(dir))
            return Result<CompanyInfo>.From(Result.Conflict("Restored Failed: SQL Server has no default backup / data folder (set Backup:Directory and NewCompany:DatabaseDirectory)."));

        // The upload is put where SQL Server can read it (the backup folder) and removed afterwards.
        var bak = Path.Combine(staging, $"restore-{Guid.NewGuid():N}.bak");
        string? database = null;
        await Gate.WaitAsync(ct);
        try
        {
            try
            {
                if (extension == ".zip")
                {
                    using var zip = new ZipArchive(upload, ZipArchiveMode.Read, leaveOpen: true);
                    // Backup's zip: the company .bak and the license database's (…_TFlxy_….bak), which is not a company.
                    var entry = zip.Entries.FirstOrDefault(e => e.FullName.EndsWith(".bak", StringComparison.OrdinalIgnoreCase)
                        && !e.Name.Contains("_TFlxy_", StringComparison.OrdinalIgnoreCase));
                    if (entry is null)
                        return Result<CompanyInfo>.From(Result.Invalid("Backup", "Invalid File Name: the zip holds no company backup (.bak)."));
                    await using var source = entry.Open();
                    await using var target = File.Create(bak);
                    await source.CopyToAsync(target, ct);
                }
                else
                {
                    await using var target = File.Create(bak);
                    await upload.CopyToAsync(target, ct);
                }
            }
            catch (InvalidDataException)
            {
                return Result<CompanyInfo>.From(Result.Invalid("Backup", "Invalid File Name: the file is not a zip."));
            }

            var files = await repository.BackupFilesAsync(bak, ct);
            database = NextDatabase(await repository.DatabaseNamesAsync(ct));
            if (database is null)
                return Result<CompanyInfo>.From(Result.Conflict("Next Database cannot be empty"));
            // frm_restore_Load: <DatabaseDirectory><db>.mdf and <db>_lg.ldf. The desktop moves 'Manishee_data' / 'Manishee_log';
            // the backup's own logical names are used here, so a backup with other names restores too.
            var dataDir = dir.EndsWith('\\') || dir.EndsWith('/') ? dir : dir + "\\";
            var moves = new List<(string, string)>();
            int data = 0, log = 0;
            foreach (var f in files)
            {
                var suffix = f.Type == "L" ? (log++ == 0 ? "_lg.ldf" : $"_lg{log}.ldf") : (data++ == 0 ? ".mdf" : $"_{data}.ndf");
                moves.Add((f.LogicalName, dataDir + database + suffix));
            }
            // The name was free, so whatever a failed restore leaves under it (a database stuck restoring) is removed.
            await repository.RestoreAsync(database, bak, moves, ct);

            var name = await repository.CompanyNameAsync(database, ct);
            if (string.IsNullOrEmpty(name))
                return Result<CompanyInfo>.From(Result.Invalid("Backup", "Restored Failed: the backup is not a Manishee company."));
            if (await NameTakenAsync(name, database, ct))
                return Result<CompanyInfo>.From(Result.Invalid("Backup", $" {name} Company Aleady Exists cannot be restored"));
            var restored = new CompanyInfo(database, name);
            database = null;  // keep it
            return Result<CompanyInfo>.Ok(restored);
        }
        catch (Exception e) when (e is Microsoft.Data.SqlClient.SqlException or IOException or UnauthorizedAccessException)
        {
            return Result<CompanyInfo>.From(Result.Conflict($"Restored Failed: {e.Message}"));
        }
        finally
        {
            if (database is not null)
                await TryDropAsync(database);
            try { File.Delete(bak); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            Gate.Release();
        }
    }

    private async Task TryDropAsync(string database)
    {
        try { await repository.DropDatabaseAsync(database); }
        catch (Exception e) when (e is Microsoft.Data.SqlClient.SqlException or InvalidOperationException)
        {
            logger.LogWarning(e, "Could not remove the unfinished company database {Database}", database);
        }
    }
}
