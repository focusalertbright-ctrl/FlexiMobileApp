using Manishee.Data.Companies;
using Manishee.Data.Connections;
using System.Threading.RateLimiting;
using Manishee.Data.Common;
using Manishee.Data.Masters;
using Manishee.Data.Security;
using Manishee.Data.TreeMasters;
using Manishee.Services.TreeMasters;
using Manishee.Services.Masters;
using Manishee.Services.Security;
using Manishee.Web.Controllers;
using Manishee.Web.Infrastructure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // Anti-forgery on every unsafe request (POST create/edit/delete).
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    // A sign-in that only completes a new company's setup sees Edit Company alone.
    options.Filters.Add(new Manishee.Web.Infrastructure.CompanySetupFilter());
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.EventsType = typeof(ManisheeCookieEvents);
    });
builder.Services.AddScoped<ManisheeCookieEvents>();
builder.Services.AddAuthorization(options =>
{
    // Every page requires sign-in unless marked [AllowAnonymous].
    options.FallbackPolicy = options.DefaultPolicy;
});

// Per-IP cap on login POSTs, on top of the per-user lockout in LoginService.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy(AccountController.LoginRateLimitPolicy, http =>
        RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ILoginThrottle, MemoryLoginThrottle>();

// Data
builder.Services.Configure<ManisheeDbOptions>(o =>
    o.ServerConnectionString = builder.Configuration.GetConnectionString("ManisheeServer") ?? "");
builder.Services.AddScoped<ICompanyContext, HttpCompanyContext>();
builder.Services.AddScoped<ICompanyConnectionFactory, SqlCompanyConnectionFactory>();
builder.Services.AddScoped<ICompanyCatalog, CompanyCatalog>();
builder.Services.AddScoped<IBankMasterRepository, BankMasterRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<IPaymentTermRepository, PaymentTermRepository>();
builder.Services.AddScoped<IUnitRepository, UnitRepository>();
builder.Services.AddScoped<IAreaRepository, AreaRepository>();
builder.Services.AddScoped<ICurrencyRepository, CurrencyRepository>();
builder.Services.AddScoped<ISalesmanRepository, SalesmanRepository>();
builder.Services.AddScoped<ITaxRepository, TaxRepository>();
builder.Services.AddScoped<ILookupRepository, LookupRepository>();
builder.Services.AddScoped<ITreeMasterRepository, TreeMasterRepository>();
builder.Services.AddScoped<ITreeMasterService, TreeMasterService>();
builder.Services.AddScoped<IMasterSettingsRepository, MasterSettingsRepository>();
builder.Services.AddScoped<IMasterSettingsService, MasterSettingsService>();
builder.Services.AddScoped<IRateRepository, RateRepository>();
builder.Services.AddScoped<IRateService, RateService>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserAdminRepository, UserAdminRepository>();
builder.Services.AddScoped<IUserAdminService, UserAdminService>();
builder.Services.AddScoped<Manishee.Data.Vouchers.IVoucherRepository, Manishee.Data.Vouchers.VoucherRepository>();
builder.Services.AddScoped<Manishee.Services.Vouchers.IVoucherViewService, Manishee.Services.Vouchers.VoucherViewService>();
builder.Services.AddScoped<Manishee.Data.Vouchers.IVoucherWriteRepository, Manishee.Data.Vouchers.VoucherWriteRepository>();
builder.Services.AddScoped<Manishee.Services.Vouchers.IVoucherWriteService, Manishee.Services.Vouchers.VoucherWriteService>();
builder.Services.AddScoped<Manishee.Data.Printing.IPrintDesigner, Manishee.Data.Printing.PrintDesigner>();
builder.Services.AddScoped<Manishee.Services.Settings.IPrintDesignService, Manishee.Services.Settings.PrintDesignService>();
builder.Services.AddScoped<Manishee.Data.Settings.IAdminSettingsRepository, Manishee.Data.Settings.AdminSettingsRepository>();
builder.Services.AddScoped<Manishee.Services.Settings.IAdminSettingsService, Manishee.Services.Settings.AdminSettingsService>();
builder.Services.AddScoped<Manishee.Data.Masters.IMasterImportRepository, Manishee.Data.Masters.MasterImportRepository>();
builder.Services.AddScoped<Manishee.Services.Masters.IMasterImportService, Manishee.Services.Masters.MasterImportService>();
builder.Services.AddScoped<Manishee.Data.Vouchers.ITransactionImportRepository, Manishee.Data.Vouchers.TransactionImportRepository>();
builder.Services.AddScoped<Manishee.Services.Vouchers.ITransactionImportService, Manishee.Services.Vouchers.TransactionImportService>();
builder.Services.AddScoped<Manishee.Data.Vouchers.IVoucherPrintRepository, Manishee.Data.Vouchers.VoucherPrintRepository>();
builder.Services.AddScoped<Manishee.Web.Printing.VoucherPrinter>();
builder.Services.AddScoped<Manishee.Data.Reports.IVoucherReportRepository, Manishee.Data.Reports.VoucherReportRepository>();
builder.Services.AddScoped<Manishee.Services.Reports.IVoucherReportService, Manishee.Services.Reports.VoucherReportService>();
builder.Services.AddScoped<Manishee.Services.Reports.IVoucherReportSettingsService, Manishee.Services.Reports.VoucherReportSettingsService>();
builder.Services.AddScoped<Manishee.Data.Reports.IAgeingReportRepository, Manishee.Data.Reports.AgeingReportRepository>();
builder.Services.AddScoped<Manishee.Services.Reports.IAgeingReportService, Manishee.Services.Reports.AgeingReportService>();
// Report › Stock: Stock Ledger, Stock Summary, Stock Reconcilation.
builder.Services.AddScoped<Manishee.Data.Reports.IStockReportRepository, Manishee.Data.Reports.StockReportRepository>();
builder.Services.AddScoped<Manishee.Services.Reports.IStockReportService, Manishee.Services.Reports.StockReportService>();
builder.Services.AddScoped<Manishee.Data.Dashboard.IDashboardRepository, Manishee.Data.Dashboard.DashboardRepository>();
builder.Services.AddScoped<Manishee.Data.Companies.ICompanyLogoRepository, Manishee.Data.Companies.CompanyLogoRepository>();
builder.Services.Configure<Manishee.Web.Printing.PrintOptions>(builder.Configuration.GetSection("Printing"));
// Print › WhatsApp / Email (frm_printsettings_choose → Report.btn_send_Click): Meta Graph API and Gmail SMTP by default.
builder.Services.Configure<Manishee.Web.Printing.SendOptions>(builder.Configuration.GetSection("Sending"));
builder.Services.AddHttpClient<Manishee.Web.Printing.VoucherSender>(c => c.Timeout = TimeSpan.FromSeconds(60));
// E_Way Bill / E-Invoice / Export tabs (frm_salinv + TransportTabBuilder) and the PeriOne GSP (PeriOneEInvoiceService). The
// "PeriOne" account (URL, email, username, password, IP address, client id / secret, GSTIN) defaults in appsettings.json to
// the one PeriOneEInvoiceService has built in (the PeriOne staging account); environment variables or user-secrets
// (PeriOne__Username, ...) override it, e.g. for a live account.
builder.Services.AddScoped<Manishee.Data.Gst.IEDocumentRepository, Manishee.Data.Gst.EDocumentRepository>();
builder.Services.Configure<Manishee.Web.Gst.PeriOneOptions>(builder.Configuration.GetSection("PeriOne"));
builder.Services.AddHttpClient<Manishee.Web.Gst.PeriOneClient>(c => c.Timeout = TimeSpan.FromSeconds(60));
builder.Services.AddScoped<Manishee.Web.Gst.EDocumentProcessor>();
// The E_Way Bill tab's Distance (KM) from the PIN codes (OpenStreetMap; Nominatim asks for an identifying User-Agent).
builder.Services.Configure<Manishee.Web.Gst.PinDistanceOptions>(builder.Configuration.GetSection("PinDistance"));
builder.Services.AddHttpClient<Manishee.Web.Gst.PinDistanceService>(c =>
{
    c.Timeout = TimeSpan.FromSeconds(15);
    c.DefaultRequestHeaders.UserAgent.ParseAdd("ManisheeWeb/1.0 (e-way bill distance)");
});
builder.Services.AddScoped<IUserRepository, UserRepository>();
// License menu (AboutBox1 / frm_licensedetails). License:ServerConnectionString (the vendor's license server) is a
// secret: user-secrets or an environment variable, never appsettings.
builder.Services.Configure<Manishee.Data.Licensing.LicenseOptions>(builder.Configuration.GetSection("License"));
builder.Services.AddScoped<Manishee.Data.Licensing.ILicenseRepository, Manishee.Data.Licensing.LicenseRepository>();
builder.Services.AddScoped<Manishee.Services.Licensing.ILicenseService, Manishee.Services.Licensing.LicenseService>();
// Company menu (New Company, Edit Company, Financial Master, Backup, Restore) and GST menu (GST Configuration, GST Offline).
builder.Services.Configure<Manishee.Services.Companies.BackupOptions>(builder.Configuration.GetSection("Backup"));
builder.Services.Configure<Manishee.Services.Companies.CompanyCreationOptions>(builder.Configuration.GetSection("NewCompany"));
builder.Services.AddScoped<Manishee.Data.Companies.ICompanyCreationRepository, Manishee.Data.Companies.CompanyCreationRepository>();
builder.Services.AddScoped<Manishee.Services.Companies.ICompanyCreationService, Manishee.Services.Companies.CompanyCreationService>();
builder.Services.Configure<Manishee.Web.Controllers.GstOptions>(builder.Configuration.GetSection("Gst"));
builder.Services.AddScoped<Manishee.Data.Companies.ICompanyAdminRepository, Manishee.Data.Companies.CompanyAdminRepository>();
builder.Services.AddScoped<Manishee.Services.Companies.ICompanyAdminService, Manishee.Services.Companies.CompanyAdminService>();
builder.Services.AddScoped<Manishee.Data.Gst.IGstRepository, Manishee.Data.Gst.GstRepository>();
builder.Services.AddScoped<Manishee.Services.Gst.IGstService, Manishee.Services.Gst.GstService>();

// Services
builder.Services.AddScoped<ICurrentUser, ClaimsCurrentUser>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<IBankMasterService, BankMasterService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<IPaymentTermService, PaymentTermService>();
builder.Services.AddScoped<IUnitService, UnitService>();
builder.Services.AddScoped<IAreaService, AreaService>();
builder.Services.AddScoped<ICurrencyService, CurrencyService>();
builder.Services.AddScoped<ISalesmanService, SalesmanService>();
builder.Services.AddScoped<ITaxService, TaxService>();
builder.Services.AddScoped<Manishee.Data.Settings.IFinancialYearSettingRepository, Manishee.Data.Settings.FinancialYearSettingRepository>();
builder.Services.AddScoped<Manishee.Data.Settings.ITransactionSettingsRepository, Manishee.Data.Settings.TransactionSettingsRepository>();
builder.Services.AddScoped<Manishee.Services.Settings.IVoucherTypeChoices, Manishee.Services.Settings.VoucherTypeChoices>();
builder.Services.AddScoped<Manishee.Services.Settings.IFinancialYearSettingService, Manishee.Services.Settings.FinancialYearSettingService>();
builder.Services.AddScoped<Manishee.Services.Settings.ITransactionSettingsService, Manishee.Services.Settings.TransactionSettingsService>();
builder.Services.AddScoped<Manishee.Data.Settings.IBarcodeSettingsRepository, Manishee.Data.Settings.BarcodeSettingsRepository>();
builder.Services.AddScoped<Manishee.Services.Settings.IBarcodeSettingsService, Manishee.Services.Settings.BarcodeSettingsService>();
builder.Services.AddScoped<Manishee.Data.Settings.ISupplyChainSettingsRepository, Manishee.Data.Settings.SupplyChainSettingsRepository>();
builder.Services.AddScoped<Manishee.Services.Settings.ISupplyChainSettingsService, Manishee.Services.Settings.SupplyChainSettingsService>();
// The main menu (Form1_Load): license, voucher captions and view rights decide what shows.
builder.Services.AddScoped<IMenuAccessProvider, MenuAccessProvider>();
builder.Services.AddScoped<IReminderRepository, ReminderRepository>();
builder.Services.AddScoped<IReminderService, ReminderService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
