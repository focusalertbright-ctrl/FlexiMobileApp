using Manishee.Data.Gst;
using Manishee.Domain.Common;
using Manishee.Domain.Companies;
using Manishee.Domain.Gst;
using Manishee.Domain.Masters;
using Manishee.Services.Security;

namespace Manishee.Services.Gst;

public interface IGstService
{
    bool CanView(string rightsItem);

    /// <summary>
    /// frm_gstconfiguration_Load: the saved configuration; with none yet, one is created from the company's details first
    /// (the desktop saves it on load, lod = 1, without checks).
    /// </summary>
    Task<Result<GstConfiguration>> ConfigurationAsync(CancellationToken ct = default);

    /// <summary>btn_save_Click.</summary>
    Task<Result> SaveConfigurationAsync(GstConfigurationInput input, CancellationToken ct = default);

    Task<IReadOnlyList<GstVoucherMapping>> MappingsAsync(CancellationToken ct = default);
    Task<GstVoucherMapping?> MappingAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default);

    /// <summary>frm_gstfield.btn_save_Click: a new mapping, or (editing) only its nature of document changes.</summary>
    Task<Result> SaveMappingAsync(int id, int voucherType, string? businessType, string? natureOfDocument, CancellationToken ct = default);
    Task<Result> DeleteMappingAsync(int id, CancellationToken ct = default);

    /// <summary>GST Offline Filling: the rows of each sheet the export fills, for a month.</summary>
    Task<Result<IReadOnlyDictionary<int, IReadOnlyList<object?[]>>>> OfflineRowsAsync(DateTime month, CancellationToken ct = default);
    Task<string> ConfiguredGstinAsync(CancellationToken ct = default);
}

public sealed class GstService(IGstRepository repository, ICurrentUser user) : IGstService
{
    public const string ConfigurationRight = "GST Configuration", OfflineRight = "GST Offline";

    public bool CanView(string rightsItem) => user.HasRight(rightsItem, "view");

    public async Task<Result<GstConfiguration>> ConfigurationAsync(CancellationToken ct = default)
    {
        if (await repository.ConfigurationAsync(ct) is { } saved)
            return Result<GstConfiguration>.Ok(saved);
        if (await repository.CompanyDetailsAsync(ct) is not { } company)
            return Result<GstConfiguration>.From(Result.NotFound("The company details are missing (Company › Edit Company)."));
        await repository.SaveConfigurationAsync(0, company, new GstConfigurationInput { LegalName = company.Name }, ct);
        return await repository.ConfigurationAsync(ct) is { } created
            ? Result<GstConfiguration>.Ok(created)
            : Result<GstConfiguration>.From(Result.Conflict("The GST configuration could not be created."));
    }

    public async Task<Result> SaveConfigurationAsync(GstConfigurationInput input, CancellationToken ct = default)
    {
        if (!CanView(ConfigurationRight))
            return Result.Forbidden("You don't have rights to the GST Configuration.");
        var current = await ConfigurationAsync(ct);
        if (!current.Succeeded)
            return current;
        var config = current.Value!;
        // btn_save_Click saves the state and taxpayer type the company has now (stateload / taxpayerload).
        var company = await repository.CompanyDetailsAsync(ct) ?? config.Company;
        string T(string? s) => s?.Trim() ?? "";
        var errors = new Dictionary<string, string>();
        void Check(bool failed, string field, string message) { if (failed) errors.TryAdd(field, message); }
        // (The desktop also checks the read-only Company Details tab - name, GSTIN, PIN, turnover, PAN - which nothing on
        // this screen can change; those are Edit Company's checks.)
        Check(T(input.LegalName).Length == 0, nameof(input.LegalName), "Enter Legalname");
        Check(T(input.BankName).Length == 0, nameof(input.BankName), "Enter Bank Name");
        Check(T(input.Branch).Length == 0, nameof(input.Branch), "Enter Branch");
        var account = T(input.AccountNo);
        Check(account.Length == 0, nameof(input.AccountNo), "Enter Account Number");
        Check(account.Length > 0 && (account.Length is >= 16 or <= 10 || !CompanyFieldRules.IsDigits(account)), nameof(input.AccountNo), "Invalid Account No");
        Check(T(input.BranchIfsc).Length is > 0 and not 11, nameof(input.BranchIfsc), "Invalid Bank IFSC");
        var mobile = T(input.Mobile);
        Check(mobile.Length == 0, nameof(input.Mobile), "Enter Mobile No");
        Check(mobile.Length > 0 && (mobile.Length != 10 || !CompanyFieldRules.IsDigits(mobile)), nameof(input.Mobile), "Invalid Mobile No");
        Check(T(input.Phone).Length is > 0 and not 10, nameof(input.Phone), "Invalid Phone Number");
        Check(T(input.City).Length == 0, nameof(input.City), "Enter City");
        Check(T(input.Email).Length == 0, nameof(input.Email), "Enter Email");
        Check(T(input.Email).Length > 0 && !CompanyFieldRules.IsEmail(T(input.Email)), nameof(input.Email), "Invalid Email");
        // E_WayBill / E-Invoice: active needs a username and a password (a stored password counts).
        Check(input.EWayBillActive && T(input.EWayBillUser).Length == 0, nameof(input.EWayBillUser), "Invalid E_way Username");
        Check(input.EWayBillActive && string.IsNullOrEmpty(input.EWayBillPassword) && !(config.HasEWayBillPassword && config.Input.EWayBillActive),
            nameof(input.EWayBillPassword), "Invalid E_way Password");
        Check(input.EInvoiceActive && T(input.EInvoiceUser).Length == 0, nameof(input.EInvoiceUser), "Invalid E-Invoice Username");
        Check(input.EInvoiceActive && string.IsNullOrEmpty(input.EInvoicePassword) && !(config.HasEInvoicePassword && config.Input.EInvoiceActive),
            nameof(input.EInvoicePassword), "Invalid E-Invoice Password");
        foreach (var (field, value, max) in new[]
                 {
                     (nameof(input.LegalName), input.LegalName, 255), (nameof(input.BankName), input.BankName, 100), (nameof(input.Branch), input.Branch, 100),
                     (nameof(input.ContactPerson), input.ContactPerson, 100), (nameof(input.Address1), input.Address1, 255),
                     (nameof(input.Address2), input.Address2, 255), (nameof(input.City), input.City, 100), (nameof(input.District), input.District, 100),
                     (nameof(input.Email), input.Email, 100)
                 })
            Check(T(value).Length > max, field, $"At most {max} characters.");
        if (errors.Count > 0)
            return Result.Invalid(errors);
        input.ApplyFrom = new DateTime(input.ApplyFrom.Year, input.ApplyFrom.Month, 1);
        await repository.SaveConfigurationAsync(config.Id, config.Company with { StateId = company.StateId, TaxpayerId = company.TaxpayerId }, input, ct);
        return Result.Ok();
    }

    public Task<IReadOnlyList<GstVoucherMapping>> MappingsAsync(CancellationToken ct = default) => repository.MappingsAsync(ct);

    public Task<GstVoucherMapping?> MappingAsync(int id, CancellationToken ct = default) => repository.MappingAsync(id, ct);

    public Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default) => repository.VoucherTypesAsync(ct);

    public async Task<Result> SaveMappingAsync(int id, int voucherType, string? businessType, string? natureOfDocument, CancellationToken ct = default)
    {
        if (!CanView(ConfigurationRight))
            return Result.Forbidden("You don't have rights to the GST Configuration.");
        if (id > 0)
        {
            // Editing: the voucher type and business type boxes are disabled.
            if (await repository.MappingAsync(id, ct) is not { } stored)
                return Result.NotFound("This mapping no longer exists.");
            voucherType = stored.VoucherType;
            businessType = stored.BusinessType;
        }
        if (voucherType == 0 || (await repository.VoucherTypesAsync(ct)).All(v => v.Id != voucherType))
            return Result.Invalid("VoucherType", "Select VoucherType");
        if (!GstMappingOptions.BusinessTypes.Contains(businessType ?? ""))
            return Result.Invalid("BusinessType", "Select BusinessType");
        if (await repository.MappingExistsAsync(voucherType, businessType!, id, ct))
            return Result.Invalid("BusinessType", "Already This BusinessType Saved");
        if (!GstMappingOptions.NaturesOfDocument.Contains(natureOfDocument ?? ""))
            return Result.Invalid("NatureOfDocument", "Enter natureofdoc");
        await repository.SaveMappingAsync(id, voucherType, businessType!, natureOfDocument!, ct);
        return Result.Ok();
    }

    public async Task<Result> DeleteMappingAsync(int id, CancellationToken ct = default)
    {
        if (!CanView(ConfigurationRight))
            return Result.Forbidden("You don't have rights to the GST Configuration.");
        return await repository.DeleteMappingAsync(id, ct) ? Result.Ok() : Result.NotFound("This mapping no longer exists.");
    }

    public async Task<Result<IReadOnlyDictionary<int, IReadOnlyList<object?[]>>>> OfflineRowsAsync(DateTime month, CancellationToken ct = default)
    {
        if (!CanView(OfflineRight))
            return Result<IReadOnlyDictionary<int, IReadOnlyList<object?[]>>>.From(Result.Forbidden("You don't have rights to GST Offline."));
        var rows = new Dictionary<int, IReadOnlyList<object?[]>>();
        foreach (var sheet in GstOfflineSheets.Filled)
            rows[sheet] = await repository.OfflineRowsAsync(sheet, month.Month, month.Year, ct);
        return Result<IReadOnlyDictionary<int, IReadOnlyList<object?[]>>>.Ok(rows);
    }

    public Task<string> ConfiguredGstinAsync(CancellationToken ct = default) => repository.ConfiguredGstinAsync(ct);
}
