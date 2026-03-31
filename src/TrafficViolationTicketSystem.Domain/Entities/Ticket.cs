using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrafficViolationTicketSystem.Domain.Entities;

public class Ticket
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string TicketNumber { get; set; } = string.Empty;

    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(200)]
    public string Location { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    public TicketStatus Status { get; set; } = TicketStatus.Unpaid;

    [Column(TypeName = "decimal(10,2)")]
    public decimal FineAmount { get; set; }

    public DateTime? PaidAt { get; set; }

    // Foreign keys
    public int DriverId { get; set; }
    public Driver Driver { get; set; } = null!;

    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public int ViolationTypeId { get; set; }
    public ViolationType ViolationType { get; set; } = null!;

    public int OfficerId { get; set; }
    public Officer Officer { get; set; } = null!;
}

public enum TicketStatus
{
    Unpaid,
    Paid,
    Appealed,
    Cancelled
}
