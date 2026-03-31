using Microsoft.EntityFrameworkCore;
using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Domain.Entities;
using TrafficViolationTicketSystem.Infrastructure.Data;

namespace TrafficViolationTicketSystem.Infrastructure.Repositories;

public class TicketRepository : Repository<Ticket>, ITicketRepository
{
    public TicketRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Ticket?> GetByTicketNumberAsync(string ticketNumber)
        => await _dbSet.Include(t => t.Driver)
                       .Include(t => t.Vehicle)
                       .Include(t => t.ViolationType)
                       .Include(t => t.Officer)
                       .FirstOrDefaultAsync(t => t.TicketNumber == ticketNumber);

    public async Task<IEnumerable<Ticket>> GetByDriverIdAsync(int driverId)
        => await _dbSet.Include(t => t.Driver)
                       .Include(t => t.Vehicle)
                       .Include(t => t.ViolationType)
                       .Include(t => t.Officer)
                       .Where(t => t.DriverId == driverId)
                       .OrderByDescending(t => t.IssuedAt)
                       .ToListAsync();

    public async Task<IEnumerable<Ticket>> GetByStatusAsync(TicketStatus status)
        => await _dbSet.Include(t => t.Driver)
                       .Include(t => t.Vehicle)
                       .Include(t => t.ViolationType)
                       .Include(t => t.Officer)
                       .Where(t => t.Status == status)
                       .OrderByDescending(t => t.IssuedAt)
                       .ToListAsync();

    public async Task<IEnumerable<Ticket>> GetTicketsWithDetailsAsync()
        => await _dbSet.Include(t => t.Driver)
                       .Include(t => t.Vehicle)
                       .Include(t => t.ViolationType)
                       .Include(t => t.Officer)
                       .OrderByDescending(t => t.IssuedAt)
                       .ToListAsync();

    public async Task<Ticket?> GetTicketWithDetailsAsync(int id)
        => await _dbSet.Include(t => t.Driver)
                       .Include(t => t.Vehicle)
                       .Include(t => t.ViolationType)
                       .Include(t => t.Officer)
                       .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<int> CountByStatusAsync(TicketStatus status)
        => await _dbSet.CountAsync(t => t.Status == status);

    public async Task<decimal> GetTotalFinesAsync()
    {
        var amounts = await _dbSet.Select(t => t.FineAmount).ToListAsync();
        return amounts.Sum();
    }

    public async Task<decimal> GetCollectedFinesAsync()
    {
        var amounts = await _dbSet
            .Where(t => t.Status == TicketStatus.Paid)
            .Select(t => t.FineAmount)
            .ToListAsync();
        return amounts.Sum();
    }
}
