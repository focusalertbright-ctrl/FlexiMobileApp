using System.Text;
using Manishee.Domain.Common;
using Manishee.Domain.Settings;
using Manishee.Services.Settings;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

public sealed class BarcodeSettingsViewModel
{
    public required BarcodeSettingsEdit Settings { get; init; }

    /// <summary>The layouts grid as shown (after a refused Update: what was posted).</summary>
    public required IReadOnlyList<BarcodeLayout> Layouts { get; init; }

    /// <summary>The file part's form: a new file, or the one picked from the list.</summary>
    public required BarcodeFile File { get; init; }
    public string? FileSearch { get; init; }

    /// <summary>"layouts" or "files": the part to show.</summary>
    public string Tab { get; init; } = "layouts";
}

/// <summary>Admin › Barcode Settings (frm_barcodesetting): label layouts per voucher type, and label files.</summary>
public sealed class BarcodeSettingsController(IBarcodeSettingsService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? file, string? q, string? tab, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        var current = new BarcodeFile();
        if (file is > 0)
        {
            var found = await service.FileAsync(file.Value, ct);
            if (!found.Succeeded)
                return NotFound();
            current = found.Value!;
        }
        return await ViewAsync(null, current, q, file is > 0 || tab == "files" ? "files" : "layouts", ct);
    }

    /// <summary>The grid's Update (btn_save_Click).</summary>
    [HttpPost]
    public async Task<IActionResult> Layouts([Bind(Prefix = "Layouts")] List<BarcodeLayout>? layouts, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        layouts ??= [];
        var result = await service.SaveLayoutsAsync(layouts, ct);
        if (result.Succeeded)
        {
            TempData["Success"] = "Updated Sucessfully";
            return RedirectToAction(nameof(Index));
        }
        if (result.Status == ResultStatus.Forbidden)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
        foreach (var (key, message) in result.FieldErrors)
            ModelState.AddModelError(key, message);
        if (result.Error is not null)
            ModelState.AddModelError("", result.Error);
        // (Rows marked for deletion stay in place, hidden, so each message stays on its row.)
        return await ViewAsync(layouts, new BarcodeFile(), null, "layouts", ct);
    }

    /// <summary>The file part's Save (btn_filesve_Click): a label file (XML) by name for a voucher type.</summary>
    [HttpPost]
    [RequestSizeLimit(BarcodeSettingsService.MaxFileBytes + 64 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = BarcodeSettingsService.MaxFileBytes + 64 * 1024)]
    public async Task<IActionResult> SaveFile(int id, int voucherType, string? name, IFormFile? upload, CancellationToken ct)
    {
        if (!service.CanView)
            return Forbid();
        var file = new BarcodeFile { Id = Math.Max(id, 0), VoucherType = voucherType, Name = name };
        if (upload is { Length: > 0 })
        {
            // OpenFileDialog: "File must be XML file".
            if (!Path.GetExtension(upload.FileName).Equals(".xml", StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError("File.Content", "File must be XML file");
            else if (upload.Length > BarcodeSettingsService.MaxFileBytes)
                ModelState.AddModelError("File.Content", $"The file is larger than {BarcodeSettingsService.MaxFileBytes / (1024 * 1024)} MB.");
            else
            {
                using var reader = new StreamReader(upload.OpenReadStream(), Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
                file.Content = await reader.ReadToEndAsync(ct);
                file.FileName = Path.GetFileName(upload.FileName);
            }
        }
        if (ModelState.ErrorCount == 0)
        {
            var result = await service.SaveFileAsync(file, ct);
            if (result.Succeeded)
            {
                TempData["Success"] = id > 0 ? "Updated Sucessfully" : "Saved Sucessfully";
                return RedirectToAction(nameof(Index), new { tab = "files" });
            }
            if (result.Status == ResultStatus.Forbidden)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction(nameof(Index), new { tab = "files" });
            }
            foreach (var (key, message) in result.FieldErrors)
                ModelState.AddModelError($"File.{key}", message);
            if (result.Error is not null)
                ModelState.AddModelError("", result.Error);
        }
        // The stored file's name stays shown when nothing new was chosen.
        if (id > 0 && file.FileName is null && (await service.FileAsync(id, ct)).Value is { } stored)
            file.FileName = stored.FileName;
        return await ViewAsync(null, file, null, "files", ct);
    }

    /// <summary>A stored label file, to download.</summary>
    [HttpGet]
    public async Task<IActionResult> Download(int id, CancellationToken ct)
    {
        var found = await service.FileAsync(id, ct);
        if (found.Status == ResultStatus.Forbidden)
            return Forbid();
        if (!found.Succeeded)
            return NotFound();
        var f = found.Value!;
        var name = string.IsNullOrWhiteSpace(f.FileName) ? $"{f.Name}.xml" : f.FileName;
        return File(Encoding.UTF8.GetBytes(f.Content ?? ""), "application/xml", name);
    }

    private async Task<IActionResult> ViewAsync(IReadOnlyList<BarcodeLayout>? layouts, BarcodeFile file, string? q, string tab, CancellationToken ct)
    {
        ViewData["Title"] = "Barcode Settings";
        ViewData["WideLayout"] = true;
        var settings = await service.GetAsync(q, ct);
        return View("Index", new BarcodeSettingsViewModel
        {
            Settings = settings, Layouts = layouts ?? settings.Layouts, File = file, FileSearch = q, Tab = tab
        });
    }
}
