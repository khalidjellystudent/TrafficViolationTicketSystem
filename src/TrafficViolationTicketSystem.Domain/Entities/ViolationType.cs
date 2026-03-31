using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrafficViolationTicketSystem.Domain.Entities;

public class ViolationType
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal FineAmount { get; set; }

    public int DemeritPoints { get; set; }

    public ViolationSeverity Severity { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}

public enum ViolationSeverity
{
    Minor,
    Moderate,
    Serious,
    Critical
}
