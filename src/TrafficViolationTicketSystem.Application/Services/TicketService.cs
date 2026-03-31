using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Application.Services;

public class TicketService
{
    private readonly IUnitOfWork _unitOfWork;

    public TicketService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Ticket>> GetAllTicketsAsync()
        => await _unitOfWork.Tickets.GetTicketsWithDetailsAsync();

    public async Task<Ticket?> GetTicketByIdAsync(int id)
        => await _unitOfWork.Tickets.GetTicketWithDetailsAsync(id);

    public async Task<IEnumerable<Ticket>> GetTicketsByDriverAsync(int driverId)
        => await _unitOfWork.Tickets.GetByDriverIdAsync(driverId);

    public async Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(TicketStatus status)
        => await _unitOfWork.Tickets.GetByStatusAsync(status);

    public async Task CreateTicketAsync(Ticket ticket)
    {
        ticket.TicketNumber = await GenerateTicketNumberAsync();
        ticket.IssuedAt = DateTime.UtcNow;
        await _unitOfWork.Tickets.AddAsync(ticket);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateTicketAsync(Ticket ticket)
    {
        _unitOfWork.Tickets.Update(ticket);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteTicketAsync(int id)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(id);
        if (ticket is not null)
        {
            _unitOfWork.Tickets.Remove(ticket);
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task MarkAsPaidAsync(int id)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(id);
        if (ticket is not null && ticket.Status == TicketStatus.Unpaid)
        {
            ticket.Status = TicketStatus.Paid;
            ticket.PaidAt = DateTime.UtcNow;
            _unitOfWork.Tickets.Update(ticket);
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        return new DashboardStats
        {
            TotalTickets = (await _unitOfWork.Tickets.GetAllAsync()).Count(),
            UnpaidTickets = await _unitOfWork.Tickets.CountByStatusAsync(TicketStatus.Unpaid),
            PaidTickets = await _unitOfWork.Tickets.CountByStatusAsync(TicketStatus.Paid),
            AppealedTickets = await _unitOfWork.Tickets.CountByStatusAsync(TicketStatus.Appealed),
            TotalDrivers = (await _unitOfWork.Drivers.GetAllAsync()).Count(),
            TotalVehicles = (await _unitOfWork.Vehicles.GetAllAsync()).Count(),
            TotalFines = await _unitOfWork.Tickets.GetTotalFinesAsync(),
            CollectedFines = await _unitOfWork.Tickets.GetCollectedFinesAsync()
        };
    }

    private async Task<string> GenerateTicketNumberAsync()
    {
        var count = (await _unitOfWork.Tickets.GetAllAsync()).Count() + 1;
        return $"TKT-{DateTime.Now.Year}-{count:D5}";
    }
}

public class DashboardStats
{
    public int TotalTickets { get; set; }
    public int UnpaidTickets { get; set; }
    public int PaidTickets { get; set; }
    public int AppealedTickets { get; set; }
    public int TotalDrivers { get; set; }
    public int TotalVehicles { get; set; }
    public decimal TotalFines { get; set; }
    public decimal CollectedFines { get; set; }
}
