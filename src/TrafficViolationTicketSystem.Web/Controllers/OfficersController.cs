using Microsoft.AspNetCore.Mvc;
using TrafficViolationTicketSystem.Application.Services;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Web.Controllers;

public class OfficersController : Controller
{
    private readonly OfficerService _officerService;

    public OfficersController(OfficerService officerService)
    {
        _officerService = officerService;
    }

    public async Task<IActionResult> Index()
    {
        var officers = await _officerService.GetAllOfficersAsync();
        return View(officers);
    }

    public async Task<IActionResult> Details(int id)
    {
        var officer = await _officerService.GetOfficerByIdAsync(id);
        if (officer is null) return NotFound();
        return View(officer);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Officer officer)
    {
        if (!ModelState.IsValid) return View(officer);
        await _officerService.CreateOfficerAsync(officer);
        TempData["Success"] = "Officer added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var officer = await _officerService.GetOfficerByIdAsync(id);
        if (officer is null) return NotFound();
        return View(officer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Officer officer)
    {
        if (id != officer.Id) return BadRequest();
        if (!ModelState.IsValid) return View(officer);
        await _officerService.UpdateOfficerAsync(officer);
        TempData["Success"] = "Officer updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var officer = await _officerService.GetOfficerByIdAsync(id);
        if (officer is null) return NotFound();
        return View(officer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _officerService.DeleteOfficerAsync(id);
        TempData["Success"] = "Officer deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
