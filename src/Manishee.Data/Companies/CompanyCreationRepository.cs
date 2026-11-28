using System.Data;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Companies;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Manishee.Data.Companies;

/// <summary>A file inside a .bak (RESTORE FILELISTONLY): its logical name and type (D data, L log).</summary>
public sealed record BackupFileEntry(string LogicalName, string Type);

/// <summary>
/// Company › New Company and Restore on the SQL Server: ICompanyTableCreation.DBCreation / TableCreation / InsertCompany /
/// RestoreBackup, GetNextCompCodeClass and FinanceMasterClass.SaveFinancialYear for a database other than the signed-in one.
/// Every database name passed here is a company name ("Manishee" + 5 digits), checked before it reaches SQL.
/// </summary>
public interface ICompanyCreationRepository
{
    /// <summary>The company databases on the server, in any state (GetFirstCompany.Getmaxcompanycode's list).</summary>
    Task<IReadOnlyList<string>> DatabaseNamesAsync(CancellationToken ct = default);

    /// <summary>The SQL Server's default data folder (SERVERPROPERTY InstanceDefaultDataPath).</summary>
    Task<string?> ServerDataDirectoryAsync(CancellationToken ct = default);

    /// <summary>DBCreation: CREATE DATABASE with the desktop's files (Manishee_data / Manishee_Log) in the folder.</summary>
    Task CreateDatabaseAsync(string database, string directory, CancellationToken ct = default);

    /// <summary>GenerateScript: each statement on its own, as TableCreation runs them; returns the ones that failed.</summary>
    Task<int> RunScriptAsync(string database, IEnumerable<string> statements, CancellationToken ct = default);

    /// <summary>
    /// DBCreation(dbdir, "TFlxy") and ILicensedetails.TableCreation: the license database and its fl_licensedetails, when
    /// missing (the desktop runs both every time and ignores "already exists").
    /// </summary>
    Task EnsureLicenseDatabaseAsync(string licenseDatabase, string directory, CancellationToken ct = default);

    /// <summary>InsertCompany: dbo.InsertCompanydetails with the desktop's New Company values.</summary>
    Task InsertCompanyAsync(string database, string name, string address, int status, byte[] logo, DateTime now, CancellationToken ct = default);

    /// <summary>SaveFinancialYear(name, code, 1, from, to, 1, 1, 1, ...): dbo.InsertFinancialyear; returns the new id.</summary>
    Task<int> InsertFinancialYearAsync(string database, string name, string code, DateTime start, DateTime end, DateTime now, CancellationToken ct = default);

    /// <summary>The company's name in its fl_companydetails, or null when the database has none (not a Manishee company).</summary>
    Task<string?> CompanyNameAsync(string database, CancellationToken ct = default);

    Task<IReadOnlyList<BackupFileEntry>> BackupFilesAsync(string backupPath, CancellationToken ct = default);

    /// <summary>RestoreBackup: RESTORE DATABASE ... WITH MOVE each logical file to its path.</summary>
    Task RestoreAsync(string database, string backupPath, IReadOnlyList<(string LogicalName, string Path)> moves, CancellationToken ct = default);

    /// <summary>Removes a database this screen created (a failed New Company or a refused Restore).</summary>
    Task DropDatabaseAsync(string database, CancellationToken ct = default);
}

public sealed class CompanyCreationRepository(ICompanyConnectionFactory connections, ILogger<CompanyCreationRepository> logger) : ICompanyCreationRepository
{
    private static string Checked(string database) =>
        CompanyDatabaseName.IsValid(database) ? database : throw new ArgumentException($"'{database}' is not a company database name.", nameof(database));

    /// <summary>A literal for a path in DDL (CREATE / RESTORE take no parameters for file names there).</summary>
    private static string Literal(string s) => "N'" + s.Replace("'", "''") + "'";

    public async Task<IReadOnlyList<string>> DatabaseNamesAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenServerConnectionAsync(ct);
        var names = await conn.QueryAsync<string>(new CommandDefinition(
            "SELECT name FROM sys.databases WHERE name LIKE 'Manishee[0-9][0-9][0-9][0-9][0-9]'", cancellationToken: ct));
        return names.Where(CompanyDatabaseName.IsValid).ToList();
    }

    public async Task<string?> ServerDataDirectoryAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenServerConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<string?>(new CommandDefinition(
            "SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS nvarchar(4000))", cancellationToken: ct));
    }

    public async Task CreateDatabaseAsync(string database, string directory, CancellationToken ct = default)
    {
        var db = Checked(database);
        var dir = directory.EndsWith('\\') || directory.EndsWith('/') ? directory : directory + "\\";
        await using var conn = await connections.OpenServerConnectionAsync(ct);
        // DBCreation's statement, its sizes and logical names included.
        await conn.ExecuteAsync(new CommandDefinition(
            $"CREATE DATABASE [{db}] ON PRIMARY ( NAME = Manishee_data, FILENAME = {Literal(dir + db + ".mdf")} , SIZE = 6208KB , MAXSIZE = UNLIMITED, FILEGROWTH = 1024KB ) " +
            $"LOG ON ( NAME = Manishee_Log, FILENAME = {Literal(dir + db + ".ldf")} , SIZE = 44096KB , MAXSIZE = 2048GB , FILEGROWTH = 10%)",
            commandTimeout: 300, cancellationToken: ct));
    }

    public async Task<int> RunScriptAsync(string database, IEnumerable<string> statements, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(Checked(database), ct);
        var failed = 0;
        foreach (var sql in statements)
        {
            if (string.IsNullOrWhiteSpace(sql))
                continue;
            try
            {
                await conn.ExecuteAsync(new CommandDefinition(sql, commandTimeout: 300, cancellationToken: ct));
            }
            catch (SqlException e)
            {
                // TableCreation swallows a failing statement and the script goes on; it is only logged here.
                failed++;
                logger.LogWarning("TableScript statement failed on {Database}: {Error} ({Statement})", database, e.Message, sql.Length > 120 ? sql[..120] + "..." : sql);
            }
        }
        return failed;
    }

    public async Task EnsureLicenseDatabaseAsync(string licenseDatabase, string directory, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(licenseDatabase) || licenseDatabase.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
            throw new ArgumentException($"'{licenseDatabase}' is not a license database name.", nameof(licenseDatabase));
        var dir = directory.EndsWith('\\') || directory.EndsWith('/') ? directory : directory + "\\";
        await using var conn = await connections.OpenServerConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition(
            $"IF DB_ID(@Name) IS NULL CREATE DATABASE [{licenseDatabase}] ON PRIMARY ( NAME = Manishee_data, FILENAME = {Literal(dir + licenseDatabase + ".mdf")} , SIZE = 6208KB , MAXSIZE = UNLIMITED, FILEGROWTH = 1024KB ) " +
            $"LOG ON ( NAME = Manishee_Log, FILENAME = {Literal(dir + licenseDatabase + ".ldf")} , SIZE = 44096KB , MAXSIZE = 2048GB , FILEGROWTH = 10%)",
            new { Name = licenseDatabase }, commandTimeout: 300, cancellationToken: ct));
        // frm_companydetails' license table statement, run in the license database (LicensedetailsClass.Localconnections).
        await conn.ChangeDatabaseAsync(licenseDatabase, ct);
        await conn.ExecuteAsync(new CommandDefinition(
            "IF OBJECT_ID(N'dbo.fl_licensedetails', N'U') IS NULL CREATE TABLE [dbo].[fl_licensedetails]([flicenseid] [nvarchar](100) NOT NULL,[flicensename] [nvarchar](100) NOT NULL,[fdealer] [nvarchar](100) NOT NULL,[flicensepassword] [varbinary](max) NOT NULL,[fsystemid] [varbinary](max) NOT NULL,[fproductname] [nvarchar](100) NOT NULL,[fversion] [nvarchar](100) NOT NULL,[fusers] [varbinary](max) NOT NULL,[fmodules] [varbinary](max) NOT NULL,[fcautiondt] [varbinary](max) NOT NULL,[fsubscriptiondt] [varbinary](max) NOT NULL) ON [PRIMARY]",
            cancellationToken: ct));
    }

    public async Task InsertCompanyAsync(string database, string name, string address, int status, byte[] logo, DateTime now, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(Checked(database), ct);
        var p = new DynamicParameters();
        p.Add("@fmasid", 1); p.Add("@fseqid", 1); p.Add("@fname", name); p.Add("@fcode", "1"); p.Add("@fgrpid", 0);
        p.Add("@fcompanyaddress", address); p.Add("@ffyear", 0); p.Add("@fcity", 0); p.Add("@fpin", ""); p.Add("@fstate", 0);
        p.Add("@fcountry", 0); p.Add("@fgstin", ""); p.Add("@fgstindate", now.Date, DbType.Date); p.Add("@fTurnover", 0d); p.Add("@fpan", "");
        p.Add("@ftaxpayertype", 0); p.Add("@fbusinesstype", 0); p.Add("@fpassword", ""); p.Add("@fcnfrmpass", ""); p.Add("@femail", "");
        p.Add("@fextn", ""); p.Add("@fphone", ""); p.Add("@fcountrycode", ""); p.Add("@fmobile", ""); p.Add("@fwebsite", "");
        p.Add("@fuser", 0); p.Add("@fstatus", status);
        p.Add("@fcreationdt", now.Date, DbType.Date); p.Add("@fcreationtime", now, DbType.DateTime);
        p.Add("@flasteditdt", now.Date, DbType.Date); p.Add("@flastedittime", now, DbType.DateTime);
        p.Add("@flogo", logo, DbType.Binary);
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertCompanydetails", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<int> InsertFinancialYearAsync(string database, string name, string code, DateTime start, DateTime end, DateTime now, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(Checked(database), ct);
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

    public async Task<string?> CompanyNameAsync(string database, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(Checked(database), ct);
        try
        {
            return (await conn.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
                "SELECT TOP (1) fname FROM fl_companydetails ORDER BY fmasterid", cancellationToken: ct)))?.Trim();
        }
        catch (SqlException)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<BackupFileEntry>> BackupFilesAsync(string backupPath, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenServerConnectionAsync(ct);
        await using var cmd = (SqlCommand)conn.CreateCommand();
        cmd.CommandText = "RESTORE FILELISTONLY FROM DISK = @Path";
        cmd.Parameters.AddWithValue("@Path", backupPath);
        cmd.CommandTimeout = 300;
        var files = new List<BackupFileEntry>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            files.Add(new BackupFileEntry(reader.GetString(reader.GetOrdinal("LogicalName")), reader.GetString(reader.GetOrdinal("Type"))));
        return files;
    }

    public async Task RestoreAsync(string database, string backupPath, IReadOnlyList<(string LogicalName, string Path)> moves, CancellationToken ct = default)
    {
        var db = Checked(database);
        var with = string.Join(", ", moves.Select(m => $"MOVE {Literal(m.LogicalName)} TO {Literal(m.Path)}"));
        await using var conn = await connections.OpenServerConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition($"RESTORE DATABASE [{db}] FROM DISK = @Path WITH {with}",
            new { Path = backupPath }, commandTimeout: 3600, cancellationToken: ct));
    }

    public async Task DropDatabaseAsync(string database, CancellationToken ct = default)
    {
        var db = Checked(database);
        SqlConnection.ClearAllPools();
        await using var conn = await connections.OpenServerConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition(
            $"IF DB_ID(@Name) IS NOT NULL BEGIN ALTER DATABASE [{db}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{db}]; END",
            new { Name = db }, commandTimeout: 300, cancellationToken: ct));
    }
}
