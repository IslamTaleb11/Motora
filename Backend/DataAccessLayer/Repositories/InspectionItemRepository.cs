using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public sealed class InspectionItemRepository
{
    private readonly AppDbContext _db;

    public InspectionItemRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<InspectionItemListModel> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, bool? isActive)
    {
        var query = BuildQuery(isActive);
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(item => item.Name)
            .ThenBy(item => item.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(Project())
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(List<InspectionItemListModel> Items, int TotalCount)> SearchAsync(
        string searchTerm, int page, int pageSize, bool? isActive)
    {
        var term = searchTerm.Trim();
        var query = BuildQuery(isActive).Where(item => item.Name.Contains(term));
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(item => item.Name)
            .ThenBy(item => item.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(Project())
            .ToListAsync();

        return (items, totalCount);
    }

    public Task<InspectionItemListModel?> GetByIdAsync(int id)
    {
        return _db.InspectionItems
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(Project())
            .FirstOrDefaultAsync();
    }

    public Task<InspectionItem?> GetByIdForUpdateAsync(int id)
    {
        return _db.InspectionItems.FirstOrDefaultAsync(item => item.Id == id);
    }

    public Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var query = _db.InspectionItems
            .AsNoTracking()
            .Where(item => item.Name == name);

        if (excludeId.HasValue)
            query = query.Where(item => item.Id != excludeId.Value);

        return query.AnyAsync();
    }

    public async Task CreateAsync(InspectionItem item)
    {
        await _db.InspectionItems.AddAsync(item);
        await _db.SaveChangesAsync();
    }

    public Task SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }

    private IQueryable<InspectionItem> BuildQuery(bool? isActive)
    {
        var query = _db.InspectionItems.AsNoTracking();
        return isActive.HasValue
            ? query.Where(item => item.IsActive == isActive.Value)
            : query;
    }

    private static System.Linq.Expressions.Expression<Func<InspectionItem, InspectionItemListModel>> Project()
    {
        return item => new InspectionItemListModel
        {
            Id = item.Id,
            Name = item.Name,
            IsActive = item.IsActive
        };
    }


    public async Task<int> CountExistingItemsAsync(List<int> ids)
    {
        return await _db.InspectionItems.AsNoTracking().Where(i => i.IsActive)
            .CountAsync(i => ids.Contains(i.Id));
    }
}
