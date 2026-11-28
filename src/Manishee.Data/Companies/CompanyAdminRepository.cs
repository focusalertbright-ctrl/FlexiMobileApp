using System.Data;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Companies;
using Microsoft.Data.SqlClient;

namespace Manishee.Data.Companies;

/// <summary>
/// Company menu: Edit Company (ICompanyTableCreation.GetCompanyFields / UpdateCompanyDetails), Financial Master
/// (ISaveFinancialYear) and Backup (ICompanyTableCreation.BackupDatabase).
/// </summary>
public interface ICompanyAdminRepository
{
    Task<CompanyDetails?> CompanyAsync(CancellationToken ct = default);

    /// <summary>
    /// UpdateCompanydetails, keeping what the form does not change (the stored password when none is typed, the logo
    /// unless a new one is given or it is removed). A new password also becomes the Administrator's (fl_user 1).
    /// </summary>
    Task UpdateCompanyAsync(CompanyEditInput input, double turnover, byte[]? logo, DateTime now, CancellationToken ct = default);

    /// <summary>GetAccountingDateUsingID: a financial year's start and end.</summary>
    Task<(DateTime Start, DateTime End)?> FinancialYearDatesAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<FinancialYearRow>> FinancialYearsAsync(CancellationToken ct = default);
    Task<FinancialYearRow?> FinancialYearAsync(int id, CancellationToken ct = default);

    /// <summary>FinacialyearExists / FinacialyearExistsCode: another year has this name / code.</summary>
    Task<(bool Name, bool Code)> FinancialYearTakenAsync(string name, string code, int id, CancellationToken ct = default);

    /// <summary>InsertFinancialyear; the new year's id.</summary>
    Task<int> InsertFinancialYearAsync(string name, string code, DateTime start, DateTime end, DateTime now, CancellationToken ct = default);

    /// <summary>UpdateFinacialyear (fname, fcode, fstdate, fenddt, last edit).</summary>
    Task UpdateFinancialYearAsync(int id, string name, string code, DateTime start, DateTime end, DateTime now, CancellationToken ct = default);

    /// <summary>Vouchers of the year dated outside [start, end] (a date change would orphan them).</summary>
    Task<int> VouchersOutsideAsync(int id, DateTime start, DateTime end, CancellationToken ct = default);

    /// <summary>The SQL Server's default backup folder (SERVERPROPERTY InstanceDefaultBackupPath), where backups are staged.</summary>
    Task<string?> ServerBackupDirectoryAsync(CancellationToken ct = default);

    /// <summary>BACKUP DATABASE to a .bak file on the SQL Server.</summary>
    Task BackupAsync(string database, string path, CancellationToken ct = default);
}

public sealed class CompanyAdminRepository(ICompanyConnectionFactory connections) : ICompanyAdminRepository
{
    public async Task<CompanyDetails?> CompanyAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var row = await conn.QuerySingleOrDefaultAsync<CompanyRow>(new CommandDefinition("""
            SELECT fname AS Name, fcode AS Code, fcompanyaddress AS Address, ffyear AS FinanceTagId, fcity AS CityId, fpin AS Pin, fstate AS StateId,
                   fcountry AS CountryId, fgstin AS Gstin, fgstindate AS GstDate, fTurnover AS Turnover, fpan AS Pan, ftaxpayertype AS TaxpayerId,
                   fbusinesstype AS BusinessTypeId, femail AS Email, fextn AS Extn, fphone AS Phone, fcountrycode AS CountryCode, fmobile AS Mobile,
                   fwebsite AS Website, fstatus AS Status, CAST(CASE WHEN DATALENGTH(flogo) > 0 THEN 1 ELSE 0 END AS bit) AS HasLogo
            FROM fl_companydetails WHERE fmasterid = 1
            """, cancellationToken: ct));
        if (row is null)
            return null;
        static string T(string? s) => s?.Trim() ?? "";
        return new CompanyDetails(new CompanyEditInput
        {
            Name = T(row.Name), Code = T(row.Code), Address = T(row.Address), FinanceTagId = row.FinanceTagId, CityId = row.CityId, Pin = T(row.Pin),
            StateId = row.StateId, CountryId = row.CountryId, Gstin = T(row.Gstin), GstDate = row.GstDate ?? DateTime.Today,
            Turnover = row.Turnover.ToString(System.Globalization.CultureInfo.InvariantCulture), Pan = T(row.Pan), TaxpayerId = row.TaxpayerId,
            BusinessTypeId = row.BusinessTypeId, Email = T(row.Email), Extn = T(row.Extn), Phone = T(row.Phone), CountryCode = T(row.CountryCode),
            Mobile = T(row.Mobile), Website = T(row.Website), Active = row.Status == 1
        }, row.HasLogo);
    }

    public async Task UpdateCompanyAsync(CompanyEditInput input, double turnover, byte[]? logo, DateTime now, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var stored = await conn.QuerySingleAsync<(string? Password, string? Confirm, byte[]? Logo, int User)>(new CommandDefinition(
            "SELECT fpassword, fcnfrmpass, CAST(flogo AS varbinary(max)), ISNULL(fuser, 0) FROM fl_companydetails WHERE fmasterid = 1", transaction: tx, cancellationToken: ct));
        var newPassword = !string.IsNullOrEmpty(input.Password);
        var p = new DynamicParameters();
        p.Add("@fmasterid", 1); p.Add("@fseqid", 1);
        p.Add("@fname", input.Name ?? ""); p.Add("@fcode", input.Code ?? ""); p.Add("@fgrpid", 0);
        p.Add("@fcompanyaddress", input.Address ?? ""); p.Add("@ffyear", input.FinanceTagId);
        p.Add("@fcity", input.CityId); p.Add("@fpin", input.Pin ?? ""); p.Add("@fstate", input.StateId); p.Add("@fcountry", input.CountryId);
        p.Add("@fgstin", input.Gstin ?? ""); p.Add("@fgstindate", input.GstDate.Date, DbType.Date); p.Add("@fTurnover", turnover);
        p.Add("@fpan", input.Pan ?? ""); p.Add("@ftaxpayertype", input.TaxpayerId); p.Add("@fbusinesstype", input.BusinessTypeId);
        p.Add("@fpassword", newPassword ? input.Password : stored.Password ?? "", DbType.AnsiString, size: 50);
        p.Add("@fcnfrmpass", newPassword ? input.Password : stored.Confirm ?? "", DbType.AnsiString, size: 50);
        p.Add("@femail", input.Email ?? "", DbType.AnsiString); p.Add("@fextn", input.Extn ?? "", DbType.AnsiString, size: 50);
        p.Add("@fphone", input.Phone ?? ""); p.Add("@fcountrycode", input.CountryCode ?? "", DbType.AnsiString, size: 50);
        p.Add("@fmobile", input.Mobile ?? ""); p.Add("@fwebsite", input.Website ?? "");
        p.Add("@fuser", stored.User); p.Add("@fstatus", input.Active ? 1 : 0);
        p.Add("@flasteditdt", now.Date, DbType.Date); p.Add("@flastedittime", now, DbType.DateTime);
        p.Add("@flogo", logo ?? stored.Logo ?? [], DbType.Binary);
        p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.UpdateCompanydetails", p, tx, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        // btn_save_Click: "update fl_user set pass=..., confirm_password=... where fmasterid=1" (the Administrator).
        if (newPassword)
            await conn.ExecuteAsync(new CommandDefinition("UPDATE fl_user SET pass = @P, confirm_password = @P WHERE fmasterid = 1",
                new { P = new DbString { Value = input.Password, IsAnsi = true, Length = 70 } }, tx, cancellationToken: ct));
        await tx.CommitAsync(ct);
    }

    public async Task<(DateTime Start, DateTime End)?> FinancialYearDatesAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var row = await conn.QuerySingleOrDefaultAsync<(DateTime Start, DateTime End)?>(new CommandDefinition(
            "SELECT fstdate, fenddt FROM fl_finacialyear WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
        return row;
    }

    private const string YearColumns = """
        fmasterid AS Id, LTRIM(RTRIM(ISNULL(fname, ''))) AS Name, LTRIM(RTRIM(ISNULL(fcode, ''))) AS Code, fstdate AS Start, fenddt AS [End],
        CAST(CASE WHEN fstatus = 1 THEN 1 ELSE 0 END AS bit) AS Active, fcreationtime AS CreatedOn, flastedittime AS LastEditedOn
        """;

    public async Task<IReadOnlyList<FinancialYearRow>> FinancialYearsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // flview_financemaster order by FinancialYear desc
        return (await conn.QueryAsync<FinancialYearRow>(new CommandDefinition(
            $"SELECT {YearColumns} FROM fl_finacialyear WHERE fmasterid <> 0 ORDER BY fcode DESC, fstdate DESC", cancellationToken: ct))).AsList();
    }

    public async Task<FinancialYearRow?> FinancialYearAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<FinancialYearRow>(new CommandDefinition(
            $"SELECT {YearColumns} FROM fl_finacialyear WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    public async Task<(bool Name, bool Code)> FinancialYearTakenAsync(string name, string code, int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleAsync<(bool, bool)>(new CommandDefinition("""
            SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM fl_finacialyear WHERE fname = @Name AND fmasterid <> @Id) THEN 1 ELSE 0 END AS bit),
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM fl_finacialyear WHERE fcode = @Code AND fmasterid <> @Id) THEN 1 ELSE 0 END AS bit)
            """, new { Name = name, Code = code, Id = id }, cancellationToken: ct));
    }

    public async Task<int> InsertFinancialYearAsync(string name, string code, DateTime start, DateTime end, DateTime now, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var p = new DynamicParameters();
        p.Add("@fmasid", 1); p.Add("@fseqid", 1); p.Add("@fname", name); p.Add("@fcode", code); p.Add("@fgrpid", 1);
        p.Add("@fstdate", start.Date, DbType.Date); p.Add("@fenddt", end.Date, DbType.Date);
        p.Add("@fopenended", 1); p.Add("@fuser", 1); p.Add("@fstatus", 1);
        p.Add("@fcreationdt", now.Date, DbType.Date); p.Add("@fcreationtime", now, DbType.DateTime);
        p.Add("@flasteditdt", now.Date, DbType.Date); p.Add("@flastedittime", now, DbType.DateTime);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertFinancialyear", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }

    public async Task UpdateFinancialYearAsync(int id, string name, string code, DateTime start, DateTime end, DateTime now, CancellationToken ct = default)
    {
        // The desktop calls dbo.UpdateFinacialyear, which not every company database has: the same update, directly.
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE fl_finacialyear SET fname = @Name, fcode = @Code, fstdate = @Start, fenddt = @End, flasteditdt = @Day, flastedittime = @Now
            WHERE fmasterid = @Id AND fmasterid <> 0
            """, new { Id = id, Name = name, Code = code, Start = start.Date, End = end.Date, Day = now.Date, Now = now }, cancellationToken: ct));
    }

    public async Task<int> VouchersOutsideAsync(int id, DateTime start, DateTime end, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        // Opening stock / balance are dated the day before the year starts.
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
            SELECT COUNT(DISTINCT fhid) FROM fl_data
            WHERE ffinid = @Id AND fsuspendflg <> 2 AND (fdate > @End OR (fdate < @Start AND NOT (fvchindex IN (201, 4201) AND fdate = DATEADD(day, -1, @Start))))
            """, new { Id = id, Start = start.Date, End = end.Date }, cancellationToken: ct));
    }

    public async Task<string?> ServerBackupDirectoryAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenServerConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<string?>(new CommandDefinition(
            "SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(4000))", cancellationToken: ct));
    }

    public async Task BackupAsync(string database, string path, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenServerConnectionAsync(ct);
        // Names cannot be parameters in BACKUP: the database is bracket-quoted; the path is a parameter.
        await conn.ExecuteAsync(new CommandDefinition($"BACKUP DATABASE {new SqlCommandBuilder().QuoteIdentifier(database)} TO DISK = @Path",
            new { Path = path }, commandTimeout: 600, cancellationToken: ct));
    }

    private sealed class CompanyRow
    {
        public string? Name { get; init; }
        public string? Code { get; init; }
        public string? Address { get; init; }
        public int FinanceTagId { get; init; }
        public int CityId { get; init; }
        public string? Pin { get; init; }
        public int StateId { get; init; }
        public int CountryId { get; init; }
        public string? Gstin { get; init; }
        public DateTime? GstDate { get; init; }
        public double Turnover { get; init; }
        public string? Pan { get; init; }
        public int TaxpayerId { get; init; }
        public int BusinessTypeId { get; init; }
        public string? Email { get; init; }
        public string? Extn { get; init; }
        public string? Phone { get; init; }
        public string? CountryCode { get; init; }
        public string? Mobile { get; init; }
        public string? Website { get; init; }
        public int Status { get; init; }
        public bool HasLogo { get; init; }
    }
}
