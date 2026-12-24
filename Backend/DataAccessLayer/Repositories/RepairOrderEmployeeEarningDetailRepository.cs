using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public sealed class RepairOrderEmployeeEarningDetailRepository
{
    private readonly AppDbContext _db;

    public RepairOrderEmployeeEarningDetailRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<bool> EarningExistsAsync(int earningId)
    {
        return _db.RepairOrderEmployeeEarnings.AsNoTracking()
            .AnyAsync(earning => earning.Id == earningId);
    }

    public Task<List<RepairOrderEmployeeEarningDetail>> GetByEarningIdAsync(int earningId)
    {
        return _db.RepairOrderEmployeeEarningDetails.AsNoTracking()
            .Where(detail => detail.RepairOrderEmployeeEarningId == earningId)
            .OrderBy(detail => detail.Id)
            .ToListAsync();
    }

    public async Task<bool> CreateAsync(RepairOrderEmployeeEarningDetail detail)
    {
        await _db.RepairOrderEmployeeEarningDetails.AddAsync(detail);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task CreateAsync(List<RepairOrderEmployeeEarningDetail> details)
    {
        await _db.RepairOrderEmployeeEarningDetails.AddRangeAsync(details);
        await _db.SaveChangesAsync();
    }
}
