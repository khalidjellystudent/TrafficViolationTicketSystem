using System.ComponentModel.DataAnnotations;

namespace TrafficViolationTicketSystem.Domain.Entities;

public class Vehicle
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string LicensePlate { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Make { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    [MaxLength(30)]
    public string Color { get; set; } = string.Empty;

    public VehicleType VehicleType { get; set; }

    public int OwnerId { get; set; }
    public Driver Owner { get; set; } = null!;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}

public enum VehicleType
{
    Car,
    Motorcycle,
    Truck,
    Bus,
    Van
}
