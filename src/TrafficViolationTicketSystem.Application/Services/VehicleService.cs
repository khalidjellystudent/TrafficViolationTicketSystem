using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Application.Services;

public class VehicleService
{
    private readonly IUnitOfWork _unitOfWork;

    public VehicleService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Vehicle>> GetAllVehiclesAsync()
        => await _unitOfWork.Vehicles.GetAllAsync();

    public async Task<Vehicle?> GetVehicleByIdAsync(int id)
        => await _unitOfWork.Vehicles.GetByIdAsync(id);

    public async Task<Vehicle?> GetByLicensePlateAsync(string licensePlate)
        => await _unitOfWork.Vehicles.GetByLicensePlateAsync(licensePlate);

    public async Task<IEnumerable<Vehicle>> GetVehiclesByOwnerAsync(int ownerId)
        => await _unitOfWork.Vehicles.GetByOwnerIdAsync(ownerId);

    public async Task CreateVehicleAsync(Vehicle vehicle)
    {
        await _unitOfWork.Vehicles.AddAsync(vehicle);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateVehicleAsync(Vehicle vehicle)
    {
        _unitOfWork.Vehicles.Update(vehicle);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteVehicleAsync(int id)
    {
        var vehicle = await _unitOfWork.Vehicles.GetByIdAsync(id);
        if (vehicle is not null)
        {
            _unitOfWork.Vehicles.Remove(vehicle);
            await _unitOfWork.CompleteAsync();
        }
    }
}
