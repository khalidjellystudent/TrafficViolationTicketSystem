using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrafficViolationTicketSystem.Application.Services;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Web.Controllers;

public class TicketsController : Controller
{
    private readonly TicketService _ticketService;
    private readonly DriverService _driverService;
    private readonly VehicleService _vehicleService;
    private readonly ViolationTypeService _violationTypeService;
    private readonly OfficerService _officerService;

    public TicketsController(
        TicketService ticketService,
        DriverService driverService,
        VehicleService vehicleService,
        ViolationTypeService violationTypeService,
        OfficerService officerService)
    {
        _ticketService = ticketService;
        _driverService = driverService;
        _vehicleService = vehicleService;
        _violationTypeService = violationTypeService;
        _officerService = officerService;
    }

    public async Task<IActionResult> Index(string? status)
    {
        IEnumerable<Ticket> tickets;
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TicketStatus>(status, out var ticketStatus))
        {
            tickets = await _ticketService.GetTicketsByStatusAsync(ticketStatus);
            ViewBag.StatusFilter = status;
        }
        else
        {
            tickets = await _ticketService.GetAllTicketsAsync();
        }
        return View(tickets);
    }

    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket is null) return NotFound();
        return View(ticket);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdowns();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ticket ticket)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(ticket);
            return View(ticket);
        }

        // Set fine amount from violation type
        var violationType = await _violationTypeService.GetByIdAsync(ticket.ViolationTypeId);
        if (violationType is not null)
            ticket.FineAmount = violationType.FineAmount;

        await _ticketService.CreateTicketAsync(ticket);
        TempData["Success"] = $"Ticket {ticket.TicketNumber} issued successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket is null) return NotFound();
        await PopulateDropdowns(ticket);
        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Ticket ticket)
    {
        if (id != ticket.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(ticket);
            return View(ticket);
        }
        await _ticketService.UpdateTicketAsync(ticket);
        TempData["Success"] = "Ticket updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket is null) return NotFound();
        return View(ticket);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _ticketService.DeleteTicketAsync(id);
        TempData["Success"] = "Ticket deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsPaid(int id)
    {
        await _ticketService.MarkAsPaidAsync(id);
        TempData["Success"] = "Ticket marked as paid.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateDropdowns(Ticket? ticket = null)
    {
        var drivers = await _driverService.GetAllDriversAsync();
        var vehicles = await _vehicleService.GetAllVehiclesAsync();
        var violationTypes = await _violationTypeService.GetAllAsync();
        var officers = await _officerService.GetAllOfficersAsync();

        ViewBag.Drivers = new SelectList(drivers, "Id", "FullName", ticket?.DriverId);
        ViewBag.Vehicles = new SelectList(vehicles, "Id", "LicensePlate", ticket?.VehicleId);
        ViewBag.ViolationTypes = new SelectList(violationTypes, "Id", "Name", ticket?.ViolationTypeId);
        ViewBag.Officers = new SelectList(officers, "Id", "FullName", ticket?.OfficerId);
    }
}
