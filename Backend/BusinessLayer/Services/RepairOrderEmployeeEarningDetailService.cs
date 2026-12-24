using BusinessLayer.DTOs.RepairOrders;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;

namespace BusinessLayer.Services;

public sealed class RepairOrderEmployeeEarningDetailService
{
    private readonly RepairOrderEmployeeEarningDetailRepository _repository;

    public RepairOrderEmployeeEarningDetailService(
        RepairOrderEmployeeEarningDetailRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<RepairOrderEmployeeEarningDetail>> GetByEarningIdAsync(int earningId)
    {
        return await _repository.GetByEarningIdAsync(earningId);
    }

    public async Task<bool> CreateAsync(
        int earningId,
        CreateRepairOrderEmployeeEarningDetailDTO request,
        bool isActive = true)
    {
        if (request.Quantity <= 0 || request.Rate < 0 || request.Amount < 0 ||
            !await _repository.EarningExistsAsync(earningId))
        {
            return false;
        }

        var detail = new RepairOrderEmployeeEarningDetail
        {
            RepairOrderEmployeeEarningId = earningId,
            EarningType = request.EarningType,
            Description = request.Description,
            Quantity = decimal.Round(request.Quantity, 2),
            Rate = decimal.Round(request.Rate, 4),
            Amount = decimal.Round(request.Amount, 2),
            CreatedAt = DateTime.UtcNow,
            IsActive = isActive
        };

        return await _repository.CreateAsync(detail);
    }
}
