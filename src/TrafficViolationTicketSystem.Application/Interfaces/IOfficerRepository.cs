using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Application.Interfaces;

public interface IOfficerRepository : IRepository<Officer>
{
    Task<Officer?> GetByBadgeNumberAsync(string badgeNumber);
}
