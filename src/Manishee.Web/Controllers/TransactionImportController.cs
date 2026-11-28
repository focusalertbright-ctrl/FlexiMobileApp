using System.Text.Json;
using Manishee.Domain.Masters;
using Manishee.Services.Vouchers;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class TransactionImportViewModel
{
    public required IReadOnlyList<LookupItem> VoucherTypes { get; init; }
    public int VoucherType { get; init; }

    /// <summary>The grid: the loaded lines, read-only (dgv_import).</summary>
    public IReadOnlyList<Dictionary<string, string>> Rows { get; init; } = [];
    public string? FileName { get; init; }
    public TransactionImportResult? Result { get; init; }

    /// <summary>The lines that fail the import checks, found when the table loaded (Import waits until there are none).</summary>
    public IReadOnlyList<TransactionImportLineError> Errors { get; init; } = [];
}

/// <summary>
/// Admin › Transaction Import (frm_transaction_import): choose the transaction, load an Excel file into the grid (Select File),
/// correct cells, then Import saves each voucher with the status "transaction import".
/// </summary>
public sealed class TransactionImportController(ITransactionImportService service) : Controller
{

    [HttpGet]
    public async Task<IActionResult> Index(int? type, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        return await ViewAsync(new TransactionImportViewModel { VoucherTypes = [], VoucherType = type ?? 0 }, ct);
    }

    /// <summary>Select File: the Excel file's lines into the grid.</summary>
    [HttpPost]
    [RequestSizeLimit(64 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 64 * 1024 * 1024)]
    public async Task<IActionResult> Load(int type, IFormFile? file, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        if (type <= 0)
            ModelState.AddModelError("", "Select Transaction");
        else if (file is null || file.Length == 0)
            ModelState.AddModelError("", "Select an Excel file");
        else
        {
            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream, ct);
            stream.Position = 0;
            var sheet = service.Read(stream, file.FileName);
            if (sheet.Error is not null)
                ModelState.AddModelError("", sheet.Error);
            else
            {
                // The import checks run here, on the loaded table, so every bad line shows before Import.
                ViewData["Loaded"] = "Data Loaded";
                var errors = await service.ValidateAsync(type, sheet.Rows, ct);
                return await ViewAsync(new TransactionImportViewModel
                {
                    VoucherTypes = [], VoucherType = type, Rows = sheet.Rows, FileName = file.FileName, Errors = errors
                }, ct);
            }
        }
        return await ViewAsync(new TransactionImportViewModel { VoucherTypes = [], VoucherType = type }, ct);
    }

    /// <summary>Check Again: the loaded lines checked again (after a missing master was added).</summary>
    [HttpPost]
    [RequestSizeLimit(64 * 1024 * 1024)]
    [RequestFormLimits(ValueLengthLimit = 64 * 1024 * 1024)]
    public async Task<IActionResult> Validate(int type, string? rows, string? fileName, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        if (GridLines(rows) is not { } lines)
            return BadRequest();
        var errors = await service.ValidateAsync(type, lines, ct);
        return await ViewAsync(new TransactionImportViewModel { VoucherTypes = [], VoucherType = type, Rows = lines, FileName = fileName, Errors = errors }, ct);
    }

    /// <summary>Import: the loaded lines (posted back as JSON).</summary>
    [HttpPost]
    [RequestSizeLimit(64 * 1024 * 1024)]
    [RequestFormLimits(ValueLengthLimit = 64 * 1024 * 1024)]
    public async Task<IActionResult> Import(int type, string? rows, string? fileName, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        if (GridLines(rows) is not { } lines)
            return BadRequest();
        var result = await service.ImportAsync(type, lines, ct);
        return await ViewAsync(new TransactionImportViewModel { VoucherTypes = [], VoucherType = type, Rows = lines, FileName = fileName, Result = result }, ct);
    }

    /// <summary>The grid's lines posted back as JSON; null when not valid JSON.</summary>
    private static List<Dictionary<string, string>>? GridLines(string? rows)
    {
        try
        {
            return (JsonSerializer.Deserialize<List<Dictionary<string, string>>>(rows ?? "[]") ?? [])
                .Select(r => new Dictionary<string, string>(r.Where(c => c.Value is not null), StringComparer.OrdinalIgnoreCase)).ToList();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Sample Excel File Download: the voucher type's header row.</summary>
    [HttpGet]
    public IActionResult Template(int type)
    {
        if (!service.CanView)
            return Forbid();
        if (service.Template(type) is not { } file)
        {
            TempData["Error"] = type <= 0 ? "Select Transaction" : "Sorry file not found";
            return RedirectToAction(nameof(Index), new { type });
        }
        return File(file.Content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file.FileName);
    }

    private async Task<IActionResult> ViewAsync(TransactionImportViewModel model, CancellationToken ct)
    {
        ViewData["Title"] = "Transaction Import";
        ViewData["Compact"] = true;
        return View("Index", new TransactionImportViewModel
        {
            VoucherTypes = await service.VoucherTypesAsync(ct), VoucherType = model.VoucherType, Rows = model.Rows,
            FileName = model.FileName, Result = model.Result, Errors = model.Errors
        });
    }
}
