using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

/// <summary>
/// Queries for the mechanic dashboard. Every query is filtered by the
/// authenticated employee's id originating from the JWT claim.
/// </summary>
public sealed class MechanicDashboardRepository
{
    private readonly AppDbContext _db;

    public MechanicDashboardRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<MechanicDashboardStatsModel> GetMechanicDashboardStatsAsync(int employeeId, DateTime localDateTime, string timeZoneId)
    {
        var TotalAssignedRepairOrders = await _db.RepairOrderServiceEmployees
            .Where(rose => rose.EmployeeId == employeeId)
            .Select(rose => rose.RepairOrderService.RepairOrderId)
            .Distinct()
            .CountAsync();

        var totalPendingTasks = await _db.RepairOrderServiceEmployees
            .Where(rose => rose.WorkStatus == (byte)RepairOrderServiceEmployeeWorkStatus.NotStarted && rose.EmployeeId == employeeId)
            .CountAsync();

        var totalInProgressTasks = await _db.RepairOrderServiceEmployees
        .Where(rose => rose.WorkStatus == (byte)RepairOrderServiceEmployeeWorkStatus.InProgress && rose.EmployeeId == employeeId)
        .CountAsync();


        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

        var localStart = localDateTime.Date;
        var localEnd = localStart.AddDays(1);

        var utcStart = TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(localStart, DateTimeKind.Unspecified),
            timeZone);

        var utcEnd = TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(localEnd, DateTimeKind.Unspecified),
            timeZone);

        var totalCompletedWorkSessionsToday = await _db.RepairOrderServiceEmployeeWorkSessions
            .Where(rows => rows.RepairOrderServiceEmployee.EmployeeId == employeeId && rows.EndedAt.HasValue && 
             rows.EndedAt.Value >= utcStart &&
            rows.EndedAt.Value < utcEnd && 
            rows.RepairOrderServiceEmployee.WorkStatus == (byte)RepairOrderServiceEmployeeWorkStatus.Completed)
            .CountAsync();

        return new MechanicDashboardStatsModel
        {
            TotalAssignedRepairOrders = TotalAssignedRepairOrders,
            TotalRepairOrdersInProgress = totalInProgressTasks,
            TotalPendingTasks = totalPendingTasks,
            TotalCompletedRepairOrdersToday = totalCompletedWorkSessionsToday   
        };
    }

    /// <summary>
    /// Returns active repair orders assigned to the mechanic. The query starts from
    /// RepairOrders and filters by the employee id from the authenticated user's JWT
    /// claim. Active means the repair order is not Rejected/Cancelled, its vehicle
    /// repair is not Completed/Delivered, and the mechanic still has at least one
    /// assigned service that is not Completed.
    /// </summary>
    public async Task<List<MechanicActiveRepairOrderModel>> GetActiveRepairOrdersAsync(
        int employeeId)
    {
        var ActiveRepairOrders = await _db.RepairOrders
            .AsNoTracking()
            .Where(ro =>
                ro.Status == (byte)RepairOrderStatus.Accepted
                && (ro.VehiclesRepair.Status != (byte)VehicleRepairStatus.Completed
                    && ro.VehiclesRepair.Status != (byte)VehicleRepairStatus.Delivered)
                && ro.RepairOrderServices.Any(ros =>
                    ros.RepairOrderServiceEmployees.Any(rose =>
                        rose.EmployeeId == employeeId
                        && rose.WorkStatus != (byte)RepairOrderServiceEmployeeWorkStatus.Completed)))
            .OrderBy(ro => ro.CreatedAt)
            .ThenBy(ro => ro.OrderNumber)
            .Select(ro => new MechanicActiveRepairOrderModel
            {
                RepairOrderId = ro.Id,
                OrderNumber = ro.OrderNumber,
                VehicleMake = ro.VehicleInspection.VehicleCheckIn.Vehicle.Company.CompanyName ?? string.Empty,
                VehicleModel = ro.VehicleInspection.VehicleCheckIn.Vehicle.Model.ModelName ?? string.Empty,
                PlateNumber = ro.VehicleInspection.VehicleCheckIn.Vehicle.PlateNumber ?? string.Empty,
                RepairOrderStatus = ro.Status,
                DateAssigned = ro.RepairOrderServices.SelectMany(ros => ros.RepairOrderServiceEmployees)
                    .Where(rose => rose.EmployeeId == employeeId)
                    .Select(rose => rose.CreatedAt)
                    .Min(),
                AssignedServices = ro.RepairOrderServices
                    .Where(ros => ros.RepairOrderServiceEmployees.Any(rose =>
                        rose.EmployeeId == employeeId
                        && rose.WorkStatus != (byte)RepairOrderServiceEmployeeWorkStatus.Completed))
                    .Select(ros => new MechanicActiveRepairOrderServiceModel
                    {
                        ServiceName = ros.Service.Name ?? string.Empty,
                    })
                    .ToList(),
            })
            .ToListAsync();

        return ActiveRepairOrders;
    }
}
