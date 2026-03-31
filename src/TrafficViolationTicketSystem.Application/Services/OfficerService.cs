using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Application.Services;

public class OfficerService
{
    private readonly IUnitOfWork _unitOfWork;

    public OfficerService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Officer>> GetAllOfficersAsync()
        => await _unitOfWork.Officers.GetAllAsync();

    public async Task<Officer?> GetOfficerByIdAsync(int id)
        => await _unitOfWork.Officers.GetByIdAsync(id);

    public async Task CreateOfficerAsync(Officer officer)
    {
        await _unitOfWork.Officers.AddAsync(officer);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateOfficerAsync(Officer officer)
    {
        _unitOfWork.Officers.Update(officer);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteOfficerAsync(int id)
    {
        var officer = await _unitOfWork.Officers.GetByIdAsync(id);
        if (officer is not null)
        {
            _unitOfWork.Officers.Remove(officer);
            await _unitOfWork.CompleteAsync();
        }
    }
}
