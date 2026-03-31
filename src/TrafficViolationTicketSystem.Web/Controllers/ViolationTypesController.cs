using Microsoft.AspNetCore.Mvc;
using TrafficViolationTicketSystem.Application.Services;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Web.Controllers;

public class ViolationTypesController : Controller
{
    private readonly ViolationTypeService _violationTypeService;

    public ViolationTypesController(ViolationTypeService violationTypeService)
    {
        _violationTypeService = violationTypeService;
    }

    public async Task<IActionResult> Index()
    {
        var types = await _violationTypeService.GetAllAsync();
        return View(types);
    }

    public async Task<IActionResult> Details(int id)
    {
        var type = await _violationTypeService.GetByIdAsync(id);
        if (type is null) return NotFound();
        return View(type);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ViolationType violationType)
    {
        if (!ModelState.IsValid) return View(violationType);
        await _violationTypeService.CreateAsync(violationType);
        TempData["Success"] = "Violation type added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var type = await _violationTypeService.GetByIdAsync(id);
        if (type is null) return NotFound();
        return View(type);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ViolationType violationType)
    {
        if (id != violationType.Id) return BadRequest();
        if (!ModelState.IsValid) return View(violationType);
        await _violationTypeService.UpdateAsync(violationType);
        TempData["Success"] = "Violation type updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var type = await _violationTypeService.GetByIdAsync(id);
        if (type is null) return NotFound();
        return View(type);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _violationTypeService.DeleteAsync(id);
        TempData["Success"] = "Violation type deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
