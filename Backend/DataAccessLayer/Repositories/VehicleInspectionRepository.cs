using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

/// <summary>
/// Data access for vehicle inspections.
/// Filtering lives in one place (BuildFilteredQuery) and is shared by the
/// listing, count and search operations.
/// </summary>
public class VehicleInspectionRepository
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    private readonly AppDbContext _db;

    public VehicleInspectionRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(int Total, int Today, int Awaiting, int InProgress)> GetStatsAsync(
        DateTime todayStartUtc, DateTime tomorrowStartUtc, int? mechanicId = null)
    {
        var today = todayStartUtc;
        var tomorrow = tomorrowStartUtc;
        var pending = (int)InspectionStatusEnum.enStatus.Pending;
        var inProgress = (int)InspectionStatusEnum.enStatus.InProgress;

        var source = _db.VehicleInspections.AsNoTracking();
        if (mechanicId.HasValue)
        {
            var scopedMechanicId = mechanicId.Value;
            source = source.Where(i => i.MechanicId == scopedMechanicId);
        }

        // A single grouped query keeps the dashboard statistics to one round trip;
        // the database returns only the four aggregate values.
        var statsRows = await source
            .Select(i => new
            {
                i.InspectedAt,
                Status = i.Status
            })
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.Count(),
                Today = g.Count(i => i.InspectedAt >= today && i.InspectedAt < tomorrow),
                Awaiting = g.Count(i => i.Status == pending),
                InProgress = g.Count(i => i.Status == inProgress)
            })
            .ToListAsync();

        var stats = statsRows.FirstOrDefault();

        if (stats == null)
            return (0, 0, 0, 0);

        return (stats.Total, stats.Today, stats.Awaiting, stats.InProgress);
    }

    public async Task<bool> VehicleCheckInHasInspectionAsync(int vehicleCheckInId)
    {
        return await _db.VehicleInspections
            .AsNoTracking()
            .AnyAsync(i => i.VehicleCheckInId == vehicleCheckInId);
    }

    public async Task<(List<VehicleInspectionListItemModel> Items, int TotalCount)> GetInspectionsAsync(
        VehicleInspectionFilter filter, int page, int pageSize)
    {
        var query = BuildFilteredQuery(filter);
        return await GetPagedAsync(query, page, pageSize);
    }

    public async Task<(List<VehicleInspectionListItemModel> Items, int TotalCount)> SearchInspectionsAsync(
        string searchTerm, VehicleInspectionFilter filter, int page, int pageSize)
    {
        // A blank term must never degrade into an unfiltered listing.
        if (string.IsNullOrWhiteSpace(searchTerm))
            return (new List<VehicleInspectionListItemModel>(), 0);

        var query = ApplySearch(BuildFilteredQuery(filter), searchTerm);
        return await GetPagedAsync(query, page, pageSize);
    }

    public async Task<int> CountInspectionsAsync(VehicleInspectionFilter filter)
    {
        return await BuildFilteredQuery(filter).CountAsync();
    }

    public async Task<VehicleInspection?> GetByIdAsync(int id)
    {
        return await _db.VehicleInspections
            .AsNoTracking()
            .Include(i => i.VehicleCheckIn)
                .ThenInclude(c => c.Vehicle)
                    .ThenInclude(v => v.Company)
            .Include(i => i.VehicleCheckIn)
                .ThenInclude(c => c.Vehicle)
                    .ThenInclude(v => v.Model)
            .Include(i => i.VehicleCheckIn)
                .ThenInclude(c => c.Customer)
            .Include(i => i.Mechanic)
                .ThenInclude(m => m.User)
                    .ThenInclude(u => u.Person)
            .Include(i => i.VehicleInspectionItems)
                .ThenInclude(item => item.InspectionItem)
            .Include(i => i.VehicleInspectionsParts)
                .ThenInclude(part => part.Part)
            .Include(i => i.VehicleInspectionsServices)
                .ThenInclude(service => service.Service)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<VehicleInspection?> GetForUpdateAsync(int id)
    {
        return await _db.VehicleInspections
            .Include(i => i.VehicleInspectionItems)
            .Include(i => i.VehicleInspectionsParts)
            .Include(i => i.VehicleInspectionsServices)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<bool> UpdateVehicleInspectionAsync(VehicleInspection inspection,
        List<VehicleInspectionItem> items, List<VehicleInspectionsPart> parts,
        List<VehicleInspectionsService> services)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            _db.VehicleInspectionItems.RemoveRange(inspection.VehicleInspectionItems);
            _db.VehicleInspectionsParts.RemoveRange(inspection.VehicleInspectionsParts);
            _db.VehicleInspectionsServices.RemoveRange(inspection.VehicleInspectionsServices);

            inspection.VehicleInspectionItems = items;
            inspection.VehicleInspectionsParts = parts;
            inspection.VehicleInspectionsServices = services;
            inspection.UpdatedAt = DateTime.UtcNow;

            _db.VehicleInspections.Update(inspection);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> UpdateStatusAsync(int id, InspectionStatusEnum.enStatus status)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var inspection = await _db.VehicleInspections.FirstOrDefaultAsync(i => i.Id == id);
            if (inspection == null)
                return false;

            inspection.Status = (int)status;
            inspection.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Single source of truth for the inspection filters.
    /// </summary>
    private IQueryable<VehicleInspection> BuildFilteredQuery(VehicleInspectionFilter filter)
    {
        var query = _db.VehicleInspections.AsNoTracking().AsQueryable();

        if (filter.Status.HasValue)
        {
            var status = (int)filter.Status.Value;
            query = query.Where(i => i.Status == status);
        }

        if (filter.MechanicId.HasValue)
            query = query.Where(i => i.MechanicId == filter.MechanicId.Value);

        if (filter.VehicleCheckInId.HasValue)
            query = query.Where(i => i.VehicleCheckInId == filter.VehicleCheckInId.Value);

        if (filter.Date.HasValue)
        {
            // Single-day filter takes precedence. The public DTOs reject combining
            // Date with a range, so this is only a defensive fallback.
            var dayStart = filter.Date.Value.Date;
            var dayEnd = dayStart.AddDays(1);
            query = query.Where(i => i.InspectedAt >= dayStart && i.InspectedAt < dayEnd);
        }
        else
        {
            if (filter.StartDate.HasValue)
            {
                var start = filter.StartDate.Value.Date;
                query = query.Where(i => i.InspectedAt >= start);
            }

            if (filter.EndDate.HasValue)
            {
                var endExclusive = filter.EndDate.Value.Date.AddDays(1);
                query = query.Where(i => i.InspectedAt < endExclusive);
            }
        }

        return query;
    }

    private IQueryable<VehicleInspection> ApplySearch(IQueryable<VehicleInspection> query, string searchTerm)
    {
        var term = searchTerm.Trim().ToLower();
        int? numericId = int.TryParse(term, out var parsedId) ? parsedId : null;

        return query.Where(i =>
            (i.VehicleCheckIn.Vehicle.PlateNumber ?? string.Empty).ToLower().Contains(term) ||
            (i.VehicleCheckIn.Vehicle.Company.CompanyName ?? string.Empty).ToLower().Contains(term) ||
            (i.VehicleCheckIn.Vehicle.Model.ModelName ?? string.Empty).ToLower().Contains(term) ||
            (i.VehicleCheckIn.Customer.FirstName ?? string.Empty).ToLower().Contains(term) ||
            (i.VehicleCheckIn.Customer.LastName ?? string.Empty).ToLower().Contains(term) ||
            ((i.VehicleCheckIn.Customer.FirstName ?? string.Empty) + " " +
             (i.VehicleCheckIn.Customer.LastName ?? string.Empty)).ToLower().Contains(term) ||
            (i.VehicleCheckIn.Customer.PhoneNumber ?? string.Empty).ToLower().Contains(term) ||
            (numericId.HasValue && i.Id == numericId.Value));
    }

    private async Task<(List<VehicleInspectionListItemModel> Items, int TotalCount)> GetPagedAsync(
        IQueryable<VehicleInspection> query, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = DefaultPageSize;
        if (pageSize > MaxPageSize) pageSize = MaxPageSize;

        // Count before pagination so TotalCount covers every matching record.
        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(i => i.InspectedAt)
            .ThenByDescending(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(i => new VehicleInspectionListItemModel
            {
                Id = i.Id,
                VehicleMake = i.VehicleCheckIn.Vehicle.Company.CompanyName,
                VehicleModel = i.VehicleCheckIn.Vehicle.Model.ModelName,
                LicensePlate = i.VehicleCheckIn.Vehicle.PlateNumber,
                CustomerFirstName = i.VehicleCheckIn.Customer.FirstName,
                CustomerLastName = i.VehicleCheckIn.Customer.LastName,
                CustomerPhone = i.VehicleCheckIn.Customer.PhoneNumber,
                InspectionDate = i.InspectedAt,
                Mileage = i.VehicleCheckIn.Vehicle.Mileage,
                Status = i.Status,
                MechanicFirstName = i.Mechanic.User.Person.FirstName,
                MechanicLastName = i.Mechanic.User.Person.LastName,
                GeneralDiagnosis = i.GeneralDiagnosis,
                Notes = i.Notes,
                UpdatedAt = i.UpdatedAt,
                VehicleCheckInId = i.VehicleCheckInId,
                MechanicId = i.MechanicId
            })
            .ToListAsync();

        return (items, total);
    }


    public async Task<bool> CreateVehicleInspectionAsync(VehicleInspection inspection, List<VehicleInspectionItem> items,
        List<VehicleInspectionsPart> parts, List<VehicleInspectionsService> services)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            // The dependent lists are built independently of the inspection and therefore
            // have VehicleInspectionId == 0. Establish the relationship before EF builds
            // the insert batch so it propagates the generated inspection key to every child.
            foreach (var item in items)
                item.VehicleInspection = inspection;

            foreach (var part in parts)
                part.VehicleInspection = inspection;

            foreach (var service in services)
                service.VehicleInspection = inspection;

            await _db.VehicleInspections.AddAsync(inspection);
            await _db.VehicleInspectionItems.AddRangeAsync(items);
            await _db.VehicleInspectionsParts.AddRangeAsync(parts);
            await _db.VehicleInspectionsServices.AddRangeAsync(services);
            await _db.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }

        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


}
