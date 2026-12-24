using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public sealed class ServiceRepository
{
    private readonly AppDbContext _db;

    public ServiceRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<ServiceListModel> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, bool? isActive)
    {
        var query = BuildQuery(isActive);
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(service => service.Name)
            .ThenBy(service => service.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(Project())
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(List<ServiceListModel> Items, int TotalCount)> SearchAsync(
        string searchTerm, int page, int pageSize, bool? isActive)
    {
        var term = searchTerm.Trim();
        var query = BuildQuery(isActive).Where(service => service.Name.Contains(term));
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(service => service.Name)
            .ThenBy(service => service.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(Project())
            .ToListAsync();

        return (items, totalCount);
    }

    public Task<ServiceListModel?> GetByIdAsync(int id)
    {
        return _db.Services
            .AsNoTracking()
            .Where(service => service.Id == id)
            .Select(Project())
            .FirstOrDefaultAsync();
    }

    public Task<Service?> GetByIdForUpdateAsync(int id)
    {
        return _db.Services.FirstOrDefaultAsync(service => service.Id == id);
    }

    public Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var query = _db.Services
            .AsNoTracking()
            .Where(service => service.Name == name);

        if (excludeId.HasValue)
            query = query.Where(service => service.Id != excludeId.Value);

        return query.AnyAsync();
    }

    public async Task CreateAsync(Service service)
    {
        await _db.Services.AddAsync(service);
        await _db.SaveChangesAsync();
    }

    public async Task<(int TotalServices, int ActiveServices, int InactiveServices)> GetStatisticsAsync()
    {
        var stats = await _db.Services
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(group => new
            {
                TotalServices = group.Count(),
                ActiveServices = group.Count(service => service.IsActive),
                InactiveServices = group.Count(service => !service.IsActive)
            })
            .FirstOrDefaultAsync();

        return stats is null
            ? (0, 0, 0)
            : (stats.TotalServices, stats.ActiveServices, stats.InactiveServices);
    }

    public Task SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }

    private IQueryable<Service> BuildQuery(bool? isActive)
    {
        var query = _db.Services.AsNoTracking();
        return isActive.HasValue
            ? query.Where(service => service.IsActive == isActive.Value)
            : query;
    }

    private static System.Linq.Expressions.Expression<Func<Service, ServiceListModel>> Project()
    {
        return service => new ServiceListModel
        {
            Id = service.Id,
            Name = service.Name,
            Price = service.Price,
            StandardLaborHours = service.StandardLaborHours,
            IsActive = service.IsActive,
            CreatedAt = service.CreatedAt,
            UpdatedAt = service.UpdatedAt
        };
    }


    public async Task<int> CountExistingServicesAsync(List<int> serviceIds)
    {
        return await _db.Services
            .AsNoTracking()
            .Where(service => serviceIds.Contains(service.Id) && service.IsActive)
            .CountAsync();
    }

    public async Task<Dictionary<int, decimal>> GetServicesUnitPricesAsync(List<int> serviceIds)
    {
        return await _db.Services
            .AsNoTracking()
            .Where(service => serviceIds.Contains(service.Id) && service.IsActive)
            .ToDictionaryAsync(service => service.Id, service => service.Price);
    }
}
