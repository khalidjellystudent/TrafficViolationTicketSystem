using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Domain.Entities;

namespace TrafficViolationTicketSystem.Application.Services;

public class ViolationTypeService
{
    private readonly IUnitOfWork _unitOfWork;

    public ViolationTypeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ViolationType>> GetAllAsync()
        => await _unitOfWork.ViolationTypes.GetAllAsync();

    public async Task<ViolationType?> GetByIdAsync(int id)
        => await _unitOfWork.ViolationTypes.GetByIdAsync(id);

    public async Task CreateAsync(ViolationType violationType)
    {
        await _unitOfWork.ViolationTypes.AddAsync(violationType);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateAsync(ViolationType violationType)
    {
        _unitOfWork.ViolationTypes.Update(violationType);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var violationType = await _unitOfWork.ViolationTypes.GetByIdAsync(id);
        if (violationType is not null)
        {
            _unitOfWork.ViolationTypes.Remove(violationType);
            await _unitOfWork.CompleteAsync();
        }
    }
}
