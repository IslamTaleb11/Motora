using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories
{
    public class RepairOrderServiceEmployeeAdditionalHoursRepository
    {
        private readonly AppDbContext _context;

        public RepairOrderServiceEmployeeAdditionalHoursRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateRepairOrderServiceEmployeeAdditionalHoursAsync(DataAccessLayer.Entities.RepairOrderServiceEmployeeAdditionalHour additionalHours)
        {
            _context.RepairOrderServiceEmployeeAdditionalHours.Add(additionalHours);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public Task<bool> BelongsToEmployeeAsync(int repairOrderServiceEmployeeId, int employeeId)
        {
            return _context.RepairOrderServiceEmployees
                .AnyAsync(serviceEmployee =>
                    serviceEmployee.Id == repairOrderServiceEmployeeId &&
                    serviceEmployee.EmployeeId == employeeId);
        }

        public async Task<(int PendingRequests, int ApprovedRequests, int PartiallyApprovedRequests, int RejectedRequests, decimal ApprovedAdditionalHours)> GetStatisticsAsync(int? employeeId = null)
        {
            var source = _context.RepairOrderServiceEmployeeAdditionalHours.AsQueryable();
            if (employeeId.HasValue)
            {
                var scopedEmployeeId = employeeId.Value;
                source = source.Where(hour => hour.RepairOrderServiceEmployee.EmployeeId == scopedEmployeeId);
            }

            var statistics = await source
                .GroupBy(_ => 1)
                .Select(group => new
                {
                    PendingRequests = group.Count(hour => hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Pending),
                    ApprovedRequests = group.Count(hour => hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Approved),
                    PartiallyApprovedRequests = group.Count(hour => hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.PartiallyApproved),
                    RejectedRequests = group.Count(hour => hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Rejected),
                    ApprovedAdditionalHours = group.Sum(hour => hour.ApprovedHours ?? 0m)
                })
                .SingleOrDefaultAsync();

            return statistics is null
                ? (0, 0, 0, 0, 0m)
                : (statistics.PendingRequests, statistics.ApprovedRequests, statistics.PartiallyApprovedRequests,
                    statistics.RejectedRequests, statistics.ApprovedAdditionalHours);
        }

        public async Task<(List<RepairOrderServiceEmployeeAdditionalHoursListModel> Items, int TotalCount)> GetRequestsAsync(
            string? searchTerm, byte? status, DateTime? dateFrom, DateTime? dateToExclusive,
            int page, int pageSize, int? employeeId = null)
        {
            var query = _context.RepairOrderServiceEmployeeAdditionalHours
                .AsNoTracking()
                .AsQueryable();

            if (employeeId.HasValue)
            {
                var scopedEmployeeId = employeeId.Value;
                query = query.Where(hour => hour.RepairOrderServiceEmployee.EmployeeId == scopedEmployeeId);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var pattern = $"%{searchTerm.Trim()}%";
                query = query.Where(hour =>
                    EF.Functions.Like(hour.RepairOrderServiceEmployee.Employee.User.Person.FirstName + " " +
                                      hour.RepairOrderServiceEmployee.Employee.User.Person.LastName, pattern) ||
                    EF.Functions.Like(hour.RepairOrderServiceEmployee.RepairOrderService.RepairOrder.OrderNumber, pattern) ||
                    EF.Functions.Like(hour.RepairOrderServiceEmployee.RepairOrderService.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.Company.CompanyName, pattern) ||
                    EF.Functions.Like(hour.RepairOrderServiceEmployee.RepairOrderService.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.Model.ModelName, pattern) ||
                    EF.Functions.Like(hour.RepairOrderServiceEmployee.RepairOrderService.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.PlateNumber, pattern) ||
                    EF.Functions.Like(hour.RepairOrderServiceEmployee.RepairOrderService.Service.Name, pattern));
            }

            if (status.HasValue)
                query = query.Where(hour => hour.Status == status.Value);

            if (dateFrom.HasValue)
                query = query.Where(hour => hour.RequestedAt >= dateFrom.Value);

            if (dateToExclusive.HasValue)
                query = query.Where(hour => hour.RequestedAt < dateToExclusive.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(hour => hour.RequestedAt)
                .ThenByDescending(hour => hour.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(hour => new RepairOrderServiceEmployeeAdditionalHoursListModel
                {
                    Id = hour.Id,
                    EmployeeName = hour.RepairOrderServiceEmployee.Employee.User.Person.FirstName + " " +
                                   hour.RepairOrderServiceEmployee.Employee.User.Person.LastName,
                    RepairOrderNumber = hour.RepairOrderServiceEmployee.RepairOrderService.RepairOrder.OrderNumber,
                    VehicleCompany = hour.RepairOrderServiceEmployee.RepairOrderService.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.Company.CompanyName,
                    VehicleModel = hour.RepairOrderServiceEmployee.RepairOrderService.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.Model.ModelName,
                    PlateNumber = hour.RepairOrderServiceEmployee.RepairOrderService.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.PlateNumber,
                    ServiceName = hour.RepairOrderServiceEmployee.RepairOrderService.Service.Name,
                    AllocatedHours = hour.RepairOrderServiceEmployee.AllocatedStandardLaborHours,
                    ActualWorkingSeconds = _context.RepairOrderServiceEmployeeWorkSessions
                        .Where(session => session.RepairOrderServiceEmployeeId == hour.RepairOrderServiceEmployeeId)
                        .Sum(session => EF.Functions.DateDiffSecond(session.StartedAt, session.EndedAt ?? DateTime.UtcNow)),
                    RequestedHours = hour.RequestedHours,
                    ApprovedHours = hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Approved ||
                                    hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.PartiallyApproved
                        ? hour.ApprovedHours
                        : null,
                    Reason = (byte)hour.Reason,
                    Status = hour.Status,
                    RequestedAt = hour.RequestedAt
                })
                .ToListAsync();

            return (items, totalCount);
        }


        public async Task<bool> DoesAdditionalHoursRequestExists(int requestId)
        {
            return await _context.RepairOrderServiceEmployeeAdditionalHours
                .AsNoTracking()
                .AnyAsync(r => r.Id == requestId);
        }

        public async Task<RepairOrderServiceEmployeeAdditionalHour?> GetAdditionalHoursRequestByIdAsync(int requestId)
        {
            return await _context.RepairOrderServiceEmployeeAdditionalHours
                .FirstOrDefaultAsync(r => r.Id == requestId);
        }

        public async Task<bool> UpdateAdditionalHoursRequestAsync(RepairOrderServiceEmployeeAdditionalHour additionalHours)
        {
            _context.RepairOrderServiceEmployeeAdditionalHours.Update(additionalHours);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }
    }
}
