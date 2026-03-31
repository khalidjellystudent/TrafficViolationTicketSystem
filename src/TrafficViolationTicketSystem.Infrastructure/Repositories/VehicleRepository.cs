using Microsoft.EntityFrameworkCore;
using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Domain.Entities;
using TrafficViolationTicketSystem.Infrastructure.Data;

namespace TrafficViolationTicketSystem.Infrastructure.Repositories;

public class VehicleRepository : Repository<Vehicle>, IVehicleRepository
{
    public VehicleRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Vehicle?> GetByLicensePlateAsync(string licensePlate)
        => await _dbSet.Include(v => v.Owner)
                       .FirstOrDefaultAsync(v => v.LicensePlate == licensePlate);

    public async Task<IEnumerable<Vehicle>> GetByOwnerIdAsync(int ownerId)
        => await _dbSet.Include(v => v.Owner)
                       .Where(v => v.OwnerId == ownerId)
                       .ToListAsync();

    public override async Task<IEnumerable<Vehicle>> GetAllAsync()
        => await _dbSet.Include(v => v.Owner).ToListAsync();

    public override async Task<Vehicle?> GetByIdAsync(int id)
        => await _dbSet.Include(v => v.Owner).FirstOrDefaultAsync(v => v.Id == id);
}
