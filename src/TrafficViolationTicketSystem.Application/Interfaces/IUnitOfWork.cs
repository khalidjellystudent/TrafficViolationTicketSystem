namespace TrafficViolationTicketSystem.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IDriverRepository Drivers { get; }
    IVehicleRepository Vehicles { get; }
    ITicketRepository Tickets { get; }
    IViolationTypeRepository ViolationTypes { get; }
    IOfficerRepository Officers { get; }
    Task<int> CompleteAsync();
}
