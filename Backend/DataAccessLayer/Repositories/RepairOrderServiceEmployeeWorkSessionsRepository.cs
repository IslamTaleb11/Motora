using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Entities;
using Shared.Enums;

namespace DataAccessLayer.Repositories
{
    public class RepairOrderServiceEmployeeWorkSessionsRepository
    {
        private readonly AppDbContext _db;
        private readonly StockReservationRepository _stockReservationRepository;
        private readonly VehicleRepairRepository _vehicleRepairRepository;

        public RepairOrderServiceEmployeeWorkSessionsRepository(AppDbContext db, StockReservationRepository stockReservationRepository,
            VehicleRepairRepository vehicleRepairRepository)
        {
            _db = db;
            _stockReservationRepository = stockReservationRepository;
            _vehicleRepairRepository = vehicleRepairRepository;
        }

        public Task<bool> BelongsToEmployeeAsync(int repairOrderServiceEmployeeId, int employeeId)
        {
            return _db.RepairOrderServiceEmployees
                .AnyAsync(serviceEmployee =>
                    serviceEmployee.Id == repairOrderServiceEmployeeId &&
                    serviceEmployee.EmployeeId == employeeId);
        }

        public async Task<bool> HasWorkSessionsAsync(int RepairOrderServiceEmployeeId)
        {
            return await _db.RepairOrderServiceEmployeeWorkSessions
                .AnyAsync(w => w.RepairOrderServiceEmployeeId == RepairOrderServiceEmployeeId);
        }

        public async Task<int> AddAsync(RepairOrderServiceEmployeeWorkSession workSession)
        {
            await _db.RepairOrderServiceEmployeeWorkSessions.AddAsync(workSession);
            return await _db.SaveChangesAsync();
        }

        public async Task<RepairOrderServiceEmployeeWorkSession?> GetLatestWorkSession(int RepairOrderServiceEmployeeId)
        {
            var latestWorkSession = await _db.RepairOrderServiceEmployeeWorkSessions
                .Where(w => w.RepairOrderServiceEmployeeId == RepairOrderServiceEmployeeId)
                .OrderByDescending(w => w.StartedAt)
                .FirstOrDefaultAsync();
            return latestWorkSession ?? null;
        }

        public async Task<int> UpdateAsync(RepairOrderServiceEmployeeWorkSession workSession)
        {
            return await _db.SaveChangesAsync();
        }

        public async Task<bool> HasEmployeeInProgressWorkSessionAsync(int employeeId)
        {
            return await _db.RepairOrderServiceEmployeeWorkSessions
                .AnyAsync(w =>
                    w.RepairOrderServiceEmployee.EmployeeId == employeeId &&
                    w.EndedAt == null);
        }

        public async Task CompleteWorkSessionAsync(
            RepairOrderServiceEmployeeWorkSession workSession,
            int repairOrderServiceEmployeeId,
            RepairOrderServiceEmployeeWorkStatus workStatus,
            int endedById, bool vehicleRepairExists)
        {
            var repairOrderId = await _db.RepairOrderServiceEmployees
                .Where(se => se.Id == repairOrderServiceEmployeeId)
                .Select(se => (int?)se.RepairOrderService.RepairOrderId)
                .FirstOrDefaultAsync();

            if (!repairOrderId.HasValue)
                throw new InvalidOperationException(
                    $"RepairOrderServiceEmployee {repairOrderServiceEmployeeId} not found.");

            await using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var now = DateTime.UtcNow;
                workSession.EndedAt = now;
                workSession.EndedById = endedById;

                await _db.RepairOrderServiceEmployees
                    .Where(se => se.Id == repairOrderServiceEmployeeId)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(se => se.WorkStatus, (byte)workStatus));

                if (workStatus == RepairOrderServiceEmployeeWorkStatus.Completed)
                {
                    await _stockReservationRepository.ConsumeActiveRepairOrderReservationsAsync(repairOrderId.Value);
                }

                if (!vehicleRepairExists)
                {
                    await _vehicleRepairRepository.Create(repairOrderId.Value);
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

    }
}
