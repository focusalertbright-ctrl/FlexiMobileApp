# Connection Logic Map - WinForms → ASP.NET Core

## How the WinForms app connects today

| Piece | Where | Behaviour |
|---|---|---|
| Server + credentials | `GetRegistryValues.cs` → `HKCU\SOFTWARE\TManishee` (`ServerType`, `Server`, `Uname`, `pass`) | Written by `frm_connectionsettings.cs`; password stored in plain text in the registry |
| Company databases | One SQL database per company, named `ManisheeNNNNN` (e.g. `Manishee00001`, `Manishee00002`). All share the same schema (137 tables / 166 procs / 50 views) | Company display name = `fl_companydetails.fname` inside each DB. There is **no** separate master/catalog DB |
| Company selection | `frm_login.cs:164` takes `cmb_compcode.Text` as the DB name; `:383` builds `Data Source={server};Initial Catalog={db};User Id=..;Password=..` | |
| Global "current company" | `AppConfigUpdateDB.updateConfigFileDB` (`AppConfigUpdateDB.cs:49-53`) **rewrites `App.config` on disk** (`companycon`) and refreshes the section | Process-wide mutable state |
| Getting a connection | `Connection.Getcompanyconnection()` (`Connection.cs:106`) - new `SqlConnection(companycon)`, opened, returned; caller must close | On failure shows `MessageBox` and returns an **unopened** connection, so the caller fails later |
| `con` (system) connection | `Connection.Getconnection()` - `App.config` `con`, blank by default | Used by setup/patch screens |
| Ad-hoc connections | `Getinvidualconnection(connstr)`, plus ~20 places that new up `SqlConnection("Data Source=.;Initial Catalog=" + db + ...)` directly (`Ipatch.cs`, `Igstconfiguration.cs`, `GetFirstCompany.cs`, `ILicensedetails.cs`, ...) | Several hard-code `Data Source=.` |
| Hard-coded secrets | `DbHelper.cs:20` (`sa` / password), commented strings in `frm_patch.cs:140`, `frm_companydetails.cs:310` (public IP), designer settings in `App.config` | Must be rotated; never ported |

### Why it cannot be reused on the web

`companycon` is a single process-wide value. On a web server every request shares the process, so user A selecting company 2 would redirect user B's queries to company 2. The connection must be resolved **per request** from the authenticated user's own selection.

## Target design (`Manishee.Data`)

```
Request ──► cookie auth (claim "company" = Manishee00002)
              │
              ▼
ICurrentCompany  (Manishee.Web: reads claim from HttpContext)
              │  database name
              ▼
ICompanyConnectionFactory.CreateOpenConnectionAsync()
   • validates name against ^Manishee\d{5}$  (no injection through DB name)
   • SqlConnectionStringBuilder(base "ManisheeServer" conn string) { InitialCatalog = db }
              │
              ▼
Repositories (Dapper) ── await using var conn = ...;  one short-lived connection per operation
```

| WinForms | Web replacement |
|---|---|
| Registry `Server/Uname/pass` | `ConnectionStrings:ManisheeServer` (no `Initial Catalog`) from user-secrets / environment variables. Dev default: `Server=.;Integrated Security=True;TrustServerCertificate=True` |
| `cmb_compcode` + `sys.databases` | `ICompanyCatalog.ListAsync()` - enumerates `sys.databases` matching `Manishee[0-9]%`, reads `fl_companydetails.fname` from each |
| `App.config` rewrite | Company stored as a claim in the auth cookie; no shared mutable state |
| `Getcompanyconnection()` | `ICompanyConnectionFactory` (scoped) |
| `Getconnection()` (`con`) | `ICompanyConnectionFactory.CreateServerConnectionAsync()` (connects to `master`, used only by the catalog) |
| `MessageBox` on failure | Exceptions propagate → logged → MVC error page / `ModelState` |
| Rights string `lbl_rights` (`"Bank Master,add;..."`), user `1` = admin | `IPermissionService.HasRight(module, action)`. **PoC:** dev stub grants all rights; real user/role tables in Phase 2 |
