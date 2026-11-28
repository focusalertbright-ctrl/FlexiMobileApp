using Manishee.Data.Common;
using Manishee.Data.TreeMasters;
using Manishee.Domain.Common;
using Manishee.Domain.Masters;
using Manishee.Domain.TreeMasters;
using Manishee.Services.Security;

namespace Manishee.Services.TreeMasters;

/// <summary>What the Rate Master page shows for a product, price book and date.</summary>
public sealed class RateSheet
{
    public required int ProductId { get; init; }
    public required string ProductName { get; init; }
    public required RateScope Scope { get; init; }
    public required RateLabels Labels { get; init; }
    public required RateSheetInput Input { get; init; }
}

public interface IRateService
{
    /// <summary>Loads the sheet; price book defaults to the product's latest, date to today.</summary>
    Task<Result<RateSheet>> GetAsync(int productId, int? priceBookId, DateTime? date, CancellationToken ct = default);

    Task<Result> SaveAsync(RateSheetInput input, CancellationToken ct = default);
}

/// <summary>
/// frm_rate_master: account-wise / cost-center-wise / overall selling and buying rates (fl_ratemaster).
/// The row kind follows the product's rate type (fratetype), as frm_product_master passes it to the form.
/// </summary>
public sealed class RateService(
    ITreeMasterRepository products, IRateRepository rates, ILookupRepository lookups, ICurrentUser user)
    : IRateService
{
    private static readonly TreeMasterDefinition Product = Manishee.Domain.TreeMasters.TreeMasters.Product;

    public async Task<Result<RateSheet>> GetAsync(int productId, int? priceBookId, DateTime? date, CancellationToken ct = default)
    {
        var product = productId > 0 ? await products.GetAsync(Product, productId, ct) : null;
        if (product is null || product.IsGroup)
            return Result<RateSheet>.From(Result.NotFound("Product not found."));

        var scope = ScopeOf(product);
        var book = priceBookId ?? 0;
        if (book == 0) book = await products.LastPriceBookAsync(Product, productId, ct);
        if (book == 0) book = (await lookups.PriceBooksAsync(ct)).FirstOrDefault()?.Id ?? 0;
        var day = (date ?? DateTime.Today).Date;

        var selling = await rates.RowsAsync(productId, book, day, RateKinds.Selling, scope, ct);
        var buying = await rates.RowsAsync(productId, book, day, RateKinds.Buying, scope, ct);
        var taxSource = selling.Concat(buying).FirstOrDefault();

        RateRowInput ToInput(StoredRateRow r) => new()
        {
            MasterId = r.MasterId,
            PartyId = scope == RateScope.Account ? r.AccountId : scope == RateScope.CostCenter ? r.CostCenterId : 0,
            Rates = r.Rates.Select(v => (double?)v).ToList()
        };

        return Result<RateSheet>.Ok(new RateSheet
        {
            ProductId = productId,
            ProductName = product.Text("fname"),
            Scope = scope,
            Labels = await rates.LabelsAsync(ct),
            Input = new RateSheetInput
            {
                ProductId = productId,
                PriceBookId = book,
                Date = day,
                // Taxes of the stored rows, else the product's own (frm_product_master passes ftax / ftaxpurchase).
                SalesTaxId = taxSource?.SalesTaxId ?? product.Int("ftax"),
                PurchaseTaxId = taxSource?.PurchaseTaxId ?? product.Int("ftaxpurchase"),
                Selling = selling.Select(ToInput).ToList(),
                Buying = buying.Select(ToInput).ToList()
            }
        });
    }

    public async Task<Result> SaveAsync(RateSheetInput input, CancellationToken ct = default)
    {
        // The desktop screen has no rights of its own; it is opened from the product form.
        if (!user.HasRight(Product.RightsModule, TreeRightActions.Edit))
            return Result.Forbidden("You don't have rights to edit this Name.");

        var product = input.ProductId > 0 ? await products.GetAsync(Product, input.ProductId, ct) : null;
        if (product is null || product.IsGroup)
            return Result.NotFound("Product not found.");
        if (input.Date is null)
            return Result.Invalid(nameof(input.Date), "Enter date");
        if (!(await lookups.PriceBooksAsync(ct)).Any(b => b.Id == input.PriceBookId))
            return Result.Invalid(nameof(input.PriceBookId), "Select PriceBook");
        var taxes = await lookups.TaxesAsync(ct);
        if (input.SalesTaxId != 0 && !taxes.Any(t => t.Id == input.SalesTaxId))
            return Result.Invalid(nameof(input.SalesTaxId), "Select Sales Tax");
        if (input.PurchaseTaxId != 0 && !taxes.Any(t => t.Id == input.PurchaseTaxId))
            return Result.Invalid(nameof(input.PurchaseTaxId), "Select Purchase Tax");

        var scope = ScopeOf(product);
        var date = input.Date.Value.Date;
        var parties = scope switch
        {
            RateScope.Account => (await lookups.AccountsAsync(ct)).Select(a => a.Id).ToHashSet(),
            RateScope.CostCenter => (await lookups.CostCentersAsync(ct)).Select(c => c.Id).ToHashSet(),
            _ => []
        };

        var writes = new Dictionary<string, List<RateRowWrite>>();
        foreach (var (grid, rows, kind) in new[] { ("Selling", input.Selling, RateKinds.Selling), ("Buying", input.Buying, RateKinds.Buying) })
        {
            var existingIds = (await rates.RowsAsync(input.ProductId, input.PriceBookId, date, kind, scope, ct)).Select(r => r.MasterId).ToHashSet();
            var list = new List<RateRowWrite>();
            var seen = new HashSet<int>();
            for (var i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var values = Enumerable.Range(0, RateColumns.Count).Select(c => c < row.Rates.Count ? row.Rates[c] : null).ToList();
                var key = $"{grid}[{i}]";

                if (scope == RateScope.Overall)
                {
                    if (i > 0) break;  // overall: only the first row (desktop skips the rest)
                }
                else if (row.PartyId == 0)
                {
                    // Desktop skips rows without an account / cost center; a row with rates but no party is a mistake.
                    if (values.Any(v => v is { } x && x != 0) || row.MasterId != 0)
                        return Result.Invalid(key, scope == RateScope.Account ? "Select Account" : "Select Cost Center");
                    continue;
                }
                else if (!parties.Contains(row.PartyId))
                    return Result.Invalid(key, scope == RateScope.Account ? "Select Account" : "Select Cost Center");
                else if (!seen.Add(row.PartyId))
                    return Result.Invalid(key, "Already Selected");

                if (row.MasterId != 0 && !existingIds.Contains(row.MasterId))
                    return Result.Invalid(key, "This rate row was changed or removed by someone else. Reload and try again.");
                if (values.Any(v => v is { } x && (x < 0 || !double.IsFinite(x))))
                    return Result.Invalid(key, "Rates cannot be negative");

                list.Add(new RateRowWrite(row.MasterId,
                    scope == RateScope.Account ? row.PartyId : 0,
                    scope == RateScope.CostCenter ? row.PartyId : 0,
                    values.Select(v => v ?? 0).ToList()));
            }
            writes[grid] = list;
        }

        await rates.SaveAsync(input.ProductId, input.PriceBookId, date, scope, input.SalesTaxId, input.PurchaseTaxId,
            writes["Selling"], writes["Buying"], ct);
        return Result.Ok();
    }

    private static RateScope ScopeOf(TreeMasterRecord product) => product.Int("fratetype") switch
    {
        1 => RateScope.Account,
        2 => RateScope.CostCenter,
        _ => RateScope.Overall
    };
}
