using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Infrastructure.Data;
using TrafficViolationTicketSystem.Infrastructure.Repositories;

namespace TrafficViolationTicketSystem.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private bool _disposed;

    public IDriverRepository Drivers { get; }
    public IVehicleRepository Vehicles { get; }
    public ITicketRepository Tickets { get; }
    public IViolationTypeRepository ViolationTypes { get; }
    public IOfficerRepository Officers { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Drivers = new DriverRepository(context);
        Vehicles = new VehicleRepository(context);
        Tickets = new TicketRepository(context);
        ViolationTypes = new ViolationTypeRepository(context);
        Officers = new OfficerRepository(context);
    }

    public async Task<int> CompleteAsync()
        => await _context.SaveChangesAsync();

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();
        }
        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
