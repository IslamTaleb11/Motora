using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public class CustomerComplaintRepository
{
    private readonly AppDbContext _db;

    public CustomerComplaintRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> AddAsync(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name)) return 0;

        // ensure unique name
        var exists = await _db.CustomerComplaints.AnyAsync(c => c.Name == name);
        if (exists) return -1;

        try
        {
            var entity = new CustomerComplaint
            {
                Name = name,
                Description = description,
                IsActive = true
            };

            await _db.CustomerComplaints.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity.Id;
        }
        catch
        {
            return 0;
        }
    }

    public async Task<CustomerComplaint?> GetByIdAsync(int id)
    {
        return await _db.CustomerComplaints.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
    }

    public async Task<List<CustomerComplaint>> GetPagedAsync(Shared.Enums.CustomerFilterEnum.CustomerFilter filter, int page, int pageSize)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 20;
        var q = _db.CustomerComplaints.AsNoTracking().AsQueryable();

        // filter by active/inactive
        switch (filter)
        {
            case Shared.Enums.CustomerFilterEnum.CustomerFilter.Active:
                q = q.Where(c => c.IsActive);
                break;
            case Shared.Enums.CustomerFilterEnum.CustomerFilter.Inactive:
                q = q.Where(c => !c.IsActive);
                break;
            default:
                break;
        }

        return await q.OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> CountAsync(string? searchTerm, Shared.Enums.CustomerFilterEnum.CustomerFilter filter)
    {
        var q = _db.CustomerComplaints.AsQueryable();

        switch (filter)
        {
            case Shared.Enums.CustomerFilterEnum.CustomerFilter.Active:
                q = q.Where(c => c.IsActive);
                break;
            case Shared.Enums.CustomerFilterEnum.CustomerFilter.Inactive:
                q = q.Where(c => !c.IsActive);
                break;
            default:
                break;
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lower = searchTerm.ToLower();
            q = q.Where(c => (c.Name ?? string.Empty).ToLower().Contains(lower) || (c.Description ?? string.Empty).ToLower().Contains(lower));
        }

        return await q.CountAsync();
    }

    // Search with paging and return totals (total, active, inactive) for the provided searchTerm
    public async Task<(List<CustomerComplaint> Items, int Total, int Active, int Inactive)> SearchPagedAsync(string searchTerm, int page, int pageSize)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 20;

        var q = _db.CustomerComplaints.AsNoTracking().AsQueryable();

        // searchTerm is required and expected non-empty here
        var lower = searchTerm.ToLower();
        // only search over Name to avoid SQL functions on ntext Description which cause errors
        q = q.Where(c => (c.Name ?? string.Empty).ToLower().Contains(lower));

        var total = await q.CountAsync();
        var active = await q.Where(c => c.IsActive).CountAsync();
        var inactive = await q.Where(c => !c.IsActive).CountAsync();

        var items = await q.OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total, active, inactive);
    }

    // Count breakdown for an optional searchTerm: total, active, inactive
    public async Task<(int Total, int Active, int Inactive)> CountBreakdownAsync(string? searchTerm)
    {
        var q = _db.CustomerComplaints.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lower = searchTerm.ToLower();
            q = q.Where(c => (c.Name ?? string.Empty).ToLower().Contains(lower));
        }

        var total = await q.CountAsync();
        var active = await q.Where(c => c.IsActive).CountAsync();
        var inactive = await q.Where(c => !c.IsActive).CountAsync();

        return (total, active, inactive);
    }

    public async Task<bool> UpdateAsync(int id, string name, string? description)
    {
        var entity = await _db.CustomerComplaints.FindAsync(id);
        if (entity == null || !entity.IsActive) return false;

        if (!string.Equals(entity.Name, name, StringComparison.Ordinal))
        {
            var nameTaken = await _db.CustomerComplaints.AnyAsync(c => c.Name == name && c.Id != id);
            if (nameTaken) return false;
        }

        entity.Name = name;
        entity.Description = description;

        _db.CustomerComplaints.Update(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await SetActiveAsync(id, false);
    }

    public async Task<bool> SetActiveAsync(int id, bool isActive)
    {
        var entity = await _db.CustomerComplaints.FindAsync(id);
        if (entity == null) return false;

        if (entity.IsActive == isActive) return false; // no change

        entity.IsActive = isActive;
        _db.CustomerComplaints.Update(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}
