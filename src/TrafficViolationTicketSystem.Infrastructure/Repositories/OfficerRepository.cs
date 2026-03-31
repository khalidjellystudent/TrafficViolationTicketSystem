using Microsoft.EntityFrameworkCore;
using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Domain.Entities;
using TrafficViolationTicketSystem.Infrastructure.Data;

namespace TrafficViolationTicketSystem.Infrastructure.Repositories;

public class OfficerRepository : Repository<Officer>, IOfficerRepository
{
    public OfficerRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Officer?> GetByBadgeNumberAsync(string badgeNumber)
        => await _dbSet.FirstOrDefaultAsync(o => o.BadgeNumber == badgeNumber);
}
