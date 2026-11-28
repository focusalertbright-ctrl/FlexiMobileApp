using Manishee.Services.Licensing;
using Microsoft.AspNetCore.Mvc;

namespace Manishee.Web.Controllers;

/// <summary>
/// Admin › License: the About box (AboutBox1, "License Details") and its License button's form (frm_licensedetails)
/// to register, update or uninstall this server's license. Open to every signed-in user, as on the desktop (which only
/// asks for a Server install, and the web app is the server). Like the desktop's try / catch around every step, a
/// failure shows a message on the screen, never an error page.
/// </summary>
public sealed class LicenseController(ILicenseService licenses, ILogger<LicenseController> log) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "License Details";
        return View(licenses.About());
    }

    [HttpGet]
    public async Task<IActionResult> Details(CancellationToken ct)
    {
        ViewData["Title"] = "License Details";
        LicenseStatus status;
        try
        {
            status = await licenses.StatusAsync(ct);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogError(e, "Loading the license details failed");
            TempData["Error"] = "License details could not be loaded";
            status = new LicenseStatus("", null, false);
        }
        return View(status);
    }

    [HttpPost]
    public Task<IActionResult> Register(string? licenseId, string? password, CancellationToken ct) =>
        RunAsync(() => licenses.RegisterAsync(licenseId, password, ct), "License registration failed", licenseId);

    [HttpPost]
    public Task<IActionResult> Update(CancellationToken ct) => RunAsync(() => licenses.UpdateAsync(ct), "Update failed");

    [HttpPost]
    public Task<IActionResult> Uninstall(CancellationToken ct) => RunAsync(() => licenses.UninstallAsync(ct), "Uninstallation failed", closeOnSuccess: true);

    private async Task<IActionResult> RunAsync(Func<Task<LicenseOutcome>> action, string failed, string? licenseId = null, bool closeOnSuccess = false)
    {
        LicenseOutcome outcome;
        try
        {
            outcome = await action();
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogError(e, "{Action}", failed);
            outcome = new LicenseOutcome(false, failed);
        }
        TempData[outcome.Succeeded ? "Success" : "Error"] = outcome.Message;
        // The desktop closes the form after uninstalling, back to the About box.
        if (outcome.Succeeded && closeOnSuccess)
            return RedirectToAction(nameof(Index));
        // A failed registration keeps the number typed (never the password).
        if (!outcome.Succeeded && !string.IsNullOrWhiteSpace(licenseId))
            TempData["LicenseId"] = licenseId.Trim();
        return RedirectToAction(nameof(Details));
    }
}
