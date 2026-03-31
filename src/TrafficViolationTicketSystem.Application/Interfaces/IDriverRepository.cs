using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Application.Interfaces;

public interface IDriverRepository : IRepository<Driver>
{
    Task<Driver?> GetByLicenseNumberAsync(string licenseNumber);
    Task<IEnumerable<Driver>> SearchAsync(string searchTerm);
}
