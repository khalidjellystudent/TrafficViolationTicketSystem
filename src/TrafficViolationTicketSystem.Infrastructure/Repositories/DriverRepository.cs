using Microsoft.EntityFrameworkCore;
using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Domain.Entities;
using TrafficViolationTicketSystem.Infrastructure.Data;

namespace TrafficViolationTicketSystem.Infrastructure.Repositories;

public class DriverRepository : Repository<Driver>, IDriverRepository
{
    public DriverRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Driver?> GetByLicenseNumberAsync(string licenseNumber)
        => await _dbSet.FirstOrDefaultAsync(d => d.LicenseNumber == licenseNumber);

    public async Task<IEnumerable<Driver>> SearchAsync(string searchTerm)
    {
        var lower = searchTerm.ToLower();
        return await _dbSet
            .Where(d => d.FullName.ToLower().Contains(lower)
                     || d.LicenseNumber.ToLower().Contains(lower)
                     || d.NationalId.ToLower().Contains(lower))
            .ToListAsync();
    }
}
