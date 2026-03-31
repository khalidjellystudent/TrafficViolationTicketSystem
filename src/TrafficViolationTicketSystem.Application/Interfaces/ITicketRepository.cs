using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Application.Interfaces;

public interface ITicketRepository : IRepository<Ticket>
{
    Task<Ticket?> GetByTicketNumberAsync(string ticketNumber);
    Task<IEnumerable<Ticket>> GetByDriverIdAsync(int driverId);
    Task<IEnumerable<Ticket>> GetByStatusAsync(TicketStatus status);
    Task<IEnumerable<Ticket>> GetTicketsWithDetailsAsync();
    Task<Ticket?> GetTicketWithDetailsAsync(int id);
    Task<int> CountByStatusAsync(TicketStatus status);
    Task<decimal> GetTotalFinesAsync();
    Task<decimal> GetCollectedFinesAsync();
}
