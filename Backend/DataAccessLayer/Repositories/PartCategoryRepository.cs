using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public class PartCategoryRepository
{
    private readonly AppDbContext _db;

    public PartCategoryRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<PartCategory> Items, int TotalCount)> GetActivePagedAsync(
        int pageNumber, int pageSize, string? searchTerm)
    {
        var query = _db.PartCategories
            .AsNoTracking()
            .Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(c => c.Name.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<PartCategory?> GetActiveByIdAsync(int id)
    {
        return await _db.PartCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
    }

    public async Task<PartCategory?> GetByIdForUpdateAsync(int id)
    {
        return await _db.PartCategories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> ActiveNameExistsAsync(string name, int? excludeId = null)
    {
        var query = _db.PartCategories
            .AsNoTracking()
            .Where(c => c.IsActive && c.Name == name);

        if (excludeId.HasValue)
            query = query.Where(c => c.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<bool> NameExistsAsync(string name)
    {
        return await _db.PartCategories
            .AsNoTracking()
            .AnyAsync(c => c.Name == name && c.IsActive);
    }

    public async Task<int> CreateAsync(PartCategory category)
    {
        await _db.PartCategories.AddAsync(category);
        await _db.SaveChangesAsync();
        return category.Id;
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}