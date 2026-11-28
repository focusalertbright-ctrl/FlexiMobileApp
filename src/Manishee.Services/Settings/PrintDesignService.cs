using Manishee.Data.Printing;
using Manishee.Domain.Masters;
using Manishee.Services.Security;

namespace Manishee.Services.Settings;

/// <summary>Admin › Print Settings (frm_reportsettings): design a voucher type's print layout from its "Default" one.</summary>
public interface IPrintDesignService
{
    bool CanView { get; }
    Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<string>> FileNamesAsync(int voucherType, CancellationToken ct = default);
    PrintDesignState Load(int voucherType, string fileName);
    PrintDesignSaveResult Save(PrintDesignState state);
}

public sealed class PrintDesignService(IPrintDesigner designer, IVoucherTypeChoices voucherTypes, ICurrentUser user) : IPrintDesignService
{
    public const string RightsItem = "Print Settings";

    public bool CanView => user.HasRight(RightsItem, "view");

    public Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default) => voucherTypes.ListAsync(ct);

    public Task<IReadOnlyList<string>> FileNamesAsync(int voucherType, CancellationToken ct = default) =>
        voucherType > 0 ? designer.FileNamesAsync(voucherType, ct) : Task.FromResult<IReadOnlyList<string>>([]);

    public PrintDesignState Load(int voucherType, string fileName) => designer.Load(voucherType, fileName.Trim());

    public PrintDesignSaveResult Save(PrintDesignState state) => designer.Save(state);
}
