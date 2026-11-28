namespace Manishee.Data.Connections;

public sealed class ManisheeDbOptions
{
    /// <summary>
    /// Server-level connection string WITHOUT Initial Catalog (replaces the
    /// HKCU\SOFTWARE\TManishee registry Server/Uname/pass). The company database is
    /// applied per request. Supply via user-secrets or environment variables.
    /// </summary>
    public string ServerConnectionString { get; set; } = "";
}
