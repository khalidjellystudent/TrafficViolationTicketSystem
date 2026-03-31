using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TrafficViolationTicketSystem.Application.Services;
using TrafficViolationTicketSystem.Web.Models;

namespace TrafficViolationTicketSystem.Web.Controllers;

public class HomeController : Controller
{
    private readonly TicketService _ticketService;

    public HomeController(TicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public async Task<IActionResult> Index()
    {
        var stats = await _ticketService.GetDashboardStatsAsync();
        return View(stats);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
