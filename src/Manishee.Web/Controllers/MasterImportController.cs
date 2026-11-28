using System.Text.Json;
using Manishee.Domain.Masters;
using Manishee.Services.Masters;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class MasterImportViewModel
{
    public required MasterImportDefinition Definition { get; init; }

    /// <summary>The grid: the loaded lines by column, read-only.</summary>
    public IReadOnlyList<string[]> Rows { get; init; } = [];
    public string? FileName { get; init; }
    public bool UpdateExisting { get; init; }
    public MasterImportResult? Result { get; init; }

    /// <summary>The lines that fail the import checks, found when the table loaded (Import waits until there are none).</summary>
    public IReadOnlyList<MasterImportLineError> Errors { get; init; } = [];
}

/// <summary>
/// Admin › Product / Costcenter / Warehouse / Account / Shipto / Tax / Unit / Payment Terms Master Import (frm_product_m,
/// frm_costcenter_m, frm_warehousemaster, frm_masterimp, frm_shipto_m, frm_tax, frm_unitm, frm_payterms): Select File loads
/// the Excel file into the grid, Import saves it line by line.
/// </summary>
[Route("MasterImport/{kind}")]
public sealed class MasterImportController(IMasterImportService service) : Controller
{
    private const int MaxUpload = 64 * 1024 * 1024;

    [HttpGet("")]
    public IActionResult Index(string kind) =>
        MasterImports.BySlug(kind) is not { } def ? NotFound() : !service.CanView(def) ? Forbid() : Show(new MasterImportViewModel { Definition = def });

    [HttpPost("Load")]
    [RequestSizeLimit(MaxUpload)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxUpload)]
    public async Task<IActionResult> Load(string kind, IFormFile? file, bool updateExisting, CancellationToken ct)
    {
        if (MasterImports.BySlug(kind) is not { } def)
            return NotFound();
        if (!service.CanView(def))
            return Forbid();
        if (file is null || file.Length == 0)
            ModelState.AddModelError("", "Select an Excel file");
        else
        {
            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream, ct);
            stream.Position = 0;
            var sheet = service.Read(def, stream, file.FileName);
            if (sheet.Error is null)
            {
                // The import checks run here, on the loaded table, so every bad line shows before Import.
                ViewData["Loaded"] = "Data Loaded";
                var errors = await service.ValidateAsync(def, sheet.Rows, updateExisting, ct);
                return Show(new MasterImportViewModel
                {
                    Definition = def, Rows = sheet.Rows, FileName = file.FileName, UpdateExisting = updateExisting, Errors = errors
                });
            }
            ModelState.AddModelError("", sheet.Error);
        }
        return Show(new MasterImportViewModel { Definition = def, UpdateExisting = updateExisting });
    }

    /// <summary>Check Again: the loaded lines checked again (e.g. after ticking Update Data If Name Exists).</summary>
    [HttpPost("Validate")]
    [RequestSizeLimit(MaxUpload)]
    [RequestFormLimits(ValueLengthLimit = MaxUpload)]
    public async Task<IActionResult> Validate(string kind, string? rows, string? fileName, bool updateExisting, CancellationToken ct)
    {
        if (MasterImports.BySlug(kind) is not { } def)
            return NotFound();
        if (!service.CanView(def))
            return Forbid();
        if (GridLines(def, rows) is not { } lines)
            return BadRequest();
        var errors = await service.ValidateAsync(def, lines, updateExisting, ct);
        return Show(new MasterImportViewModel { Definition = def, Rows = lines, FileName = fileName, UpdateExisting = updateExisting, Errors = errors });
    }

    [HttpPost("Import")]
    [RequestSizeLimit(MaxUpload)]
    [RequestFormLimits(ValueLengthLimit = MaxUpload)]
    public async Task<IActionResult> Import(string kind, string? rows, string? fileName, bool updateExisting, CancellationToken ct)
    {
        if (MasterImports.BySlug(kind) is not { } def)
            return NotFound();
        if (!service.CanView(def))
            return Forbid();
        if (GridLines(def, rows) is not { } lines)
            return BadRequest();
        var result = await service.ImportAsync(def, lines, updateExisting, ct);
        return Show(new MasterImportViewModel { Definition = def, Rows = lines, FileName = fileName, UpdateExisting = updateExisting, Result = result });
    }

    /// <summary>The grid's lines posted back as JSON, one cell per grid column; null when not valid JSON.</summary>
    private static List<string[]>? GridLines(MasterImportDefinition def, string? rows)
    {
        try
        {
            return (JsonSerializer.Deserialize<List<string?[]>>(rows ?? "[]") ?? [])
                .Select(r => Enumerable.Range(0, def.Columns.Count).Select(c => c < r.Length ? r[c] ?? "" : "").ToArray()).ToList();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    [HttpGet("Template")]
    public IActionResult Template(string kind)
    {
        if (MasterImports.BySlug(kind) is not { } def)
            return NotFound();
        if (!service.CanView(def))
            return Forbid();
        var (name, content) = service.Template(def);
        return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name);
    }

    private ViewResult Show(MasterImportViewModel model)
    {
        ViewData["Title"] = model.Definition.Title;
        ViewData["Compact"] = true;
        return View("Index", model);
    }
}
