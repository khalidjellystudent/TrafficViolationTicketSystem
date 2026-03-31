using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrafficViolationTicketSystem.Application.Services;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Web.Controllers;

public class VehiclesController : Controller
{
    private readonly VehicleService _vehicleService;
    private readonly DriverService _driverService;

    public VehiclesController(VehicleService vehicleService, DriverService driverService)
    {
        _vehicleService = vehicleService;
        _driverService = driverService;
    }

    public async Task<IActionResult> Index()
    {
        var vehicles = await _vehicleService.GetAllVehiclesAsync();
        return View(vehicles);
    }

    public async Task<IActionResult> Details(int id)
    {
        var vehicle = await _vehicleService.GetVehicleByIdAsync(id);
        if (vehicle is null) return NotFound();
        return View(vehicle);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateOwnerDropdown();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Vehicle vehicle)
    {
        if (!ModelState.IsValid)
        {
            await PopulateOwnerDropdown(vehicle.OwnerId);
            return View(vehicle);
        }
        await _vehicleService.CreateVehicleAsync(vehicle);
        TempData["Success"] = "Vehicle added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var vehicle = await _vehicleService.GetVehicleByIdAsync(id);
        if (vehicle is null) return NotFound();
        await PopulateOwnerDropdown(vehicle.OwnerId);
        return View(vehicle);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Vehicle vehicle)
    {
        if (id != vehicle.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await PopulateOwnerDropdown(vehicle.OwnerId);
            return View(vehicle);
        }
        await _vehicleService.UpdateVehicleAsync(vehicle);
        TempData["Success"] = "Vehicle updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var vehicle = await _vehicleService.GetVehicleByIdAsync(id);
        if (vehicle is null) return NotFound();
        return View(vehicle);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _vehicleService.DeleteVehicleAsync(id);
        TempData["Success"] = "Vehicle deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateOwnerDropdown(int? selectedId = null)
    {
        var drivers = await _driverService.GetAllDriversAsync();
        ViewBag.Owners = new SelectList(drivers, "Id", "FullName", selectedId);
    }
}
