using System.ComponentModel.DataAnnotations;

namespace TrafficViolationTicketSystem.Domain.Entities;

public class Driver
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string LicenseNumber { get; set; } = string.Empty;

    [Required]
    public DateOnly DateOfBirth { get; set; }

    [Required, MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(50)]
    public string NationalId { get; set; } = string.Empty;

    public LicenseCategory LicenseCategory { get; set; }

    public DateOnly LicenseExpiryDate { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}

public enum LicenseCategory
{
    A,
    B,
    C,
    D,
    E
}
