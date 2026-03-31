using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Application.Interfaces;

public interface IViolationTypeRepository : IRepository<ViolationType>
{
    Task<IEnumerable<ViolationType>> GetBySeverityAsync(ViolationSeverity severity);
}
