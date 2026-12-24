using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public sealed class StockReservationRepository
{
    private readonly AppDbContext _db;

    public StockReservationRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> GetPartReservedStockQuantity(int partId)
    {
        return await _db.StockReservations
            .AsNoTracking()
            .Where(reservation => reservation.PartId == partId
                && (reservation.Status == StockReservationStatus.Active
                    || reservation.Status == StockReservationStatus.Pending))
            .SumAsync(reservation => (int?)reservation.Quantity) ?? 0;
    }

    public async Task<int> ChangeStockReservationStatus(
    int repairOrderId,
    StockReservationStatus status)
    {
        var affectedRows = await _db.StockReservations
            .Where(str => str.RepairOrderPart.RepairOrderId == repairOrderId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(str => str.Status, status));

        return affectedRows;
    }

    public async Task<int> ChangeAmendmentStockReservationStatus(
        int amendmentId,
        StockReservationStatus status)
    {
        return await _db.StockReservations
            .Where(reservation => reservation.RepairOrderAmendmentPart != null
                && reservation.RepairOrderAmendmentPart.AmendmentId == amendmentId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(reservation => reservation.Status, status));
    }


    public async Task<List<StockReservation>> GetListByRepairOrderIdAsync(int repairOrderId)
    {
        return await _db.StockReservations.Where(str => str.RepairOrderPart.RepairOrderId == repairOrderId)
            .Include(rop => rop.Part).ToListAsync();
    }

    public async Task AddStockMovementsAsync(List<StockMovement> stockMovements)
    {
         await _db.StockMovements.AddRangeAsync(stockMovements);
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();

    public async Task ConsumeActiveRepairOrderReservationsAsync(int repairOrderId)
    {
        var stockReservations = await _db.StockReservations
            .Where(str => str.RepairOrderPart != null && str.RepairOrderPart.RepairOrderId == repairOrderId)
            .Include(str => str.Part)
            .ToListAsync();

        var stockMovements = new List<StockMovement>();

        foreach (var item in stockReservations)
        {
            if (item.Status != StockReservationStatus.Active)
                continue;

            var quantityBefore = item.Part.QuantityInStock;
            var quantityAfter = quantityBefore - item.Quantity;

            if (quantityAfter < 0)
                throw new InvalidOperationException(
                    $"Insufficient stock for PartId {item.PartId}.");

            item.Part.QuantityInStock = quantityAfter;
            item.Status = StockReservationStatus.Consumed;

            stockMovements.Add(new StockMovement
            {
                PartId = item.PartId,
                MovementType = MovementType.Consumption,
                Quantity = item.Quantity,
                QuantityBefore = quantityBefore,
                QuantityAfter = quantityAfter,
                ReferenceType = ReferenceType.RepairOrder,
                ReferenceId = repairOrderId,
                CreatedAt = DateTime.UtcNow
            });
        }

        if (stockMovements.Count > 0)
            await _db.StockMovements.AddRangeAsync(stockMovements);
    }

    public async Task<bool> HasActiveStockReservationsAsync(int repairOrderId)
    {
        return await _db.StockReservations.AnyAsync(str => (str.RepairOrderPartId != null || str.RepairOrderAmendmentPartId != null) &&
            (str.RepairOrderPart.RepairOrderId == repairOrderId || str.RepairOrderAmendmentPart.Amendment.RepairOrderId == repairOrderId) &&
            (str.Status == StockReservationStatus.Active || str.Status == StockReservationStatus.Pending));
    }
}
