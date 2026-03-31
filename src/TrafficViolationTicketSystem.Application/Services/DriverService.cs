using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Application.Services;

public class DriverService
{
    private readonly IUnitOfWork _unitOfWork;

    public DriverService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Driver>> GetAllDriversAsync()
        => await _unitOfWork.Drivers.GetAllAsync();

    public async Task<Driver?> GetDriverByIdAsync(int id)
        => await _unitOfWork.Drivers.GetByIdAsync(id);

    public async Task<Driver?> GetDriverByLicenseAsync(string licenseNumber)
        => await _unitOfWork.Drivers.GetByLicenseNumberAsync(licenseNumber);

    public async Task<IEnumerable<Driver>> SearchDriversAsync(string searchTerm)
        => await _unitOfWork.Drivers.SearchAsync(searchTerm);

    public async Task CreateDriverAsync(Driver driver)
    {
        await _unitOfWork.Drivers.AddAsync(driver);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateDriverAsync(Driver driver)
    {
        _unitOfWork.Drivers.Update(driver);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteDriverAsync(int id)
    {
        var driver = await _unitOfWork.Drivers.GetByIdAsync(id);
        if (driver is not null)
        {
            _unitOfWork.Drivers.Remove(driver);
            await _unitOfWork.CompleteAsync();
        }
    }
}
