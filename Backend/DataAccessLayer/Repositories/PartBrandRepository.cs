using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public class PartBrandRepository
{
    private readonly AppDbContext _db;

    public PartBrandRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<PartBrand> Items, int TotalCount)> GetActivePagedAsync(
        int pageNumber, int pageSize, string? searchTerm)
    {
        var query = _db.PartBrands
            .AsNoTracking()
            .Where(b => b.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(b => b.Name.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(b => b.Name)
            .ThenBy(b => b.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<List<PartBrand>> GetActiveForExportAsync(string? searchTerm)
    {
        var query = _db.PartBrands
            .AsNoTracking()
            .Where(b => b.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(b => b.Name.Contains(term));
        }

        return await query
            .OrderBy(b => b.Name)
            .ThenBy(b => b.Id)
            .ToListAsync();
    }

    public async Task<PartBrand?> GetActiveByIdAsync(int id)
    {
        return await _db.PartBrands
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id && b.IsActive);
    }

    public async Task<PartBrand?> GetByIdForUpdateAsync(int id)
    {
        return await _db.PartBrands.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<bool> ActiveNameExistsAsync(string name, int? excludeId = null)
    {
        var query = _db.PartBrands
            .AsNoTracking()
            .Where(b => b.IsActive && b.Name == name);

        if (excludeId.HasValue)
            query = query.Where(b => b.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<int> CreateAsync(PartBrand brand)
    {
        await _db.PartBrands.AddAsync(brand);
        await _db.SaveChangesAsync();
        return brand.Id;
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}