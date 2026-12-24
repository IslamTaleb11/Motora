using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public sealed class StockReservationService
{
    private readonly StockReservationRepository _repo;

    public StockReservationService(StockReservationRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> GetPartReservedStockQuantity(int partId)
    {
        return await _repo.GetPartReservedStockQuantity(partId);
    }

    //public async Task<bool> ChangeStockReservationStatus(int repairOrderId, StockReservationStatus status)
    //{
    //    return await ChangeStockReservationStatus(repairOrderId, status);
    //}

    public async Task ProcessStockConsumptionAsync(int repairOrderId)
    {
        var stockReservations = await _repo.GetListByRepairOrderIdAsync(repairOrderId);

        if (stockReservations.Count !<= 0)
        {
            var stockMovementList = new List<StockMovement>();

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

                stockMovementList.Add(new StockMovement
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

            await _repo.AddStockMovementsAsync(stockMovementList);
            await _repo.SaveChangesAsync();
        }
    }


    public async Task<bool> HasActiveStockReservationsAsync(int repairOrderId)
    {
        return await _repo.HasActiveStockReservationsAsync(repairOrderId);
    }
}
