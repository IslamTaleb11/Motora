using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public class StockMovementRepository
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    private readonly AppDbContext _db;

    public StockMovementRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<StockMovementReadModel> Items, int TotalCount)> GetPagedAsync(
        StockMovementFilter filter, int pageNumber, int pageSize)
    {
        var query = BuildFilteredQuery(filter);
        return await GetPagedAsync(query, pageNumber, pageSize);
    }

    public async Task<(List<StockMovementReadModel> Items, int TotalCount)> SearchPagedAsync(
        StockMovementFilter filter, string searchTerm, int pageNumber, int pageSize)
    {
        var query = BuildFilteredQuery(filter);
        var term = searchTerm.Trim();
        var numericReferenceId = int.TryParse(term, out var parsedReferenceId)
            ? parsedReferenceId
            : (int?)null;

        query = query.Where(movement =>
            movement.Part.Name.Contains(term) ||
            movement.Part.Sku.Contains(term) ||
            (movement.Reason != null && movement.Reason.Contains(term)) ||
            (numericReferenceId.HasValue && movement.ReferenceId == numericReferenceId.Value));

        return await GetPagedAsync(query, pageNumber, pageSize);
    }

    public async Task<StockMovementReadModel?> GetDetailsAsync(int id)
    {
        return await Project(_db.StockMovements
                .AsNoTracking()
                .Where(movement => movement.Id == id))
            .FirstOrDefaultAsync();
    }

    public async Task<(
        int Total,
        int Purchases,
        int Consumptions,
        int Returns,
        int Damages,
        int Adjustments)> GetStatisticsAsync()
    {
        var row = await _db.StockMovements
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(group => new
            {
                Total = group.Count(),
                Purchases = group.Count(movement => movement.MovementType == MovementType.Purchase),
                Consumptions = group.Count(movement => movement.MovementType == MovementType.Consumption),
                Returns = group.Count(movement => movement.MovementType == MovementType.Return),
                Damages = group.Count(movement => movement.MovementType == MovementType.Damage),
                Adjustments = group.Count(movement => movement.MovementType == MovementType.Adjustment)
            })
            .FirstOrDefaultAsync();

        return row is null
            ? (0, 0, 0, 0, 0, 0)
            : (row.Total, row.Purchases, row.Consumptions, row.Returns, row.Damages, row.Adjustments);
    }

    private IQueryable<StockMovement> BuildFilteredQuery(StockMovementFilter filter)
    {
        var query = _db.StockMovements.AsNoTracking().AsQueryable();

        if (filter.PartId.HasValue)
            query = query.Where(movement => movement.PartId == filter.PartId.Value);

        if (filter.MovementType.HasValue)
            query = query.Where(movement => movement.MovementType == filter.MovementType.Value);

        if (filter.ReferenceType.HasValue)
            query = query.Where(movement => movement.ReferenceType == filter.ReferenceType.Value);

        if (filter.ReferenceId.HasValue)
            query = query.Where(movement => movement.ReferenceId == filter.ReferenceId.Value);

        if (filter.DateFrom.HasValue)
            query = query.Where(movement => movement.CreatedAt >= filter.DateFrom.Value.Date);

        if (filter.DateTo.HasValue)
            query = query.Where(movement => movement.CreatedAt < filter.DateTo.Value.Date.AddDays(1));

        return query;
    }

    private async Task<(List<StockMovementReadModel> Items, int TotalCount)> GetPagedAsync(
        IQueryable<StockMovement> query, int pageNumber, int pageSize)
    {
        var totalCount = await query.CountAsync();
        var items = await Project(query)
            .OrderByDescending(movement => movement.MovementDate)
            .ThenByDescending(movement => movement.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    private static IQueryable<StockMovementReadModel> Project(IQueryable<StockMovement> query)
    {
        return query.Select(movement => new StockMovementReadModel
        {
            Id = movement.Id,
            PartId = movement.PartId,
            PartName = movement.Part.Name,
            SKU = movement.Part.Sku,
            MovementType = movement.MovementType,
            ReferenceType = movement.ReferenceType,
            ReferenceId = movement.ReferenceId,
            Quantity = movement.Quantity,
            QuantityBefore = movement.QuantityBefore,
            QuantityAfter = movement.QuantityAfter,
            MovementDate = movement.CreatedAt,
            CreatedById = movement.CreatedByUserId,
            CreatedByFirstName = movement.CreatedByUser == null
                ? null
                : movement.CreatedByUser.Person.FirstName,
            CreatedByLastName = movement.CreatedByUser == null
                ? null
                : movement.CreatedByUser.Person.LastName,
            Reason = movement.Reason
        });
    }
}
