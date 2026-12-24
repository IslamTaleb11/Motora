using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public sealed class VehicleRepairRepository
{
    private readonly AppDbContext _db;

    public VehicleRepairRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> VehicleRepairExistsAsync(int repairOrderId)
    {
        return await _db.VehiclesRepairs.AnyAsync(vr => vr.RepairOrderId == repairOrderId);
    }

    public async Task<VehiclesRepair?> GetVehicleRepairByRepairOrderIdAsync(int repairOrderId)
    {
        return await _db.VehiclesRepairs.FirstOrDefaultAsync(vr => vr.RepairOrderId == repairOrderId);
    }

    public Task<bool> IsCompletedAsync(int repairOrderId)
    {
        return _db.VehiclesRepairs.AnyAsync(vr =>
            vr.RepairOrderId == repairOrderId &&
            vr.Status == (byte)VehicleRepairStatus.Completed);
    }

    public async Task<bool> Create(int repairOrderId, VehicleRepairStatus status = VehicleRepairStatus.Pending)
    {
        var vehicleRepair = new Entities.VehiclesRepair
        {
            RepairOrderId = repairOrderId,
            StartDateTime = DateTime.UtcNow,
            Status = (byte)status
        };

        await _db.VehiclesRepairs.AddAsync(vehicleRepair);
        return true;
    }

    public Task<int> SetInProgressAsync(int repairOrderId)
    {
        return _db.VehiclesRepairs
            .Where(vehicleRepair => vehicleRepair.RepairOrderId == repairOrderId &&
                                    (vehicleRepair.Status == (byte)VehicleRepairStatus.Pending))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(vehicleRepair => vehicleRepair.Status, (byte)VehicleRepairStatus.InProgress));
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _db.SaveChangesAsync() > 0;
    }

}
