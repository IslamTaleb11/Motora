using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public class SupplierRepository
{
    private readonly AppDbContext _db;

    public SupplierRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<Supplier> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, string? searchTerm, SupplierFilterEnum.SupplierFilter status)
    {
        var query = BuildQuery(searchTerm, status);

        // Counting the filtered query keeps the total independent of the current page.
        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<List<Supplier>> GetAllAsync()
    {
        return await _db.Suppliers
            .AsNoTracking()
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.Id)
            .ToListAsync();
    }

    public async Task<int> CountAsync(SupplierFilterEnum.SupplierFilter status)
    {
        return await BuildQuery(null, status).CountAsync();
    }

    public async Task<(int Total, int Active, int Inactive)> GetCountsAsync()
    {
        var total = await _db.Suppliers.CountAsync();
        var active = await _db.Suppliers.CountAsync(s => s.IsActive);
        var inactive = await _db.Suppliers.CountAsync(s => !s.IsActive);

        return (total, active, inactive);
    }

    public async Task<Supplier?> GetByIdAsync(int id)
    {
        return await _db.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    // Tracked lookup for updates; the caller mutates the entity and calls UpdateAsync.
    public async Task<Supplier?> GetByIdForUpdateAsync(int id)
    {
        return await _db.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<bool> TaxNumberExistsAsync(string taxNumber, int? excludeId = null)
    {
        var query = _db.Suppliers
            .AsNoTracking()
            .Where(s => s.TaxNumber == taxNumber);

        if (excludeId.HasValue)
            query = query.Where(s => s.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<int> CreateAsync(Supplier supplier)
    {
        await _db.Suppliers.AddAsync(supplier);
        await _db.SaveChangesAsync();
        return supplier.Id;
    }

    public async Task<bool> UpdateAsync(Supplier supplier)
    {
        // The supplier is tracked by GetByIdForUpdateAsync, so SaveChanges writes only the properties
        // the caller actually changed. CreatedAt and IsActive can never be overwritten here.
        await _db.SaveChangesAsync();
        return true;
    }

    // Flips IsActive and reports whether the row actually changed, so callers can skip no-op writes.
    public async Task<(bool Found, bool Changed)> SetActiveAsync(int id, bool isActive)
    {
        var supplier = await _db.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
        if (supplier is null) return (false, false);
        if (supplier.IsActive == isActive) return (true, false);

        supplier.IsActive = isActive;
        supplier.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, true);
    }

    private IQueryable<Supplier> BuildQuery(string? searchTerm, SupplierFilterEnum.SupplierFilter status)
    {
        var query = _db.Suppliers.AsNoTracking().AsQueryable();

        if (status == SupplierFilterEnum.SupplierFilter.Active)
        {
            query = query.Where(s => s.IsActive);
        }
        else if (status == SupplierFilterEnum.SupplierFilter.Inactive)
        {
            query = query.Where(s => !s.IsActive);
        }

        // The database collation is case-insensitive, so Contains matches regardless of casing.
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(s =>
                s.Name.Contains(term) ||
                s.Phone.Contains(term) ||
                (s.Email != null && s.Email.Contains(term)) ||
                (s.TaxNumber != null && s.TaxNumber.Contains(term)));
        }

        return query;
    }
}
