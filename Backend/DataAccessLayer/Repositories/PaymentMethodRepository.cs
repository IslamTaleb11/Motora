using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public class PaymentMethodRepository
{
    private readonly AppDbContext _db;

    public PaymentMethodRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<PaymentMethod>> GetAllAsync(bool? isActive)
    {
        var query = _db.PaymentMethods.AsNoTracking();

        if (isActive.HasValue)
            query = query.Where(pm => pm.IsActive == isActive.Value);

        return await query
            .OrderBy(pm => pm.Name)
            .ThenBy(pm => pm.Id)
            .ToListAsync();
    }

    public async Task<List<PaymentMethod>> GetActiveAsync()
    {
        return await _db.PaymentMethods
            .AsNoTracking()
            .Where(pm => pm.IsActive)
            .OrderBy(pm => pm.Name)
            .ThenBy(pm => pm.Id)
            .ToListAsync();
    }

    public async Task<PaymentMethod?> GetByIdAsync(int id)
    {
        return await _db.PaymentMethods
            .AsNoTracking()
            .FirstOrDefaultAsync(pm => pm.Id == id);
    }

    public async Task<PaymentMethod?> GetByIdForUpdateAsync(int id)
    {
        return await _db.PaymentMethods.FirstOrDefaultAsync(pm => pm.Id == id);
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var normalizedName = name.ToLower();
        var query = _db.PaymentMethods
            .AsNoTracking()
            .Where(pm => pm.Name.ToLower() == normalizedName);

        if (excludeId.HasValue)
            query = query.Where(pm => pm.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<int> CreateAsync(PaymentMethod paymentMethod)
    {
        await _db.PaymentMethods.AddAsync(paymentMethod);
        await _db.SaveChangesAsync();
        return paymentMethod.Id;
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task<(int Total, int Active, int Inactive)> GetStatisticsAsync()
    {
        var total = await _db.PaymentMethods.AsNoTracking().CountAsync();
        var active = await _db.PaymentMethods.AsNoTracking().CountAsync(pm => pm.IsActive);
        return (total, active, total - active);
    }
}
