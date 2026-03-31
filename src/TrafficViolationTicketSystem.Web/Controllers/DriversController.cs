using Microsoft.AspNetCore.Mvc;
using TrafficViolationTicketSystem.Application.Services;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Web.Controllers;

public class DriversController : Controller
{
    private readonly DriverService _driverService;

    public DriversController(DriverService driverService)
    {
        _driverService = driverService;
    }

    public async Task<IActionResult> Index(string? search)
    {
        IEnumerable<Driver> drivers;
        if (!string.IsNullOrWhiteSpace(search))
        {
            drivers = await _driverService.SearchDriversAsync(search);
            ViewBag.Search = search;
        }
        else
        {
            drivers = await _driverService.GetAllDriversAsync();
        }
        return View(drivers);
    }

    public async Task<IActionResult> Details(int id)
    {
        var driver = await _driverService.GetDriverByIdAsync(id);
        if (driver is null) return NotFound();
        return View(driver);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Driver driver)
    {
        if (!ModelState.IsValid) return View(driver);
        await _driverService.CreateDriverAsync(driver);
        TempData["Success"] = "Driver added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var driver = await _driverService.GetDriverByIdAsync(id);
        if (driver is null) return NotFound();
        return View(driver);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Driver driver)
    {
        if (id != driver.Id) return BadRequest();
        if (!ModelState.IsValid) return View(driver);
        await _driverService.UpdateDriverAsync(driver);
        TempData["Success"] = "Driver updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var driver = await _driverService.GetDriverByIdAsync(id);
        if (driver is null) return NotFound();
        return View(driver);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _driverService.DeleteDriverAsync(id);
        TempData["Success"] = "Driver deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
