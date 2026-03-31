using Microsoft.EntityFrameworkCore;
using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Domain.Entities;
using TrafficViolationTicketSystem.Infrastructure.Data;

namespace TrafficViolationTicketSystem.Infrastructure.Repositories;

public class ViolationTypeRepository : Repository<ViolationType>, IViolationTypeRepository
{
    public ViolationTypeRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<ViolationType>> GetBySeverityAsync(ViolationSeverity severity)
        => await _dbSet.Where(v => v.Severity == severity).ToListAsync();
}
